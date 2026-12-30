using System;
using System.Diagnostics;
using System.Linq;
using SaltyProximityVoiceChat;

static class NoiseTests
{
    static double Db(double power) => 10 * Math.Log10(power);

    static void CheckIsolationPath(INoiseFilter neural)
    {
        var leveler = new MicLeveler { Neural = neural };
        var stereo = new float[960];
        for (int i = 0; i < stereo.Length; i += 4)
        {
            stereo[i] = .08f; stereo[i + 1] = -.02f;
            stereo[i + 2] = .12f; stereo[i + 3] = .02f;
        }
        leveler.Downmix(stereo);
        if (stereo.Take(240).Any(x => Math.Abs(x - .05f) > 1e-6f) || Math.Abs(leveler.InputRms - .05f) > 1e-6f)
            throw new Exception("Enrollment did not get raw mono");

        // Exactly the 24 kHz mono frames returned by VoiceFocus.Pop.
        var frame = new float[240];
        var pcm = new short[240];
        int lag = neural == null ? 120 : 480;
        for (int n = 0; n < 4; n++)
        {
            Array.Clear(frame);
            if (n == 0) frame[30] = .2f;
            leveler.Suppress(frame, 5);
            leveler.Level(frame, pcm, 1, false);
            if (!float.IsFinite(leveler.FilteredRms)) throw new Exception("Invalid isolated audio");
            if (n == lag / 240 ? pcm[30 + lag % 240] < 3500 : leveler.Peak > 500)
                throw new Exception("Post-isolation filter alignment");
        }
        Array.Fill(frame, .12f);
        leveler.Suppress(frame, 60);
        Array.Fill(frame, .06f);
        leveler.Suppress(frame, 0);
        if (frame.Any(x => x != .06f)) throw new Exception("Post-isolation bypass");
        for (int i = 0; i < 4; i++)
        {
            Array.Clear(frame);
            leveler.Suppress(frame, 60);
            if (frame.Any(x => x != 0)) throw new Exception("Stale isolated audio on re-enable");
        }
        leveler.Reset();
        Console.WriteLine($"OK: raw stereo downmix, post-isolation filter at 24 kHz, {lag / 24} ms, bypass and reset");
    }

    static void CheckNeural()
    {
        string directory = System.IO.Path.Combine(AppContext.BaseDirectory, "../../../../dist/BepInEx/plugins/SaltyProximityVoiceChat");
        using var neural = FocusModel.CreateFilter(directory);
        CheckIsolationPath(neural);
        if (!FocusModel.HasNeuralFilter)
        {
            if (neural != null) throw new Exception("Unexpected native audio dependency");
            return;
        }
        var leveler = new MicLeveler { Neural = neural };
        var frame = new float[480];
        var stereo = new float[960];
        var pcm = new short[240];
        var random = new Random(231);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        double input = 0, output = 0;
        long before = 0;
        for (int n = 0; n < 1100; n++)
        {
            if (n == 100) { watch.Restart(); before = GC.GetAllocatedBytesForCurrentThread(); }
            for (int i = 0; i < frame.Length; i++) frame[i] = (float)(random.NextDouble() - .5) * .03f;
            leveler.Process(frame, pcm, 1, false, 60);
            if (n >= 100)
            {
                input += leveler.InputRms * leveler.InputRms;
                output += leveler.FilteredRms * leveler.FilteredRms;
            }
        }
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        watch.Stop();
        double db = Db(output / input);
        if (!(db < -20) || bytes != 0) throw new Exception($"RNNoise: {db} dB, {bytes} B");
        leveler.Reset();
        Array.Fill(stereo, .05f);
        for (int n = 0; n < 3; n++)
        {
            if (n != 0) Array.Clear(stereo);
            leveler.Process(stereo, pcm, 1, false, 5);
            // The overlapping analysis window can produce faint pre-ringing.
            if (n < 2 ? leveler.Peak > 32 : leveler.Peak < 500) throw new Exception("RNNoise alignment or route reset");
        }
        Array.Fill(frame, .1f);
        leveler.Process(frame, pcm, 1, false, 60);
        Array.Fill(frame, .1f);
        leveler.Process(frame, pcm, 1, false, 0);
        if (leveler.Peak < 3000) throw new Exception("RNNoise bypass");
        Array.Clear(frame);
        for (int i = 0; i < 4; i++)
        {
            leveler.Process(frame, pcm, 1, false, 60);
            if (leveler.Peak != 0) throw new Exception("RNNoise stale samples after bypass");
        }
        Console.WriteLine($"OK: RNNoise stereo, reset, bypass, 20 ms, hiss {db:F1} dB; {watch.Elapsed.TotalMilliseconds:F1} us/10 ms, {bytes} B allocated");
    }

