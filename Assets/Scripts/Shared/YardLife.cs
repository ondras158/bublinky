using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>The building yard in motion: what happens at the eight places while nobody plays. Still parts are painted once, only the moving ones are drawn anew.</summary>
    public static partial class BuildArt
    {
        /// <summary>0 before a, 1 after b, softly between them.</summary>
        static double go(double u, double a, double b) => Ease.S((u - a) / (b - a));
        /// <summary>Keeps in the box from a to b with soft edges of the given length.</summary>
        static double during(double u, double a, double b, double soft = 0.25) => Math.min(go(u, a, a + soft), 1 - go(u, b - soft, b));
        static void at(double x, double y, double rot, Action a) { ctx.save(); ctx.translate(x, y); if (rot != 0) ctx.rotate(rot); a(); ctx.restore(); }
        static void puff(double x, double y, double r, double k, string c = "#ffffff") { if (k <= 0 || k >= 1) return; ctx.save(); ctx.globalAlpha *= (1 - k) * 0.85; flat(x, y, r * (0.5 + k * 0.8), r * (0.4 + k * 0.65), c); ctx.restore(); }
        static void twinkle(double x, double y, double r, double k) { if (k <= 0 || k >= 1) return; ctx.save(); ctx.globalAlpha *= Math.min(1, (1 - k) * 2); for (int i = 0; i < 6; i++) { double a = i * TAU / 6 + 0.3, d = r * (0.5 + k); starPath(x + Math.cos(a) * d, y + Math.sin(a) * d, r * 0.24 * (1.1 - k * 0.6)); ctx.fillStyle = i % 2 == 0 ? "#ffd12e" : "#ffffff"; ctx.fill(); } ctx.restore(); }

        /// <summary>One place of the yard at its own time u, drawn like icon() around (0, 0), about 220 x 190; z = pixels per unit. Returns how much the little builder next to it enjoys it (0 to 1).</summary>
        public static double live(string id, double u, double z)
        {
            void still(string key, double w, double h, Action a) => Build.put(Build.pic("live" + id + key, w, h, z, a), 0, 0, w, h);
            flat(0, 82, 92, 10, "rgba(110,70,120,.26)");
            switch (id)
            {
                case "crane":
                {   // the star window goes into its hole and out again
                    double q = u % 10, x = 34 + 30 * (go(q, 1, 2.2) - go(q, 4.6, 5.6) + go(q, 6.4, 7.4) - go(q, 9, 9.9)), y = -34 + 40 * (go(q, 2.3, 3.4) - go(q, 3.7, 4.5) + go(q, 7.5, 8.2) - go(q, 8.3, 9)); bool there = q > 3.5 && q < 8.25;
                    still("", 230, 210, () => { ctx.save(); ctx.translate(38, 34); wall(108, 80, "#bfe9ff"); ctx.translate(-26, -8); window("heart", 17, "#ff6fa8"); ctx.translate(52, 0); starPath(0, 1, 19); ctx.fillStyle = "#7fb6d8"; ctx.fill(); ctx.lineWidth = 2.4; ctx.setLineDash(new[] { 5.0, 4.0 }); ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.setLineDash(new double[0]); ctx.restore(); crane(-62, -36, 62, 92, 76, "🐻"); });
                    void pane() => Build.put(Build.pic("livestar", 48, 48, z, () => window("star", 16, "#ffc21a")), 0, 0, 48, 48);
                    if (there) at(64, 26, 0, pane); hook(x, -64, y, 60); if (!there) at(x, y + 20, Math.sin(u * 3) * 0.12 * (1 - during(q, 3, 3.6)), pane); twinkle(64, 26, 30, (q - 3.5) / 0.9); return during(q, 3.4, 5.4);
                }
                case "wreck":
                {   // the ball bounces off the old house
                    double p = u / 3 % 1, a = 0.2 - 0.42 * Math.sin(p * Math.PI), shake = Math.exp(-p * 11), bx = 84 - Math.sin(a) * 98, by = -100 + Math.cos(a) * 98;
                    ctx.save(); ctx.translate(-26, 78); ctx.rotate(-shake * 0.05 * Math.cos(p * 60)); ctx.scale(1 + shake * 0.03, 1 - shake * 0.03); ctx.translate(0, -73); still("", 146, 170, () => { ctx.scale(0.38, 0.38); oldHouse(); }); ctx.restore();
                    for (int i = 0; i < 5; i++) { double k = p / (0.3 + i % 3 * 0.05); if (k >= 1) continue; double fx = 34 + (i * 17 % 40 - 26) * k * 1.5, fy = -8 - (46 + i * 13 % 34) * k * 2 + 190 * k * k; int n = i % 3; at(fx, Math.min(76, fy), k * (i % 2 == 0 ? 5 : -6), () => { ctx.scale(0.42, 0.42); bit(n); }); }
                    for (int i = 0; i < 4; i++) puff(6 + i * 14 + p * (i - 1) * 30, 66 - i % 2 * 12, 17, p * 2.6, "#fff3dc");
                    chain(84, -104, bx + Math.sin(a) * 34, by - Math.cos(a) * 34, 0.7); wreckBall(bx, by, 27, a); if (p < 0.12) bang(38, -2, 30, p / 0.12); return Math.max(0, 1 - p * 2.4);
                }
                case "blocks":
                {   // the bricks fall into their places, then the little heart dances on them
                    double q = u % 9.5, gone = go(q, 8.5, 9.1); int n = 0;
                    foreach (var (x, y, w, h, c) in new[] { (-46.0, 52.0, 2, 1, "#ff5a4e"), (22.0, 52.0, 2, 1, "#3d8bff"), (-12.0, 18.0, 2, 1, "#ffc21a"), (-62.0, 18.0, 1, 1, "#a066ff"), (39.0, 1.0, 1, 2, "#3cc46e") })
                    {
                        int i = n++; double k = i < 2 ? 9 : (q - 0.3 - (i - 2) * 0.7) / 0.45, off = i < 2 ? 0 : gone; if (k <= 0 || off >= 1) continue; double fall = k < 1 ? 1 - k * k : 0, land = k > 1 ? Math.exp(-(k - 1) * 2.4) * Math.sin((k - 1) * 5) : 0, beat = q > 3.4 ? Math.sin(q * 9 + i) * 0.02 : 0;
                        ctx.save(); ctx.globalAlpha *= Math.min(1, k * 4); ctx.translate(x, y - fall * 120 + h * 17); ctx.rotate(fall * (i % 2 == 0 ? 0.5 : -0.5)); ctx.scale((1 + land * 0.12) * (1 - off), (1 - land * 0.18 + beat) * (1 - off)); ctx.translate(0, -h * 17);
                        still("b" + i, w * 34, h * 34 + 12, () => { var l = new List<(int, int)>(); for (int e = 0; e < w; e++) for (int f = 0; f < h; f++) l.Add((e, f)); brick(l, w, h, 34, c); }); ctx.restore();
                    }
                    double b = (q - 2.5) / 0.6; if (b > 0 && gone < 1) { double hop = q > 3.4 ? Math.abs(Math.sin(q * 5)) : 0, sq = b < 1 ? 0 : (0.5 - hop) * 0.14; ctx.save(); ctx.globalAlpha *= Math.min(1, b * 3); ctx.translate(-26, -29 - hop * 13 - (b < 1 ? (1 - b * b) * 90 : 0) + 30); ctx.rotate(Math.sin(q * 5) * 0.12 * (q > 3.4 ? 1 : 0)); ctx.scale((1 + sq) * (1 - gone), (1 - sq) * (1 - gone)); ctx.translate(0, -30); still("heart", 82, 82, () => buddyFace(30)); ctx.restore(); }
                    return during(q, 3.1, 8.5);
                }
                case "rocket":
                {   // it shakes, flies up a little and lands again
                    double q = u % 9, fire = during(q, 2.4, 7.7, 0.5), up = go(q, 3.2, 4.8) - go(q, 5.8, 7.5), y = -up * 46 + Math.sin(u * 3) * 2 * up, shiver = during(q, 2, 3.6, 0.4) * Math.sin(u * 55) * 1.3;
                    if (fire > 0.02) { ctx.save(); ctx.translate(shiver, y); flame(0, 71, 34, fire * (0.65 + up * 0.35)); ctx.restore(); }
                    at(shiver, y, up * Math.sin(u * 2.4) * 0.03, () => still("", 120, 200, () => { ctx.save(); ctx.translate(0, 84); ctx.scale(0.4, 0.4); var k = new Kit(); rocketKit(k, 0); foreach (var p in k.parts) { ctx.save(); ctx.translate(p.x, p.y); p.paint(); ctx.restore(); } ctx.restore(); }));
                    foreach (var d in new[] { -1, 1 }) { double g = 1 + fire * 0.25 + Math.sin(u * 6 + d) * 0.05 * fire; flat(d * 52, 74, 24 * g, 13 * g, "#ffffff"); flat(d * 74, 78, 16 * g, 9 * g, "#eef4ff"); for (int i = 0; i < 3; i++) { double k = (u * 0.9 + i / 3.0) % 1; ctx.save(); ctx.globalAlpha *= fire; puff(d * (34 + k * 62), 76 - k * 16 - i * 3, 17, k); ctx.restore(); } }
                    return during(q, 3, 7.6);
                }
                case "trace":
                {   // a crayon goes along the dashes, then the castle gets its colour
                    double q = u % 10, k = Math.max(0, Math.min(1, (q - 0.6) / 5.4)), full = go(q, 6, 6.5), fade = go(q, 9.2, 9.8); var p = PLANS[2].p; int n = p.Length / 2; double len = 0; double L(int i) { int j = (i + 1) % n; return Math.hypot(p[j * 2] - p[i * 2], p[j * 2 + 1] - p[i * 2 + 1]); } for (int i = 0; i < n; i++) len += L(i);
                    still("", 200, 190, () => { ctx.rotate(-0.05); box(-84, -84, 156, 156, 16, "#2f6fd6"); box(-84, -88, 156, 154, 16, "#4f9ff2"); ctx.translate(-6, -10); ctx.scale(0.46, 0.46); planPath(p); ctx.lineJoin = "round"; ctx.lineWidth = 13; ctx.strokeStyle = "#ffffff"; ctx.setLineDash(new[] { 22.0, 20.0 }); ctx.stroke(); ctx.setLineDash(new double[0]); });
                    double tx = p[0], ty = p[1]; ctx.save(); ctx.rotate(-0.05); ctx.translate(-6, -10); ctx.scale(0.46, 0.46); ctx.globalAlpha *= 1 - fade;
                    if (full > 0) { double s = 1 + Math.sin(full * Math.PI) * 0.08; ctx.save(); ctx.scale(s, s); ctx.globalAlpha *= full; planPath(p); ctx.fillStyle = "#ffd95a"; ctx.fill(); box(-28, 50, 56, 80, 26, "#f08a4a"); foreach (var d in new[] { -78, 78 }) box(d - 16, -40, 32, 44, 15, "#8fdcff"); ctx.restore(); }
                    if (k > 0) { double left = k * len; ctx.beginPath(); ctx.moveTo(tx, ty); for (int i = 0; i < n && left > 0; i++) { double l = L(i), f = Math.min(1, left / l); int j = (i + 1) % n; tx = p[i * 2] + (p[j * 2] - p[i * 2]) * f; ty = p[i * 2 + 1] + (p[j * 2 + 1] - p[i * 2 + 1]) * f; ctx.lineTo(tx, ty); left -= l; } ctx.lineCap = ctx.lineJoin = "round"; ctx.lineWidth = 17; ctx.strokeStyle = "#ff8a1f"; ctx.stroke(); }
                    ctx.restore(); double away = go(q, 6, 6.7) - go(q, 9.4, 10), cx = -6 + tx * 0.46, cy = -10 + ty * 0.46, r = -0.6 + Math.sin(u * 7) * 0.07 * (1 - away) + away * 1.15; cx = Ease.L(cx, 98, away); cy = Ease.L(cy, -36, away);
                    at(cx - Math.sin(r) * 47, cy + Math.cos(r) * 47, r, () => still("pen", 40, 104, () => drawCrayon(0, 0, 25, 96, "#ffb21f", false))); twinkle(-6, -12, 74, (q - 6.1) / 1.2); return during(q, 6.1, 8.8);
                }
                case "fix":
                {   // three hits with the hammer, then somebody looks out of the kennel
                    double q = u % 7.5, h = q - 0.8, out_ = during(q, 3.6, 7.1, 0.5); int hits = h < 0.35 ? 0 : h < 1.05 ? 1 : h < 1.75 ? 2 : 3; double swing, since = 9; foreach (var m in new[] { 0.35, 1.05, 1.75 }) if (h >= m) since = h - m;
                    swing = h < 0 || h > 2.2 ? 0 : Math.max(0, 1 - Math.abs(h % 0.7 - 0.35) / 0.2); double knock = Math.exp(-since * 12);
                    if (q < 6.9) at(12, -33, 0, () => { ctx.scale(0.55, 0.55); nail(0, 0, new[] { 34, 23, 12, 3 }[hits]); });
                    ctx.save(); ctx.translate(-36, 80); ctx.scale(1 + knock * 0.03, 1 - knock * 0.04); ctx.translate(0, -74); still("", 160, 170, () => { ctx.scale(0.5, 0.5); kennel("#3d8bff"); }); ctx.restore();
                    if (out_ > 0) { ctx.save(); rrect(ctx, -65, -4, 58, 78, 28); ctx.clip(); string was = Toon.style; Toon.style = "day"; Toon.face("🐶", -36 + Math.sin(u * 2.2) * 3, 92 - out_ * 50 - Math.abs(Math.sin(u * 6)) * 3 * out_, 54); Toon.style = was; ctx.restore(); }
                    double top = -33 - new[] { 34, 23, 12, 3 }[hits] * 0.55; if (since < 0.2) bang(12, top, 17, since / 0.2); hammer(12, top - 1 - go(h, 2.1, 2.6) * 10, 0.52, swing); return out_;
                }
                case "road":
                {   // the car goes along the road again and again
                    double q = u % 6.5, k = Math.max(0, Math.min(1, (q - 0.2) / 5)) * 4 - 0.35;
                    still("", 200, 180, () => { box(-88, -66, 176, 136, 14, "#6fc23a"); foreach (var (x, y, d) in new[] { (-58.0, 34.0, "EW"), (0.0, 34.0, "NW"), (0.0, -24.0, "ES"), (58.0, -24.0, "EW") }) { ctx.save(); ctx.translate(x, y); roadTile(d, 58); ctx.restore(); } tree(-60, 2, 34); });
                    (double x, double y) W4(double v) { if (v < 1) return (-87 + v * 58, 34); if (v >= 3) return (29 + (v - 3) * 58, -24); bool a = v < 2; double f = a ? v - 1 : v - 2, g = 1 - f; (double x, double y) A = a ? (-29.0, 0.0) : (0.0, 29.0), B = a ? (0.0, -29.0) : (29.0, 0.0); double c0 = g * g * g + 3 * g * g * f * 0.45, c1 = f * f * f + 3 * g * f * f * 0.45; return (A.x * c0 + B.x * c1, (a ? 34 : -24) + A.y * c0 + B.y * c1); }
                    var o = W4(k); var o1 = W4(k + 0.06); if (q > 0.1 && q < 5.4) { ctx.save(); rrect(ctx, -88, -66, 176, 136, 14); ctx.clip(); for (int i = 1; i < 4; i++) { var s = W4(k - i * 0.13); puff(s.x, s.y, 7, 0.2 + i * 0.2, "#f4f7fd"); } topCar(o.x, o.y + Math.sin(u * 20) * 0.4, 50, Math.atan2(o1.y - o.y, o1.x - o.x), "#ff5a4e", "🐱"); ctx.restore(); }
                    at(58, 72, 0, () => still("house", 80, 160, () => cottage(0, 0, 62, "#ffe08a", "#ff5a4e", "#3d8bff"))); return during(q, 1.4, 4.4);
                }
                default:
                {   // dig, lift, tip the sand out
                    double q = u % 6; double[] T = { 0, 0.9, 1.6, 2.6, 3.4, 3.9, 4.9, 6 }, X = { -128, -150, -128, -120, -150, -150, -140, -128 }, Y = { -70, -14, -20, -84, -92, -92, -90, -70 }, C = { 0.1, -0.5, 0.45, 0.4, 0.2, -0.95, -0.95, 0.1 }; int i = 0; while (i < 6 && q >= T[i + 1]) i++; double k = Ease.S((q - T[i]) / (T[i + 1] - T[i])), bx = Ease.L(X[i], X[i + 1], k), by = Ease.L(Y[i], Y[i + 1], k), heap = 1 - during(q, 1.6, 4.6, 0.7) * 0.14;
                    flat(-62, 74, 44, 32 * heap, "#e9aa4c"); flat(-66, 70, 34, 26 * heap, "#ffcf7a"); if (q > 3.7 && q < 4.8) for (int j = 0; j < 7; j++) { double f = ((q - 3.7) * 1.8 + j / 7.0) % 1; flat(42 + (bx - 34) * 0.68 + Math.sin(j * 2.3) * 9, 78 + (by + 6) * 0.68 + f * 46, 4.2, 3.6, j % 2 == 0 ? "#f2b95c" : "#ffd98f"); }
                    digger(42, 78, 0.68, bx, by, q > 1.4 && q < 3.8, "🐸", Ease.L(C[i], C[i + 1], k)); foreach (var d in new[] { -1, 1 }) puff(-62 + d * 30, 62, 15, (q - 0.8) / 0.8, "#fff0cc"); return during(q, 3.6, 5.6);
                }
            }
        }
    }

    public static partial class BuildArt
    {
        static readonly string[] RIDERS = { "🐼", "🐵", "🦊", "🐯", "🐧" };
        /// <summary>One place of the bus street at its own time u, like busIcon(): somebody gets on, the bus dances, the bus is washed and gets a new colour.</summary>
        public static void busLive(string id, double u, double z)
        {
            void still(string key, double w, double h, Action a) => Build.put(Build.pic("live" + id + key, w, h, z, a), 0, 0, w, h);
            season = SPRING; flat(0, 82, 100, 10, "rgba(110,70,120,.26)"); var b = new BusLook { driver = "🐻", seats = new[] { "🐰", "🐱", "🐷", "🐶", "🐸" }, pop = new double[] { 1, 1, 1, 1, 1 } };
            void mini(double x, double y, double m) { if (!painted) { bus(b, x, y, m); return; } ctx.save(); ctx.translate(x, y); ctx.scale(m, m); paintedBus(b, m * z); ctx.restore(); }
            switch (id)
            {
                case "school":
                {
                    const double M = 0.41; double q = u % 11.5; int r = (int)(u / 11.5); string kid = RIDERS[r % 5], next = RIDERS[(r + 1) % 5]; double drive = during(q, 4.8, 9.6, 0.6);
                    still("", 250, 190, () => { ctx.save(); ctx.translate(8, 72); ctx.scale(0.4, 0.4); school(); ctx.restore(); treeAt(0, -78, 76, 0.44); });
                    if (q > 4.4 && q < 6) for (int i = 0; i < 3; i++) { double k = ((q - 4.4) * 1.6 + i / 3.0) % 1; ctx.save(); ctx.globalAlpha *= (1 - k) * Math.min(1, (6 - q) * 3); ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; foreach (var a in new[] { 0.0, Math.PI }) { ctx.beginPath(); ctx.arc(8, -55, 14 + k * 20, a - 0.5, a + 0.5); ctx.stroke(); } ctx.restore(); }
                    b.seats[4] = kid; b.pop[4] = q < 9.9 ? go(q, 3.5, 3.9) : 1 - go(q, 9.9, 10.3); b.door = go(q, 0.5, 1.1) - go(q, 3.9, 4.5); b.stop = go(q, 0.2, 0.6) - go(q, 4.2, 4.7); b.blinkers = q > 0.2 && q < 4.6; b.lights = drive > 0.3; b.spin = u * 5 * drive; b.hop = drive * Math.abs(Math.sin(u * 9)) * 5; b.tilt = drive * Math.sin(u * 4.5) * 0.008;
                    double x = drive * (6 + Math.sin(u * 1.7) * 5); mini(x, 84, M); if (drive > 0.05) for (int i = 0; i < 4; i++) { double k = (u * 1.3 + i / 4.0) % 1; ctx.save(); ctx.globalAlpha *= drive; puff(x - 100 - k * 26, 72 - k * 16, 11, k, "#f4f7fd"); ctx.restore(); }
                    void rider(string e, double px, double py, double sc, double a, double wave) { if (a <= 0.01) return; flat(px, 88, 15 * sc, 4 * sc, $"rgba(60,40,90,{(0.28 * a).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"); ctx.save(); ctx.globalAlpha *= a; string was = Toon.style; Toon.style = "school"; Toon.animal(e, px, py - 25 * sc, 54 * sc, wave); Toon.style = was; ctx.restore(); }
                    if (q < 3.5) { double k = go(q, 1.3, 3), inn = go(q, 3, 3.45); rider(kid, Ease.L(108, 37, k), 88 - Math.abs(Math.sin(k * Math.PI * 4)) * 12 - inn * 12, 1 - inn * 0.35, 1 - go(q, 3.25, 3.5), q < 1.2 ? 0.8 : 0); }
                    else if (q > 10) { double k = go(q, 10, 11.2); rider(next, Ease.L(134, 108, k), 88 - Math.abs(Math.sin(k * Math.PI * 2)) * 10, 1, Math.min(1, k * 3), 0); } return;
                }
                case "play":
                {   // everybody dances and the notes fly up from the roof
                    double beat = Math.abs(Math.sin(u * 4.4)); for (int i = 0; i < 5; i++) b.pop[i] = 0.55 + 0.3 * Math.abs(Math.sin(u * 4.4 + (i % 2) * 1.57)); b.hop = beat * 13; b.tilt = Math.sin(u * 4.4) * 0.03; b.wiper = u * 5; b.spin = Math.sin(u * 2.2) * 0.7; b.air = new[] { 0.86 + beat * 0.14, 0.86 + beat * 0.14 }; b.blinkers = true; b.lights = u * 1.1 % 2 < 1; mini(Math.sin(u * 2.2) * 5, 82, 0.46);
                    string[] cs = { "#ff5a8c", "#3d8bff", "#a066ff", "#3cc46e", "#ff9a1f" }; for (int i = 0; i < 5; i++) { double k = (u * 0.26 + i * 0.38) % 1, x = -82 + i * 41 + Math.sin(k * 6 + i) * 9, y = -36 - k * 74, w = 1 + Math.sin(k * Math.PI) * 0.15; ctx.save(); ctx.globalAlpha *= Math.min(1, Math.min(k * 7, (1 - k) * 4)); ctx.translate(x, y); ctx.rotate(Math.sin(u * 3 + i) * 0.22); ctx.scale(w, w); flat(-7, 9, 9, 7, cs[i], -0.3); line(cs[i], 4.5, 1, 8, 1, -17); line(cs[i], 6, 1, -16, 13, -10); ctx.restore(); } return;
                }
                default:
                {   // the sponge wipes the mud away, then the bus gets a new colour and later its yellow back
                    double q = u % 12; string paint = BUS_COLORS[new[] { 2, 4, 1, 3 }[(int)(u / 12) % 4]]; still("", 212, 180, () => { box(-100, -78, 200, 162, 14, "#e8604c"); box(-100, -82, 200, 40, 14, "#ff8a6b"); box(-86, -40, 172, 124, 6, "#4a5a86"); });
                    foreach (var (k, x) in new[] { (0, -34.0), (3, 2.0), (1, 38.0) }) at(x, -62 - Math.abs(Math.sin(u * 2 + x)) * 3, Math.sin(u * 2 + x) * 0.12, () => sticker(k, 0, 0, 16));
                    b.driver = "🐻"; if (q < 5.4) { } else if (q < 6.8) { b.col2 = paint; b.reveal = go(q, 5.4, 6.7); } else if (q < 9.6) b.col = paint; else if (q < 11) { b.col = paint; b.col2 = BUS_COLORS[0]; b.reveal = go(q, 9.6, 10.9); }
                    b.hop = during(q, 4.4, 5.3) * Math.abs(Math.sin(u * 8)) * 12 + during(q, 6.8, 8.2) * Math.abs(Math.sin(u * 8)) * 12; mini(0, 86, 0.41); double wipe = go(q, 0.7, 4), sx = -76 + wipe * 124;
                    foreach (var (x, y, r, n) in new[] { (-58.0, 47.0, 13.0, 1), (-12.0, 58.0, 11.0, 2), (30.0, 50.0, 14.0, 4) }) { double k = q > 11.3 ? easeBack(Math.min(1, (q - 11.3) / 0.5)) : Math.max(0, Math.min(1, (x + 12 - sx) / 24)); if (k > 0.02) mud(x, y, r * k, n); }
                    if (q > 0.4 && q < 4.6) { double a = during(q, 0.4, 4.6, 0.3); for (int i = 0; i < 6; i++) { double k = (u * 0.7 + i / 6.0) % 1; ctx.save(); ctx.globalAlpha *= a * (1 - k); bubble(sx - 26 + i * 17 % 44 - k * 16, 56 - i * 11 % 26 - k * 34, 4 + i % 3 * 3); ctx.restore(); } ctx.save(); ctx.globalAlpha *= a; ctx.translate(sx, 52 + Math.sin(q * 9) * 12); still("sponge", 60, 60, () => sponge(0, 4, 0.48)); ctx.restore(); }
                    twinkle(0, 36, 66, (q - 4.3) / 1.1); twinkle(0, 36, 66, (q - 6.7) / 1.1); return;
                }
            }
        }
    }

    public static partial class CookArt
    {
        /// <summary>The height of the road of a row at x, as roads() paints it.</summary>
        static double roadAt(int r, bool wide, int cols, int n, double x)
        {
            var a = yardSpot(r * cols, wide, cols, n); var b = yardSpot(r * cols + 1, wide, cols, n); if (!wide && cols == 2) return (a.y + b.y) / 2 - (b.y - a.y) / 2 * Math.sin(x / W * Math.PI * 2);
            double amp = 13 * Math.min(W, H) / 720; return a.y - amp + amp * Math.cos((x - a.x) / (wide ? b.x - a.x : W * 0.9) * Math.PI * 2);
        }
        /// <summary>Lorries on the roads of the building yard; they pass behind the eight places.</summary>
        public static void yardTraffic(bool wide, double u)
        {
            int cols = wide ? 4 : 2, rows = 8 / cols; string[] who = { "🐯", "🐘", "🐨", "🦁" };
            for (int r = 0; r < rows; r++)
            {
                double s = yardSpot(r * cols, wide, cols, 8).s * 0.4, w = 170 * s, speed = 62 * s * 2.5, way = W + w * 2, x = (u * speed + r * way * 0.62 + way * 0.25) % (way * 1.5) - w; if (x > W + w) continue; bool right = r % 2 == 1; if (!right) x = W - x;
                ctx.save(); ctx.translate(x, roadAt(r, wide, cols, 8, x) + 20 * s); if (right) ctx.scale(-1, 1); flat(0, 0, 140 * s, 14 * s, "rgba(50,40,80,.3)"); BuildArt.truck(0, 0, s, u * 2.4, right ? 0 : 1, who[r]); ctx.restore();
            }
        }
        /// <summary>Little cars on the road of the bus street.</summary>
        public static void busTraffic(bool wide, double u)
        {
            int cols = wide ? 3 : 1, rows = 3 / cols; (string kind, int c, string e)[] cars = { ("police", 0, "🐶"), ("ice", 1, "🐧"), ("race", 2, "🐱"), ("fire", 0, "🦁") };
            for (int r = 0; r < rows; r++) for (int j = 0; j < (wide ? 2 : 1); j++)
                {
                    double s = yardSpot(r * cols, wide, cols, 3).s, len = 120 * s, way = W + len * 2, x = (u * (wide ? 74 : 60) * s + (r * 0.55 + j * 0.8) * way) % (way * 1.6) - len; if (x > W + len) continue; int n = (r + j * 2 + (int)((u * (wide ? 74 : 60) * s + (r * 0.55 + j * 0.8) * way) / (way * 1.6))) % 4; var q = cars[n]; bool left = r % 2 == 1; if (left) x = W - x;
                    ctx.save(); ctx.translate(x, roadAt(r, wide, cols, 3, x) - 16 * s); if (left) ctx.scale(-1, 1); flat(0, 0, len * 0.48, len * 0.06, "rgba(50,40,80,.3)"); ToonCar.draw(q.kind, ToonCar.COLORS[q.c], q.e, 0, Math.sin(u * 14) * s * 0.5, len, u * 5, true); ctx.restore();
                }
        }
        /// <summary>A butterfly that crosses the yard now and then.</summary>
        public static void yardButterfly(double u)
        {
            double q = u % 17 / 11; if (q > 1) return; double k = Math.min(W, H) / 720, x = W * (1.1 - q * 1.2), y = H * (0.42 + 0.1 * Math.sin(q * 9)) + Math.sin(u * 5) * 12 * k; ctx.save(); ctx.translate(x, y); ctx.rotate(Math.sin(u * 3) * 0.2); Toon.animal("🦋", 0, 0, 46 * k); ctx.restore();
        }
    }
}
