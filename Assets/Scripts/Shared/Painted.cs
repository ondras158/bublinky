using System;
using System.Collections.Generic;
using UnityEngine;
using static Bublinky.G;
using Rc = Bublinky.Build.Rc;

namespace Bublinky
{
    /// <summary>Hand-painted pictures (Resources/Painted) put together and moved: the village street and the bear cook as a paper puppet.</summary>
    public static class Painted
    {
        const double TAU = Math.PI * 2;
        static readonly Dictionary<string, Img> all = new Dictionary<string, Img>();
        public static Img get(string key)
        {
            if (all.TryGetValue(key, out var i)) return i;
            Gfx.Flush(); Texture2D t = null; var b = Resources.Load<TextAsset>("Painted/" + key);
            if (b) { t = decode(b.bytes); Resources.UnloadAsset(b); }
            return all[key] = t ? new Img(t) : null;
        }
        /// <summary>A plain JPG, or a small packed cut-out: "PA", length of the JPG, the JPG, then runs of see-through values from the top row down.</summary>
        static Texture2D decode(byte[] b)
        {
            bool cut = b.Length > 6 && b[0] == 'P' && b[1] == 'A'; var t = new Texture2D(2, 2, TextureFormat.RGBA32, !cut) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            if (!cut) return t.LoadImage(b, true) ? t : null;
            int n = BitConverter.ToInt32(b, 2), p = 6 + n; var j = new byte[n]; Array.Copy(b, 6, j, 0, n); if (!t.LoadImage(j)) return null;
            int w = t.width, h = t.height, k = 0, size = w * h; var c = t.GetPixels32(); UnityEngine.Object.Destroy(t);
            while (p + 2 < b.Length && k < size) { byte v = b[p]; int m = b[p + 1] | b[p + 2] << 8; p += 3; for (; m > 0 && k < size; m--, k++) c[(h - 1 - k / w) * w + k % w].a = v; }
            t = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixels32(c); t.Apply(true, true); return t;
        }
        /// <summary>Forget pictures that are not needed now, to save memory.</summary>
        public static void free(Func<string, bool> which)
        {
            var keys = new List<string>(); foreach (var k in all.Keys) if (which(k)) keys.Add(k); if (keys.Count == 0) return; Gfx.Flush();
            foreach (var k in keys) { if (all[k] != null) UnityEngine.Object.Destroy(all[k].tex); all.Remove(k); }
        }
        public static bool ready => get("village") != null && get("pizza") != null && get("bear_body") != null;
        /// <summary>A picture of the given height standing on (x, y).</summary>
        static void stand(string key, double x, double y, double h) { var i = get(key); if (i != null) { double w = h * i.width / i.height; ctx.drawImage(i, x - w / 2, y - h, w, h); } }
        static void shade(double x, double y, double rx, double ry, double a) { for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.ellipse(x, y, rx * (1 - i * 0.16), ry * (1 - i * 0.16), 0, 0, TAU); ctx.fillStyle = $"rgba(40,70,20,{a / 3})"; ctx.fill(); } }

