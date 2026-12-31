using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Whole animals and the scenery behind the games. Everything has soft outlines in a darker shade of its own colour.
    /// The backdrops do not move, so games paint them once: cachedLayer("scene", key, …).</summary>
    public static partial class Scenes
    {
        const double TAU = Math.PI * 2;

        // ---------- small brushes ----------
        public static void vfill(double x, double y, double w, double h, string a, string b) { var g = ctx.createLinearGradient(0, y, 0, y + h); g.addColorStop(0, a); g.addColorStop(1, b); ctx.fillStyle = g; ctx.fillRect(x, y, w, h); }
        public static void box(double x, double y, double w, double h, double r, string c, double lw = 0) { if (CookArt.solid && c.StartsWith("rgba")) return; rrect(ctx, x, y, w, h, r); ctx.fillStyle = c; ctx.fill(); if (lw > 0) edge(c, lw); else if (wantsInk(c, Math.min(w, h))) inkNow(c, Math.min(w, h)); }
        public static void edge(string c, double lw, double k = -0.4) { ctx.lineWidth = lw; ctx.lineJoin = "round"; ctx.lineCap = "round"; if (Ctx.lineArt) ctx.strokeStyle = shade(c, k); else { ctx.strokeStyle = ink(c); } ctx.stroke(); }
        public static void poly(string c, double lw, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) { if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); if (lw > 0) edge(c, lw); else if (inked) { double a = small(p); if (wantsInk(c, a)) inkNow(c, a); } }
        /// <summary>The smaller side of the box around the points.</summary>
        static double small(double[] p) { double a = 1e9, b = -1e9, d = 1e9, e = -1e9; for (int i = 0; i < p.Length; i += 2) { a = Math.min(a, p[i]); b = Math.max(b, p[i]); d = Math.min(d, p[i + 1]); e = Math.max(e, p[i + 1]); } return Math.min(b - a, e - d); }
        public static void line(string c, double w, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) { if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); } ctx.lineWidth = w; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.strokeStyle = c; ctx.stroke(); }
        /// <summary>The cream-coloured tray behind a row of n toolbar items.</summary>
        public static void tray(int n) { var a = toolbarPos(n, 0); var b = toolbarPos(n, n - 1); rrect(ctx, a.x - a.r - 16, a.y - a.r - 10, b.x - a.x + a.r * 2 + 32, a.r * 2 + 20, 30); ctx.fillStyle = "rgba(255,253,247,.94)"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(90,120,165,.25)"; ctx.stroke(); }

        // ---------- animals with bodies ----------
        sealed class Body { public string c, light, foot, tail; public string mark; }
        /// <summary>Animals whose picture is only a head; the rest already have bodies.</summary>
        static readonly Dictionary<string, Body> BODIES = new Dictionary<string, Body> {
            ["🐄"] = new Body { c = "#fbf8f4", light = "#ffe3e8", foot = "#6b5a55", tail = "tuft", mark = "spots" }, ["🐷"] = new Body { c = "#ffb3c7", light = "#ffd3de", foot = "#e88aa4", tail = "curl" },
            ["🐑"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3550", mark = "wool" }, ["🐐"] = new Body { c = "#f0ebe4", light = "#ffffff", foot = "#8a7a6c", tail = "stub" },
            ["🐴"] = new Body { c = "#a9714a", light = "#c99368", foot = "#4a3328", tail = "horse" }, ["🐶"] = new Body { c = "#e0b07c", light = "#fff0dc", foot = "#e0b07c", tail = "up" },
            ["🐱"] = new Body { c = "#ffa653", light = "#ffe6c8", foot = "#ffa653", tail = "up" }, ["🐰"] = new Body { c = "#ece6e4", light = "#ffffff", foot = "#ece6e4", tail = "puff" },
            ["🐻"] = new Body { c = "#9c6b47", light = "#d9b083", foot = "#9c6b47", tail = "stub" }, ["🦊"] = new Body { c = "#ff8a2a", light = "#fff3e4", foot = "#5a3a30", tail = "bush" },
            ["🐺"] = new Body { c = "#8f96a8", light = "#dfe3ec", foot = "#6d7486", tail = "bush" }, ["🐭"] = new Body { c = "#b9bfca", light = "#e6e9ef", foot = "#ffb3c0", tail = "thin" },
            ["🐘"] = new Body { c = "#a3b0c4", light = "#c3cedd", foot = "#8d9bb2", tail = "tuft" }, ["🦁"] = new Body { c = "#ffb84a", light = "#ffe2ab", foot = "#ffb84a", tail = "lion" },
            ["🐵"] = new Body { c = "#8a5a3a", light = "#eac49a", foot = "#eac49a", tail = "monkey" }, ["🦒"] = new Body { c = "#ffcb5c", light = "#ffe6a8", foot = "#8a5a30", tail = "tuft", mark = "patches" },
            ["🦓"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3550", tail = "tuft", mark = "stripes" }, ["🐯"] = new Body { c = "#ff9d2e", light = "#fff0d8", foot = "#ff9d2e", tail = "up", mark = "tiger" },
            ["🦛"] = new Body { c = "#a39cc2", light = "#c9c4e0", foot = "#8d86ad", tail = "stub" }, ["🐸"] = new Body { c = "#58c46a", light = "#c8f0b4", foot = "#46ab58" },
            ["🐼"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3645", mark = "panda" },
        };
        static readonly HashSet<string> FLOATS = new HashSet<string> { "🐟", "🐙", "🐳", "🐬", "🐝", "🦋" };
        public static bool floats(string e) => FLOATS.Contains(e);
        /// <summary>An animal by its emoji, or a painted thing by its key.</summary>
        public static void figure(string e, double x, double y, double s, double wave = 0) { if (e.IndexOf('_') > 0) Painted.fit(e, x, y, s); else critter(e, x, y, s, wave); }
        /// <summary>A whole sitting animal in a box of size s around (x, y), feet at y + s / 2. wave = 0 to 1 lifts its paws.</summary>
        public static void critter(string e, double x, double y, double s, double wave = 0)
        {
            if (!Ctx.lineArt && Toon.Has(e)) { Toon.animal(e, x, y, s, wave); return; }
            if (!BODIES.TryGetValue(e, out var b)) { animalArt(e, x, y + (floats(e) ? 0 : s * 0.06), s * 0.98); return; }
            double lw = Math.max(1.8, s * 0.014), by = y + s * 0.24, wag = Math.sin(t * 5 + x) * 0.12; string limb = b.mark == "panda" ? "#3a3645" : b.c;
            ctx.save(); ctx.lineCap = "round"; ctx.lineJoin = "round";
            void tube(double w, string c) { ctx.lineWidth = w + lw * 2; ctx.strokeStyle = shade(c, -0.42); ctx.stroke(); ctx.lineWidth = w; ctx.strokeStyle = c; if (Ctx.lineArt) ctx.globalCompositeOperation = "destination-out"; ctx.stroke(); ctx.globalCompositeOperation = "source-over"; }
            ctx.save(); ctx.translate(x + s * 0.17, by + s * 0.1); ctx.rotate(wag);
            switch (b.tail)
            {
                case "up": ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(s * 0.22, s * 0.02, s * 0.2, -s * 0.18); tube(s * 0.055, b.c); break;
                case "monkey": ctx.beginPath(); ctx.moveTo(0, 0); ctx.bezierCurveTo(s * 0.32, s * 0.08, s * 0.3, -s * 0.28, s * 0.17, -s * 0.2); tube(s * 0.04, b.c); break;
                case "thin": ctx.beginPath(); ctx.moveTo(0, s * 0.04); ctx.bezierCurveTo(s * 0.2, s * 0.12, s * 0.2, -s * 0.1, s * 0.32, -s * 0.06); tube(s * 0.02, "#ffb3c0"); break;
                case "tuft": case "lion": ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(s * 0.2, -s * 0.02, s * 0.22, -s * 0.12); tube(s * 0.025, b.c); soft(s * 0.22, -s * 0.15, s * 0.045, s * 0.06, b.tail == "lion" ? "#c8742f" : "#4a4055", lw); break;
                case "bush": soft(s * 0.16, -s * 0.06, s * 0.1, s * 0.19, b.c, lw, 0.6); soft(s * 0.235, -s * 0.17, s * 0.05, s * 0.07, "#ffffff", 0, 0.6); break;
                case "horse": soft(s * 0.12, s * 0.06, s * 0.06, s * 0.17, "#4a3328", lw, -0.5); break;
                case "puff": soft(s * 0.08, s * 0.06, s * 0.07, s * 0.07, "#ffffff", lw); break;
                case "stub": soft(s * 0.07, s * 0.02, s * 0.05, s * 0.045, b.c, lw); break;
                case "curl": ctx.beginPath(); ctx.moveTo(s * 0.02, 0); ctx.bezierCurveTo(s * 0.18, s * 0.02, s * 0.16, -s * 0.12, s * 0.09, -s * 0.07); ctx.bezierCurveTo(s * 0.06, -s * 0.02, s * 0.14, s * 0.02, s * 0.18, -s * 0.05); tube(s * 0.018, b.c); break;
            }
            ctx.restore();
            if (e == "🐸") foreach (var sd in new[] { -1, 1 }) soft(x + sd * s * 0.23, by + s * 0.1, s * 0.12, s * 0.14, b.c, lw, sd * 0.5);
            foreach (var sd in new[] { -1, 1 }) soft(x + sd * s * 0.13, y + s * 0.43, s * 0.105, s * 0.065, b.foot, lw);
            if (b.mark == "wool") { for (int i = 0; i < 10; i++) { double a = i * TAU / 10; soft(x + Math.cos(a) * s * 0.2, by + Math.sin(a) * s * 0.15, s * 0.09, s * 0.09, "#ffffff", lw); } flat(x, by, s * 0.2, s * 0.16, "#ffffff"); }
            else
            {
                soft(x, by, s * 0.225, s * 0.21, b.c, lw);
                ctx.save(); ctx.beginPath(); ctx.ellipse(x, by, s * 0.218, s * 0.203, 0, 0, TAU); ctx.clip();
                if (b.mark == "spots") { flat(x - s * 0.17, by - s * 0.02, s * 0.08, s * 0.1, "#3a3550", 0.4); flat(x + s * 0.19, by + s * 0.1, s * 0.08, s * 0.07, "#3a3550"); }
                if (b.mark == "patches") foreach (var (u, v, r) in new[] { (-0.18, -0.02, 0.05), (0.18, -0.04, 0.05), (-0.17, 0.12, 0.04), (0.18, 0.11, 0.045) }) flat(x + u * s, by + v * s, r * s, r * s * 0.9, "#d08a3a");
                if (b.mark == "stripes" || b.mark == "tiger") for (int i = 0; i < 4; i++) foreach (var sd in new[] { -1, 1 }) line(b.mark == "tiger" ? "#5a3420" : "#3a3550", s * 0.022, x + sd * s * 0.23, by - s * 0.13 + i * s * 0.085, x + sd * s * 0.1, by - s * 0.105 + i * s * 0.085);
                if (b.mark == "panda") ctx.fillStyle = "#3a3645"; if (b.mark == "panda") ctx.fillRect(x - s * 0.3, by - s * 0.22, s * 0.6, s * 0.13);
                ctx.restore();
                if (b.mark != "stripes" && b.mark != "panda") flat(x, by + s * 0.045, s * 0.125, s * 0.14, b.light);
            }
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(x + sd * s * 0.165, by - s * 0.08); ctx.rotate(sd * (-0.3 - wave * (2.0 + Math.sin(t * 12) * 0.25))); soft(0, s * 0.1, s * 0.052, s * 0.115, limb == "#ffffff" && b.mark == "wool" ? "#3a3550" : limb, lw); ctx.restore(); }
            ctx.restore();
            if (e == "🦒") animalArt(e, x, y - s * 0.27, s * 0.82); else animalArt(e, x, y - s * 0.16, s * 0.86);
        }

        // ---------- where the animals live ----------
        /// <summary>The few things in a habitat that move.</summary>
        public static void habitatLife(string h, double hz)
        {
            double k = Math.min(W, H); bool painted = Painted.hasPlace(h) || h == "farm" && Painted.prop("meadow"); if (h != "water" && !(painted && h != "zoo")) sunFace(W * (W > H ? 0.34 : 0.55), TOP + k * 0.05, k * 0.05);
            if (h == "water")
            {
                if (!painted) for (int i = 0; i < 8; i++) { double x = W * (0.12 + i * 0.11), y = H * 0.9, l = k * (0.12 + (i * 5 % 3) * 0.05); if (i == 3) continue; ctx.beginPath(); ctx.moveTo(x, y); for (int j = 1; j <= 5; j++) ctx.lineTo(x + Math.sin(t * 1.4 + i + j * 0.9) * j * k * 0.006, y - l * j / 5); ctx.lineWidth = k * 0.016; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.strokeStyle = i % 2 == 0 ? "#3fb58a" : "#5fcf8f"; ctx.stroke(); }
                ctx.lineWidth = 2.5; for (int i = 0; i < 9; i++) { double p = (t * 0.09 + i * 0.137) % 1, x = W * ((i * 0.37 + 0.08) % 1) + Math.sin(t * 2 + i) * 8, y = H * (0.95 - p), r = 5 + i % 4 * 3; ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.18)"; ctx.fill(); ctx.strokeStyle = "rgba(255,255,255,.7)"; ctx.stroke(); }
            }
            else for (int i = 0; i < 2; i++) { if (i == 0 && painted && h == "farm") Painted.clouds(H * 0.06, k * 0.2); double x = (t * (16 + i * 7) + i * W * 0.5) % (W + 80) - 40, y = hz + k * (0.02 + i * 0.05) + Math.sin(t * 2 + i) * k * 0.03, f = 0.3 + 0.7 * Math.abs(Math.sin(t * 10 + i)), r = k * 0.013; string c = i == 0 ? "#ff8ac0" : "#ffd23f"; flat(x - r * f, y - r * 0.4, r * f, r, c, -0.4); flat(x + r * f, y - r * 0.4, r * f, r, c, 0.4); flat(x, y, r * 0.22, r * 0.9, "#5a4570"); }
        }

        // ---------- rooms and tables ----------
        /// <summary>A children's room: striped wallpaper, window, shelf with toys, wooden floor with a rug.</summary>
        public static void playroom(double fl, string wall = "#ffd98a", bool window = true)
        {
            CookArt.nursery(fl, wall, true, "#ff9dbd", window);
        }
        public static void rug(double x, double y, double rx, double ry) { if (Painted.hasPlace("room")) return; flat(x, y + 5, rx + 3, ry + 3, "rgba(80,40,10,.2)"); flat(x, y, rx + 2.4, ry + 2.4, ink("#ff8fa6")); flat(x, y, rx, ry, "#ff8fa6"); flat(x, y, rx * 0.84, ry * 0.82, "#fff0dc"); flat(x, y, rx * 0.68, ry * 0.66, "#8fd0ee"); flat(x, y, rx * 0.4, ry * 0.38, "#fff0dc"); }
        /// <summary>A wooden table top seen from above.</summary>
        public static void tabletop(string c = "#f5bd74")
        {
            if (Painted.table()) return; ctx.fillStyle = c; ctx.fillRect(0, 0, W, H); double n = 7, ph = H / n; for (int i = 0; i < n; i++) { vfill(0, i * ph, W, ph, shade(c, i % 2 == 0 ? 0.1 : 0.03), c); line(shade(c, -0.2), 2, 0, i * ph, W, i * ph); double x = (i * 311 + 120) % W; ctx.lineWidth = 2; ctx.strokeStyle = shade(c, -0.12); for (int j = 1; j <= 3; j++) { ctx.beginPath(); ctx.ellipse(x, (i + 0.5) * ph, 16 * j, 5 * j, 0, 0, TAU); ctx.stroke(); } line(shade(c, -0.13), 2, x + 90, (i + 0.35) * ph, x + 260, (i + 0.38) * ph); }
        }
    }
}
