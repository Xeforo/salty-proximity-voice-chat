using System;
using System.Reflection;
using System.IO;
using System.Linq;
using Concentus.Structs;
using Concentus.Enums;
using SaltyProximityVoiceChat;

using (var bridge = new DiscordInput(new byte[32], 0))
{
    var stereo = OpusEncoder.Create(48000, 2, OpusApplication.OPUS_APPLICATION_VOIP);
    short[] tone = Enumerable.Range(0, 1920).Select(n => (short)(8000 * Math.Sin((n / 2) * .06))).ToArray();
    var bytes = new byte[1275];
    int size = stereo.Encode(tone, 0, 960, bytes, 0, bytes.Length);
    var fixture = Path.Combine(AppContext.BaseDirectory, "../../../bridge-fixture.mjs");
    using var node = System.Diagnostics.Process.Start("node", $"\"{fixture}\" {bridge.Port} {Convert.ToBase64String(bytes, 0, size)}");
    var frame = new float[240];
    int count = 0;
    var timer = System.Diagnostics.Stopwatch.StartNew();
    do {
        int budget = 32;
        while (bridge.Read(frame, ref budget, false, out _)) count++;
        System.Threading.Thread.Sleep(1);
    } while ((!node.HasExited || timer.ElapsedMilliseconds < 150) && timer.ElapsedMilliseconds < 3000);
    if (!node.HasExited || node.ExitCode != 0 || count != 2 || !bridge.Connected || frame.Max() < .02f)
        throw new Exception($"Discord bridge: got {count} frames");
    using var next = System.Diagnostics.Process.Start("node", $"\"{fixture}\" {bridge.Port} {Convert.ToBase64String(bytes, 0, size)}");
    next.WaitForExit();
    int remaining = 32;
    if (!bridge.Read(frame, ref remaining, true, out bool tonePacket) || !tonePacket) throw new Exception("Missing route test packet");
    bridge.Reset();
    if (bridge.Read(frame, ref remaining, false, out _)) throw new Exception("Buffered Discord speech leaked after route change");
    Console.WriteLine("OK: Opus stereo 48 kHz -> Node -> two PCM frames; stale, preview, duplicate and wrong key rejected");
}
DiscordTests.Run();
var language = new VoiceLanguage();
var resources = typeof(VoiceLanguage).Assembly.GetManifestResourceNames().Where(n => n.StartsWith("voice.")).ToArray();
if (resources.Length != 36) throw new Exception("Missing languages");
foreach (string resource in resources)
{
    var name = resource.Substring(6);
    language.Select(name);
    if (language.Select(name) || language["Left"] == language["Right"]) throw new Exception(name);
    foreach (string key in new[] { "Wait", "Result" })
    {
        string rendered = language.Format(key, "12345");
        if (rendered.Split("12345").Length != 2 || rendered.Contains('{') || rendered.Contains('}'))
            throw new Exception($"{name}: invalid format for {key}");
    }
}
language.Select("Russian");
if (language["Title"] != "Голосовой чат" || language.Number(2.5f, "0.0") != "2,5" || language.Number(1f, "0.0") != "1,0")
    throw new Exception("Russian language and decimal separator");
language.Select("Turkish");
if (!language.Percent(400).StartsWith('%')) throw new Exception("Turkish percent placement");
language.Select("Unknown");
if (language["Title"] != "Voice chat" || language.Number(2.5f, "0.0") != "2.5") throw new Exception("English fallback");
Console.WriteLine("OK: 36 embedded languages, switching, fallback, timed notices, thresholds and numeric formats");
ServerTests.Run();
GraveTests.Run();
var encoder = OpusEncoder.Create(24000, 1, OpusApplication.OPUS_APPLICATION_RESTRICTED_LOWDELAY);
encoder.Bitrate = 40000;
encoder.Complexity = 5;
var decoder = OpusDecoder.Create(24000, 1);
encoder.ResetState();
string root = Path.Combine(Path.GetTempPath(), "salty-smoke-" + Guid.NewGuid().ToString("N"));
var log = new Diagnostics(root);
log.Log("config", 0, 2500, 100, 30, 48000, 512, 4, "test");
var playback = new Playback();
playback.Configure(48000, 30, true);
var mix = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
    .CreateDelegate<Action<float[], int>>(playback);
