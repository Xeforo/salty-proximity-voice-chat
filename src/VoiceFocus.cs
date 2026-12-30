using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;

namespace SaltyProximityVoiceChat
{
    // Both editions store only local voice features. Keep the two formats
    // separate; a missing or invalid profile must never open the microphone.
    internal sealed partial class FocusModel : IDisposable
    {
        [DllImport("libc", EntryPoint = "chmod")] static extern int Chmod(string path, uint mode);

        internal void Load(string path)
        {
            if (new FileInfo(path).Length != Bytes + 32) throw new InvalidDataException();
            byte[] bytes = File.ReadAllBytes(path);
            if (bytes.Length != Bytes + 32) throw new InvalidDataException();
            using (var hash = SHA256.Create())
            {
                var digest = hash.ComputeHash(bytes, 0, Bytes);
                for (int i = 0; i < digest.Length; i++)
                    if (bytes[Bytes + i] != digest[i]) throw new InvalidDataException();
            }
            ReadProfile(bytes);
        }

        internal void Enroll(float[] recording, string temp)
        {
            const int frames = 300; // 6 s in 20 ms frames
            if (recording.Length != frames * 320) throw new InvalidDataException();
            int active = 0, clipped = 0;
            var levels = new float[frames];
            for (int i = 0; i < frames; i++)
            {
                double energy = 0;
                for (int j = i * 320; j < (i + 1) * 320; j++)
                {
                    float v = recording[j];
                    if (float.IsNaN(v) || float.IsInfinity(v)) throw new InvalidDataException();
                    energy += v * v;
                    if (Math.Abs(v) >= .99f) clipped++;
                }
                levels[i] = (float)Math.Sqrt(energy / 320);
                if (levels[i] > .0025f) active++;
            }
            if (active < 65 || clipped > recording.Length / 50) throw new InvalidDataException();
            var bytes = new byte[Bytes + 32];
            WriteProfile(recording, levels, bytes);
            using (var hash = SHA256.Create()) hash.ComputeHash(bytes, 0, Bytes).CopyTo(bytes, Bytes);
            Directory.CreateDirectory(Path.GetDirectoryName(temp));
            using (var f = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                if (Environment.OSVersion.Platform == PlatformID.Unix && Chmod(temp, 384) != 0) // 0600
                    throw new UnauthorizedAccessException();
                f.Write(bytes, 0, bytes.Length);
            }
        }
    }

    // One background worker per enabled microphone. Only Update owns capture,
    // Opus and networking. Never wait for inference on that thread.
    internal sealed class VoiceFocus : IDisposable
    {
        readonly object sync = new object();
        readonly string directory, path;
        // Absorb a 160 ms capture batch or a slow inference. A queue slot is
        // one 40 ms block; consuming a slot always preserves the other slots.
        const int Slots = 6, Block = 640;
        readonly float[] partial = new float[Block], pending = new float[Slots * Block], ready = new float[Slots * Block];
        readonly int[] strengths = new int[Slots];
        readonly FocusResampler converter = new FocusResampler();
        int filled, remaining, head, generation, first, queued;
        bool disposed, discontinuity;
        internal volatile bool Ready;
        internal volatile Exception Failure;
        internal volatile int Dropped;
        internal long LastUs { get; private set; }

        internal VoiceFocus(string directory, string path, float[] enrollment = null)
        {
            this.directory = directory;
            this.path = path;
            new Thread(() => Work(enrollment)) { IsBackground = true, Name = "SaltyVoiceFocus" }.Start();
        }