    static void CheckTransientAndVowel()
    {
        // Feed the same 1 s room tone before a key strike, a sustained
        // vowel-like sound and a new single-frequency background noise.
        var filter = new NoiseSuppressor();
        var block = new float[240];
        foreach (string kind in new[] { "key", "vowel", "hum" })
        {
            filter.Reset();
            var random = new Random(421);
            double input = 0, output = 0, phase = 0;
            for (int frame = 0; frame < 300; frame++)
            {
                for (int i = 0; i < block.Length; i++)
                {
                    int n = (frame - 100) * block.Length + i;
                    double t = n / 24000.0;
                    double value = .002 * (random.NextDouble() - .5);
                    if (n >= 0)
                    {
                        if (kind == "key" && n >= 73 && n < 1200)
                            value += .1 * (random.NextDouble() - .5) * Math.Exp(-(n - 73) / 130.0);
                        if (kind == "hum") value += .012 * Math.Sin(2 * Math.PI * 200 * t);
                        if (kind == "vowel")
                        {
                            phase += 2 * Math.PI * (170 + 5 * Math.Sin(8 * Math.PI * t)) / 24000;
                            value += .012 * Math.Sin(phase) + .005 * Math.Sin(3 * phase) + .003 * Math.Sin(5 * phase);
                        }
                    }
                    block[i] = (float)value;
                }
                bool measure = kind == "key" ? frame >= 100 && frame < 106 : frame >= 230 && frame < 280;
                if (measure) foreach (float sample in block) input += sample * sample;
                filter.Process(block, 60);
                if (measure) foreach (float sample in block) output += sample * sample;
            }
            double delta = Db(output / input);
            Console.WriteLine($"  Filter 60%: {kind} {delta:F1} dB");
            if (!(kind == "vowel" ? delta > -2 && delta < 1 : delta < -10))
                throw new Exception($"Unexpected {kind} level after suppression");
        }
    }