        // ---------- the village ----------
        /// <summary>The whole view drifts slowly from side to side; near things move more than far ones.</summary>
        public static double drift(double depth) => Math.sin(t * 0.22) * Math.min(W, H) * 0.012 * depth;
        public static void village()
        {
            var bg = get("village"); double s = Math.max(W, H) * 1.05, x = W > H ? (W - s) / 2 : W / 2 - s * 0.46, y = W > H ? Math.min(0, Math.max(H - s, H * 0.2 - s * 0.205)) : -s * 0.02;
            double dx = Math.max(W - s - x, Math.min(-x, drift(0.5))); ctx.drawImage(bg, x + dx, y, s, s);
            // clouds, pale near the painted trees at the sides
            for (int i = 0; i < 4; i++)
            {
                double u = (i * 0.29 + t * (0.0035 + i % 2 * 0.0015)) % 1.2 - 0.1, cy = s * (0.045 + i * 0.37 % 1 * 0.055) + y * (W > H ? 0.55 : 1), w = s * (0.075 + i % 3 * 0.02), cx = x + (0.13 + u * 0.72) * s; if (W < H) cx = -w + (u + 0.1) / 1.2 * (W + 2 * w);
                double a = W < H ? 1 : Math.max(0, Math.min(1, Math.min(u + 0.06, 1.06 - u) * 7)); if (a <= 0) continue; ctx.globalAlpha = a * 0.95; var c = get("cloud"); ctx.drawImage(c, cx - w / 2, cy, w, w * c.height / c.width);
            }
            ctx.globalAlpha = 1;
            // their shadows glide over the meadow
            for (int i = 0; i < 2; i++) { double u = (i * 0.55 + t * 0.011) % 1.3 - 0.15, r = Math.min(W, H) * 0.3; ctx.save(); ctx.beginPath(); ctx.rect(0, y + s * 0.23, W, H); ctx.clip(); for (int j = 0; j < 4; j++) { ctx.beginPath(); ctx.ellipse(W * u, H * (0.5 + i * 0.3), r * (1.25 - j * 0.13), r * (0.4 - j * 0.045), 0, 0, TAU); ctx.fillStyle = "rgba(30,90,30,.028)"; ctx.fill(); } ctx.restore(); }
        }
        /// <summary>Where the food ends and the walls begin, the eyes and the colour around them, in pixels of the original picture (h high); the imported one is smaller.</summary>
        static readonly Dictionary<string, (double h, double cut, double x0, double x1, double y, string skin)> FACES = new Dictionary<string, (double, double, double, double, double, string)>
        { ["pizza"] = (653, 325, 179, 326, 174, "#fed86c"), ["cakes"] = (653, 324, 176, 333, 201, "#faeee4"), ["ice"] = (651, 329, 182, 323, 208, "#feb2c4"), ["burger"] = (620, 292, 185, 329, 128, "#f8ae4f"), ["soup"] = (630, 305, 197, 339, 218, "#74bff5"), ["magic"] = (604, 278, 186, 329, 186, "#6b4e93") };
        /// <summary>One shop with its ground line at (0, 0), about 270 high; b = how much it is squashed by a finger.</summary>
        public static void shop(string id, int i, double b, double size)
        {
            ctx.save(); ctx.translate(0, 30); ctx.scale(size, size); ctx.translate(0, -30); shopAt(id, i, b); ctx.restore();
        }
        public static bool blinkTest;
        static void shopAt(string id, int i, double b)
        {
            double beat = Math.max(0, Math.sin(t * 1.1 - i * 1.05)), hop = Math.pow(beat, 10) * 0.028; shade(4, 22, 134, 28, 0.42);
            var img = get(id); var f = FACES[id]; double h = f.h, w = h * img.width / img.height, z = 280 / h, px = img.height / h, cut = f.cut, cy = Math.sin(t * 2.1 + i * 1.3);
            ctx.save(); ctx.translate(0, 30); ctx.scale(z * (1 + b - hop * 0.6), z * (1 - b + hop)); ctx.translate(-w / 2, -h);
            ctx.drawImage(img, 0, cut * px, img.width, (h - cut) * px, 0, cut, w, h - cut);
            // the food on top sways and breathes like jelly, held at the edge of the roof
            ctx.translate(0, cut); double sway = Math.sin(t * 1.5 + i * 1.9) * 0.022 + b * Math.sin(t * 40) * 0.25; ctx.transform(1, 0, sway, 1 + cy * 0.016 - b * 1.2, -sway * 0, 0); ctx.translate(0, -cut);
            ctx.drawImage(img, 0, 0, img.width, cut * px, 0, 0, w, cut);
            if (blinkTest || (t + i * 0.83) % 4.1 < 0.16 || b > 0.01) foreach (var ex in new[] { f.x0, f.x1 }) { ctx.beginPath(); ctx.ellipse(ex, f.y, 27, 33, 0, 0, TAU); ctx.fillStyle = f.skin; ctx.fill(); ctx.beginPath(); if (b > 0.01) ctx.arc(ex, f.y + 10, 19, Math.PI + 0.3, TAU - 0.3); else ctx.arc(ex, f.y - 6, 19, 0.3, Math.PI - 0.3); ctx.lineCap = "round"; ctx.lineWidth = 8; ctx.strokeStyle = "#2a1420"; ctx.stroke(); }
            ctx.restore();
            var (sx, sy, col) = id == "soup" ? (0.0, -240.0, "255,255,255") : id == "magic" ? (4.0, -226.0, "150,245,90") : (0, 0, null); if (col == null) return;
            for (int j = 0; j < 5; j++)
            {
                double k = (t * 0.22 + j / 5.0) % 1, a = Math.sin(k * Math.PI), q = Math.sin(k * 5 + j * 2);
                if (id == "magic") { double r = 4 + j % 3 * 2.4; ctx.beginPath(); ctx.arc(sx + (j - 2) * 19 + q * 5, sy - k * 62, r, 0, TAU); ctx.fillStyle = $"rgba({col},{a * 0.6})"; ctx.fill(); ctx.lineWidth = 1.6; ctx.strokeStyle = $"rgba(70,170,30,{a})"; ctx.stroke(); ctx.beginPath(); ctx.arc(sx + (j - 2) * 19 + q * 5 - r * 0.3, sy - k * 62 - r * 0.3, r * 0.28, 0, TAU); ctx.fillStyle = $"rgba(255,255,255,{a})"; ctx.fill(); }
                else for (int m = 0; m < 3; m++) { ctx.beginPath(); ctx.arc(sx + q * 9 + k * 14 + (m - 1) * 7, sy - k * 50 - (m == 1 ? 6 : 0), (6 + k * 9) * (1 - m * 0.12), 0, TAU); ctx.fillStyle = $"rgba({col},{a * 0.3})"; ctx.fill(); }
            }
        }
        public static void butterflies()
        {
            var i = get("butterfly"); double k = Math.min(W, H) / 720;
            for (int n = 0; n < 3; n++)
            {
                double q = t * (0.16 + n * 0.03) + n * 2.1, x = W * (0.5 + 0.46 * Math.sin(q)), y = H * (0.55 + 0.27 * Math.sin(q * 1.7 + n)) + Math.sin(t * 3 + n) * 6 * k, dir = Math.cos(q), w = (44 + n * 6) * k + 8, flap = 0.35 + 0.65 * Math.abs(Math.sin(t * 7 + n * 2));
                shade(x, y + w * 1.1, w * 0.3 * flap, w * 0.09, 0.3); ctx.save(); ctx.translate(x, y); ctx.rotate(dir * 0.5); ctx.scale(flap, 1); ctx.drawImage(i, -w / 2, -w * 0.38, w, w * i.height / i.width); ctx.restore();
            }
        }

