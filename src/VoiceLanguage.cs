using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SaltyProximityVoiceChat
{
    internal sealed class VoiceLanguage
    {
        readonly Dictionary<string, string> words = new Dictionary<string, string>();
        CultureInfo culture = CultureInfo.InvariantCulture;
        static readonly Dictionary<string, string> Cultures = new Dictionary<string, string>
        {
            ["Bulgarian"] = "bg-BG", ["Chinese"] = "zh-CN", ["Chinese_Trad"] = "zh-TW",
            ["Croatian"] = "hr-HR", ["Czech"] = "cs-CZ", ["Danish"] = "da-DK", ["Dutch"] = "nl-NL",
            ["English"] = "en-GB", ["Finnish"] = "fi-FI", ["French"] = "fr-FR", ["Georgian"] = "ka-GE",
            ["German"] = "de-DE", ["Greek"] = "el-GR", ["Hindi"] = "hi-IN", ["Hungarian"] = "hu-HU",
            ["Icelandic"] = "is-IS", ["Italian"] = "it-IT", ["Japanese"] = "ja-JP", ["Korean"] = "ko-KR",
            ["Latvian"] = "lv-LV", ["Lithuanian"] = "lt-LT", ["Macedonian"] = "mk-MK", ["Norwegian"] = "nb-NO",
            ["Polish"] = "pl-PL", ["Portuguese_Brazilian"] = "pt-BR", ["Portuguese_European"] = "pt-PT",
            ["Romanian"] = "ro-RO", ["Russian"] = "ru-RU", ["Serbian"] = "sr-Cyrl-RS", ["Slovak"] = "sk-SK",
            ["Spanish"] = "es-ES", ["Swedish"] = "sv-SE", ["Thai"] = "th-TH", ["Turkish"] = "tr-TR", ["Ukrainian"] = "uk-UA",
        };
        public string Name { get; private set; }
        public string this[string key] => words[key];
        internal string Format(string key, string value) => string.Format(culture, this[key], value);
        internal string Number(float value, string format) => value.ToString(format, culture);
        internal string Percent(float value) => (value / 100).ToString("P0", culture).Replace(' ', '\u00a0');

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
            culture = CultureInfo.InvariantCulture;
            if (Cultures.TryGetValue(language, out var locale))
            {
                try { culture = CultureInfo.GetCultureInfo(locale); }
                catch (CultureNotFoundException) { }
            }
            Name = language;
            return true;
        }
    }
}
