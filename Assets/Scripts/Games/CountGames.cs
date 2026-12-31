using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Počítání: four games with numbers – count the things, feed the right number, find a number, build a tower.</summary>
    public sealed class CountGames : FourGames
    {
        static readonly Entry[] GAMES = { E("count", "Spočítej", () => new CountSite()), E("feed", "Nakrm", () => new PortionSite()), E("find", "Čísla", () => new NumberSite()), E("tower", "Věž", () => new TowerSite()) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-countgames";
        protected override string ask => "Co budeme počítat?";
        protected override void live(string id, double u) => CountArt.live(id, u);
        protected override void backdrop() { cachedLayer("scene", "countyard", () => { if (!Painted.place("town", 0.4, H * (wide ? 0.4 : 0.19))) CookArt.meadow(); }); Painted.clouds(H * 0.03, Math.min(W, H) * 0.17); }
    }

    /// <summary>A thing that can be counted: its picture and its name after "one", "two to four", "five and more".</summary>
    public sealed class Countable
    {
        public string key, e, one, few, many, place; public double line = 0.45, low;
        public string words(int n) => n + " " + (n == 1 ? one : n < 5 ? few : many);
        public void draw(double x, double y, double s, double joy)
        {
            if (e != null) { critter(e, x, y, s, joy); return; }
            Painted.fit(key, x, y, s); if (key == "v_race") foreach (var u in new[] { 0.238, 0.742 }) Painted.prop("m_wheel", x + (u - 0.5) * s, y + s * (Painted.ratio(key) / 2 - 0.075), s * 0.225, joy * 8);
        }
    }

    public static class CountArt
    {
        const double TAU = Math.PI * 2;
        public static readonly string[] NUM = { "nula", "jedna", "dvě", "tři", "čtyři", "pět", "šest", "sedm", "osm", "devět", "deset" };
        /// <summary>Every number keeps its own colour.</summary>
        public static readonly string[] COL = { "#8e98ad", "#ff5a4e", "#ff8a2a", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff", "#ff7eb6", "#27bfb4", "#ff5a4e", "#ff8a2a" };
        public static readonly Countable[] FOOD = {
            new Countable { key = "x_apple", one = "jablíčko", few = "jablíčka", many = "jablíček" }, new Countable { key = "x_strawberry", one = "jahodu", few = "jahody", many = "jahod" }, new Countable { key = "x_carrot", one = "mrkvičku", few = "mrkvičky", many = "mrkviček" },
            new Countable { key = "x_banana", one = "banán", few = "banány", many = "banánů" }, new Countable { key = "x_cookie", one = "sušenku", few = "sušenky", many = "sušenek" }, new Countable { key = "x_pear", one = "hrušku", few = "hrušky", many = "hrušek" } };
        public static readonly Countable[] THINGS = {
            new Countable { e = "🐥", few = "kuřátka", place = "garden", line = 0.3 }, new Countable { e = "🐟", few = "rybičky", place = "water", line = 0.72, low = 1 }, new Countable { key = "v_race", few = "autíčka", place = "town", line = 0.42 }, new Countable { key = "p_star", few = "hvězdičky", place = "space", line = 0.5 },
            new Countable { key = "x_balloon", few = "balónky", place = "meadow", line = 0.36 }, new Countable { e = "🐧", few = "tučňáky", place = "winter", line = 0.42 }, new Countable { key = "x_blossom", few = "kytičky", place = "forest", line = 0.42 }, new Countable { e = "🐢", few = "želvičky", place = "beach", line = 0.42 },
            new Countable { key = "x_apple", few = "jablíčka", place = "picnic", line = 0.42 }, new Countable { e = "🐝", few = "včelky", place = "meadow", line = 0.36 }, new Countable { key = "x_cookie", few = "sušenky", place = "picnic", line = 0.42 }, new Countable { e = "🐸", few = "žabky", place = "rain", line = 0.42 } };

        public static void digit(int v, double x, double y, double fs, string edge) { ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.lineJoin = "round"; ctx.lineWidth = fs * 0.17; ctx.strokeStyle = edge; ctx.strokeText(v.ToString(), x, y + fs * 0.07); ctx.fillStyle = "#ffffff"; ctx.fillText(v.ToString(), x, y + fs * 0.05); }
        /// <summary>A glossy block with a number and as many dots below it, s big around (0, 0).</summary>
        public static void block(int v, double s, bool dots = true, string col = null)
        {
            string c = col ?? COL[Math.min(10, v)]; double fs = s * (dots ? 0.6 : 0.72); flat(0, s * 0.53, s * 0.46, s * 0.07, "rgba(43,35,64,.22)"); if (!Painted.plate(c, -s / 2, -s / 2, s, s, s * 0.2)) box(-s / 2, -s / 2, s, s, s * 0.2, c);
            digit(v, 0, dots ? -s * 0.1 : 0, fs, Toon.deep(c, 0.4)); if (!dots || v < 1) return; int row = v > 5 ? 5 : v; double r = s * 0.042; for (int i = 0; i < v; i++) { int rr = i / 5, n = rr == 0 ? row : v - 5; flat((i % 5 - (n - 1) / 2.0) * r * 2.9, s * (v > 5 ? 0.245 : 0.28) + rr * r * 2.6, r, r, "#ffffff"); }
        }
        /// <summary>A small round badge: this is the third one.</summary>
        public static void badge(int v, double x, double y, double r) { flat(x, y + r * 0.12, r * 1.16, r * 1.16, "rgba(43,35,64,.25)"); flat(x, y, r * 1.14, r * 1.14, "#ffffff"); flat(x, y, r, r, COL[v]); digit(v, x, y, r * 1.35, Toon.deep(COL[v], 0.35)); }
        /// <summary>A balloon with a number, the middle of the ball at (0, 0), r = its radius; the string ends at 2.6 r.</summary>
        public static void balloon(int v, double r, double sway)
        {
            var k = v % 7 == 0 ? KINDS[5] : new Kind { color = COL[v], dark = Toon.deep(COL[v], 0.25) }; ctx.beginPath(); ctx.moveTo(0, r * 1.1); ctx.quadraticCurveTo(sway * r * 0.6, r * 1.8, 0, r * 2.6); ctx.lineWidth = Math.max(2, r * 0.05); ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; ctx.stroke();
            poly(k.dark, 0, 0, r * 0.98, -r * 0.16, r * 1.24, r * 0.16, r * 1.24); ball(0, 0, r * 0.94, r * 1.06, shade(k.color, 0.4), k.color, k.dark); flat(-r * 0.4, -r * 0.5, r * 0.16, r * 0.28, "rgba(255,255,255,.75)", 0.55); digit(v, 0, r * 0.04, r * 1.15, k.dark);
        }
        /// <summary>One brick of the tower, z big around (0, 0).</summary>
        public static void brick(int v, double z) { string c = COL[v]; if (!Painted.plate(c, -z / 2, -z / 2, z, z, z * 0.2)) box(-z / 2, -z / 2, z, z, z * 0.14, c); digit(v, 0, 0, z * 0.68, Toon.deep(c, 0.4)); }

        // ---------- the four places of the choice ----------
        static double go(double u, double a, double b) => Ease.S((u - a) / (b - a));
        static void shadow(double x, double y, double rx) => flat(x, y, rx, rx * 0.17, "rgba(40,70,30,.24)");
        public static void live(string id, double u)
        {
            shadow(0, 82, 104);
            switch (id)
            {
                case "count":
                {   // three chicks hop one after another and get their numbers
                    double q = u % 4.6; for (int i = 0; i < 3; i++) { double a = 0.4 + i * 0.8, hop = q > a && q < a + 0.6 ? Math.sin((q - a) / 0.6 * Math.PI) * 34 : q > 3 && q < 4.2 ? Math.abs(Math.sin((q - 3) * 7)) * 16 : 0, x = (i - 1) * 70, y = 42 + (i == 1 ? 10 : 0); shadow(x, y + 38, 26); critter("🐥", x, y - hop, 76, hop > 3 ? 1 : 0); double k = go(q, a + 0.2, a + 0.5) * (1 - go(q, 4.2, 4.5)); if (k > 0) { ctx.save(); ctx.translate(x + 4, y - 62 - hop); ctx.scale(k, k); badge(i + 1, 0, 0, 19); ctx.restore(); } }
                    return;
                }
                case "feed":
                {   // the bear gets one apple after another
                    double q = u % 4.8; bool full = q > 3.3; double hop = full ? Math.abs(Math.sin((q - 3.3) * 6)) * 14 : 0; critter("🐻", -26, 18 - hop, 138, full ? 1 : 0.1); for (int i = 0; i < 3; i++) { double k = go(q, 0.5 + i * 0.9, 1.1 + i * 0.9); if (k >= 1) continue; double x = 74 + (-20 - 74) * k, y = 62 - i * 34 + (0 - 62 + i * 34) * k - Math.sin(k * Math.PI) * 50; Painted.fit("x_apple", x, y, 44 * (1 - k * 0.5), k * 3); }
                    int n = q < 1.1 ? 0 : q < 2 ? 1 : q < 2.9 ? 2 : 3; if (n > 0) badge(n, 66, -58, 24); return;
                }
                case "find":
                {   // numbers on balloons float up and down, one is popped
                    double q = u % 4; for (int i = 0; i < 3; i++) { bool pop = i == (int)(u / 4) % 3 && q > 2.4; double k = pop ? Math.max(0, 1 - (q - 2.4) * 9) + go(q, 3.4, 3.95) : 1, x = (i - 1) * 68, y = (i == 1 ? -46 : -14) + Math.sin(u * 1.8 + i * 2) * 8; if (pop && q < 3) for (int j = 0; j < 7; j++) { double a = j * TAU / 7, d = (q - 2.4) * 95; ctx.globalAlpha = Math.max(0, 1 - (q - 2.4) / 0.6); flat(x + Math.cos(a) * d, y + Math.sin(a) * d, 5, 5, COL[i + 1]); ctx.globalAlpha = 1; } if (k <= 0.02) continue; ctx.save(); ctx.translate(x, y); ctx.rotate(Math.sin(u * 1.3 + i) * 0.07); ctx.scale(k, k); balloon(i + 1, 33, Math.sin(u * 2 + i)); ctx.restore(); }
                    return;
                }
                default:
                {   // bricks drop on each other, the mouse jumps on top
                    double q = u % 5.4, z = 46; double away = go(q, 4.9, 5.3); for (int i = 0; i < 3; i++) { double k = go(q, 0.2 + i * 0.8, 0.75 + i * 0.8); if (k <= 0 || away >= 1) continue; double y = 58 - i * z - (1 - k) * 130; ctx.save(); ctx.globalAlpha = 1 - away; ctx.translate(-16 + Math.sin(u * 2.2) * i * 1.2, y); brick(i + 1, z); ctx.restore(); }
                    double j = go(q, 2.6, 3.2), mx = 66 - 82 * j, my = 46 + (-90) * j - Math.sin(j * Math.PI) * 60 - (j >= 1 ? Math.abs(Math.sin(q * 6)) * 8 : 0); if (away < 1) { ctx.save(); ctx.globalAlpha = 1 - away; critter("🐭", mx, my - (j >= 1 ? 36 : 0) * 1, 66, j > 0 ? 1 : 0); ctx.restore(); } return;
                }
            }
        }
    }

    /// <summary>How big the numbers are: small at first, more in later turns and rounds.</summary>
    public abstract class CountBase : ColorSite
    {
        protected int most(int turn) => round == 0 ? (turn < 2 ? 3 : 5) : round == 1 ? (turn < 2 ? 5 : 7) : turn < 2 ? 6 : 10;
        protected static void sing(int n) => mallet(392 * Math.pow(2, new[] { 0, 0, 2, 4, 5, 7, 9, 11, 12, 14, 16 }[Math.min(10, n)] / 12.0));
        protected static void scene(string id, double line, double y) => cachedLayer("scene", "count" + id + Math.round(y), () => { if (!Painted.place(id, line, y)) CookArt.meadow(); });
        /// <summary>Lights on the way to the goal.</summary>
        protected static void lamps(int have, int all, double y) { double q = Math.min(11, W * 0.024); for (int i = 0; i < all; i++) { double x = (wide ? area.cx : W / 2) + (i - (all - 1) / 2.0) * q * 3.2; flat(x, y, q * 1.25, q * 1.25, "#ffffff"); flat(x, y, q, q, i < have ? "#ffc21a" : "#d5dcea"); } }
    }

    /// <summary>Touch each thing to count it aloud, then choose the number. Every turn has another place and other things.</summary>
    public sealed class CountSite : CountBase
    {
        const int TURNS = 5; sealed class It { public double x, y, hop, @in, seed; public int num; }
        readonly List<Countable> plan = new List<Countable>(); readonly List<It> items = new List<It>(); List<int> answers = new List<int>(); int turn, n, counted, wrongAt = -1, was; double s, wrong, doneT = -1; readonly List<(double u, double v)> spots = new List<(double, double)>();
        Countable now => plan[Math.min(turn, plan.Count - 1)]; string question => "Spočítej " + now.few + "!";
        public override void start() { plan.AddRange(shuffle(CountArt.THINGS).Take(TURNS)); next(); after(1.0, () => tell(question)); }
        void next()
        {
            int max = most(turn); do n = 1 + (int)(Math.random() * max); while (n == was || turn > 0 && n == 1); was = n; counted = 0; doneT = -1; idle = 0; items.Clear(); for (int i = 0; i < n; i++) items.Add(new It { seed = rand(0, 6), num = 0 });
            var set = new HashSet<int> { n }; int top = Math.max(3, max); while (set.Count < 3) set.Add((int)Math.max(1, Math.min(top, n + pick(new[] { -2, -1, 1, 2, 3 })))); answers = set.OrderBy(v => v).ToList(); layout();
        }
        public override void layout()
        {
            row.layout(); row.cut = wide ? 2 * (W - Build.tray.x) + 24 : 0; double top = row.hy + row.hr * 1.5, h = area.y + area.h - top - 26, x0 = area.x + 6, w = area.w - 12; int best = 1; double cell = 0; for (int c = 1; c <= n; c++) { double q = Math.min(w / c, h / ((n + c - 1) / c)); if (q > cell + 0.5) { cell = q; best = c; } }
            int rows = (n + best - 1) / best; s = Math.min(cell * 0.8, Math.min(w, h) * 0.46); double cw = Math.min(w / best, s * 1.5), ch = Math.min(h / rows, s * 1.35), cx = wide ? area.cx : W / 2, cy = top + h / 2 + (now.low > 0 ? -h * 0.03 : h * 0.04);
            for (int i = 0; i < items.Count; i++) { int r = i / best, m = r == rows - 1 ? n - r * best : best; items[i].x = cx + (i % best - (m - 1) / 2.0) * cw + Math.sin(i * 7.3) * cw * 0.06; items[i].y = cy + (r - (rows - 1) / 2.0) * ch + Math.cos(i * 5.1) * ch * 0.05; }
        }
        public override void update(double dt) { base.update(dt); wrong = Math.max(0, wrong - dt * 2); if (doneT >= 0) doneT += dt; foreach (var i in items) { i.@in = Math.min(1, i.@in + dt * 2); i.hop = Math.max(0, i.hop - dt * 1.8); } if (idle > 9 && won < 0 && doneT < 0) { idle = 2; tell(question); } }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || doneT >= 0) return; if (row.hit(x, y)) { tell(question); return; }
            var it = items.Where(i => Math.hypot(x - i.x, y - i.y) < s * 0.62).OrderBy(i => Math.hypot(x - i.x, y - i.y)).FirstOrDefault(); if (it != null) { idle = 0; it.hop = 1; if (it.num == 0) { it.num = ++counted; sing(counted); burst(it.x, it.y, "#ffffff", 8, s * 1.4); if (counted == n) after(0.9, () => { if (doneT < 0 && idle > 0.5) tell("Kolik jich je?"); }); } else popSound(500); tell(CountArt.NUM[it.num]); buzz(10); return; }
            for (int i = 0; i < 3; i++)
            {
                var p = place(i, 3); if (Math.abs(x - p.x) > p.s * 0.55 || Math.abs(y - p.y) > p.s * 0.55) continue; idle = 0; int v = answers[i]; if (v != n) { wrong = 1; wrongAt = i; softNo(); tell(CountArt.NUM[v] + "? Zkus je spočítat."); return; }
                doneT = 0; buzz(30); chime(); sing(5); burst(p.x, p.y, "#ffc21a", 26, 320); tell("Ano, " + CountArt.NUM[n] + "!"); int k = 0; foreach (var q in items) { if (q.num == 0) q.num = ++counted; var me = q; after(k++ * 0.09, () => me.hop = 1); }
                after(2.4, () => { turn++; if (turn >= TURNS) { turn = TURNS - 1; tell("Výborně! Hurá!"); win(); } else { next(); tell(question); } }); return;
            }
        }
        public override void draw()
        {
            var c = now; scene(c.place, c.line, H * (c.low > 0 ? 0.74 : wide ? 0.4 : 0.33)); row.draw(question, doneT >= 0 || won >= 0, 0.62, d => c.draw(0, 0, d * 2.3, 0));
            for (int i = 0; i < items.Count; i++)
            {
                var q = items[i]; double g = easeBack(Math.max(0, Math.min(1, q.@in * 1.6 - i * 0.07))), party = doneT >= 0 || won >= 0 ? Math.abs(Math.sin(t * 6 + i * 0.7)) * s * 0.12 : 0, hop = Math.abs(Math.sin(q.hop * Math.PI)) * s * 0.28 + party; if (g <= 0) continue; bool air = c.e != null && floats(c.e) || c.key == "x_balloon" || c.key == "p_star"; if (!air) flat(q.x, q.y + s * (c.key == "v_race" ? 0.27 : 0.46), s * (0.36 - hop / s * 0.2), s * 0.06, "rgba(43,45,64,.2)");
                ctx.save(); ctx.translate(q.x + (air ? Math.cos(t * 1.1 + q.seed) * s * 0.03 : 0), q.y - hop + (air ? Math.sin(t * 1.8 + q.seed) * s * 0.05 : 0)); ctx.scale(g, g); c.draw(0, 0, s, q.hop > 0 || party > 0 ? 1 : 0); ctx.restore(); if (q.num > 0) CountArt.badge(q.num, q.x + s * 0.34, q.y - s * 0.36 - hop, Math.max(12, s * 0.17));
            }
            if (won < 0) lamps(turn + (doneT >= 0 ? 1 : 0), TURNS, area.y + area.h - 8); shelf(); for (int i = 0; i < 3; i++) { var p = place(i, 3); bool me = answers[i] == n; double z = p.s * 0.82 * (me && counted == n && doneT < 0 ? 1 + Math.abs(Math.sin(t * 4)) * 0.06 : 1) * (me && doneT >= 0 ? 1.08 : 1); ctx.save(); ctx.globalAlpha = doneT >= 0 && !me ? 0.4 : 1; ctx.translate(p.x + (i == wrongAt ? Math.sin(t * 38) * wrong * 8 : 0), p.y - (me && doneT >= 0 ? Math.abs(Math.sin(doneT * 6)) * p.s * 0.08 : 0)); CountArt.block(answers[i], z); ctx.restore(); }
            if (idle > 4 && doneT < 0 && won < 0) { var q = items.FirstOrDefault(i => i.num == 0); if (q != null) Bus.tapHand(q.x, q.y); else { var p = place(answers.IndexOf(n), 3); Bus.tapHand(p.x, p.y); } }
        }
        public override void debug(string a) { if (a.Length > 0 && a[0] >= 'a' && a[0] <= 'l') { plan[0] = CountArt.THINGS[a[0] - 'a']; round = 2; turn = 0; next(); } foreach (var i in items) i.@in = 1; if (a.Contains("+")) { for (int i = 0; i < items.Count - 1; i++) items[i].num = ++counted; } if (a.Contains("!")) { doneT = 0.4; foreach (var i in items) if (i.num == 0) i.num = ++counted; } }
    }

    /// <summary>"Dej mi 3 jablíčka!" – an animal wants a certain number of things. It is counted aloud and it stops by itself when there is enough.</summary>
    public sealed class PortionSite : CountBase
    {
        static readonly string[] WHO = { "🐻", "🐰", "🐵", "🐶", "🐱", "🐷", "🐘", "🐼", "🦁", "🐄", "🐭", "🦊" }; static readonly string[] PLACES = { "picnic", "garden", "forest", "zoo" };
        sealed class Bit { public int kind, slot; public double x, y, fx, fy, fly = -1, s; public bool held; }
        const int GUESTS = 3, SLOTS = 3; readonly List<(string e, int food, int n)> guests = new List<(string, int, int)>(); readonly List<Bit> bits = new List<Bit>(); int cur, eaten, pid = -1; double ax, ay, s, enter, chew, open, joy, no, moved, gx, gy; Bit held; bool full; string spot = "picnic";
        (string e, int food, int n) now => guests[Math.min(cur, guests.Count - 1)]; Countable food => CountArt.FOOD[now.food]; string question => "Dej mi " + food.words(now.n) + "!"; public override double show => 6;
        public override void start() { spot = PLACES[round % PLACES.Length]; var who = shuffle(WHO.Where(Painted.can)).ToList(); if (who.Count < GUESTS) who = new List<string> { "🐻", "🐰", "🐵" }; var f = shuffle(Enumerable.Range(0, CountArt.FOOD.Length)).ToList(); int last = 0; for (int i = 0; i < GUESTS; i++) { int m = most(i * 2), n; do n = 1 + (int)(Math.random() * m); while (n == last || n < 2); last = n; guests.Add((who[i], f[i], n)); } next(); after(1.2, () => tell(question)); }
        void next() { bits.Clear(); eaten = 0; enter = 0; full = false; joy = 0; idle = 0; held = null; layout(); for (int i = 0; i < SLOTS; i++) fill(i); }
        void fill(int slot) { int right = bits.Count(b => b.kind == now.food && b.fly < 0 && b.slot != slot); bool other = cur + round > 0 && right > 0 && Math.random() < 0.55; int k = now.food; if (other) { do k = (int)(Math.random() * CountArt.FOOD.Length); while (k == now.food); } var p = place(slot, SLOTS); bits.Add(new Bit { kind = k, slot = slot, x = p.x, y = p.y }); }
        public override void layout() { row.layout(); row.cut = wide ? 2 * (W - Build.tray.x) + 24 : 0; double top = row.hy + row.hr * 1.4, h = area.y + area.h - top; s = Math.min(area.w * 0.78, h * 0.76); ax = wide ? area.cx : W / 2; ay = top + h * 0.5 - s * 0.02; foreach (var b in bits) if (b.fly < 0 && !b.held) { var p = place(b.slot, SLOTS); b.x = p.x; b.y = p.y; } }
        (double x, double y) mouth => (ax, ay - s * 0.02);
        void give(Bit b) { b.held = false; held = null; pid = -1; b.fly = 0; b.fx = b.x; b.fy = b.y; idle = 0; }
        void taste(Bit b)
        {
            if (b.kind != now.food) { b.fly = -1; no = 1; softNo(); tell(question); return; }
            bits.Remove(b); eaten++; chew = 1; buzz(18); sing(eaten); for (int i = 0; i < 3; i++) noise(0.06, 0.1, 1500 - i * 150, i * 0.15); burst(mouth.x, mouth.y, "#ffffff", 9, s * 0.8); tell(CountArt.NUM[eaten] + "!"); if (eaten < now.n) { int sl = b.slot; after(0.2, () => { if (!full) fill(sl); }); return; }
            full = true; after(1.0, () => { joy = 1; chime(); tell("Děkuju!"); burst(ax, ay, "#ffc21a", 22, s * 1.2); var a = ANIMALS.FirstOrDefault(q => q.e == now.e); if (a != null) animalSound(a); }); after(3.2, () => { if (++cur >= guests.Count) { cur = guests.Count - 1; tell("Výborně! Hurá!"); win(); } else { next(); after(0.9, () => tell(question)); } });
        }
        public override void update(double dt)
        {
            base.update(dt); enter += dt; no = Math.max(0, no - dt * 1.5); chew = Math.max(0, chew - dt * 1.4); double near = 0; var m = mouth;
            foreach (var b in bits.ToList())
            {
                if (b.fly >= 0) { b.fly += dt * 2.6; double k = Math.min(1, b.fly); b.x = b.fx + (m.x - b.fx) * k; b.y = b.fy + (m.y - b.fy) * k - Math.sin(k * Math.PI) * s * 0.2; b.s = 1 - k * 0.5; near = 1; if (b.fly >= 1) taste(b); continue; }
                if (b.held) { b.s += (1.2 - b.s) * Math.min(1, dt * 12); near = 1; continue; } var p = place(b.slot, SLOTS); double e = Math.min(1, dt * 9); b.x += (p.x - b.x) * e; b.y += (p.y - b.y) * e; b.s += (1 - b.s) * e;
            }
            open += (near - open) * Math.min(1, dt * 12); if (idle > 9 && !full && won < 0) { idle = 3; tell(question); }
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || held != null) return; if (row.hit(x, y)) { tell(question); return; } if (full || eaten + bits.Count(b => b.fly >= 0 && b.kind == now.food) >= now.n) return;
            var f = bits.Where(b => b.fly < 0 && Math.hypot(b.x - x, b.y - y) < place(0, SLOTS).s * 0.6).OrderBy(b => Math.hypot(b.x - x, b.y - y)).FirstOrDefault(); if (f == null) { if (Math.hypot(x - ax, y - ay) < s * 0.5) { joy = Math.max(joy, 0.01); boingSound(); chew = 0.4; } return; } held = f; f.held = true; pid = id; gx = f.x - x; gy = f.y - y; moved = 0; popSound(520);
        }
        public override void move(double x, double y, int id) { if (held == null || id != pid) return; moved += Math.hypot(x + gx - held.x, y + gy - held.y); held.x = x + gx; held.y = y + gy; }
        public override void up(int id) { if (held == null || id != pid) return; var f = held; if (moved < 14 || Math.hypot(f.x - mouth.x, f.y - mouth.y) < s * 0.42) { give(f); return; } f.held = false; held = null; pid = -1; }
        public override void draw()
        {
            scene(spot, spot == "garden" ? 0.3 : 0.4, H * (wide ? 0.4 : 0.34)); if (won >= 0) { finale(); return; }
            var g = now; row.draw(question, false, 0.62, d => { Painted.fit(food.key, 0, 0, d * 2.1); CountArt.badge(g.n, d * 0.75, d * 0.6, d * 0.52); }); double e = Math.min(1, enter / 0.8), side = (1 - Ease.S(e)) * -(W * 0.5 + s), step = e < 1 ? Math.abs(Math.sin(enter * 12)) * s * 0.06 : 0, jump = joy > 0.5 ? Math.abs(Math.sin(t * 7)) * s * 0.1 : 0, fat = 1 + Math.sin(chew * 14) * chew * 0.02;
            double floor = ay + s * 0.5; flat(ax + side, floor, s * 0.4, s * 0.06, "rgba(30,60,20,.28)"); ctx.save(); ctx.translate(ax + side + Math.sin(t * 34) * no * s * 0.02, floor - step - jump); ctx.scale(fat, 2 - fat); double said = Toon.talk; if (open > 0.4 && !full) Toon.talk = 1; else if (chew > 0) Toon.talk = Math.sin(chew * 16) > 0 ? 1 : 0; critter(g.e, 0, -s * 0.5, s, joy > 0.5 ? 1 : 0); Toon.talk = said; ctx.restore();
            // what it already had, counted
            double q = Math.min(s * 0.13, (wide ? area.w : W - 20) / Math.max(5, g.n) / 1.25), y = Math.min(floor + q * 0.55, area.y + area.h - q * 0.6); for (int i = 0; i < g.n; i++) { double x = ax + (i - (g.n - 1) / 2.0) * q * 1.22; flat(x, y, q * 0.56, q * 0.56, "rgba(255,255,255,.9)"); if (i < eaten) { Painted.fit(food.key, x, y, q * 0.98); if (i == eaten - 1) CountArt.badge(eaten, x + q * 0.34, y - q * 0.42, q * 0.32); } else CountArt.digit(i + 1, x, y, q * 0.6, "#c3cbdc"); }
            shelf(); foreach (var b in bits.OrderBy(z => z.held || z.fly >= 0 ? 1 : 0)) { double z = place(0, SLOTS).s * 0.78 * Math.max(0.05, b.s); if (b.held) flat(b.x + 4, b.y + z * 0.44, z * 0.34, z * 0.08, "rgba(43,35,64,.2)"); Painted.fit(CountArt.FOOD[b.kind].key, b.x, b.y + (b.held || b.fly >= 0 ? 0 : Math.sin(t * 2.4 + b.slot) * 2), z, b.fly >= 0 ? b.fly * 2 : 0); }
            if (idle > 4.5 && held == null && !full) { var f = bits.FirstOrDefault(b => b.kind == g.food && b.fly < 0); if (f != null) { double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(f.x + (mouth.x - f.x) * k, f.y + (mouth.y - f.y) * k); } }
        }
        void finale() { row.draw("Výborně! Hurá!", true, 0.62, d => Painted.fit(food.key, 0, 0, d * 2.1)); double z = wide ? Math.min(W / 3.3, area.h * 0.56) : W * 0.5, y0 = wide ? area.y + area.h * 0.62 : H * 0.44; foreach (int i in new[] { 0, 2, 1 }) { double g = easeBack(Math.max(0, Math.min(1, won * 2.2 - i * 0.2))), x = W / 2 + (i - 1) * z * (wide ? 1 : 0.52), y = y0 + (wide || i != 1 ? 0 : z * 0.95), hop = Math.abs(Math.sin(t * 5 + i)) * z * 0.12; if (g <= 0) continue; flat(x, y + z * 0.5, z * 0.38, z * 0.06, "rgba(30,60,20,.28)"); ctx.save(); ctx.translate(x, y - hop); ctx.scale(g, g); critter(guests[i].e, 0, 0, z, 1); CountArt.badge(guests[i].n, z * 0.36, -z * 0.36, z * 0.12); ctx.restore(); } }
        public override void debug(string a) { if (a.Contains("m")) { guests[0] = (guests[0].e, 1, 8); next(); } enter = 9; foreach (var b in bits) b.s = 1; if (a.Contains("+")) { eaten = guests[0].n - 1; var f = bits.First(b => b.kind == now.food); f.held = true; held = f; f.x = ax + s * 0.25; f.y = ay + s * 0.2; } if (a.EndsWith("w")) won = 1; }
    }

    /// <summary>"Kde je číslo tři?" – animals hang on balloons with numbers. The right one is popped and its animal floats down laughing.</summary>
    public sealed class NumberSite : CountBase
    {
        sealed class Loon { public int v; public string e; public double x, y, shake, fall = -1, @in, seed, drop; }
        const int TURNS = 5; readonly List<Loon> loons = new List<Loon>(); readonly List<string> landed = new List<string>(); int turn, want, old; double r, rest, ground; bool busy; static readonly string[] WHO = { "🐭", "🐰", "🐱", "🐶", "🐼", "🐵", "🐷", "🦊", "🐻", "🐸", "🐯", "🐨" }; readonly List<string> bag = new List<string>();
        static readonly (string id, double line)[] PLACES = { ("meadow", 0.36), ("beach", 0.45), ("winter", 0.42), ("candy", 0.44) }; string question => "Kde je číslo " + CountArt.NUM[want] + "?"; public override double show => 5.5;
        public override void start() { next(); after(1.0, () => tell(question)); }
        void next()
        {
            int max = most(turn), n = turn < 2 && round == 0 ? 2 : turn < 4 ? 3 : 4; n = Math.min(n, max); loons.Clear(); var vs = shuffle(Enumerable.Range(1, max)).Take(n).ToList(); do want = pick(vs); while (want == old && n > 1); old = want; busy = false; idle = 0;
            foreach (var v in vs) { if (bag.Count == 0) bag.AddRange(shuffle(WHO.Where(e => !landed.Contains(e)))); string e = bag[0]; bag.RemoveAt(0); loons.Add(new Loon { v = v, e = e, seed = rand(0, 6) }); } layout();
        }
        public override void layout()
        {
            row.layout(); double top = row.hy + row.hr * 1.5, bottom = H - SAFE_B - 14; ground = bottom - (wide ? H * 0.02 : 10); rest = Math.min(W / TURNS * 0.92, H * (wide ? 0.2 : 0.13)); double h = bottom - rest - 34 - top; int n = loons.Count; if (n == 0) return;
            if (wide) { r = Math.min(h / 4.7, W / n / 3); for (int i = 0; i < n; i++) { loons[i].x = W * (i + 0.5) / n; loons[i].y = top + r * 1.15 + (i % 2) * h * 0.08; } }
            else { int cols = 2, rows = (n + 1) / 2; if (n == 2) rows = 1; r = Math.min(W * 0.17, h / rows / 5.2); for (int i = 0; i < n; i++) { int rr = i / cols, m = rr == rows - 1 && n % 2 == 1 ? 1 : 2; double cell = h / rows; loons[i].x = W / 2 + (i % cols - (m - 1) / 2.0) * W * 0.48; loons[i].y = top + rr * cell + cell / 2 - r * 1.05 + (i % 2) * r * 0.45; } }
        }
        public override void update(double dt)
        {
            base.update(dt); foreach (var l in loons) { l.@in = Math.min(1, l.@in + dt * 1.4); l.shake = Math.max(0, l.shake - dt * 2); if (l.fall >= 0) l.fall += dt; } if (idle > 8 && !busy && won < 0) { idle = 2; tell(question); }
        }
        public override void down(double x, double y, int id)
        {
            if (busy || won >= 0) return; if (row.hit(x, y)) { tell(question); return; } idle = 0; var l = loons.FirstOrDefault(q => Math.abs(x - q.x) < r * 1.35 && y > q.y - r * 1.5 && y < q.y + r * 3.9); if (l == null) return; if (l.v != want) { l.shake = 1; softNo(); tell("To je číslo " + CountArt.NUM[l.v] + "."); after(1.5, () => { if (!busy) tell(question); }); return; }
            busy = true; l.fall = 0; buzz(30); popSound(300); noise(0.1, 0.25, 2600); burst(l.x, l.y, CountArt.COL[l.v], 34, r * 7); burst(l.x, l.y, "#ffffff", 12, r * 5); for (int i = 1; i <= Math.min(l.v, 5); i++) { int n = i; after(0.12 * i, () => sing(n)); } tell("Ano, " + CountArt.NUM[want] + "!"); var a = ANIMALS.FirstOrDefault(q => q.e == l.e); if (a != null) after(1.0, () => animalSound(a));
            after(2.5, () => { landed.Add(l.e); if (++turn >= TURNS) { turn = TURNS - 1; loons.Clear(); tell("Výborně! Hurá!"); win(); } else { next(); after(0.3, () => tell(question)); } });
        }
        double seat(int i) => W / 2 + (i - (TURNS - 1) / 2.0) * Math.min(rest * 1.02, W / TURNS);
        public override void draw()
        {
            var p = PLACES[round % PLACES.Length]; scene(p.id, p.line, H * (wide ? 0.5 : 0.42)); Painted.clouds(H * 0.05, Math.min(W, H) * 0.18); row.draw(question, busy || won >= 0, 0.62, d => { if (won >= 0) Painted.fit("p_star", 0, 0, d * 2.1); else { ctx.save(); CountArt.block(want, d * 1.75, false); ctx.restore(); } });
            for (int i = 0; i < landed.Count; i++) { double k = won >= 0 ? 1.15 : 1, hop = won >= 0 || busy ? Math.abs(Math.sin(t * 6 + i)) * rest * 0.2 : 0; flat(seat(i), ground, rest * 0.34, rest * 0.06, "rgba(30,60,20,.25)"); critter(landed[i], seat(i), ground - rest * 0.5 * k - hop, rest * k, won >= 0 || busy ? 1 : 0); }
            if (won < 0) for (int i = landed.Count + (busy ? 1 : 0); i < TURNS; i++) flat(seat(i), ground, rest * 0.3, rest * 0.07, "rgba(255,255,255,.5)");
            foreach (var l in loons)
            {
                double u = Ease.S(l.@in), bob = Math.sin(t * 1.5 + l.seed) * r * 0.12, y = l.y + bob - (1 - u) * -(H - l.y + r * 4), x = l.x + Math.sin(t * 0.9 + l.seed) * r * 0.08 + Math.sin(t * 36) * l.shake * r * 0.1, z = r * 1.75; if (busy && l.fall < 0) y -= Math.max(0, idle - 0.5) * Math.max(0, idle - 0.5) * r * 2.2;
                if (l.fall >= 0) { double k = Math.min(1, l.fall / 0.85), to = seat(landed.Count), bx = x + (to - x) * Ease.S(k), size = z + (rest - z) * k, y0 = l.y + r * 2.55 + z * 0.36, by = y0 + (ground - rest * 0.5 - y0) * k * k - Math.sin(Math.min(1, k * 1.2) * Math.PI) * r * 0.5 - (k >= 1 ? Math.abs(Math.sin((l.fall - 0.85) * 6)) * rest * 0.22 : 0); if (k >= 1) flat(to, ground, rest * 0.34, rest * 0.06, "rgba(30,60,20,.25)"); critter(l.e, bx, by, size, 1); continue; }
                ctx.save(); ctx.translate(x, y); ctx.rotate(Math.sin(t * 1.2 + l.seed) * 0.06); critter(l.e, 0, r * 2.55 + z * 0.36, z, 0.9); CountArt.balloon(l.v, r, Math.sin(t * 2 + l.seed)); ctx.restore();
            }
            if (idle > 5 && !busy && won < 0) { var l = loons.FirstOrDefault(q => q.v == want); if (l != null) Bus.tapHand(l.x, l.y); }
        }
        public override void debug(string a) { if (a.Contains("n")) { round = 2; turn = 4; landed.AddRange(new[] { "🐘", "🐄", "🦁" }); next(); } foreach (var l in loons) l.@in = 1; if (a.Contains("+")) { var l = loons.First(q => q.v == want); busy = true; l.fall = 0.5; } if (a.EndsWith("w")) { landed.Clear(); landed.AddRange(WHO.Take(5)); loons.Clear(); won = 1; } }
    }

    /// <summary>"Postav věž z 5 kostek!" – the bricks lie on the shelf in their order, a touch or a drag puts the next one on top; then an animal climbs up.</summary>
    public sealed class TowerSite : CountBase
    {
        sealed class Brk { public int v; public double x, y, k = -1, fx, fy, sq; }
        const int TOWERS = 3; readonly List<(string e, int n)> plan = new List<(string, int)>(); readonly List<Brk> tower = new List<Brk>(); int cur; double z, bx, by, climb = -1, sway, moved, gx, gy, hx, hy, wrong; bool held; int pid = -1, slotHeld, wrongAt = -1; List<int> shelfs = new List<int>();
        static readonly string[] WHO = { "🐭", "🐱", "🐵", "🐻", "🐰", "🦊", "🐼", "🐸" }; static readonly (string id, double line)[] PLACES = { ("room", 0.566), ("site", 0.5), ("beach", 0.45) }; (string e, int n) now => plan[Math.min(cur, plan.Count - 1)]; int next => tower.Count + 1;
        string question => "Postav věž z " + now.n + " kostek!"; public override double show => 5.5;
        public override void start() { var w = shuffle(WHO).ToList(); int[] ns = round == 0 ? new[] { 3, 4, 5 } : round == 1 ? new[] { 4, 6, 7 } : new[] { 5, 7, 10 }; for (int i = 0; i < TOWERS; i++) plan.Add((w[i], ns[i])); begin(); after(1.0, () => tell(question)); }
        void begin() { tower.Clear(); climb = -1; idle = 0; sway = 0; held = false; deal(); layout(); }
        void deal() { shelfs.Clear(); if (next > now.n) return; int v = next; shelfs.Add(v); int most = Math.min(3, now.n - tower.Count); if (cur + round == 0) most = Math.min(2, most); for (int i = 1; i < most; i++) shelfs.Add(v + i); shelfs = shuffle(shelfs).ToList(); }
        public override void layout() { row.layout(); row.cut = wide ? 2 * (W - Build.tray.x) + 24 : 0; double top = row.hy + row.hr * 1.6, foot = area.y + area.h - 16, h = foot - top; z = Math.min(h / (now.n + 1.9), Math.min(area.w * 0.34, h * 0.21)); bx = (wide ? area.cx : W / 2) - z * 0.1; by = foot; foreach (var b in tower) { b.x = bx; b.y = seat(b.v); } }
        double seat(int v) => by - z * (v - 0.5) * 0.985;
        (double x, double y, double s) at(int i) { var p = place(i, Math.max(2, shelfs.Count)); return (p.x + (shelfs.Count == 1 && !wide ? Build.tray.w / 4 : 0), p.y + (shelfs.Count == 1 && wide ? Build.tray.h / 4 : 0), p.s); }
        void lay(int v, double x, double y)
        {
            held = false; pid = -1; idle = 0; var b = new Brk { v = v, fx = x, fy = y, x = x, y = y, k = 0 }; tower.Add(b); deal(); popSound(420);
            after(0.42, () => { b.sq = 1; sway = 1; buzz(20); sing(v); noise(0.05, 0.16, 700); tone(170, 0.12, "sine", 0.25, 110); burst(bx, seat(v) + z * 0.4, "#ffffff", 9, z * 2); tell(CountArt.NUM[v] + "!"); }); if (v < now.n) return;
            after(1.3, () => { climb = 0; boingSound(); }); after(2.2, () => { chime(); tell("Hurá! " + char.ToUpper(CountArt.NUM[v][0]) + CountArt.NUM[v].Substring(1) + "!"); burst(bx, seat(v) - z, "#ffc21a", 26, z * 6); var a = ANIMALS.FirstOrDefault(q => q.e == now.e); if (a != null) animalSound(a); });
            after(4.4, () => { if (++cur >= TOWERS) { cur = TOWERS - 1; tell("Výborně! Hurá!"); win(); } else { begin(); tell(question); } });
        }
        public override void update(double dt) { base.update(dt); sway = Math.max(0, sway - dt * 0.9); wrong = Math.max(0, wrong - dt * 2); if (climb >= 0) climb += dt; foreach (var b in tower) { b.sq = Math.max(0, b.sq - dt * 3); if (b.k >= 0) { b.k += dt / 0.42; double k = Math.min(1, b.k), ty = seat(b.v); b.x = b.fx + (bx - b.fx) * Ease.S(k); b.y = b.fy + (ty - b.fy) * k * k - Math.sin(k * Math.PI) * z * 1.1; if (b.k >= 1) { b.k = -1; b.x = bx; b.y = ty; } } } if (idle > 9 && won < 0 && climb < 0) { idle = 3; tell(question); } }
        void tryLay(int slot, double x, double y) { int v = shelfs[slot]; if (v != next) { held = false; pid = -1; wrong = 1; wrongAt = slot; softNo(); tell("Teď " + CountArt.NUM[next] + "."); return; } lay(v, x, y); }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || held || climb >= 0) return; if (row.hit(x, y)) { tell(question); return; } for (int i = 0; i < shelfs.Count; i++) { var p = at(i); if (Math.abs(x - p.x) > p.s * 0.55 || Math.abs(y - p.y) > p.s * 0.55) continue; held = true; pid = id; slotHeld = i; gx = p.x - x; gy = p.y - y; hx = p.x; hy = p.y; moved = 0; idle = 0; tone(600, 0.07, "sine", 0.09, 800); return; }
            var b = tower.FirstOrDefault(q => Math.abs(x - bx) < z * 0.6 && Math.abs(y - q.y) < z * 0.5); if (b != null) { b.sq = 1; sing(b.v); tell(CountArt.NUM[b.v]); }
        }
        public override void move(double x, double y, int id) { if (!held || id != pid) return; moved += Math.hypot(x + gx - hx, y + gy - hy); hx = x + gx; hy = y + gy; }
        public override void up(int id) { if (!held || id != pid) return; if (slotHeld >= shelfs.Count) { held = false; return; } if (moved < 14 || hy < Build.tray.y - z * 0.1 && !wide || wide && hx < Build.tray.x - z * 0.1) tryLay(slotHeld, hx, hy); else { held = false; pid = -1; } }
        public override void draw()
        {
            var p = PLACES[round % PLACES.Length]; double fl = wide ? H * 0.62 : H * 0.56; if (p.id == "room") cachedLayer("scene", "towerroom", () => { if (!Painted.place("room", 0.566, fl, 0.355, 0.475)) playroom(fl); }); else scene(p.id, p.line, fl * 0.85);
            var g = now; row.draw(question, climb >= 0 || won >= 0, 0.62, d => { ctx.save(); CountArt.block(g.n, d * 1.75, false); ctx.restore(); }); double lean(double y) => Math.sin(t * 7) * sway * (by - y) * 0.03 + (climb >= 0 ? Math.sin(t * 4) * (by - y) * 0.012 : 0);
            // the plan of the tower: pale places with their numbers and a flag on the top
            flat(bx, by + 2, z * 0.8, z * 0.13, "rgba(60,30,60,.25)"); for (int v = tower.Count + 1; v <= g.n; v++) { double y = seat(v); rrect(ctx, bx - z * 0.45, y - z * 0.45, z * 0.9, z * 0.9, z * 0.18); ctx.fillStyle = v == next ? $"rgba(255,255,255,{(0.5 + 0.2 * Math.sin(t * 4)).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})" : "rgba(255,255,255,.32)"; ctx.fill(); ctx.lineWidth = Math.max(2, z * 0.035); ctx.strokeStyle = "rgba(255,255,255,.85)"; ctx.stroke(); ctx.globalAlpha = 0.45; CountArt.digit(v, bx, y, z * 0.55, "#b7bfd6"); ctx.globalAlpha = 1; }
            foreach (var b in tower) { double q = Math.sin(b.sq * Math.PI) * 0.12; ctx.save(); ctx.translate(b.x + (b.k < 0 ? lean(b.y) : 0), b.y + z * 0.5); ctx.scale(1 + q, 1 - q); ctx.translate(0, -z * 0.5); CountArt.brick(b.v, z); ctx.restore(); }
            // the animal waits next to the tower and then jumps up
            double a = Math.max(Math.min(z * 1.45, W * 0.3), Math.min(W, H) * 0.17), sx = wide ? bx + a * 1.35 : Math.min(W - a * 0.5, bx + z * 0.6 + a * 0.55), sy = by - a * 0.5, topY = seat(g.n) - z * 0.5; double c = climb < 0 ? 0 : Math.min(1, climb / 0.8), size = a + (Math.min(a, z * 1.7) - a) * c, x = sx + (bx + lean(topY) - sx) * Ease.S(c), yy = sy + (topY - size * 0.47 - sy) * Ease.S(c) - Math.sin(c * Math.PI) * z * 1.5 - (c >= 1 ? Math.abs(Math.sin(t * 6)) * size * 0.1 : 0); if (c <= 0) flat(sx, by, a * 0.36, a * 0.06, "rgba(60,30,60,.22)"); critter(g.e, x, yy - (sway > 0 && c <= 0 ? Math.abs(Math.sin(t * 8)) * a * 0.06 * sway : 0), size, c > 0 || sway > 0.4 ? 1 : 0);
            if (won < 0) lamps(cur + (climb >= 0 ? 1 : 0), TOWERS, area.y + area.h - 2); shelf(); for (int i = 0; i < shelfs.Count; i++) { if (held && i == slotHeld) continue; var q = at(i); ctx.save(); ctx.translate(q.x + (i == wrongAt ? Math.sin(t * 38) * wrong * 8 : 0), q.y); double k = shelfs[i] == next && idle > 3 ? 1 + Math.abs(Math.sin(t * 4)) * 0.07 : 1; ctx.scale(k, k); CountArt.brick(shelfs[i], q.s * 0.72); ctx.restore(); }
            if (held && slotHeld < shelfs.Count) { double q = at(0).s * 0.8; flat(hx + 4, hy + q * 0.56, q * 0.42, q * 0.08, "rgba(43,35,64,.2)"); ctx.save(); ctx.translate(hx, hy); CountArt.brick(shelfs[slotHeld], q); ctx.restore(); }
            else if (idle > 5 && climb < 0 && won < 0) { int i = shelfs.IndexOf(next); if (i >= 0) { var q = at(i); double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(q.x + (bx - q.x) * k, q.y + (seat(next) - q.y) * k); } }
        }
        public override void debug(string a) { if (a.Contains("m")) { plan[0] = (plan[0].e, 10); begin(); } if (a.Contains("+")) { while (next < now.n) { int v = next; tower.Add(new Brk { v = v, x = bx, y = seat(v) }); } deal(); } if (a.Contains("w")) { while (next <= now.n) { int v = next; tower.Add(new Brk { v = v, x = bx, y = seat(v) }); } deal(); climb = 2; } }
    }
}
