using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>The street with the six restaurants and their kitchens. Style: clear shapes with a thin darker edge, one shadow side, many small things around, a pale background.</summary>
    public static partial class CookArt
    {
        // ---------- drawing with an edge ----------
        /// <summary>The colour of the edge belongs to the colour inside: darker and a little violet.</summary>
        static string dusk(string c, double k = 0.5) => mix(c, "#4a1f58", k);
        static void edgeNow(string c, double lw) { ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.lineWidth = lw; ctx.strokeStyle = dusk(c); ctx.stroke(); }
        /// <summary>A shape: shadow on the right and below (dx, dy wide), a light seam on the left, the edge around it.</summary>
        static void art(string c, Action path, double dx = 6, double dy = 5, double lw = 2.6)
        {
            path(); ctx.fillStyle = mix(dk(c, 0.1), "#b0489a", 0.13); ctx.fill(); ctx.save(); path(); ctx.clip();
            ctx.save(); ctx.translate(-dx, -dy); path(); ctx.fillStyle = lt(c, 0.28); ctx.fill(); ctx.restore();
            ctx.save(); ctx.translate(-dx, -dy); path(); ctx.clip(); ctx.translate(dx * 0.5 + 3, dy * 0.5 + 3); path(); ctx.fillStyle = c; ctx.fill(); ctx.restore(); ctx.restore(); path(); edgeNow(c, lw);
        }
        static void B(double x, double y, double w, double h, double r, string c, double dx = 6, double dy = 5, double lw = 2.6) => art(c, () => rrect2(x, y, w, h, r), dx, dy, lw);
        static void rrect2(double x, double y, double w, double h, double r) { ctx.beginPath(); rrect(ctx, x, y, w, h, r); }
        static void E(double x, double y, double rx, double ry, string c, double rot = 0, double lw = 2.6) { art(c, () => { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, rot, 0, TAU); }, rx * 0.17, ry * 0.17, lw); if (rx > 5) flat(x - rx * 0.42, y - ry * 0.45, rx * 0.2, ry * 0.13, "rgba(255,255,255,.8)", -0.6); }
        /// <summary>A polygon.</summary>
        static void P(string c, double dx, params double[] p) => art(c, () => { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); ctx.closePath(); }, dx, dx * 0.7);
        /// <summary>A soft closed shape through the middles between the points.</summary>
        static void M(string c, double dx, params double[] p) => art(c, () => soft(p), dx, dx * 0.8);
        static void soft(double[] p) { int n = p.Length / 2; double mx(int i) => (p[i % n * 2] + p[(i + 1) % n * 2]) / 2; double my(int i) => (p[i % n * 2 + 1] + p[(i + 1) % n * 2 + 1]) / 2; ctx.beginPath(); ctx.moveTo(mx(0), my(0)); for (int i = 1; i <= n; i++) ctx.quadraticCurveTo(p[i % n * 2], p[i % n * 2 + 1], mx(i), my(i)); ctx.closePath(); }
        /// <summary>A thick bent line with an edge.</summary>
        static void L(string c, double w, double x0, double y0, double cx, double cy, double x1, double y1) { curve(dusk(c), w + 5, x0, y0, cx, cy, x1, y1); curve(c, w, x0, y0, cx, cy, x1, y1); curve(lt(c, 0.4), w * 0.3, x0 - w * 0.18, y0 - w * 0.12, cx - w * 0.18, cy - w * 0.12, x1 - w * 0.18, y1 - w * 0.12); }
        /// <summary>Icing that runs down from y; wave after wave between x0 and x1.</summary>
        static void drip(string c, double x0, double x1, double y, double h, int n, int seed = 0)
        {
            double q = (x1 - x0) / n; art(c, () =>
            {
                ctx.beginPath(); ctx.moveTo(x0 - 4, y); ctx.quadraticCurveTo(x0 - 4, y - 9, x0 + 6, y - 9); ctx.lineTo(x1 - 6, y - 9); ctx.quadraticCurveTo(x1 + 4, y - 9, x1 + 4, y);
                for (int i = 0; i < n; i++) { double x = x1 - i * q, d = h * (0.45 + (i * 7 + seed * 3) % 5 * 0.16); ctx.lineTo(x, y + 4); ctx.bezierCurveTo(x, y + d, x - q * 0.7, y + d, x - q * 0.7, y + 4); ctx.quadraticCurveTo(x - q * 0.85, y - 1, x - q, y + 4); }
                ctx.closePath();
            }, 3, 4); for (int i = 1; i < n; i += 2) flat(x0 + (i + 0.35) * q, y - 3, q * 0.24, 1.8, "rgba(255,255,255,.75)");
        }

        // ---------- pieces of the houses ----------
        static void win(double x, double y, double w, double h, string frame, bool box = true, double r = 8)
        {
            B(x - w / 2 - 5, y - 5, w + 10, h + 10, r + 4, frame, 3, 3); ctx.save(); rrect2(x - w / 2, y, w, h, r); ctx.fillStyle = lin(0, y, 0, y + h, "#5db9ee", "#b9ecff"); ctx.fill(); ctx.clip();
            ctx.fillStyle = "rgba(255,255,255,.5)"; ctx.beginPath(); ctx.moveTo(x - w * 0.5, y + h * 0.75); ctx.lineTo(x + w * 0.05, y); ctx.lineTo(x + w * 0.28, y); ctx.lineTo(x - w * 0.5, y + h * 1.06); ctx.closePath(); ctx.fill(); ctx.beginPath(); ctx.arc(x - w / 2, y - 3, w * 0.32, 0, TAU); ctx.arc(x + w / 2, y - 3, w * 0.32, 0, TAU); ctx.fillStyle = "rgba(255,250,240,.85)"; ctx.fill(); ctx.restore();
            line(dusk(frame, 0.35), 5, x, y + 1, x, y + h - 1); line(frame, 3, x, y + 1, x, y + h - 1); rrect2(x - w / 2, y, w, h, r); edgeNow(frame, 2);
            if (box) { for (int i = 0; i < 4; i++) { double u = x - w * 0.42 + i * w * 0.28; flat(u, y + h - 1, w * 0.19, 6, i % 2 == 0 ? "#4fb84e" : "#6fd05a"); } for (int i = 0; i < 4; i++) { double u = x - w * 0.4 + i * w * 0.27; flat(u, y + h - 4 + i % 2 * 3, 4, 4, i % 2 == 0 ? "#ff5f92" : "#ffffff"); flat(u, y + h - 4 + i % 2 * 3, 1.6, 1.6, "#ffc21a"); } B(x - w / 2 - 6, y + h + 1, w + 12, 9, 4, frame == "#ffffff" ? "#e8925a" : frame, 2, 2, 2.2); }
        }
        static void gate(double x, double w, double h, string c, string frame = "#fff6e6")
        {
            B(x - w / 2 - 6, -h - 6, w + 12, h + 8, w * 0.5, frame, 3, 3); B(x - w / 2, -h, w, h + 1, w * 0.42, c, 4, 3); ctx.beginPath(); ctx.arc(x, -h * 0.68, w * 0.23, 0, TAU); ctx.fillStyle = "#a5e4ff"; ctx.fill(); edgeNow(c, 2.4); shine(x - w * 0.08, -h * 0.72, w * 0.08, w * 0.04, 0.9);
            foreach (var sd in new[] { -1, 1 }) { rrect2(x + sd * w * 0.2 - w * 0.13, -h * 0.4, w * 0.26, h * 0.3, 4); ctx.fillStyle = dk(c, 0.12); ctx.fill(); } flat(x + w * 0.33, -h * 0.46, 3.2, 3.2, dusk("#ffd12e", 0.4)); flat(x + w * 0.33, -h * 0.47, 2.3, 2.3, "#ffe27a"); B(x - w / 2 - 11, -2, w + 22, 8, 4, "#d8c8c4", 2, 2, 2.2);
        }
        static void tent(double x, double y, double w, double h, string c, string c2 = "#ffffff", int n = 6)
        {
            double q = w / n, sp = 7; for (int i = 0; i < n; i++) { string f = i % 2 == 0 ? c : c2; double a = -w / 2 + i * q, b = a + q, k = (w - sp * 2) / w; int j = i; ctx.beginPath(); ctx.moveTo(x + a * k, y); ctx.lineTo(x + b * k, y); ctx.lineTo(x + b, y + h); ctx.quadraticCurveTo(x + b - q * 0.05, y + h + q * 0.5, x + a + q / 2, y + h + q * 0.5); ctx.quadraticCurveTo(x + a + q * 0.05, y + h + q * 0.5, x + a, y + h); ctx.closePath(); ctx.fillStyle = lin(0, y, 0, y + h + q * 0.5, lt(f, 0.2), f, mix(f, "#b0489a", 0.15)); ctx.fill(); edgeNow(f == "#ffffff" ? "#e3cfe0" : f, 2); }
            B(x - w / 2 + sp - 3, y - 5, w - sp * 2 + 6, 8, 4, c, 2, 2, 2.2);
        }
        static void plant(double x, double s, string pot = "#e2784a", string fl = "#ff6f9f")
        {
            ctx.save(); ctx.translate(x, 2); ctx.scale(s, s); foreach (var (r, l) in new[] { (-0.75, 24.0), (0.75, 24.0), (-0.3, 32.0), (0.35, 31.0) }) { ctx.save(); ctx.translate(0, -16); ctx.rotate(r); art("#52bd55", () => { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(-9, -l * 0.6, 0, -l); ctx.quadraticCurveTo(9, -l * 0.6, 0, 0); ctx.closePath(); }, 3, 1, 2); ctx.restore(); }
            foreach (var (u, v) in new[] { (-13.0, -36.0), (12.0, -38.0), (0.0, -48.0) }) { for (int i = 0; i < 5; i++) { double a = i * TAU / 5; flat(u + Math.cos(a) * 4, v + Math.sin(a) * 4, 3.6, 3.6, fl); } flat(u, v, 2.6, 2.6, "#ffe27a"); } P(pot, 3, -12, -16, 12, -16, 9, 1, -9, 1); B(-14, -20, 28, 7, 3, pot, 2, 2, 2.2); ctx.restore();
        }
        /// <summary>A board hanging from an arm on the wall; sd = the side it points to.</summary>
        static void hang(double x, double y, int sd, string c, Action paint) { L("#8a5a3c", 4, x, y, x + sd * 16, y - 3, x + sd * 36, y); foreach (var u in new[] { 12, 32 }) line("#8a5a3c", 2, x + sd * u, y, x + sd * u, y + 8); B(x + sd * 22 - 18, y + 7, 36, 32, 9, c, 3, 3); ctx.save(); ctx.translate(x + sd * 22, y + 23); paint(); ctx.restore(); }
        static void dollops(string c, double x0, double x1, double y, double r, int n) { for (int i = 0; i < n; i++) { double x = x0 + (x1 - x0) * i / (n - 1.0); M(c, r * 0.3, x - r * 1.35, y + r, x - r * 1.35, y - r * 0.5, x - r * 0.3, y - r * 1.5, x + r * 0.5, y - r * 1.5, x + r * 1.35, y - r * 0.5, x + r * 1.35, y + r); if (n < 6) curve(mix(c, "#b0489a", 0.25), 1.8, x - r * 0.5, y + r * 0.1, x, y + r * 0.45, x + r * 0.5, y); } }
        static void berry(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); M("#ff4358", 3, -13, -9, 0, -14, 13, -9, 11, 6, 0, 18, -11, 6); foreach (var (u, v) in new[] { (-4.0, -2.0), (3.0, -4.0), (0.0, 4.0), (6.0, 2.0) }) flat(u, v, 1.1, 1.7, "#ffe08a"); foreach (var r in new[] { -1.0, 0.0, 1.0 }) { ctx.save(); ctx.translate(0, -9); ctx.rotate(r); Toon.leaf(0, 2, 4, 9, 0, "#46b550", 0.3); ctx.restore(); } ctx.restore(); }
        static void bulbs(double x0, double y0, double x1, double y1, double sag, int n) { double q(double a, double b, double c, double k) => (1 - k) * (1 - k) * a + 2 * k * (1 - k) * b + k * k * c; double mx = (x0 + x1) / 2, my = (y0 + y1) / 2 + sag * 2; curve("#7a5a78", 1.8, x0, y0, mx, my, x1, y1); for (int i = 0; i < n; i++) { double k = (i + 0.5) / n, x = q(x0, mx, x1, k), y = q(y0, my, y1, k) + 4; string c = new[] { "#ffd12e", "#ff7eb6", "#6fd6ff", "#8fe06a" }[i % 4]; flat(x, y, 5.4, 6.2, dusk(c, 0.35)); flat(x, y, 3.9, 4.7, c); flat(x - 1.2, y - 1.6, 1.1, 1.4, "#ffffff"); } }

        // ---------- the six restaurants: they stand on y = 0, about 220 wide and 215 high ----------
        public static void restaurant(string id)
        {
            switch (id)
            {
                case "pizza": pizzeria(); break;
                case "cakes": cakeHouse(); break;
                case "ice": iceHouse(); break;
                case "burger": burgerHouse(); break;
                case "soup": soupHouse(); break;
                default: witchHouse(); break;
            }
        }
        static void brick(double x, double y, string c = "#e88a5e") { B(x, y, 17, 9, 3, c, 2, 2, 1.8); }
        static void pizzeria()
        {
            // chimney, side wall, front
            B(56, -178, 26, 90, 4, "#d9694a"); for (int i = 0; i < 5; i++) line("rgba(255,225,200,.6)", 2, 58, -160 + i * 14, 76, -160 + i * 14); B(51, -186, 36, 12, 5, "#b84a3a", 3, 3);
            P("#e0a878", 5, 78, -104, 104, -114, 104, -10, 78, 0); B(-88, -108, 170, 108, 10, "#ffe8c4", 9, 4); foreach (var (u, v) in new[] { (-84.0, -18.0), (-66.0, -18.0), (-84.0, -30.0), (58.0, -16.0), (62.0, -28.0), (-84.0, -78.0), (60.0, -84.0) }) brick(u, v);
            // the oven with its fire
            for (int i = 0; i < 9; i++) { double a = Math.PI + i * Math.PI / 8; ctx.save(); ctx.translate(-42 + Math.cos(a) * 34, -34 + Math.sin(a) * 36); ctx.rotate(a); B(-7, -7, 15, 14, 3, i % 2 == 0 ? "#d9694a" : "#f0936a", 2, 2, 2); ctx.restore(); }
            ctx.beginPath(); ctx.arc(-42, -34, 27, Math.PI, TAU); ctx.lineTo(-15, -20); ctx.lineTo(-69, -20); ctx.closePath(); ctx.fillStyle = "#5a2436"; ctx.fill(); glow(-42, -28, 24, 20, "255,150,40", 0.9); flame(-52, -20, 26, false); flame(-32, -20, 24, false); flame(-42, -19, 32, false); B(-82, -22, 80, 11, 5, "#c98a5a", 3, 3); flat(-42, -24, 19, 4.5, "#e59a45"); flat(-42, -25.5, 16, 3.4, "#ffd23f"); flat(-47, -26, 3, 1.5, "#e2372e"); flat(-37, -25, 3, 1.5, "#e2372e");
            gate(40, 36, 66, "#3aa856"); tent(-3, -112, 176, 13, "#e8473a", "#fff6ea", 9);
            // the slice of pizza as a roof
            art("#ffcf45", () => { ctx.beginPath(); ctx.moveTo(-98, -124); ctx.lineTo(2, -218); ctx.quadraticCurveTo(10, -224, 17, -215); ctx.lineTo(96, -124); for (int i = 0; i < 6; i++) { double x = 96 - i * 32.3; ctx.bezierCurveTo(x - 2, -108 + i * 5 % 3 * 6, x - 20, -108 + i * 5 % 3 * 6, x - 22, -122); ctx.lineTo(x - 32, -124); } ctx.closePath(); }, 9, 4);
            foreach (var (u, v, r) in new[] { (-46.0, -146.0, 16.0), (8.0, -180.0, 14.0), (47.0, -146.0, 16.0), (0.0, -138.0, 11.0) }) { E(u, v, r, r * 0.92, "#ef4f3c", 0, 2.4); flat(u + 4, v + 3, 2.6, 2, "#ffb9a4"); flat(u - 3, v + 5, 2, 1.6, "#ffb9a4"); } foreach (var (u, v, a) in new[] { (-22.0, -160.0, 0.5), (28.0, -164.0, -0.7), (-24.0, -132.0, -0.3), (24.0, -130.0, 0.4) }) { flat(u, v, 9.5, 5.4, "#2c7f3c", a); flat(u - 0.6, v - 0.8, 8, 4, "#56c45a", a); }
            L("#e59a45", 17, -104, -128, -58, -182, 2, -222); foreach (var (u, v) in new[] { (-84.0, -152.0), (-56.0, -180.0), (-24.0, -205.0) }) flat(u, v, 4, 2.6, "#c87830", -0.8);
            hang(-86, -94, -1, "#fff6e6", () => food("salami", 0, 0, 22)); for (int i = 0; i < 3; i++) B(74 - i * 2, -9 - i * 9, 34, 9, 2, i % 2 == 0 ? "#f7e3c0" : "#f0a07a", 3, 2, 2); plant(-98, 0.95);
        }
        static void cakeHouse()
        {
            foreach (var (x, c, h) in new[] { (-108.0, "#7fd8ff", 78.0), (106.0, "#ffd12e", 66.0) }) { line(dusk("#ffffff", 0.35), 7, x, 0, x, -h); line("#ffffff", 4, x, 0, x, -h); E(x, -h - 14, 19, 19, c); ctx.beginPath(); for (int i = 0; i < 40; i++) { double a = i * 0.36, r = i * 0.38; if (i == 0) ctx.moveTo(x, -h - 14); else ctx.lineTo(x + Math.cos(a) * r, -h - 14 + Math.sin(a) * r); } ctx.lineWidth = 3.4; ctx.strokeStyle = "#ffffff"; ctx.stroke(); }
            B(-96, -74, 192, 74, 18, "#ffd9a0", 10, 4); for (int i = 0; i < 11; i++) if (Math.abs(i - 5) > 1) { double x = -85 + i * 17; line("rgba(214,140,70,.45)", 3, x, -40, x, -4); }
            drip("#ff86b8", -98, 98, -72, 30, 7, 1); B(-72, -134, 144, 62, 16, "#ffb3d1", 9, 4); foreach (var u in new[] { -52, 50 }) win(u, -116, 25, 27, "#ffffff", false, 12); drip("#fffaf2", -74, 74, -134, 26, 6, 2); B(-46, -182, 92, 48, 14, "#c9f0e2", 7, 4); for (int i = 0; i < 5; i++) flat(-34 + i * 17, -152 + i % 2 * 8, 3.4, 3.4, i % 2 == 0 ? "#ff7eb6" : "#ffffff"); drip("#8a4a30", -48, 48, -182, 24, 5, 3);
            // a heart between the windows
            ctx.save(); ctx.translate(0, -100); ctx.scale(0.2, 0.2); art("#ff4f8b", () => path("heart"), 22, 18, 13); ctx.restore(); shine(-9, -106, 4, 2.4, 0.9);
            dollops("#fffaf2", -86, 86, -78, 8, 9); dollops("#ffd6e6", -60, 60, -140, 7.5, 7); foreach (var u in new[] { -34, 34 }) dollops("#fffaf2", u - 0.1, u + 0.1, -186, 8, 2); foreach (var u in new[] { -80, 80 }) berry(u, -90, 0.85); foreach (var u in new[] { -34, 34 }) { E(u, -203, 8, 8, "#e8253a"); curve("#4aa53c", 2.4, u + 1, -210, u + 3, -218, u + 9, -219); } M("#fffaf2", 5, -28, -178, -24, -196, -4, -210, 6, -214, 24, -196, 28, -178); berry(1, -213, 1.15);
            // the door is a chocolate bar, round biscuit windows
            gate(0, 40, 60, "#a5613d", "#fff6e6"); foreach (var u in new[] { -60, 60 }) { E(u, -34, 21, 21, "#eeb066"); ctx.beginPath(); ctx.arc(u, -34, 12, 0, TAU); ctx.fillStyle = "#a5e4ff"; ctx.fill(); edgeNow("#eeb066", 2.2); shine(u - 4, -39, 5, 2.6, 0.95); for (int i = 0; i < 8; i++) { double a = i * TAU / 8 + 0.2; flat(u + Math.cos(a) * 16.4, -34 + Math.sin(a) * 16.4, 1.7, 1.7, "#8a4a30"); } }
            // a little cake on a stand
            box(-93, -9, 6, 10, 2, dusk("#ffffff", 0.35)); E(-90, -10, 24, 5, "#ffffff"); B(-105, -30, 30, 19, 6, "#ffe08a", 4, 3); drip("#ff86b8", -105, -75, -28, 16, 4, 1); E(-90, -39, 5, 5, "#e8253a", 0, 2);
        }
        static void ballScoop(double x, double y, double r, string c) { art(c, () => { ctx.beginPath(); ctx.moveTo(x - r * 1.05, y + r * 0.42); ctx.bezierCurveTo(x - r * 1.12, y - r * 1.3, x + r * 1.12, y - r * 1.3, x + r * 1.05, y + r * 0.42); for (int i = 0; i < 5; i++) { double q = r * 0.43, a = x + r * 1.08 - i * q; ctx.bezierCurveTo(a + 3, y + r * 0.86, a - q - 3, y + r * 0.86, a - q, y + r * 0.5); } ctx.closePath(); }, r * 0.17, r * 0.12); flat(x - r * 0.42, y - r * 0.42, r * 0.22, r * 0.12, "rgba(255,255,255,.85)", -0.7); }
        static void waffleWall(double x, double y, double w, double h, double r) { B(x, y, w, h, r, "#f2b566", 8, 4); ctx.save(); rrect2(x, y, w, h, r); ctx.clip(); for (double u = x - h; u < x + w; u += 19) { line("rgba(190,110,40,.55)", 3, u, y, u + h, y + h); line("rgba(190,110,40,.55)", 3, u, y + h, u + h, y); line("rgba(255,235,180,.6)", 1.6, u + 2.4, y, u + h + 2.4, y + h); } ctx.restore(); rrect2(x, y, w, h, r); edgeNow("#f2b566", 2.6); }
        static void iceHouse()
        {
            // wafer rolls and ice cream on the roof
            ctx.save(); ctx.translate(66, -168); ctx.rotate(0.42); B(-9, -50, 18, 66, 6, "#e8a85a"); for (int i = 0; i < 5; i++) line("#b8703a", 3, -7, -38 + i * 12, 7, -44 + i * 12); ctx.restore(); ballScoop(-46, -136, 42, "#ff9dc8"); ballScoop(48, -136, 42, "#8fe3c0"); ballScoop(0, -168, 45, "#fff0bd");
            art("#8a4a30", () => { ctx.beginPath(); ctx.moveTo(-34, -186); ctx.bezierCurveTo(-28, -220, 28, -220, 34, -186); ctx.bezierCurveTo(38, -164, 24, -166, 20, -180); ctx.bezierCurveTo(14, -160, 2, -160, -2, -180); ctx.bezierCurveTo(-8, -168, -18, -170, -18, -182); ctx.bezierCurveTo(-22, -174, -34, -174, -34, -186); ctx.closePath(); }, 5, 4); shine(-14, -201, 8, 3, 0.6); E(3, -219, 10, 10, "#e8253a"); curve("#4aa53c", 3, 4, -228, 8, -238, 16, -238);
            for (int i = 0; i < 14; i++) { ctx.save(); ctx.translate((i < 7 ? -50 : 52) + Math.cos(i * 2.4) * 27, -144 + Math.sin(i * 2.4) * 17); ctx.rotate(i * 1.3); box(-4, -1.6, 8, 3.2, 1.6, new[] { "#ffffff", "#ffd12e", "#ff5f92", "#5cb8ff" }[i % 4]); ctx.restore(); }
            P("#58b0de", 5, 80, -96, 104, -105, 104, -10, 80, 0); waffleWall(-90, -98, 172, 98, 12); B(-94, -112, 180, 17, 8, "#5cc4f2", 4, 4);
            // the counter with a glass case
            B(-80, -74, 92, 44, 8, "#ffffff", 3, 3); vbox(-75, -69, 82, 36, 5, "#7fd2f5", "#d9f5ff"); foreach (var (u, c) in new[] { (-60.0, "#ff9dc8"), (-35.0, "#fff0bd"), (-10.0, "#a5673f") }) { E(u, -44, 10, 9, c, 0, 2); box(u - 12, -40, 24, 8, 3, "#8794b4"); } ctx.fillStyle = "rgba(255,255,255,.4)"; ctx.beginPath(); ctx.moveTo(-75, -50); ctx.lineTo(-56, -69); ctx.lineTo(-44, -69); ctx.lineTo(-75, -38); ctx.closePath(); ctx.fill();
            B(-86, -32, 104, 13, 6, "#ff86b8", 3, 3); B(-80, -20, 92, 20, 4, "#fff6ea", 5, 3); for (int i = 0; i < 4; i++) flat(-68 + i * 23, -9, 5, 5, new[] { "#ff86b8", "#8fe3c0", "#ffd12e", "#5cc4f2" }[i]); tent(-34, -96, 106, 13, "#ff86b8", "#ffffff", 7); gate(50, 38, 64, "#3a9fe0", "#ffffff");
            // an ice cream cone as a sign
            ctx.save(); ctx.translate(-106, 0); line(dusk("#ffffff", 0.35), 7, 0, 0, 0, -44); line("#ffffff", 4, 0, 0, 0, -44); P("#f2b566", 4, -13, -70, 13, -70, 0, -36); line("rgba(190,110,40,.6)", 2, -7, -66, 4, -46); line("rgba(190,110,40,.6)", 2, 7, -66, -4, -46); ballScoop(0, -80, 16, "#b99cff"); ctx.restore(); plant(96, 0.8, "#5cc4f2", "#ffffff");
        }
        static void burgerHouse()
        {
            // chips in a box on the left, a bottle of ketchup on the right, both behind the house
            for (int i = 0; i < 7; i++) { ctx.save(); ctx.translate(-116 + i * 8, -62); ctx.rotate((i - 3) * 0.09); B(-5, -38 - i * 5 % 3 * 9, 10, 60, 3, "#ffd95a", 3, 2, 2.2); ctx.restore(); } P("#ef4438", 5, -124, -64, -62, -64, -68, 0, -118, 0); ctx.beginPath(); ctx.arc(-93, -66, 20, 0.12, Math.PI - 0.12); ctx.closePath(); ctx.fillStyle = "#c9302e"; ctx.fill(); starPath(-94, -26, 12); ctx.fillStyle = "#ffffff"; ctx.fill();
            P("#d98a4a", 5, 72, -84, 96, -92, 96, -10, 72, 0); B(-74, -86, 148, 86, 12, "#ffeccb", 8, 4); for (int i = 0; i < 6; i++) { box(-70 + i * 24.6, -82, 11, 80, 0, "rgba(255,120,80,.2)"); }
            B(88, -64, 26, 64, 10, "#ef3d33", 5, 4); P("#ffffff", 3, 94, -66, 108, -66, 103, -88, 99, -88); B(91, -46, 20, 24, 5, "#fff6ea", 2, 2, 2); E(101, -34, 5.5, 5.5, "#ef3d33", 0, 1.8);
            // the bun, from below: lettuce, meat, cheese, tomato, top
            B(-92, -108, 184, 24, 12, "#f0ac58", 5, 6); art("#7fd04a", () => { ctx.beginPath(); ctx.moveTo(-102, -116); ctx.lineTo(102, -116); for (int i = 0; i < 9; i++) { double x = 102 - i * 22.7; ctx.bezierCurveTo(x + 4, -98 + i % 2 * 5, x - 18, -96 + i * 3 % 4 * 2, x - 22.7, -108); } ctx.closePath(); }, 3, 5); B(-95, -132, 190, 22, 11, "#8a4d30", 5, 6); for (int i = 0; i < 9; i++) flat(-80 + i * 20, -122 + i % 2 * 5, 5, 2.6, "#6e3822");
            art("#ffc62a", () => { ctx.beginPath(); ctx.moveTo(-98, -138); ctx.lineTo(98, -138); ctx.lineTo(92, -128); ctx.lineTo(66, -127); ctx.lineTo(44, -110); ctx.lineTo(20, -127); ctx.lineTo(-30, -127); ctx.lineTo(-54, -108); ctx.lineTo(-78, -127); ctx.lineTo(-94, -128); ctx.closePath(); }, 3, 4); foreach (var u in new[] { -52, 4, 56 }) B(u - 32, -148, 64, 12, 6, "#f2483a", 3, 4, 2.3);
            art("#f2a94e", () => { ctx.beginPath(); ctx.moveTo(-100, -150); ctx.bezierCurveTo(-106, -236, 106, -236, 100, -150); ctx.quadraticCurveTo(99, -142, 88, -142); ctx.lineTo(-88, -142); ctx.quadraticCurveTo(-99, -142, -100, -150); ctx.closePath(); }, 12, 9); shine(-54, -186, 16, 6.5, 0.6, -0.6);
            for (int i = 0; i < 15; i++) { double u = -66 + i * 9.6, v = -168 - Math.sin(i / 14.0 * Math.PI) * 28 + i * 7 % 4 * 5; flat(u, v + 1.4, 5, 3.2, "#b8703a", i * 1.1); flat(u, v, 4.6, 2.8, "#fff6d8", i * 1.1); }
            gate(0, 42, 64, "#e2543a"); win(-48, -62, 30, 32, "#ffffff"); win(48, -62, 30, 32, "#ffffff"); bulbs(-86, -92, 86, -92, 5, 12); face(0, -165, 1.05);
        }
        static void soupHouse()
        {
            // a ladle leaning over the rim, steam comes alive on its own
            L("#c98a5a", 9, 46, -150, 74, -196, 92, -214); E(95, -217, 8, 8, "#e8a05a"); foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(sd * 96, -84, 17, 15, 0, 0, TAU); ctx.lineWidth = 15; ctx.strokeStyle = dusk("#e8683a"); ctx.stroke(); ctx.lineWidth = 10; ctx.strokeStyle = "#e8683a"; ctx.stroke(); }
            for (int i = 0; i < 7; i++) E(-78 + i * 26, -5, 15, 9 + i % 2 * 3, i % 2 == 0 ? "#b9b4c9" : "#cfcada", 0, 2.4);
            art("#ff8f4a", () => { ctx.beginPath(); ctx.moveTo(-92, -134); ctx.lineTo(92, -134); ctx.bezierCurveTo(102, -70, 96, -8, 66, -6); ctx.lineTo(-66, -6); ctx.bezierCurveTo(-96, -8, -102, -70, -92, -134); ctx.closePath(); }, 14, 7); shine(-79, -88, 5, 24, 0.6, 0.05); foreach (var (u, v) in new[] { (-30.0, -112.0), (30.0, -112.0) }) { for (int i = 0; i < 5; i++) { double a = i * TAU / 5 - 1.57; flat(u + Math.cos(a) * 6, v + Math.sin(a) * 6, 5, 5, "#ffe0a8"); } flat(u, v, 4, 4, "#e8683a"); }
            // soup and what swims in it
            E(0, -136, 98, 21, "#fff0dc"); flat(0, -136, 86, 15, "#d95a2a"); flat(0, -134, 85, 13, "#ffb03a"); foreach (var (f, u, v, s) in new[] { ("s_carrot", -50.0, -146.0, 38.0), ("mushroom", -14.0, -154.0, 46.0), ("s_tomato", 24.0, -145.0, 36.0), ("peas", 54.0, -140.0, 38.0) }) food(f, u, v, s); foreach (var (u, r) in new[] { (-70.0, -0.5), (6.0, 0.2) }) { ctx.save(); ctx.translate(u, -138); ctx.rotate(r); art("#52bd55", () => { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(-13, -16, 0, -34); ctx.quadraticCurveTo(13, -16, 0, 0); ctx.closePath(); }, 3, 1, 2.2); line("#2f8a3c", 1.6, 0, -3, 0, -25); ctx.restore(); }
            art("#fff0dc", () => { ctx.beginPath(); ctx.moveTo(-98, -136); ctx.quadraticCurveTo(-60, -114, 0, -114); ctx.quadraticCurveTo(60, -114, 98, -136); ctx.quadraticCurveTo(100, -126, 96, -122); ctx.quadraticCurveTo(58, -102, 0, -102); ctx.quadraticCurveTo(-58, -102, -96, -122); ctx.quadraticCurveTo(-100, -126, -98, -136); ctx.closePath(); }, 3, 4);
            gate(0, 42, 66, "#4aa84e"); win(-54, -72, 30, 32, "#ffffff"); win(54, -72, 30, 32, "#ffffff");
            // the vegetable bed
            B(-128, -16, 48, 17, 5, "#b8784a", 3, 3); foreach (var u in new[] { -117, -104, -91 }) { foreach (var r in new[] { -0.4, 0.0, 0.4 }) { ctx.save(); ctx.translate(u, -22); ctx.rotate(r); Toon.leaf(0, 0, 4, 19, 0, "#4fb04a", 0.3); ctx.restore(); } E(u, -19, 6, 7, "#ff8a2a", 0, 2); } box(-127, -15, 45, 5, 2, "#c98a5a"); ctx.save(); ctx.translate(100, -16); ctx.scale(0.44, 0.44); foreach (var u in new[] { -30, 30 }) E(u, 6, 26, 32, "#f58a1f", 0, 5); E(0, 7, 26, 35, "#ffa03a", 0, 5); L("#5aa53c", 8, 0, -26, 0, -40, 9, -46); ctx.restore();
        }
        static void witchHouse()
        {
            // a fir and a bent tower
            foreach (var (x, s) in new[] { (98.0, 1.0), (-100.0, 0.76) }) { ctx.save(); ctx.translate(x, 0); ctx.scale(s, s); B(-5, -18, 10, 19, 3, "#8a5a4a", 2, 2); for (int i = 0; i < 3; i++) { double w = 32 - i * 7, y = -14 - i * 25; art(i % 2 == 0 ? "#2fa88a" : "#3cba96", () => { ctx.beginPath(); ctx.moveTo(0, y - 42); ctx.quadraticCurveTo(w * 0.4, y - 14, w, y); ctx.quadraticCurveTo(w * 0.5, y + 9, 0, y + 4); ctx.quadraticCurveTo(-w * 0.5, y + 9, -w, y); ctx.quadraticCurveTo(-w * 0.4, y - 14, 0, y - 42); ctx.closePath(); }, 5, 3); } ctx.restore(); }
            M("#b99ae8", 12, -72, 6, -84, -40, -64, -112, 0, -122, 64, -112, 84, -40, 72, 6, 0, 2); foreach (var (u, v) in new[] { (-58.0, -20.0), (-62.0, -92.0), (52.0, -94.0), (57.0, -16.0), (-26.0, -98.0) }) { B(u, v, 17, 10, 4, "#9a78d8", 2, 2, 1.8); }
            // the hat
            art("#7a45d8", () => { ctx.beginPath(); ctx.moveTo(-76, -112); ctx.quadraticCurveTo(-34, -146, -16, -186); ctx.quadraticCurveTo(-4, -222, 34, -218); ctx.quadraticCurveTo(58, -214, 57, -192); ctx.quadraticCurveTo(40, -202, 32, -186); ctx.quadraticCurveTo(34, -146, 76, -112); ctx.closePath(); }, 11, 4); foreach (var (a, b, c, d) in new[] { (-10.0, -190.0, 12.0, -172.0), (-20.0, -168.0, 0.0, -156.0) }) curve("rgba(70,20,130,.4)", 3, a, b, (a + c) / 2, d + 4, c, d); E(0, -110, 104, 20, "#6a38c4"); flat(-18, -115, 66, 7, "#8a5ae8"); art("#ffc62a", () => { ctx.beginPath(); ctx.moveTo(-66, -136); ctx.quadraticCurveTo(0, -112, 65, -136); ctx.lineTo(74, -118); ctx.quadraticCurveTo(0, -94, -76, -118); ctx.closePath(); }, 3, 4); B(-14, -125, 28, 22, 5, "#fff0a0", 3, 3); box(-7, -119, 14, 10, 2, "#7a45d8");
            foreach (var (u, v, r) in new[] { (6.0, -160.0, 11.0), (-24.0, -147.0, 6.0), (36.0, -143.0, 7.0) }) { starPath(u, v, r); ctx.lineJoin = "round"; ctx.lineWidth = 4; ctx.strokeStyle = dusk("#ffc62a"); ctx.stroke(); ctx.fillStyle = "#ffe45c"; ctx.fill(); } E(57, -190, 7, 7, "#ffd12e");
            gate(0, 42, 62, "#5a3a78", "#d8b8f8"); foreach (var u in new[] { -48, 48 }) { E(u, -58, 18, 20, "#fff0c0"); ctx.beginPath(); ctx.ellipse(u, -58, 13, 15, 0, 0, TAU); ctx.fillStyle = "#ffd95a"; ctx.fill(); line("#b07a3a", 3, u, -72, u, -44); line("#b07a3a", 3, u - 12, -58, u + 12, -58); shine(u - 5, -65, 3, 2, 0.9); } L("#5ab86a", 4, -74, -4, -88, -50, -66, -88); foreach (var (u, v) in new[] { (-78.0, -30.0), (-80.0, -56.0), (-68.0, -80.0) }) { for (int i = 0; i < 5; i++) { double a = i * TAU / 5; flat(u + Math.cos(a) * 4.5, v + Math.sin(a) * 4.5, 4, 4, "#ff8fd0"); } flat(u, v, 3, 3, "#ffe27a"); }
            // cauldron and bottles
            ctx.save(); ctx.translate(76, -2); foreach (var u in new[] { -14, 14 }) B(u - 4, -8, 8, 12, 3, "#3a3550", 2, 2, 2); E(0, -19, 27, 21, "#5a5478"); E(0, -36, 25, 7, "#4a4466"); flat(0, -36, 19, 4.4, "#7fe84a"); foreach (var (u, v, r) in new[] { (-8.0, -43.0, 5.0), (7.0, -46.0, 6.5), (0.0, -56.0, 4.0) }) E(u, v, r, r, "#a5f56a", 0, 1.8); ctx.restore();
            foreach (var (u, c, s) in new[] { (-62.0, "#ff6fb0", 0.9), (-38.0, "#4fc8ff", 0.74) }) { ctx.save(); ctx.translate(u, 3); ctx.scale(s, s); B(-5, -38, 10, 18, 3, "#e8f5ff", 2, 2, 2); E(0, -14, 15, 15, "#e8f5ff"); flat(0, -11, 11.5, 11, c); flat(0, -16, 9, 3, lt(c, 0.5)); B(-6, -44, 12, 8, 3, "#b87a45", 2, 2, 2); ctx.restore(); }
        }

        // ---------- the street ----------
        static void paleTree(double x, double y, double s, string c = "#8fd3bd") { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); box(-7, -78, 14, 80, 5, "#d3a896"); line("#d3a896", 6, 0, -50, 20, -72); line("#d3a896", 6, 0, -44, -20, -68); foreach (var (u, v, r) in new[] { (-32.0, -84.0, 27.0), (32.0, -84.0, 27.0), (0.0, -78.0, 28.0), (-22.0, -118.0, 27.0), (22.0, -118.0, 27.0), (0.0, -134.0, 25.0), (0.0, -104.0, 32.0) }) flat(u, v, r, r, c); foreach (var (u, v) in new[] { (-26.0, -96.0), (16.0, -120.0), (28.0, -88.0), (-8.0, -78.0) }) curve("rgba(80,160,140,.35)", 3.5, u - 8, v, u, v + 8, u + 8, v); ctx.restore(); }
        static void paleBush(double x, double y, double s, string c = "#9adcb4") { foreach (var (u, v, r) in new[] { (-40.0, -10.0, 20.0), (40.0, -10.0, 20.0), (-20.0, -22.0, 25.0), (20.0, -22.0, 25.0), (0.0, -32.0, 25.0) }) flat(x + u * s, y + v * s, r * s, r * s, c); box(x - 58 * s, y - 14 * s, 116 * s, 15 * s, 7 * s, c); }
        static void grassBush(double x, double y, double s) { flat(x, y, 66 * s, 9 * s, "rgba(40,130,30,.35)"); ctx.save(); ctx.translate(x, y); ctx.scale(s, s); art("#5fc945", () => { ctx.beginPath(); ctx.moveTo(-58, 0); ctx.bezierCurveTo(-74, -20, -56, -36, -42, -32); ctx.bezierCurveTo(-42, -56, -14, -60, -4, -48); ctx.bezierCurveTo(10, -62, 40, -54, 38, -32); ctx.bezierCurveTo(60, -36, 72, -14, 58, 0); ctx.closePath(); }, 8, 6); foreach (var (u, v) in new[] { (-28.0, -24.0), (6.0, -34.0), (30.0, -16.0), (-6.0, -12.0) }) curve("rgba(30,120,50,.5)", 3, u - 6, v, u, v + 6, u + 6, v); foreach (var (u, v, c) in new[] { (-40.0, -14.0, "#ff7eb6"), (20.0, -42.0, "#ffffff"), (44.0, -20.0, "#ffd12e") }) flower(u, v, 6, c); ctx.restore(); }
        static void lantern(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); string c = "#6fb8c4"; flat(0, 0, 21, 6, "rgba(40,110,60,.3)"); B(-13, -9, 26, 10, 4, c, 3, 3, 2.2); B(-4, -104, 8, 97, 3, c, 2, 2, 2.2); B(-8, -70, 16, 7, 3, c, 2, 2, 2); E(0, -121, 14, 17, "#fff3a8", 0, 2.2); B(-15, -142, 30, 9, 4, c, 3, 3, 2.2); E(0, -146, 5, 5, c, 0, 2); ctx.restore(); }
        /// <summary>One place in the street: where the house stands and how big it is; i = 0 to 5.</summary>
        public static (double x, double y, double s) spot(int i, bool wide)
        {
            if (wide)
            {
                double k = Math.min(W, H) / 720, y1 = H - SAFE_B - 66 * k, step = H * 0.455, y0 = y1 - step, s = Math.min(W / 3 / 335, Math.min((step - 26 * k) / 232, (y0 - 4) / 232)), shift = Math.min(W * 0.04, 60 * k); int c = i % 3; return (W * (0.18 + c * 0.32) + (i < 3 ? -shift * 0.3 : shift), i < 3 ? y0 : y1, s);
            }
            double top = TOP + 34, h = (H - top - SAFE_B - 10) / 3, q = Math.min(W / 2 / 300, h * 0.72 / 232); return (W * (i % 2 == 0 ? 0.255 : 0.745), top + h * (i / 2 + 0.68) + (i % 2 == 0 ? 0 : h * 0.14), q);
        }
