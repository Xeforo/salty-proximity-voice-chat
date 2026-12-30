using System;
using System.IO;
using System.Threading;
using SaltyProximityVoiceChat;

static class FocusTests
{
    static void Wait(Func<bool> done)
    {
        if (!SpinWait.SpinUntil(done, 15000)) throw new TimeoutException("Focus worker");
    }

    internal static void Run()
    {
        string directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../dist/BepInEx/plugins/SaltyProximityVoiceChat/Focus"));
        string folder = Directory.CreateTempSubdirectory("salty-focus-").FullName;
        string path = Path.Combine(folder, FocusModel.ProfileName);
        try
        {
            var sample = new VoiceSample();
            var frame = new float[240];
            for (int n = 0; n < 600; n++)
            {
                for (int i = 0; i < frame.Length; i++) frame[i] = (float)(.06 * Math.Sin((n*240+i) * .09));
                sample.Add(frame);
            }
            if (!sample.Complete || sample.Count != 96000) throw new Exception("Enrollment duration");
            using (var worker = new VoiceFocus(directory, path, sample.Recording))
            {
                Wait(() => worker.Ready || worker.Failure != null);
                if (worker.Failure != null) throw worker.Failure;
                if (Array.Exists(sample.Recording, v => v != 0)) throw new Exception("Raw sample retained after enrollment");
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                worker.Reset();
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                Wait(() => worker.Pop(frame) || worker.Failure != null);
                if (worker.Failure != null) throw worker.Failure;
                if (Array.Exists(frame, v => v != 0)) throw new Exception("Nonzero history after reset");
                for (int i = 0; i < 3; i++) if (!worker.Pop(frame)) throw new Exception("Lost output");
                if (worker.Pop(frame)) throw new Exception("Unexpected extra frame");
                // Multiple complete blocks can arrive during one Unity Update.
                // Drain a partial block between bursts to exercise ring wrap.
                for (int burst = 0; burst < 3; burst++)
                {
                    int frames = burst == 0 ? 15 : burst == 1 ? 17 : 16;
                    for (int i = 0; i < 16; i++) worker.Push(frame, 60);
                    for (int i = 0; i < frames; i++)
                    {
                        Wait(() => worker.Pop(frame) || worker.Failure != null || worker.Dropped != 0);
                        if (worker.Failure != null) throw worker.Failure;
                        if (worker.Dropped != 0) throw new Exception("Dropped an in-budget capture burst");
                    }
                }
                if (worker.Pop(frame)) throw new Exception("Duplicated burst");
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                worker.Reset();
                Thread.Sleep(150);
                if (worker.Pop(frame)) throw new Exception("Late frame crossed route change");
                DiscordTests.WithFilters(worker, directory);
            }
            using (var bad = new VoiceFocus(directory, path, new float[96000]))
            {
                Wait(() => bad.Ready || bad.Failure != null);
                if (!(bad.Failure is InvalidDataException)) throw new Exception("Accepted silence");
            }
            using var model = new FocusModel(directory);
            if (!OperatingSystem.IsWindows() && File.GetUnixFileMode(path) != (UnixFileMode.UserRead | UnixFileMode.UserWrite))
                throw new Exception("Voice profile must be private");
            model.Load(path);
#if MANAGED
            if (FocusModel.ProfileName != "speaker-v1.bin") throw new Exception("Managed profile must be distinct");
            TestSpeaker(model);
#else
            // Keep the 0.9.x VoxLock tensors, CAM++ embedding and trailing digest.
            if (FocusModel.ProfileName != "voice-v1.bin" || new FileInfo(path).Length != 10152192)
                throw new Exception("Incompatible legacy profile layout");
            var input = new float[640]; var output = new float[640];
            float score = -2;
            for (int i = 0; i < 16; i++)
            {
                for (int j = 0; j < input.Length; j++) input[j] = .06f * MathF.Sin(.135f * (640*i+j));
                score = model.Process(input, output, i == 0, 60);
                if (Array.Exists(output, x => !float.IsFinite(x)) || !float.IsFinite(score)) throw new Exception("Invalid output");
            }
            if (score == -2) throw new Exception("Continuous signal never verified");
            var silence = new float[640];
            for (int i = 0; i < 16; i++) score = model.Process(silence, output, false, 60);
            if (score != -2) throw new Exception("Stale speaker decision after silence");
            for (int i = 0; i < 3; i++)
                if (model.Process(input, output, false, 60) != -2) throw new Exception("Verified a short onset against old audio");
            for (int i = 0; i < 10; i++) score = model.Process(input, output, false, 60);
            if (score == -2) throw new Exception("Verification did not resume");
            if (model.Process(input, output, false, 0) != -2) throw new Exception("Verification bypass retained a decision");
            Console.WriteLine("OK: verification expires in silence, protects short onsets and resumes during speech");
#endif
            using (var f = File.Open(path, FileMode.Open, FileAccess.ReadWrite))
            {
                int first = f.ReadByte(); f.Position = 0; f.WriteByte((byte)(first ^ 1));
            }
            try { model.Load(path); throw new Exception("Accepted corrupt profile"); } catch (InvalidDataException) { }
            File.Delete(path);
            using (var missing = new VoiceFocus(directory, path))
            {
                Wait(() => missing.Ready || missing.Failure != null);
                if (missing.Ready || !(missing.Failure is FileNotFoundException) || missing.Pop(frame))
                    throw new Exception("Missing voice profile did not block transmission");
            }
            Console.WriteLine("OK: Focus enrollment, reload, silent rejection, isolation, reset, corrupt and missing profiles");
        }
        finally { Directory.Delete(folder, true); }
    }

#if MANAGED
    static void TestSpeaker(FocusModel model)
    {
        var input = new float[640]; var output = new float[640];
        double phase = 0;
        double Run(double step, int blocks, bool reset = false)
        {
            double energy = 0;
            for (int n = 0; n < blocks; n++)
            {
                for (int j = 0; j < input.Length; j++)
                    input[j] = step == 0 ? 0 : .006f * (float)Math.Sin(phase += step);
                model.Process(input, output, reset && n == 0, 60);
                energy = 0;
                foreach (float sample in output) energy += sample*sample;
            }
            return energy;
        }
        if (Run(.135, 2, true) != 0 || !(Run(.135, 12) > .009)) throw new Exception("Quiet enrolled voice lost");
        if (!(Run(.066, 20) < .00001)) throw new Exception("Different sustained voice passed");
        if (!(Run(.135, 5) > .009)) throw new Exception("Slow speaker recovery");
        // Same fundamental, different distribution of energy across harmonics.
        for (int i = 0; i < 20; i++)
        {
            for (int j = 0; j < input.Length; j++)
            {
                phase += .135;
                input[j] = .006f * (float)(Math.Sin(phase) + Math.Sin(4*phase) + Math.Sin(7*phase));
            }
            model.Process(input, output, false, 60);
        }
        if (Array.Exists(output, v => Math.Abs(v) > .0002f)) throw new Exception("Pitch alone accepted a different timbre");
        if (!(Run(.135, 5) > .009)) throw new Exception("Slow timbre recovery");
        Run(.066, 20);
        Run(0, 9);
        if (!(Run(.135, 3) > .009)) throw new Exception("Rejection survived pause");
        Run(.066, 20);
        var noise = new Random(739);
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < input.Length; j++)
                input[j] = .0015f * (float)Math.Sin((i * input.Length + j) * .071) + .0034f * (noise.NextSingle() - .5f);
            model.Process(input, output, false, 60);
        }
        // No voiced onset yet. The noise itself should be back at normal
        // level, so the first unvoiced consonant will also get through.
        if (Array.TrueForAll(output, v => Math.Abs(v) < .001f)) throw new Exception("Rejection survived a noisy pause");
        if (!(Run(.135, 3) > .009)) throw new Exception("Word onset lost after a noisy pause");
        if (Run(0, 3, true) != 0) throw new Exception("Route carried delayed samples");
        Console.WriteLine("OK: managed focus preserves quiet voice, suppresses other pitch, recovers after switch, silence and noise");
    }
#endif
}