    public static void Run()
    {
        CheckNeural();
        var filter = new NoiseSuppressor();
        float[] block = new float[240];
        block[0] = .7f;
        filter.Process(block, 0);
        if (block[0] != .7f || block.Skip(1).Any(x => x != 0)) throw new Exception("Filter bypass");
        filter.Process(block, 60);
        if (Array.IndexOf(block, block.Max()) != 120) throw new Exception("Unexpected suppressor delay");
        Array.Fill(block, .4f);
        filter.Process(block, 60);
        filter.Reset();
        Array.Clear(block);
        filter.Process(block, 60);
        if (block.Any(x => x != 0)) throw new Exception("Old audio after route change");
        // A quiet voice may start immediately after push-to-talk, without
        // room tone to train on. A changing pitch should survive the startup.
        filter.Reset();
        double phaseRad = 0, clean = 0, processed = 0;
        for (int frame = 0; frame < 35; frame++)
        {
            for (int i = 0; i < block.Length; i++)
            {
                phaseRad += 2 * Math.PI * (165 + frame * 1.5) / 24000;
                block[i] = (float)(.006 * Math.Sin(phaseRad) + .003 * Math.Sin(3 * phaseRad));
                clean += block[i] * block[i];
            }
            filter.Process(block, 60);
            foreach (float sample in block) processed += sample * sample;
        }
        if (!(Db(processed / clean) > -2)) throw new Exception("Quiet push-to-talk onset attenuated");
        Array.Fill(block, .25f);
        filter.Process(block, 0);
        if (block.Any(x => x != .25f)) throw new Exception("Live bypass changed samples");
        Array.Clear(block);
        filter.Process(block, 60);
        if (block.Any(x => x != 0)) throw new Exception("Stale samples on re-enable");

        foreach (int strength in new[] { 30, 60, 100 })
        {
            filter.Reset();
            var random = new Random(608);
            double input = 0, output = 0, voiceIn = 0, voiceOut = 0, noiseIn = 0, noiseOut = 0;
            // Steady fan hum + hiss, then three quiet, voiced bursts over that noise.
            for (int frame = 0; frame < 360; frame++)
            {
                bool speaking = frame >= 180 && frame % 60 < 36;
                for (int i = 0; i < 240; i++)
                {
                    int n = frame * 240 + i;
                    double phase = 2 * Math.PI * n / 24000;
                    double background = .003 * Math.Sin(200 * phase) + .008 * (random.NextDouble() - .5);
                    double voice = speaking ? .009 * Math.Sin(700 * phase) + .005 * Math.Sin(1400 * phase) : 0;
                    block[i] = (float)(background + voice);
                    if (frame >= 100 && frame < 180) input += background * background;
                    if (speaking && frame % 60 >= 2)
                    {
                        voiceIn += block[i] * Math.Sin(700 * phase);
                        noiseIn += block[i] * Math.Sin(200 * phase);
                    }
                }
                filter.Process(block, strength);
                for (int i = 0; i < 240; i++)
                {
                    if (!float.IsFinite(block[i])) throw new Exception("Invalid filter output");
                    if (frame >= 100 && frame < 180) output += block[i] * block[i];
                    if (speaking && frame % 60 >= 2)
                    {
                        double phase = 2 * Math.PI * (frame * 240 + i - 120) / 24000;
                        voiceOut += block[i] * Math.Sin(700 * phase);
                        noiseOut += block[i] * Math.Sin(200 * phase);
                    }
                }
            }
            double backgroundDb = Db(output / input), activeDb = 2 * Db(noiseOut / noiseIn), voiceDb = 2 * Db(voiceOut / voiceIn);
            Console.WriteLine($"  Filter {strength}%: background {backgroundDb:F1} dB, hum under voice {activeDb:F1} dB, speech harmonic {voiceDb:F1} dB");
            if (!(backgroundDb < -.15 * strength && activeDb < -.1 * strength && voiceDb > -2 && voiceDb < 1))
                throw new Exception("Noise reduction or speech preservation");
        }

        CheckTransientAndVowel();
        var leveler = new MicLeveler();
        var calibration = new Calibration();
        var gate = new Speech();
        var pcm = new short[240];
        var raw = new float[480];
        for (int frame = 0; frame < 280; frame++)
        {
            for (int i = 0; i < raw.Length; i++)
                raw[i] = .004f * (float)Math.Sin(2 * Math.PI * 200 * i / 48000);
            leveler.Process(raw, pcm, 4, true, 60);
            calibration.Add(leveler.FilteredRms * 4, true);
            if (frame >= 250 && (gate.Evaluate(leveler.FilteredRms * 4, true, -41, 250) || leveler.Multiplier > 4.01f))
                throw new Exception("Stationary noise triggered voice or automatic gain");
        }
        if (calibration.Threshold() > -40) throw new Exception($"Calibration dominated by startup noise: {calibration.Threshold()}");
        for (int i = 0; i < raw.Length; i++) raw[i] = .014f * (float)Math.Sin(2 * Math.PI * 700 * i / 48000);
        leveler.Process(raw, pcm, 4, true, 60);
        if (!gate.Evaluate(leveler.FilteredRms * 4, true, -41, 250)) throw new Exception("Missed speech onset");

        const int frames = 4000;
        var watch = Stopwatch.StartNew();
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < frames; i++)
        {
            Array.Copy(raw, block, block.Length);
            filter.Process(block, 60);
        }
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        watch.Stop();
        if (bytes != 0) throw new Exception($"Suppressor allocated {bytes} bytes");
        Console.WriteLine($"OK: bypass, 5 ms delay, route reset, noise, gate and calibration; {watch.Elapsed.TotalMicroseconds/frames:F1} us/10 ms frame, {bytes} B allocated");
    }
}