short[] pcm = new short[240], decoded = new short[240];
byte[] packet = new byte[256];
float[] output = new float[960];
double energy = 0;
for (int frame = 0; frame < 300; frame++)
{
    for (int i = 0; i < pcm.Length; i++) pcm[i] = (short)(12000 * Math.Sin((frame * 240 + i) * 0.06));
    packet[0] = 83;
    int size = encoder.Encode(pcm, 0, 240, packet, 6, 250);
    if (size <= 0 || packet[0] != 83) throw new Exception("Encoder");
    bool loss = frame % 50 == 49;
    log.Log("tx", 1, frame, size + 6, 1, 25);
    if (!loss) log.Log("rx", 1, frame, size + 6, 4000, frame * 10000);
    int length = decoder.Decode(loss ? null : packet, loss ? 0 : 6, loss ? 0 : size, decoded, 0, 240, false);
    if (length != 240) throw new Exception("Decode");
    playback.Push(decoded, frame == 0);
    mix(output, 2);
    for (int i = 0; i < output.Length; i += 2)
    {
        if (output[i] != output[i+1] || frame < 2 && output[i] != 0) throw new Exception("Mixer");
        energy += output[i] * output[i];
    }
}
if (energy < 100) throw new Exception("Silent");
for (int i = 0; i < 3; i++) mix(output, 2);
if (Array.Exists(output, x => x != 0)) throw new Exception("Underrun");
Console.WriteLine("OK: 300 frames, 6 lost, 24 to 48 kHz, stereo, prebuffer and underrun");
playback.Report(log, 1);
log.Dispose();
if (log.Failure != null) throw new Exception(log.Failure);
var events = File.ReadAllLines(Path.Combine(log.DirectoryPath, "events-0001.csv"));
if (events.Length != 602 || !events.Last().Contains(",end,") || !events.Any(line => line.Contains(",mix,1,303,144000,")) ||
    !events.Any(line => line.Contains(",stereo,1,2,0,0,")))
    throw new Exception("Missing telemetry: " + events.Length);
if (!File.ReadAllText(Path.Combine(log.DirectoryPath, "summary.txt")).Contains("tx_accepted=300 tx_failed=0 rx=294"))
    throw new Exception("Summary");
Console.WriteLine("Session: " + log.DirectoryPath);
var broken = new Diagnostics(Path.Combine(log.DirectoryPath, "summary.txt"));
broken.Dispose();
if (broken.Failure == null) throw new Exception("I/O error not reported");
Console.WriteLine("OK: log drain, mixer stats, summary, I/O failure isolation");
var rotated = new Diagnostics(Path.Combine(root, "rotation"), 512);
for (int part = 1; part <= 3; part++)
{
    for (int i = 0; i < 50; i++) rotated.Log("update", a: 16000, b: 200);
    if (!System.Threading.SpinWait.SpinUntil(() => File.Exists(Path.Combine(rotated.DirectoryPath, $"events-{part + 1:D4}.csv")), 3000))
        throw new Exception("Rotation timeout " + rotated.Failure);
}
rotated.Dispose();
if (rotated.Failure != null || Directory.GetFiles(rotated.DirectoryPath, "events-*.csv").Length != 2 ||
    !File.ReadAllText(Path.Combine(rotated.DirectoryPath, "summary.txt")).Contains("records=150 "))
    throw new Exception("Rotation accounting");
Console.WriteLine("OK: CSV rotation and cumulative summary");

var speech = new Speech();
if (speech.Evaluate(.001, true, -40, 250)) throw new Exception("Background noise");
if (!speech.Evaluate(.02, true, -40, 250)) throw new Exception("Speech onset");
for (int i = 0; i < 25; i++)
    if (!speech.Evaluate(0, true, -40, 250)) throw new Exception("Gate cut off early");