/// <summary>A winding road that goes past every place, and the paved round place under each of them.</summary>
        static void roads(Func<int, (double x, double y, double s)> spot, int rows, int cols, bool wide, double plate)
        {
            double k = Math.min(W, H) / 720;
            for (int r = 0; r < rows; r++)
            {
                var a = spot(r * cols); var b = spot(r * cols + Math.min(1, cols - 1)); bool flatRoad = wide || cols == 1; double period = cols == 1 ? W * 0.9 : wide ? b.x - a.x : W * 0.98, amp = flatRoad ? 13 * k : (b.y - a.y) / 2, mid = flatRoad ? a.y - amp : (a.y + b.y) / 2, half = 33 * a.s, rr = r;
                double Y(double x) => flatRoad ? mid + amp * Math.cos((x - a.x) / period * TAU) : mid - amp * Math.sin(x / W * TAU);
                void wave(double off) { ctx.beginPath(); for (int i = 0; i <= 90; i++) { double x = -20 + (W + 40) * i / 90; if (i == 0) ctx.moveTo(x, Y(x) + off); else ctx.lineTo(x, Y(x) + off); } }
                void band(double h, string c, double off = 0) { wave(off); ctx.lineWidth = h * 2; ctx.lineCap = "butt"; ctx.lineJoin = "round"; ctx.strokeStyle = c; ctx.stroke(); }
                band(half + 8 * a.s, "rgba(50,120,40,.3)", 7 * a.s); band(half + 6 * a.s, "#a98fb0"); band(half + 4 * a.s, "#f1e6ee"); band(half, "#8f8aa8"); band(half - 2.5 * a.s, "#aaa6c0", 1.5 * a.s); ctx.setLineDash(new[] { 24 * a.s, 20 * a.s }); band(2.2 * a.s, "#e9e5f5"); ctx.setLineDash(Array.Empty<double>());
                for (int i = 0; i < cols; i++)
                {   // the paved round place under a house
                    var p = spot(r * cols + i); double s = p.s; flat(p.x, p.y + 11 * s, 150 * plate * s, 37 * s, "rgba(60,50,90,.28)"); flat(p.x, p.y + 4 * s, 150 * plate * s, 37 * s, "#a98fb0"); flat(p.x, p.y + 2.5 * s, 147 * plate * s, 35 * s, "#d9c9d4"); flat(p.x, p.y - 2 * s, 147 * plate * s, 34 * s, "#fff6ea");
                    for (int j = 0; j < 22; j++) { double q = j * 2.4, d = 0.55 + j * 7 % 10 * 0.04; flat(p.x + Math.cos(q) * 142 * plate * d * s, p.y - 2 * s + Math.sin(q) * 33 * d * s, (5 + j % 3 * 2) * s, (2 + j % 2) * s, j % 2 == 0 ? "#ecdccf" : "#f3dfe2"); } flat(p.x + 12 * s, p.y + 1 * s, 106 * plate * s, 15 * s, "rgba(120,80,130,.24)");
                }
            }
        }
        public static void streetYard(bool wide)
        {
            double k = Math.min(W, H) / 720, gy = wide ? H * 0.245 : H * 0.15; int rows = wide ? 2 : 3, cols = wide ? 3 : 2; vfill(0, 0, W, gy + 20, "#84dcfa", "#d6f6ff"); glow(W * 0.55, gy, W * 0.5, gy * 0.8, "255,255,255", 0.6);
            foreach (var (u, v, r) in new[] { (0.3, 0.05, 0.04), (0.47, 0.13, 0.052), (0.72, 0.06, 0.045), (0.95, 0.15, 0.05) }) cloud(W * u, Math.max(20, H * v), k * 720 * r); double z = wide ? k * 1.15 : k * 0.95;
            // far away, all pale: hills, bushes, a fence, trees
            foreach (var (u, r) in new[] { (0.1, 0.24), (0.42, 0.3), (0.78, 0.26) }) { ctx.beginPath(); ctx.ellipse(W * u, gy + 12 * z, W * r, gy * 0.42, 0, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#c3eedd"; ctx.fill(); }
            for (double x = 40 * z; x < W; x += 330 * z) paleBush(x, gy + 4, z * (1 + (int)(x / 7) % 3 * 0.2), "#a6e2c6"); foreach (var y in new[] { -34.0, -16.0 }) box(0, gy + y * z, W, 7 * z, 0, "#eefaff"); for (double x = 6 * z; x < W; x += 40 * z) { box(x, gy - 48 * z, 15 * z, 52 * z, 7 * z, "#eefaff"); box(x + 11 * z, gy - 44 * z, 4 * z, 48 * z, 2 * z, "#cfe8f2"); }
            for (int i = 0; i < (wide ? 3 : 2); i++) paleTree(W * (wide ? 0.345 + i * 0.32 : 0.06 + i * 0.44), gy + 6, z * 1.05, i % 2 == 0 ? "#8fd3bd" : "#a4dcae");
            // grass
            vfill(0, gy, W, H - gy, "#a8e45a", "#86d441"); vfill(0, gy, W, 5 * z, "#c4f07a", "#b4ea68"); for (int i = 0; i < 46; i++) { double x = i * 0.618 % 1 * W, y = gy + 24 * z + i * 0.377 % 1 * (H - gy - 24 * z), q = 7 * z; foreach (var d in new[] { -1, 0, 1 }) line(i % 3 == 0 ? "#c0ee74" : "#6cc438", 2.6 * z, x + d * q * 0.4, y, x + d * q, y - q * (d == 0 ? 1.5 : 1)); }
            for (int i = 0; i < 14; i++) flower(i * 0.7548 % 1 * W, gy + 40 * z + i * 0.5698 % 1 * (H - gy - 60 * z), 6.5 * z, new[] { "#ffffff", "#ffd95a", "#ff9ec8" }[i % 3]);
            roads(i => spot(i, wide), rows, cols, wide, 1);
            if (wide) { var a = spot(0, true); var b = spot(3, true); double d = spot(1, true).x - a.x; for (int i = 0; i < 3; i++) lantern(a.x + d * (i + 0.5), a.y - 50 * a.s, a.s * 0.95); grassBush(b.x - d * 0.52, b.y - 60 * b.s, b.s * 0.9); grassBush(b.x + d * 1.5, b.y - 56 * b.s, b.s * 0.8); grassBush(b.x + d * 0.5, b.y - 62 * b.s, b.s * 0.95); }
            else for (int r = 0; r < 3; r++) { var a = spot(r * 2, false); lantern(W * 0.5, a.y - 34 * a.s, a.s * 0.95); if (r > 0) grassBush(W * 0.93, spot(r * 2 - 1, false).y + 92 * a.s, a.s * 0.7); grassBush(W * 0.12, a.y + 88 * a.s, a.s * 0.7); }
        }

        // ---------- kitchens ----------
        static void bigWindow(double x, double y, double w, double h, string frame, bool night)
        {
            box(x - w / 2 - 10, y - 6, w + 20, h + 26, 14, "rgba(90,50,110,.14)"); B(x - w / 2 - 10, y - 10, w + 20, h + 20, 14, frame, 5, 5, 3); ctx.save(); rrect2(x - w / 2, y, w, h, 7); ctx.fillStyle = night ? lin(0, y, 0, y + h, "#2f2a78", "#7a5cc8") : lin(0, y, 0, y + h, "#7fdcfb", "#dff8ff"); ctx.fill(); ctx.clip();
            if (night) { flat(x + w * 0.2, y + h * 0.24, w * 0.16, w * 0.16, "#ffeaa0"); flat(x + w * 0.27, y + h * 0.2, w * 0.14, w * 0.14, "#4a409a"); for (int i = 0; i < 9; i++) { starPath(x - w * 0.42 + i * 0.618 % 1 * w * 0.84, y + h * (0.08 + i * 0.377 % 1 * 0.55), 4 + i % 3); ctx.fillStyle = "#fff0a8"; ctx.fill(); } } else { cloud(x - w * 0.16, y + h * 0.24, w * 0.12); cloud(x + w * 0.3, y + h * 0.4, w * 0.08); }
            flat(x, y + h * 1.02, w * 0.8, h * 0.27, night ? "#3f8a7a" : "#a5e06a"); paleTree(x + w * 0.2, y + h * 0.9, w / 170, night ? "#3f9a8a" : "#7fd29a"); paleBush(x - w * 0.26, y + h * 0.92, w / 230, night ? "#4aa58f" : "#8fdba0"); ctx.fillStyle = "rgba(255,255,255,.32)"; ctx.beginPath(); ctx.moveTo(x - w / 2, y + h * 0.7); ctx.lineTo(x + w * 0.1, y); ctx.lineTo(x + w * 0.24, y); ctx.lineTo(x - w / 2, y + h * 0.88); ctx.closePath(); ctx.fill(); ctx.restore();
            foreach (var (o, c) in new[] { (7.0, dusk(frame, 0.35)), (4.0, frame) }) { line(c, o + 3, x, y + 2, x, y + h - 2); line(c, o + 3, x - w / 2 + 2, y + h * 0.5, x + w / 2 - 2, y + h * 0.5); } rrect2(x - w / 2, y, w, h, 7); edgeNow(frame, 2.6);
        }
        static void curtains(double x, double y, double w, double h, string c)
        {
            foreach (var sd in new[] { -1, 1 }) { art(c, () => { ctx.beginPath(); ctx.moveTo(x + sd * w * 0.62, y - 16); ctx.lineTo(x + sd * w * 0.12, y - 16); ctx.quadraticCurveTo(x + sd * w * 0.2, y + h * 0.36, x + sd * w * 0.5, y + h * 0.5); ctx.quadraticCurveTo(x + sd * w * 0.46, y + h * 0.8, x + sd * w * 0.42, y + h * 0.98); ctx.lineTo(x + sd * w * 0.64, y + h * 0.98); ctx.closePath(); }, 5, 4); foreach (var q in new[] { 0.3, 0.44 }) curve(mix(c, "#b0489a", 0.25), 3, x + sd * w * q, y - 8, x + sd * w * (q + 0.04), y + h * 0.26, x + sd * w * 0.52, y + h * 0.44); B(x + sd * w * 0.55 - 15, y + h * 0.47, 30, 11, 5, "#ffd95a", 3, 3, 2.2); }
            L("#c98a5a", 7, x - w * 0.68, y - 18, x, y - 18, x + w * 0.68, y - 18); foreach (var sd in new[] { -1, 1 }) E(x + sd * w * 0.7, y - 18, 8, 8, "#e8a05a");
        }
        static void jar(double x, double y, string c, string lid) { B(x - 19, y - 50, 38, 50, 10, "#f3faff", 4, 4); box(x - 14, y - 34, 28, 29, 6, c); flat(x, y - 34, 14, 4, lt(c, 0.4)); flat(x - 5, y - 18, 3, 3, lt(c, 0.5)); flat(x + 5, y - 12, 3, 3, lt(c, 0.5)); shine(x - 12, y - 28, 2.4, 11, 0.8, 0); B(x - 20, y - 60, 40, 13, 5, lid, 3, 3); }
        /// <summary>A shelf with jars and a plant, w = 230.</summary>
        static void shelf(string id, Look c, int v)
        {
            foreach (var u in new[] { -84, 84 }) P(dk(c.wood, 0.12), 2, u - 6, 8, u + 6, 8, u + 6, 26, u - 6, 16); bool magic = id == "magic"; string[] cs = { "#ff7a6b", "#ffd12e", "#5cc8ff", "#7ed957", "#ff9dc4", "#b48cff" };
            for (int i = 0; i < 3; i++) { double x = -82 + i * 48; if (magic) { ctx.save(); ctx.translate(x, -46); ctx.scale(0.95, 0.95); outlined("shelfb" + i, () => bottle(cs[(i * 2 + v) % 6])); ctx.restore(); } else jar(x, 0, cs[(i + v * 3) % 6], c.accent); } ctx.save(); ctx.translate(76, -2); plant(0, 1.25, c.accent == "#ffd12e" ? "#ff8fd0" : c.accent, "#ffffff"); ctx.restore(); B(-115, -2, 230, 14, 6, lt(c.wood, 0.2), 4, 4, 3);
        }
        /// <summary>A rail with pans and spoons, w = 230.</summary>
        static void rail(Look c) { L(lt(c.wood, 0.1), 7, -112, 0, 0, 0, 112, 0); foreach (var u in new[] { -88, -30, 24, 78 }) curve("#7a6a90", 3, u, 2, u + 8, 12, u, 16); ctx.save(); ctx.translate(-88, 15); B(-5, 0, 10, 34, 4, "#6a6488", 3, 2); E(0, 56, 27, 27, "#8a86a8"); flat(0, 57, 19, 19, "#6a6488"); ctx.restore(); ctx.save(); ctx.translate(-30, 15); B(-4, 0, 8, 46, 4, "#e8a05a", 2, 2); E(0, 60, 13, 17, "#e8a05a"); ctx.restore(); ctx.save(); ctx.translate(24, 15); B(-4, 0, 8, 34, 4, c.accent, 2, 2); B(-13, 32, 26, 34, 6, "#c9d3e6", 3, 3); foreach (var u in new[] { -5, 0, 5 }) line("#7a86a6", 2.4, u, 39, u, 59); ctx.restore(); ctx.save(); ctx.translate(78, 15); B(-5, 0, 10, 28, 4, "#6a6488", 3, 2); E(0, 45, 21, 21, "#ff8a6b"); flat(0, 46, 14, 14, "#c94a3a"); ctx.restore(); }
        static void flags(double x0, double x1, double y, double s, string c) { int n = Math.max(5, (int)((x1 - x0) / (62 * s))); curve("#8a6a90", 3 * s, x0, y, (x0 + x1) / 2, y + 56 * s, x1, y); for (int i = 0; i < n; i++) { double k = (i + 0.5) / n, x = x0 + (x1 - x0) * k, v = y + 2 * k * (1 - k) * 56 * s; ctx.save(); ctx.translate(x, v); ctx.scale(s, s); ctx.rotate((0.5 - k) * 0.25); P(new[] { c, "#ffd95a", "#ffffff", "#7fd6f5" }[i % 4], 4, -17, 0, 17, 0, 0, 33); ctx.restore(); } }
        /// <summary>The kitchen seen from the front; gy = where the worktop begins.</summary>
        public static void kitchen(string id, double gy)
        {
            var c = LOOKS[id]; bool magic = id == "magic", wide = W > H; double k = Math.min(W, H) / 720, z = wide ? Math.min(k * 1.15, gy / 470) : k * 1.35; vfill(0, 0, W, gy, lt(c.wall, 0.3), c.wall);
            // quiet wallpaper: soft stripes and small signs
            double q = 92 * z; for (int i = 0; i * q < W; i += 2) { ctx.fillStyle = magic ? "rgba(255,255,255,.05)" : "rgba(255,255,255,.32)"; ctx.fillRect(i * q, 0, q, gy); } for (int r = 0; r * q * 0.8 < gy; r++) for (int i = 0; i * q < W + q; i++) { double x = i * q + (r % 2) * q / 2, y = r * q * 0.8 + 20 * z; if (magic) { starPath(x, y, (5 + (i + r) % 3 * 2) * z); ctx.fillStyle = "rgba(255,226,120,.5)"; ctx.fill(); } else { ctx.save(); ctx.translate(x, y); ctx.scale(0.08 * z, 0.08 * z); path(id == "cakes" ? "heart" : id == "ice" ? "flower" : id == "burger" ? "star" : "circle"); ctx.fillStyle = mix(c.wall, c.accent, 0.16); ctx.fill(); ctx.restore(); } }
            // windows at the sides, things on the wall next to them
            double ww = 150 * z, wh = 200 * z, wy = wide ? gy - 330 * z : gy - 440 * z; string curt = magic ? "#a55ae0" : c.cloth, fr = magic ? "#5a3f9a" : "#ffffff";
            foreach (var sd in new[] { -1, 1 }) { double x = wide ? W / 2 + sd * W * 0.395 : W / 2 + sd * W * 0.31; ctx.save(); ctx.translate(x, wy); ctx.scale(z, z); bigWindow(0, 0, 150, 200, fr, magic); curtains(0, 0, 150, 200, curt); ctx.restore(); }
            if (wide && W > 1050 * z) { ctx.save(); ctx.translate(W / 2 - W * 0.225, wy + 62 * z); ctx.scale(z * 0.86, z * 0.86); shelf(id, c, 0); ctx.restore(); ctx.save(); ctx.translate(W / 2 + W * 0.225, wy - 2 * z); ctx.scale(z * 0.86, z * 0.86); rail(c); ctx.restore(); }
            if (!wide) flags(-10, W + 10, wy - 90 * z, z, c.accent);
            // tiles above the worktop
            double th = 62 * z, tw = 62 * z; box(-5, gy - th - 9 * z, W + 10, th + 20, 0, lt(c.tile, 0.45)); for (int i = 0; i * tw < W + tw; i++) { box(i * tw - tw / 2 + 2 * z, gy - th + 1 * z, tw - 4 * z, th - 4 * z, 7 * z, (i & 1) == 0 ? lt(c.tile, 0.2) : c.tile); shine(i * tw - tw * 0.24, gy - th + 13 * z, 8 * z, 3 * z, 0.45, 0); } box(-5, gy - th - 14 * z, W + 10, 10 * z, 0, lt(c.wood, 0.3)); box(-5, gy - th - 6 * z, W + 10, 3 * z, 0, "rgba(90,40,90,.16)");
            // worktop with a cloth edge, cupboards below
            string top = lt(c.wood, 0.28); double hh = Math.min(H - gy, 118 * k); vfill(0, gy, W, hh, lt(top, 0.2), top); box(-5, gy - 2 * k, W + 10, 9 * k, 0, lt(top, 0.6)); box(-5, gy - 4 * k, W + 10, 3 * k, 0, dusk(c.wood, 0.4)); for (int i = 0; i < 26; i++) { double x = i * 0.618 % 1 * W, y = gy + (0.2 + i * 0.377 % 1 * 0.7) * hh; line("rgba(255,255,255,.3)", 4 * k, x, y, x + (26 + i % 3 * 16) * k, y); }
            double fy = gy + hh; if (H - fy > 4) { vfill(0, fy, W, H - fy, c.wood, dk(c.wood, 0.14)); box(-5, fy, W + 10, 10 * k, 0, dusk(c.wood, 0.4)); box(-5, fy + 8 * k, W + 10, 14 * k, 0, "rgba(60,20,60,.18)"); cupboards(id, c, fy, k); }
        }
        static void cupboards(string id, Look c, double fy, double k)
        {
            double hh = (H - fy) / k; int n = (int)Math.ceil(W / (236 * k)), mid = n / 2; bool tall = hh > 190; double x0 = (W - n * 236 * k) / 2;
            for (int i = 0; i < n; i++)
            {
                ctx.save(); ctx.translate(x0 + (i * 236 + 12) * k, fy + 34 * k); ctx.scale(k, k); string f = lt(c.wood, 0.12);
                if (tall && i == mid)
                {   // an oven with a cake in it
                    B(0, 0, 212, hh - 60, 18, "#fff6ee", 6, 6, 3); for (int j = 0; j < 4; j++) { E(32 + j * 49, 30, 13, 13, c.accent); line("#ffffff", 4, 32 + j * 49, 30, 32 + j * 49, 21); } double oh = Math.min(230, hh - 150); B(18, 62, 176, oh, 16, "#5a4660", -4, -4, 3); glow(106, 62 + oh * 0.6, 80, oh * 0.4, "255,190,80", 0.75); line("#d9c9dc", 4, 26, 62 + oh * 0.72, 186, 62 + oh * 0.72); food("choco", 74, 62 + oh * 0.55, 46); food("cream", 134, 62 + oh * 0.55, 54); ctx.fillStyle = "rgba(255,255,255,.16)"; ctx.beginPath(); ctx.moveTo(30, 62 + oh * 0.7); ctx.lineTo(90, 70); ctx.lineTo(122, 70); ctx.lineTo(30, 62 + oh * 0.95); ctx.closePath(); ctx.fill(); L("#c9d3e6", 9, 30, 74, 106, 74, 182, 74);
                    // a towel over the handle
                    B(118, 72, 48, Math.min(92, oh * 0.55), 6, lt(c.cloth, 0.2), 4, 4, 2.6); for (int j = 0; j < 2; j++) box(121, 92 + j * 26, 42, 8, 0, "#ffffff");
                }
                else if (tall)
                {
                    B(0, 0, 212, 84, 16, f, 6, 6, 3); B(18, 16, 176, 52, 11, lt(c.wood, 0.02), -4, -4, 2.2); E(106, 42, 9, 9, "#ffe08a"); double dh = Math.max(60, hh - 160); B(0, 98, 212, dh, 16, f, 6, 6, 3); B(18, 116, 176, dh - 36, 12, lt(c.wood, 0.02), -4, -4, 2.2); E(i < mid ? 178 : 34, 98 + dh * 0.45, 8, 8, "#ffe08a");
                    ctx.save(); ctx.translate(106, 98 + dh * 0.45); ctx.scale(0.34, 0.34); string sh = id == "cakes" ? "heart" : id == "ice" ? "flower" : id == "burger" || id == "magic" ? "star" : id == "pizza" ? "bear" : "fish"; art(lt(c.wood, 0.45), () => path(sh), 14, 12, 8); ctx.restore();
                }
                else { B(0, 0, 212, Math.max(80, hh + 40), 16, f, 6, 6, 3); B(20, 20, 172, Math.max(60, hh), 11, lt(c.wood, 0.02), -4, -4, 2.2); E(106, 10, 8, 8, "#ffe08a"); }
                ctx.restore();
            }
        }

        // ---------- the same edge for food and tools ----------
        static void tool(string key, double w, double h, double cy, double x, double y, double s, Action paint)
        {
            double k = Math.max(1, Kitchen.res) * 1.2; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.translate(0, cy); Build.put(Build.pic("tool" + key, w, h, k, () => outlined("tool" + key, () => { ctx.save(); ctx.translate(0, -cy); paint(); ctx.restore(); }, k, w, h, 1.8)), 0, 0, w, h); ctx.restore();
        }
        public static void whisk(double x, double y, double s) => tool("whisk", 80, 150, -65, x, y, s, () => whisk0(0, 0, 1));
        public static void spoon(double x, double y, double s, string filled) => tool("spoon" + filled, 60, 170, -52, x, y, s, () => spoon0(0, 0, 1, filled));
        public static void pin(double x, double y, double s) => tool("pin", 310, 90, 0, x, y, s, () => pin0(0, 0, 1));
        public static void knife(double x, double y, double s) => tool("knife", 60, 160, -72, x, y, s, () => knife0(0, 0, 1));
        public static void peeler(double x, double y, double s) => tool("peeler", 70, 110, -37, x, y, s, () => peeler0(0, 0, 1));
        public static void flame(double x, double y, double h, bool eyes = true) => tool("flame" + eyes, 100, 116, -48, x, y, h / 100, () => flame0(0, 0, 100, eyes));
        /// <summary>Only the solid parts are painted, no shadows and lights: the shape for the edge.</summary>
        public static bool solid;
        /// <summary>Paints a picture w x h with a thin dark edge around everything that is on it.</summary>
        public static void outlined(string key, Action paint, double kk = 2, double w = 104, double h = 104, double o = 1.9)
        {
            if (solid) { paint(); return; } var p = Build.pic("raw" + key, w, h, kk, () => { solid = true; try { paint(); } finally { solid = false; } }); for (int i = 0; i < 12; i++) { double a = i * TAU / 12; Build.put(p, Math.cos(a) * o, Math.sin(a) * o, w, h, "#7a3b52"); } paint();
            // toy-like volume: a soft shadow along the lower right edge and light along the upper left one
            if (Painted.ready) for (int i = 0; i < 6; i++)
                {
                    double d = o * new[] { 1.3, 2.6, 4.2 }[i % 3] * (i < 3 ? -1 : 1); var e = Build.pic("vol" + i + key, w, h, kk, () => { Build.put(p, 0, 0, w, h, "#ffffff"); ctx.globalCompositeOperation = "destination-out"; Build.put(p, d * 0.6, d, w, h, "#ffffff"); ctx.globalCompositeOperation = "source-over"; });
                    Build.put(e, 0, 0, w, h, i < 3 ? "rgba(90,20,60,.13)" : "rgba(255,255,255,.2)");
                }
        }
    }
}