        void Work(float[] enrollment)
        {
            string temp = null;
            try
            {
                using (var model = new FocusModel(directory))
                {
                    if (enrollment == null) model.Load(path);
                    else
                    {
                        temp = path + "." + Guid.NewGuid().ToString("N");
                        model.Enroll(enrollment, temp);
                        Array.Clear(enrollment, 0, enrollment.Length);
                        lock (sync)
                        {
                            if (disposed) return;
                            if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
                            temp = null;
                        }
                    }
                    var input = new float[Block]; var output = new float[Block];
                    int previous = -1;
                    lock (sync) { if (disposed) return; Ready = true; }
                    while (true)
                    {
                        int route, strength;
                        bool reset;
                        lock (sync)
                        {
                            while (!disposed && queued == 0) Monitor.Wait(sync);
                            if (disposed) return;
                            route = generation; strength = strengths[first];
                            reset = previous != route || discontinuity;
                            discontinuity = false;
                            Array.Copy(pending, first * Block, input, 0, Block);
                            first = (first + 1) % Slots;
                            queued--;
                        }
                        long start = Diagnostics.Tick;
                        model.Process(input, output, reset, strength);
                        previous = route;
                        lock (sync)
                        {
                            if (disposed) return;
                            if (generation != route) continue;
                            if (remaining + Block > ready.Length)
                            {
                                head = (head + Block) % ready.Length;
                                remaining -= Block; last = 0; Dropped++;
                            }
                            LastUs = Diagnostics.Since(start);
                            output.CopyTo(ready, (head + remaining) % ready.Length); remaining += Block;
                        }
                    }
                }
            }
            catch (Exception ex) { Ready = false; Failure = ex; }
            finally
            {
                if (enrollment != null) Array.Clear(enrollment, 0, enrollment.Length);
                if (temp != null) try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        internal void Push(float[] frame, int strength)
        {
            if (!Ready) return;
            converter.Convert(frame, partial, filled);
            filled += 160;
            if (filled != Block) return;
            lock (sync)
            {
                if (queued == Slots)
                {
                    first = (first + 1) % Slots; queued--; Dropped++;
                    discontinuity = true;
                }
                int slot = (first + queued) % Slots;
                partial.CopyTo(pending, slot * Block);
                strengths[slot] = strength;
                filled = 0; queued++;
                Monitor.Pulse(sync);
            }
        }

        float last;
        internal bool Pop(float[] frame)
        {
            lock (sync)
            {
                if (remaining == 0 || !Ready || disposed) return false;
                for (int i = 0, k = head; i < 240; i += 3)
                {
                    float a = ready[k++], b = ready[k++];
                    frame[i] = last; frame[i+1] = (last + 2*a)/3; frame[i+2] = (2*a + b)/3;
                    last = b;
                }
                head = (head + 160) % ready.Length;
                remaining -= 160;
                return true;
            }
        }

        internal void Reset()
        {
            lock (sync)
            {
                generation++; filled = remaining = head = first = queued = 0; last = 0;
                discontinuity = false;
                converter.Reset();
            }
        }

        public void Dispose()
        {
            lock (sync) { disposed = true; Ready = false; Monitor.Pulse(sync); }
        }
    }

    internal sealed class FocusResampler
    {
        // 10 ms, mono at 24 kHz. Resample to 16 kHz, with a windowed low-pass
        // before decimation. Preserve FIR history across frame boundaries.
        static readonly float[] taps = Taps();
        readonly float[] history = new float[24];
        int position;
        static float[] Taps()
        {
            var weights = new float[48];
            for (int i = 0; i < weights.Length; i++)
            {
                double x = (i - 23.5) * .5;
                weights[i] = (float)(Math.Sin(.60 * Math.PI * x) / (Math.PI * x) * (.5 + .5 * Math.Cos(Math.PI * x / 12)));
            }
            return weights;
        }

        internal void Reset() { position = 0; Array.Clear(history, 0, history.Length); }
        internal void Convert(float[] frame, float[] destination, int offset)
        {
            for (int i = 0; i < 240; i++)
            {
                history[position] = frame[i];
                if (++position == history.Length) position = 0;
                if (i % 3 == 2) continue;
                int phase = i % 3;
                float v = 0;
                for (int j = 0, k = position; j < history.Length; j++)
                {
                    if (k == 0) k = history.Length;
                    v += history[--k] * taps[2 * j + phase];
                }
                destination[offset++] = v;
            }
        }
    }

    internal sealed class VoiceSample
    {
        readonly FocusResampler converter = new FocusResampler();
        internal readonly float[] Recording = new float[6 * 16000];
        internal int Count { get; private set; }
        internal bool Complete => Count == Recording.Length;
        internal void Add(float[] frame)
        {
            if (Complete) return;
            converter.Convert(frame, Recording, Count);
            Count += 160;
        }
    }
}
