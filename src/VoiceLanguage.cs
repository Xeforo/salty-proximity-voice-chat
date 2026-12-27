using System;
using System.Collections.Generic;
using System.IO;

namespace SaltyProximityVoiceChat
{
    internal sealed class VoiceLanguage
    {
        readonly Dictionary<string, string> words = new Dictionary<string, string>();
        public string Name { get; private set; }
        public string this[string key] => words[key];

        // Only load the selected language. No filesystem or network dependency in game.
        public bool Select(string language)
        {
            language = language ?? "English";
            if (Name == language) return false;
            var assembly = typeof(VoiceLanguage).Assembly;
            using (var stream = assembly.GetManifestResourceStream("voice." + language) ??
                                assembly.GetManifestResourceStream("voice.English"))
            using (var reader = new StreamReader(stream))
            {
                words.Clear();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int split = line.IndexOf('\t');
                    words.Add(line.Substring(0, split), line.Substring(split + 1));
                }
            }
            Name = language;
            return true;
        }
    }
}
