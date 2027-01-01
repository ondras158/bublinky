using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>The painted animals: a paper puppet from a head with several faces, a sitting body in a shirt and an arm. Sizes of the parts are in pixels of the original picture, z is the scale.</summary>
    public static partial class Painted
    {
        /// <summary>px = width of the head, bw = width of the body (0 = as packed), cx = where the middle of the tummy is, sky = how far the tail rises above the collar; in parts of the head: top = where the skull begins, sk = its width there, ey and ex = height and half distance of the eyes.
        /// w = width of the head on the screen when the face is 2 wide, hat = the top of the head then.</summary>
        sealed class Look { public string key, fur; public double px, bw, cx, sky, top, sk, ey, ex, w, hat; }
        static Look L(string key, string fur, double px, double bw, double top, double sk, double ey, double ex, double cx = 0.5, double sky = 0, double w = 2.45, double hat = -0.78) => new Look { key = key, fur = fur, px = px, bw = bw, cx = cx, sky = sky, top = top, sk = sk, ey = ey, ex = ex, w = w, hat = hat };
        static readonly Dictionary<string, Look> LOOKS = new Dictionary<string, Look>
        {
            ["🐶"] = L("dog", "#c9772f", 501, 0, 0.05, 0.64, 0.5, 0.165, w: 2.75, hat: -0.8), ["🐱"] = L("cat", "#f58f2c", 464, 0, 0.1, 0.76, 0.56, 0.185, w: 2.4, hat: -0.72), ["🐷"] = L("pig", "#f59aa5", 473, 0, 0.04, 0.72, 0.51, 0.175), ["🐻"] = L("bob", "#9a6238", 443, 0, 0.05, 0.7, 0.53, 0.2, w: 2.35, hat: -0.8),
            ["🐼"] = L("pan", "#3a3436", 444, 0, 0.1, 0.74, 0.55, 0.21, w: 2.3, hat: -0.8), ["🐰"] = L("bun", "#f7f1f3", 409, 0, 0.36, 0.78, 0.68, 0.215, w: 2.2, hat: -0.55), ["🐘"] = L("ele", "#7db5ee", 505, 0, 0.02, 0.5, 0.49, 0.155, w: 2.95, hat: -0.75), ["🦁"] = L("lio", "#f7b43c", 493, 0, 0.05, 0.6, 0.55, 0.17, w: 2.65, hat: -1.05),
            ["🐄"] = L("cow", "#f3ecec", 498, 426, 0.13, 0.62, 0.53, 0.175), ["🐑"] = L("she", "#f7dcc0", 500, 446, 0.06, 0.66, 0.6, 0.16), ["🐐"] = L("goa", "#f7dfc0", 498, 425, 0.08, 0.62, 0.52, 0.165), ["🐴"] = L("hor", "#a05a34", 452, 441, 0.08, 0.7, 0.58, 0.195),
            ["🦊"] = L("fox", "#4a2c20", 484, 549, 0.15, 0.66, 0.6, 0.18, 0.391), ["🐺"] = L("wol", "#7d8a9c", 484, 560, 0.15, 0.66, 0.6, 0.18, 0.395), ["🐭"] = L("mou", "#b5b2b5", 501, 434, 0.19, 0.6, 0.59, 0.155), ["🐵"] = L("mon", "#7d4a26", 502, 547, 0.05, 0.62, 0.55, 0.155, 0.41),
            ["🦒"] = L("gir", "#f8bd3a", 495, 433, 0.2, 0.6, 0.59, 0.175), ["🦓"] = L("zeb", "#eee8ea", 413, 448, 0.12, 0.68, 0.57, 0.21), ["🐯"] = L("tig", "#f6922e", 462, 495, 0.08, 0.7, 0.52, 0.19, 0.442), ["🦛"] = L("hip", "#b48ce0", 441, 468, 0.07, 0.66, 0.42, 0.195),
            ["🐸"] = L("fro", "#8cc63e", 431, 442, 0.15, 0.46, 0.22, 0.3), ["🐊"] = L("cro", "#2f9a45", 458, 533, 0.05, 0.46, 0.21, 0.25, 0.414), ["🦔"] = L("hed", "#f5d2ac", 493, 475, 0.05, 0.66, 0.63, 0.17), ["🐿️"] = L("squ", "#c8622c", 453, 571, 0.2, 0.52, 0.6, 0.19, 0.385, 46),
            ["🐢"] = L("tur", "#9cc455", 419, 468, 0.01, 0.74, 0.51, 0.21), ["🦕"] = L("din", "#4fcfc4", 414, 552, 0.13, 0.74, 0.58, 0.215, 0.389), ["🐨"] = L("koa", "#a9a4a6", 515, 451, 0.05, 0.5, 0.54, 0.155),
            ["🐔"] = L("hen", "#ffffff", 437, 514, 0.2, 0.68, 0.58, 0.2, 0.435), ["🦆"] = L("duc", "#8a5a34", 438, 459, 0.08, 0.7, 0.54, 0.2), ["🐥"] = L("chi", "#ffd84a", 439, 455, 0.12, 0.7, 0.58, 0.195), ["🐧"] = L("pen", "#33456f", 448, 486, 0.1, 0.72, 0.58, 0.195), ["🦉"] = L("owl", "#8a5a34", 444, 439, 0.1, 0.68, 0.56, 0.195),
        };
        /// <summary>Animals painted whole: 0 looks, 1 eyes shut, 2 laughs.</summary>
        static readonly Dictionary<string, string> ONE = new Dictionary<string, string> { ["🐟"] = "fis", ["🐙"] = "oct", ["🐳"] = "wha", ["🐬"] = "dol", ["🦀"] = "cra", ["🐝"] = "bee", ["🐞"] = "lad", ["🦋"] = "but" };
        /// <summary>The picture exists, but its pack has not arrived.</summary>
        public static bool late(string e) => e.Length < 9 && !Packs.Here("Painted/" + (LOOKS.TryGetValue(e, out var l) ? l.key + "_0" : ONE.TryGetValue(e, out var k) ? k + "_0" : "b_" + e));
        public static bool has(string e) => LOOKS.TryGetValue(e, out var l) && get(l.key + "_0") != null;
        /// <summary>Is there a painting of this animal, and may it be used? Colouring pages keep their lines.</summary>
        public static bool can(string e) => !Ctx.lineArt && (has(e) || ONE.TryGetValue(e, out var k) && get(k + "_0") != null);
        public static string fur(string e) => LOOKS.TryGetValue(e, out var l) ? l.fur : "#ffd9b0";
        public static double hat(string e) => LOOKS[e].hat;
        public const int CALM = 0, SHUT = 1, LAUGH = 2, WIDE = 3, SAD = 4;
        static readonly HashSet<string> PARTS = new HashSet<string>();
        /// <summary>Forget all animals: every game loads only those it shows.</summary>
        public static void freeAnimals()
        {
            if (PARTS.Count == 0) { foreach (var l in LOOKS.Values) foreach (var q in new[] { "_0", "_1", "_2", "_3", "_4", "_a", "_b", "_n", "_c", "_d" }) PARTS.Add(l.key + q); foreach (var k in ONE.Values) for (int i = 0; i < 3; i++) PARTS.Add(k + "_" + i); }
            free(k => PARTS.Contains(k) || k.Contains("#") || k.StartsWith("c_") || k.StartsWith("h_") || k.StartsWith("b_") || k.StartsWith("p_") || k.StartsWith("w_") || k.StartsWith("kid") || k.StartsWith("m_") || k.StartsWith("t_") || k.StartsWith("g_") || k.StartsWith("r_") || k.StartsWith("bus_") || k.StartsWith("v_") || k.StartsWith("l_") || k.StartsWith("x_") || k.StartsWith("y_") || k.StartsWith("par_"));
        }
        static Img faceOf(Look l, int face) => get(l.key + "_" + face) ?? get(l.key + "_0");
        static bool blink(string e) => (t + (e[1] + e.Length * 7) % 25 * 0.1) % 4.1 < 0.14;

        // ---------- the puppet ----------
        /// <summary>What the puppet does and has on. bare = without clothes (_n or _c is that tummy, _d the arm). lift 0…1 = arms up (below zero = on the tummy), hold = something drawn in the lifted right hand, hands down the y axis.</summary>
        public sealed class Pose { public int face; public double lift, tilt, squash, amount = 0.45; public string tint, style, hat, phone; public bool onlyHead, bare, bust, still; public Action hold; }
        /// <summary>The whole puppet with the chin at (0, 0).</summary>
        static void puppet(string e, Look l, double z, Pose p)
        {
            var hd = faceOf(l, p.face); var bd = p.bare ? get(l.key + "_n") ?? get(l.key + "_c") ?? get(l.key + "_b") : get(l.key + "_b"); var am = p.bare ? get(l.key + "_d") ?? get(l.key + "_a") : get(l.key + "_a"); string c = p.tint == null ? null : soft(p.tint, p.amount); double breath = p.still ? 0 : Math.sin(t * 2.4 + l.px);
            void part(Img i, double x, double y, double w, double h, bool col) { ctx.drawImage(i, x, y, w, h); if (col && c != null) ctx.drawTinted(i, x, y, w, h, c); }
            ctx.save(); ctx.scale(z, z); string style = p.style ?? ""; bool bird = l.fur == "#ffffff" || e == "🦆" || e == "🐥" || e == "🐧" || e == "🦉", bare = p.bare && get(l.key + "_n") != null;
            if (style.StartsWith("school") && !bird) thing("h_bag", -118, 66, 330, -0.16);
            double bs = l.bw > 0 && !bare ? bd.width / l.bw : bare ? bd.width / 440.0 : 1, bw = bd.width / bs, bh = bd.height / bs, by = -62, half = Math.min(l.cx, 1 - l.cx) * bw; if (bare) half = bw / 2;
            if (p.bust) { double cut = 0.5; ctx.drawImage(bd, 0, 0, bd.width, bd.height * cut, -bw * l.cx, by - l.sky, bw, bh * cut); } else part(bd, -bw * (bare ? 0.5 : l.cx), by - l.sky - breath * 2.5, bw, bh * (1 + breath * 0.012), !p.onlyHead);
            if (style == "work") thing("h_vest", 0, 92, 318, 0);
            void arm(int sd, double turn) { ctx.save(); ctx.translate(sd * half * (p.bare ? 0.6 : 0.67), by + 62); ctx.scale(sd, 1); ctx.rotate(turn); double az = p.phone != null || p.lift > 0.2 ? 0.92 : 0.84; ctx.scale(az, az); part(am, -am.width / 2.0, -44, am.width, am.height, !p.onlyHead); if (sd > 0 && p.hold != null) { ctx.translate(0, am.height - 84); p.hold(); } ctx.restore(); }
            if (!p.bust) { double turn = -0.3 - p.lift * (2.0 + (p.lift > 0.2 ? Math.sin(t * 12) * 0.2 : 0)); arm(-1, turn); if (p.phone == null) arm(1, turn); }
            if (style.EndsWith("winter")) { var s = get("h_scarf"); ctx.drawImage(s, -178, -92, 356, 356.0 * s.height / s.width); }
            double w0 = l.px, h0 = w0 * hd.height / hd.width; ctx.save(); ctx.rotate(p.tilt + (p.still ? 0 : Math.sin(t * 1.4 + l.px) * 0.025)); ctx.scale(1 + p.squash * 0.5, 1 - p.squash); ctx.translate(0, breath * 2); part(hd, -w0 / 2, -h0, w0, h0, true); dressHead(l, w0, h0, p); ctx.restore();
            if (p.phone != null) { ctx.save(); ctx.translate(l.px * 0.47, -h0 * (1 - l.ey) - 40); ctx.rotate(0.16); ctx.scale(1.2, 1.2); handset(p.phone); ctx.restore(); arm(1, -2.62); }
            ctx.restore();
        }
        static void thing(string key, double x, double y, double w, double rot) { var i = get(key); if (i == null) return; double h = w * i.height / i.width; ctx.save(); ctx.translate(x, y); if (rot != 0) ctx.rotate(rot); ctx.drawImage(i, -w / 2, -h / 2, w, h); ctx.restore(); }
        /// <summary>Hats, bows and glasses on a head w0 x h0 with the chin at (0, 0).</summary>
        static void dressHead(Look l, double w0, double h0, Pose p)
        {
            if (p.hat == null || p.hat == "none") return; double y = -h0 * (1 - l.top), k = w0 * l.sk; bool flat = l.key == "fro" || l.key == "cro";
            switch (p.hat)
            {
                case "beanie": thing("h_beanie", 0, y - k * 0.12 + (flat ? 10 : 0), k * 0.96, 0); break; case "cap": thing("h_cap", 0, y - k * 0.02, k * 0.86, 0); break; case "helmet": thing("h_helm", 0, y - k * 0.03, k * 0.94, 0); break;
                case "chef": thing("h_chef", 0, y - k * 0.16, k * 0.84, 0); break; case "straw": thing("h_straw", 0, y + k * 0.02, k * 1.08, 0); break; case "crown": thing("h_crown", 0, y - k * 0.08, k * 0.5, 0); break; case "flower": thing("h_flower", 0, y + k * 0.06, k * 0.74, 0); break;
                case "fire": thing("h_fire", 0, y - k * 0.06, k * 1.06, 0); break; case "police": thing("h_police", 0, y - k * 0.06, k * 1.0, 0); break;
                case "icebag": thing("p_icebag", -8, y - k * 0.1, k * 0.72, -0.08 + Math.sin(t * 2) * 0.02); break; case "bow": thing("h_bow", k * 0.36, y + k * 0.05, k * 0.44, 0.3); break; case "glasses": if (!flat) spectacles(w0 * l.ex, -h0 * (1 - l.ey), Math.min(w0 * l.ex * 0.8, w0 * 0.145)); break;
            }
        }
        static void spectacles(double dx, double y, double r)
        {
            void ring(string c, double w, double off) { ctx.lineWidth = w; ctx.strokeStyle = c; ctx.beginPath(); ctx.moveTo(-dx + r, y + off); ctx.quadraticCurveTo(0, y - r * 0.3 + off, dx - r, y + off); ctx.stroke(); foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(sd * dx, y + off, r, 0, TAU); ctx.stroke(); } }
            foreach (var sd in new[] { -1, 1 }) PetArt.flat(sd * dx, y, r, r, "rgba(190,232,255,.16)"); ctx.lineCap = "round"; ring("#1f5fb8", 21, 2); ring("#3d8bff", 15, 0); foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(sd * dx, y, r + 2, 3.6, 4.6); ctx.lineWidth = 5; ctx.strokeStyle = "rgba(255,255,255,.8)"; ctx.stroke(); }
        }
        static void handset(string c)
        {
            void slab(double x, double y, double w, double h, double r, string q) { rrect(ctx, x, y, w, h, r); ctx.fillStyle = q; ctx.fill(); }
            slab(10, -168, 14, 60, 7, "#5b6785"); PetArt.flat(17, -170, 15, 15, "#ffd12e"); slab(-62, -118, 124, 236, 38, Toon.deep(c, 0.3)); slab(-62, -122, 124, 232, 38, c); slab(-46, -108, 92, 200, 26, G.shade(c, 0.25)); slab(-44, -106, 18, 110, 9, "rgba(255,255,255,.55)"); starPath(6, -40, 34); ctx.fillStyle = "#ffffff"; ctx.fill();
        }

        // ---------- as the games ask for them ----------
        static Pose dressed(string e, int face) { if (Toon.style == "bare") return new Pose { face = face, style = "bare", bare = true }; var w = Toon.wear(e); string h = Toon.noHat ? null : Toon.style == "work" ? "helmet" : w?.hat; if (h == null && !Toon.noHat && Toon.style == "chef") h = "chef"; if (Toon.style.StartsWith("school") && !Toon.style.EndsWith("winter") && !Toon.noHat && (e[1] + Toon.visit) % 2 == 0) h = "cap"; if (Toon.hatNow != null) h = Toon.hatNow; return new Pose { face = face, style = Toon.style, hat = h }; }
        static int moodOf(string e, double wave) => Toon.talk >= 0 ? Toon.talk > 0.3 ? WIDE : blink(e) ? SHUT : CALM : wave > 0.35 ? LAUGH : blink(e) ? SHUT : CALM;
        static bool single(string e, double x, double y, double s, double wave)
        {
            if (!ONE.TryGetValue(e, out var k)) return false; int m = moodOf(e, wave); var i = get(k + "_" + (m == WIDE ? LAUGH : m)); double z = 0.98 * s / Math.max(i.width, i.height), w = i.width * z, h = i.height * z, sw = Math.sin(t * 3 + e[1]);
            ctx.save(); ctx.translate(x, y); if (k == "but") ctx.scale(0.86 + 0.14 * Math.sin(t * 9), 1); else if (k == "bee") ctx.translate(0, Math.sin(t * 14) * s * 0.008); else if (k == "cra") ctx.rotate(sw * 0.03); else if (k == "oct") ctx.scale(1 + sw * 0.015, 1 - sw * 0.02); else if (k != "lad") ctx.transform(1, sw * 0.035, 0, 1, 0, 0);
            ctx.drawImage(i, -w / 2, -h / 2, w, h); ctx.restore(); return true;
        }
        /// <summary>The whole animal sitting in a box of size s around (x, y).</summary>
        public static void whole(string e, double x, double y, double s, double wave)
        {
            if (single(e, x, y, s, wave)) return; var l = LOOKS[e]; var h = get(l.key + "_0"); var b = get(l.key + "_b"); double hh = l.px * h.height / h.width, bh = b.height / (l.bw > 0 ? b.width / l.bw : 1) - l.sky, z = s / (hh * (1 - l.top * 0.5) + bh - 62);
            var p = dressed(e, moodOf(e, wave)); p.lift = Math.max(0, Math.min(1, wave)); p.phone = Toon.phone; ctx.save(); ctx.translate(x, y + 0.49 * s - (bh - 62) * z); puppet(e, l, z, p); ctx.restore();
        }
        /// <summary>Only the head, about size wide, centred at (x, y).</summary>
        public static void face(string e, double x, double y, double size, bool shoulders = false)
        {
            if (single(e, x, y, size, 0)) return; var l = LOOKS[e]; var i0 = get(l.key + "_0"); double r = (double)i0.height / i0.width, w = size * 1.04 / Math.max(1, r), z = w / l.px; double a, b, c, d; var m = ctx.getTransform(); a = m.a; b = m.b; c = Math.sqrt(a * a + b * b); d = c * size;
            var p = dressed(e, d < 80 * DPR ? CALM : moodOf(e, 0)); ctx.save(); ctx.translate(x, y + w * r / 2); if (shoulders) { p.bust = true; p.still = true; puppet(e, l, z, p); }
            else { ctx.scale(z, z); ctx.rotate(Math.sin(t * 1.4 + l.px) * 0.02); var hd = faceOf(l, p.face); ctx.drawImage(hd, -l.px / 2, -l.px * r, l.px, l.px * r); dressHead(l, l.px, l.px * r, p); }
            ctx.restore();
        }
        /// <summary>An animal with the middle of the face at (0, 0) and the face about 2s wide. face = one of the heads, lift 0…1 = arms up, tint = colour laid over it.</summary>
        public static void animal(string e, double s, int face, double lift, double tilt, double squash, string tint = null, double amount = 0.45, bool onlyHead = false)
            => sitting(e, 0, 0, s, new Pose { face = face, lift = lift, tilt = tilt, squash = squash, tint = tint, amount = amount, onlyHead = onlyHead });
        /// <summary>The same with everything about the pose chosen by the game.</summary>
        public static void sitting(string e, double x, double y, double s, Pose p) { var l = LOOKS[e]; ctx.save(); ctx.translate(x, y + 0.98 * s); puppet(e, l, l.w * s / l.px, p); ctx.restore(); }
        /// <summary>The big head of the bath and the doctor: s = the radius of the face.</summary>
        public static void petHead(string e, double x, double y, double s, PetFace f)
        {
            var l = LOOKS[e]; int m = f.mood == "glad" ? LAUGH : f.mood == "squint" || blink(e) ? SHUT : f.mood == "sad" ? SAD : CALM; var hd = faceOf(l, m); double w = l.px, h = w * hd.height / hd.width, z = l.w * s / w;
            ctx.save(); ctx.translate(x + f.lookX * s * 0.05, y + 0.98 * s + f.lookY * s * 0.03); ctx.rotate(f.lookX * 0.05 + f.shake * Math.sin(t * 40) * 0.06 + Math.sin(t * 1.4) * 0.015 + (f.mood == "squint" ? Math.sin(t * 24) * 0.02 : 0)); ctx.scale(z * (1 + f.wind * Math.sin(t * 22) * 0.012), z * (1 + f.lookY * -0.02)); ctx.drawImage(hd, -w / 2, -h, w, h); if (f.bow) dressHead(l, w, h, new Pose { hat = "bow" }); ctx.restore();
        }
        /// <summary>The tummy without clothes for the bath, under petHead.</summary>
        public static bool petBody(string e, double x, double y, double s) { var l = LOOKS[e]; var b = get(l.key + "_n"); if (b == null) return false; double z = l.w * s / l.px, w = 440 * z, h = w * b.height / b.width; ctx.drawImage(b, x - w / 2, y + 0.98 * s - 62 * z, w, h); return true; }
        static string soft(string c, double a) { var q = Css.Parse(c); return $"rgba({(int)(q.r * 255)},{(int)(q.g * 255)},{(int)(q.b * 255)},{a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"; }
    }
}
