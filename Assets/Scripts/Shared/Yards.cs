using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Backdrops in the style of the cooking street for the other games: the building yard, the bus street, a town far away, rooms, the garage, the menu.</summary>
    public static partial class CookArt
    {
        /// <summary>One of n places in cols columns; what stands there is about 290 wide and 200 high.</summary>
        public static (double x, double y, double s) yardSpot(int i, bool wide, int cols, int n)
        {
            int rows = (n + cols - 1) / cols; double k = Math.min(W, H) / 720;
            if (wide && rows == 1) { double y = H * 0.76; return (W * (i + 0.5) / cols, y, Math.min(W / cols / 300, (y - TOP - 10) / 235)); }
            if (wide) { double y1 = H - SAFE_B - 62 * k, step = H * 0.44; return (W * (i % cols + 0.5) / cols + (i < cols ? -10 : 10) * k, i < cols ? y1 - step : y1, Math.min(W / cols / 300, Math.min((step - 40 * k) / 200, (y1 - step - 30 * k) / 200))); }
            double top = TOP + 16, h = (H - top - SAFE_B - 6) / rows; return (cols == 1 ? W / 2 : W * (i % 2 == 0 ? 0.255 : 0.745), top + h * (i / cols + 0.74) + (cols == 1 ? 0 : i % 2 == 0 ? -h * 0.05 : h * 0.06), Math.min(W / cols / 300, h * 0.74 / 200));
        }
        static string far(string c, double k = 0.5) => mix(c, "#cdeefb", k);
        /// <summary>A pale little town on the horizon: towers behind, houses with coloured roofs in front, bushes at their feet.</summary>
        public static void farTown(double gy, double k, bool site = false)
        {
            bool was = inked; inked = false; void pane(string c, double lw = 1.6) { ctx.lineJoin = "round"; ctx.lineWidth = lw * Math.max(0.8, k); ctx.strokeStyle = mix(c, "#5f78b8", 0.34); ctx.stroke(); }
            for (double x = -20 * k; x < W; x += 104 * k) { int i = (int)Math.round(x / (104 * k)) + 3; double w = (62 + i * 37 % 26) * k, h = (120 + i * 53 % 90) * k; string c = i % 2 == 0 ? "#c4e8fa" : "#b9e1f7"; rrect2(x, gy - h, w, h + 20, 6 * k); ctx.fillStyle = c; ctx.fill(); pane(c, 1.2); for (int j = 0; j < h / (26 * k) - 1; j++) for (int m = 0; m < 2; m++) box(x + w * (0.2 + m * 0.36), gy - h + (14 + j * 26) * k, w * 0.22, 12 * k, 2 * k, "#e2f5fe"); }
            if (site) foreach (var u in new[] { 0.36, 0.86 })
            {   // cranes far away
                double x = W * u, h = 230 * k; string c = far("#ffc83a", 0.45); void beam(double x0, double y0, double x1, double y1, double w) { line(mix(c, "#5f78b8", 0.3), w + 2.5 * k, x0, y0, x1, y1); line(c, w, x0, y0, x1, y1); }
                beam(x, gy, x, gy - h, 7 * k); beam(x - 46 * k, gy - h + 14 * k, x + 120 * k, gy - h + 14 * k, 6 * k); beam(x, gy - h - 10 * k, x + 90 * k, gy - h + 12 * k, 2 * k); beam(x, gy - h - 10 * k, x - 40 * k, gy - h + 12 * k, 2 * k); line(mix(c, "#5f78b8", 0.4), 2 * k, x + 90 * k, gy - h + 16 * k, x + 90 * k, gy - h + 62 * k); box(x + 76 * k, gy - h + 62 * k, 28 * k, 16 * k, 3 * k, far("#f0866a", 0.4)); box(x - 50 * k, gy - h + 6 * k, 22 * k, 22 * k, 3 * k, far("#9aa6c8", 0.4));
            }
            string[] walls = { "#ffe2b8", "#ffd0da", "#fff0c4", "#d8f0c8", "#e6dcff" }, tops = { "#f28a72", "#7aa8ec", "#8ccf86", "#c08ae8", "#f5a95a" };
            for (double x = 10 * k; x < W + 60 * k; x += 148 * k)
            {
                int i = (int)Math.round(x / (148 * k)); double w = (92 + i * 29 % 22) * k, h = (58 + i * 41 % 34) * k, q = 34 * k; string c = far(walls[i % 5], 0.3), r = far(tops[(i * 2) % 5], 0.36); rrect2(x - w / 2, gy - h, w, h + 14, 3 * k); ctx.fillStyle = c; ctx.fill(); pane(c);
                if (i % 3 != 1) box(x + w * 0.2, gy - h - q * 0.95, 11 * k, 26 * k, 2, far("#d98a70", 0.4)); ctx.beginPath(); if (i % 2 == 0) { ctx.moveTo(x - w * 0.6, gy - h + 3 * k); ctx.lineTo(x, gy - h - q * 1.25); ctx.lineTo(x + w * 0.6, gy - h + 3 * k); } else { ctx.moveTo(x - w * 0.58, gy - h + 3 * k); ctx.lineTo(x - w * 0.36, gy - h - q * 0.8); ctx.lineTo(x + w * 0.36, gy - h - q * 0.8); ctx.lineTo(x + w * 0.58, gy - h + 3 * k); } ctx.closePath(); ctx.fillStyle = r; ctx.fill(); pane(r, 2);
                foreach (var u in new[] { -0.27, 0.27 }) { rrect2(x + u * w - 9 * k, gy - h + 13 * k, 18 * k, 19 * k, 3 * k); ctx.fillStyle = "#c3eafc"; ctx.fill(); ctx.lineWidth = 2.6 * k; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } if (i % 2 == 0) { flat(x, gy - h - q * 0.42, 6.5 * k, 6.5 * k, "#ffffff"); flat(x, gy - h - q * 0.42, 4.5 * k, 4.5 * k, "#c3eafc"); } rrect2(x - 9 * k, gy - 27 * k, 18 * k, 40 * k, 8 * k); ctx.fillStyle = far(tops[(i + 1) % 5], 0.25); ctx.fill(); pane(r, 1.4);
                paleTree(x + 74 * k, gy + 4, 0.62 * k * (1 + i % 3 * 0.14), i % 2 == 0 ? "#93d8b4" : "#a9dfa0");
            }
            for (double x = 40 * k; x < W + 60 * k; x += 118 * k) paleBush(x, gy + 4, 0.55 * k * (1 + (int)(x / 7) % 3 * 0.2), (int)(x / 9) % 2 == 0 ? "#9fdc9c" : "#8bd4a4"); inked = was;
        }
        static void paleSky(double gy, double k) { vfill(0, 0, W, Math.max(gy + 20, 1), "#7fd6fa", "#dcf7ff"); glow(W * 0.55, gy, W * 0.5, Math.max(40, gy * 0.8), "255,255,255", 0.6); }
        static void tufts(double y0, int n, double z, string a = "#c0ee74", string b = "#6cc438") { for (int i = 0; i < n; i++) { double x = i * 0.618 % 1 * W, y = y0 + 20 * z + i * 0.377 % 1 * (H - y0 - 20 * z), q = 7 * z; foreach (var d in new[] { -1, 0, 1 }) line(i % 3 == 0 ? a : b, 2.6 * z, x + d * q * 0.4, y, x + d * q, y - q * (d == 0 ? 1.5 : 1)); } }
        static void ground(double gy, double z, string light, string c, string low) { vfill(0, gy, W, H - gy, c, low); vfill(0, gy, W, 6 * z, light, light); box(0, gy - 1.6 * z, W, 2.6 * z, 0, mix(c, "#1f5a4a", 0.45)); }
        /// <summary>Behind one building game: sky, the far town with cranes, sand or grass from gy down.</summary>
        public static void workplace(double gy, bool sand)
        { if (Painted.place(sand ? "site" : "town", 0.425, gy)) return;
            double k = Math.min(W, H) / 720, z = k * 1.1; paleSky(gy, k); foreach (var (u, v, r) in new[] { (0.24, 0.2, 0.055), (0.66, 0.13, 0.07), (0.93, 0.3, 0.046), (0.45, 0.33, 0.036) }) cloud(W * u, H * v, k * 720 * r); farTown(gy, k * 1.15, true);
            if (sand) { ground(gy, z, "#fff0c4", "#fbdc9a", "#f0bf72"); for (int i = 0; i < 22; i++) { double x = i * 0.618 % 1 * W, y = gy + (H - gy) * (0.18 + i * 0.377 % 1 * 0.75); if (i % 3 == 0) { flat(x, y + 1.5 * z, 9 * z, 5 * z, "#c9935a"); flat(x, y, 8.4 * z, 4.6 * z, "#e8c08a"); flat(x - 2 * z, y - 1.6 * z, 3 * z, 1.4 * z, "#fbe6c0"); } else curve("rgba(190,125,60,.4)", 2.6 * z, x - 14 * z, y, x, y - 6 * z, x + 14 * z, y); } }
            else { ground(gy, z, "#c9f27c", "#a3e155", "#7ccb3e"); tufts(gy, 30, z); for (int i = 0; i < 14; i++) flower(i * 0.7548 % 1 * W, gy + (H - gy) * (0.25 + i * 0.5698 % 1 * 0.7), 6.5 * z, new[] { "#ffffff", "#ffd95a", "#ff9ec8" }[i % 3]); }
            foreach (var (u, r) in new[] { (0.015, 1.0), (0.985, 1.05) }) grassBush(u * W, gy + 12 * z, r * z);
        }
        // ---------- things lying about the building yard ----------
        static void pipes(double x, double y, double s) { if (Painted.prop("m_pipes", x, y + 4 * s, 112 * s, 0, 0.5, 0.985)) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 2, 56, 9, "rgba(120,70,30,.28)"); foreach (var (u, v) in new[] { (-32.0, -16.0), (0.0, -16.0), (32.0, -16.0), (-16.0, -43.0), (16.0, -43.0) }) { E(u, v, 16, 16, "#9fb0cc"); flat(u, v, 9.5, 9.5, dusk("#9fb0cc", 0.6)); flat(u + 2, v + 2, 7, 7, "#5a5478"); } ctx.restore(); }
        static void brickPile(double x, double y, double s) { if (Painted.prop("m_bricks", x, y + 4 * s, 118 * s, 0, 0.5, 0.985)) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 2, 62, 9, "rgba(120,70,30,.28)"); foreach (var (u, v) in new[] { (-54.0, -18.0), (-17.0, -18.0), (20.0, -18.0), (-36.0, -37.0), (2.0, -37.0), (-17.0, -56.0) }) B(u, v, 35, 18, 4, ((int)(u + v)) % 2 == 0 ? "#f08a62" : "#e5734e", 4, 4, 2.2); ctx.restore(); }
        static void sandHeap(double x, double y, double s) { if (Painted.prop("m_sand", x, y + 8 * s, 122 * s, 0, 0.5, 0.985)) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); L("#b8784a", 6, 14, -30, 20, -62, 30, -92); B(18, -104, 26, 9, 4, "#e2584a", 2, 2, 2); M("#f7c876", 8, -62, 4, -58, -8, -30, -34, 0, -56, 26, -36, 58, -10, 62, 4, 0, 8); foreach (var (u, v) in new[] { (-24.0, -14.0), (6.0, -26.0), (24.0, -10.0) }) flat(u, v, 3, 2, "#dba04e"); ctx.restore(); }
        static void coneAt(double x, double y, double s) { if (Painted.prop("m_cone", x, y + 3 * s, 58 * s, 0, 0.5, 0.985)) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 1, 30, 7, "rgba(120,70,30,.28)"); B(-25, -8, 50, 9, 4, "#f07a2a", 4, 3, 2.2); P("#ff8f3a", 5, -17, -8, -4, -56, 4, -56, 17, -8); P("#fffaf0", 3, -12.6, -24, -8.2, -40, 8.2, -40, 12.6, -24); ctx.restore(); }
        static void barrierAt(double x, double y, double s) { if (Painted.prop("m_barrier", x, y + 4 * s, 122 * s, 0, 0.5, 0.985)) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); foreach (var u in new[] { -40, 40 }) { B(u - 5, -52, 10, 52, 3, "#c9d3e6", 3, 2, 2.2); B(u - 13, -5, 26, 7, 3, "#9aa6c8", 2, 2, 2); } B(-58, -56, 116, 25, 6, "#fffaf0", 4, 4); ctx.save(); rrect2(-57, -55, 114, 23, 5); ctx.clip(); for (int i = 0; i < 5; i++) shape("#ff6b4a", -62 + i * 27, -30, -48 + i * 27, -30, -34 + i * 27, -58, -48 + i * 27, -58); ctx.restore(); rrect2(-58, -56, 116, 25, 6); edgeNow("#ff9a7a", 2.4); foreach (var u in new[] { -40, 40 }) E(u, -64, 8, 8, "#ffc53a", 0, 2.2); ctx.restore(); }
        public static void buildYard(bool wide)
        {
            double k = Math.min(W, H) / 720, z = k * (wide ? 1.1 : 1), gy = wide ? H * 0.2 : H * 0.13; int cols = wide ? 4 : 2, rows = wide ? 2 : 4; Func<int, (double x, double y, double s)> at = i => yardSpot(i, wide, cols, 8);
            if (!Painted.place("site", 0.425, gy)) {
            paleSky(gy, k); foreach (var (u, v, r) in new[] { (0.34, 0.05, 0.036), (0.62, 0.09, 0.045), (0.9, 0.04, 0.04) }) cloud(W * u, Math.max(16, H * v), k * 720 * r); farTown(gy, k * (wide ? 0.85 : 0.75), true);
            ground(gy, z, "#fff0c4", "#fbdf9f", "#f3c884"); for (int i = 0; i < 40; i++) { double x = i * 0.618 % 1 * W, y = gy + 20 * z + i * 0.377 % 1 * (H - gy - 20 * z); if (i % 4 == 0) { flat(x, y + 1.5 * z, 8 * z, 4.6 * z, "#c9935a"); flat(x, y, 7.4 * z, 4.2 * z, "#ecc890"); } else curve("rgba(200,140,70,.38)", 2.4 * z, x - 12 * z, y, x, y - 5 * z, x + 12 * z, y); }
            }
            roads(at, rows, cols, wide, 0.92);
            if (wide)
            {   // a row of things between the two roads
                var a = at(0); var b = at(4); double d = at(1).x - a.x, s = a.s, y = a.y + (b.y - a.y) * 0.3; pipes(a.x + d * 0.5, y, s * 0.8); coneAt(a.x + d * 0.12, y + 6 * s, s * 0.62); brickPile(a.x + d * 1.5, y, s * 0.8); barrierAt(a.x + d * 2.08, y + 2 * s, s * 0.7); sandHeap(a.x + d * 2.56, y, s * 0.9); coneAt(a.x + d * 3.1, y + 6 * s, s * 0.62);
            }
            else for (int r = 0; r < 4; r++) { var a = at(r * 2); double y = a.y - 58 * a.s; switch (r) { case 0: coneAt(W * 0.5, y, a.s * 0.8); break; case 1: brickPile(W * 0.5, y, a.s * 0.6); break; case 2: pipes(W * 0.5, y, a.s * 0.6); break; default: coneAt(W * 0.5, y, a.s * 0.8); break; } }
        }
        public static void busStreet(bool wide)
        {
            double k = Math.min(W, H) / 720, z = k * 1.1, gy = wide ? H * 0.34 : H * 0.15; int cols = wide ? 3 : 1, rows = wide ? 1 : 3; Func<int, (double x, double y, double s)> at = i => yardSpot(i, wide, cols, 3);
            if (!Painted.place("town", 0.425, gy)) {
            paleSky(gy, k); foreach (var (u, v, r) in new[] { (0.32, 0.06, 0.045), (0.6, 0.12, 0.055), (0.88, 0.06, 0.045) }) cloud(W * u, Math.max(18, H * v), k * 720 * r); farTown(gy, k * (wide ? 1.2 : 0.8)); ground(gy, z, "#c9f27c", "#a8e45a", "#80cf3f"); tufts(gy, 44, z); for (int i = 0; i < 18; i++) flower(i * 0.7548 % 1 * W, gy + 30 * z + i * 0.5698 % 1 * (H - gy - 40 * z), 6.5 * z, new[] { "#ffffff", "#ffd95a", "#ff9ec8" }[i % 3]);
            }
            roads(at, rows, cols, wide, 1); var a = at(0);
            if (wide) { double d = at(1).x - a.x; for (int i = 0; i < 2; i++) lantern(a.x + d * (i + 0.5), a.y - 52 * a.s, a.s * 1.05); foreach (var (u, s) in new[] { (0.02, 1.2), (0.36, 0.8), (0.64, 0.9), (0.98, 1.2) }) { double y = gy + 44 * z; tree(W * u, y, 125 * z * s, s > 1 ? "#4cc152" : "#62c95a"); } foreach (var (u, q) in new[] { (0.06, 1.0), (0.42, 0.8), (0.72, 0.9), (0.95, 1.0) }) grassBush(W * u, H - 6 * z, q * z); }
            else for (int r = 0; r < 3; r++) { var p = at(r); tree(W * (r % 2 == 0 ? 0.06 : 0.95), p.y - 70 * p.s, 92 * p.s, "#55c455"); lantern(W * (r % 2 == 0 ? 0.95 : 0.06), p.y - 52 * p.s, p.s * 0.8); }
        }

        // ---------- the menu ----------
        public static void menuMeadow()
        {
            double k = Math.min(W, H) / 720, gy = H * 0.7, z = k * 1.15; vfill(0, 0, W, H, "#6fcdfb", "#e2f8ff");
            for (int i = 0; i < 9; i++) { double a = -Math.PI + (i + 0.5) * Math.PI / 9; ctx.beginPath(); ctx.moveTo(W / 2, H); ctx.arc(W / 2, H, Math.hypot(W, H), a - 0.085, a + 0.085); ctx.closePath(); ctx.fillStyle = "rgba(255,255,255,.14)"; ctx.fill(); }
            string[] bow = { "#ffb3b8", "#ffd3a0", "#fff0a6", "#c2efb0", "#b0e0fb", "#d6c4fa" }; for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.ellipse(W / 2, gy + 30 * k, W * 0.47 - i * 15 * k, H * 0.56 - i * 15 * k, 0, Math.PI, TAU); ctx.lineWidth = 15.5 * k; ctx.strokeStyle = bow[i]; ctx.stroke(); }
            foreach (var (u, r) in new[] { (0.1, 0.24), (0.42, 0.3), (0.8, 0.27) }) { ctx.beginPath(); ctx.ellipse(W * u, gy + 12, Math.max(W * r, 200 * k), 150 * k, 0, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#c3eedd"; ctx.fill(); } farTown(gy, k * 1.05);
            hill(gy + 14 * k, 16 * k, 1.2, 0.6, "#a8e45a", "#7ccb3e"); tufts(gy + 40 * k, 46, z); for (int i = 0; i < 22; i++) flower(i * 0.7548 % 1 * W, gy + 50 * k + i * 0.5698 % 1 * (H - gy - 60 * k), 7 * z, new[] { "#ffffff", "#ffd95a", "#ff9ec8", "#c9a4ff" }[i % 4]);
            foreach (var (u, v, s) in new[] { (0.03, 0.87, 1.0), (0.97, 0.88, 1.1), (0.13, 0.8, 0.62), (0.88, 0.8, 0.6) }) tree(W * u, H * v, 165 * k * s, s > 0.9 ? "#45bd50" : "#66cb58"); foreach (var (u, s) in new[] { (0.0, 1.3), (0.17, 0.8), (0.84, 0.85), (1.0, 1.4) }) grassBush(W * u, H + 4 * k, s * z); mushroom(W * 0.1, H - 14 * k, 34 * z); mushroom(W * 0.915, H - 10 * k, 30 * z);
        }

        /// <summary>The meadow of the bubbles, colours and peekaboo: the town far away, trees at the sides, free grass in the middle.</summary>
        public static void meadow()
        {
            double k = Math.min(W, H) / 720, gy = H * 0.74, z = k * 1.15; vfill(0, 0, W, H, "#6fcdfb", "#e2f8ff"); foreach (var (u, r) in new[] { (0.1, 0.24), (0.45, 0.3), (0.84, 0.27) }) { ctx.beginPath(); ctx.ellipse(W * u, gy + 12, Math.max(W * r, 200 * k), 130 * k, 0, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#c3eedd"; ctx.fill(); }
            farTown(gy, k * 0.95); hill(gy + 10 * k, 12 * k, 1.1, 0.8, "#a8e45a", "#74c63a"); tufts(gy + 30 * k, 40, z); foreach (var (u, s) in new[] { (0.04, 1.0), (0.15, 0.7), (0.87, 0.75), (0.97, 1.05) }) tree(W * u, gy + (s > 0.9 ? 46 : 26) * k, 150 * k * s, s > 0.9 ? "#45bd50" : "#66cb58");
            for (int i = 0; i < 20; i++) flower(i * 0.7548 % 1 * W, gy + 46 * k + i * 0.5698 % 1 * (H - gy - 56 * k), 7 * z, new[] { "#ffffff", "#ffd95a", "#ff9ec8", "#c9a4ff" }[i % 4]); foreach (var (u, s) in new[] { (0.0, 1.2), (1.0, 1.3) }) grassBush(W * u, H + 4 * k, s * z); mushroom(W * 0.09, H - 14 * k, 30 * z);
        }

        // ---------- rooms ----------
        static void wallpaper(double fl, double z, string wall, string sign)
        {
            vfill(0, 0, W, fl, lt(wall, 0.35), wall); double q = 92 * z; for (int i = 0; i * q < W; i += 2) { ctx.fillStyle = "rgba(255,255,255,.34)"; ctx.fillRect(i * q, 0, q, fl); }
            for (int r = 0; r * q * 0.8 < fl; r++) for (int i = 0; i * q < W + q; i++) { ctx.save(); ctx.translate(i * q + (r % 2) * q / 2, r * q * 0.8 + 20 * z); ctx.scale(0.08 * z, 0.08 * z); path(sign); ctx.fillStyle = mix(wall, "#8a5ad0", 0.14); ctx.fill(); ctx.restore(); }
        }
        static void floorBoards(double fl, double z)
        {
            vfill(0, fl, W, H - fl, "#f8cf96", "#eab274"); int n = Math.max(2, (int)((H - fl) / (52 * z))); double h = (H - fl) / n; for (int i = 0; i < n; i++) { double y = fl + i * h; if (i > 0) line("rgba(150,85,60,.4)", 2.4 * z, 0, y, W, y); for (double x = (i * 137 % 260) * z; x < W; x += 260 * z) line("rgba(150,85,60,.4)", 2.4 * z, x, y, x, y + h); for (double x = (i * 91 % 190 + 40) * z; x < W; x += 330 * z) line("rgba(255,240,205,.6)", 3 * z, x, y + h * 0.4, x + 46 * z, y + h * 0.4); }
            box(-5, fl - 20 * z, W + 10, 22 * z, 0, "#fffaf2"); box(-5, fl - 21.5 * z, W + 10, 3 * z, 0, "#d9c3cf"); box(-5, fl, W + 10, 3 * z, 0, "#a5644e"); box(-5, fl + 3 * z, W + 10, 9 * z, 0, "rgba(110,50,60,.18)");
        }
        static void toyBlocks(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 2, 62, 9, "rgba(110,50,60,.25)"); foreach (var (u, v, c, sh) in new[] { (-52.0, -48.0, "#ff7a6b", "star"), (2.0, -48.0, "#5cb8ff", "heart"), (-26.0, -97.0, "#ffd12e", "circle") }) { B(u, v, 49, 48, 8, c); ctx.save(); ctx.translate(u + 24, v + 23); ctx.scale(0.15, 0.15); path(sh); ctx.fillStyle = "#fffaf0"; ctx.fill(); ctx.restore(); } ctx.restore(); }
        static void toyBall(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 2, 32, 7, "rgba(110,50,60,.25)"); E(0, -32, 33, 33, "#ff6f8f"); ctx.save(); ctx.beginPath(); ctx.arc(0, -32, 31.5, 0, TAU); ctx.clip(); curve("#fffaf0", 15, -40, -18, 0, -42, 40, -30); curve("#ffd12e", 7, -40, -18, 0, -42, 40, -30); ctx.restore(); flat(-13, -48, 7, 4, "#ffffff", -0.6); ctx.restore(); }
        static void toyShelf(double x, double y, double s)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); foreach (var u in new[] { -84, 84 }) P("#d99a62", 2, u - 6, 8, u + 6, 8, u + 6, 26, u - 6, 16); foreach (var (i, c, h) in new[] { (0, "#ff7a6b", 62.0), (1, "#5cc8ff", 54.0), (2, "#7ed957", 66.0), (3, "#ffd12e", 58.0) }) { B(-102 + i * 17, -h, 16, h, 3, c, 3, 2, 2.2); box(-99 + i * 17, -h + 10, 10, 5, 1, "rgba(255,255,255,.8)"); }
            outlined("toybear", () => Toon.face("🐻", 0, 0, 62), 2, 80, 80); ctx.restore(); ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.translate(74, -2); plant(0, 1.25, "#7fb8f0", "#ff8fc0"); ctx.restore(); ctx.save(); ctx.translate(x, y); ctx.scale(s, s); B(-115, -2, 230, 14, 6, "#f0b878", 4, 4, 3); ctx.restore();
        }
        /// <summary>A children's room. middle: the window hangs in the middle, otherwise at both sides.</summary>
        public static void nursery(double fl, string wall, bool middle, string cloth = "#ff9dbd", bool glass = true)
        {
            if (Painted.place("room", 0.566, fl, 0.355, 0.475)) return;
            double k = Math.min(W, H) / 720; bool wide = W > H; double z = wide ? Math.min(k * 1.15, fl / 470) : k * 1.2; wallpaper(fl, z, wall, "star");
            void window(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); bigWindow(0, 0, 200, 170, "#ffffff", false); curtains(0, 0, 200, 170, cloth); ctx.restore(); }
            flags(-10, W + 10, 6 * z, z, "#ff8fb0"); floorBoards(fl, z);
            if (middle) { if (wide && glass) window(W / 2, 62 * z, z * 0.95); toyBlocks(W * (wide ? 0.09 : 0.14), fl + (H - fl) * 0.34, z * 0.9); toyBall(W * (wide ? 0.92 : 0.88), fl + (H - fl) * 0.36, z * 1.1); }
            else if (wide) { window(W * 0.115, 150 * z, z * 0.8); toyBall(W * 0.05, fl + (H - fl) * 0.7, z); toyBlocks(W * 0.95, fl + (H - fl) * 0.8, z * 0.8); }
        }
        public static void musicRoom()
        {
            double k = Math.min(W, H) / 720, z = k * 1.15; wallpaper(H, z, "#ffe0ea", "star"); if (W < H) flags(-10, W + 10, 6 * z, z, "#ff8fb0"); string[] cs = { "#ffb3cb", "#b9d8ff", "#ffe08a", "#c4ecb0", "#d9c4ff" };
            for (int i = 0; i < 9; i++) { double x = W * (0.04 + i * 0.618 % 1 * 0.92), y = H * (0.2 + i * 0.377 % 1 * 0.7), s = (1 + i % 3 * 0.3) * z; string c = cs[i % 5]; flat(x - 9 * s, y + 14 * s, 11 * s, 8.5 * s, c, -0.35); line(c, 5 * s, x, y + 12 * s, x, y - 26 * s); line(c, 7 * s, x, y - 25 * s, x + 14 * s, y - 16 * s); }
        }
        /// <summary>Flags, a shelf and tyres in the workshop of the bus.</summary>
        public static void busWorkshop(double gy, double k)
        {
            flags(-10, W + 10, 4 * k, k, "#ff9a5a"); bool wide = W > H; double x = W * (wide ? 0.4 : 0.5), y = wide ? 150 * k : gy * 0.42; ctx.save(); ctx.translate(x, y); ctx.scale(k, k); foreach (var u in new[] { -84, 84 }) P("#d99a62", 2, u - 6, 8, u + 6, 8, u + 6, 26, u - 6, 16); for (int i = 0; i < 4; i++) { string c = new[] { "#ff5a5a", "#3d9bff", "#ffc52e", "#4fc46a" }[i]; double u = -78 + i * 52; B(u - 19, -46, 38, 46, 5, "#e8eef8", 4, 4); box(u - 17.5, -32, 35, 20, 0, c); B(u - 21, -51, 42, 8, 3, c, 3, 3, 2.2); } B(-115, -2, 230, 14, 6, "#f0b878", 4, 4, 3); ctx.restore();
            ctx.save(); ctx.translate(W * 0.045, gy + 20 * k); ctx.scale(k, k); for (int i = 0; i < 4; i++) { B(-52 + i % 2 * 5, -32 - i * 31, 104, 31, 15, "#5a5478"); for (int j = 0; j < 6; j++) line("#403a5e", 3.4, -36 + i % 2 * 5 + j * 15, -26 - i * 31, -40 + i % 2 * 5 + j * 15, -9 - i * 31); } flat(3, -126, 34, 6, "#403a5e"); ctx.restore();
        }
        /// <summary>The workshop behind the car of the merry ride; g = length of the car, y = where it stands.</summary>
        public static void workshop(double g, double y, double fl)
        {
            double k = Math.min(W, H) / 720; bool wide = W > H; double z = wide ? Math.min(k * 1.1, fl / 470) : k * 1.2; wallpaper(fl, z, "#d9ccff", "star"); flags(-10, W + 10, 6 * z, z, "#ff9a5a"); floorBoards(fl, z);
            // the rolling door behind the car
            double w = g * 1.56, x = W / 2 - w / 2, top = y - g * 1.02; B(x - 10 * z, top - 10 * z, w + 20 * z, fl - top + 10 * z, 20 * z, "#ffb84a", 8 * z, 6 * z, 3); B(x + 4 * z, top + 6 * z, w - 8 * z, fl - top - 6 * z, 12 * z, "#8f7be0", 5, 4, 2.4); int n = 9; double h = (fl - top - 16 * z) / n; for (int i = 0; i < n; i++) { box(x + 14 * z, top + 14 * z + i * h, w - 28 * z, h * 0.66, 6 * z, "#a997f0"); box(x + 18 * z, top + 16 * z + i * h, w - 36 * z, h * 0.14, 3 * z, "#c3b5f8"); }
            if (wide)
            {   // tools on a board, a shelf with paints, tyres, a tool box
                double lx = (x - 10 * z) / 2, rx = W - lx, s = Math.min(z, lx * 2 / 270); ctx.save(); ctx.translate(lx, top + 70 * z); ctx.scale(s, s); B(-104, 0, 208, 150, 14, "#f6d3a0"); for (int i = 0; i < 8; i++) for (int j = 0; j < 5; j++) flat(-84 + i * 24, 20 + j * 27, 2.4, 2.4, "#d9a56e"); L("#e2584a", 12, -66, 84, -66, 104, -66, 124); B(-72, 34, 12, 52, 3, "#c9d3e6", 3, 2, 2.2); L("#9fb0cc", 11, -18, 58, -18, 90, -18, 120); E(-18, 42, 17, 17, "#9fb0cc"); E(-18, 38, 7, 9, "#f6d3a0", 0, 2); B(12, 32, 48, 22, 5, "#8a94b8"); B(31, 53, 11, 72, 4, "#e8a05a", 3, 2, 2.2); L("#5cb8ff", 11, 82, 78, 82, 100, 82, 122); B(78.5, 32, 7, 48, 2, "#c9d3e6", 2, 2, 2); ctx.restore();
                ctx.save(); ctx.translate(rx, top + 150 * z); ctx.scale(s, s); foreach (var u in new[] { -84, 84 }) P("#d99a62", 2, u - 6, 8, u + 6, 8, u + 6, 26, u - 6, 16); for (int i = 0; i < 4; i++) { string c = new[] { "#ff5a5a", "#3d9bff", "#ffc52e", "#4fc46a" }[i]; double u = -78 + i * 52; B(u - 19, -46, 38, 46, 5, "#e8eef8", 4, 4); box(u - 17.5, -32, 35, 20, 0, c); B(u - 21, -51, 42, 8, 3, c, 3, 3, 2.2); } B(-115, -2, 230, 14, 6, "#f0b878", 4, 4, 3); ctx.restore();
                ctx.save(); ctx.translate(lx * 0.9, fl + 34 * z); ctx.scale(s, s); for (int i = 0; i < 3; i++) { B(-52 + i % 2 * 5, -32 - i * 31, 104, 31, 15, "#5a5478"); for (int j = 0; j < 6; j++) line("#403a5e", 3.4, -36 + i % 2 * 5 + j * 15, -26 - i * 31, -40 + i % 2 * 5 + j * 15, -9 - i * 31); } flat(3, -95, 34, 6, "#403a5e"); ctx.restore();
                ctx.save(); ctx.translate(rx, fl + 30 * z); ctx.scale(s, s); flat(0, 1, 66, 9, "rgba(110,50,60,.25)"); L("#5a5478", 7, -20, -62, 0, -84, 20, -62); B(-58, -62, 116, 62, 9, "#ff6b5a", 6, 6); B(-62, -66, 124, 20, 7, "#ff8f7a", 4, 4); B(-11, -54, 22, 17, 4, "#ffd95a", 3, 3, 2.2); ctx.restore();
            }
        }
    }
}
