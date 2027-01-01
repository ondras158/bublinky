using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Obchod: four little shops. A customer wants a few things, they go into the basket, beep at the till and are paid with coins.</summary>
    public sealed class Shop : FourGames
    {
        static readonly Entry[] GAMES = { E("fruit", "Ovoce", () => new ShopSite("fruit")), E("food", "Potraviny", () => new ShopSite("food")), E("toys", "Hračky", () => new ShopSite("toys")), E("wear", "Oblečení", () => new ShopSite("wear")) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-shopgames";
        protected override string ask => "Co dnes koupíme?";
        protected override void live(string id, double u) => ShopArt.live(id, u);
        protected override void backdrop() { cachedLayer("scene", "countyard", () => { if (!Painted.place("town", 0.4, H * (wide ? 0.4 : 0.19))) CookArt.meadow(); }); Painted.clouds(H * 0.03, Math.min(W, H) * 0.17); }
    }

    /// <summary>A thing that is sold: its picture and the whole sentence of the customer.</summary>
    public sealed class Goods { public string key, want; public Goods(string key, string want) { this.key = key; this.want = want; } }

    public static class ShopArt
    {
        public static readonly Dictionary<string, Goods[]> SHELVES = new Dictionary<string, Goods[]> {
            ["fruit"] = new[] { new Goods("x_apple", "Prosím jablko!"), new Goods("x_banana", "Prosím banán!"), new Goods("x_pear", "Prosím hrušku!"), new Goods("x_strawberry", "Prosím jahodu!"), new Goods("x_cherries", "Prosím třešničky!"), new Goods("x_tomato", "Prosím rajčátko!"), new Goods("x_carrot", "Prosím mrkev!"), new Goods("x_broccoli", "Prosím brokolici!"), new Goods("x_corn", "Prosím kukuřici!") },
            ["food"] = new[] { new Goods("x_bread", "Prosím chleba!"), new Goods("x_milk", "Prosím mléko!"), new Goods("x_cheese", "Prosím sýr!"), new Goods("x_honey", "Prosím med!"), new Goods("x_cookie", "Prosím sušenku!"), new Goods("x_candy", "Prosím bonbón!"), new Goods("p_lolly", "Prosím lízátko!"), new Goods("p_soap", "Prosím mýdlo!") },
            ["toys"] = new[] { new Goods("x_football", "Prosím míč!"), new Goods("x_balloon", "Prosím balónek!"), new Goods("x_kite", "Prosím draka!"), new Goods("x_rocket", "Prosím raketu!"), new Goods("x_tractor", "Prosím traktor!"), new Goods("x_plane", "Prosím letadlo!"), new Goods("x_blocks", "Prosím kostky!"), new Goods("x_bike", "Prosím kolo!") },
            ["wear"] = new[] { new Goods("h_beanie", "Prosím čepici!"), new Goods("w_scarf", "Prosím šálu!"), new Goods("w_glasses", "Prosím brýle!"), new Goods("w_hat", "Prosím klobouk!"), new Goods("w_umbrella", "Prosím deštník!"), new Goods("w_shirt", "Prosím tričko!"), new Goods("w_shoes", "Prosím boty!"), new Goods("w_gumboots", "Prosím holínky!") } };
        static readonly Dictionary<string, string> WHO = new Dictionary<string, string> { ["fruit"] = "🐵", ["food"] = "🐭", ["toys"] = "🐶", ["wear"] = "🐱" };
        /// <summary>The basket with its front wall over the things inside; w wide, standing on (0, 0).</summary>
        public static void basket(double w, IList<Goods> inside, double size)
        {
            double h = w * Painted.ratio("p_cart"); Painted.prop("p_cart", 0, -h, w, 0, 0.5, 0); int n = inside.Count; for (int i = 0; i < n; i++) Painted.fit(inside[i].key, (i - (n - 1) / 2.0) * Math.min(size * 0.62, w * 0.62 / Math.max(1, n)), -h * 0.62 - (i % 2) * size * 0.1, size, (i - (n - 1) / 2.0) * 0.16);
            if (n > 0) Painted.part("p_cart", 0, 0.48, 1, 1, -w / 2, -h * 0.52, w, h * 0.52);
        }
        public static void basketIcon() { line("#4d4468", 8, 40, 56, 52, 26, 76, 26, 88, 56); box(22, 52, 84, 52, 14, "#ff4b4b"); box(16, 48, 96, 14, 7, "#ff7a6b"); for (int i = 0; i < 3; i++) box(38 + i * 20, 72, 9, 22, 4, "#c92f3a"); }
        /// <summary>An animal in front of its shop: things hop into the basket.</summary>
        public static void live(string id, double u)
        {
            flat(0, 82, 104, 104 * 0.17, "rgba(40,70,30,.24)"); double q = u % 4.8; bool full = q > 3.3; double hop = full ? Math.abs(Math.sin((q - 3.3) * 6)) * 14 : 0; critter(WHO[id], -38, 14 - hop, 130, full ? 1 : 0.1);
            var g = SHELVES[id]; int from = (int)(u / 4.8) * 3; var has = new List<Goods>(); for (int i = 0; i < 3; i++) if (q > 1.05 + i * 0.9) has.Add(g[(from + i) % g.Length]); double squash = 0; for (int i = 0; i < 3; i++) { double b = q - 1.05 - i * 0.9; if (b > 0 && b < 0.3) squash = Math.sin(b / 0.3 * Math.PI) * 0.08; }
            ctx.save(); ctx.translate(56, 84); ctx.scale(1 + squash, 1 - squash); basket(92, has, 46); ctx.restore();
            for (int i = 0; i < 3; i++) { double k = (q - 0.45 - i * 0.9) / 0.6; if (k <= 0 || k >= 1) continue; Painted.fit(g[(from + i) % g.Length].key, 56 + (1 - k) * 40, -72 + k * k * 100, 46, (1 - k) * 1.4); }
        }
    }

    /// <summary>One shop: three customers, one after another.</summary>
    public sealed class ShopSite : CountBase
    {
        enum Part { come, pick, scan, pay, bye }
        sealed class It { public Goods g; public int slot; public double x, y, s, fx, fy, fly = -1, shake; public bool held, toBag; }
        static readonly string[] WHO = { "🐻", "🐰", "🐵", "🐶", "🐱", "🐷", "🐘", "🐼", "🦁", "🐭", "🦊", "🐸" };
        const int CUSTOMERS = 3; readonly string kind; Goods[] stock => ShopArt.SHELVES[kind]; readonly List<(string e, List<Goods> want, int coins)> people = new List<(string, List<Goods>, int)>();
        readonly List<It> items = new List<It>(); readonly List<Goods> basket = new List<Goods>(), bag = new List<Goods>(); Part part; int cur, got, beeps, paid, pid = -1, slots = 3; double gy, dp, cx, cs, aw, enter, leave, joy, flash, ring, no, moved, gx, gyy, squash, basketIn, tillIn, clockAt; It held;
        public ShopSite(string kind) { this.kind = kind; }
        (string e, List<Goods> want, int coins) now => people[Math.min(cur, people.Count - 1)]; Goods wish => now.want[Math.min(got, now.want.Count - 1)];
        string question => part == Part.scan ? "Teď to pípni!" : part == Part.pay ? "Ťukni na minci!" : part == Part.bye ? "Děkuju za nákup!" : wish.want;
        public override double show => 6;

        public override void start()
        {
            var who = shuffle(WHO.Where(Painted.can)).ToList(); if (who.Count < CUSTOMERS) who = new List<string> { "🐻", "🐰", "🐵" }; var left = shuffle(stock).ToList();
            for (int i = 0; i < CUSTOMERS; i++) { int n = Math.Min(4, round == 0 ? 2 + (i > 1 ? 1 : 0) : 3 + (i > 1 ? 1 : 0)); if (left.Count < n) left = shuffle(stock).ToList(); people.Add((who[i], left.Take(n).ToList(), 1 + (round == 0 ? i % 2 : i % 3))); left.RemoveRange(0, n); }
            next();
        }
        void next()
        {
            part = Part.come; got = beeps = paid = 0; basket.Clear(); bag.Clear(); items.Clear(); held = null; enter = leave = joy = 0; basketIn = tillIn = 0; slots = round == 0 && cur == 0 ? 3 : 4; layout(); idle = 0;
            after(0.9, () => { tell("Dobrý den!"); var a = ANIMALS.FirstOrDefault(q => q.e == now.e); if (a != null) animalSound(a); }); after(cur == 0 ? 2.5 : 2.2, () => { part = Part.pick; deal(); tell(question); idle = 0; });
        }
        /// <summary>Fills the shelf: what is wanted now is always there.</summary>
        void deal()
        {
            for (int i = 0; i < slots; i++) if (!items.Any(t => t.slot == i && t.fly < 0)) { var o = shuffle(stock.Where(g => !items.Any(t => t.g == g) && !basket.Contains(g) && g != wish)).FirstOrDefault(); if (o != null) put(o, i); }
            if (!items.Any(t => t.g == wish && t.fly < 0)) { int s = (int)(Math.random() * slots); items.RemoveAll(t => t.slot == s && t.fly < 0); put(wish, s); }
        }
        void put(Goods g, int slot) { var p = place(slot, slots); items.Add(new It { g = g, slot = slot, x = p.x, y = p.y }); }
        public override void layout()
        {
            row.layout(); row.cut = wide ? 2 * (W - Build.tray.x) + 24 : 0; double top = row.hy + row.hr * 1.5, h = area.y + area.h - top; cx = wide ? area.cx : W / 2; aw = wide ? Math.min(area.w, h * 2.4) : W - 12; gy = top + h * (wide ? 0.6 : 0.62);
            double s = Math.max(W, Math.max(gy / 0.555, (H - gy) / 0.445)); dp = Math.min(s * 0.138, area.y + area.h - gy); cs = Math.min((gy - top) / 0.84, aw * 0.58); foreach (var t in items) if (t.fly < 0 && !t.held) { var p = place(t.slot, slots); t.x = p.x; t.y = p.y; }
        }
        double tillW => Math.min(aw * 0.29, dp * 1.35); double bagW => Math.min(aw * 0.27, dp * 1.15); double cartW => Math.min(aw * 0.44, dp * 1.6); double size => Math.min(place(0, 4).s * 0.78, 120);
        (double x, double y) till => (cx - aw * 0.34, gy + dp * 0.5); (double x, double y) bagAt => (cx + aw * 0.34, gy + dp * 0.82); double deskY => gy + dp * 0.94;
        (double x, double y) goal(It t) => t.toBag ? (bagAt.x, bagAt.y - bagW * 0.95) : part == Part.pick ? (cx, deskY - cartW * 0.55) : part == Part.scan ? (cx, deskY - cartW * 0.42) : (till.x, till.y - tillW * 0.45);

        static string num(int n) { string s = CountArt.NUM[n]; return char.ToUpper(s[0]) + s.Substring(1) + "!"; }
        void give(It t)
        {
            t.held = false; held = null; pid = -1; idle = 0; if (part == Part.pick && t.g != wish) { t.shake = 1; no = 1; softNo(); tell("Zkus něco jiného."); after(1.7, () => { if (part == Part.pick && idle > 1.2) tell(question); }); return; }
            t.fly = 0; t.fx = t.x; t.fy = t.y;
        }
        void land(It t)
        {
            if (t.toBag) { items.Remove(t); bag.Add(t.g); noise(0.07, 0.1, 900); if (bag.Count == now.want.Count) after(0.5, () => { part = Part.pay; slots = now.coins; for (int i = 0; i < slots; i++) put(null, i); idle = 0; tell("Teď zaplatíme. " + question); }); return; }
            if (part == Part.pick)
            {
                items.Remove(t); basket.Add(t.g); got++; squash = 1; joy = 0.6; buzz(18); sing(got); burst(cx, deskY - cartW * 0.5, "#ffffff", 9, cartW); if (got < now.want.Count) { deal(); after(0.55, () => tell(question)); return; }
                chime(); items.Clear(); got = now.want.Count; tell("Košík je plný!"); after(1.9, () => { part = Part.scan; slots = basket.Count; for (int i = 0; i < slots; i++) put(basket[i], i); basket.Clear(); idle = 0; tell(question); }); return;
            }
            if (part == Part.scan) { beeps++; flash = 1; tone(1318, 0.13, "square", 0.07); tone(1318, 0.13, "sine", 0.16); buzz(20); tell(num(beeps)); var me = t; t.fx = t.x; t.fy = t.y; t.toBag = true; t.fly = -0.25; return; }
            items.Remove(t); paid++; ring = 1; tone(1568, 0.3, "bell", 0.16); tone(2093, 0.5, "bell", 0.14, 0, 0.09); buzz(20); burst(till.x, till.y - tillW * 0.5, "#ffc21a", 12, tillW * 2); tell(num(paid)); if (paid < now.coins) return;
            after(0.9, () => { part = Part.bye; joy = 1; chime(); tell("Děkuju za nákup!"); burst(cx, gy - cs * 0.4, "#ffc21a", 24, cs * 1.2); }); after(3.0, () => { leave = 0.001; if (cur < CUSTOMERS - 1) tell("Na shledanou!"); });
            after(4.4, () => { if (++cur >= CUSTOMERS) { cur = CUSTOMERS - 1; tell("Výborně! Hurá!"); win(); } else next(); });
        }
        public override void update(double dt)
        {
            base.update(dt); clockAt += dt; enter += dt; if (leave > 0) leave += dt; joy = Math.max(0, joy - (part == Part.bye ? 0 : dt)); flash = Math.max(0, flash - dt * 2.5); ring = Math.max(0, ring - dt * 1.6); no = Math.max(0, no - dt * 1.5); squash = Math.max(0, squash - dt * 3);
            basketIn += ((part == Part.pick || part == Part.come ? 1 : 0) - basketIn) * Math.min(1, dt * 8); tillIn += ((part == Part.scan || part == Part.pay || part == Part.bye ? 1 : 0) - tillIn) * Math.min(1, dt * 8);
            foreach (var t in items.ToList())
            {
                t.shake = Math.max(0, t.shake - dt * 2); if (t.fly < 0 && t.toBag) { t.fly = Math.min(0, t.fly + dt); if (t.fly < 0) continue; }
                if (t.fly >= 0) { t.fly += dt * (t.toBag ? 2.4 : 3); double k = Math.min(1, t.fly); var m = goal(t); t.x = t.fx + (m.x - t.fx) * k; t.y = t.fy + (m.y - t.fy) * k - Math.sin(k * Math.PI) * cs * 0.18; t.s = 1 - (part == Part.pay || t.toBag ? k * 0.35 : 0); if (t.fly >= 1) { t.fly = -1; land(t); } continue; }
                if (t.held) { t.s += (1.15 - t.s) * Math.min(1, dt * 12); continue; } var p = place(t.slot, slots); double e = Math.min(1, dt * 9); t.x += (p.x - t.x) * e; t.y += (p.y - t.y) * e; t.s += (1 - t.s) * e;
            }
            if (idle > 9 && won < 0 && part != Part.come && part != Part.bye && items.Count > 0) { idle = 3; tell(question); }
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || held != null) return; if (row.hit(x, y)) { if (part != Part.come) tell(question); return; } var t = items.Where(q => q.fly < 0 && !q.toBag && Math.hypot(q.x - x, q.y - y) < place(0, slots).s * 0.62).OrderBy(q => Math.hypot(q.x - x, q.y - y)).FirstOrDefault();
            if (t == null) { if (Math.hypot(x - cx, y - (gy - cs * 0.35)) < cs * 0.45) { joy = Math.max(joy, 0.7); boingSound(); } return; } if (items.Any(q => q.fly >= 0 || q.toBag)) return; held = t; t.held = true; pid = id; gx = t.x - x; gyy = t.y - y; moved = 0; popSound(520);
        }
        public override void move(double x, double y, int id) { if (held == null || id != pid) return; moved += Math.hypot(x + gx - held.x, y + gyy - held.y); held.x = x + gx; held.y = y + gyy; }
        public override void up(int id) { if (held == null || id != pid) return; var t = held; var m = goal(t); if (moved < 14 || t.y < gy + dp * 1.1 && Math.abs(t.x - m.x) < aw * 0.34) { give(t); return; } t.held = false; held = null; pid = -1; }

        void shopRoom() => cachedLayer("scene", "shop" + Math.round(gy), () => { if (!Painted.place("shop", 0.555, gy)) { vfill(0, 0, W, gy, "#fff1b8", "#ffe08a"); ctx.fillStyle = "#fbeede"; ctx.fillRect(0, gy, W, dp * 0.66); ctx.fillStyle = "#1fbccb"; ctx.fillRect(0, gy + dp * 0.66, W, H); } });
        void person(string e, double x, double s, double hop, double wave, bool carries) { ctx.save(); ctx.beginPath(); ctx.rect(-50, -50, W + 100, gy + 50); ctx.clip(); ctx.translate(x, gy - s * 0.32 - hop); critter(e, 0, 0, s, wave); if (carries) Painted.prop("p_bag", s * 0.34, s * 0.06, s * 0.34); ctx.restore(); }
        void coin(double x, double y, double s) { if (!Painted.fit("r_coin", x, y, s)) { flat(x, y, s / 2, s / 2, "#e09a14"); flat(x, y, s * 0.42, s * 0.42, "#ffc21a"); } }
        public override void draw()
        {
            shopRoom(); if (won >= 0) { finale(); return; }
            double e = Ease.S(Math.min(1, enter / 0.9)), away = leave > 0 ? Ease.S(Math.min(1, leave / 1.2)) : 0, x = cx - (1 - e) * (W * 0.5 + cs) + away * (W * 0.5 + cs), walk = enter < 0.9 || leave > 0 ? Math.abs(Math.sin(clockAt * 12)) * cs * 0.05 : 0, hop = walk + (joy > 0.05 && leave == 0 ? Math.abs(Math.sin(clockAt * 7)) * cs * 0.08 : 0);
            person(now.e, x + Math.sin(t * 34) * no * cs * 0.02, cs, hop, joy > 0.3 ? 1 : 0, part == Part.bye);
            // the till with the number of things on its screen
            double tw = tillW, th = tw * Painted.ratio("p_register"), rk = Math.sin(ring * Math.PI * 3) * ring * 0.05; flat(till.x, till.y, tw * 0.5, tw * 0.06, "rgba(90,60,30,.22)"); ctx.save(); ctx.translate(till.x, till.y); ctx.scale(1 + rk, 1 - rk); Painted.prop("p_register", 0, 0, tw, 0, 0.5, 1); ctx.restore(); int shown = part == Part.pay || part == Part.bye ? now.coins - paid : part == Part.scan ? beeps : 0; if (shown > 0) CountArt.digit(shown, till.x + tw * 0.01, till.y - th * 0.815, th * 0.19, "#2f7a3c");
            // the basket, later the scanner and the bag
            double cw = cartW; if (basketIn > 0.02) { double sq = Math.sin(squash * Math.PI) * 0.07; flat(cx, deskY, cw * 0.42 * basketIn, cw * 0.05, "rgba(90,60,30,.22)"); ctx.save(); ctx.translate(cx, deskY); ctx.scale(basketIn * (1 + sq), basketIn * (1 - sq)); ShopArt.basket(cw, basket, size * 0.82); ctx.restore(); }
            if (tillIn > 0.02)
            {
                if (part == Part.scan) { double sw = cw * 0.86; ctx.save(); ctx.translate(cx, deskY); ctx.scale(tillIn, tillIn); flat(0, 0, sw * 0.48, sw * 0.05, "rgba(90,60,30,.22)"); Painted.prop("p_scanner", 0, 0, sw, 0, 0.5, 1); if (flash > 0) glow(0, -sw * 0.46, sw * 0.6, sw * 0.36, "120,255,140", flash * 0.9); ctx.restore(); }
                if (part != Part.bye) { double bw = bagW * tillIn; flat(bagAt.x, bagAt.y, bw * 0.46, bw * 0.06, "rgba(90,60,30,.22)"); for (int i = Math.max(0, bag.Count - 2); i < bag.Count; i++) Painted.fit(bag[i].key, bagAt.x + (i % 2 == 0 ? -1 : 1) * bw * 0.18, bagAt.y - bw * 0.98, bw * 0.55, (i % 2 == 0 ? -1 : 1) * 0.15); double bh = bw * Painted.ratio("p_bag"); if (bag.Count == 0) Painted.prop("p_bag", bagAt.x, bagAt.y, bw, 0, 0.5, 1); else Painted.part("p_bag", 0, 0.3, 1, 1, bagAt.x - bw / 2, bagAt.y - bh * 0.7, bw, bh * 0.7); }
            }
            // what is still wanted
            if (part == Part.pick || part == Part.come && enter > 1.9)
            {
                int n = now.want.Count; double q = Math.min(aw * 0.125, (gy - row.bottom) / (n + 0.9)), px = cx + aw * 0.39, y0 = gy - q * 0.75 - (n - 0.5) * q * 1.06; box(px - q * 0.66 - 3, y0 - q * 0.66 - 3, q * 1.32 + 6, (n - 1) * q * 1.06 + q * 1.32 + 6, q * 0.5, "rgba(43,35,64,.16)"); box(px - q * 0.66, y0 - q * 0.66, q * 1.32, (n - 1) * q * 1.06 + q * 1.32, q * 0.46, "#fffdf7");
                for (int i = 0; i < n; i++) { double y = y0 + i * q * 1.06; bool has = i < got, me = i == got && part == Part.pick; if (me) flat(px, y, q * 0.58, q * 0.58, "#ffeeb0"); ctx.globalAlpha = has ? 0.35 : 1; Painted.fit(now.want[i].key, px, y, q * (me ? 0.92 + Math.sin(t * 5) * 0.05 : 0.78)); ctx.globalAlpha = 1; if (has) tick(px + q * 0.1, y, q * 0.3); }
            }
            row.draw(part == Part.come ? "Dobrý den!" : question, false, 0.62, d => { if (part == Part.pay) coin(0, 0, d * 2); else if (part == Part.scan) Painted.fit("p_scanner", 0, 0, d * 2.1); else if (part == Part.pick) Painted.fit(wish.key, 0, 0, d * 2.1); else if (part == Part.bye) Painted.fit("p_bag", 0, 0, d * 2.1); else Painted.fit("i_shop", 0, 0, d * 2.1); });
            lamps(cur, CUSTOMERS, area.y + area.h - 8); shelf(); double z = Math.min(size * 1.05, place(0, slots).s * 0.8);
            foreach (var t in items.OrderBy(i => i.held || i.fly >= 0 || i.toBag ? 1 : 0)) { double g = z * Math.max(0.05, t.s), sx = Math.sin(clockAt * 38) * t.shake * 7; if (t.held) flat(t.x + 4, t.y + g * 0.46, g * 0.34, g * 0.08, "rgba(43,35,64,.2)"); double bob = t.held || t.fly >= 0 || t.toBag ? 0 : Math.sin(G.t * 2.4 + t.slot) * 2; if (t.g == null) coin(t.x + sx, t.y + bob, g * 0.86); else Painted.fit(t.g.key, t.x + sx, t.y + bob, g); }
            if (idle > 4.5 && held == null && items.Count > 0 && !items.Any(i => i.fly >= 0 || i.toBag)) { var f = part == Part.pick ? items.FirstOrDefault(i => i.g == wish) : items[0]; if (f != null) { var m = goal(f); double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(f.x + (m.x - f.x) * k, f.y + (m.y - f.y) * k); } }
        }
        static void tick(double x, double y, double r) { foreach (var (w, c) in new[] { (0.62, "#ffffff"), (0.36, "#3cae4e") }) { ctx.beginPath(); ctx.moveTo(x - r * 0.9, y); ctx.lineTo(x - r * 0.2, y + r * 0.7); ctx.lineTo(x + r, y - r * 0.8); ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.lineWidth = r * w; ctx.strokeStyle = c; ctx.stroke(); } }
        void finale()
        {
            double z = Math.min(aw / 2.6, cs); foreach (int i in new[] { 0, 2, 1 }) { double g = easeBack(Math.max(0, Math.min(1, won * 2 - i * 0.2))); if (g <= 0) continue; person(people[i].e, cx + (i - 1) * aw * 0.33, z * g, Math.abs(Math.sin(t * 5 + i)) * z * 0.12, 1, true); } row.draw("Výborně! Hurá!", true, 0.62, d => Painted.fit("i_shop", 0, 0, d * 2.1));
        }
        /// <summary>1…4 = the steps, w = the end, + = half done.</summary>
        public override void debug(string a)
        {
            enter = 9; basketIn = 1; var me = now; void clear() { items.Clear(); basket.Clear(); bag.Clear(); } part = Part.pick; deal(); if (a.Contains("+")) { basket.Add(wish); items.RemoveAll(i => i.g == wish); got = 1; deal(); }
            if (a.Contains("s")) { clear(); part = Part.scan; slots = me.want.Count; for (int i = 0; i < slots; i++) put(me.want[i], i); tillIn = 1; basketIn = 0; if (a.Contains("+")) { bag.Add(items[0].g); items.RemoveAt(0); beeps = 1; flash = 0.8; } } if (a.Contains("c")) { clear(); bag.AddRange(me.want); part = Part.pay; slots = me.coins; for (int i = 0; i < slots; i++) put(null, i); tillIn = 1; basketIn = 0; }
            if (a.Contains("b")) { clear(); part = Part.bye; joy = 1; tillIn = 1; basketIn = 0; } foreach (var i in items) i.s = 1; if (a.Contains("w")) won = 1;
        }
    }
}