if (speech.Evaluate(0, true, -40, 250)) throw new Exception("Gate stuck open");
speech.Reset();
if (speech.Open || speech.Level != -80 || !speech.Evaluate(0, false, -40, 250)) throw new Exception("PTT");
foreach (Mode m in Enum.GetValues<Mode>())
{
    if (Speech.WantsMic(m, true, true, false, false, 1) || Speech.WantsMic(m, true, true, true, true, 1) ||
        Speech.WantsMic(m, true, true, true, false, 0)) throw new Exception("Privacy guard: " + m);
    if (!Speech.WantsMic(m, true, true, true, false, 1)) throw new Exception("Activation: " + m);
    if (Speech.WantsMic(m, false, false, true, false, 1) != (m == Mode.Voice || m == Mode.Open)) throw new Exception("Idle: " + m);
}
Console.WriteLine("OK: four transmit modes, threshold, release, privacy and reset");
var calibration = new Calibration();
for (int n = 0; n < 250; n++) calibration.Add(n % 20 == 0 ? 1 : .001);
if (calibration.Remaining != 0 || calibration.Threshold() != -50) throw new Exception("Calibration");
playback.Gain = 2;
Array.Fill(pcm, (short)25000);
for (int i = 0; i < 3; i++) playback.Push(pcm, i == 0);
mix(output, 2);
if (output.Any(x => x < 0 || x >= 1) || output[0] != 0 || output[900] < .91f) throw new Exception("Gain or fade");
mix(output, 2);
if (output[900] < .95f) throw new Exception("Gain ramp");
Console.WriteLine("OK: calibration ignores peaks, playback gain limited, fade-in");
var leveler = new MicLeveler();
var raw = new float[480];
var autoPcm = new short[240];
void InputFrame(float amplitude, float gain, bool automatic = true)
{
    for (int i = 0; i < raw.Length; i++) raw[i] = amplitude * (float)Math.Sin(2 * Math.PI * 500 * i / 48000);
    leveler.Process(raw, autoPcm, gain, automatic);
}
foreach (float gain in new[] { 1f, 4f })
{
    leveler.Reset();
    InputFrame(.001f, gain);
    if (leveler.Multiplier != gain) throw new Exception("Room noise amplified");
    for (int i = 0; i < 40; i++) InputFrame(.016f, gain);
    float boost = leveler.OutputRms / (leveler.InputRms * 32767 * gain);
    if (boost < (gain == 1 ? 7 : 2.8) || leveler.Over != 0) throw new Exception("Quiet speech level");
    Console.WriteLine($"  Mic {gain*100}%: soft 500 Hz tone +{20*Math.Log10(boost):F1} dB");
    Array.Fill(raw, .95f);
    leveler.Process(raw, autoPcm, gain, true);
    if (leveler.Peak > 29000 || leveler.Over != 0 || autoPcm[0] < 1000) throw new Exception("Sudden peak");
    for (int i = 0; i < 50; i++) InputFrame(.85f, gain);
    if (leveler.OutputRms > 5200 || leveler.OutputRms < 4600 || leveler.Over != 0) throw new Exception("Loud speech compression");
    for (int i = 0; i < 100; i++) InputFrame(.001f, gain);
    if (Math.Abs(leveler.Multiplier - gain) > .005f) throw new Exception("Return to noise floor");
    InputFrame(.016f, gain, false);
    if (Math.Abs(leveler.OutputRms - leveler.InputRms * gain * 32767) > 1) throw new Exception("Manual gain");
}
leveler.Reset();
float[] twoChannel = new float[960];
for (int i = 0; i < twoChannel.Length; i += 4) twoChannel[i] = .04f;
leveler.Process(twoChannel, autoPcm, 1, false);
if (autoPcm.Any(x => x != 327)) throw new Exception("Stereo mic downmix");
Console.WriteLine("OK: mic leveling, first-sample peak control, noise floor, manual bypass and stereo mic");
NoiseTests.Run();
FocusTests.Run();
foreach (int radius in new[] { 3, 60, 120, 240 })
{
    float previous = 1;
    for (int i = 0; i <= radius * 10 + 1; i++)
    {
        float v = Acoustics.Falloff(i * .1f, 2, radius);
        if (!float.IsFinite(v) || v > previous || v < 0 || (i <= 20 && v != 1) || (v > 0) != (i < radius * 10))
            throw new Exception($"Distance: {i/10f} m, radius {radius}");
        previous = v;
    }
    if (radius >= 60 && (Acoustics.Falloff(radius / 2, 3, radius) < .25f || Acoustics.Cutoff(0, radius / 2, false, radius) < 10000))
        throw new Exception("Voice too faint or muffled halfway through extended range");
}
float wood = Acoustics.Obstruction(.53f, 0, 0), stone = Acoustics.Obstruction(.22f, 0, 0);
float gap = Acoustics.Obstruction(.53f, 2, .5f);
if (!(gap < wood && wood < stone && stone < Acoustics.Obstruction(.22f * .53f, 0, 0))) throw new Exception("Layers");
if (Acoustics.Cutoff(0, 2, true) >= Acoustics.Cutoff(wood, 5, false)) throw new Exception("Water");
double Energy(float hz, float obstruction)
{
    var room = new RoomSound(48000);
    room.Set(Acoustics.Cutoff(obstruction, 5, false), 0);
    double sum = 0;
    for (int i = 0; i < 24000; i++)
    {
        float sample = room.Process((float)Math.Sin(2 * Math.PI * hz * i / 48000), out _, out _);
        if (i >= 12000) sum += sample * sample;
    }
    return sum;
}
float stacked = Acoustics.Obstruction(.055f, 0, 0);
if (Acoustics.Gain(0, false) != 1 || Acoustics.Gain(stacked, false) < .50f || Acoustics.Gain(wood, false) < .75f ||
    Acoustics.Gain(wood, false) <= Acoustics.Gain(stone, false) || Acoustics.Gain(stone, false) <= Acoustics.Gain(stacked, false) ||
    Acoustics.Gain(stacked, true) >= Acoustics.Gain(stacked, false)) throw new Exception("Wall gain");
