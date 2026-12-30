using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SaltyProximityVoiceChat
{
    internal sealed partial class FocusModel
    {
        internal const string ProfileName = "voice-v1.bin";
        internal static bool HasNeuralFilter => true;
        internal static INoiseFilter CreateFilter(string directory) => new NeuralFilter(directory);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate IntPtr Api();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr Create(IntPtr api, byte[] enroll, byte[] chunk, byte[] verify);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Profile(IntPtr state, float[] sample, [In, Out] byte[] bytes, int size);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Run(IntPtr state, float[] input, [Out] float[] output, int reset, int strict, out float score);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Free(IntPtr state);
        const int Bytes = (257 * 376 + 2 * 32 * 2 * 64 * 298 + 192) * 4;
        readonly PluginLibrary runtime, library;
        readonly Profile profile, extend;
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
                extend = library.Resolve<Profile>("focus_extend");
                state = library.Resolve<Create>("focus_create")(runtime.Resolve<Api>("OrtGetApiBase")(),
                    FileName("enroll.onnx"), FileName("chunk_int8.onnx"), FileName("camp.onnx"));
                if (state == IntPtr.Zero) throw new InvalidOperationException("Voice isolation model");
            }
            catch { Dispose(); throw; }
        }

        void ReadProfile(byte[] bytes)
        {
            if (profile(state, null, bytes, Bytes) != 0) throw new InvalidDataException();
        }

        void WriteProfile(float[] recording, float[] levels, byte[] bytes)
        {
            // VoxLock needs a continuous 3 s. Reward speech coverage as well
            // as level, capping both so a single loud noise cannot dominate.
            // CAM++ can also use the other half of the sample (same file format).
            const int span = 150;
            int start = 0;
            double sum = 0, best = 0;
            double Weight(float rms) => Math.Min(1, rms / .012f) + Math.Min(1, rms / .08f);
            for (int i = 0; i < levels.Length; i++)
            {
                sum += Weight(levels[i]);
                if (i >= span) sum -= Weight(levels[i-span]);
                if (i >= span-1 && sum > best) { start = i-span+1; best = sum; }
            }
            var sample = new float[span * 320];
            try
            {
                Array.Copy(recording, start * 320, sample, 0, sample.Length);
                if (profile(state, sample, bytes, Bytes) != 0) throw new InvalidOperationException("Voice enrollment");
                int active = 0;
                for (int i = 0; i < levels.Length; i++)
                    if ((i < start || i >= start + span) && levels[i] > .0025f) active++;
                if (active < 65) return;
                Array.Copy(recording, sample, start * 320);
                Array.Copy(recording, (start + span) * 320, sample, start * 320, (span-start) * 320);
                if (extend(state, sample, bytes, Bytes) != 0) throw new InvalidOperationException("Speaker enrollment");
            }
            finally { Array.Clear(sample, 0, sample.Length); }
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
}
