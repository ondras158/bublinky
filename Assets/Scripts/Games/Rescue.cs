using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Záchranáři: the fire engine puts out a fire, a ladder for the kitten, a policeman stops the cars, the ambulance drives to the hospital.</summary>
    public sealed class Rescue : FourGames
    {
        static readonly Entry[] GAMES = { E("fire", "Hasiči", () => new FireSite()), E("tree", "Kočička", () => new TreeSite()), E("police", "Policie", () => new PoliceSite()), E("amb", "Sanitka", () => new AmbulanceSite()) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-rescuegames";
        protected override string ask => "Komu pomůžeme?";
        protected override void live(string id, double u) => RescueArt.live(id, u);
        protected override void backdrop() { cachedLayer("scene", "countyard", () => { if (!Painted.place("town", 0.4, H * (wide ? 0.4 : 0.19))) CookArt.meadow(); }); Painted.clouds(H * 0.03, Math.min(W, H) * 0.17); }
    }

    public static class RescueArt
    {
        /// <summary>Whatever is drawn inside wears this hat.</summary>
        public static void crew(string hat, Action a, string style = "day") { string h = Toon.hatNow, s = Toon.style; Toon.hatNow = hat; Toon.style = style; a(); Toon.hatNow = h; Toon.style = s; }
        /// <summary>A rescue car standing on the ground, L long; flip = it looks to the left.</summary>
        public static void car(string kind, string driver, double x, double ground, double L, double spin, bool lights, bool flip = false, double rot = 0)
        {
            string hat = kind == "fire" ? "fire" : kind == "police" ? "police" : null; ctx.save(); ctx.translate(x, ground); if (flip) ctx.scale(-1, 1); crew(hat, () => ToonCar.draw(kind, ToonCar.COLORS[ToonCar.FIRST[Math.max(0, Array.IndexOf(ToonCar.KINDS, kind))]], driver, 0, 0, L, spin, lights, rot), kind == "fire" ? "work" : Toon.style); ctx.restore();
        }
        public static void officer(string e, double x, double y, double s, bool stop)
        {
            double up = stop ? 1 : 0.15; crew("police", () => critter(e, x, y, s, up)); double w = s * 0.34, h = w * Painted.ratio("p_stop"); ctx.save(); ctx.translate(x + s * 0.37, y + s * (stop ? -0.12 : 0.3)); ctx.rotate(stop ? 0.06 + Math.sin(t * 6) * 0.05 : 0.5); Painted.prop("p_stop", 0, 0, w, 0, 0.5, 0.92); ctx.restore();
        }
        /// <summary>A flame with a face; k = how much of it is left.</summary>
        public static void flame(double x, double y, double s, double k, double seed)
        {
            if (k <= 0) return; bool low = k < 0.55; string key = low ? "p_flameB" : "p_flameA"; double w = s * (low ? 0.62 : 0.84) * (0.55 + 0.45 * k), f = Math.sin(t * 9 + seed * 3) * 0.05; glow(x, y - s * 0.35, s * 0.62, s * 0.62, "255,190,60", 0.35 * k); ctx.save(); ctx.translate(x, y); ctx.transform(1, 0, Math.sin(t * 5 + seed) * 0.07, 1, 0, 0); ctx.scale(1 - f, 1 + f); if (!Painted.prop(key, 0, 0, w, 0, 0.5, 1)) ball(0, -w * 0.5, w * 0.4, w * 0.5, "#ffe45c", "#ff9a1f", "#ff5a2e"); ctx.restore();
        }
        /// <summary>Water in an arc from (x0, y0) to (x1, y1).</summary>
        public static void water(double x0, double y0, double x1, double y1, double r, double k)
        {
            const int N = 26; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < N; i++) { double q = (i + t * 16 % 1) / N; if (q > k) break; double x = x0 + (x1 - x0) * q, y = y0 + (y1 - y0) * q - Math.sin(q * Math.PI) * Math.abs(x1 - x0) * 0.2, z = r * (0.6 + q * 0.7) + Math.sin(i * 2.1 + t * 20) * r * 0.1; if (pass == 0) flat(x, y, z * 1.25, z * 1.25, "#3aa4ee"); else flat(x - z * 0.15, y - z * 0.2, z * 0.8, z * 0.8, "#a9e2ff"); }
            if (k >= 1) for (int i = 0; i < 7; i++) { double a = i * 0.9 + t * 3, q = (t * 2.6 + i * 0.37) % 1; flat(x1 + Math.cos(a) * r * 3.4 * q, y1 + Math.sin(a) * r * 2.6 * q, r * (1 - q) * 0.7, r * (1 - q) * 0.7, "#cdefff"); }
        }
        public static void ladder(double x, double foot, double w, double len) { double full = w * Painted.ratio("p_ladder"), y = foot; while (len > 1) { double h = Math.min(len, full * 0.985); Painted.part("p_ladder", 0, 0.005, 1, 0.005 + 0.985 * h / (full * 0.985), x - w / 2, foot - len, w, h); foot -= 0; len -= h; } }
        public static void live(string id, double u)
        {
            flat(0, 82, 104, 104 * 0.17, "rgba(40,70,30,.24)");
            switch (id)
            {
                case "fire": { double q = u % 4.6, left = 1 - Ease.S(Math.max(0, Math.min(1, (q - 1.4) / 1.8))); Painted.standing("t_h1", 46, 84, 142); flame(50, 10, 62, left, 1); car("fire", "🐶", -44, 92, 104, 0, true); if (q > 1.2 && q < 3.3) water(-34, 24, 50, -14, 4.2, Math.min(1, (q - 1.2) * 4)); break; }
                case "tree": { double q = u % 5, up = Ease.S(Math.min(1, q / 1.4)), dn = Ease.S(Math.max(0, Math.min(1, (q - 2.2) / 1.2))); Painted.standing("t_tree", 14, 84, 170); ladder(-10, 60, 25, 92 * up); critter("🐱", 12 - 22 * Math.min(1, dn * 5), -46 + dn * 82, 62, dn > 0 ? 1 : 0.2 + Math.abs(Math.sin(t * 3)) * 0.3); car("fire", null, -34, 92, 92, 0, true); break; }
                case "police": { double q = u % 4.4; bool stop = q > 1.4; double x = stop ? -150 + 76 * Ease.S(Math.min(1, (q - 1.4) / 0.5)) : -150 + q / 1.4 * 320; box(-106, 56, 212, 32, 12, "#8d93a8"); for (int i = 0; i < 6; i++) box(-96 + i * 36, 70, 18, 4, 2, "#ffffff"); ctx.save(); ctx.beginPath(); ctx.rect(-106, -60, 212, 160); ctx.clip(); ToonCar.draw("race", ToonCar.COLORS[2], "🐰", x, 84, 74, u * 5); ctx.restore(); officer("🐻", 42, 12, 128, stop); break; }
                default: { double q = u % 5, x = -50 + Math.sin(u * 1.1) * 8; Painted.standing("t_hospital", 50, 78, 118); Painted.clouds(-9999, 1); car("ambulance", "🐼", x, 92 - Math.abs(Math.sin(u * 7)) * 1.6, 116, u * 4, true); break; }
            }
        }
    }

    /// <summary>What the rescue games share: the whole screen below the question, a number of jobs, one finger.</summary>
    public abstract class RescueSite : CountBase
    {
        protected int turn, pid = -1; protected double cx, top, bot, px, py, turnT; protected virtual int TURNS => 3; protected bool busy; protected abstract string question { get; }
        public override double show => 6;
        public override void layout() { row.layout(); cx = W / 2; top = row.hy + row.hr * 1.6; bot = H - SAFE_B; place(); }
        protected abstract void place(); protected abstract void next(); protected virtual void stop() { }
        public override void start() { layout(); next(); layout(); }
        public override void update(double dt) { base.update(dt); turnT += dt; if (idle > 9 && won < 0 && !busy) { idle = 3; tell(question); } }
        public override void down(double x, double y, int id) { if (won >= 0 || pid >= 0) return; if (row.hit(x, y)) { if (!busy) tell(question); return; } pid = id; px = x; py = y; touch(x, y); }
        protected virtual void touch(double x, double y) { }
        public override void move(double x, double y, int id) { if (id == pid) { px = x; py = y; idle = Math.min(idle, 3); } }
        public override void up(int id) { if (id != pid) return; pid = -1; stop(); }
        protected void done(string say, double wait = 2.6) { busy = true; idle = 0; chime(); tell(say); after(wait, () => { if (++turn >= TURNS) { turn = TURNS - 1; tell("Zachránili jsme všechny! Hurá!"); win(); } else { next(); layout(); } }); }
        protected void progress() => lamps(Math.Min(TURNS, turn + (won >= 0 ? 1 : 0)), TURNS, bot - 14);
        protected static void shadow(double x, double y, double w) => flat(x, y, w, w * 0.16, "rgba(40,60,40,.24)");
        /// <summary>Everybody saved so far with the crew, dancing.</summary>
        protected void party(IList<string> who, double y, double size, string hat = null) { int n = who.Count; double z = Math.min(size, (W - 16) / Math.max(1, n) * 1.05); for (int i = 0; i < n; i++) { double g = easeBack(Math.max(0, Math.min(1, won * 2 - i * 0.14))), x = cx + (i - (n - 1) / 2.0) * Math.min(z * 0.95, (W - z) / Math.max(1, n - 1)); if (g <= 0) continue; shadow(x, y, z * 0.3); if (i == 0 && hat != null) RescueArt.crew(hat, () => critter(who[0], x, y - z * 0.5 * g - Math.abs(Math.sin(t * 5)) * z * 0.12, z * g, 1)); else critter(who[i], x, y - z * 0.5 * g - Math.abs(Math.sin(t * 5 + i)) * z * 0.12, z * g, 1); } }
    }

    /// <summary>Hold a finger: water flies there and the little flames go out one by one.</summary>
    public sealed class FireSite : RescueSite
    {
        sealed class Fl { public double u, v, hp = 1, seed, puff = -1; }
        static readonly string[] CREW = { "🐶", "🦊", "🐵" }, HOMES = { "t_h0", "t_h1", "t_h2", "t_h3", "t_school" }; static readonly (string id, double line)[] PLACES = { ("town", 0.42), ("meadow", 0.36), ("forest", 0.42), ("winter", 0.42), ("town", 0.42) };
        static readonly (double u, double v)[] SPOTS = { (-0.3, 0.3), (0.28, 0.28), (0, 0.5), (-0.2, 0.66), (0.22, 0.68), (0.02, 0.14), (0.02, 0.9) };
        readonly List<Fl> fire = new List<Fl>(); List<string> homes, folk; List<int> spots; List<(string id, double line)> places; double gy, L, hs, hw, hx, truck, truckTo, spray, ax, ay, splash, joy; int outN; bool leaving; string home => homes[turn % homes.Count] + (where.id == "winter" ? "W" : ""); (string id, double line) where => places[turn % places.Count];
        protected override string question => "Podrž prst a stříkej!";
        public override void start() { homes = shuffle(HOMES).ToList(); places = new List<(string, double)> { PLACES[0] }; places.AddRange(shuffle(PLACES.Skip(1)).ToList()); folk = shuffle(new[] { "🐰", "🐻", "🐷", "🐭", "🐼", "🐱", "🐘", "🐸" }).Where(Painted.can).ToList(); if (folk.Count < 6) folk = new List<string> { "🐰", "🐻", "🐷", "🐰", "🐻", "🐷" }; base.start(); }
        protected override void place()
        {
            gy = bot - (bot - top) * (wide ? 0.12 : 0.15); double r = Painted.ratio(homes == null ? "t_h0" : home); hw = Math.min(wide ? W * 0.4 : W * 0.74, (gy - top) * (wide ? 0.9 : 0.66) / r); hs = hw * r; L = Math.min(wide ? W * 0.27 : W * 0.5, (gy - top) * 0.5); hx = wide ? W * 0.62 : W * 0.6; truckTo = wide ? W * 0.23 : L * 0.56;
        }
        double house => gy - (wide ? (bot - top) * 0.05 : (bot - top) * 0.13);
        (double x, double y) at(Fl f) => (hx + f.u * hw, house - f.v * hs + fs * 0.35); double fs => Math.min(hs * 0.36, hw * 0.38);
        protected override void next()
        {
            busy = true; leaving = false; joy = 0; outN = 0; turnT = 0; truck = -W * 0.4; fire.Clear(); spots = shuffle(Enumerable.Range(0, SPOTS.Length)).Take(Math.Min(SPOTS.Length, 3 + turn + round)).ToList(); foreach (int i in spots) fire.Add(new Fl { u = SPOTS[i].u, v = SPOTS[i].v, seed = i }); place();
            playReal("siren", 0.55); tell(turn == 0 ? "Hoří! Rychle, hasiči!" : "Hoří další domeček!"); after(2.4, () => { busy = false; idle = 0; tell(question); });
        }
        public override void update(double dt)
        {
            base.update(dt); if (leaving) truck += dt * W * 0.9; else truck += (truckTo - truck) * Math.min(1, dt * 2.4); joy = Math.max(0, joy - dt); bool on = pid >= 0 && !busy; spray = on ? Math.min(1, spray + dt * 4) : 0; if (ax == 0) { ax = px; ay = py; } ax += (px - ax) * Math.min(1, dt * 14); ay += (py - ay) * Math.min(1, dt * 14);
            foreach (var f in fire) if (f.puff >= 0) f.puff += dt; if (!on) { return; } idle = 0; splash -= dt; if (splash < 0) { splash = 0.14; noise(0.22, 0.07, 1500 + rand(0, 900)); } if (spray < 1) return;
            foreach (var f in fire) { if (f.hp <= 0) continue; var (x, y) = at(f); if (Math.hypot(ax - x, ay - (y - fs * 0.35)) > fs * 0.72) continue; f.hp -= dt * 1.05; if (f.hp > 0) continue; f.hp = 0; f.puff = 0; outN++; buzz(20); noise(0.5, 0.2, 2600); sing(outN); burst(x, y - fs * 0.3, "#bfe6ff", 14, fs * 2.4); }
            if (outN == fire.Count) { busy = true; joy = 9; after(0.5, () => done(turn == TURNS - 1 ? "Oheň zhasl! Děkujeme, hasiči!" : "Oheň zhasl!", 2.8)); after(2.1, () => { if (turn < TURNS - 1) leaving = true; }); }
        }
        protected override void touch(double x, double y) { ax = x; ay = y; if (busy) popSound(480); }
        public override void draw()
        {
            cachedLayer("scene", "fire" + where.id + Math.round(house), () => { if (!Painted.place(where.id, where.line, house - hs * 0.16)) CookArt.meadow(); }); shadow(hx, house, hw * 0.52); if (!Painted.prop(home, hx, house, hw, 0, 0.5, 0.985)) box(hx - hw * 0.4, house - hs * 0.7, hw * 0.8, hs * 0.7, 10, "#ffb0a0");
            if (won < 0) for (int i = 0; i < 2; i++) { double z = L * 0.42, x = hx + hw * 0.5 * (wide ? 1.05 : 0.62) - i * z * 0.72 + (wide ? z * 0.5 : 0), y = gy + (wide ? 0 : z * 0.1), hop = joy > 0 ? Math.abs(Math.sin(t * 6 + i)) * z * 0.14 : 0, sh = joy > 0 ? 0 : Math.sin(t * 20 + i) * z * 0.006; shadow(x, y, z * 0.3); critter(folk[(turn * 2 + i) % folk.Count], x + sh, y - z * 0.5 - hop, z, joy > 0 ? 1 : 0.25 + Math.sin(t * 9 + i) * 0.08); }
            foreach (var f in fire.OrderByDescending(f => f.v)) { var (x, y) = at(f); RescueArt.flame(x, y, fs, f.hp, f.seed); if (f.puff >= 0 && f.puff < 1.1) for (int i = 0; i < 4; i++) { double k = f.puff / 1.1, r = fs * (0.14 + k * 0.16); flat(x + Math.sin(i * 2.4 + k * 2) * fs * 0.22, y - fs * (0.3 + k * 0.8 + i * 0.05), r, r, $"rgba(255,255,255,{(0.75 * (1 - k)).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"); } }
            shadow(truck, gy, L * 0.5); double nx = truck + L * 0.02, ny = gy - L * 0.66; RescueArt.car("fire", CREW[round % 3], truck, gy, L, truck * 0.04, turnT < 2.6 || leaving); if (spray > 0) RescueArt.water(nx, ny, ax, ay, Math.max(4, L * 0.032), spray);
            if (won < 0) { double a = spray > 0 ? Math.atan2(ay - ny - Math.abs(ax - nx) * 0.6, ax - nx) : -0.7; ctx.save(); ctx.translate(nx, ny); flat(0, L * 0.05, L * 0.06, L * 0.06, "#8a2a2a"); ctx.rotate(a); box(-L * 0.05, -L * 0.035, L * 0.19, L * 0.07, L * 0.03, "#ffc21a"); box(L * 0.1, -L * 0.045, L * 0.05, L * 0.09, L * 0.02, "#e09a14"); ctx.restore(); }
            if (won >= 0) party(new[] { CREW[round % 3] }.Concat(folk.Take(Math.Min(4, TURNS * 2))).ToList(), gy + (bot - gy) * 0.3, Math.min(W * 0.26, (gy - top) * 0.34), "fire");
            row.draw(busy && won < 0 && turnT < 3 ? "Hoří! Rychle, hasiči!" : question, won >= 0, 0.62, d => Painted.fit(busy ? "h_fire" : "p_drop", 0, 0, d * 2.1)); progress();
            if (!busy && idle > 3 && pid < 0) { var f = fire.FirstOrDefault(q => q.hp > 0); if (f != null) { var (x, y) = at(f); Bus.tapHand(x, y - fs * 0.3); } }
        }
        public override void debug(string a) { foreach (char c in a) { if (char.IsDigit(c)) { turn = Math.Min(TURNS - 1, c - '0'); next(); layout(); } } truck = truckTo; turnT = 9; busy = false; if (a.Contains("s")) { pid = 77; var (x, y) = at(fire[0]); px = ax = x; py = ay = y - fs * 0.3; spray = 1; fire[0].hp = 0.4; } if (a.Contains("o")) { foreach (var f in fire) { f.hp = 0; f.puff = 0.4; } busy = true; joy = 9; } if (a.Contains("w")) { foreach (var f in fire) f.hp = 0; won = 1; } }
    }

    /// <summary>Somebody cannot get down from a tree: drive the engine there, pull the ladder up, down they slide.</summary>
    public sealed class TreeSite : RescueSite
    {
        static readonly (string e, string say)[] WHO = { ("🐱", "Kočička neumí slézt ze stromu!"), ("🐿️", "Veverka neumí slézt ze stromu!"), ("🐥", "Kuřátko neumí slézt ze stromu!"), ("🐨", "Koala neumí slézt ze stromu!") };
        static readonly (string id, double line, string[] trees)[] PLACES = { ("meadow", 0.36, new[] { "t_tree", "t_apple" }), ("forest", 0.42, new[] { "t_fir", "t_tree" }), ("town", 0.42, new[] { "t_treeA", "t_appleA" }), ("winter", 0.42, new[] { "t_firW", "t_treeW" }) };
        static readonly string[] PALS = { "🐻", "🐰", "🐭", "🐷" };
        List<(string e, string say)> who; List<int> places; string tree = "t_tree"; double gy, L, ht, tx, truck, len, slide = -1, hop = -1, grabX, grabY, was, tick, glad; bool there; (string id, double line, string[] trees) where => PLACES[places[turn % places.Count]];
        protected override string question => there ? "Vytáhni žebřík nahoru!" : "Dovez auto ke stromu!";
        public override void start() { who = new List<(string, string)> { WHO[0] }; who.AddRange(shuffle(WHO.Skip(1)).Where(w => Painted.can(w.e)).ToList()); while (who.Count < 3) who.Add(WHO[0]); places = shuffle(Enumerable.Range(0, PLACES.Length)).ToList(); base.start(); }
        protected override void place() { gy = bot - (bot - top) * 0.14; ht = (gy - top) * 0.98; L = Math.min(wide ? W * 0.26 : W * 0.5, ht * 0.5); tx = wide ? W * 0.62 : W * 0.57; if (there) truck = goal; }
        double goal => tx - L * 0.12; double lx => truck - L * 0.12; double foot => gy - L * 0.5; double seat => gy - ht * 0.6; double full => foot - seat - az * 0.1; double az => Math.min(ht * 0.27, W * 0.34); double lw => L * 0.24;
        protected override void next()
        {
            busy = true; there = false; len = 0; slide = hop = -1; glad = 0; turnT = 0; tree = pick(where.trees); place(); truck = turn == 0 ? -L : L * 0.55; playReal("siren", 0.5); var a = ANIMALS.FirstOrDefault(q => q.e == who[turn].e); after(0.5, () => tell(who[turn].say)); after(1.0, () => { if (a != null) animalSound(a); });
            after(3.4, () => { busy = false; idle = 0; if (turn == 0) there = true; tell(question); });
        }
        protected override void touch(double x, double y) { if (busy) return; idle = 0; grabX = truck - x; grabY = y; was = len; if (there) { len = Math.min(1, len + 0.06); was = len; popSound(500); } }
        public override void move(double x, double y, int id)
        {
            if (id != pid || busy) { base.move(x, y, id); return; } base.move(x, y, id); idle = 0;
            if (!there) { truck = Math.max(L * 0.5, Math.min(goal, x + grabX)); if (truck > goal - L * 0.06) { there = true; truck = goal; pid = -1; Bus.hiss(); chime(); tell(question); } return; }
            double k = Math.max(len, Math.min(1, was + (grabY - y) / Math.max(60, full * 0.9))); if ((int)(k * 9) > (int)(len * 9)) { sing(1 + (int)(k * 9)); buzz(8); } len = k; if (len < 0.985) return;
            len = 1; busy = true; pid = -1; chime(); tell("Výborně!"); after(0.7, () => { slide = 0; tone(900, 1.1, "sine", 0.16, 260); });
        }
        public override void update(double dt)
        {
            base.update(dt); if (turn == 0 && !there) truck += (goal - truck) * Math.min(1, dt * 1.8); tick += dt; if (slide >= 0 && slide < 1) { slide = Math.min(1, slide + dt / 1.1); if (slide >= 1) { hop = 0; boingSound(); } } if (hop >= 0 && hop < 1) { hop = Math.min(1, hop + dt * 2); if (hop >= 1) { glad = 1; burst(endX, gy - az * 0.5, "#ff7eb6", 16, az * 2); done(turn == TURNS - 1 ? "Je dole, hurá! Děkujeme, hasiči!" : "Je dole, hurá!", 3); } }
        }
        double endX => wide ? W * 0.25 : W * 0.3;
        public override void draw()
        {
            var w = where; cachedLayer("scene", "tree" + w.id + Math.round(gy), () => { if (!Painted.place(w.id, w.line, gy - ht * 0.2)) CookArt.meadow(); }); shadow(tx, gy - 6, ht * 0.2); if (!Painted.standing(tree, tx, gy, ht)) Scenes.tree(tx, gy, ht * 0.4); if (won >= 0) { finale(); return; }
            // the friend who waits below
            double pz = wide ? az * 0.95 : Math.min(az * 0.95, W * 0.26), pxx = wide ? W * 0.84 : W * 0.87, pal = glad > 0 ? endX + az * 0.8 : pxx; shadow(pal, gy, pz * 0.28); critter(PALS[(turn + round) % 4], pal, gy - pz * 0.5 - (glad > 0 ? Math.abs(Math.sin(t * 6)) * pz * 0.14 : 0), pz, glad > 0 || slide >= 0 ? 1 : 0.15);
            if (len > 0) RescueArt.ladder(lx, foot, lw, full * Ease.S(len) + lw * 0.4); shadow(truck, gy + 2, L * 0.5); RescueArt.car("fire", "🐶", truck, gy + 4, L, truck * 0.04, turnT < 3 && turn == 0 || !there);
            double x, y; if (hop >= 0) { double k = hop; x = lx + (endX - lx) * k; y = foot - az * 0.4 + (gy - az * 0.5 - foot + az * 0.4) * k - Math.sin(k * Math.PI) * az * 0.5; if (glad > 0) { shadow(x, gy, az * 0.28); y -= Math.abs(Math.sin(t * 6 + 1)) * az * 0.14; } } else if (slide >= 0) { double k = Ease.S(slide); x = tx + (lx - tx) * Math.min(1, slide * 4); y = seat + (foot - az * 0.4 - seat) * k; } else { x = tx + Math.sin(tick * 2) * az * 0.015; y = seat; }
            critter(who[turn].e, x, y, az, hop >= 0 || slide >= 0 ? 1 : 0.12 + Math.abs(Math.sin(t * 2.4)) * 0.2);
            row.draw(busy && !there ? who[turn].say : question, false, 0.62, d => Painted.fit(busy && !there ? "h_fire" : there ? "p_ladder" : "v_fire0", 0, 0, d * 2.1)); progress();
            if (!busy && idle > 2.5) { double k = Ease.S(idle % 2.2 / 1.4); if (there) BuildArt.hand(lx + lw, foot - full * len - k * full * (1 - len) * 0.8); else BuildArt.hand(truck + (goal - truck) * k, gy - L * 0.2); }
        }
        void finale() { RescueArt.car("fire", null, wide ? W * 0.2 : W * 0.3, gy - ht * 0.06, L * 0.9, 0, true); party(new[] { "🐶" }.Concat(who.Take(TURNS).Select(q => q.e)).ToList(), gy + (bot - gy) * 0.3, Math.min(W * 0.3, ht * 0.36), "fire"); row.draw("", true, 0.62, d => Painted.fit("h_fire", 0, 0, d * 2.1)); progress(); }
        public override void debug(string a) { foreach (char c in a) if (char.IsDigit(c)) { turn = Math.Min(TURNS - 1, c - '0'); next(); layout(); } busy = false; turnT = 9; if (turn == 0 || a.Contains("t")) { there = true; truck = goal; } if (a.Contains("t")) len = 0.5; if (a.Contains("l")) { there = true; truck = goal; len = 1; slide = 0.5; busy = true; } if (a.Contains("g")) { there = true; truck = goal; len = slide = hop = glad = 1; busy = true; } if (a.Contains("w")) won = 1; }
    }

    /// <summary>Tap the policeman: the cars stop, the animals cross, and then the cars may go again.</summary>
    public sealed class PoliceSite : RescueSite
    {
        sealed class Car { public string kind, col, e; public double x, v; public int lane; }
        sealed class Kid { public string e; public double k = -1, dx, z; }
        static readonly string[][] GROUPS = { new[] { "🦆", "🐥", "🐥" }, new[] { "🐰", "🐶" }, new[] { "🐘", "🐭" }, new[] { "🐔", "🐥", "🐥" }, new[] { "🐷", "🐑", "🐐" }, new[] { "🦔", "🐸" }, new[] { "🐧", "🐧", "🐧" }, new[] { "🐢" } };
        readonly List<Car> cars = new List<Car>(); readonly List<Kid> kids = new List<Kid>(); readonly List<string> over = new List<string>(); List<string[]> groups; double ry, rh, L, oz, ox, oy, born, press; bool stopped, walked; int kinds;
        protected override int TURNS => 4; protected override string question => walked ? "Cesta je volná, auta můžou jet!" : stopped ? "Přecházejí." : "Ťukni na policistu a zastav auta!";
        public override void start() { groups = shuffle(GROUPS).ToList(); base.start(); for (int i = 0; i < 4; i++) add(W * (0.1 + i * 0.27), i % 2); }
        protected override void place() { double h = bot - top; rh = h * (wide ? 0.34 : 0.27); ry = top + h * (wide ? 0.5 : 0.47); L = Math.min(rh * 0.78, W * 0.3); oz = Math.min(h * (wide ? 0.34 : 0.25), W * 0.36); ox = Math.min(cx + cw * 0.5 + oz * 0.55, W - oz * 0.58); oy = Math.min(bot - 24 - oz * 0.5, ry + rh * 0.5 + oz * 0.52); }
        double cw => Math.min(W * 0.24, L * 1.5); double lane(int i) => ry + rh * (i == 0 ? -0.06 : 0.44); double kz => Math.min(oz * 0.72, rh * 0.62);
        void add(double x, int l) { string k = ToonCar.KINDS[kinds++ % 6]; cars.Add(new Car { kind = k, col = pick(ToonCar.COLORS), e = pick(new[] { "🐶", "🐱", "🐻", "🐰", "🐵", "🐼", "🦊", "🐷" }), x = x, lane = l, v = W * 0.3 }); }
        protected override void next() { busy = true; stopped = walked = false; kids.Clear(); var g = groups[turn % groups.Count]; for (int i = 0; i < g.Length; i++) kids.Add(new Kid { e = g[i], dx = (i - (g.Length - 1) / 2.0), z = g[i] == "🐥" || g[i] == "🐭" ? 0.72 : g[i] == "🐘" ? 1.15 : 1 }); after(turn == 0 ? 0.9 : 0.4, () => tell("Zvířátka chtějí přejít přes cestu.")); after(turn == 0 ? 3.4 : 2.9, () => { busy = false; idle = 0; tell(question); }); }
        protected override void touch(double x, double y)
        {
            if (Math.hypot(x - ox, y - oy) > oz * 0.72) { foreach (var c in cars) if (Math.abs(x - c.x) < L * 0.5 && Math.abs(y - lane(c.lane) + L * 0.3) < L * 0.4) { if (!playReal("horn", 0.45)) Bus.honk(); return; } return; }
            press = 1; if (busy) { popSound(480); return; } idle = 0; tone(2350, 0.28, "sine", 0.12, 2500); tone(2350, 0.3, "triangle", 0.06, 2450, 0.05); buzz(25); busy = true;
            if (!stopped) { stopped = true; tell("Auta stojí."); return; }
            stopped = false; if (!playReal("horn", 0.4)) Bus.honk(); foreach (var k in kids) over.Add(k.e); done(turn == TURNS - 1 ? "Děkujeme, policisto!" : "Výborně!", 2.4);
        }
        bool clear => cars.All(c => Math.abs(c.x - cx) > cw * 0.5 + L * 0.5 || c.v == 0);
        public override void update(double dt)
        {
            base.update(dt); press = Math.max(0, press - dt * 3); double vmax = Math.min(W * 0.34, L * 2.1); born -= dt; if (born < 0) { born = rand(1.3, 2.2); int l = (int)(Math.random() * 2); double x0 = l == 1 ? -L : W + L; if (!cars.Any(c => c.lane == l && Math.abs(c.x - x0) < L * 1.7) && cars.Count < 9) add(x0, l); }
            foreach (var c in cars)
            {
                double dir = c.lane == 1 ? 1 : -1, gap = 1e9, line = cx - dir * (cw * 0.5 + L * 0.62), d = (line - c.x) * dir; if (stopped && d > -L * 0.25) gap = d; foreach (var o in cars) if (o != c && o.lane == c.lane && (o.x - c.x) * dir > 0) gap = Math.Min(gap, (o.x - c.x) * dir - L * 1.16);
                double want = gap < L * 1.4 ? Math.max(0, vmax * gap / (L * 1.4)) : vmax; c.v += (want - c.v) * Math.min(1, dt * 6); if (gap < 2 && c.v < 14 || c.v < 2) c.v = gap < L * 0.1 ? 0 : c.v; c.x += dir * c.v * dt;
            }
            cars.RemoveAll(c => c.x < -L * 2.2 || c.x > W + L * 2.2); if (!stopped || walked) return;
            if (kids[0].k < 0 && clear && turnWait(dt)) { for (int i = 0; i < kids.Count; i++) kids[i].k = -i * 0.28; tell("Přecházejí."); }
            if (kids[0].k > -0.5 && kids.Any(k => k.k > -1)) { bool all = true; for (int i = 0; i < kids.Count; i++) { var k = kids[i]; if (go < 0) break; int a = (int)(k.k * 8); k.k = Math.min(1, k.k + dt / 2.6); if (i == 0 && (int)(k.k * 8) != a && k.k > 0) popSound(420 + 60 * (a % 2)); if (k.k < 1) all = false; } if (go >= 0 && all) { walked = true; go = -1; idle = 0; busy = false; chime(); tell(question); } }
        }
        double go = -1, waitT; bool turnWait(double dt) { waitT += dt; if (waitT < 0.9) return false; waitT = 0; go = 0; return true; }
        public override void draw()
        {
            cachedLayer("scene", "police" + Math.round(ry) + wide, () =>
            {
                if (!Painted.place("town", 0.42, ry - rh * 0.62)) CookArt.meadow(); ctx.fillStyle = "#d9dfee"; ctx.fillRect(0, ry - rh * 0.56, W, rh * 1.12); ctx.fillStyle = "#8d93a8"; ctx.fillRect(0, ry - rh * 0.5, W, rh); ctx.fillStyle = "#9aa0b4"; ctx.fillRect(0, ry - rh * 0.5, W, rh * 0.06);
                for (double x = W / 2 % (rh * 0.5) - rh; x < W; x += rh * 0.5) if (Math.abs(x + rh * 0.13 - cx) > cw * 0.62) box(x, ry - rh * 0.02, rh * 0.26, rh * 0.045, rh * 0.02, "#ffffff"); int n = 6; double sh = rh * 0.94 / n; for (int i = 0; i < n; i++) box(cx - cw / 2, ry - rh * 0.47 + i * sh, cw, sh * 0.56, 5, "#ffffff");
            });
            foreach (var c in cars.Where(c => c.lane == 0)) car(c); var on = kids.Where(k => k.k < 1 || true).OrderBy(k => spot(k).y).ToList(); foreach (var k in on.Where(k => k.k >= 0.45)) kid(k); foreach (var c in cars.Where(c => c.lane == 1)) car(c); foreach (var k in on.Where(k => k.k < 0.45)) kid(k);
            if (won < 0) { shadow(ox, oy + oz * 0.5, oz * 0.3); double b = Math.sin(press * Math.PI) * 0.06, pu = !busy ? 1 + Math.sin(t * 4) * 0.02 : 1; if (!busy) glow(ox, oy, oz * 0.72, oz * 0.72, "255,240,150", 0.35 + Math.sin(t * 4) * 0.12); ctx.save(); ctx.translate(ox, oy + oz * 0.5); ctx.scale((1 + b) * pu, (1 - b) * pu); RescueArt.officer("🐻", 0, -oz * 0.5, oz, stopped); ctx.restore(); }
            else party(new[] { "🐻" }.Concat(over.Distinct().Take(wide ? 7 : 5)).ToList(), bot - 34, Math.min(W * 0.27, (bot - ry - rh * 0.5) * 0.9), "police");
            row.draw(busy && !stopped ? "Zvířátka chtějí přejít přes cestu." : question, won >= 0, 0.62, d => Painted.fit(stopped && !walked ? "p_stop" : "h_police", 0, 0, d * 2.1)); progress(); if (!busy && won < 0 && idle > 2.5) Bus.tapHand(ox, oy);
        }
        (double x, double y) spot(Kid k) { double e = Math.max(0, Math.min(1, k.k)), y0 = Math.min(ry + rh * 0.5 + kz * 0.86, bot - 30), y1 = ry - rh * 0.52; return (cx + k.dx * kz * (0.6 - 0.25 * Math.sin(e * Math.PI)) - Math.max(0, 1 - e * 6) * kz * (wide ? 0.6 : 0.62), y0 + (y1 - y0) * e); }
        void kid(Kid k) { var (x, y) = spot(k); double z = kz * k.z * (1 - Math.max(0, k.k) * 0.14), hop = k.k > 0 && k.k < 1 ? Math.abs(Math.sin(k.k * 26)) * z * 0.1 : k.k >= 1 ? Math.abs(Math.sin(t * 5 + k.dx)) * z * 0.1 : 0; shadow(x, y, z * 0.28); critter(k.e, x, y - z * 0.5 - hop, z, k.k >= 1 ? 1 : 0.2); }
        void car(Car c) { shadow(c.x, lane(c.lane), L * 0.5); ctx.save(); ctx.translate(c.x, lane(c.lane)); if (c.lane == 0) ctx.scale(-1, 1); ToonCar.draw(c.kind, c.col, c.e, 0, 0, L, (c.lane == 1 ? 1 : -1) * c.x * 0.05); ctx.restore(); }
        public override void debug(string a) { foreach (char c in a) if (char.IsDigit(c)) { turn = Math.Min(TURNS - 1, c - '0'); next(); } busy = false; if (a.Contains("s")) { stopped = true; busy = true; cars.Clear(); add(cx - cw * 0.5 - L * 0.64, 1); add(cx + cw * 0.5 + L * 0.64, 0); foreach (var c in cars) c.v = 0; go = 0; for (int i = 0; i < kids.Count; i++) kids[i].k = 0.5 - i * 0.28; } if (a.Contains("w")) { foreach (var g in groups.Take(4)) over.AddRange(g); won = 1; kids.Clear(); } }
    }

    /// <summary>Into the ambulance, along the road with a finger, and in the hospital a plaster.</summary>
    public sealed class AmbulanceSite : RescueSite
    {
        enum Part { load, drive, heal } sealed class St { public double k; public bool got; public double pop; }
        static readonly (double x, double y)[][] ROADS = {
            new[] { (0.08, 0.86), (0.3, 0.84), (0.42, 0.6), (0.24, 0.4), (0.4, 0.17), (0.64, 0.24), (0.68, 0.55), (0.86, 0.62) }, new[] { (0.08, 0.3), (0.28, 0.2), (0.44, 0.42), (0.3, 0.7), (0.5, 0.86), (0.7, 0.66), (0.62, 0.34), (0.86, 0.28) },
            new[] { (0.08, 0.6), (0.24, 0.3), (0.42, 0.24), (0.5, 0.56), (0.62, 0.84), (0.8, 0.74), (0.72, 0.42), (0.88, 0.3) }, new[] { (0.1, 0.18), (0.36, 0.16), (0.56, 0.3), (0.3, 0.5), (0.2, 0.74), (0.46, 0.86), (0.66, 0.66), (0.88, 0.72) } };
        static readonly string[] WHO = { "🐻", "🐰", "🐶", "🐱", "🐵", "🐷", "🦊", "🐼", "🐭", "🐸" };
        List<Pal> who; List<int> roads; readonly List<(double x, double y)> path = new List<(double, double)>(); readonly List<St> stars = new List<St>(); readonly List<(string key, double x, double y, double h)> deco = new List<(string, double, double, double)>(); double[] dist; double length; Part part; double gy, L, sz, strx, stry, into, k, want, rw, car, honk, plx, ply, plh, healed, pz; bool held, flip; int got;
        sealed class Pal { public string e, n; } Pal pet => who[turn % who.Count];
        protected override int TURNS => round == 0 ? 2 : 3; protected override string question => part == Part.load ? "Nalož pacienta do sanitky!" : part == Part.drive ? "Jeď prstem po cestě!" : "Nalep náplast.";
        public override void start() { who = shuffle(WHO).Where(e => Painted.can(e)).Select(e => new Pal { e = e, n = ANIMALS.FirstOrDefault(a => a.e == e)?.n }).Where(p => p.n != null).ToList(); if (who.Count < 3) who = new[] { "🐻", "🐰", "🐶" }.Select(e => new Pal { e = e, n = ANIMALS.FirstOrDefault(a => a.e == e)?.n ?? "" }).ToList(); roads = shuffle(Enumerable.Range(0, ROADS.Length)).ToList(); base.start(); }
        protected override void next() { part = Part.load; into = 0; held = false; k = want = 0; got = 0; healed = -1; busy = true; turnT = 0; flip = false; layout(); strx = homeX; stry = gy; car = 1; playReal("amb", 0.5); UnityEngine.Debug.Log("Bublinky: road " + roads[turn % roads.Count]); after(0.6, () => tell(pet.n + " má odřené koleno.")); after(3.0, () => { busy = false; idle = 0; tell(question); }); }
        double homeX => wide ? W * 0.24 : W * 0.3; double ambX => wide ? W * 0.68 : W * 0.66; double ambY => wide ? gy : gy - (bot - top) * 0.26; double kx => cx + pz * 0.1; double ky => by + pz * 0.3; double by => gy - pz * 0.5 - (wide ? pz * 0.08 : pz * 0.18); double trayY => wide ? gy - pz * 0.1 : bot - pz * 0.24; double trayX => wide ? cx + pz * 1.15 : cx;
        protected override void place()
        {
            double h = bot - top; gy = bot - h * 0.14; L = Math.min(wide ? W * 0.36 : W * 0.6, h * (wide ? 0.62 : 0.4)); sz = L * 0.66; pz = Math.min(W * 0.62, h * (wide ? 0.72 : 0.5)); if (!held && part == Part.load && into <= 0) { strx = homeX; stry = gy; } if (part != Part.heal || healed < 0) { plx = trayX; ply = trayY; }
            // the road: a smooth line through the points
            var r = ROADS[roads == null ? 0 : roads[turn % roads.Count]]; rw = Math.min(W, h) * (wide ? 0.13 : 0.15); double x0 = rw * 0.7, x1 = W - rw * 0.7, y0 = top + rw * 0.9, y1 = bot - rw * 0.9 - 14; var p = r.Select(q => wide ? (x: x0 + q.x * (x1 - x0), y: y0 + q.y * (y1 - y0)) : (x: x0 + q.y * (x1 - x0), y: y1 - q.x * (y1 - y0))).ToArray(); path.Clear();
            for (int i = 0; i + 1 < p.Length; i++) { var a = p[Math.Max(0, i - 1)]; var b = p[i]; var c = p[i + 1]; var d = p[Math.Min(p.Length - 1, i + 2)]; for (int j = 0; j < 16; j++) { double u = j / 16.0, u2 = u * u, u3 = u2 * u; double f(double A, double B, double C, double D) => 0.5 * (2 * B + (C - A) * u + (2 * A - 5 * B + 4 * C - D) * u2 + (3 * B - A - 3 * C + D) * u3); path.Add((f(a.x, b.x, c.x, d.x), f(a.y, b.y, c.y, d.y))); } } path.Add(p[p.Length - 1]);
            dist = new double[path.Count]; for (int i = 1; i < path.Count; i++) dist[i] = dist[i - 1] + Math.hypot(path[i].x - path[i - 1].x, path[i].y - path[i - 1].y); length = dist[dist.Length - 1];
            if (stars.Count == 0 || turnT < 0.1) { stars.Clear(); for (int i = 0; i < 5; i++) stars.Add(new St { k = 0.18 + i * 0.155 }); }
            deco.Clear(); var keys = new[] { "t_tree", "t_bush", "t_apple", "t_h0", "t_fir", "t_bush", "t_h2", "t_tree", "t_bush", "t_h1" }; int n = 0; for (int i = 0; i < 90 && deco.Count < 11; i++) { double gx = (i * 0.618 + 0.13) % 1 * W, gyy = top + rw * 1.4 + (i * 0.377 + 0.3) % 1 * (bot - top - rw * 1.6), z = keys[n % keys.Length].StartsWith("t_h") ? rw * 1.5 : keys[n % keys.Length] == "t_bush" ? rw * 0.7 : rw * 1.5; if (gx < z * 0.45 || gx > W - z * 0.45) continue; if (path.Any(q => Math.hypot(q.x - gx, (q.y - gyy + z * 0.4) * 0.9) < rw * 0.62 + z * 0.5) || deco.Any(q => Math.hypot(q.x - gx, q.y - gyy) < rw * 1.5)) continue; var e = path[path.Count - 1]; if (Math.hypot(gx - e.x, gyy - e.y) < rw * 2.3) continue; deco.Add((keys[n++ % keys.Length], gx, gyy, z)); }
        }
        (double x, double y) on(double q) { double d = Math.max(0, Math.min(1, q)) * length; int i = 1; while (i < dist.Length - 1 && dist[i] < d) i++; double f = (d - dist[i - 1]) / Math.max(1e-6, dist[i] - dist[i - 1]); return (path[i - 1].x + (path[i].x - path[i - 1].x) * f, path[i - 1].y + (path[i].y - path[i - 1].y) * f); }
        protected override void touch(double x, double y)
        {
            if (busy) { popSound(480); return; } idle = 0;
            if (part == Part.load) { held = true; popSound(520); } else if (part == Part.drive) { held = true; steer(); } else { if (Math.hypot(x - plx, y - ply) < pz * 0.34 || Math.hypot(x - kx, y - ky) < pz * 0.2) { held = true; popSound(520); if (Math.hypot(x - kx, y - ky) < pz * 0.2) stop(); } }
        }
        /// <summary>The finger pulls the car along: only the road just ahead counts, so it cannot jump over a bend.</summary>
        void steer() { double best = 1e9, at = k; for (int i = 0; i <= 24; i++) { double q = Math.min(1, k + i * 0.007), d = Math.hypot(on(q).x - px, on(q).y - py); if (d < best) { best = d; at = q; } } if (best < rw * 2.4) want = Math.max(want, at); }
        public override void move(double x, double y, int id) { double ox = px, oy = py; base.move(x, y, id); if (id != pid || !held || busy) return; idle = 0; if (part == Part.load) { strx = Math.max(homeX * 0.7, Math.min(ambX, strx + x - ox)); stry = gy + (ambY - gy) * Math.max(0, Math.min(1, (strx - homeX) / (ambX - homeX))); if (strx > ambX - L * 0.62) board(); } else if (part == Part.heal) { plx = x; ply = y; } }
        void board() { busy = true; held = false; into = 0.001; pid = -1; chime(); }
        protected override void stop()
        {
            if (!held) return; held = false; if (part == Part.load && strx > homeX + (ambX - homeX) * 0.3) { board(); return; } if (part == Part.load) { strx = homeX; stry = gy; return; }
            if (part == Part.heal && (Math.hypot(plx - kx, ply - ky) < pz * 0.34 || Math.hypot(px - trayX, py - trayY) < 20)) { healed = 0; busy = true; plx = kx; ply = ky; sing(5); buzz(20); burst(kx, ky, "#ff7eb6", 14, pz); after(0.5, () => done(turn == TURNS - 1 ? "Už nic nebolí! Děkujeme!" : "Už nic nebolí!", 3)); } else if (part == Part.heal) { plx = trayX; ply = trayY; }
        }
        public override void update(double dt)
        {
            base.update(dt); foreach (var s in stars) s.pop = Math.max(0, s.pop - dt * 1.6); if (healed >= 0) healed += dt;
            if (into > 0 && part == Part.load) { into += dt; strx += (ambX - L * 0.2 - strx) * Math.min(1, dt * 5); stry += (ambY - stry) * Math.min(1, dt * 5); if (into > 2.3) { part = Part.drive; busy = false; idle = 0; held = false; tell(question); } else if (into > 1.1 && car == 1) { car = 2; playReal("amb", 0.5); } return; }
            if (part != Part.drive) return; if (held && !busy) { steer(); idle = 0; } double was = k; k += (want - k) * Math.min(1, dt * 7); if (k > was + 1e-5) { double dx = on(k + 0.01).x - on(k).x; if (Math.abs(dx) > length * 0.002) flip = dx < 0; }
            foreach (var s in stars) if (!s.got && k > s.k) { s.got = true; s.pop = 1; sing(++got); buzz(10); var (x, y) = on(s.k); burst(x, y - rw * 0.3, "#ffc21a", 10, rw * 2.4); }
            if (k > 0.985 && !busy) { busy = true; held = false; pid = -1; chime(); tell("Jsme v nemocnici!"); after(2.0, () => { part = Part.heal; place(); busy = false; idle = 0; tell(question); }); }
        }
        public override void draw() { if (part == Part.load) load(); else if (part == Part.drive) drive(); else heal(); progress(); }
        void load()
        {
            cachedLayer("scene", "amb" + turn + Math.round(gy), () => { var (id, line) = turn == 0 ? ("town", 0.42) : turn == 1 ? ("forest", 0.42) : ("meadow", 0.36); if (!Painted.place(id, line, ambY - L * 0.24)) CookArt.meadow(); });
            double ride = into > 1.3 ? Math.pow(into - 1.3, 2) * W * 1.6 : 0; if (!busy) glow(ambX, ambY - L * 0.3, L * 0.56, L * 0.44, "255,255,190", 0.4 + Math.sin(t * 4) * 0.15); shadow(ambX + ride, ambY, L * 0.5); double inn = Math.max(0, Math.min(1, (into - 0.5) * 2.2)); bool front = into <= 0.5; if (!front && inn < 1) stretcher(strx, stry, 1 - inn); RescueArt.car("ambulance", "🐼", ambX + ride, ambY, L, ride * 0.05, into > 0 || turnT < 2); if (front) stretcher(strx, stry, 1);
            row.draw(busy && into <= 0 ? pet.n + " má odřené koleno." : question, false, 0.62, d => { if (busy && into <= 0) head(pet.e, d); else Painted.fit("v_ambulance5", 0, 0, d * 2.1); }); if (!busy && idle > 2.2) { double q = Ease.S(idle % 2.4 / 1.5); BuildArt.hand(strx + (ambX - strx) * q, stry + (ambY - stry) * q - sz * 0.2); }
        }
        static void head(string e, double d) => Toon.face(e, 0, 0, d * 2);
        void stretcher(double x, double y, double a) { if (a <= 0) return; double s = sz * (0.6 + 0.4 * a), h = s * Painted.ratio("p_stretcher"), z = s * 0.74; ctx.globalAlpha = Math.min(1, a * 1.6); shadow(x, y, s * 0.46); Painted.prop("p_stretcher", x, y, s, 0, 0.5, 0.985); critter(pet.e, x - s * 0.02, y - h * 0.72 - z * 0.36 - Math.abs(Math.sin(strx * 0.06)) * 3, z, 0.1); sore(x + z * 0.1, y - h * 0.72 - z * 0.04, z * 0.07); ctx.globalAlpha = 1; }
        static void sore(double x, double y, double r) { flat(x, y, r * 1.5, r * 1.3, "rgba(255,120,120,.45)"); flat(x, y, r, r * 0.85, "#f0475a"); flat(x - r * 0.3, y - r * 0.25, r * 0.28, r * 0.2, "#ff9aa6"); }
        void stroke(double w, string c, double dash = 0) { ctx.beginPath(); ctx.moveTo(path[0].x, path[0].y); foreach (var q in path) ctx.lineTo(q.x, q.y); ctx.lineCap = dash > 0 ? "butt" : "round"; ctx.lineJoin = "round"; ctx.lineWidth = w; ctx.strokeStyle = c; if (dash > 0) ctx.setLineDash(new[] { dash, dash }); ctx.stroke(); ctx.setLineDash(new double[0]); }
        void drive()
        {
            cachedLayer("scene", "road" + turn + roads[turn % roads.Count] + Math.round(top), () =>
            {
                vfill(0, 0, W, H, "#9be36a", "#74c94e"); for (int i = 0; i < 26; i++) { double x = (i * 0.618 + 0.2) % 1 * W, y = (i * 0.377 + 0.1) % 1 * H, r = rw * (0.5 + i % 3 * 0.25); flat(x, y, r * 1.5, r * 0.7, i % 2 == 0 ? "rgba(255,255,255,.1)" : "rgba(40,130,40,.1)"); }
                ctx.save(); ctx.translate(0, rw * 0.09); stroke(rw * 1.2, "#5fae3f"); ctx.restore(); stroke(rw * 1.18, "#f3ead2"); stroke(rw, "#8d93a8"); stroke(rw * 0.07, "#ffffff", rw * 0.32); foreach (var d in deco.OrderBy(d => d.y)) { shadow(d.x, d.y, d.h * 0.36); Painted.standing(d.key, d.x, d.y, d.h); }
            });
            var e = on(1); double hw = rw * 2.3; double hx = Math.max(hw * 0.5 + 4, Math.min(W - hw * 0.5 - 4, e.x + (wide ? rw * 0.3 : 0))), hy = e.y - rw * 0.42; if (k > 0.985) glow(hx, hy - hw * 0.4, hw * 0.8, hw * 0.8, "255,245,170", 0.6); Painted.prop("t_hospital", hx, hy, hw, 0, 0.5, 0.985);
            foreach (var s in stars) { var (x, y) = on(s.k); double r = rw * 0.24 * (s.got ? s.pop * 1.5 : 1 + Math.sin(t * 4 + s.k * 20) * 0.08); if (r < 1) continue; starPath(x, y - (s.got ? (1 - s.pop) * rw : 0), r); ctx.lineJoin = "round"; ctx.lineWidth = r * 0.5; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.fillStyle = "#ffc21a"; ctx.fill(); }
            var c = on(k); double cl = rw * 1.75, b = want - k > 0.002 ? Math.abs(Math.sin(t * 14)) * rw * 0.03 : 0; if (!held && !busy) glow(c.x, c.y - cl * 0.2, cl * 0.8, cl * 0.7, "255,255,255", 0.45 + Math.sin(t * 4) * 0.15); shadow(c.x, c.y + rw * 0.26, cl * 0.5); RescueArt.car("ambulance", "🐼", c.x, c.y + rw * 0.26 - b, cl, k * length * 0.06, true, flip);
            row.draw(question, false, 0.62, d => Painted.fit("t_hospital", 0, 0, d * 2.1)); if (!busy && idle > 2.2 && !held) { var (x, y) = on(k + 0.13 * Ease.S(idle % 2.4 / 1.6)); BuildArt.hand(x, y); }
        }
        void heal()
        {
            cachedLayer("scene", "heal" + Math.round(gy), () => { if (!Painted.place("doctor", 0.636, gy - pz * 0.2)) vfill(0, 0, W, H, "#dff4ff", "#bfe6f5"); }); if (won >= 0) { RescueArt.car("ambulance", "🐼", wide ? W * 0.2 : cx, gy - pz * 0.16, L * 0.9, 0, true); party(who.Take(TURNS).Select(p => p.e).ToList(), gy + (bot - gy) * 0.3, pz * 0.7); row.draw("", true, 0.62, d => Painted.fit("t_hospital", 0, 0, d * 2.1)); return; }
            bool ok = healed >= 0.5; double hop = ok ? Math.abs(Math.sin(healed * 6)) * pz * 0.08 : 0; shadow(cx, by + pz * 0.5, pz * 0.32); critter(pet.e, cx, by - hop, pz, ok ? 1 : 0.12); if (healed < 0) { glow(kx, ky, pz * 0.13, pz * 0.13, "255,255,255", 0.5 + Math.sin(t * 5) * 0.2); sore(kx, ky, pz * 0.045); }
            if (healed < 0) { box(trayX - pz * 0.24, trayY - pz * 0.13 + 5, pz * 0.48, pz * 0.26, pz * 0.08, "rgba(43,35,64,.18)"); box(trayX - pz * 0.24, trayY - pz * 0.13, pz * 0.48, pz * 0.26, pz * 0.08, "rgba(255,253,247,.94)"); } Painted.fit("p_plaster", plx, ply - (healed >= 0 ? hop : 0), pz * (healed >= 0 ? 0.2 : held ? 0.34 : 0.3), healed >= 0 ? -0.3 : Math.sin(t * 2) * 0.05);
            row.draw(question, false, 0.62, d => Painted.fit("p_plaster", 0, 0, d * 2.1)); if (healed < 0 && !busy && !held && idle > 2.2) { double q = Ease.S(idle % 2.4 / 1.5); BuildArt.hand(plx + (kx - plx) * q, ply + (ky - ply) * q); }
        }
        public override void debug(string a) { foreach (char c in a) if (char.IsDigit(c)) { turn = Math.Min(TURNS - 1, c - '0'); next(); } busy = false; turnT = 9; if (a.Contains("d")) { part = Part.drive; k = want = a.Contains("+") ? 0.5 : 0; foreach (var s in stars) s.got = s.k < k; } if (a.Contains("h")) { part = Part.heal; place(); if (a.Contains("+")) { healed = 0.8; plx = kx; ply = ky; busy = true; } } if (a.Contains("w")) { part = Part.heal; place(); won = 1; } }
    }
}