if (Energy(6000, wood) > .27 * Energy(6000, 0) || Energy(300, wood) < .95 * Energy(300, 0) ||
    Energy(2000, wood) < .75 * Energy(2000, 0) || Energy(2000, stacked) < .50 * Energy(2000, 0) ||
    Energy(6000, stone) >= Energy(6000, wood) || Acoustics.Cutoff(stacked, 30, false) < 2800)
    throw new Exception("Wall intelligibility");
foreach (float o in new[] { wood, stone, stacked })
    Console.WriteLine($"  Wall: {100*Acoustics.Gain(o, false):F1}% gain, {Acoustics.Cutoff(o, 5, false):F0} Hz at 5 m");
var impulse = new RoomSound(48000);
impulse.Set(20000, .32f);
for (int i = 0; i < 10000; i++) impulse.Process(0, out _, out _);
if (impulse.Process(1, out _, out _) < .8f) throw new Exception("Direct sound");
float echo = 0;
for (int i = 1; i < 48000; i++)
{
    impulse.Process(0, out float l, out float r);
    float sample = Math.Max(Math.Abs(l), Math.Abs(r));
    if (i > 500) echo = Math.Max(sample, echo);
    if (i > 45000 && sample > .0001f) throw new Exception("Unstable reverb");
}
if (echo < .02f) throw new Exception("Missing reflections");
Console.WriteLine("OK: range, gaps, layered barriers, water, spectral attenuation, direct sound and reflection decay");
var burst = new Playback();
burst.Configure(48000, 30);
var render = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
    .CreateDelegate<Action<float[], int>>(burst);
var block = new float[1024];
for (int i = 0; i < 3; i++) burst.Push(pcm, i == 0);
render(block, 1);
render(block, 1);
if (block[50] == 0 || block.Last() != 0) throw new Exception("Partial callback");
for (int i = 0; i < 3; i++) burst.Push(pcm, false);
render(block, 1);
if (block.Any(x => x != 0)) throw new Exception("Rebuffer threshold");
burst.Push(pcm, false);
render(block, 1);
if (block[100] == 0) throw new Exception("Rebuffer");
for (int i = 0; i < 3; i++) burst.Push(pcm, i == 0);
render(block, 1);
if (block[100] == 0) throw new Exception("Delay reset");
Console.WriteLine("OK: 1024-sample DSP block, partial callback, adaptive headroom and reset");

var shortBurst = new Playback();
shortBurst.Configure(48000, 30);
var renderShort = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
    .CreateDelegate<Action<float[], int>>(shortBurst);