        // ---------- the bear ----------
        /// <summary>The cook, feet at (0, 0), h high. wave 0…1 = the free paw is up; joy 0…1 = laughing; lift = how far he is in a jump (-1 crouching … 1 stretched).</summary>
        public static void bear(double h, double wave, double joy, double lift, double lean)
        {
            // all sizes in pixels of the pictures; the body is 531 high, the head sits 62 deep in the collar
            double z = h / 1010, breath = Math.sin(t * 2.6), stir = Math.sin(t * 3.1); ctx.save(); ctx.scale(z, z); ctx.rotate(lean); ctx.scale(1 - lift * 0.06, 1 + lift * 0.08 + breath * 0.006);
            void piece(string key, double px, double py, double jx, double jy, double a, bool flip = false) { var i = get(key); double w = i.width, hh = i.height; if (key.StartsWith("bear_arm")) { hh = 381; w = 194; } else if (key == "bear_spoon") { hh = 541; w = 227; } ctx.save(); ctx.translate(jx, jy); ctx.rotate(a); if (flip) ctx.scale(-1, 1); ctx.drawImage(i, -px, -py, w, hh); ctx.restore(); }
            double top = -531, sh = top + 96 - breath * 3;
            // the arm with the spoon, the body, the head, the arm that waves (in front of the head when it is up)
            var bodyImg = get("bear_body"); ctx.drawImage(bodyImg, -230, top, 474, 531);
            piece("bear_spoon", 92, 48, 168, sh, -0.28 - stir * 0.07 - joy * (1.1 + stir * 0.2) - lift * 0.25); double up = 0.22 + wave * (2.25 + Math.sin(t * 9) * 0.24) + lift * 0.3; if (wave < 0.3) piece("bear_arm", 97, 46, -164, sh, up);
            ctx.save(); ctx.translate(0, top + 66); ctx.rotate(Math.sin(t * 1.3) * 0.035 - lean * 0.6 + wave * 0.07); ctx.translate(0, breath * 4 - lift * 14); ctx.drawImage(get(joy > 0.5 ? "bear_laugh" : "bear_head"), -235, -544, 471, 544);
            if (joy <= 0.5 && t % 3.7 < 0.15) foreach (var ex in new[] { -93.0, 81 }) { ctx.beginPath(); ctx.ellipse(ex, -179, 47, 48, 0, 0, TAU); ctx.fillStyle = "#a5662b"; ctx.fill(); ctx.beginPath(); ctx.arc(ex, -190, 36, 0.35, Math.PI - 0.35); ctx.lineCap = "round"; ctx.lineWidth = 9; ctx.strokeStyle = "#3a1f12"; ctx.stroke(); }
            ctx.restore(); if (wave >= 0.3) piece("bear_arm", 97, 46, -164, sh, up); ctx.restore();
        }
        // he visits one shop after another
        static int from = 0, to = 0; static double since = 0, happy = 0, lastT;
        const double STAY = 3.4, HOP = 0.52;
        static (double x, double y, double s) at(int i, bool wide) { var (x, y, s) = CookArt.spot(i, wide); double side = i % 3 == 1 && wide ? 1 : (wide ? i % 3 == 0 : i % 2 == 0) ? 1 : -1; return (x + side * 118 * s, y + 38 * s, s); }
        static Rc where = new Rc(0, 0, 0, 0);
        public static bool tapped(double x, double y) { if (!where.has(x, y)) return false; happy = 1.6; return true; }
        public static void cheer(int i) { happy = 1.6; }
        public static void walkingBear(bool wide, int pressed)
        {
            double dt = Math.max(0, Math.min(0.1, t - lastT)); lastT = t; since += dt; happy = Math.max(0, happy - dt);
            var a = at(from, wide); var b = at(to, wide); double d = Math.hypot(b.x - a.x, b.y - a.y); int hops = Math.max(1, (int)Math.round(d / (95 * a.s))); double trip = from == to ? 0 : hops * HOP;
            if (since > trip + STAY && happy <= 0) { from = to; int[] order = wide ? new[] { 1, 2, 5, 0, 3, 4 } : new[] { 1, 3, 0, 5, 2, 4 }; to = order[to]; since = 0; a = at(from, wide); b = at(to, wide); d = Math.hypot(b.x - a.x, b.y - a.y); hops = Math.max(1, (int)Math.round(d / (95 * a.s))); trip = hops * HOP; }
            double x = b.x, y = b.y, up = 0, lift = 0, lean = 0, wave = 0;
            if (since < trip) { double q = since / HOP, f = q % 1, e = f < 0.16 ? 0 : f > 0.88 ? 1 : (f - 0.16) / 0.72, k = ((int)q + e) / hops; x = a.x + (b.x - a.x) * k; y = a.y + (b.y - a.y) * k; up = Math.sin(e * Math.PI) * 30; lift = f < 0.16 ? -f / 0.16 : f > 0.88 ? -(1 - f) / 0.12 * 0.9 : Math.sin(e * Math.PI); lean = Math.sign(b.x - a.x) * 0.09 * Math.min(1, Math.sin(k * Math.PI) * 4); }
            else { double r = since - trip; wave = Math.max(0, Math.min(1, Math.min((r - 0.3) * 4, (2.4 - r) * 4))); }
            if (happy > 0) { double q = (1.6 - happy) / 0.4 % 1; up = Math.sin(q * Math.PI) * 34; lift = Math.sin(q * Math.PI) - 0.2; wave = 1; }
            double s = b.s, h = 158 * s; x += drift(1.3); shade(x, y, 36 * s * (1 - up / 90), 9 * s * (1 - up / 90), 0.75); where = new Rc(x - 48 * s, y - h, 96 * s, h);
            ctx.save(); ctx.translate(x, y - up * s); bear(h, wave, happy > 0 ? 1 : 0, lift, lean); ctx.restore();
        }

