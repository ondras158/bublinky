using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Písmenka: four games with capital letters – write one with a finger, find one, what a word begins with, put together your own name.</summary>
    public sealed class LetterGames : FourGames
    {
        static readonly Entry[] GAMES = { E("trace", "Napiš", () => new WriteSite()), E("find", "Najdi", () => new LetterSite()), E("first", "Čím začíná?", () => new FirstSite()), E("name", "Moje jméno", () => new NameSite()) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-lettergames";
        protected override string ask => "Co uděláme s písmenky?";
        protected override void live(string id, double u) => LetterArt.live(id, u);
        protected override void backdrop() { cachedLayer("scene", "letteryard", () => { if (!Painted.place("forest", 0.42, H * (wide ? 0.42 : 0.2))) CookArt.meadow(); }); Painted.clouds(H * 0.03, Math.min(W, H) * 0.17); }
    }

    /// <summary>A word with its picture; it begins with the same letter in both languages.</summary>
    public sealed class Word
    {
        public string cz, sk, pic; public string text => Lang.sk ? sk : cz; public string first => cz.Substring(0, 1).ToUpper(LetterArt.CI);
        public string caps => text.ToUpper(LetterArt.CI);
        public bool animal => pic.IndexOf('_') < 0;
        public void draw(double x, double y, double s, double joy = 0)
        {
            if (animal) { critter(pic, x, y, s, joy); return; }
            Painted.fit(pic, x, y, s); if (pic == "v_race") foreach (var u in new[] { 0.238, 0.742 }) Painted.prop("m_wheel", x + (u - 0.5) * s, y + s * (Painted.ratio(pic) / 2 - 0.075), s * 0.225, joy * 8);
        }
        public void sound() { var a = ANIMALS.FirstOrDefault(q => q.e == pic); if (a != null) animalSound(a); else chime(); }
    }

    public static class LetterArt
    {
        const double TAU = Math.PI * 2; public static readonly CultureInfo CI = CultureInfo.InvariantCulture;
        static Word A(string cz, string sk, string pic) => new Word { cz = cz, sk = sk, pic = pic };
        public static readonly Word[] WORDS = {
            A("auto", "auto", "v_race"), A("banán", "banán", "x_banana"), A("balónek", "balón", "x_balloon"), A("cukrátko", "cukrík", "x_candy"), A("čepice", "čiapka", "h_beanie"), A("deštník", "dáždnik", "w_umbrella"), A("delfín", "delfín", "🐬"), A("dinosaurus", "dinosaurus", "🦕"),
            A("hruška", "hruška", "x_pear"), A("jablko", "jablko", "x_apple"), A("jahoda", "jahoda", "x_strawberry"), A("ježek", "ježko", "🦔"), A("koník", "koník", "🐴"), A("koala", "koala", "🐨"), A("kuřátko", "kuriatko", "🐥"), A("lev", "lev", "🦁"), A("liška", "líška", "🦊"), A("loď", "loď", "p_boat"),
            A("medvěd", "medveď", "🐻"), A("myška", "myška", "🐭"), A("mrkev", "mrkva", "x_carrot"), A("opička", "opička", "🐵"), A("ovečka", "ovečka", "🐑"), A("prasátko", "prasiatko", "🐷"), A("panda", "panda", "🐼"), A("raketa", "raketa", "x_rocket"), A("rybička", "rybička", "🐟"),
            A("slon", "slon", "🐘"), A("sova", "sova", "🦉"), A("slunečnice", "slnečnica", "x_sunflower"), A("tygr", "tiger", "🐯"), A("tučňák", "tučniak", "🐧"), A("traktor", "traktor", "x_tractor"), A("vlk", "vlk", "🐺"), A("včelka", "včielka", "🐝"), A("velryba", "veľryba", "🐳"),
            A("zebra", "zebra", "🦓"), A("žirafa", "žirafa", "🦒"), A("žabka", "žabka", "🐸") };
        static readonly string[] COLS = { "#ff5a4e", "#ff8a2a", "#3cc46e", "#3d8bff", "#a066ff", "#ff6fa8", "#27bfb4" };
        /// <summary>Every letter keeps its own colour.</summary>
        public static string col(string c) => COLS[(c[0] * 3 + 1) % 7];
        /// <summary>The Czech text for Czech, the Slovak one for Slovak.</summary>
        public static string L(string cz, string sk) => Lang.sk ? sk : cz;

        // ---------- how the letters are written: M start, L line, A arc (middle, half sizes, from and to in degrees); one stroke after another ----------
        static readonly Dictionary<string, string> STROKES = new Dictionary<string, string> {
            { "A", "M50 0 L8 120|M50 0 L92 120|M24 78 L76 78" }, { "B", "M18 0 L18 120|M18 0 L48 0 A48 29 32 29 -90 90 L18 58|M18 58 L50 58 A50 89 36 31 -90 90 L18 120" }, { "C", "A54 60 44 60 -48 -312" }, { "D", "M16 0 L16 120|M16 0 L38 0 A38 60 50 60 -90 90 L16 120" },
            { "E", "M20 0 L20 120|M20 0 L84 0|M20 58 L74 58|M20 120 L84 120" }, { "F", "M20 0 L20 120|M20 0 L84 0|M20 58 L74 58" }, { "H", "M14 0 L14 120|M86 0 L86 120|M14 60 L86 60" }, { "I", "M50 0 L50 120" }, { "J", "M72 0 L72 84 A44 84 28 36 0 150" },
            { "K", "M18 0 L18 120|M84 0 L18 70|M42 46 L88 120" }, { "L", "M22 0 L22 120 L84 120" }, { "M", "M10 120 L10 0 L50 70 L90 0 L90 120" }, { "N", "M14 120 L14 0 L86 120 L86 0" }, { "O", "A50 60 46 60 -90 -450" }, { "P", "M18 0 L18 120|M18 0 L48 0 A48 32 36 32 -90 90 L18 64" },
            { "R", "M18 0 L18 120|M18 0 L48 0 A48 32 36 32 -90 90 L18 64|M46 64 L86 120" }, { "S", "A50 30 34 30 -30 -270 A50 90 37 30 -90 150" }, { "T", "M8 0 L92 0|M50 0 L50 120" }, { "U", "M14 0 L14 78 A50 78 36 42 180 0 L86 0" }, { "V", "M10 0 L50 120 L90 0" }, { "Z", "M14 0 L86 0 L14 120 L86 120" } };
        public static bool writes(string c) => STROKES.ContainsKey(c);
        public static List<List<(double x, double y)>> strokes(string c)
        {
            var all = new List<List<(double, double)>>();
            foreach (var part in STROKES[c].Split('|'))
            {
                var pts = new List<(double x, double y)>(); var f = part.Split(' '); double n(int i) => double.Parse(f[i], CI);
                void to(double x, double y) { if (pts.Count == 0) { pts.Add((x, y)); return; } var p = pts[pts.Count - 1]; int k = (int)Math.max(1, Math.round(Math.hypot(x - p.x, y - p.y) / 4)); for (int j = 1; j <= k; j++) pts.Add((p.x + (x - p.x) * j / k, p.y + (y - p.y) * j / k)); }
                for (int i = 0; i < f.Length;)
                {
                    char w = f[i][0]; f[i] = f[i].Substring(1); if (w != 'A') { to(n(i), n(i + 1)); i += 2; continue; }
                    double cx = n(i), cy = n(i + 1), rx = n(i + 2), ry = n(i + 3), a0 = n(i + 4) * Math.PI / 180, a1 = n(i + 5) * Math.PI / 180; int m = (int)Math.ceil(Math.abs(a1 - a0) * Math.max(rx, ry) / 4); for (int j = 0; j <= m; j++) { double a = a0 + (a1 - a0) * j / m; var q = (cx + Math.cos(a) * rx, cy + Math.sin(a) * ry); if (pts.Count == 0 || j > 0) pts.Add(q); } i += 6;
                }
                all.Add(pts);
            }
            return all;
        }
        /// <summary>The first n points of a stroke as a line, in the current path.</summary>
        public static void path(List<(double x, double y)> p, int n) { ctx.beginPath(); for (int i = 0; i < n && i < p.Count; i++) if (i == 0) ctx.moveTo(p[0].x, p[0].y); else ctx.lineTo(p[i].x, p[i].y); }

        public static void glyph(string s, double x, double y, double fs, string fill, string edge, double w = 0.17) { ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.lineJoin = "round"; if (edge != null) { ctx.lineWidth = fs * w; ctx.strokeStyle = edge; ctx.strokeText(s, x, y + fs * 0.07); } ctx.fillStyle = fill; ctx.fillText(s, x, y + fs * 0.05); }
        /// <summary>A glossy block with a letter, s big around (0, 0).</summary>
        public static void block(string c, double s, string color = null) { string k = color ?? col(c); flat(0, s * 0.53, s * 0.46, s * 0.07, "rgba(43,35,64,.22)"); if (!Painted.plate(k, -s / 2, -s / 2, s, s, s * 0.2)) box(-s / 2, -s / 2, s, s, s * 0.2, k); glyph(c, 0, 0, s * 0.74, "#ffffff", Toon.deep(k, 0.4)); }
        public static void at(double x, double y, double z, double rot, Action paint) { if (z <= 0.01) return; ctx.save(); ctx.translate(x, y); if (rot != 0) ctx.rotate(rot); if (z != 1) ctx.scale(z, z); paint(); ctx.restore(); }

        // ---------- the four places of the choice ----------
        static double go(double u, double a, double b) => Ease.S((u - a) / (b - a));
        static readonly List<(double x, double y)>[] MODEL = strokes("A").ToArray();
        public static void live(string id, double u)
        {
            flat(0, 82, 104, 18, "rgba(40,70,30,.24)");
            switch (id)
            {
                case "trace":
                {   // a ladybird writes the letter A
                    double q = u % 5.4; ctx.save(); ctx.scale(1.12, 1.12); ctx.translate(-50, -62); ctx.lineCap = ctx.lineJoin = "round"; foreach (var s in MODEL) { path(s, s.Count); ctx.lineWidth = 27; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } foreach (var s in MODEL) { path(s, s.Count); ctx.lineWidth = 19; ctx.strokeStyle = "#d5e2f4"; ctx.stroke(); }
                    (double x, double y) tip = MODEL[0][0]; for (int i = 0; i < 3; i++) { double k = go(q, 0.3 + i * 1.2, 1.3 + i * 1.2); if (k <= 0) continue; int n = (int)Math.ceil(k * MODEL[i].Count); path(MODEL[i], n); ctx.lineWidth = 19; ctx.strokeStyle = "#ff5a4e"; ctx.stroke(); tip = MODEL[i][Math.max(0, Math.min(MODEL[i].Count, n) - 1)]; }
                    critter("🐞", tip.x, tip.y - 2 - (q > 3.9 ? Math.abs(Math.sin(q * 6)) * 12 : 0), 40, q > 3.9 ? 1 : 0); ctx.restore(); return;
                }
                case "find":
                {   // three friends show their letters one after another
                    for (int i = 0; i < 3; i++) { double q = (u + i * 1.1) % 3.3, hop = q < 0.8 ? Math.sin(q / 0.8 * Math.PI) * 26 : 0, x = (i - 1) * 74, y = i == 1 ? 6 : 16; critter(new[] { "🐭", "🐼", "🐸" }[i], x, y - hop, 92, hop > 2 ? 1 : 0); at(x, y + 44 - hop * 1.15, 1, hop * 0.003, () => block(new[] { "O", "M", "S" }[i], 46)); } return;
                }
                case "first":
                {   // the letter flies to its picture
                    double q = u % 4.4, k = go(q, 0.7, 1.7), joy = q > 1.7 && q < 3.6 ? 1 : 0; critter("🐻", -28, 8 - joy * Math.abs(Math.sin(q * 6)) * 14, 142, joy); double z = 1 - go(q, 4, 4.35); at(78 - 62 * k, 26 + 26 * k - Math.sin(k * Math.PI) * 60, z, Math.sin(q * 3) * 0.06, () => block("M", 58)); return;
                }
                default:
                {   // blocks jump into a row
                    double q = u % 5; string w = "MAMA"; for (int i = 0; i < 4; i++) { double k = go(q, 0.3 + i * 0.5, 0.9 + i * 0.5), z = 1 - go(q, 4.5, 4.9), wave = q > 2.6 ? Math.max(0, Math.sin((q - 2.6) * 7 - i * 0.8)) * 16 : 0, x = (i - 1.5) * 56; box(x - 25, 22, 50, 50, 12, "rgba(255,255,255,.75)"); if (k > 0) at(x, 46 - (1 - k) * 110 - wave, z, (1 - k) * 0.5, () => block(w.Substring(i, 1), 50, COLS[i])); } return;
                }
            }
        }
    }

    public abstract class LetterBase : ColorSite
    {
        protected static void scene(string id, double line, double y) => cachedLayer("scene", "letter" + id + Math.round(y), () => { if (!Painted.place(id, line, y)) CookArt.meadow(); });
        protected static void lamps(int have, int all, double y) { double q = Math.min(11, W * 0.024); for (int i = 0; i < all; i++) { double x = (wide ? area.cx : W / 2) + (i - (all - 1) / 2.0) * q * 3.2; flat(x, y, q * 1.25, q * 1.25, "#ffffff"); flat(x, y, q, q, i < have ? "#ffc21a" : "#d5dcea"); } }
        protected static string hurray => "Výborně! Hurá!";
        protected static string L(string cz, string sk) => LetterArt.L(cz, sk);
    }

    /// <summary>Lead the ladybird along the letter. When it is written, a picture that begins with it comes: M as in medvěd.</summary>
    public sealed class WriteSite : LetterBase
    {
        const int TURNS = 3; static readonly string[] EASY = { "L", "T", "H", "V", "Z", "A", "M" }; static readonly (string id, double line)[] PLACES = { ("meadow", 0.36), ("beach", 0.45), ("candy", 0.44), ("winter", 0.42) };
        readonly List<Word> plan = new List<Word>(); int turn, st, at, pid = -1; double S, ox, oy, doneT = -1, lx, ly, step; bool held; List<List<(double x, double y)>> ink;
        Word now => plan[Math.min(turn, plan.Count - 1)]; string c => now.first; string question => L("Napiš písmenko " + c + "!", "Napíš písmenko " + c + "!"); public override double show => 6;
        public override void start()
        {
            var ok = shuffle(LetterArt.WORDS.Where(w => LetterArt.writes(w.first)).ToList()); if (round == 0) ok = ok.OrderBy(w => EASY.Contains(w.first) ? 0 : 1).ToList();
            foreach (var w in ok) if (plan.Count < TURNS && plan.All(p => p.first != w.first)) plan.Add(w); load(); after(1.0, () => tell(question));
        }
        void load() { ink = LetterArt.strokes(c); st = at = 0; doneT = -1; held = false; idle = 0; }
        public override void layout() { row.layout(); double top = row.bottom + 34, h = H - top - 46 - SAFE_B; S = Math.min(Math.min(W * 0.62, 460) / 100, h / 150); ox = W / 2 - 50 * S; oy = top + (h - 120 * S) / 2; }
        double tol => Math.max(40, 17 * S);
        void follow(double x, double y)
        {
            if (doneT >= 0) return; var p = ink[st]; int best = at; for (int j = at + 1; j <= Math.min(p.Count - 1, at + 14); j++) if (Math.hypot(ox + p[j].x * S - x, oy + p[j].y * S - y) < tol) best = j; if (best == at) return;
            for (int j = at + 1; j <= best; j++) if (j % 7 == 0) tone(392 * Math.pow(2, new[] { 0, 2, 4, 7, 9, 12, 14, 16 }[(j / 7 + st * 2) % 8] / 12.0), 0.25, "pluck", 0.14); at = best; idle = 0; step += 1;
            if (at < p.Count - 1) return; var e = p[at]; burst(ox + e.x * S, oy + e.y * S, "#ffd12e", 14, 240); popSound(620 + st * 90); buzz(15); st++; at = 0; if (st < ink.Count) return;
            st = ink.Count - 1; at = ink[st].Count - 1; doneT = 0; held = false; chime(); burst(W / 2, oy + 60 * S, LetterArt.col(c), 30, 420); tell(L(c + " jako " + now.text + "!", c + " ako " + now.text + "!")); after(0.5, now.sound);
            after(3.4, () => { if (++turn >= TURNS) { turn = TURNS - 1; tell(hurray); win(); } else { load(); layout(); tell(question); } });
        }
        public override void down(double x, double y, int id) { if (won >= 0) return; if (row.hit(x, y)) { tell(question); return; } if (doneT >= 0) { burst(x, y, "#ffffff", 6, 160); return; } held = true; pid = id; lx = x; ly = y; follow(x, y); }
        public override void move(double x, double y, int id) { if (!held || id != pid) return; int k = (int)Math.max(1, Math.ceil(Math.hypot(x - lx, y - ly) / 10)); double a = lx, b = ly; lx = x; ly = y; for (int i = 1; i <= k && held; i++) follow(a + (x - a) * i / k, b + (y - b) * i / k); }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { base.update(dt); if (doneT >= 0) doneT += dt; }
        void letter(string ch, List<List<(double x, double y)>> s, int upto, int pt)
        {
            string k = LetterArt.col(ch), lt = shade(k, 0.35); ctx.lineCap = ctx.lineJoin = "round"; for (int pass = 0; pass < 3; pass++) for (int i = 0; i <= upto; i++) { int n = i < upto ? s[i].Count : pt + 1; if (n < 1) continue; LetterArt.path(s[i], n); ctx.lineWidth = new[] { 22.0, 17, 5 }[pass]; ctx.strokeStyle = new[] { Toon.deep(k, 0.3), k, lt }[pass]; ctx.stroke(); }
        }
        public override void draw()
        {
            var pl = PLACES[(round + turn) % 4]; scene(pl.id, pl.line, H * (wide ? 0.45 : 0.36)); if (won >= 0) { finale(); return; } row.draw(question, doneT >= 0, 0.62, d => LetterArt.glyph(c, 0, 0, d * 2, LetterArt.col(c), Toon.deep(LetterArt.col(c), 0.4), 0.12));
            // the board
            double m = 26 * S, bw = 100 * S + m * 2, bh = 120 * S + m * 1.5, bx = ox - m, by = oy - m * 0.75; box(bx, by + 8, bw, bh, 34, "rgba(43,35,64,.22)"); box(bx, by, bw, bh, 34, "#c98a4e"); box(bx + 8, by + 8, bw - 16, bh - 16, 27, "#fffaf0");
            for (int i = 1; i < 4; i++) line("rgba(90,140,210,.14)", 3, bx + 20, by + bh * i / 4, bx + bw - 20, by + bh * i / 4);
            ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); ctx.lineCap = ctx.lineJoin = "round"; double glad = doneT >= 0 ? 1 + Math.sin(Math.min(1, doneT * 1.6) * Math.PI) * 0.08 : 1; ctx.translate(50, 60); ctx.scale(glad, glad); ctx.translate(-50, -60);
            foreach (var s in ink) { LetterArt.path(s, s.Count); ctx.lineWidth = 24; ctx.strokeStyle = "#cfdcf0"; ctx.stroke(); } foreach (var s in ink) { LetterArt.path(s, s.Count); ctx.lineWidth = 18; ctx.strokeStyle = "#e8f0fb"; ctx.stroke(); }
            if (doneT < 0) { var s = ink[st]; LetterArt.path(s, s.Count); ctx.lineWidth = 2.6; ctx.setLineDash(new[] { 6.0, 6.5 }); ctx.strokeStyle = "#8fb0dd"; ctx.stroke(); ctx.setLineDash(new double[0]); }
            letter(c, ink, st, doneT >= 0 ? at : at > 0 ? at : -1); ctx.restore();
            if (doneT < 0)
            {   // the ladybird waits at the start and walks with the finger; a star marks the end
                var s = ink[st]; var p = s[at]; var f = s[Math.min(s.Count - 1, at + 4)]; var end = s[s.Count - 1]; double q = 13 * S, z = 1 + Math.sin(t * 4) * 0.1; if (!Painted.fit("p_star", ox + end.x * S, oy + end.y * S, q * z)) { starPath(ox + end.x * S, oy + end.y * S, q * 0.5 * z); ctx.fillStyle = "#ffc21a"; ctx.fill(); }
                double px = ox + p.x * S, py = oy + p.y * S; if (!held) { double r = q * (1.15 + 0.12 * Math.sin(t * 5)); flat(px, py, r, r, "rgba(255,210,60,.45)"); } LetterArt.at(px, py - (held ? 0 : Math.abs(Math.sin(t * 3)) * q * 0.2), 1, held ? Math.sin(step * 0.8) * 0.12 : 0, () => critter("🐞", 0, 0, q * 2.1, held ? 1 : 0));
                if (!held) { double a = Math.atan2(f.y - p.y, f.x - p.x), d = q * 1.5 + Math.sin(t * 5) * q * 0.15; ctx.save(); ctx.translate(px + Math.cos(a) * d, py + Math.sin(a) * d); ctx.rotate(a); poly("#ff8a2a", 0, -q * 0.22, -q * 0.36, q * 0.42, 0, -q * 0.22, q * 0.36); ctx.restore(); }
                if (idle > 3.5 && !held) { int j = Math.min(s.Count - 1, at + (int)(idle % 1.8 / 1.8 * 26)); BuildArt.hand(ox + s[j].x * S, oy + s[j].y * S); }
            }
            else { double k = easeBack(Math.min(1, doneT * 1.8)), z = Math.min(bw, bh) * 0.62, x = Math.min(W - z * 0.42, bx + bw - z * 0.12), y = by + bh - z * 0.34; flat(x, y + z * 0.5, z * 0.34 * k, z * 0.05, "rgba(43,35,64,.2)"); LetterArt.at(x, y - Math.abs(Math.sin(doneT * 5)) * z * 0.08, k, 0, () => now.draw(0, 0, z, 1)); }
            lamps(turn + (doneT >= 0 ? 1 : 0), TURNS, H - 20 - SAFE_B);
        }
        void finale()
        {
            row.draw(hurray, true, 0.62, d => Painted.fit("p_star", 0, 0, d * 2.1)); double top = row.bottom, z = wide ? Math.min(W / 4.2, (H - top) * 0.52) : Math.min(W * 0.36, (H - top) / 4.4);
            for (int i = 0; i < plan.Count; i++) { double g = easeBack(Math.max(0, Math.min(1, won * 2.2 - i * 0.25))), x = wide ? W * (0.2 + 0.3 * i) : W / 2, y = wide ? top + (H - top) * 0.55 : top + (H - top) * (0.2 + 0.29 * i), hop = Math.abs(Math.sin(t * 5 + i)) * z * 0.1; var w = plan[i]; if (g <= 0) continue; flat(x, y + z * 0.52, z * 0.85, z * 0.07, "rgba(30,50,40,.24)"); LetterArt.at(x - z * 0.46, y - hop * 0.6, g, 0, () => LetterArt.block(w.first, z * 0.78)); LetterArt.at(x + z * 0.44, y - hop, g, 0, () => w.draw(0, 0, z * 0.98, 1)); }
        }
        /// <summary>Screenshots: "+M" half written, "!" done, "w" the end.</summary>
        public override void debug(string a) { string l = a.Trim('+', '!', 'w'); var f = LetterArt.WORDS.FirstOrDefault(w => w.first == l); if (f != null) { plan[0] = f; load(); layout(); } if (a.Contains("+")) { st = Math.min(1, ink.Count - 1); at = ink[st].Count / 2; held = true; } if (a.Contains("!")) { st = ink.Count - 1; at = ink[st].Count - 1; doneT = 1; } if (a.Contains("w")) won = 1; }
    }

    /// <summary>"Kde je M?" – friends hold blocks with letters; a wrong tap says which letter it is.</summary>
    public sealed class LetterSite : LetterBase
    {
        sealed class Who { public string e, c; public double x, y, hop, shake, @in, seed; }
        const int TURNS = 5; const string ABC = "ABCDEFHIJKLMNOPRSTUVZ"; static readonly string[] ALIKE = { "OCDU", "MNH", "EFLT", "VAZ", "BPR", "IJL" }, WHO = { "🐭", "🐰", "🐱", "🐶", "🐼", "🐵", "🐷", "🦊", "🐻", "🐸", "🐯", "🐨", "🐧", "🐥" };
        static readonly (string id, double line)[] PLACES = { ("meadow", 0.36), ("forest", 0.42), ("beach", 0.45), ("zoo", 0.41), ("town", 0.42) };
        readonly List<Who> all = new List<Who>(); readonly List<string> found = new List<string>(); string want = "", bag = ""; int turn; double s, doneT = -1; Who hit; string question => L("Kde je písmenko " + want + "?", "Kde je písmenko " + want + "?");
        public override void start() { next(); after(1.0, () => tell(question)); }
        void next()
        {
            if (bag.Length == 0) bag = string.Join("", shuffle(ABC.Select(c => c.ToString()).ToList())); want = bag.Substring(0, 1); bag = bag.Substring(1); int n = turn < 2 && round == 0 ? 2 : turn < 4 && round < 2 ? 3 : 4; bool hard = round > 1; var cs = new List<string> { want };
            foreach (var c in shuffle(ABC.Select(c => c.ToString()).ToList())) if (cs.Count < n && !cs.Contains(c) && (hard || !ALIKE.Any(a => a.Contains(c) && a.Contains(want)))) cs.Add(c);
            var es = shuffle(WHO.Where(Painted.can).DefaultIfEmpty("🐻").ToList()); all.Clear(); int i = 0; foreach (var c in shuffle(cs)) all.Add(new Who { c = c, e = es[i++ % es.Count], seed = rand(0, 6) }); doneT = -1; hit = null; idle = 0; layout();
        }
        public override void layout()
        {
            row.layout(); double top = row.bottom + 10, bottom = H - SAFE_B - Math.max(76, H * 0.12), h = bottom - top; int n = all.Count, cols = W > H ? n : n < 3 ? 1 : 2; if (n == 3 && W <= H) cols = 2; int rows = (n + cols - 1) / cols; s = Math.min(Math.min(W / cols * 0.84, 330), h / rows * 0.78);
            for (int i = 0; i < n; i++) { int r = i / cols, m = r == rows - 1 ? n - r * cols : cols; all[i].x = W / 2 + (i % cols - (m - 1) / 2.0) * Math.min(W / cols, s * 1.35); all[i].y = top + h * (r + 0.5) / rows - s * 0.06; }
        }
        public override void update(double dt) { base.update(dt); if (doneT >= 0) doneT += dt; foreach (var a in all) { a.@in = Math.min(1, a.@in + dt * 1.6); a.hop = Math.max(0, a.hop - dt * 1.5); a.shake = Math.max(0, a.shake - dt * 2); } if (idle > 9 && doneT < 0 && won < 0) { idle = 2; tell(question); } }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || doneT >= 0) return; if (row.hit(x, y)) { tell(question); return; } var a = all.Where(q => Math.abs(x - q.x) < s * 0.55 && Math.abs(y - q.y - s * 0.08) < s * 0.62).OrderBy(q => Math.hypot(x - q.x, y - q.y)).FirstOrDefault(); if (a == null) return; idle = 0; buzz(12);
            if (a.c != want) { a.shake = 1; softNo(); tell(L("To je " + a.c + ".", "To je " + a.c + ".")); return; }
            hit = a; a.hop = 1; doneT = 0; chime(); burst(a.x, a.y, "#ffc21a", 24, 340); tell(L("Ano, " + want + "!", "Áno, " + want + "!")); var d = ANIMALS.FirstOrDefault(q => q.e == a.e); if (d != null) after(0.35, () => animalSound(d));
            after(2.3, () => { found.Add(want); if (++turn >= TURNS) { turn = TURNS - 1; tell(hurray); win(); } else { next(); tell(question); } });
        }
        (double x, double y, double z) slot(int i) { double z = Math.min(Math.min(W * 0.13, H * 0.09), 62); return (W / 2 + (i - (TURNS - 1) / 2.0) * z * 1.25, H - SAFE_B - z * 0.72, z); }
        public override void draw()
        {
            var p = PLACES[(round + turn) % PLACES.Length]; scene(p.id, p.line, H * (wide ? 0.45 : 0.32)); row.draw(question, doneT >= 0 || won >= 0, 0.62, d => LetterArt.glyph(want, 0, 0, d * 2, LetterArt.col(want), Toon.deep(LetterArt.col(want), 0.4), 0.12)); if (won >= 0) { finale(); return; }
            foreach (var a in all)
            {
                double g = Ease.S(a.@in), hop = Math.abs(Math.sin(a.hop * Math.PI * 2)) * s * 0.2, x = a.x + Math.sin(t * 36) * a.shake * 7, y = a.y + (1 - g) * H * 0.6; bool me = a == hit; ctx.save(); if (doneT > 0 && !me) ctx.globalAlpha = 0.45; flat(x, y + s * 0.5, s * 0.36, s * 0.055, "rgba(30,50,30,.25)"); critter(a.e, x, y - hop, s, me ? 1 : 0.15 + 0.15 * Math.sin(t * 2 + a.seed));
                double z = s * 0.46, k = me ? Ease.S((doneT - 0.9) / 0.9) : 0; var q = slot(turn); if (k > 0) { double bx = x + (q.x - x) * k, by = y + s * 0.34 + (q.y - y - s * 0.34) * k - Math.sin(k * Math.PI) * s * 0.4; LetterArt.at(bx, by, 1 + (q.z / z - 1) * k, k * TAU, () => LetterArt.block(a.c, z)); } else LetterArt.at(x, y + s * 0.34 - hop * 1.2, me ? 1 + Math.sin(Math.min(1, doneT * 2) * Math.PI) * 0.2 : 1, Math.sin(t * 2 + a.seed) * 0.04, () => LetterArt.block(a.c, z)); ctx.restore();
            }
            for (int i = 0; i < TURNS; i++) { var q = slot(i); box(q.x - q.z / 2, q.y - q.z / 2, q.z, q.z, q.z * 0.22, "rgba(255,255,255,.72)"); if (i < found.Count) LetterArt.at(q.x, q.y, 1, 0, () => LetterArt.block(found[i], q.z)); }
            if (idle > 5 && doneT < 0) { var a = all.First(q => q.c == want); Bus.tapHand(a.x, a.y + s * 0.34); }
        }
        const double TAU = Math.PI * 2;
        void finale() { double z = Math.min(W / 5.6, H * 0.2); for (int i = 0; i < found.Count; i++) { double g = easeBack(Math.max(0, Math.min(1, won * 2.4 - i * 0.15))), x = W / 2 + (i - (found.Count - 1) / 2.0) * z * 1.08, y = H * 0.36 - Math.max(0, Math.sin(t * 5 - i * 0.7)) * z * 0.4; LetterArt.at(x, y, g, Math.sin(t * 3 + i) * 0.08, () => LetterArt.block(found[i], z)); } double m = Math.min(W * 0.44, H * 0.4); for (int i = 0; i < 2; i++) { double x = W / 2 + (i - 0.5) * m * 1.1, y = H * 0.7; flat(x, y + m * 0.5, m * 0.36, m * 0.055, "rgba(30,50,30,.25)"); critter(all[i % all.Count].e, x, y - Math.abs(Math.sin(t * 5 + i)) * m * 0.12, m, 1); } }
        public override void debug(string a) { if (a.Contains("4")) { round = 2; next(); } foreach (var q in all) q.@in = 1; if (a.Contains("+")) { found.Add("B"); found.Add("S"); turn = 2; } if (a.Contains("!")) { hit = all.First(q => q.c == want); hit.hop = 0.8; doneT = 0.4; } if (a.Contains("w")) { found.Clear(); found.AddRange(new[] { "B", "S", "M", "A", "K" }); won = 1; } }
    }

    /// <summary>"Čím začíná medvěd?" – put the first letter to its word; every other turn the other way round: which picture begins with M?</summary>
    public sealed class FirstSite : LetterBase
    {
        const int TURNS = 5; static readonly (string id, double line)[] PLACES = { ("forest", 0.42), ("room", 0.566), ("garden", 0.3), ("zoo", 0.41) };
        readonly List<Word> bag = new List<Word>(); Word it; List<string> cs = new List<string>(); List<Word> pics = new List<Word>(); int turn, held = -1, pid = -1, bad = -1; double doneT = -1, shake, hx, hy, moved, gx, gy, enter, fx, fy; bool rev;
        string question => rev ? L("Co začíná na " + it.first + "?", "Čo sa začína na " + it.first + "?") : L("Čím začíná " + it.text + "?", "Na čo sa začína " + it.text + "?");
        public override void start() { next(); after(1.0, () => tell(question)); }
        void next()
        {
            if (bag.Count == 0) bag.AddRange(shuffle(LetterArt.WORDS.ToList())); it = bag[0]; bag.RemoveAt(0); rev = turn % 2 == 1; doneT = -1; held = bad = -1; idle = 0; enter = 0;
            var other = new List<Word>(); foreach (var w in shuffle(LetterArt.WORDS.ToList())) if (other.Count < 2 && w.first != it.first && other.All(o => o.first != w.first)) other.Add(w); pics = shuffle(other.Append(it).ToList()); cs = shuffle(pics.Select(w => w.first).ToList()); layout();
        }
        public override void layout() { row.layout(); row.cut = wide && !rev ? 2 * (W - Build.tray.x) + 24 : 0; }
        // the word on its card: the first letter is an empty place at first
        (double x, double y, double z, double fs, double rest) card()
        {
            double cx = wide ? area.cx : W / 2, z = Math.min(area.w * 0.17, area.h * 0.17), fs = z * 0.92; ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\""; double rest = ctx.measureText(it.caps.Substring(1)).width, all = z + rest + z * 0.12, fit = Math.min(1, area.w * 0.86 / all); z *= fit; fs *= fit; rest *= fit; all *= fit; return (cx - all / 2, area.y + area.h - z * 0.85, z, fs, rest);
        }
        (double x, double y, double s) pic(int i) { double top = row.bottom + 14, h = H - top - 50 - SAFE_B; double q = W > H ? Math.min(W / 3 * 0.86, h * 0.8) : Math.min(W * 0.56, h / 3 * 0.92); return W > H ? (W * (i + 0.5) / 3, top + h * 0.52, q) : (W / 2 + (i - 1) * W * 0.16, top + h * (i + 0.5) / 3, q); }
        void good() { doneT = 0; idle = 0; buzz(25); chime(); tell(L(it.first + " jako " + it.text + "!", it.first + " ako " + it.text + "!")); after(0.5, it.sound); after(3.0, () => { if (++turn >= TURNS) { turn = TURNS - 1; tell(hurray); win(); } else { next(); tell(question); } }); }
        void wrong(int i, string w) { bad = i; shake = 1; idle = 0; softNo(); tell(w); }
        public override void update(double dt) { base.update(dt); shake = Math.max(0, shake - dt * 2); enter = Math.min(1, enter + dt * 1.8); if (doneT >= 0) doneT += dt; if (held < 0 && doneT < 0 && idle > 9 && won < 0) { idle = 2; tell(question); } }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || doneT >= 0 || held >= 0) return; if (row.hit(x, y)) { tell(question); return; }
            if (rev) { for (int i = 0; i < 3; i++) { var p = pic(i); if (Math.hypot(x - p.x, y - p.y) > p.s * 0.52) continue; if (pics[i] == it) { burst(p.x, p.y, "#ffc21a", 24, 340); good(); } else wrong(i, L(pics[i].first + " jako " + pics[i].text + ".", pics[i].first + " ako " + pics[i].text + ".")); return; } return; }
            for (int i = 0; i < 3; i++) { var p = place(i, 3); if (Math.abs(x - p.x) > p.s * 0.55 || Math.abs(y - p.y) > p.s * 0.55) continue; held = i; pid = id; hx = p.x; hy = p.y; gx = p.x - x; gy = p.y - y; moved = 0; idle = 0; popSound(520); return; }
        }
        public override void move(double x, double y, int id) { if (held < 0 || id != pid) return; moved += Math.hypot(x + gx - hx, y + gy - hy); hx = x + gx; hy = y + gy; }
        public override void up(int id)
        {
            if (held < 0 || id != pid) return; int i = held; held = -1; var c = card(); bool there = hy < Build.tray.y - 10 && !wide || wide && hx < Build.tray.x - 10; if (moved > 14 && !there) return; if (cs[i] != it.first) { wrong(i, L("To je " + cs[i] + ".", "To je " + cs[i] + ".")); return; } fx = hx; fy = hy; burst(c.x + c.z / 2, c.y, "#ffc21a", 22, 320); good();
        }
        public override void draw()
        {
            var pl = PLACES[(round + turn / 2) % 4]; scene(pl.id, pl.line, H * (pl.id == "room" ? 0.56 : wide ? 0.44 : 0.34)); if (won >= 0) { row.draw(hurray, true, 0.62, d => Painted.fit("p_star", 0, 0, d * 2.1)); finale(); return; }
            row.draw(question, doneT >= 0, 0.62, d => { if (rev) LetterArt.glyph(it.first, 0, 0, d * 2, LetterArt.col(it.first), Toon.deep(LetterArt.col(it.first), 0.4), 0.12); else it.draw(0, 0, d * 2.2); }); double g = easeBack(enter);
            if (rev)
            {
                for (int i = 0; i < 3; i++) { var p = pic(i); bool me = pics[i] == it; double hop = me && doneT >= 0 ? Math.abs(Math.sin(doneT * 6)) * p.s * 0.1 : 0, x = p.x + (i == bad ? Math.sin(t * 36) * shake * 8 : 0); ctx.save(); if (doneT >= 0 && !me) ctx.globalAlpha = 0.45; flat(x, p.y, p.s * 0.5 * g, p.s * 0.5 * g, "rgba(255,255,255,.55)"); int n = i; LetterArt.at(x, p.y - hop, g, 0, () => pics[n].draw(0, 0, p.s * 0.86, me && doneT >= 0 ? 1 : 0)); if (doneT >= 0 && me || i == bad && shake > 0) LetterArt.at(x + p.s * 0.36, p.y + p.s * 0.32 - hop, me ? easeBack(Math.min(1, doneT * 3)) : 1, -0.08, () => LetterArt.block(pics[n].first, p.s * 0.32)); ctx.restore(); }
                if (idle > 5 && doneT < 0) { var p = pic(pics.IndexOf(it)); Bus.tapHand(p.x, p.y); } lamps(turn + (doneT >= 0 ? 1 : 0), TURNS, H - 20 - SAFE_B); return;
            }
            var c = card(); double top = row.bottom + 8, bottom = c.y - c.z * 0.68 - 32, z0 = Math.min(area.w * 0.86, bottom - top), cx = wide ? area.cx : W / 2, cy = (top + bottom) / 2, joy = doneT >= 0 ? Math.abs(Math.sin(doneT * 6)) * z0 * 0.07 : 0; flat(cx, cy + z0 * 0.47, z0 * 0.34, z0 * 0.045, "rgba(30,50,30,.24)"); LetterArt.at(cx, cy - joy, g, 0, () => it.draw(0, 0, z0 * 0.94, doneT >= 0 ? 1 : 0));
            double w = c.z + c.rest + c.z * 0.12; box(c.x - c.z * 0.3, c.y - c.z * 0.68 + 6, w + c.z * 0.6, c.z * 1.36, c.z * 0.34, "rgba(43,35,64,.2)"); box(c.x - c.z * 0.3, c.y - c.z * 0.68, w + c.z * 0.6, c.z * 1.36, c.z * 0.34, "#fffdf7"); ctx.font = $"800 {Math.round(c.fs)}px \"Baloo 2\""; ctx.textAlign = "left"; ctx.textBaseline = "middle"; ctx.fillStyle = "#4a4160"; ctx.fillText(it.caps.Substring(1), c.x + c.z * 1.12, c.y + c.fs * 0.06);
            box(c.x, c.y - c.z / 2, c.z, c.z, c.z * 0.22, "#dfe7f4"); if (doneT < 0) LetterArt.glyph("?", c.x + c.z / 2, c.y, c.z * 0.62, "#ffffff", "#b9c7df", 0.12); if (doneT < 0) lamps(turn, TURNS, bottom + 17);
            shelf(); for (int i = 0; i < 3; i++)
            {
                var p = place(i, 3); double z = p.s * 0.74; if (i == held) continue; if (doneT >= 0 && cs[i] == it.first) { double k = Ease.S(doneT * 2.6); LetterArt.at(fx + (c.x + c.z / 2 - fx) * k, fy + (c.y - fy) * k, 1 + (c.z / z - 1) * k, 0, () => LetterArt.block(it.first, z)); continue; }
                ctx.save(); if (doneT >= 0) ctx.globalAlpha = 0.45; LetterArt.at(p.x + (i == bad ? Math.sin(t * 36) * shake * 8 : 0), p.y, 1, 0, () => LetterArt.block(cs[i], z)); ctx.restore();
            }
            if (held >= 0) LetterArt.at(hx, hy, 1.15, 0, () => LetterArt.block(cs[held], place(0, 3).s * 0.74));
            if (idle > 4.5 && held < 0 && doneT < 0) { var p = place(cs.IndexOf(it.first), 3); double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(p.x + (c.x + c.z / 2 - p.x) * k, p.y + (c.y - p.y) * k); }
        }
        void finale() { double m = wide ? Math.min(W / 3.4, H * 0.5) : W * 0.48; for (int i = 0; i < 3; i++) { double g = easeBack(Math.max(0, Math.min(1, won * 2.2 - i * 0.2))), x = wide ? W / 2 + (i - 1) * m * 1.05 : W / 2 + (i == 0 ? 0 : i == 1 ? -0.5 : 0.5) * m, y = wide ? H * 0.6 : H * (i == 0 ? 0.38 : 0.66), hop = Math.abs(Math.sin(t * 5 + i)) * m * 0.1; var w = pics[i]; flat(x, y + m * 0.5, m * 0.34, m * 0.05, "rgba(30,50,30,.24)"); LetterArt.at(x, y - hop, g, 0, () => w.draw(0, 0, m * 0.92, 1)); LetterArt.at(x + m * 0.32, y + m * 0.34 - hop, g, -0.08, () => LetterArt.block(w.first, m * 0.3)); } }
        /// <summary>Screenshots: "M" that word, "r" the other way round, "!" right, "w" the end.</summary>
        public override void debug(string a) { var f = LetterArt.WORDS.FirstOrDefault(w => a.Contains(w.first)); if (a.Contains("r")) turn = 1; if (f != null) bag.Insert(0, f); next(); enter = 1; if (a.Contains("!")) { doneT = 0.9; var p = place(cs.IndexOf(it.first), 3); fx = p.x; fy = p.y; } if (a.Contains("w")) won = 1; }
    }

    /// <summary>The child's own name from blocks. A parent writes the name once; it stays only in this device.</summary>
    public sealed class NameSite : LetterBase
    {
        const string PREF = "bublinky-name", KEYS = "AÁÄBCČDĎEÉĚFGHIÍJKLĹĽMNŇOÓÔPQRŔŘSŠTŤUÚŮVWXYÝZŽ"; const int MOST = 10, TURNS = 2;
        sealed class Tile { public string c; public int home, slot = -1; public double x, y, s = 1, shake; public bool held; }
        string name = "", typed = ""; bool typing; int turn, pid = -1; readonly List<Tile> tiles = new List<Tile>(); Tile held; double doneT = -1, gx, gy, moved, peekT, keyJump; int keyHit = -1; string[] friends = { "🐰", "🐻" };
        string question => typing ? L("Jak se jmenuješ?", "Ako sa voláš?") : L("Slož svoje jméno!", "Zlož svoje meno!"); string nice => name.Length == 0 ? "" : name.Substring(0, 1) + name.Substring(1).ToLower(LetterArt.CI); public override double show => 7;
        public override void start() { name = PlayerPrefs.GetString(PREF, ""); friends = shuffle(new[] { "🐰", "🐻", "🐶", "🐱", "🐼", "🐵", "🦊", "🐘" }.ToList()).Take(2).ToArray(); if (name.Length < 2) ask(); else deal(); after(1.0, () => tell(question)); }
        void ask() { typing = true; typed = name; tiles.Clear(); held = null; }
        void deal()
        {
            tiles.Clear(); held = null; doneT = -1; idle = 0; peekT = turn == 0 ? 1e9 : 2.6; var order = shuffle(Enumerable.Range(0, name.Length).ToList()); if (name.Length > 1 && order.Select(i => name[i]).SequenceEqual(name)) order.Reverse();
            for (int i = 0; i < order.Count; i++) tiles.Add(new Tile { c = name.Substring(order[i], 1), home = i }); layout(); foreach (var q in tiles) { var h = home(q); q.x = h.x; q.y = h.y; }
        }
        public override void layout() { row.layout(); row.cut = wide && !typing ? 2 * (W - Build.tray.x) + 24 : 0; }
        (double x, double y, double z) home(Tile q) { var r = Build.tray; int n = Math.max(1, name.Length), cols = wide ? (n > 4 ? 2 : 1) : n > 5 ? (n + 1) / 2 : n, rows = (n + cols - 1) / cols; double cw = r.w / cols, ch = r.h / rows; return (r.x + cw * (q.home % cols + 0.5), r.y + ch * (q.home / cols + 0.5), Math.min(Math.min(cw, ch) * 0.82, 110)); }
        (double x, double y, double z) slot(int i) { int n = name.Length; double z = Math.min(Math.min(area.w * 0.94 / n / 1.1, area.h * (wide ? 0.26 : 0.3)), 130); return ((wide ? area.cx : W / 2) + (i - (n - 1) / 2.0) * z * 1.1, row.bottom + (area.y + area.h - row.bottom) * (wide ? 0.2 : 0.3), z); }
        int nextSlot => Enumerable.Range(0, name.Length).FirstOrDefault(i => tiles.All(q => q.slot != i)); bool full => tiles.All(q => q.slot >= 0);
        Rc pencil { get { double q = Math.max(44, Math.min(58, Math.min(W, H) * 0.12)); return new Rc(area.x + 8, area.y + area.h - q - 6, q, q); } }
        void put(Tile q, int i)
        {
            q.slot = i; q.held = false; idle = 0; buzz(15); mallet(392 * Math.pow(2, new[] { 0, 2, 4, 5, 7, 9, 11, 12, 14, 16 }[i % 10] / 12.0)); var p = slot(i); burst(p.x, p.y, LetterArt.col(q.c), 12, 220); tell(q.c + "!"); if (!full) return;
            doneT = 0; after(0.7, () => { chime(); tell(L("Ahoj, " + nice + "!", "Ahoj, " + nice + "!")); burst(W / 2, p.y, "#ffc21a", 30, 420); }); after(4.0, () => { if (++turn >= TURNS) { turn = TURNS - 1; win(); } else { deal(); tell(L("A ještě jednou!", "A ešte raz!")); } });
        }
        void refuse(Tile q) { q.shake = 1; q.held = false; idle = 0; softNo(); }
        // ---------- the keyboard for the parents ----------
        Rc key(int i) { int cols = W > H ? 12 : 7, n = KEYS.Length + 2, rows = (n + cols - 1) / cols; double top = row.bottom + 14 + Math.min(80, H * 0.13), h = H - top - 14 - SAFE_B, w = Math.min(W - 20, 900), cw = w / cols, ch = Math.min(h / rows, cw * 1.05); return new Rc(W / 2 - w / 2 + i % cols * cw, top + i / cols * ch, cw, ch); }
        void type(int i)
        {
            keyHit = i; keyJump = 1; popSound(500 + i * 9); if (i < KEYS.Length) { if (typed.Length < MOST) typed += KEYS[i]; else softNo(); return; } if (i == KEYS.Length) { if (typed.Length > 0) typed = typed.Substring(0, typed.Length - 1); return; }
            if (typed.Length < 2) { softNo(); return; } name = typed; PlayerPrefs.SetString(PREF, name); PlayerPrefs.Save(); typing = false; turn = 0; deal(); chime(); tell(question);
        }
        public override void update(double dt)
        {
            base.update(dt); peekT -= dt; keyJump = Math.max(0, keyJump - dt * 4); if (doneT >= 0) doneT += dt;
            foreach (var q in tiles) { q.shake = Math.max(0, q.shake - dt * 2); if (q.held) continue; var p = q.slot >= 0 ? slot(q.slot) : home(q); double e = Math.min(1, dt * 11), hz = home(q).z; q.x += (p.x - q.x) * e; q.y += (p.y - q.y) * e; q.s += (p.z / hz - q.s) * e; }
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0) return; if (typing) { for (int i = 0; i < KEYS.Length + 2; i++) if (key(i).has(x, y)) { type(i); return; } return; } if (row.hit(x, y)) { tell(question); return; } if (pencil.has(x, y) && doneT < 0) { ask(); layout(); popSound(600); tell(question); return; } if (held != null || doneT >= 0) return;
            var q = tiles.Where(k => k.slot < 0 && Math.hypot(x - k.x, y - k.y) < home(k).z * 0.62).OrderBy(k => Math.hypot(x - k.x, y - k.y)).FirstOrDefault(); if (q == null) return; held = q; q.held = true; pid = id; gx = q.x - x; gy = q.y - y; moved = 0; idle = 0; popSound(520);
        }
        public override void move(double x, double y, int id) { if (held == null || id != pid) return; moved += Math.hypot(x + gx - held.x, y + gy - held.y); held.x = x + gx; held.y = y + gy; }
        public override void up(int id)
        {
            if (held == null || id != pid) return; var q = held; held = null; if (moved < 14) { int i = nextSlot; if (name.Substring(i, 1) == q.c) put(q, i); else { refuse(q); tell(L("To je " + q.c + ".", "To je " + q.c + ".")); } return; }
            for (int i = 0; i < name.Length; i++) { var p = slot(i); if (tiles.Any(k => k.slot == i) || Math.hypot(q.x - p.x, q.y - p.y) > p.z * 0.75) continue; if (name.Substring(i, 1) == q.c) put(q, i); else refuse(q); return; } q.held = false;
        }
        static readonly string[] COLS = { "#ff5a4e", "#ff8a2a", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff", "#ff6fa8" };
        public override void draw()
        {
            scene("room", 0.566, H * 0.56); if (typing) { board(); return; } double glad = doneT >= 0.7 || won >= 0 ? 1 : 0; row.draw(question, doneT >= 0 || won >= 0, 0.62, d => Painted.fit("p_star", 0, 0, d * 2.1));
            // two friends listen on the carpet
            double m = Math.min(area.w * 0.4, area.h * (wide ? 0.5 : 0.42)), fy = area.y + area.h - m * 0.56; for (int i = 0; i < 2; i++) { double x = (wide ? area.cx : W / 2) + (i - 0.5) * m * 1.15; flat(x, fy + m * 0.5, m * 0.36, m * 0.05, "rgba(43,35,64,.2)"); critter(friends[i], x, fy - Math.abs(Math.sin(t * 5 + i)) * m * 0.12 * glad, m, glad); }
            for (int i = 0; i < name.Length; i++) { var p = slot(i); bool on = tiles.Any(q => q.slot == i); box(p.x - p.z / 2, p.y - p.z / 2 + 4, p.z, p.z, p.z * 0.22, "rgba(43,35,64,.16)"); box(p.x - p.z / 2, p.y - p.z / 2, p.z, p.z, p.z * 0.22, "#fffdf7"); if (!on && (peekT > 0 || i == nextSlot && idle > 3)) LetterArt.glyph(name.Substring(i, 1), p.x, p.y, p.z * 0.72, "#cbd6e8", null); }
            if (won < 0) shelf(); foreach (var q in tiles.OrderBy(k => k.held ? 1 : 0)) { double z = home(q).z * (q.held ? 1.12 : q.s), wave = glad * Math.max(0, Math.sin(t * 6 - q.slot * 0.7)) * z * 0.35; LetterArt.at(q.x + Math.sin(t * 36) * q.shake * 7, q.y - wave, 1, glad * Math.sin(t * 4 + q.slot) * 0.06, () => LetterArt.block(q.c, z, COLS[Math.max(0, name.IndexOf(q.c)) % 7])); }
            if (won >= 0 || doneT >= 0) return; var b = pencil; flat(b.cx, b.cy + 3, b.w / 2, b.w / 2, "rgba(43,35,64,.2)"); flat(b.cx, b.cy, b.w / 2, b.w / 2, "#ffffff"); ctx.save(); ctx.translate(b.cx, b.cy); ctx.rotate(0.75); ctx.scale(b.w / 60, b.w / 60); box(-5, -20, 10, 7, 3, "#ff7ea6"); box(-5, -13, 10, 22, 0, "#ffc21a"); poly("#f3d3a4", 0, -5, 9, 5, 9, 0, 19); poly("#4a4160", 0, -2, 15, 2, 15, 0, 19); ctx.restore();
            if (idle > 4.5 && held == null) { var q = tiles.FirstOrDefault(k => k.slot < 0 && k.c == name.Substring(nextSlot, 1)); if (q != null) { var p = slot(nextSlot); double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(q.x + (p.x - q.x) * k, q.y + (p.y - q.y) * k); } }
        }
        void board()
        {
            row.draw(question, false, 0.62, d => Painted.fit("p_star", 0, 0, d * 2.1)); var k0 = key(0); double z = Math.min(Math.min(70, (k0.y - row.bottom) * 0.8), (W - 40) / MOST / 1.06), y = (row.bottom + k0.y) / 2; int n = Math.max(1, Math.min(MOST, typed.Length + 1)); double bw = Math.max(z * 4, n * z * 1.06 + 16); box(W / 2 - bw / 2, y - z * 0.6, bw, z * 1.2, z * 0.3, "#fffdf7");
            for (int i = 0; i < typed.Length; i++) { int m = i; LetterArt.at(W / 2 + (i - (n - 1) / 2.0) * z * 1.06, y, 1, 0, () => LetterArt.block(typed.Substring(m, 1), z * 0.96, COLS[m % 7])); } if (typed.Length < MOST && t % 1 < 0.6) box(W / 2 + (typed.Length - (n - 1) / 2.0) * z * 1.06 - 2, y - z * 0.34, 4, z * 0.68, 2, "#8fa3c4");
            for (int i = 0; i < KEYS.Length + 2; i++)
            {
                var r = key(i); bool del = i == KEYS.Length, ok = i > KEYS.Length; string c = del ? "#ff8a2a" : ok ? (typed.Length < 2 ? "#b8c4d6" : "#3cc46e") : "#ffffff"; double p = i == keyHit ? keyJump * 3 : 0, g = 3, w = r.w - g * 2, h = r.h - g * 2 - 4; box(r.x + g, r.y + g + 4, w, h, w * 0.22, del || ok ? Toon.deep(c, 0.3) : "#b9c7df"); box(r.x + g, r.y + g + p, w, h, w * 0.22, c); double cx = r.cx, cy = r.y + g + p + h / 2, q = Math.min(w, h);
                if (del) { line("#ffffff", q * 0.12, cx + q * 0.24, cy, cx - q * 0.2, cy); line("#ffffff", q * 0.12, cx - q * 0.02, cy - q * 0.2, cx - q * 0.22, cy, cx - q * 0.02, cy + q * 0.2); } else if (ok) line("#ffffff", q * 0.14, cx - q * 0.24, cy, cx - q * 0.06, cy + q * 0.2, cx + q * 0.28, cy - q * 0.2); else LetterArt.glyph(KEYS.Substring(i, 1), cx, cy, q * 0.66, "#4a4160", null);
            }
        }
        /// <summary>Screenshots: "k" the keyboard, "+" half done, "w" the end; the name of the test is not stored.</summary>
        public override void debug(string a) { typing = false; name = a.Contains("L") ? "ALEXANDRA" : "EMKA"; deal(); if (a.Contains("k")) { ask(); typed = "EMKA"; } if (a.Contains("+") || a.Contains("w")) for (int i = 0; i < (a.Contains("w") ? name.Length : 2); i++) { var q = tiles.First(k => k.slot < 0 && k.c == name.Substring(i, 1)); q.slot = i; } if (a.Contains("w")) { doneT = 1; won = 1; } }
    }
}
