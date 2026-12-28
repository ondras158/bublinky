using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Painted machines "m_…", the school bus "bus_…", the town "t_…", places to go to "g_…" and the rocket "r_…".</summary>
    public static partial class Painted
    {
        /// <summary>Height of a picture divided by its width.</summary>
        public static double ratio(string key) { var i = get(key); return i == null ? 1 : (double)i.height / i.width; }
        public static Img picture(string key) => get(key);
        /// <summary>A picture h high standing on (x, y); false = there is none.</summary>
        public static bool standing(string key, double x, double y, double h, double rot = 0) => prop(key) && prop(key, x, y, h / ratio(key), rot, 0.5, 0.985);
        /// <summary>Part of a picture into a box.</summary>
        public static bool part(string key, double u0, double v0, double u1, double v1, double x, double y, double w, double h) { if (!prop(key)) return false; slice(get(key), u0, v0, u1, v1, x, y, w, h); return true; }
    }

    public static partial class BuildArt
    {
        static bool painted => Painted.prop("bus_0") && Painted.prop("m_digger");
        /// <summary>A machine's body w wide with its lower left corner at (x, y) and an animal behind the glass; the middle of the window and its corners are in parts of the picture.</summary>
        static void machineBody(string key, double x, double y, double w, string e, double cx, double cy, double size, params double[] glass)
        {
            double h = w * Painted.ratio(key), top = y - h; Painted.prop(key, x, y, w, 0, 0, 1); ctx.save(); ctx.beginPath(); for (int i = 0; i < glass.Length; i += 2) { double px = x + glass[i] * w, py = top + glass[i + 1] * h; if (i == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py); } ctx.closePath(); ctx.clip();
            builder(e, x + cx * w, top + cy * h + Math.sin(t * 5) * 1.2, size * w, "#ff8a1f"); double g = 0.16 * w, gx = x + (cx + 0.05) * w; poly("rgba(255,255,255,.26)", 0, gx, top, gx + g * 0.6, top, gx - g * 0.9, y, gx - g * 1.5, y); ctx.restore();
        }
        /// <summary>Crawler tracks: the painted belt with links that run along its edge.</summary>
        static void paintedTracks(double x, double y, double w, double spin)
        {
            double h = w * Painted.ratio("m_tracks"), r = h * 0.42; Painted.prop("m_tracks", x, y + 2, w, 0, 0, 1); if (Math.abs(spin) < 0.001) return;
            double step = w * 0.074, off = ((spin * 9) % step + step) % step; for (double q = r; q < w - r; q += step) { double a = q + off, b = q + step - off; if (a < w - r) box(x + a, y - h + 1.5, step * 0.45, 5, 2, "#5a5a63"); if (b < w - r) box(x + b, y - 4, step * 0.45, 5, 2, "#5a5a63"); }
        }
        static readonly double[] CAB = { 0.22, 0.165, 0.485, 0.165, 0.505, 0.2, 0.505, 0.55, 0.43, 0.62, 0.33, 0.745, 0.1, 0.745, 0.095, 0.68 };

        static void paintedDozer(double spin, string e)
        {
            double bob = Math.sin(spin * 4) * 1.3, lift = Math.sin(spin * 2.3) * 1.5; line("#4a4a52", 13, -20, -30, -66, -36 + lift); line("#8b8b94", 6, -20, -32, -66, -38 + lift);
            ctx.save(); ctx.translate(0, bob); ctx.rotate(Math.sin(spin * 3) * 0.006); smoke(-20, -142, 11); machineBody("m_dozer", -80, -44, 204, e, 0.635, 0.45, 0.27, 0.5, 0.165, 0.77, 0.165, 0.785, 0.7, 0.485, 0.7); ctx.restore();
            paintedTracks(-72, 0, 176, -spin * 2); Painted.prop("m_blade", -166, 4 + lift, 114, 0, 0, 1);
        }
        static void paintedTruck(double spin, double load, string e)
        {
            ctx.save(); ctx.translate(0, Math.sin(spin * 4) * 1.2);
            if (load > 0) { Scenes.ball(48, -146, 66, 10 + load * 34, "#ffe6a8", "#ffc96a", "#e0a045"); Scenes.ball(20, -146, 34, 8 + load * 20, "#ffe6a8", "#ffd07a", "#e6ab52"); }
            machineBody("m_truck", -132, -20, 262, e, 0.215, 0.37, 0.2, 0.13, 0.215, 0.32, 0.215, 0.325, 0.51, 0.09, 0.51); ctx.restore();
            foreach (var u in new[] { 0.245, 0.745 }) Painted.prop("m_wheel", -132 + u * 262, -29, 60, -spin * 2);
        }
        static void paintedDigger(double bx, double by, bool full, string e, double curl)
        {
            const double D = Math.PI / 180; paintedTracks(-88, 0, 190, 0); ctx.translate(0, Math.sin(t * 24) * 0.5);
            double sx = -40, sy = -96, dx = bx - sx, dy = by - 34 - sy, L1 = 150, L2 = 130, d = Math.min(L1 + L2 - 4, Math.max(40, Math.hypot(dx, dy))), a0 = Math.atan2(dy, dx), a1 = Math.acos(Math.max(-1, Math.min(1, (L1 * L1 + d * d - L2 * L2) / (2 * L1 * d))));
            double A = a0 + a1, ex = sx + Math.cos(A) * L1, ey = sy + Math.sin(A) * L1, hx = sx + Math.cos(a0) * d, hy = sy + Math.sin(a0) * d, B = Math.atan2(hy - ey, hx - ex);
            Painted.prop("m_bucket", hx, hy, 88, curl, 0.68, 0.13);
            if (full) { ctx.save(); ctx.translate(hx, hy); ctx.rotate(curl); Scenes.ball(-36, 34, 25, 21, "#ffe6a8", "#ffc96a", "#e0a045"); flat(-42, 26, 8, 5, "#ffe6a8"); ctx.restore(); }
            Painted.prop("m_stick", ex, ey, 177, B - 12.4 * D, 0.155, 0.36); Painted.prop("m_boom", sx, sy, 184, A - 209.3 * D, 0.86, 0.79);
            smoke(74, -166, 11); machineBody("m_digger", -84, -50, 196, e, 0.33, 0.44, 0.38, CAB);
        }
        static void paintedWrecker(string e, double spin)
        {
            line("#4a4a52", 9, 52, -120, 68, -164); line("#8b8b94", 4, 51, -121, 67, -164); paintedTracks(-90, 0, 192, spin); ctx.translate(0, Math.sin(t * 22) * 0.4); smoke(60, -164, 11); pin(68, -164, 7); machineBody("m_crane", -84, -50, 192, e, 0.33, 0.44, 0.38, CAB);
        }

        // ---------- the school bus ----------
        // the picture is 1000 x 487; one of its pixels = K units, its upper left corner lies at (BX, BY)
        const double K = 0.4633, BX = -224.2, BY = -248.6; static double PX(double u) => BX + u * K; static double PY(double v) => BY + v * K;
        static int busKey(string c) => Math.max(0, Array.IndexOf(BUS_COLORS, c));
        static void paintedBus(BusLook b, double s)
        {
            glow(0, 2, 250, 16, "30,30,60", 0.45); double drop = (2 - b.air[0] - b.air[1]) * 4; string col = b.col;
            ctx.save(); ctx.translate(0, drop - b.hop); ctx.rotate(b.tilt + (b.air[0] - b.air[1]) * -0.018); flat(PX(199), PY(470), 38, 36, "#1d1d22"); flat(PX(812), PY(470), 38, 36, "#1d1d22");
            void body(string c) => Painted.prop("bus_" + busKey(c), BX, BY, 1000 * K, 0, 0, 0);
            body(b.col); if (b.col2 != null && b.reveal > 0) { ctx.save(); ctx.beginPath(); ctx.rect(-250, -270, 500 * b.reveal, 300); ctx.clip(); body(b.col2); ctx.restore(); if (b.reveal > 0.6) col = b.col2; }
            for (int i = 0; i < 6; i++)
            {
                string e = i == 5 ? b.driver : b.seats[i]; if (e == null) continue; double up = i == 5 ? 1 : easeBack(Math.min(1, b.pop[i])), cx = i == 5 ? PX(806) : seatX(i), cy = i == 5 ? PY(212) : PY(207), j = Math.sin(t * 5 + i * 1.7) * 1.2 + b.hop * 0.25;
                ctx.save(); if (i == 5) { ctx.beginPath(); ctx.moveTo(PX(769), PY(152)); ctx.lineTo(PX(822), PY(152)); ctx.lineTo(PX(856), PY(262)); ctx.lineTo(PX(769), PY(262)); ctx.closePath(); } else rrect(ctx, cx - 20, PY(152), 40, 108 * K, 6); ctx.clip();
                headPic(e, cx, cy + (1 - up) * 54 + j, i == 5 ? 37 : 41, s, i == 5);
                if (i < 5 && Toon.hands(e) && i == (int)(t * 0.45) % 5) { double wv = Math.sin(t * 9), px = cx + 14, py = cy + 14 - Math.min(1, Math.sin(t * 0.45 % 1 * Math.PI) * 2.5) * 15; string fur = Toon.fur(e); ctx.save(); ctx.translate(px, py + 16); ctx.rotate(wv * 0.3); box(-4.5, -13, 9, 30, 4.5, Toon.wear(e)?.c ?? fur); flat(0, -16, 6.4, 6.4, Toon.deep(fur, 0.12)); flat(0, -16.6, 5.8, 5.8, fur); ctx.restore(); }
                if (i == 5) hat(cx + 1, cy - 1 + j, 31, "#3d6fe0"); ctx.restore();
            }
            for (int i = 0; i < 5; i++) shape("rgba(255,255,255,.22)", seatX(i) - 18, PY(215), seatX(i) - 18, PY(180), seatX(i) - 2, PY(154), seatX(i) + 7, PY(154));
            // the door: both halves of the painted one fold away to the sides
            if (b.door > 0.02)
            {
                double x0 = PX(612), x1 = PX(739), y0 = PY(138), h = 322 * K, k = 1 - b.door * 0.76; box(x0, y0, x1 - x0, h, 5, "#38577f"); vbox(x0 + 1, y0 + 1, x1 - x0 - 2, h * 0.62, 5, "#5d8fc0", "#38577f"); for (int i = 0; i < 3; i++) box(x0 + 2 + i * 3, y0 + h - 40 + i * 13, x1 - x0 - 4 - i * 3, 14, 3, new[] { "#4a4468", "#6a6190", "#8b83b0" }[i]);
                string key = "bus_" + busKey(col); double a = 138 / 487.0, z = 460 / 487.0, w = 63.5 * K; Painted.part(key, 0.612, a, 0.6755, z, x0, y0, w * k, h); Painted.part(key, 0.6755, a, 0.739, z, x1 - w * k, y0, w * k, h);
            }
            ctx.font = "800 17px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#2f2a34"; ctx.fillText("SCHOOL BUS", PX(319), PY(325));
            foreach (var k in b.stickers) sticker(k.k, k.x, k.y, 17 * easeBack(Math.min(1, k.s)));
            { double a = -0.55 + Math.sin(b.wiper) * 0.6; ctx.save(); ctx.translate(PX(800), PY(270)); ctx.rotate(a); box(-1.7, -44, 3.4, 44, 1.7, "#2f2a34"); box(-3, -48, 6, 30, 2, "#4a4650"); ctx.restore(); flat(PX(800), PY(270), 4, 4, "#2f2a34"); }
            if (b.lights) { double lx = PX(970), ly = PY(352); flat(lx, ly, 8, 14, "#fff3a8"); flat(lx - 1, ly - 3, 4, 7, "#ffffff"); glow(lx + 6, ly, 46, 42, "255,240,150", 0.85); shape(lin(lx + 6, 0, lx + 114, 0, "rgba(255,240,150,.55)", "rgba(255,240,150,0)"), lx + 5, ly - 9, lx + 114, ly - 43, lx + 114, ly + 57, lx + 5, ly + 9); }
            bool on = b.blinkers && t * 2.4 % 1 < 0.5; for (int i = 0; i < 2; i++) if (b.blinkers && (i == 0) == on) { double lx = PX(i == 0 ? 122 : 752), ly = PY(20); flat(lx, ly, 12, 8, "#ff7a6c"); flat(lx - 3, ly - 3, 4, 2.4, "#ffffff"); glow(lx, ly, 42, 34, "255,80,70", 0.8); }
            if (b.stop >= 0.1) { ctx.save(); ctx.translate(PX(560) - 20 * b.stop, PY(275)); ctx.scale(b.stop, 1); foreach (var (r, c) in new[] { (27.0, "#ffffff"), (23.5, "#f0423c") }) { ctx.beginPath(); for (int i = 0; i < 8; i++) { double a = (i + 0.5) * TAU / 8; ctx.lineTo(Math.cos(a) * r, Math.sin(a) * r); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } ctx.font = "800 17px \"Baloo 2\""; ctx.fillStyle = "#ffffff"; ctx.fillText("STOP", 0, 1.5); ctx.restore(); }
            ctx.restore();
            for (int i = 0; i < 2; i++) { const double R = 34; double q = b.air[i], ry = R * (0.72 + 0.28 * q); ctx.save(); ctx.translate(i == 0 ? BW0 : BW1, -ry); if (q < 0.98) flat(0, ry - 4, R * (1.24 - q * 0.2), 6, "#2a2a30"); ctx.scale(1 + (1 - q) * 0.1, ry / R); Painted.prop("m_wheel", 0, 0, R * 2, b.spin); ctx.restore(); }
        }

        // ---------- the town ----------
        /// <summary>The name of a town picture for the season.</summary>
        static string T(string k) => "t_" + k + (snowy ? "W" : season == AUTUMN && (k == "tree" || k == "apple") ? "A" : "");
        static readonly double[] HOUSE_H = { 212, 252, 224, 230 };
        /// <summary>Windows of the four houses in parts of the picture: middle and half width.</summary>
        static readonly double[][] PANES = { new[] { 0.5, 0.4, 0.08, 0.245, 0.645, 0.06, 0.745, 0.645, 0.06 }, new[] { 0.5, 0.29, 0.09, 0.31, 0.505, 0.08, 0.69, 0.505, 0.08, 0.255, 0.755, 0.045, 0.745, 0.755, 0.045 }, new[] { 0.5, 0.42, 0.08, 0.245, 0.645, 0.06, 0.74, 0.645, 0.06 }, new[] { 0.5, 0.36, 0.08, 0.25, 0.69, 0.06, 0.74, 0.69, 0.06 } };
        static bool paintedHouse(int i, double x, double far, double k, int seed)
        {
            void tree(string c, double u, double h) => Painted.standing(T(c), x + u * k, far + 10 * k, h * k);
            string any(int q) => new[] { "tree", "apple", "fir", "tree", "fir" }[(int)wrapTo(q, 5)]; int n = (int)wrapTo(i * 5 + 2 + seed, 7);
            if (n == 6) { tree("fir", -84, 214); tree("tree", 2, 196); tree("apple", 90, 178); return true; }
            tree(any(i * 3 + seed), 134, 168 + wrapTo(i, 3) * 16); int m = n % 4; string key = "t_h" + m + (snowy ? "W" : ""); double h = HOUSE_H[m] * k; Painted.standing(key, x, far + 12 * k, h);
            double w = h / Painted.ratio(key), cx = x + (m == 0 ? -0.25 : 0.28) * w; for (int j = 0; j < 3; j++) { double q = wrapTo(t * 0.28 + j / 3.0 + i * 0.17, 1); ctx.globalAlpha = (1 - q) * Math.min(1, q * 6) * 0.75; flat(cx - (q * 20 - Math.sin(q * 6 + i) * 4) * k, far + 6 * k - h - q * 46 * k, (6 + q * 10) * k, (5 + q * 9) * k, "#ffffff"); }
            ctx.globalAlpha = 1; Painted.standing(T("bush"), x - 128 * k, far + 16 * k, 44 * k); return true;
        }
        static void paintedLights(int i, double x, double far, double k, int seed)
        {
            int n = (int)wrapTo(i * 5 + 2 + seed, 7); if (n == 6) return; int m = n % 4; string key = "t_h" + m; double h = HOUSE_H[m] * k, w = h / Painted.ratio(key), y0 = far + 12 * k - h * 0.985; var p = PANES[m];
            for (int j = 0; j < p.Length; j += 3) { double a = x + (p[j] - 0.5) * w, b = y0 + p[j + 1] * h, r = p[j + 2] * w; glow(a, b, r * 3, r * 3, "255,205,110", 0.6); rrect(ctx, a - r, b - r * 1.1, r * 2, r * 2.2, r * 0.8); ctx.fillStyle = "#ffdf7e"; ctx.fill(); line("#c98a4a", r * 0.16, a, b - r, a, b + r); line("#c98a4a", r * 0.16, a - r, b, a + r, b); }
        }
        /// <summary>Little trees along the far hill.</summary>
        static void paintedWood(double k, double cam, double s, Func<double, double> hill)
        {
            double step = 74 * k; int a0 = (int)Math.floor(cam * s / step) - 1, a1 = (int)Math.ceil((cam * s + W) / step) + 1; for (int i = a0; i <= a1; i++) { if (wrapTo(i * 5, 7) > 4) continue; double x = i * step - cam * s; Painted.standing(T(wrapTo(i, 3) == 0 ? "tree" : "fir"), x, hill(x) + 5 * k, (46 + wrapTo(i * 3, 4) * 7) * k); }
        }
        static bool paintedGoal(string kind, double x, double y, double s, double joy)
        {
            string key = kind == "school" ? T("school") : kind == "zoo" ? "g_zoo" : kind == "beach" ? "g_beach" : "g_fair"; if (!Painted.prop(key)) return false;
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); glow(0, 0, 210, 12, "20,60,40", 0.4); double sway = joy > 0 ? Math.sin(t * 6) * 0.012 : 0;
            if (kind == "zoo") { void who(string e, double u, double v, double z) => Toon.animal(e, u, v - z * 0.49 - Math.abs(Math.sin(t * 2 + u)) * (4 + joy * 14), z, joy > 0 ? 1 : 0.5); who("🐘", -196, 0, 176); who("🦒", 200, 0, 196); }
            if (kind == "play") { Painted.standing("t_apple", -224, 2, 190); Painted.standing("t_tree", 222, 2, 200); }
            Painted.standing(key, 0, 6, kind == "school" ? 392 : kind == "zoo" ? 330 : kind == "beach" ? 340 : 372, sway); ctx.restore(); return true;
        }
        static bool paintedLight(double x, double y, double k, int on)
        {
            string key = "t_light" + (snowy ? "W" : ""); if (!Painted.prop(key)) return false; double h = 268 * k, w = h / Painted.ratio(key), y0 = y + 4 * k - h * 0.985; Painted.standing(key, x, y + 4 * k, h);
            double cx = x + (snowy ? 0.01 : 0.035) * w, r = h * 0.062; for (int i = 0; i < 3; i++) { double cy = y0 + (snowy ? 0.19 + i * 0.158 : 0.137 + i * 0.167) * h; flat(cx, cy, r, r, i == on ? new[] { "#ff4a3e", "#ffbe2e", "#46e062" }[i] : "rgba(28,24,40,.62)"); if (i == on) { glow(cx, cy, r * 3.2, r * 3.2, i == 0 ? "255,70,60" : i == 1 ? "255,190,50" : "70,220,100", 0.7); flat(cx - r * 0.3, cy - r * 0.35, r * 0.3, r * 0.2, "rgba(255,255,255,.75)", -0.5); } }
            return true;
        }

        // ---------- tools ----------
        static readonly string[] POTS = { "#ffc21a", "m_potY", "#ff5a4e", "m_pot0", "#3d8bff", "m_pot1", "#3cc46e", "m_pot2", "#ff7eb6", "m_potP", "#a066ff", "m_pot3" };
        /// <summary>A bucket of paint of the given colour, w wide.</summary>
        public static bool paintPot(double x, double y, double w, string c) { int i = Array.IndexOf(POTS, c); return i >= 0 && Painted.prop(POTS[i + 1], x, y, w); }
        /// <summary>A part of the rocket by its name; v = the colours.</summary>
        static bool rocketPart(string n, int v)
        {
            string c = new[] { "", "A", "B" }[v % 3]; if (!Painted.prop("r_nose")) return false;
            switch (n)
            {
                case "fl": return Painted.prop("r_fin" + c, 0, 0, 91, 0, 0.5, 0.5, false, 1.48);
                case "fr": return Painted.prop("r_fin" + c, 0, 0, 91, 0, 0.5, 0.5, true, 1.48);
                case "eng": return Painted.part("r_eng", 0, 0.3, 1, 1, -52, -26, 104, 52);
                case "low": return Painted.part("r_low", 0.01, 0.06, 0.99, 0.9, -66, -62, 132, 124);
                case "mid": return Painted.part("r_mid", 0.015, 0.115, 0.985, 0.155, -66, -59, 132, 118);
                case "nose": return Painted.part("r_nose" + c, 0, 0, 1, 1, -68, -52, 136, 104);
                default: { ctx.save(); ctx.beginPath(); ctx.ellipse(0, 0, 44, 44, 0, 0, TAU); ctx.clip(); double rx = 0.36, ry = rx * 355 / 400; Painted.part("r_mid", 0.503 - rx, 0.497 - ry, 0.503 + rx, 0.497 + ry, -45, -45, 90, 90); ctx.restore(); return true; }
            }
        }
    }
}
