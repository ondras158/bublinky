using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Kuk!: animals hide in the meadow, in the snow, at the beach… Bublinka asks for one of them, but every hiding place answers.
    /// Five found friends make a party and everybody moves to another place.</summary>
    public sealed class Peek : Game
    {
        // a hiding place: the picture, how wide it is in r, and whether the animal looks out above it or from behind its side
        sealed class Hide { public string key; public double w; public bool side; public Hide(string k, double w, bool side = false) { key = k; this.w = w; this.side = side; } }
        sealed class Place { public string id; public double line; public Hide[] hides; }
        static Hide h(string k, double w, bool side = false) => new Hide(k, w, side);
        static readonly Place[] PLACES = {
            new Place { id = "meadow", line = 0.36, hides = new[] { h("p_bush", 2.6), h("p_gift", 2.0), h("p_stump", 2.5), h("p_hay", 2.4), h("l_basket", 2.0) } },
            new Place { id = "winter", line = 0.42, hides = new[] { h("l_igloo", 2.7), h("t_firW", 1.75, true), h("l_snowman", 1.7, true), h("t_bushW", 2.5), h("p_gift", 2.0) } },
            new Place { id = "beach", line = 0.45, hides = new[] { h("l_castle", 2.1), h("l_palm", 2.2, true), h("l_shell", 2.5), h("p_bucket", 2.1), h("l_rock", 2.7) } },
            new Place { id = "forest", line = 0.42, hides = new[] { h("t_bush", 2.6), h("l_mushroom", 2.2), h("p_stump", 2.5), h("t_fir", 1.75, true), h("p_basket", 2.0) } },
            new Place { id = "zoo", line = 0.41, hides = new[] { h("l_rock", 2.7), h("l_cactus", 2.0, true), h("p_hay", 2.4), h("p_bush", 2.6), h("p_tub", 2.7) } } };
        sealed class Bush { public AnimalDef a; public Hide hide; public bool up, out_; public double p, timer, shake, hop, seed, r, x, y, tease; public int sd = 1; }
        sealed class Fly { public double x, y, ph, sp; public bool away; }
        List<Bush> bushes = new List<Bush>(); readonly List<Fly> flies = new List<Fly>(); double flyTimer, idle, teaseT, pop, party = -1; int place, good; AnimalDef want; bool busy, demo; readonly AskRow row = new AskRow(); int visit;
        Place here => PLACES[place % PLACES.Length];

        void layout()
        {
            row.layout(); int n = bushes.Count; if (n == 0) return; bool wide = W > H; double foot = H - SAFE_B;
            if (wide) { double r = Math.min(W / (n * 2.75), H * 0.158); for (int i = 0; i < n; i++) { var b = bushes[i]; b.r = r; b.x = W * (i + 0.5) / n; b.y = foot - H * (i % 2 == 0 ? 0.15 : 0.2) - r; } }
            else { double r = Math.min(W / 5.4, H * 0.092); for (int i = 0; i < n; i++) { var b = bushes[i]; b.r = r; b.x = W * (i % 2 == 0 ? 0.27 : 0.73); b.y = foot - 74 - r - (n / 2 - 1 - i / 2) * H * 0.25 - (i % 2) * H * 0.05; } }
        }
        void move()
        {
            var a = shuffle(LAND).Take(4).ToList(); var hs = shuffle(here.hides).Take(4).ToList(); bushes = hs.Select((q, i) => new Bush { a = a[i], hide = q, seed = rand(0, 6), sd = i % 2 == 0 ? 1 : -1 }).ToList(); good = 0; busy = false; party = -1; flies.Clear(); flyTimer = 1.5; layout(); choose();
        }
        void choose() { var pool = bushes.Where(b => b.a != want).ToList(); want = pick(pool.Count > 0 ? pool : bushes).a; busy = false; idle = 0; teaseT = 2.5; }
        string question => "Kde je " + want.n + "?";
        void tell(string s) { say(s, true); row.jump = 1; }
        public override void enter(bool demo) { this.demo = demo; place = visit++ % PLACES.Length; idle = 0; want = null; move(); if (!demo) setTimeout(() => { if (current == this) tell(question); }, 1500); }
        public override void resize() => layout();
        void addFly() { int dir = Math.random() < 0.5 ? -1 : 1; flies.Add(new Fly { x = dir > 0 ? -40 : W + 40, y = rand(row.hy + row.hr * 2, H * 0.5), ph = rand(0, 6), sp = rand(45, 75) * dir }); }
        public override void update(double dt)
        {
            row.update(dt); idle += dt; pop = Math.max(0, pop - dt * 2); if (party >= 0) party += dt; flyTimer -= dt; if (flyTimer <= 0 && flies.Count < 2) { addFly(); flyTimer = rand(3, 6); }
            for (int i = flies.Count - 1; i >= 0; i--) { var f = flies[i]; if (f.away) { f.y -= 380 * dt; f.x += f.sp * 2 * dt; } else { f.x += f.sp * dt; f.y += Math.sin(t * 3 + f.ph) * 40 * dt; } if (f.y < -80 || f.x < -80 || f.x > W + 80) flies.RemoveAt(i); }
            // somebody cannot sit still: a rustle and two ears
            teaseT -= dt; if (teaseT <= 0 && !busy) { var c = Math.random() < 0.6 ? bushes.First(b => b.a == want) : pick(bushes); if (!c.up) { c.tease = 1; c.shake = 0.5; } teaseT = rand(2.2, 3.6); }
            foreach (var b in bushes)
            {
                b.shake = Math.max(0, b.shake - dt * 2.5); b.hop = Math.max(0, b.hop - dt * 1.3); b.tease = Math.max(0, b.tease - dt * 0.75); if (b.up && party < 0 && !b.out_) { b.timer -= dt; if (b.timer <= 0) b.up = false; }
                double aim = b.up ? 1 : b.tease > 0 ? Math.sin(b.tease * Math.PI) * 0.34 : 0; b.p += (aim - b.p) * Math.min(1, dt * (b.up ? 9 : 6));
            }
            if (idle > 9 && !busy) { idle = 2; if (!demo) tell(question); }
        }
        void behind(Bush b, double top)
        {
            if (b.p < 0.03) return; double r = b.r, a = r * 1.85, hop = Math.abs(Math.sin(b.hop * Math.PI * 3)) * r * 0.35 + (party >= 0 ? Math.abs(Math.sin(t * 6 + b.seed)) * r * 0.3 : 0), wave = b.hop > 0 || party >= 0 ? 1 : b.p > 0.8 ? 0.45 : 0, k = b.p;
            ctx.save(); ctx.beginPath(); ctx.rect(b.x - r * 3.2, -H, r * 6.4, H + b.y + r * 0.92); ctx.clip();
            if (b.hide.side) { double g = 0.72 + 0.28 * k, w = b.hide.w * r; ctx.translate(b.x + b.sd * (w * 0.5 - a * 0.42 + k * a * 0.52), b.y + r * 0.9 - a * 0.5 * g - hop); ctx.rotate(b.sd * 0.16 * k); ctx.scale(g, g); critter(b.a.e, 0, 0, a, wave); }
            else { double y0 = Math.min(b.y + r * 0.2, top + a * 0.55), y1 = top - a * 0.12; critter(b.a.e, b.x, y0 + (y1 - y0) * k - hop, a, wave); }
            ctx.restore();
        }
        public override void draw()
        {
            var pl = here; cachedLayer("scene", "peek" + pl.id, () => { if (!Painted.place(pl.id, pl.line, H * (W > H ? 0.46 : 0.36))) CookArt.meadow(); }); Painted.clouds(H * 0.04, Math.min(W, H) * 0.17);
            row.draw(question, busy, 0.72, d => animalArt(want.e, 0, 0, d * 2));
            foreach (var b in bushes.OrderBy(q => q.y))
            {
                double r = b.r, w = b.hide.w * r, h = w * Painted.ratio(b.hide.key), top = b.y + r - h, sh = Math.sin(t * 40) * b.shake * r * 0.07, sway = Math.sin(t * 1.5 + b.seed) * 0.012; if (h > r * 2.7) { w *= r * 2.7 / h; h = r * 2.7; top = b.y + r - h; }
                flat(b.x, b.y + r * 0.97, w * 0.52, r * 0.17, "rgba(40,60,40,.24)"); behind(b, top); ctx.save(); ctx.translate(b.x + sh, b.y + r * 1.02); ctx.rotate(sway * (b.hide.side ? 1 : 0.6)); double q = b.shake * 0.05; ctx.scale(1 + q, 1 - q); if (!Painted.prop(b.hide.key, 0, 0, w, 0, 0.5, 0.985)) { ctx.translate(0, -r); hideout(bushes.IndexOf(b) % 4, r); } ctx.restore();
            }
            double fs = Math.max(40, baseR() * 0.8); foreach (var f in flies) { ctx.save(); ctx.translate(f.x, f.y); ctx.scale((f.sp > 0 ? -1 : 1) * (0.55 + 0.45 * Math.abs(Math.sin(t * 11 + f.ph))), 1); animalArt("🦋", 0, 0, fs * 1.15); ctx.restore(); }
            drawStarMeter(good, pop); if (idle > 6 && !busy) { var b = bushes.First(q => q.a == want); Bus.tapHand(b.x, b.y); }
        }
        public override void down(double x, double y, int id)
        {
            double fs = Math.max(40, baseR() * 0.8); var f = flies.FirstOrDefault(q => !q.away && Math.hypot(x - q.x, y - q.y) < fs * 0.8);
            if (f != null) { f.away = true; buzz(12); var ns = new[] { 988.0, 1319, 1568 }; for (int i = 0; i < 3; i++) tone(ns[i], 0.2, "sine", 0.12, 0, i * 0.08); burst(f.x, f.y, "#ff9ad5", 14, 200); say("Motýlek!", true); return; }
            if (row.hit(x, y)) { if (!busy) tell(question); return; } if (party >= 0) return;
            var b = bushes.Where(q => Math.abs(x - q.x) < q.r * 1.5 && y > q.y - q.r * 2.3 && y < q.y + q.r * 1.25).OrderBy(q => Math.hypot(x - q.x, y - q.y)).FirstOrDefault(); if (b == null) return;
            b.shake = 1; buzz(15); idle = 0; bool was = b.up; b.up = true; b.timer = 2.6; b.tease = 0; if (!was) { tone(660, 0.12, "triangle", 0.2, 880); tone(880, 0.18, "triangle", 0.2, 1175, 0.13); burst(b.x, b.y - b.r, "#ffffff", 12, 220); } else b.hop = 1;
            if (b.a != want || busy) { setTimeout(() => { if (current == this && party < 0) animalSay(b.a, was ? "" : "Kuk! "); }, was ? 0 : 250); return; }
            busy = true; b.out_ = true; b.hop = 1; good++; pop = 1; chime(); burst(b.x, b.y - b.r, "#ffc21a", 26, 320); setTimeout(() => { if (current == this) animalSay(b.a, "Kuk! "); }, 250);
            if (good < 5) { setTimeout(() => { if (current != this) return; b.out_ = false; b.timer = 0.3; }, 1700); setTimeout(() => { if (current != this) return; b.a = pick(LAND.Where(q => bushes.All(z => z.a != q)).ToList()); choose(); tell(question); }, 2500); return; }
            setTimeout(() => { if (current != this) return; party = 0; foreach (var q in bushes) { q.up = true; q.hop = 1; } balloonParty(); fanfare(); tell("Výborně! Hurá!"); }, 1300); setTimeout(() => { if (current == this) reward(); }, 3200);
            setTimeout(() => { if (current != this) return; place++; iris = 0.001; move(); }, 6000); setTimeout(() => { if (current == this) tell(question); }, 7000);
        }
        public override void debug(string arg) { place = arg[0] - '0'; move(); if (arg.Contains("+")) foreach (var b in bushes) { b.up = true; b.p = 1; b.timer = 99; } if (arg.Contains("w")) { party = 1; foreach (var b in bushes) { b.up = true; b.p = 1; } } }
    }
}
