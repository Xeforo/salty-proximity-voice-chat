using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace SaltyProximityVoiceChat
{
    // VoxLock conditioning tensors include a magnitude spectrum. Treat the
    // whole profile as sensitive, even though no PCM or WAV is persisted.
    internal sealed class FocusModel : IDisposable
    {
        [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate IntPtr Api();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr Create(IntPtr api, byte[] enroll, byte[] chunk, byte[] verify);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Profile(IntPtr state, float[] sample, [In, Out] byte[] bytes, int size);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Run(IntPtr state, float[] input, [Out] float[] output, int reset, int strict, out float score);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Free(IntPtr state);
        [DllImport("libc", EntryPoint = "chmod")] static extern int Chmod(string path, uint mode);
        const int Bytes = (257 * 376 + 2 * 32 * 2 * 64 * 298 + 192) * 4;
        readonly PluginLibrary runtime, library;
        readonly Profile profile;
        readonly Run run;
        readonly Free free;
        IntPtr state;

        internal FocusModel(string directory)
        {
            byte[] FileName(string file) => Encoding.UTF8.GetBytes(Path.GetFullPath(Path.Combine(directory, file)) + "\0");
            try
            {
                runtime = new PluginLibrary(directory, "salty_ort");
                library = new PluginLibrary(directory, "salty_focus");
                free = library.Resolve<Free>("focus_free");
                run = library.Resolve<Run>("focus_process");
                profile = library.Resolve<Profile>("focus_profile");
                state = library.Resolve<Create>("focus_create")(runtime.Resolve<Api>("OrtGetApiBase")(),
                    FileName("enroll.onnx"), FileName("chunk_int8.onnx"), FileName("camp.onnx"));
                if (state == IntPtr.Zero) throw new InvalidOperationException("Voice isolation model");
            }
            catch { Dispose(); throw; }
        }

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
            if (profile(state, null, bytes, Bytes) != 0) throw new InvalidDataException();
        }

        internal void Enroll(float[] recording, string temp)
        {
            // Choose the loudest continuous 3 s, ignoring short clicks.
            const int length = 48000;
            if (recording.Length < length) throw new InvalidDataException();
            double sum = 0, best = 0;
            int start = 0, active = 0, clipped = 0;
            for (int i = 0; i < recording.Length; i++)
            {
                double Power(float v) => Math.Min(.01, v * v);
                sum += Power(recording[i]);
                if (i >= length) sum -= Power(recording[i - length]);
                if (i >= length - 1 && sum > best) { start = i - length + 1; best = sum; }
            }
            var sample = new float[length];
            Array.Copy(recording, start, sample, 0, length);
            for (int i = 0; i < length; i += 320)
            {
                double energy = 0;
                for (int j = i; j < i + 320; j++)
                {
                    energy += sample[j] * sample[j];
                    if (Math.Abs(sample[j]) >= .99f) clipped++;
                }
                if (energy > .002f) active++;
            }
            if (active < 65 || clipped > length / 50) throw new InvalidDataException();
            var bytes = new byte[Bytes + 32];
            if (profile(state, sample, bytes, Bytes) != 0) throw new InvalidOperationException("Voice enrollment");
            Array.Clear(sample, 0, sample.Length);
            using (var hash = SHA256.Create()) hash.ComputeHash(bytes, 0, Bytes).CopyTo(bytes, Bytes);
            Directory.CreateDirectory(Path.GetDirectoryName(temp));
            using (var f = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                if (Environment.OSVersion.Platform == PlatformID.Unix && Chmod(temp, 384) != 0) // 0600
                    throw new UnauthorizedAccessException();
                f.Write(bytes, 0, bytes.Length);
            }
        }

        internal float Process(float[] input, float[] output, bool reset, int strict)
        {
            if (input.Length != 640 || output.Length != 640 || state == IntPtr.Zero ||
                run(state, input, output, reset ? 1 : 0, strict, out float score) != 0)
                throw new InvalidOperationException("Voice isolation");
            return score;
        }

        public void Dispose()
        {
            if (state != IntPtr.Zero) free(state);
            state = IntPtr.Zero;
            library?.Dispose(); runtime?.Dispose();
        }
    }

    // One background worker per enabled microphone. Only Update owns capture,
    // Opus and networking. Never wait for inference on that thread.
    internal sealed class VoiceFocus : IDisposable
    {
        readonly object sync = new object();
        readonly string directory, path;
        readonly float[] partial = new float[640], pending = new float[640], ready = new float[1920];
        readonly FocusResampler converter = new FocusResampler();
        int filled, remaining, head, generation, strict;
        bool queued, disposed;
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
                    var input = new float[640]; var output = new float[640];
                    int previous = -1;
                    lock (sync) { if (disposed) return; Ready = true; }
                    while (true)
                    {
                        int route, strength;
                        lock (sync)
                        {
                            while (!disposed && !queued) Monitor.Wait(sync);
                            if (disposed) return;
                            route = generation; strength = strict;
                            pending.CopyTo(input, 0); queued = false;
                        }
                        long start = Diagnostics.Tick;
                        model.Process(input, output, previous != route, strength);
                        previous = route;
                        lock (sync)
                        {
                            if (disposed) return;
                            if (generation != route) continue;
                            if (remaining + 640 > ready.Length) { Dropped++; continue; }
                            LastUs = Diagnostics.Since(start);
                            output.CopyTo(ready, (head + remaining) % ready.Length); remaining += 640;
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
            if (filled != 640) return;
            lock (sync)
            {
                if (queued) { generation++; Dropped++; head = remaining = 0; last = 0; }
                partial.CopyTo(pending, 0); filled = 0; queued = true; strict = strength;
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
                generation++; filled = remaining = head = 0; queued = false; last = 0;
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