var tenMs = new float[480];
shortBurst.Push(pcm, true);
for (int i = 0; i < 3; i++)
{
    renderShort(tenMs, 1);
    if (tenMs.Any(x => x != 0)) throw new Exception("Prebuffer ended early");
}
renderShort(tenMs, 1);
if (tenMs[200] == 0) throw new Exception("Short burst stranded");
// Three frames already buffered, then 160 ms of speech arrive in one update.
// An alternating signal catches both lost onsets and shifted frame boundaries.
var gapFrame = new short[240];
for (int batch = 0; batch < 3; batch++)
{
    for (int i = 0; i < 19; i++) shortBurst.Push(i % 2 == 0 ? pcm : gapFrame, i == 0);
    for (int i = 0; i < 19; i++)
    {
        renderShort(tenMs, 1);
        if ((Math.Abs(tenMs[200]) > .1f) != (i % 2 == 0)) throw new Exception("Trimmed or shifted capture batch");
    }
}
// An unbounded backlog would make the voice increasingly late.
for (int i = 0; i < 100; i++) shortBurst.Push(i < 60 ? pcm : gapFrame, i == 0);
renderShort(tenMs, 1);
if (tenMs[200] != 0) throw new Exception("Stale speech after extended stall");
Console.WriteLine("OK: short burst timeout, 160 ms capture batches, ring wrap and stale speech trimming");

// Render a steady source, using the same game-thread gain and audio-thread callback as in Valheim.
var walk = new Playback();
walk.Configure(48000, 30);
var listen = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
    .CreateDelegate<Action<float[], int>>(walk);
Array.Fill(pcm, (short)16384);
walk.Push(pcm, true);
walk.Push(pcm, false);
float lastSample = .5f;
foreach (float metres in new float[] { 3, 30, 40, 45, 50, 55, 59, 60, 61 })
{
    float level = Acoustics.Falloff(metres, 3, 60);
    walk.Gain = level;
    for (int j = 0; j < 4; j++)
    {
        walk.Push(pcm, false);
        listen(output, 2);
        for (int i = 0; i < output.Length; i += 2)
        {
            if (metres > 3 && (lastSample < output[i] || lastSample - output[i] > .0005f)) throw new Exception("Discontinuous level");
            lastSample = output[i];
        }
    }
    if (Math.Abs(lastSample - .5f * level) > .00001f || metres >= 60 && lastSample != 0 || metres == 55 && level > .01f)
        throw new Exception("Output did not follow falloff");
    Console.WriteLine($"  {metres} m: {lastSample * 200:F4}%");
}
Console.WriteLine("OK: smooth distance fade in the actual mixer callback");

var call = new ShoutWindow();
if (call.Update(1, true, true, false) || call.Update(2, true, false, true) || !call.Update(3, true, true, true)) throw new Exception("Call activation");
for (int f = 0; f < 1000; f++) if (!call.TakeFrame(3 + f * .01f)) throw new Exception("Short call");
if (call.TakeFrame(12.999f) || call.Update(13, true, false, true) || call.Update(62.99f, true, true, true) ||
    call.Update(63, true, false, true) || !call.Update(63, true, true, true)) throw new Exception("Call cooldown");
if (call.TakeFrame(73) || call.Update(73, true, false, true)) throw new Exception("Call time cap");
if (!call.Update(123, true, true, true) || call.Update(124, false, false, true) || call.TakeFrame(124) ||
    call.Update(125, true, true, true) || !call.Update(183, true, true, true) || call.Update(184, true, false, false) || call.TakeFrame(184))
    throw new Exception("Call release or mute");
var incomingCall = new IncomingShout();
if (!incomingCall.Accept(1, 65535, 3) || !incomingCall.Accept(1.02f, 1, 5) || incomingCall.Accept(1.03f, 1, 5) ||
    incomingCall.Accept(1.04f, 0, 4) || incomingCall.Accept(1.1f, 2, 0) || incomingCall.Accept(11, 996, 1000) ||
    incomingCall.Accept(12, 995, 999) || incomingCall.Accept(58, 997, 0) || !incomingCall.Accept(61, 998, 0))
    throw new Exception("Receiver call limit");
Console.WriteLine("OK: explicit press, 10 s / 1000 frames, release, mute, 60 s cooldown, loss, reordering and wrap");

