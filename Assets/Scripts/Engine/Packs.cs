using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Bublinky
{
    /// <summary>On the web only the menu is loaded at first. Pictures, music and voices come in packs after that, the ones a child asks for first.
    /// The list of packs (Resources/packs) is written by the web build; without it everything is in Resources as usual.</summary>
    public static class Packs
    {
        sealed class Pack { public string name, file; public long size; public string[] has; public AssetBundle bundle; public UnityWebRequest req; public int failed; public bool Done => bundle != null; }
        static List<Pack> all; static readonly Dictionary<string, Pack> where = new Dictionary<string, Pack>();
        static readonly List<Pack> wanted = new List<Pack>();
        /// <summary>What a game cannot start without, written down from the log lines "uses …" of a run through all games. The rest may come while it is played.</summary>
        static readonly Dictionary<string, string> NEEDS = new Dictionary<string, string> {
            { "bubbles", "things" }, { "animals", "animals nature wild at_forest at_zoo at_water things sounds" }, { "feed", "animals at_picnic things" },
            { "cars", "nature sounds" }, { "peek", "animals at_garden things nature sounds" }, { "colors", "things at_room build wheels nature cook" },
            { "xylo", "at_table build" }, { "paint", "" }, { "memory", "animals at_table things build" },
            { "count", "animals at_town things build wheels" }, { "letters", "animals at_forest at_garden things build wheels" }, { "stickers", "animals things nature wheels sounds" }, { "shadows", "animals at_forest at_room things" }, { "puzzle", "animals at_table things build" },
            { "wash", "animals things" }, { "sortColors", "at_room things" }, { "sortCats", "animals at_room things" },
            { "cook", "animals things cook" }, { "garden", "animals at_garden things nature" }, { "dots", "at_space" },
            { "bath", "animals at_bath things" }, { "snowman", "animals at_winter things" }, { "dress", "at_rain at_winter at_beach things" },
            { "doctor", "animals at_doctor things" }, { "drawlearn", "nature" }, { "ride", "animals at_garage things nature build wheels sounds" },
            { "brandsSmall", "animals things nature build wheels sounds" }, { "phone", "animals at_room things build" }, { "build", "animals at_site things nature build wheels" },
            { "bus", "animals at_town at_garage things nature build wheels song" },
            { "shop", "animals at_town at_shop things build" }, { "rescue", "animals wild at_town at_forest at_winter at_doctor things nature build wheels sounds" }, };
        const string MOST = "animals wild at_forest things nature build wheels";

        static void Init()
        {
            all = new List<Pack>(); var t = Resources.Load<TextAsset>("packs"); if (t == null) return;
            foreach (var line in t.text.Split('\n'))
            {
                var f = line.Trim().Split('|'); if (f.Length < 4) continue; var p = new Pack { name = f[0], file = f[1], size = long.Parse(f[2]), has = f[3].Split(',') };
                all.Add(p); foreach (var k in p.has) where[k] = p;
            }
        }
        /// <summary>The file is packed, but not here yet.</summary>
        public static bool Pending(string path) { if (all == null) Init(); if (!where.TryGetValue(path.ToLowerInvariant(), out var p) || p.Done) return false; Want(p, path); return true; }
        public static bool Here(string path) { if (all == null) Init(); return !where.TryGetValue(path.ToLowerInvariant(), out var p) || p.Done; }
        static readonly HashSet<string> used = new HashSet<string>();
        static void Used(Pack p, string path) { string g = G.inGame && G.current != null ? G.current.id : "menu"; if (used.Add(g + p.name)) Debug.Log("Bublinky: uses " + g + " " + p.name + " " + path); }
        static void Want(Pack p, string path = "") { if (wanted.Contains(p)) return; wanted.Add(p); Debug.Log("Bublinky: wants " + p.name + " " + path); }
        public static T Load<T>(string path) where T : Object
        {
            if (all == null) Init(); if (!where.TryGetValue(path.ToLowerInvariant(), out var p)) return Resources.Load<T>(path);
            if (!p.Done) { Want(p, path); return null; } Used(p, path); return p.bundle.LoadAsset<T>(path.ToLowerInvariant());
        }
        /// <summary>A request that is done when the file is loaded.</summary>
        public sealed class Wait { public ResourceRequest a; public AssetBundleRequest b; public bool isDone => a != null ? a.isDone : b == null || b.isDone; public Object asset => a != null ? a.asset : b?.asset; }
        public static Wait LoadAsync<T>(string path) where T : Object
        {
            if (all == null) Init(); if (!where.TryGetValue(path.ToLowerInvariant(), out var p)) return new Wait { a = Resources.LoadAsync<T>(path) };
            return new Wait { b = p.Done ? p.bundle.LoadAssetAsync<T>(path.ToLowerInvariant()) : null };
        }

        /// <summary>Everything has come. Until then things that are here are chosen before things that are still on their way.</summary>
        public static bool complete;
        static IEnumerable<Pack> Needs(string game) { string s = NEEDS.TryGetValue(game, out var m) ? m : MOST; foreach (var p in all) if (System.Array.IndexOf(s.Split(' '), p.name) >= 0) yield return p; }
        /// <summary>Everything for this game is here (or cannot be got, then it is played with the simple pictures).</summary>
        public static bool Ready(string game) { if (all == null) Init(); bool ok = true; foreach (var p in Needs(game)) if (!p.Done && p.failed < 3) ok = false; return ok; }
        public static double Progress(string game) { double got = 0, sum = 1; foreach (var p in Needs(game)) { sum += p.size; got += p.Done ? p.size : p.req != null ? p.size * Mathf.Clamp01(p.req.downloadProgress) : 0; } return got / sum; }
        /// <summary>The game that waits for its packs, or null.</summary>
        public static string opening;
        public static void Open(string game) { opening = game; foreach (var p in Needs(game)) { p.failed = 0; wanted.Remove(p); wanted.Add(p); } }

        /// <summary>Loads one pack after another for as long as there are any left.</summary>
        public static IEnumerator Run()
        {
            if (all == null) Init(); if (all.Count == 0) { complete = true; yield break; } string root = Application.absoluteURL; int cut = root.IndexOfAny(new[] { '?', '#' }); if (cut >= 0) root = root.Substring(0, cut); root = root.Substring(0, root.LastIndexOf('/') + 1) + "Build/";
            while (true)
            {
                Pack p = null; if (opening != null) foreach (var q in Needs(opening)) if (!q.Done && q.failed < 3 && (p == null || q.failed < p.failed)) p = q;
                if (p == null) p = wanted.Find(q => !q.Done && q.failed < 3); if (p == null) p = all.Find(q => !q.Done && q.failed < 3); if (p == null) { p = all.Find(q => !q.Done); if (p == null) break; yield return new WaitForSecondsRealtime(20); p.failed = 2; }
                using (p.req = UnityWebRequestAssetBundle.GetAssetBundle(root + p.file))
                {
                    yield return p.req.SendWebRequest(); if (p.req.result == UnityWebRequest.Result.Success) p.bundle = DownloadHandlerAssetBundle.GetContent(p.req);
                    if (p.bundle == null) { p.failed++; Debug.Log("Bublinky: pack " + p.name + " failed " + p.req.error); } else { wanted.Remove(p); Debug.Log("Bublinky: pack " + p.name + " " + Time.realtimeSinceStartup.ToString("0.0")); G.packArrived(); }
                }
                p.req = null; if (p.bundle == null) yield return new WaitForSecondsRealtime(2);
            }
            complete = true; Debug.Log("Bublinky: packs complete");
        }
    }
}
