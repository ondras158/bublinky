using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Pictures of Barvičky: glossy little figures, hungry monsters, the bowl with paint and the four places of the choice.</summary>
    public static class ColorArt
    {
        const double TAU = Math.PI * 2;
        public static readonly Kind WHITE = new Kind { shape = "circle", color = "#ffffff", dark = "#c3c9de", name = "bílá", note = 440 };
        /// <summary>A thing that waits for its paint.</summary>
        public static readonly Kind PLAIN = new Kind { shape = "circle", color = "#f2f3f9", dark = "#b4bad0", name = "bílá", note = 440 };
        /// <summary>"Vybarvi zelenou!": the names in the order of KINDS.</summary>
        public static readonly string[] ACC = { "červenou", "žlutou", "zelenou", "modrou", "růžovou", "fialovou", "oranžovou" };
        static void shadow(double x, double y, double rx, double a = 0.26) { flat(x, y, rx, rx * 0.2, $"rgba(40,60,30,{(a * 0.5).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})"); flat(x, y, rx * 0.8, rx * 0.15, $"rgba(40,60,30,{(a * 0.5).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})"); }
        static void limb(string key, Kind k, double w, double h, double ax, double ay) { var i = Painted.dyed(key, k.color, k.dark); if (i != null) ctx.drawImage(i, -w * ax, -h * ay, w, h); }
        static void hand(Kind k, double x, double y, double r, int sd, double up)
        {   // up 0 = hanging down, 1 = waving above the head
            double ah = r * 0.74, aw = ah * 0.84; ctx.save(); ctx.translate(x, y); ctx.scale(sd, 1); ctx.rotate(1.75 - up * 1.55); limb("bub_arm", k, aw, ah, 0.2, 0.86); ctx.restore();
        }

        // ---------- the little figures ----------
        /// <summary>A shape with a face, arms and legs; middle at (0, 0), radius r, soles at 1.3 r. joy 0…1 = laughing, wave = arms up.</summary>
        public static void buddy(Kind k, string shape, double r, double seed, double joy = 0, double wave = 0, bool legs = true, double lx = 0, double ly = 0)
        {
            string key = "c_" + shape; if (!Painted.canDye(key)) { drawBuddy(k, shape, r * 0.9, seed); return; }
            double breath = Math.sin(t * 2.4 + seed * 2) * 0.012, lean = Math.sin(t * 1.7 + seed * 3) * 0.02, ax = shape == "triangle" ? 0.6 : shape == "star" ? 0.62 : shape == "heart" ? 0.76 : 0.86, ay = shape == "triangle" ? 0.24 : shape == "star" ? 0.02 : shape == "heart" ? 0.05 : 0.2, foot = shape == "heart" ? 0.24 : shape == "triangle" ? 0.42 : 0.4;
            if (legs) foreach (var sd in new[] { -1, 1 })
            {
                line(k.dark, r * 0.17, sd * r * foot, r * 0.5, sd * r * foot, r * 1.14); ctx.save(); ctx.translate(sd * r * (foot + 0.05), r * 1.16); ctx.scale(sd, 1); limb("bub_foot", k, r * 0.5, r * 0.34, 0.5, 0.5); ctx.restore();
            }
            foreach (var sd in new[] { -1, 1 }) hand(k, sd * r * ax, r * ay, r, sd, Math.max(0, wave) * (0.86 + Math.sin(t * 13 + sd) * 0.14) + 0.06 * Math.sin(t * 2.4 + seed + sd));
            var i = Painted.dyed(key, k.color, k.dark); double w = r * 2.56; ctx.save(); ctx.rotate(lean); ctx.scale(1 - breath, 1 + breath); ctx.drawImage(i, -w / 2, -w / 2, w, w); double fy = shape == "triangle" ? r * 0.2 : shape == "heart" ? -r * 0.1 : shape == "star" ? r * 0.06 : 0;
            face(0, fy, r * (shape == "star" || shape == "triangle" ? 0.84 : 1), seed, joy, lx, ly); ctx.restore();
        }
        /// <summary>Eyes, cheeks and mouth like Bublinka's.</summary>
        static void face(double x, double y, double r, double seed, double joy, double lx, double ly)
        {
            bool blink = (t + seed * 1.3) % 4.2 < 0.13; ctx.save(); ctx.translate(x, y); ctx.lineCap = "round"; const string INKY = "#2a1520";
            foreach (var sd in new[] { -1, 1 })
            {
                double ex = sd * r * 0.31, ey = -r * 0.09; flat(sd * r * 0.53, r * 0.18, r * 0.14, r * 0.1, "rgba(255,110,150,.55)");
                if (joy > 0.5) { ctx.beginPath(); ctx.arc(ex, ey + r * 0.07, r * 0.13, Math.PI + 0.25, TAU - 0.25); ctx.lineWidth = r * 0.075; ctx.strokeStyle = INKY; ctx.stroke(); }
                else if (blink) { ctx.beginPath(); ctx.arc(ex, ey - r * 0.03, r * 0.13, 0.35, Math.PI - 0.35); ctx.lineWidth = r * 0.07; ctx.strokeStyle = INKY; ctx.stroke(); }
                else { ex += lx * r * 0.05; ey += ly * r * 0.05; flat(ex, ey, r * 0.135, r * 0.18, INKY); flat(ex + r * 0.045, ey - r * 0.07, r * 0.055, r * 0.062, "#ffffff"); flat(ex - r * 0.05, ey + r * 0.075, r * 0.026, r * 0.028, "rgba(255,255,255,.85)"); }
            }
            double m = r * 0.17, my = r * 0.15;
            if (joy > 0.5) { ctx.beginPath(); ctx.moveTo(-m * 1.2, my); ctx.quadraticCurveTo(0, my + m * 0.35, m * 1.2, my); ctx.bezierCurveTo(m * 1.1, my + m * 2.1, -m * 1.1, my + m * 2.1, -m * 1.2, my); ctx.closePath(); ctx.fillStyle = "#7c1a34"; ctx.fill(); flat(0, my + m * 1.15, m * 0.6, m * 0.33, "#ff7a94"); }
            else { ctx.beginPath(); ctx.moveTo(-m * 0.85, my); ctx.quadraticCurveTo(0, my + m * 1.15, m * 0.85, my); ctx.lineWidth = r * 0.065; ctx.strokeStyle = INKY; ctx.stroke(); }
            ctx.restore();
        }
        /// <summary>A ball of paint for the speech bubble.</summary>
        public static void ball(Kind k, double d)
        {
            if (!Painted.dyedFit("c_circle", k, 0, 0, d * 2.72)) { flat(0, d * 0.07, d, d, k.dark); flat(0, -d * 0.03, d * 0.97, d * 0.95, k.color); }
        }

        // ---------- the monsters ----------
        /// <summary>A hungry monster, middle at (0, 0), radius r, soles at 1.18 r. open 0…1 = the mouth, joy = arms up, lx/ly = where it looks (-1…1), no = shaking its head.</summary>
        public static void monster(int n, Kind k, double r, double open, double joy, double lx, double ly, double no = 0)
        {
            string key = "c_mon" + n; if (!Painted.canDye(key)) { drawBuddy(k, "circle", r * 0.8, n); return; }
            double breath = Math.sin(t * 2.2 + n) * 0.014; ctx.save(); ctx.rotate(Math.sin(t * 22) * no * 0.09);
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * r * 0.4, r * 1.02); ctx.scale(sd, 1); limb("bub_foot", k, r * 0.62, r * 0.42, 0.5, 0.5); ctx.restore(); }
            foreach (var sd in new[] { -1, 1 }) hand(k, sd * r * (n == 1 ? 0.7 : 0.84), r * 0.16, r * 1.05, sd, joy * (0.86 + Math.sin(t * 12 + sd) * 0.14) + open * 0.3);
            ctx.scale(1 - breath, 1 + breath);
            // horns, feelers or ears behind the body
            foreach (var sd in new[] { -1, 1 })
            {
                if (n == 0) { ctx.save(); ctx.translate(sd * r * 0.46, -r * 0.72); ctx.scale(sd, 1); ctx.rotate(Math.sin(t * 2 + sd) * 0.04); horn(r * 0.4); ctx.restore(); }
                else if (n == 1) { double sw = Math.sin(t * 3 + sd) * r * 0.07, tx = sd * r * 0.42 + sw, ty = -r * 1.34; ctx.beginPath(); ctx.moveTo(sd * r * 0.2, -r * 0.8); ctx.quadraticCurveTo(sd * r * 0.18, -r * 1.2, tx, ty); ctx.lineCap = "round"; ctx.lineWidth = r * 0.09; ctx.strokeStyle = k.dark; ctx.stroke(); ctx.save(); ctx.translate(tx, ty); ball(k, r * 0.13); ctx.restore(); }
                else { ctx.save(); ctx.translate(sd * r * 0.62, -r * 0.68); ball(k, r * 0.27); flat(0, 0, r * 0.13, r * 0.13, "rgba(255,190,205,.85)"); ctx.restore(); }
            }
            var i = Painted.dyed(key, k.color, k.dark); double w = r * 2.56; ctx.drawImage(i, -w / 2, -w / 2, w, w);
            void eye(double x, double y, double q, double seed)
            {
                flat(x, y + q * 0.06, q * 1.07, q * 1.09, "rgba(60,20,60,.3)"); flat(x, y, q, q * 1.02, "#ffffff"); double px = x + lx * q * 0.34, py = y + ly * q * 0.34; flat(px, py, q * 0.56, q * 0.6, "#5b3fa8"); flat(px, py, q * 0.4, q * 0.44, "#1e1230"); flat(px + q * 0.18, py - q * 0.22, q * 0.17, q * 0.18, "#ffffff");
                double lid = (t + seed) % 3.9 < 0.14 ? 1 : 0; if (joy > 0.6) lid = 1; if (lid > 0) { flat(x, y, q * 1.05, q * 1.07, k.color); ctx.beginPath(); if (joy > 0.6) ctx.arc(x, y + q * 0.3, q * 0.6, Math.PI + 0.3, TAU - 0.3); else ctx.arc(x, y - q * 0.1, q * 0.62, 0.35, Math.PI - 0.35); ctx.lineCap = "round"; ctx.lineWidth = q * 0.17; ctx.strokeStyle = "#2a1520"; ctx.stroke(); }
            }
            if (n == 0) eye(0, -r * 0.34, r * 0.33, 0.4); else if (n == 1) { eye(-r * 0.27, -r * 0.36, r * 0.24, 1.1); eye(r * 0.27, -r * 0.36, r * 0.24, 1.1); } else { eye(-r * 0.4, -r * 0.28, r * 0.2, 2); eye(0, -r * 0.46, r * 0.23, 2.2); eye(r * 0.4, -r * 0.28, r * 0.2, 2.4); }
            foreach (var sd in new[] { -1, 1 }) flat(sd * r * 0.62, r * 0.12, r * 0.12, r * 0.08, "rgba(255,120,160,.5)");
            // the mouth: a wide smile that opens to a big round hole
            double mw = r * (0.4 - open * 0.03), my = r * 0.1, mh = r * (0.13 + open * 0.52); ctx.beginPath(); ctx.moveTo(-mw, my); ctx.quadraticCurveTo(0, my + r * 0.09 * (1 - open * 2), mw, my); ctx.bezierCurveTo(mw * 1.12, my + mh * 1.2, -mw * 1.12, my + mh * 1.2, -mw, my); ctx.closePath(); ctx.save(); ctx.fillStyle = "#6b1230"; ctx.fill(); ctx.clip();
            if (open > 0.15) flat(0, my + mh * 0.95, mw * 0.62, mh * 0.4, "#ff6f8d"); foreach (var u in n == 0 ? new[] { -0.5, 0.5 } : n == 1 ? new[] { 0.0 } : new[] { -0.6, 0, 0.6 }) { double tw = r * 0.09, tx = u * mw; rrect(ctx, tx - tw, my - r * 0.1, tw * 2, r * 0.19 + open * r * 0.05, r * 0.05); ctx.fillStyle = "#ffffff"; ctx.fill(); } ctx.restore();
            ctx.lineWidth = r * 0.035; ctx.strokeStyle = "rgba(60,10,30,.55)"; ctx.lineJoin = "round"; ctx.beginPath(); ctx.moveTo(-mw, my); ctx.quadraticCurveTo(0, my + r * 0.09 * (1 - open * 2), mw, my); ctx.bezierCurveTo(mw * 1.12, my + mh * 1.2, -mw * 1.12, my + mh * 1.2, -mw, my); ctx.closePath(); ctx.stroke(); ctx.restore();
        }
        static void horn(double h)
        {
            void path() { ctx.beginPath(); ctx.moveTo(-h * 0.34, h * 0.3); ctx.quadraticCurveTo(-h * 0.2, -h * 0.5, h * 0.42, -h * 0.72); ctx.quadraticCurveTo(h * 0.5, -h * 0.66, h * 0.44, -h * 0.56); ctx.quadraticCurveTo(h * 0.3, -h * 0.1, h * 0.36, h * 0.3); ctx.closePath(); }
            path(); ctx.lineJoin = "round"; ctx.lineWidth = h * 0.1; ctx.strokeStyle = "#c99a4e"; ctx.stroke(); var g = ctx.createLinearGradient(-h * 0.3, 0, h * 0.45, 0); g.addColorStop(0, "#fff6d8"); g.addColorStop(1, "#f0c879"); ctx.fillStyle = g; ctx.fill();
            ctx.lineCap = "round"; ctx.lineWidth = h * 0.06; ctx.strokeStyle = "rgba(190,130,50,.6)"; for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.moveTo(-h * (0.2 - i * 0.16), -h * (0.02 + i * 0.26)); ctx.quadraticCurveTo(h * 0.06, h * (0.06 - i * 0.26), h * 0.27, -h * (0.02 + i * 0.22)); ctx.stroke(); }
        }

        // ---------- the bowl ----------
        /// <summary>The bowl w wide with the middle of its rim at (0, 0). level 0…1 = how full; a, b = the colours in it, q 0…1 = how far they are mixed into c, turn = how the marbling is turned.</summary>
        public static void bowl(double w, double level, string a, string b, string c, double q, double turn)
        {
            double z = w / 560, rx = 239 * z, ry = 67 * z; if (!Painted.prop("c_bowl", 0, 0, w, 0, 0.5, 92.0 / 400)) { flat(0, 0, w * 0.48, w * 0.13, "#dfe5f5"); } if (level <= 0.01 || a == null) return;
            ctx.save(); ctx.beginPath(); ctx.ellipse(0, 0, rx, ry, 0, 0, TAU); ctx.clip(); double y = ry * (1 - level) * 1.1 + ry * 0.12, k = 0.8 + level * 0.18; double lx = rx * k, ly = ry * k; string full = q >= 1 ? c : mix(a, c, q);
            flat(0, y + ly * 0.05, lx * 1.01, ly * 1.02, Toon.deep(full, 0.22)); flat(0, y, lx, ly, full); ctx.save(); ctx.beginPath(); ctx.ellipse(0, y, lx, ly, 0, 0, TAU); ctx.clip();
            if (b != null && q < 1)
            {   // marbling: bands of the second colour wound round the middle
                ctx.globalAlpha *= 1 - q * q; string m = mix(b, c, q); for (int i = 0; i < 3; i++) for (int s = 0; s < 14; s++) { double u = s / 13.0, an = turn * (1.3 - u * 0.6) + i * TAU / 3 + u * (1.2 + q * 4), rr = 0.12 + u * 0.86; flat(Math.cos(an) * lx * rr, y + Math.sin(an) * ly * rr, lx * (0.10 + u * 0.13) * (1 - q * 0.4), ly * (0.12 + u * 0.16) * (1 - q * 0.4), m); }
            }
            ctx.restore(); flat(-lx * 0.45, y - ly * 0.35, lx * 0.26, ly * 0.13, "rgba(255,255,255,.45)", -0.12); flat(-lx * 0.1, y - ly * 0.62, lx * 0.07, ly * 0.05, "rgba(255,255,255,.4)"); ctx.restore();
        }
        /// <summary>The wooden spoon, its tip at (0, 0), handle up to the right.</summary>
        public static void spoon(double h) { ctx.save(); ctx.rotate(0.34); foreach (var (o, c) in new[] { (h * 0.022, "#8a5524"), (0.0, "#d9995a") }) { rrect(ctx, -h * 0.045 - o, -h - o, h * 0.09 + o * 2, h * 0.86 + o * 2, h * 0.045); ctx.fillStyle = c; ctx.fill(); flat(0, -h * 0.09, h * 0.12 + o, h * 0.15 + o, c); } flat(-h * 0.015, -h * 0.55, h * 0.011, h * 0.3, "rgba(255,255,255,.4)"); ctx.restore(); }
        /// <summary>A paint pot, w wide around (0, 0).</summary>
        public static bool pot(Kind k, double w)
        {
            string own = k == KINDS[0] ? "m_pot0" : k == KINDS[1] ? "m_potY" : k == KINDS[2] ? "m_pot2" : k == KINDS[3] ? "m_pot1" : k == KINDS[4] ? "m_potP" : k == KINDS[5] ? "m_pot3" : null;
            return own != null ? Painted.prop(own, 0, 0, w) : Painted.dyedFit("m_pot0", k, 0, 0, w * 1.08);
        }

        // ---------- the four places of the choice ----------
        static double go(double u, double a, double b) => Ease.S((u - a) / (b - a));
        static double during(double u, double a, double b, double soft = 0.25) => Math.min(go(u, a, a + soft), 1 - go(u, b - soft, b));
        static readonly (int a, int b, int c)[] MIX = { (1, 3, 2), (0, 1, 6), (0, 3, 5) };
        public static void live(string id, double u)
        {
            shadow(0, 82, 104);
            switch (id)
            {
                case "find":
                {   // three friends hop one after another and the one in front waves
                    int up = (int)(u / 1.5) % 3; double q = u % 1.5 / 1.5; (int k, string s, double x, double y, double r)[] all = { (3, "square", -62, 34, 32), (1, "star", 62, 34, 34), (0, "heart", 0, 26, 42) };
                    for (int i = 0; i < 3; i++) { var a = all[i]; bool on = (i + 1) % 3 == up; double hop = on ? Math.abs(Math.sin(q * TAU)) * 22 : 0, sq = on ? Math.cos(q * TAU * 2) * -0.05 : 0; shadow(a.x, a.y + a.r * 1.3, a.r * (0.9 - hop * 0.012), 0.35); ctx.save(); ctx.translate(a.x, a.y - hop); ctx.scale(1 - sq, 1 + sq); buddy(KINDS[a.k], a.s, a.r, i * 1.1, on ? 1 : 0, on ? 1 : 0); ctx.restore(); }
                    return;
                }
                case "mix":
                {   // two pots pour, the paint swirls and turns into a new colour
                    double q = u % 6.4; var m = MIX[(int)(u / 6.4) % 3]; double first = go(q, 0.7, 1.5), second = go(q, 1.9, 2.7), mixed = go(q, 2.9, 4.3), level = (first * 0.5 + second * 0.5) * (1 - go(q, 6, 6.4)); ctx.save(); ctx.translate(0, 0); bowl(170, level, KINDS[m.a].color, second > 0 ? KINDS[m.b].color : null, KINDS[m.c].color, mixed, u * 3); ctx.restore();
                    void side(int k, int sd, double a0) { double p = during(q, a0, a0 + 1.5, 0.35); double x = sd * (86 - p * 26), y = 34 - p * 104; if (p > 0.85) { ctx.beginPath(); ctx.moveTo(x - sd * 24, y + 8); ctx.quadraticCurveTo(x - sd * 34, y + 20, x - sd * 34, 6); ctx.lineCap = "round"; ctx.lineWidth = 9; ctx.strokeStyle = KINDS[k].color; ctx.stroke(); } ctx.save(); ctx.translate(x, y); ctx.rotate(-sd * p * 1.25); pot(KINDS[k], 58); ctx.restore(); }
                    side(m.a, -1, 0.3); side(m.b, 1, 1.5); if (mixed >= 1 && q < 6.2) { double p = go(q, 4.3, 4.7) * (1 - go(q, 5.8, 6.2)); ctx.save(); ctx.translate(0, -8 - p * 44 - Math.abs(Math.sin(q * 6)) * 6); ctx.scale(p, p); buddy(KINDS[m.c], "circle", 27, 0.5, 1, 1, false); ctx.restore(); } return;
                }
                case "paint":
                {   // the brush runs over the car and leaves a new colour behind
                    double q = u % 5; int n = (int)(u / 5); int[] cs = { 0, 3, 2, 5, 6 }; Kind was = n == 0 ? PLAIN : KINDS[cs[(n + 4) % 5]], now = KINDS[cs[n % 5]]; double k = go(q, 0.8, 3), hop = during(q, 3.3, 4.6) * Math.abs(Math.sin(u * 8)) * 14; const double w = 212; if (!Painted.canDye("v_race")) return; var i0 = Painted.dyed("v_race", was.color, was.dark); var i1 = Painted.dyed("v_race", now.color, now.dark); double h = w * i0.height / i0.width, y = -4 - hop;
                    ctx.drawImage(i0, k * i0.width, 0, (1 - k) * i0.width + 0.01, i0.height, -w / 2 + k * w, y, (1 - k) * w + 0.01, h); if (k > 0) ctx.drawImage(i1, 0, 0, k * i1.width, i1.height, -w / 2, y, k * w, h); foreach (var wx in new[] { 0.238, 0.742 }) Painted.prop("m_wheel", -w / 2 + wx * w, y + h - 16, 48, u * during(q, 3.3, 4.6) * 6);
                    if (q > 0.5 && q < 3.3) { double bx = -w / 2 + k * w; Painted.prop("m_brush", bx, y + 34 + Math.sin(u * 11) * 26, 46, 2.7 + Math.sin(u * 11) * 0.12, 0.5, 0.12); } ctx.save(); ctx.translate(-84, 48); pot(now, 50); ctx.restore(); return;
                }
                default:
                {   // the monster catches what flies to it
                    double q = u % 2.6; int n = (int)(u / 2.6); Kind k = KINDS[new[] { 5, 2, 6 }[n / 3 % 3]]; string[][] food = { new[] { "x_candy", "x_yoyo", "l_lolly" }, new[] { "x_broccoli", "x_pear", "x_candy" }, new[] { "x_carrot", "x_candy", "x_honey" } }; string f = food[n / 3 % 3][n % 3]; double fly = Math.max(0, Math.min(1, (q - 0.4) / 0.9)), open = during(q, 0.35, 1.45, 0.3), chew = q > 1.45 && q < 2.3 ? Math.abs(Math.sin((q - 1.45) * 11)) * 0.3 : 0;
                    ctx.save(); ctx.translate(6, 14); monster(n / 3 % 3, k, 60, Math.max(open, chew), q > 2 ? 0.7 : 0, -1 + fly, -0.4 + fly); ctx.restore();
                    if (q > 0.1 && fly < 1) { double x = -108 + (fly * 114), y = 40 - Math.sin(fly * Math.PI) * 74 - fly * 8, s = 46 * (1 - fly * 0.45); if (f == "x_candy" || f == "l_lolly" || f == "x_yoyo") Painted.dyedFit(f, k, x, y, s, fly * 5); else Painted.fit(f, x, y, s, fly * 5); } return;
                }
            }
        }
    }
}