packet[1] = 80; packet[2] = 67; packet[3] = Wire.Hello; packet[4] = 60;
if (!Wire.Valid(packet, 5) || Wire.Valid(packet, 4) || Wire.Valid(packet, 6)) throw new Exception("Hello length");
for (int metres = 0; metres <= byte.MaxValue; metres++)
{
    packet[4] = (byte)metres;
    if (Wire.Valid(packet, 5) != (metres >= 3 && metres <= 240)) throw new Exception("Hello range");
}
packet[3] = Wire.Shout;
Wire.Write(packet, 4, 65535);
Wire.Write(packet, 6, 999);
Wire.Position(packet, 8, -10234); Wire.Position(packet, 10, 112); Wire.Position(packet, 12, 8500);
encoder.ResetState(); decoder.ResetState();
int encoded = encoder.Encode(pcm, 0, pcm.Length, packet, Wire.ShoutSize, packet.Length - Wire.ShoutSize);
if (!Wire.Valid(packet, encoded + Wire.ShoutSize) || Wire.Valid(packet, Wire.ShoutSize) || Wire.Read(packet, 4) != 65535 ||
    Wire.Read(packet, 6) != 999 || Math.Abs(Wire.Position(packet, 8) + 10234) > 4 || Wire.Position(packet, 10) != 112 ||
    Math.Abs(Wire.Position(packet, 12) - 8500) > 4 || decoder.Decode(packet, Wire.ShoutSize, encoded, decoded, 0, 240, false) != 240)
    throw new Exception("Shout wire format");
Wire.Write(packet, 6, 1000);
if (Wire.Valid(packet, encoded + Wire.ShoutSize)) throw new Exception("Shout length");
packet[3] = Wire.Local;
if (!Wire.Valid(packet, 7) || Wire.Valid(packet, 6)) throw new Exception("Local voice header");
if (Wire.InRange(false, 0, 7, 6) || !Wire.InRange(true, 0, 7, 6) || !Wire.InRange(false, .01f, 7, 6) ||
    Wire.InRange(true, 1, 7, 7) || Wire.InRange(false, 1, 7, 8)) throw new Exception("Listener routing");
Console.WriteLine("OK: hello radius, local and shout packets, distant coordinates and Opus roundtrip");

foreach (int rate in new[] { 44100, 48000 })
{
    var distant = new RoomSound(rate, true);
    distant.Set(2800, .75f);
    for (int i = 0; i < rate; i++) distant.Process(0, out _, out _);
    if (distant.Process(1, out _, out _) < .02f) throw new Exception("No direct call");
    float[] peaks = new float[3];
    int[] delays = { 163, 297, 479 };
    for (int i = 1; i < rate * 3; i++)
    {
        distant.Process(0, out float l, out float r);
        float sample = Math.Abs(l);
        if (!float.IsFinite(r) || i > rate * 2 && Math.Abs(r) > .0001f) throw new Exception("Right echo decay");
        if (!float.IsFinite(sample) || i > rate * 2 && sample > .0001f) throw new Exception("Call echo decay");
        for (int k = 0; k < peaks.Length; k++)
            if (i >= rate * delays[k] / 1000 && i < rate * delays[k] / 1000 + 100) peaks[k] = Math.Max(peaks[k], sample);
    }
    if (peaks.Min() < .005f || peaks[0] <= peaks[1] || peaks[1] <= peaks[2]) throw new Exception("No distant echoes");
}
Console.WriteLine("OK: call DSP, direct signal, three diminishing echoes and stable decay at 44.1/48 kHz");

float open = Acoustics.Reflections(false, false, 0, 3, .8f);
float rocks = Acoustics.Reflections(false, false, .6f, 3, .8f);
float house = Acoustics.Reflections(false, true, 1, 3, .8f);
float dungeon = Acoustics.Reflections(true, true, 1, 3, .8f);
if (!(0 < open && open < rocks && rocks < house && house < dungeon) || Acoustics.Reflections(true, true, 1, 3, 0) != 0)
    throw new Exception("Room scale");

