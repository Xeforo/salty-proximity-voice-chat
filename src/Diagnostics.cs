using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace SaltyProximityVoiceChat
{
    // Single producer (Update), single consumer (writer). No formatting or file I/O
    // on hot paths. Mixer counters are sampled by Update, never queued by the mixer.
    internal sealed class Diagnostics : IDisposable
    {
        struct Entry
        {
            internal long Time;
            internal int Peer;
            internal string Kind, Detail;
            internal long A, B, C, D, E, F;
        }

        readonly Entry[] queue = new Entry[8192];
        readonly Thread writer;
        readonly string folder;
        readonly long limit;
        readonly DateTime utc = DateTime.UtcNow;
        readonly long origin = Stopwatch.GetTimestamp();
        volatile int read, write;
        volatile bool stopping;
        volatile string failure;
        int dropped, part;
        long total;
        long sent, failed, received, captured, decoded, errors, skipped, missing, concealed, restarts, trimmed, lostRecords;
        long worstFrame, worstEncode, worstDecode, worstWait, worstPing, peakInput, peakMix;
        internal string Failure => failure;
        internal string DirectoryPath => folder;
        internal static long Tick => Stopwatch.GetTimestamp();
        internal static long Us(long ticks) => (long)(ticks * (1000000.0 / Stopwatch.Frequency));
        internal static long Since(long start) => Us(Tick - start);

        internal Diagnostics(string root, long fileLimit = 32 * 1024 * 1024)
        {
            limit = fileLimit;
            folder = Path.Combine(root, utc.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6));
            writer = new Thread(WriteLoop) { IsBackground = true, Name = "SaltyVoiceLog" };
            writer.Start();
        }

        internal void Log(string kind, int peer = 0, long a = 0, long b = 0, long c = 0,
            long d = 0, long e = 0, long f = 0, string detail = null)
        {
            if (stopping || failure != null) return;
            int current = write, next = (current + 1) % queue.Length;
            if (next == read) { Interlocked.Increment(ref dropped); return; }
            queue[current] = new Entry { Time = Since(origin), Peer = peer, Kind = kind,
                A = a, B = b, C = c, D = d, E = e, F = f, Detail = detail };
            write = next;
        }

        internal void Error(string stage, Exception ex, int peer = 0)
        {
            // Only exception type and method names: messages can include device names or paths.
            var detail = new StringBuilder(stage).Append(':').Append(ex.GetType().Name);
            var stack = new StackTrace(ex, false);
            for (int i = 0; i < Math.Min(stack.FrameCount, 6); i++)
                detail.Append('/').Append(stack.GetFrame(i)?.GetMethod()?.Name);
            Log("error", peer, detail: detail.ToString());
        }

        string FileName(int n) => Path.Combine(folder, "events-" + n.ToString("D4", CultureInfo.InvariantCulture) + ".csv");

        void Count(Entry item)
        {
            switch (item.Kind)
            {
                case "tx": if (item.C == 1) sent++; else failed++; break;
                case "rx": received++; worstWait = Math.Max(worstWait, item.C); break;
                case "capture": captured++; worstEncode = Math.Max(worstEncode, item.B); peakInput = Math.Max(peakInput, item.E); break;
                case "capture_skip": skipped += item.A; break;
                case "decode": decoded++; missing += item.D; concealed += item.E; worstDecode = Math.Max(worstDecode, item.B); break;
                case "buffer": trimmed += item.C; restarts += item.E; break;
                case "mix": peakMix = Math.Max(peakMix, item.C); break;
                case "update": worstFrame = Math.Max(worstFrame, item.A); break;
                case "steam": worstPing = Math.Max(worstPing, item.B); break;
                case "error": errors++; break;
            }
        }

        void Summary(bool done)
        {
            File.WriteAllText(Path.Combine(folder, "summary.txt"),
                $"SaltyProximityVoiceChat {Release.Version} | UTC {utc:O} | elapsed_s={Since(origin) / 1000000} | closed={done}\n" +
                $"records={total} log_drops={lostRecords} errors={errors} parts_written={part}\n" +
                $"capture_frames={captured} capture_skipped_samples_48k={skipped} input_peak={peakInput}\n" +
                $"tx_accepted={sent} tx_failed={failed} rx={received} decoded={decoded} sequence_gaps={missing} concealed={concealed}\n" +
                $"mixer_peak={peakMix} rapid_restarts={restarts} trimmed_samples_24k={trimmed}\n" +
                $"max_frame_us={worstFrame} max_encode_us={worstEncode} max_decode_us={worstDecode} max_rx_wait_us={worstWait} max_ping_ms={worstPing}\n");
        }

        StreamWriter Open()
        {
            var output = new StreamWriter(FileName(++part), false, new UTF8Encoding(false), 65536);
            output.WriteLine("# SaltyProximityVoiceChat,1," + utc.ToString("O", CultureInfo.InvariantCulture));
            output.WriteLine("us,event,peer,a,b,c,d,e,f,detail");
            if (part > 2) File.Delete(FileName(part - 2));
            return output;
        }

        void WriteLoop()
        {
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                Directory.CreateDirectory(folder);
                // Only prune files created by this logger; leave all other files untouched.
                var sessions = Array.FindAll(Directory.GetDirectories(Path.GetDirectoryName(folder), "????????-??????-???-??????"),
                    path => path == folder || File.Exists(Path.Combine(path, ".salty-voice-log")));
                File.WriteAllText(Path.Combine(folder, ".salty-voice-log"), "1");
                Array.Sort(sessions, StringComparer.Ordinal);
                for (int i = 0; i < sessions.Length - 5; i++)
                {
                    if (sessions[i] == folder || (File.GetAttributes(sessions[i]) & FileAttributes.ReparsePoint) != 0) continue;
                    foreach (var file in Directory.GetFiles(sessions[i], "events-????.csv")) File.Delete(file);
                    File.Delete(Path.Combine(sessions[i], "summary.txt"));
                    File.Delete(Path.Combine(sessions[i], ".salty-voice-log"));
                    if (Directory.GetFileSystemEntries(sessions[i]).Length == 0) Directory.Delete(sessions[i]);
                }
                StreamWriter output = Open();
                try
                {
                    long lastSummary = 0;
                    while (true)
                    {
                        int end = write;
                        while (read != end)
                        {
                            Entry item = queue[read];
                            read = (read + 1) % queue.Length;
                            Count(item);
                            output.Write(item.Time); output.Write(','); output.Write(item.Kind); output.Write(',');
                            output.Write(item.Peer); output.Write(','); output.Write(item.A); output.Write(',');
                            output.Write(item.B); output.Write(','); output.Write(item.C); output.Write(',');
                            output.Write(item.D); output.Write(','); output.Write(item.E); output.Write(',');
                            output.Write(item.F); output.Write(',');
                            output.WriteLine(item.Detail?.Replace(',', ';').Replace('\n', ' ').Replace('\r', ' '));
                            total++;
                        }
                        int lost = Interlocked.Exchange(ref dropped, 0);
                        lostRecords += lost;
                        if (lost != 0) output.WriteLine(Since(origin) + ",log_drop,0," + lost + ",0,0,0,0,0,");
                        output.Flush();
                        if (stopping && read == write) break;
                        if (Since(lastSummary) >= 5000000) { Summary(false); lastSummary = Tick; }
                        if (output.BaseStream.Position >= limit) { output.Dispose(); output = Open(); }
                        Thread.Sleep(100);
                    }
                    output.WriteLine(Since(origin) + ",end,0," + total + ",0,0,0,0,0,");
                    Summary(true);
                }
                finally { output.Dispose(); }
            }
            catch (Exception ex) { failure = ex.GetType().Name + ": " + ex.Message; }
        }

        public void Dispose()
        {
            stopping = true;
            if (!writer.Join(2000)) failure = "Log flush timeout";
        }
    }
}
