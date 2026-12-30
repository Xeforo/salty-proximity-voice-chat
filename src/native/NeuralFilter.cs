using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SaltyProximityVoiceChat
{
    internal sealed class PluginLibrary : IDisposable
    {
        [DllImport("kernel32", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibraryW(string path);
        [DllImport("kernel32", ExactSpelling = true)] static extern IntPtr GetProcAddress(IntPtr lib, string name);
        [DllImport("kernel32")] static extern bool FreeLibrary(IntPtr lib);
        [DllImport("libdl.so.2")] static extern IntPtr dlopen(string path, int flags);
        [DllImport("libdl.so.2")] static extern IntPtr dlsym(IntPtr lib, string name);
        [DllImport("libdl.so.2")] static extern int dlclose(IntPtr lib);
        readonly bool windows = Environment.OSVersion.Platform == PlatformID.Win32NT;
        IntPtr library;

        internal PluginLibrary(string directory, string name)
        {
            string path = Path.Combine(Path.GetFullPath(directory), windows ? name + ".dll" : "lib" + name + ".so");
            library = windows ? LoadLibraryW(path) : dlopen(path, 2);
            if (library == IntPtr.Zero) throw new DllNotFoundException(Path.GetFileName(path));
        }

        internal T Resolve<T>(string name) where T : Delegate
        {
            var address = windows ? GetProcAddress(library, name) : dlsym(library, name);
            if (address == IntPtr.Zero) throw new EntryPointNotFoundException(name);
            return Marshal.GetDelegateForFunctionPointer<T>(address);
        }

        public void Dispose()
        {
            if (library == IntPtr.Zero) return;
            if (windows) FreeLibrary(library); else dlclose(library);
            library = IntPtr.Zero;
        }
    }

    internal sealed class NeuralFilter : INoiseFilter
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FrameSize();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr Create(IntPtr model);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Init(IntPtr state, IntPtr model);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Destroy(IntPtr state);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate float Run(IntPtr state, [Out] float[] output, [In] float[] input);

        readonly PluginLibrary library;
        IntPtr state;
        readonly Init init;
        readonly Destroy destroy;
        readonly Run run;
        const int Frame = 480;
        // The spectral branch already delays the 24 kHz signal by 120 samples.
        // Delay it by another 360 samples to align it to RNNoise (20 ms).
        const int Block = Frame / 2;
        readonly float[] mono = new float[Frame], clean = new float[Frame], delayed = new float[360];
        readonly float[] detail = new float[Block];
        readonly NoiseSuppressor spectral = new NoiseSuppressor();
        float mix, power, floor = 1;
        int offset;
        bool active;

        internal NeuralFilter(string directory)
        {
            library = new PluginLibrary(directory, "salty_rnnoise");
            try
            {
                if (library.Resolve<FrameSize>("rnnoise_get_frame_size")() != Frame) throw new InvalidOperationException("RNNoise frame size");
                init = library.Resolve<Init>("rnnoise_init");
                destroy = library.Resolve<Destroy>("rnnoise_destroy");
                run = library.Resolve<Run>("rnnoise_process_frame");
                state = library.Resolve<Create>("rnnoise_create")(IntPtr.Zero);
                if (state == IntPtr.Zero) throw new InvalidOperationException("RNNoise model initialization failed");
            }
            catch { Dispose(); throw; }
        }

        public void Reset()
        {
            if (!active) return;
            if (init(state, IntPtr.Zero) != 0) throw new InvalidOperationException("RNNoise reset failed");
            Array.Clear(delayed, 0, delayed.Length);
            spectral.Reset();
            power = mix = 0;
            floor = 1;
            offset = 0;
            active = false;
        }

        // RNNoise expects mono at 48 kHz in signed PCM units.
        public void Process(float[] input, int percent)
        {
            int channels = input.Length / Frame;
            if (state == IntPtr.Zero || (input.Length != Block && (channels == 0 || input.Length % Frame != 0)))
                throw new InvalidOperationException("Invalid RNNoise capture frame");
            if (input.Length == Block)
            {
                // VoiceFocus returns 24 kHz mono. Interpolate continuously
                // across blocks; the spectral branch already accepts 24 kHz.
                float last = active ? mono[Frame-1] : 0;
                for (int i = 0; i < Block; i++)
                {
                    float sample = input[i] * 32768;
                    mono[2*i] = (last + sample) * .5f;
                    mono[2*i+1] = last = sample;
                    detail[i] = input[i];
                }
            }
            else
            {
                for (int i = 0, k = 0; i < Frame; i++)
                {
                    float sum = 0;
                    for (int c = 0; c < channels; c++) sum += input[k++];
                    mono[i] = sum * (32768f / channels);
                    if (i % 2 == 1) detail[i/2] = (mono[i-1] + mono[i]) / 65536f;
                }
            }
            run(state, clean, mono);
            spectral.Process(detail, percent);

            // Preserve consonants when the residual background is already very
            // quiet (~ -80 dBFS). Track the minimum over a rolling interval,
            // letting the estimate rise even after a digital silence.
            float energy = 0;
            foreach (float v in detail) energy += v * v;
            energy /= Block;
            power = active ? power + .2f * (energy - power) : energy;
            floor = Math.Min(power, floor * 1.006f + 1e-12f);
            float remaining = 1 - percent * .01f;
            float baseline = remaining * (.25f + .75f * remaining);
            float target = baseline + (1 - baseline) * Math.Min(1, 2 * remaining) / (1 + floor / 1e-8f);
            if (!active) mix = target;
            active = true;
            float step = (target - mix) / Block;
            for (int i = 0; i < Block; i++)
            {
                float wet = (clean[2 * i] + clean[2 * i + 1]) / 65536f;
                mix += step;
                input[i] = wet + mix * (delayed[offset] - wet);
                delayed[offset] = detail[i];
                if (++offset == delayed.Length) offset = 0;
            }
            mix = target;
        }

        public void Dispose()
        {
            if (state != IntPtr.Zero) destroy(state);
            state = IntPtr.Zero;
            library.Dispose();
            active = false;
        }
    }
}
