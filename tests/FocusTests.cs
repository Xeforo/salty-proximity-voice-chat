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
        string path = Path.Combine(folder, "voice-v1.bin");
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
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                worker.Reset();
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                Wait(() => worker.Pop(frame) || worker.Failure != null);
                if (worker.Failure != null) throw worker.Failure;
                if (Array.Exists(frame, v => v != 0)) throw new Exception("Nonzero history after reset");
                for (int i = 0; i < 3; i++) if (!worker.Pop(frame)) throw new Exception("Lost output");
                if (worker.Pop(frame)) throw new Exception("Unexpected extra frame");
                for (int i = 0; i < 4; i++) worker.Push(frame, 60);
                worker.Reset();
                Thread.Sleep(150);
                if (worker.Pop(frame)) throw new Exception("Late frame crossed route change");
            }
            using (var bad = new VoiceFocus(directory, path, new float[96000]))
            {
                Wait(() => bad.Ready || bad.Failure != null);
                if (!(bad.Failure is InvalidDataException)) throw new Exception("Accepted silence");
            }
            using var model = new FocusModel(directory);
            model.Load(path);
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
            using (var f = File.Open(path, FileMode.Open, FileAccess.ReadWrite))
            {
                int first = f.ReadByte(); f.Position = 0; f.WriteByte((byte)(first ^ 1));
            }
            try { model.Load(path); throw new Exception("Accepted corrupt profile"); } catch (InvalidDataException) { }
            Console.WriteLine("OK: Focus enrollment, local reload, silent rejection, isolation, verification, reset and corruption");
        }
        finally { Directory.Delete(folder, true); }
    }
}
