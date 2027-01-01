using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>What one animal has on. top: tee, shirt, sweater, vest; print: plain, stripes, dots, star, heart, checks, flowers; bottom: pants, overall, skirt, dress; colours: c and c2 = the top, c3 = the bottom.</summary>
    public sealed class Wear { public string top, c, c2, print, bottom, c3, shoe, hat, hc; public bool scarf, bag; }

    /// <summary>The wardrobe: every animal has three outfits of its own that take turns, and extra things for school, winter and work.</summary>
    public static partial class Toon
    {
        /// <summary>day, school (a bag on the back), winter (a woolly hat and a scarf), work (a bright vest), pyjama.</summary>
        public static string style = "day";
        /// <summary>Grows with every game that is opened, so the clothes change. Painted pictures of animals have fit in their key.</summary>
        public static int visit = (int)(DateTime.Now.Ticks / 10000000 % 3);
        public static string fit => style + visit % 3;
        /// <summary>No hat: the animal gets a helmet or a cap from somebody else.</summary>
        public static bool noHat;
        /// <summary>This hat instead of their own, for a fireman or a policeman.</summary>
        public static string hatNow;
        static bool noFeet; static Wear on;

        // top c c2 print bottom c3 shoe hat hc
        static readonly Dictionary<string, string[]> WARDROBE = new Dictionary<string, string[]> {
            ["🐄"] = new[] { "tee #ff6b6b #ffffff checks overall #4b86e8 #8a5a34 flower #ffd12e", "tee #8fd14f #ffffff dots dress #8fd14f #ff8a3d bow #ff8a3d", "shirt #ffd34d #ffffff stripes skirt #a06cf5 #a06cf5 straw #f5cf7a" },
            ["🐷"] = new[] { "tee #5cc8ff #ffffff stripes overall #3f6fd6 #ff5a5a none #fff", "tee #a06cf5 #ffe45c dots dress #a06cf5 #ffd12e bow #ffe45c", "sweater #4fc08a #ffffff heart pants #6a5acd #ffffff cap #4fc08a" },
            ["🐑"] = new[] { "sweater #ff8fb8 #ffffff heart skirt #6fb5ff #6fb5ff bow #6fb5ff", "tee #6fcf97 #ffffff flowers dress #6fcf97 #ff8fb8 flower #ff7eb6", "tee #ffb84d #ffffff stripes overall #5b8def #8a5a34 straw #f5cf7a" },
            ["🐐"] = new[] { "shirt #ff7a4d #ffffff checks pants #4b6fb8 #7a4a2b none #fff", "sweater #3fb8c8 #ffe45c stripes pants #6a5670 #ffffff glasses #ff5a5a", "vest #58b368 #ffd12e plain pants #8a5a34 #5b3a24 none #fff" },
            ["🐴"] = new[] { "shirt #4b97ff #ffffff checks pants #3d4f8f #5b3a24 none #fff", "tee #ffd12e #ff6b3d star overall #3cae6e #ffffff bow #ff5a8c", "vest #e2574c #ffd12e plain pants #4b6fb8 #5b3a24 straw #f5cf7a" },
            ["🐶"] = new[] { "tee #4b97ff #ffffff star pants #2f5fb8 #ff5a4e cap #ff5a4e", "sweater #5cc46a #ffffff stripes overall #3f6fd6 #ffffff none #fff", "shirt #ff6b5c #ffffff checks pants #4a5f9a #ffd12e glasses #3d8bff" },
            ["🐱"] = new[] { "tee #ff7eb6 #ffffff hearts dress #ff7eb6 #a06cf5 bow #ff4f8b", "tee #2fc1c9 #ffffff stripes overall #7a6cf0 #ffffff flower #ffd12e", "sweater #7a8cf5 #ffe45c star skirt #ff7eb6 #ffffff bow #ffe45c" },
            ["🐰"] = new[] { "tee #ff8fc0 #ffffff dots dress #ff8fc0 #ff5a8c flower #ffd12e", "tee #ffd12e #ffffff stripes overall #5cb8ff #ff7eb6 none #fff", "sweater #a58cff #ffffff heart skirt #6fd0c0 #ffffff bow #a06cf5" },
            ["🐻"] = new[] { "sweater #ff5a4e #ffffff stripes pants #3f6fd6 #ffffff none #fff", "tee #ffd12e #ffffff star overall #3cae6e #ff8a3d cap #3cae6e", "shirt #5cc8ff #ffffff checks pants #4a5f9a #ffd12e glasses #ff8a3d" },
            ["🦊"] = new[] { "sweater #3fa9a0 #ffffff stripes pants #3d4f8f #ffffff none #fff", "tee #ffffff #4b97ff star overall #4b97ff #ffd12e cap #4b97ff", "tee #6fcf6a #ffffff flowers dress #6fcf6a #ffffff flower #ff7eb6" },
            ["🐺"] = new[] { "tee #ff8a3d #ffffff star pants #3d4f8f #ff5a4e cap #ff8a3d", "sweater #e2574c #ffe45c stripes pants #4a4f6a #ffffff none #fff", "shirt #ffd34d #ffffff checks overall #4b6fb8 #7a4a2b glasses #e2574c" },
            ["🐭"] = new[] { "tee #ff6b8a #ffffff dots dress #ff6b8a #ff4f6b bow #ff4f6b", "tee #ffd12e #ffffff stripes overall #ff7a4d #ffffff none #fff", "sweater #8fd14f #ffffff heart pants #5b7fd6 #ffd12e flower #ff7eb6" },
            ["🐘"] = new[] { "tee #ffd12e #ff6b3d star overall #ff7a4d #ffffff cap #ff7a4d", "shirt #ff8fb8 #ffffff checks pants #6a5acd #ffd12e none #fff", "sweater #5cc46a #ffffff stripes pants #3d4f8f #ff5a4e bow #ff5a8c" },
            ["🦁"] = new[] { "tee #4b97ff #ffd12e star pants #2f4fa0 #ff5a4e crown #ffd12e", "sweater #8a6cf0 #ffe45c stripes pants #4a4f8a #ffffff none #fff", "shirt #3cae8e #ffffff checks overall #3f6fd6 #ffffff glasses #4b97ff" },
            ["🐵"] = new[] { "tee #ffd12e #ff5a4e stripes pants #e2482f #ffffff cap #e2482f", "tee #5cc8ff #ffffff star overall #3cae6e #ffd12e none #fff", "shirt #ff8a3d #ffffff flowers pants #3f8fd6 #ffffff straw #f5cf7a" },
            ["🦒"] = new[] { "tee #5cb8ff #ffffff dots dress #5cb8ff #ff7eb6 none #fff", "sweater #ff6b5c #ffffff stripes pants #3f6fd6 #ffffff glasses #ff5a8c", "tee #a06cf5 #ffffff heart overall #3cae8e #ffd12e none #fff" },
            ["🦓"] = new[] { "tee #ff5a8c #ffffff heart skirt #ffd12e #ff5a8c bow #ff5a8c", "sweater #5cc46a #ffffff star pants #3f6fd6 #ffd12e none #fff", "tee #ff8a3d #ffffff dots overall #7a6cf0 #ffffff flower #ffd12e" },
            ["🐯"] = new[] { "tee #3cae8e #ffffff star pants #2f4f8f #ffffff cap #3cae8e", "sweater #4b97ff #ffe45c stripes pants #3d4f8f #ff5a4e none #fff", "shirt #ffffff #5cb8ff checks overall #5b6fd6 #ffd12e none #fff" },
            ["🦛"] = new[] { "tee #ffd12e #ffffff flowers dress #ffd12e #ff7eb6 flower #ff7eb6", "tee #7fe0c0 #ffffff stripes overall #ff7eb6 #ffffff bow #ff7eb6", "sweater #ff8a5c #ffffff heart pants #4b6fb8 #ffffff none #fff" },
            ["🐸"] = new[] { "tee #ff6b5c #ffffff stripes overall #4b86e8 #ffd12e none #fff", "shirt #ffd12e #ffffff checks pants #7a5ad6 #ffffff none #fff", "sweater #5cb8ff #ffffff star pants #ff8a3d #ffffff none #fff" },
            ["🐼"] = new[] { "tee #ff5a4e #ffffff heart overall #3f8fe0 #ffd12e none #fff", "tee #6fd06a #ffffff dots dress #6fd06a #ff7eb6 flower #ff7eb6", "sweater #ffb52e #ffffff stripes pants #4b6fd6 #ff5a4e bow #ff5a8c" },
            ["🐿️"] = new[] { "tee #5cc8ff #ffffff flowers dress #5cc8ff #ffd12e bow #ffd12e", "sweater #58b368 #ffffff stripes pants #5b4a8a #ffffff none #fff", "shirt #ffd34d #ffffff checks overall #4b86e8 #ff5a4e none #fff" },
            ["🦔"] = new[] { "sweater #e2574c #ffffff stripes pants #3f6fd6 #ffd12e none #fff", "tee #7ac8ff #ffffff star overall #3cae6e #ffffff glasses #ff8a3d", "tee #c58cff #ffffff dots dress #c58cff #ff7eb6 none #fff" },
            ["🐊"] = new[] { "shirt #ffd12e #ff7a3d flowers pants #3f8fd6 #ffffff none #fff", "tee #ff6b8a #ffffff stripes overall #5b6fd6 #ffd12e none #fff", "sweater #ff9a3d #ffffff star pants #6a5acd #ffffff none #fff" },
            ["🐢"] = new[] { "tee #5cb8ff #ffffff star pants #ff8a3d #ffffff cap #ff5a4e", "tee #ff7eb6 #ffffff dots dress #ff7eb6 #a06cf5 bow #ff4f8b", "sweater #ffd12e #ff6b3d stripes pants #4b6fd6 #ffffff straw #f5cf7a" },
            ["🦕"] = new[] { "tee #ff8a3d #ffffff stripes overall #6a5ad6 #ffd12e none #fff", "sweater #ff6b8a #ffffff heart pants #3f6fd6 #ffffff bow #ffd12e", "shirt #ffd34d #ffffff checks pants #e2574c #ffffff glasses #6a5ad6" },
            ["🐔"] = new[] { "vest #ff7eb6 #ffffff dots none #fff #fff none #fff", "vest #4b97ff #ffffff checks none #fff #fff none #fff", "vest #5cc46a #ffd12e flowers none #fff #fff none #fff" },
            ["🦆"] = new[] { "vest #4b97ff #ffffff stripes none #fff #fff cap #4b97ff", "vest #ff8a3d #ffffff star none #fff #fff none #fff", "vest #a06cf5 #ffffff dots none #fff #fff bow #ff7eb6" },
            ["🐥"] = new[] { "vest #ff6b8a #ffffff heart none #fff #fff bow #ff6b8a", "vest #5cb8ff #ffffff stripes none #fff #fff cap #ff5a4e", "vest #6fcf6a #ffffff dots none #fff #fff flower #ff7eb6" },
            ["🐧"] = new[] { "vest #ff5a4e #ffffff stripes none #fff #fff none #fff", "vest #ffb52e #ffffff star none #fff #fff cap #ffb52e", "vest #5cc46a #ffffff checks none #fff #fff glasses #ff5a4e" },
            ["🦉"] = new[] { "vest #7a6cf0 #ffd12e checks none #fff #fff none #fff", "vest #3cae8e #ffffff stripes none #fff #fff none #fff", "vest #e2574c #ffffff dots none #fff #fff bow #ffd12e" },
        };
        public static bool hands(string e) => e == "🐨" || LOOKS.ContainsKey(e);
        public static string fur(string e) => Painted.can(e) ? Painted.fur(e) : LOOKS.TryGetValue(e, out var k) ? k.mark == "panda" ? "#3f3650" : k.c : "#ffd9b0";
        static readonly Dictionary<string, Wear> made = new Dictionary<string, Wear>();
        /// <summary>The clothes of an animal in the current game; null = it wears nothing (fish, bees...).</summary>
        public static Wear wear(string e)
        {
            if (style == "bare" || Ctx.lineArt || !WARDROBE.TryGetValue(e, out var all)) return null; string key = e + fit; if (made.TryGetValue(key, out var w)) return w;
            var q = all[(visit + e.Length) % 3].Split(' '); w = new Wear { top = q[0], c = q[1], c2 = q[2], print = q[3].TrimEnd('s'), bottom = q[4], c3 = q[5], shoe = q[6], hat = q[7], hc = q[8] }; bool bird = BIRDS.Contains(e);
            if (style.StartsWith("school")) w.bag = !bird;
            if (style.EndsWith("winter")) { w.scarf = true; w.hat = e == "🐸" || e == "🐊" || e == "🐔" || e == "🦉" || e == "🦒" ? "none" : "beanie"; w.hc = w.c; if (w.top == "tee" || w.top == "shirt") w.top = "sweater"; if (w.bottom == "dress") w.top = "sweater"; }
            if (style == "work" && !bird) { w.top = "vest"; w.c = "#ff8a1f"; w.c2 = "#ffe45c"; w.print = "work"; w.bottom = "pants"; w.c3 = "#4b6fb8"; w.hat = "none"; }
            if (style == "chef") { w.hat = "chef"; w.c = "#ffffff"; w.c2 = bird || w.c3.ToLower() == "#ffffff" ? "#ff5a5a" : w.c3; w.print = "plain"; if (!bird) { w.top = "tee"; w.bottom = "overall"; } }
            if (style == "pyjama" && !bird) { w.top = "sweater"; w.c2 = "#ffffff"; w.print = "star"; w.bottom = "pants"; w.c3 = w.c; w.hat = "none"; w.shoe = "none"; }
            return made[key] = w;
        }

        // ---------- cloth ----------
        /// <summary>Paints cloth over a box in pixels, inside the path that is clipped at the moment. u = the size of the pattern.</summary>
        public static void cloth(double x, double y, double w, double h, double u, string c, string c2, string print)
        {
            ctx.fillStyle = Vol(x - w * 0.16, y + h * 0.25, Math.max(w, h) * 0.78, c); ctx.fillRect(x - w / 2, y, w, h); if (print == "plain") return; ctx.fillStyle = c2; ctx.strokeStyle = c2; ctx.lineCap = "butt";
            void band(double yy, double bw) { ctx.beginPath(); ctx.moveTo(x - w / 2, yy); ctx.quadraticCurveTo(x, yy + u * 0.55, x + w / 2, yy); ctx.lineWidth = bw; ctx.stroke(); }
            switch (print)
            {
                case "stripe": for (double yy = y + u * 0.7; yy < y + h; yy += u * 1.05) band(yy, u * 0.36); break;
                case "work": band(y + h * 0.42, u * 0.42); foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(x + sd * w * 0.23, y); ctx.lineTo(x + sd * w * 0.23, y + h * 0.45); ctx.lineWidth = u * 0.36; ctx.stroke(); } break;
                case "check": ctx.globalAlpha = 0.38; for (double yy = y + u * 0.7; yy < y + h; yy += u * 1.2) band(yy, u * 0.5); for (double xx = x - u * 3; xx <= x + u * 3.01; xx += u * 1.2) { ctx.beginPath(); ctx.moveTo(xx, y); ctx.lineTo(xx, y + h); ctx.lineWidth = u * 0.5; ctx.stroke(); } ctx.globalAlpha = 1; break;
                case "dot": case "flower":
                    for (int j = 0; j * u * 0.95 < h; j++) for (int i = -4; i <= 4; i++)
                        {
                            double px = x + (i + (j & 1) * 0.5) * u * 1.15, py = y + (j + 0.45) * u * 0.95; if (Math.abs(px - x) > w / 2) continue; if (print == "dot") { PetArt.flat(px, py, u * 0.2, u * 0.2, c2); continue; }
                            for (int a = 0; a < 4; a++) PetArt.flat(px + Math.cos(a * Math.PI / 2 + 0.4) * u * 0.19, py + Math.sin(a * Math.PI / 2 + 0.4) * u * 0.19, u * 0.15, u * 0.15, c2); PetArt.flat(px, py, u * 0.12, u * 0.12, "#ffb52e");
                        }
                    break;
            }
        }
        /// <summary>The picture on the chest.</summary>
        static void badge(string print, double x, double y, double r, string c)
        {
            if (print == "star") { starPath(x, y, r); ctx.fillStyle = c; ctx.fill(); } else if (print == "heart") { ctx.save(); ctx.translate(x, y); shapePath("heart", r); ctx.fillStyle = c; ctx.fill(); ctx.restore(); }
        }
        static void pearPath(double top, double bottom, double w, double neck)
        {
            double x = X, y0 = Y + top * S, y1 = Y + bottom * S, a = w * S, h = y1 - y0; ctx.beginPath(); ctx.moveTo(x, y0); ctx.bezierCurveTo(x + a * neck, y0, x + a * (neck + 0.1), y0 + h * 0.2, x + a * 0.95, y0 + h * 0.52); ctx.bezierCurveTo(x + a * 1.12, y0 + h * 0.86, x + a * 0.6, y1, x, y1);
            ctx.bezierCurveTo(x - a * 0.6, y1, x - a * 1.12, y0 + h * 0.86, x - a * 0.95, y0 + h * 0.52); ctx.bezierCurveTo(x - a * (neck + 0.1), y0 + h * 0.2, x - a * neck, y0, x, y0); ctx.closePath();
        }
        /// <summary>The bag on the back, seen at both sides.</summary>
        static void bagBack(Wear w) { string c = w.bottom == "dress" ? w.shoe : w.c3; O(0, 0.25, 0.262, 0.165, deep(c, 0.14)); O(0, 0.24, 0.25, 0.155, c); }
        static void shoe(int sd, string c)
        {
            O(sd * 0.112, 0.44, 0.1, 0.056, c); rrect(ctx, X + (sd * 0.11 - 0.1) * S, Y + 0.468 * S, 0.2 * S, 0.034 * S, 0.017 * S); ctx.fillStyle = c == "#ffffff" ? "#ff6b6b" : "#ffffff"; ctx.fill(); foreach (var i in new[] { 0, 1 }) C(c == "#ffffff" ? "#b9c5e2" : "rgba(255,255,255,.9)", 0.011, sd * 0.11 - 0.034, 0.412 + i * 0.022, sd * 0.11, 0.421 + i * 0.022, sd * 0.11 + 0.034, 0.412 + i * 0.022);
        }
        /// <summary>Top and bottom over the tummy.</summary>
        static void dress(Wear w)
        {
            double L = X - 0.26 * S; ctx.save(); pearPath(0.085, 0.466, 0.212, 0.66); ctx.clip(); cloth(X, Y + 0.08 * S, 0.5 * S, 0.4 * S, 0.075 * S, w.c, w.c2, w.print);
            bool low = w.bottom == "pants" || w.bottom == "overall"; if (low)
            {
                double v = w.bottom == "overall" ? 0.315 : 0.345; void bottomPath() { ctx.beginPath(); ctx.moveTo(L, Y + v * S); ctx.quadraticCurveTo(X, Y + (v + 0.05) * S, X + 0.26 * S, Y + v * S); ctx.lineTo(X + 0.26 * S, Y + 0.5 * S); ctx.lineTo(L, Y + 0.5 * S); ctx.closePath(); }
                bottomPath(); ctx.fillStyle = Vol(X - 0.07 * S, Y + (v + 0.02) * S, 0.27 * S, w.c3); ctx.fill(); C(deep(w.c3, 0.18), 0.012, 0, v + 0.075, 0.004, 0.44, 0, 0.47); if (w.bottom == "pants" && style != "pyjama") C(deep(w.c3, 0.2), 0.013, -0.24, v + 0.018, 0, v + 0.066, 0.24, v + 0.018);
            }
            Glow(0.17, 0.3, 0.07, 0.16, "50,20,80", 0.17); Glow(-0.18, 0.33, 0.05, 0.13, "50,20,80", 0.1); ctx.restore();
            if (w.bottom == "skirt" || w.bottom == "dress")
            {
                string c = w.bottom == "dress" ? w.c : w.c3; double sw = Math.sin(t * 2.3 + X) * 0.006; double[] hem = new double[7]; for (int i = 0; i < 7; i++) hem[i] = -0.262 + i * 0.0874 + sw;
                void path() { ctx.beginPath(); ctx.moveTo(X - 0.178 * S, Y + 0.288 * S); ctx.quadraticCurveTo(X, Y + 0.335 * S, X + 0.178 * S, Y + 0.288 * S); ctx.quadraticCurveTo(X + 0.225 * S, Y + 0.35 * S, X + hem[6] * S, Y + 0.418 * S); for (int i = 5; i >= 0; i--) ctx.quadraticCurveTo(X + (hem[i] + 0.0437) * S, Y + (0.468 + (i > 0 && i < 5 ? 0.012 : 0)) * S, X + hem[i] * S, Y + (0.418 + (i > 0 ? 0.014 : 0)) * S); ctx.quadraticCurveTo(X - 0.225 * S, Y + 0.35 * S, X - 0.178 * S, Y + 0.288 * S); ctx.closePath(); }
                path(); ctx.fillStyle = Vol(X - 0.08 * S, Y + 0.31 * S, 0.3 * S, c); ctx.fill(); if (w.bottom == "dress" && (w.print == "dot" || w.print == "flower")) { ctx.save(); path(); ctx.clip(); cloth(X, Y + 0.28 * S, 0.56 * S, 0.2 * S, 0.075 * S, c, w.c2, w.print); ctx.restore(); }
                for (int i = 1; i < 6; i++) C(deep(c, 0.16), 0.009, hem[i] * 0.72, 0.335, hem[i] * 0.9, 0.38, hem[i], 0.425); C(w.bottom == "dress" ? w.shoe : deep(c, 0.18), 0.026, -0.176, 0.292, 0, 0.34, 0.176, 0.292);
            }
            if (w.bottom == "overall")
            {
                foreach (var sd in new[] { -1, 1 }) C(w.c3, 0.036, sd * 0.125, 0.13, sd * 0.1, 0.19, sd * 0.07, 0.245); void slab(double u, double v, double ww, double h, double r, string c) { rrect(ctx, X + u * S, Y + v * S, ww * S, h * S, r * S); ctx.fillStyle = c; ctx.fill(); }
                slab(-0.098, 0.226, 0.196, 0.125, 0.026, deep(w.c3, 0.14)); slab(-0.094, 0.222, 0.188, 0.13, 0.024, w.c3); slab(-0.05, 0.262, 0.1, 0.062, 0.018, deep(w.c3, 0.1)); badge(w.print == "star" ? "star" : "heart", X, Y + 0.288 * S, 0.021 * S, w.c2); foreach (var sd in new[] { -1, 1 }) { F(sd * 0.071, 0.244, 0.019, 0.019, "#d9971a"); F(sd * 0.071, 0.241, 0.017, 0.017, "#ffd95a"); }
            }
            else badge(w.print, X, Y + 0.262 * S, 0.056 * S, w.c2);
            if (w.top == "shirt") { foreach (var sd in new[] { -1, 1 }) P("#ffffff", sd * 0.008, 0.2, sd * 0.09, 0.158, sd * 0.078, 0.222); if (w.bottom != "overall") for (int i = 0; i < 2; i++) F(0, 0.255 + i * 0.045, 0.011, 0.011, "#ffffff"); }
            else { string rim = w.top == "vest" ? w.c2 : w.c2 == "#ffffff" && w.print == "plain" ? shade(w.c, 0.3) : w.c2; C(deep(w.c, 0.2), 0.036, -0.125, 0.152, 0, 0.224, 0.125, 0.152); C(rim, 0.026, -0.125, 0.15, 0, 0.22, 0.125, 0.15); }
            if (w.bag) { string c = w.bottom == "dress" ? w.shoe : w.c3; foreach (var sd in new[] { -1, 1 }) { C(deep(c, 0.3), 0.04, sd * 0.13, 0.14, sd * 0.155, 0.24, sd * 0.172, 0.325); C(deep(c, 0.08), 0.03, sd * 0.13, 0.138, sd * 0.155, 0.24, sd * 0.172, 0.32); F(sd * 0.153, 0.232, 0.021, 0.013, "#ffe9a8"); } }
            if (w.scarf) scarf(w);
        }
        static void scarf(Wear w)
        {
            string c = w.c2 != "#ffffff" ? w.c2 : w.c3 == "#fff" || w.bottom == "dress" ? w.shoe.Length > 4 && w.shoe != "#ffffff" ? w.shoe : "#ffd12e" : w.c3, d = deep(c, 0.18), l = shade(c, 0.45); C(d, 0.07, 0.07, 0.2, 0.1, 0.27, 0.085, 0.33); C(c, 0.058, 0.07, 0.198, 0.098, 0.27, 0.083, 0.325); foreach (var v in new[] { 0.265, 0.305 }) C(l, 0.016, 0.062, v, 0.09, v + 0.006, 0.115, v);
            C(d, 0.078, -0.14, 0.16, 0, 0.245, 0.14, 0.16); C(c, 0.064, -0.14, 0.156, 0, 0.24, 0.14, 0.156); foreach (var u in new[] { -0.09, -0.03, 0.035 }) C(l, 0.016, u - 0.006, 0.17 + 0.03 * (1 - Math.abs(u) * 9), u, 0.2, u + 0.006, 0.222 - Math.abs(u) * 0.2);
        }
        /// <summary>A vest on a bird: the wings are drawn over it.</summary>
        static void vest(Wear w)
        {
            ctx.save(); pearPath(0.02, 0.465, 0.25, 0.75); ctx.clip(); ctx.beginPath(); ctx.moveTo(X - 0.3 * S, Y); ctx.lineTo(X + 0.3 * S, Y); ctx.lineTo(X + 0.3 * S, Y + 0.335 * S); ctx.quadraticCurveTo(X, Y + 0.42 * S, X - 0.3 * S, Y + 0.335 * S); ctx.closePath(); ctx.clip(); cloth(X, Y + 0.05 * S, 0.56 * S, 0.36 * S, 0.08 * S, w.c, w.c2, w.print); Glow(0.2, 0.27, 0.07, 0.15, "50,20,80", 0.16);
            C(w.c2, 0.024, -0.29, 0.328, 0, 0.412, 0.29, 0.328); ctx.restore(); badge(w.print, X, Y + 0.275 * S, 0.055 * S, w.c2);
            if (w.scarf) scarf(w); else { foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(X, Y + 0.2 * S); ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(sd * 0.05 * S, -0.055 * S, sd * 0.085 * S, -0.035 * S); ctx.quadraticCurveTo(sd * 0.1 * S, 0, sd * 0.085 * S, 0.035 * S); ctx.quadraticCurveTo(sd * 0.05 * S, 0.055 * S, 0, 0); ctx.closePath(); ctx.fillStyle = w.c2 == "#ffffff" ? "#ff5a5a" : w.c2; ctx.fill(); ctx.restore(); } F(0, 0.2, 0.021, 0.024, deep(w.c2 == "#ffffff" ? "#ff5a5a" : w.c2, 0.2)); }
        }
        /// <summary>A sleeve over an arm that hangs from (0, 0).</summary>
        static void sleeve(Wear w)
        {
            if (w.top == "vest") return; bool full = w.top == "sweater"; double l = full ? 0.074 : 0.05; O(0, l, 0.059, l + 0.026, w.c); if (full && w.print == "stripe") foreach (var v in new[] { 0.055, 0.095 }) C(w.c2, 0.016, -0.05, v, 0, v + 0.012, 0.05, v); double e = full ? 0.145 : 0.095; C(w.c2 == "#ffffff" || full ? w.c2 : deep(w.c, 0.1), 0.02, -0.044, e, 0, e + 0.014, 0.044, e);
        }

        // ---------- hats ----------
        static bool girl(Wear w) => w != null && (w.hat == "bow" || w.hat == "flower");
        static void lashes(double du, double v) { foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 3; i++) C("#3a2440", 0.011, sd * (du + 0.042 + i * 0.008), v - 0.052 + i * 0.022, sd * (du + 0.062 + i * 0.008), v - 0.06 + i * 0.022, sd * (du + 0.074 + i * 0.008), v - 0.078 + i * 0.024); }
        static void bowTie(double u, double v, double b, string c, double rot)
        {
            ctx.save(); ctx.translate(X + u * S, Y + v * S); ctx.rotate(rot); b *= S; foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(sd * b * 0.7, -b * 1.05, sd * b * 1.25, -b * 0.6); ctx.quadraticCurveTo(sd * b * 1.45, b * 0.1, sd * b * 1.2, b * 0.62); ctx.quadraticCurveTo(sd * b * 0.6, b * 0.85, 0, 0); ctx.closePath(); ctx.fillStyle = Vol(sd * b * 0.7, -b * 0.4, b * 1.3, c); ctx.fill(); ctx.lineWidth = b * 0.09; ctx.strokeStyle = deep(c, 0.16); ctx.stroke(); PetArt.flat(sd * b * 0.62, -b * 0.04, b * 0.24, b * 0.07, deep(c, 0.18), sd * 0.1); }
            PetArt.flat(0, 0, b * 0.32, b * 0.36, deep(c, 0.18)); PetArt.flat(0, -b * 0.03, b * 0.27, b * 0.3, shade(c, 0.18)); ctx.restore();
        }
        static void hat(Wear w)
        {
            if (w == null || noHat || w.hat == "none") return; string c = w.hc;
            void dome(double half, double y0, double y1, string q) { ctx.beginPath(); ctx.moveTo(X - half * S, Y + y0 * S); ctx.bezierCurveTo(X - half * 1.02 * S, Y + (y1 - (y0 - y1) * 0.28) * S, X + half * 1.02 * S, Y + (y1 - (y0 - y1) * 0.28) * S, X + half * S, Y + y0 * S); ctx.quadraticCurveTo(X, Y + (y0 + 0.05) * S, X - half * S, Y + y0 * S); ctx.closePath(); ctx.fillStyle = Vol(X - half * 0.4 * S, Y + (y1 + 0.03) * S, half * 1.7 * S, q); ctx.fill(); }
            switch (w.hat)
            {
                case "bow": bowTie(0.165, -0.375, 0.078, c, 0.28); break;
                case "flower": for (int i = 0; i < 6; i++) { double a = i * TAU / 6 + 0.3; O(0.18 + Math.cos(a) * 0.047, -0.36 + Math.sin(a) * 0.047, 0.036, 0.036, c); } O(0.18, -0.36, 0.03, 0.03, c == "#ffd12e" ? "#ff8a3d" : "#ffe45c"); break;
                case "cap": dome(0.2, -0.315, -0.475, c); C(deep(c, 0.14), 0.009, 0, -0.47, 0.012, -0.38, 0, -0.295); F(0, -0.478, 0.022, 0.014, deep(c, 0.2)); starPath(X, Y - 0.365 * S, 0.042 * S); ctx.fillStyle = "#ffffff"; ctx.fill(); ctx.beginPath(); ctx.moveTo(X - 0.19 * S, Y - 0.312 * S); ctx.quadraticCurveTo(X, Y - 0.262 * S, X + 0.19 * S, Y - 0.312 * S); ctx.quadraticCurveTo(X + 0.21 * S, Y - 0.268 * S, X + 0.1 * S, Y - 0.246 * S); ctx.quadraticCurveTo(X, Y - 0.23 * S, X - 0.1 * S, Y - 0.246 * S); ctx.quadraticCurveTo(X - 0.21 * S, Y - 0.268 * S, X - 0.19 * S, Y - 0.312 * S); ctx.closePath(); ctx.fillStyle = deep(c, 0.12); ctx.fill(); break;
                case "straw": O(0, -0.345, 0.285, 0.056, deep(c, 0.14)); O(0, -0.353, 0.28, 0.052, c); dome(0.155, -0.36, -0.475, c); C("#ff5a5a", 0.034, -0.15, -0.375, 0, -0.33, 0.15, -0.375); break;
                case "crown": double[] p = { -0.13, -0.36, -0.15, -0.47, -0.075, -0.415, 0, -0.5, 0.075, -0.415, 0.15, -0.47, 0.13, -0.36 }; P("#f5a81f", p); C("#ffe07a", 0.03, -0.128, -0.363, 0, -0.335, 0.128, -0.363); foreach (var (u, v, q) in new[] { (-0.15, -0.485, "#ff5a8c"), (0.0, -0.515, "#4b97ff"), (0.15, -0.485, "#3cc46e") }) O(u, v, 0.023, 0.023, q); break;
                case "chef": O(-0.1, -0.5, 0.11, 0.095, "#ffffff"); O(0.1, -0.5, 0.11, 0.095, "#ffffff"); O(0, -0.54, 0.12, 0.1, "#ffffff"); dome(0.165, -0.345, -0.49, "#ffffff"); foreach (var u in new[] { -0.06, 0.0, 0.06 }) C("#c3cfea", 0.01, u, -0.45, u * 1.1, -0.42, u * 1.1, -0.38); C("#c3cfea", 0.068, -0.155, -0.345, 0, -0.3, 0.155, -0.345); C("#ffffff", 0.055, -0.155, -0.348, 0, -0.303, 0.155, -0.348); break;
                case "beanie": string f = w.c2 == "#ffffff" ? "#ffffff" : w.c2; O(0, -0.5, 0.062, 0.06, f); dome(0.262, -0.29, -0.465, c); foreach (var u in new[] { -0.13, 0.0, 0.13 }) C(deep(c, 0.12), 0.011, u * 0.45, -0.462, u * 1.1, -0.4, u * 1.2, -0.31); C(deep(f, 0.12), 0.076, -0.232, -0.285, 0, -0.232, 0.232, -0.285); C(f, 0.064, -0.232, -0.289, 0, -0.237, 0.232, -0.289); break;
                case "glasses": double ev = HY + 0.005; foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(X + sd * 0.142 * S, Y + ev * S, 0.098 * S, 0, TAU); ctx.fillStyle = "rgba(220,242,255,.16)"; ctx.fill(); ctx.lineWidth = 0.021 * S; ctx.strokeStyle = c; ctx.stroke(); C(c, 0.02, sd * 0.24, ev, sd * 0.28, ev - 0.012, sd * 0.315, ev - 0.008); C("rgba(255,255,255,.75)", 0.012, sd * 0.142 - 0.066, ev - 0.03, sd * 0.142 - 0.055, ev - 0.06, sd * 0.142 - 0.028, ev - 0.075); } C(c, 0.021, -0.046, ev, 0, ev - 0.026, 0.046, ev); break;
            }
        }

        // ---------- shown from other places ----------
        /// <summary>The head with dressed shoulders, for windows and cars; the size and place are those of face.</summary>
        public static void bust(string e, double x, double y, double size)
        {
            if (Painted.can(e)) { Painted.face(e, x, y, size, true); return; }
            if (!LOOKS.TryGetValue(e, out var k)) { animal(e, x, y, size); return; } double s = size * 1.22; ctx.save(); on = wear(e); noFeet = true; at(x, y + 0.15 * s, s); body(k, 0, false); noFeet = false; ctx.restore(); face(e, x, y, size);
        }
        /// <summary>Clothes for the big animals of PetArt: s = the radius of the head at (x, y), the tummy is an ellipse. Drawn between the tummy and the head.</summary>
        public static void petShirt(string e, double x, double y, double s, double cy, double rx, double ry)
        {
            var w = wear(e); if (w == null) return; ctx.save(); ctx.beginPath(); ctx.ellipse(x, cy, rx * 1.025, ry * 1.02, 0, 0, TAU); ctx.clip(); cloth(x, cy - ry * 1.05, rx * 2.1, ry * 2.1, s * 0.27, w.c, w.c2, w.print); if (style == "pyjama") for (int i = 0; i < 14; i++) { double a = i * 2.4, r = 0.25 + i % 4 * 0.22; badge("star", x + Math.cos(a) * r * rx, cy + Math.sin(a) * r * ry + ry * 0.12, s * 0.085, "rgba(255,255,255,.85)"); }
            glow(x + rx * 0.85, cy + ry * 0.2, rx * 0.35, ry * 0.7, "50,20,80", 0.16); ctx.restore(); at(x, y - HY * s / 0.335, s / 0.335);
            if (w.bottom == "overall") { foreach (var sd in new[] { -1, 1 }) C(w.c3, 0.05, sd * 0.2, 0.2, sd * 0.17, 0.27, sd * 0.13, 0.35); rrect(ctx, x - 0.17 * S, Y + 0.33 * S, 0.34 * S, 0.5 * S, 0.04 * S); ctx.fillStyle = w.c3; ctx.fill(); foreach (var sd in new[] { -1, 1 }) F(sd * 0.13, 0.36, 0.026, 0.026, "#ffd95a"); } else if (style != "pyjama") badge(w.print, x, Y + 0.41 * S, 0.075 * S, w.c2);
            if (w.top == "shirt" || style == "pyjama") { foreach (var sd in new[] { -1, 1 }) P(style == "pyjama" ? shade(w.c, 0.35) : "#ffffff", sd * 0.012, 0.275, sd * 0.15, 0.2, sd * 0.125, 0.315); for (int i = 0; i < 2; i++) F(0, 0.36 + i * 0.09, 0.016, 0.016, "#ffffff"); } else C(w.c2, 0.036, -0.2, 0.185, 0, 0.3, 0.2, 0.185);
        }
        /// <summary>The colour of the sleeves, null when bare.</summary>
        public static string sleeveOf(string e) { var w = wear(e); return w == null || w.top == "vest" ? null : w.c; }
        public static void petHat(string e, double x, double y, double s) { var w = wear(e); if (w == null || w.hat == "glasses") return; ctx.save(); at(x, y - HY * s / 0.335 - (w.hat == "cap" || w.hat == "straw" || w.hat == "crown" ? s * 0.13 : s * 0.05), s / 0.335); hat(w); ctx.restore(); }
    }
}
