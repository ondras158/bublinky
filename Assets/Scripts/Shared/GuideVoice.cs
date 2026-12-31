using System;
using System.Collections.Generic;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Bublinka speaks Slovak: one recording for each sentence in Resources/GuideVoice (not in the repository, see .gitignore), see Tools/guide_voice.
    /// The name of a file is a (one of the packs a to d), _ and the hash of the sentence without its final mark. A sentence without a recording is only shown.</summary>
    public static class GuideVoice
    {
        static double Now => Time.realtimeSinceStartupAsDouble;
        static readonly Queue<AudioClip> queue = new Queue<AudioClip>(); static AudioClip next; static double asked, end, hold; static bool speaking, inside;
        static readonly HashSet<string> missing = new HashSet<string>();

        static string Hash(string key) { uint h = 2166136261; foreach (byte b in System.Text.Encoding.UTF8.GetBytes(key)) h = (h ^ b) * 16777619; return h.ToString("x8"); }
        static AudioClip Clip(string sentence)
        {
            string h = Hash(sentence.Trim().ToLowerInvariant().TrimEnd('.', '!', ' '));
            foreach (char p in "abcd") { var c = Packs.Load<AudioClip>("GuideVoice/" + p + "_" + h); if (c != null) return c; }
            return null;
        }
        static bool Add(string s) { var c = Clip(s); if (c == null) return false; queue.Enqueue(c); return true; }
        static bool All(params string[] parts) { var l = new List<AudioClip>(); foreach (var p in parts) { var c = Clip(p); if (c == null) return false; l.Add(c); } foreach (var c in l) queue.Enqueue(c); return true; }

        /// <summary>Not recorded: another sentence that means the same.</summary>
        static readonly Dictionary<string, string> SAME = new Dictionary<string, string> { { "Čo papá?", "Čo mu dáme?" }, { "Kde je môj tieň?", "Čí je to tieň?" }, { "To sa teraz nehodí.", "Sem to nepatrí." }, { "Vypočujeme si ho!", "Vypočujeme si srdiečko!" } };

        /// <summary>Sentences put together from two or three recordings.</summary>
        static bool Compose(string s)
        {
            if (SAME.TryGetValue(s, out var same)) return Add(same); string b = s.TrimEnd('.', '!', '?', ' '); if (s.EndsWith("?") && Add(b)) return true;
            foreach (var p in new[] { "To je ", "Áno, ", "Kuk, " }) if (b.StartsWith(p, StringComparison.OrdinalIgnoreCase)) return p == "To je " ? Add(b.Substring(p.Length)) : All(p.TrimEnd(' ', ','), b.Substring(p.Length));
            foreach (var p in new[] { "Nalep značku", "Počúvaj:", "Teraz zahráme", "Krásne písmenko", "Takto sa píše" }) if (b.StartsWith(p + " ")) return All(p, b.Substring(p.Length + 1));
            if (b.StartsWith("Ahoj, ")) return Add("Ahoj");
            foreach (var v in new[] { " si dajú ", " si dá " })
            {
                int i = b.IndexOf(v, StringComparison.Ordinal); if (i < 0) continue; var who = b.Substring(0, i).Split(new[] { " a " }, StringSplitOptions.None); var l = new List<string> { who[0] };
                for (int k = 1; k < who.Length; k++) l.Add("a " + who[k]); l.Add(b.Substring(i + 1)); return All(l.ToArray());
            }
            return false;
        }

        /// <summary>text is what the bubble shows, already translated. A new text ends the one before.</summary>
        public static void Say(string text)
        {
            Stop(); if (!Lang.sk || !Synth.soundOn || Is("phone") || Is("bus") && Bus.quiet) return;
            int from = 0; for (int i = 0; i < text.Length; i++) if (".!?".IndexOf(text[i]) >= 0 && (i + 1 == text.Length || text[i + 1] == ' ') || i + 1 == text.Length)
            {
                string s = text.Substring(from, i + 1 - from).Trim(); from = i + 1; if (s.Length == 0) continue;
                if (!Add(s) && !Compose(s) && Packs.complete && missing.Add(s)) Debug.Log("Bublinky: no voice: " + s);
            }
            if (queue.Count == 0) return;
            speaking = true; asked = Now; end = 0; hold = Math.Min(Synth.I ? Synth.I.Left("voice") : 0, 1.6); inside = inGame; Take();
        }
        static void Take() { next = queue.Count > 0 ? queue.Dequeue() : null; if (next != null && next.loadState != AudioDataLoadState.Loaded) next.LoadAudioData(); }
        public static void Tick()
        {
            if (!speaking) return; double n = Now;
            if (!Synth.soundOn || inside && !inGame) { Stop(); return; }
            if (n < end) return; if (next == null) { speaking = false; return; }
            if (n < asked + hold) return; // the animal itself has its say first
            if (next.loadState == AudioDataLoadState.Loaded) { if (Synth.I) Synth.I.PlayClip(next, 1, "speech"); end = n + next.length + 0.06; Music.Duck(next.length + 0.4); guide.until = Math.max(guide.until, now() / 1000 + next.length + 0.5); asked = n; hold = 0; Take(); }
            else if (next.loadState == AudioDataLoadState.Failed || n - Math.Max(asked, end) > 2.5) Take();
        }
        public static bool Busy => speaking;
        /// <summary>Whether the mouth is open now.</summary>
        public static bool Mouth => speaking && Now < end - 0.08 && Math.Sin(Now * 19) + 0.6 * Math.Sin(Now * 12.1) > -0.1;
        public static void Stop() { if (speaking && Synth.I) Synth.I.StopGroup("speech"); speaking = false; queue.Clear(); next = null; end = 0; }
    }
}
