using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace Bublinky.EditorTools
{
    /// <summary>The web version: everything the menu does not need is taken out of the big data file into packs that load later.
    /// For the time of the build those files move from Resources to Assets/Packed, afterwards they go back.</summary>
    public sealed class WebPacks
    {
        const string RES = "Assets/Resources/", OUT = "Assets/Packed/", TMP = "Temp/packs", LIST = "Assets/Resources/packs.txt";
        // the order is the order of loading; a file goes to the first pack that takes it
        static readonly string[] ORDER = { "tune", "animals", "things", "at_garden", "at_room", "at_forest", "at_beach", "at_doctor", "at_bath", "at_picnic", "nature", "wild", "at_winter", "say_a", "at_town", "at_zoo", "at_water", "at_site", "at_space", "at_rain", "at_candy", "at_garage", "at_shop", "at_table", "sounds", "build", "wheels", "cook", "say_b", "say_c", "say_d", "music", "song", "voice" };
        // these animals come first, the others in the pack "wild"
        static readonly string[] FIRST = { "dog", "cat", "pig", "bob", "pan", "bun", "ele", "lio", "mon", "gir", "fro", "pen", "mou", "fox", "chi", "bee", "lad", "but", "bub", "bear" };
        static readonly string[] MENU = { "i_", "bub_", "bear_", "but_" }, MENU1 = { "meadow", "cloud", "butterfly", "star" };
        static string PackOf(string p)
        {
            string n = Path.GetFileNameWithoutExtension(p), d = p.Substring(RES.Length).Split('/')[0];
            if (d == "Music") return p.Contains("/bus/") ? "song" : n == "tracks" ? null : n == "menu" ? "tune" : "music";
            if (d == "PhoneVoice") return "voice"; if (d == "GuideVoice") return "say_" + n[0]; if (d == "AnimalSounds" || d == "CarSounds") return "sounds"; if (d != "Painted") return null;
            if (MENU1.Contains(n) || MENU.Any(n.StartsWith)) return null; string a = n.Split('_')[0] + "_";
            if (n == "village" || !n.Contains("_") || a == "k_") return "cook"; if (a == "b_") return "at_" + n.Substring(2); if (a == "l_" || a == "t_") return "nature"; if (a == "v_" || a == "bus_") return "wheels";
            if (a.StartsWith("kid") || "x_ p_ c_ h_ w_".Split(' ').Contains(a)) return "things"; if ("m_ g_ r_ y_".Split(' ').Contains(a)) return "build"; return FIRST.Contains(n.Split('_')[0]) ? "animals" : "wild";
        }
        readonly List<(string from, string to)> moved = new List<(string, string)>(); readonly List<string> files = new List<string>();

        public void Build()
        {
            if (AssetDatabase.IsValidFolder("Assets/Packed")) throw new Exception("Assets/Packed is left from an interrupted build: move its files back to Assets/Resources first");
            var groups = AssetDatabase.FindAssets("", new[] { "Assets/Resources" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => !AssetDatabase.IsValidFolder(p)).Select(p => (p, k: PackOf(p))).Where(q => q.k != null).GroupBy(q => q.k).OrderBy(g => Array.IndexOf(ORDER, g.Key)).ToList();
            if (groups.Count == 0) return; if (Directory.Exists(TMP)) Directory.Delete(TMP, true); Directory.CreateDirectory(TMP);
            foreach (var g in groups) foreach (var q in g) Folder(Path.GetDirectoryName(OUT + q.p.Substring(RES.Length)).Replace('\\', '/'));
            AssetDatabase.StartAssetEditing(); try { foreach (var g in groups) foreach (var q in g) { string to = OUT + q.p.Substring(RES.Length), e = AssetDatabase.MoveAsset(q.p, to); if (e != "") throw new Exception(e); moved.Add((q.p, to)); } } finally { AssetDatabase.StopAssetEditing(); }
            string Short(string p) { p = p.Substring(RES.Length); return p.Substring(0, p.Length - Path.GetExtension(p).Length).ToLowerInvariant(); }
            var builds = groups.Select(g => { var a = g.OrderBy(q => q.p, StringComparer.Ordinal).ToList(); return new AssetBundleBuild { assetBundleName = g.Key, assetNames = a.Select(q => OUT + q.p.Substring(RES.Length)).ToArray(), addressableNames = a.Select(q => Short(q.p)).ToArray() }; }).ToArray();
            if (BuildPipeline.BuildAssetBundles(TMP, builds, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL) == null) throw new Exception("packs were not built");
            var list = new List<string>(); foreach (var g in groups)
            {
                var data = File.ReadAllBytes(TMP + "/" + g.Key); string h; using (var md = MD5.Create()) h = BitConverter.ToString(md.ComputeHash(data)).Replace("-", "").Substring(0, 12).ToLowerInvariant();
                string f = "pack_" + g.Key + "_" + h + ".bin"; File.Copy(TMP + "/" + g.Key, TMP + "/" + f, true); files.Add(f); list.Add(g.Key + "|" + f + "|" + data.Length + "|" + string.Join(",", g.Select(q => Short(q.p)))); Debug.Log("Bublinky: web pack " + g.Key + " " + g.Count() + " files " + data.Length / 1024 + " kB");
            }
            File.WriteAllText(LIST, string.Join("\n", list)); AssetDatabase.ImportAsset(LIST);
        }
        static void Folder(string p) { if (AssetDatabase.IsValidFolder(p)) return; string up = Path.GetDirectoryName(p).Replace('\\', '/'); Folder(up); AssetDatabase.CreateFolder(up, Path.GetFileName(p)); }
        public void Restore()
        {
            AssetDatabase.StartAssetEditing(); try { foreach (var m in moved) { string e = AssetDatabase.MoveAsset(m.to, m.from); if (e != "") Debug.LogError("Bublinky: " + e); } } finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.DeleteAsset(LIST); if (AssetDatabase.IsValidFolder("Assets/Packed") && Directory.GetFiles("Assets/Packed", "*", SearchOption.AllDirectories).All(f => f.EndsWith(".meta"))) AssetDatabase.DeleteAsset("Assets/Packed");
        }
        /// <summary>The packs next to the other files of the build, and their names for the offline copy.</summary>
        public void Deliver(string dir)
        {
            foreach (var f in files) File.Copy(TMP + "/" + f, Path.Combine(dir, "Build", f), true);
            string sw = Path.Combine(dir, "ServiceWorker.js"); File.WriteAllText(sw, File.ReadAllText(sw).Replace("/*PACKS*/", string.Join(", ", files.Select(f => "\"Build/" + f + "\""))));
        }
    }
}