        // ---------- Bublinka ----------
        public static bool ball => get("bub_0") != null;
        /// <summary>Bublinka with the middle at (0, 0) and the radius R; joy = laughing, wave 0…1 = how far the hand is up.</summary>
        public static void bubble(double R, bool joy, double wave)
        {
            var im = get(joy ? "bub_1" : (t + 0.9) % 3.9 < 0.15 ? "bub_2" : "bub_0"); var foot = get("bub_foot"); var arm = get("bub_arm"); double breath = Math.sin(t * 2.6) * 0.012;
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * R * 0.42, R * 0.98); ctx.scale(sd, 1); ctx.drawImage(foot, -R * 0.3, -R * 0.24, R * 0.6, R * 0.45); ctx.restore(); }
            double ah = R * 0.82, aw = ah * arm.width / arm.height;
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * R * 0.88, R * 0.2); ctx.scale(sd, 1); ctx.rotate(sd < 0 ? 1.75 + Math.sin(t * 2.6) * 0.08 : 1.75 - wave * (1.7 - Math.sin(t * 9) * 0.3)); ctx.drawImage(arm, -aw * 0.2, -ah * 0.86, aw, ah); ctx.restore(); }
            double w = R * 2.06, h = w * im.height / im.width; ctx.save(); ctx.scale(1 - breath, 1 + breath); ctx.drawImage(im, -w / 2, -h / 2, w, h); ctx.restore();
        }

        // ---------- the kitchens ----------
        /// <summary>Where the back edge of the worktop is, in parts of the picture.</summary>
        static readonly Dictionary<string, double> EDGE = new Dictionary<string, double> { ["pizza"] = 0.578, ["cakes"] = 0.577, ["ice"] = 0.555, ["burger"] = 0.544, ["soup"] = 0.577, ["magic"] = 0.577 };
        /// <summary>The room with the back edge of the worktop at gy.</summary>
        public static bool kitchen(string id, double gy)
        {
            var i = get("k_" + id); if (i == null) return false; double f = EDGE[id], s = Math.max(W, gy / f), x = (W - s) / 2, y = gy - f * s; if (W < H) x = W / 2 - s * 0.485; x = Math.max(W - s, Math.min(0, x));
            ctx.drawImage(i, x, y, s, s); if (y + s < H) ctx.drawImage(i, 0, i.height * 0.985, i.width, i.height * 0.012, x, y + s - 1, s, H - y - s + 2); return true;
        }
        /// <summary>The menu's meadow with the rainbow.</summary>
        public static bool meadow() { var i = get("meadow"); if (i == null) return false; double s = Math.max(W, H); ctx.drawImage(i, (W - s) / 2, 0, s, s); return true; }
        public static void clouds(double top, double size)
        {
            var c = get("cloud"); if (c == null) return; for (int i = 0; i < 4; i++) { double w = size * (1 + i % 3 * 0.25), x = -w + ((i * 0.27 + t * (0.0045 + i % 2 * 0.002)) % 1.0) * (W + 2 * w); ctx.globalAlpha = 0.95; ctx.drawImage(c, x, top + i * 0.37 % 1 * size * 1.5, w, w * c.height / c.width); }
            ctx.globalAlpha = 1;
        }

        // ---------- the animals ----------
        sealed class Look { public string key; public double px, w, hat; }
        /// <summary>px = width of the head in the pixels of its body, w = its width on the screen in parts of the size, hat = where the top of the head is.</summary>
        static readonly Dictionary<string, Look> LOOKS = new Dictionary<string, Look>
        {
            ["🐶"] = new Look { key = "dog", px = 501, w = 2.75, hat = -0.8 }, ["🐱"] = new Look { key = "cat", px = 464, w = 2.4, hat = -0.72 }, ["🐷"] = new Look { key = "pig", px = 473, w = 2.45, hat = -0.78 }, ["🐻"] = new Look { key = "bob", px = 443, w = 2.35, hat = -0.8 },
            ["🐼"] = new Look { key = "pan", px = 444, w = 2.3, hat = -0.8 }, ["🐰"] = new Look { key = "bun", px = 409, w = 2.2, hat = -0.55 }, ["🐘"] = new Look { key = "ele", px = 505, w = 2.95, hat = -0.75 }, ["🦁"] = new Look { key = "lio", px = 493, w = 2.65, hat = -1.05 },
        };
        public static bool has(string e) => LOOKS.TryGetValue(e, out var l) && get(l.key + "_0") != null;
        public static double hat(string e) => LOOKS[e].hat;
        public const int CALM = 0, SHUT = 1, LAUGH = 2, WIDE = 3;
        /// <summary>An animal with the middle of the face at (0, 0) and the face about 2s wide. face = one of the four heads, lift 0…1 = arms up, tint = colour laid over it.</summary>
        public static void animal(string e, double s, int face, double lift, double tilt, double squash, string tint = null, double amount = 0.45, bool onlyHead = false)
        {
            var l = LOOKS[e]; double z = l.w * s / l.px, chin = 0.98 * s, breath = Math.sin(t * 2.4 + l.px); var hd = get(l.key + "_" + face); var bd = get(l.key + "_b"); var am = get(l.key + "_a"); string c = tint == null ? null : soft(tint, amount);
            void part(Img i, double x, double y, double w, double h, bool col) { ctx.drawImage(i, x, y, w, h); if (col && c != null) ctx.drawTinted(i, x, y, w, h, c); }
            double by = chin - 62 * z, bw = bd.width * z, bh = bd.height * z; part(bd, -bw / 2, by - breath * 0.012 * s, bw, bh * (1 + breath * 0.012), !onlyHead);
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * bw * 0.335, by + 62 * z); ctx.scale(sd, 1); ctx.rotate(-0.3 - lift * (2.0 + Math.sin(t * 12) * 0.2)); part(am, -am.width * z / 2, -44 * z, am.width * z, am.height * z, !onlyHead); ctx.restore(); }
            double w0 = l.w * s, h0 = w0 * hd.height / hd.width; ctx.save(); ctx.translate(0, chin); ctx.rotate(tilt + Math.sin(t * 1.4 + l.px) * 0.025); ctx.scale(1 + squash * 0.5, 1 - squash); part(hd, -w0 / 2, -h0 + breath * 0.01 * s, w0, h0, true); ctx.restore();
        }
        static string soft(string c, double a) { var q = Css.Parse(c); return $"rgba({(int)(q.r * 255)},{(int)(q.g * 255)},{(int)(q.b * 255)},{a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"; }

        // ---------- the menu ----------
        static double peekJoy; static Rc peekAt = new Rc(0, 0, 0, 0);
        /// <summary>The cook looks out from behind a card; (x, y) = the middle of the edge that hides him. Drawn before the cards.</summary>
        public static void peek(double x, double y, double h, double dt)
        {
            peekJoy = Math.max(0, peekJoy - dt); double c = (t + 6) % 11, up = Math.max(0, Math.min(1, Math.min(c * 2.2, (7.5 - c) * 2.2))); if (peekJoy > 0) up = 1; peekAt = new Rc(0, 0, 0, 0); if (up <= 0) return;
            up = up * up * (3 - 2 * up); double hop = peekJoy > 0 ? Math.abs(Math.sin(peekJoy * 7)) * h * 0.05 : 0; ctx.save(); ctx.translate(x, y + h * (0.98 - 0.58 * up) - hop); bear(h, c > 1 && c < 5.5 || peekJoy > 0 ? 1 : 0, peekJoy > 0 ? 1 : 0, 0, 0.04); ctx.restore(); if (up > 0.6) peekAt = new Rc(x - h * 0.24, y - h * 0.6, h * 0.48, h * 0.58);
        }
        public static bool peekHit(double x, double y) { if (!peekAt.has(x, y)) return false; peekJoy = 1.8; return true; }
    }
}