// Measure an impulse through the actual interleaved Unity callback, including
// reflected sound after the last decoded frame and mono-device fallback.
foreach (int rate in new[] { 44100, 48000 })
{
    float[] Probe(float pan, float rear = 0, float room = 0, int channels = 2, bool shout = false)
    {
        var p = new Playback();
        p.Configure(rate, 10, false, shout);
        p.Environment(20000, room, pan, rear);
        var cb = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
            .CreateDelegate<Action<float[], int>>(p);
        var src = new short[240];
        var part = new float[channels * rate / 100];
        for (int k = 0; k < 15; k++) { p.Push(src, k == 0); cb(part, channels); }
        src[120] = 15000;
        p.Push(src, false);
        var result = new float[rate * channels];
        for (int k = 0; k < 100; k++) { cb(part, channels); part.CopyTo(result, k * part.Length); }
        if (result.Any(v => !float.IsFinite(v) || Math.Abs(v) >= 1)) throw new Exception("Output range");
        return result;
    }
    float[] front = Probe(0), left = Probe(-1), right = Probe(1), back = Probe(0, 1), mono = Probe(-1, channels: 1);
    int start = Array.FindIndex(front, x => x > .001f) / 2;
    int nearEar = Array.FindIndex(left, x => x > .001f) / 2;
    int farEar = Enumerable.Range(0, rate).First(i => left[2*i+1] > .001f);
    if (nearEar != start || Math.Abs((farEar - nearEar) - rate * .00063) > 1.5 || back.Max() >= front.Max() * .75f)
        throw new Exception("Ear delay or rear coloration");
    double nearEnergy = 0, farEnergy = 0;
    for (int i = 0; i < rate; i++)
    {
        if (left[2*i] != right[2*i+1] || left[2*i+1] != right[2*i] || front[2*i] != mono[i] || front[2*i+1] != mono[i])
            throw new Exception("Stereo symmetry or mono output");
        nearEnergy += left[2*i]*left[2*i]; farEnergy += left[2*i+1]*left[2*i+1];
    }
    if (farEnergy == 0 || nearEnergy < 9 * farEnergy) throw new Exception("Weak lateral cues");
    double Tail(float[] data, int channel) => Enumerable.Range(rate/100, rate-rate/100).Sum(i => Math.Abs(data[2*i+channel]));
    float[] outdoors = Probe(0, room: open), inside = Probe(0, room: house), cave = Probe(0, room: dungeon);
    if (!(Tail(front,0) == 0 && Tail(outdoors,0) > 0 && Tail(inside,0) > Tail(outdoors,0) && Tail(cave,0) > Tail(inside,0)))
        throw new Exception("Room response");
    foreach (bool isCall in new[] { false, true })
    {
        float[] data = isCall ? Probe(-1, room: .75f, shout: true) : inside;
        int FirstReflection(int ear) => Enumerable.Range(rate/100, rate/2).First(i => Math.Abs(data[2*i+ear]) > .001f) - start;
        if (FirstReflection(0) != rate*(isCall ? 163 : 13)/1000 || FirstReflection(1) <= FirstReflection(0))
            throw new Exception("Stereo echo timing");
    }
    Console.WriteLine($"OK: {rate} Hz, side impulse {10*Math.Log10(nearEnergy/farEnergy):F1} dB, far ear +{farEar-nearEar} samples, front/back, mono, stereo tails");
}

var turn = new StereoVoice(48000);
turn.Aim(-1, 0, true);
for (int i = 0; i < 200; i++) turn.Pan(.4f, out _, out _);
turn.Aim(1, 0, false);
float prevL = .452f, prevR = .132f;
for (int i = 0; i < 2400; i++)
{
    turn.Pan(.4f, out float l, out float r);
    if (Math.Abs(l - prevL) > .003f || Math.Abs(r - prevR) > .003f) throw new Exception("Pan discontinuity");
    prevL = l; prevR = r;
}
if (prevR < prevL * 3) throw new Exception("Turn too slow");
Console.WriteLine("OK: smooth reversal of left/right during camera turn");

var boosted = new Playback();
boosted.Configure(48000, 10);
boosted.Gain = 3;
boosted.Environment(20000, 0, 1, 0);
var boostMix = typeof(Playback).GetMethod("OnAudioFilterRead", BindingFlags.NonPublic | BindingFlags.Instance)
    .CreateDelegate<Action<float[], int>>(boosted);
Array.Fill(pcm, (short)20000);
boosted.Push(pcm, true);
boostMix(output, 2);
if (output.Any(x => Math.Abs(x) >= 1) || output[501] < .95f || Math.Abs(output[500]/output[501] - .33f/1.13f) > .001f)
    throw new Exception("Linked stereo limiter");
Console.WriteLine("OK: 300% incoming volume preserves channel balance under limiting");

namespace UnityEngine { public class MonoBehaviour {} }
