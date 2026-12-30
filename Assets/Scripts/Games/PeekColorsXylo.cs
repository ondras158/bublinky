using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Kuk!: animals hide behind bushes; tap a bush and one peeks out. Sometimes a balloon flies out,
    /// and butterflies flutter around to be caught.</summary>
    public sealed class Peek : Game
    {
        sealed class Bush { public AnimalDef a; public bool up, wasUp; public double p, timer, shake, hop, seed, r, x, y; public int kind; }
        sealed class Fly { public double x, y, ph, sp; public bool away; }
        List<Bush> bushes = new List<Bush>(); List<Fly> flies = new List<Fly>(); double flyTimer;

        void layout()
        {
            int n = bushes.Count; bool landscape = W > H; if (n == 0) return;
            double r = Math.min(W / (n * 2.4), H * (landscape ? 0.2 : 0.15));
            for (int i = 0; i < n; i++) { var b = bushes[i]; b.r = r; b.x = W * (i + 0.5) / n; b.y = landscape ? H * 0.66 : H * 0.87 - r; }
        }
        static AnimalDef freshAnimal(List<AnimalDef> except) => pick(LAND.Where(a => !except.Contains(a)).ToList());
        void addFly()
        {
            int dir = Math.random() < 0.5 ? -1 : 1;
            flies.Add(new Fly { x = dir > 0 ? -40 : W + 40, y = rand(TOP + 40, H * 0.42), ph = rand(0, 6), sp = rand(45, 75) * dir });
        }
        public override void enter(bool demo)
        {
            int n = W > H ? 4 : 2;
            bushes = new List<Bush>(); flies = new List<Fly>(); flyTimer = 1;
            for (int i = 0; i < n; i++) bushes.Add(new Bush { a = freshAnimal(bushes.Select(b => b.a).ToList()), seed = rand(0, 6), kind = i });
            int first = (int)rand(0, 3.99); foreach (var b in bushes) b.kind = (b.kind + first) % 4;
            layout();
            addFly(); flies[0].x = W * 0.3;
        }
        public override void resize() => layout();
        public override void update(double dt)
        {
            flyTimer -= dt;
            if (flyTimer <= 0 && flies.Count < 2) { addFly(); flyTimer = rand(3, 6); }
            for (int i = flies.Count - 1; i >= 0; i--)
            {
                var f = flies[i];
                if (f.away) { f.y -= 380 * dt; f.x += f.sp * 2 * dt; }
                else { f.x += f.sp * dt; f.y += Math.sin(t * 3 + f.ph) * 40 * dt; }
                if (f.y < -80 || f.x < -80 || f.x > W + 80) flies.RemoveAt(i);
            }
            foreach (var b in bushes)
            {
                b.shake = Math.max(0, b.shake - dt * 2.5); b.hop = Math.max(0, b.hop - dt * 1.6);
                if (b.up) { b.timer -= dt; if (b.timer <= 0) b.up = false; }
                b.p += ((b.up ? 1 : 0) - b.p) * Math.min(1, dt * (b.up ? 9 : 6));
                if (!b.up && b.p < 0.02 && b.wasUp) { b.wasUp = false; b.a = freshAnimal(bushes.Select(x => x.a).ToList()); }
            }
        }
        public override void draw()
        {
            drawSky();
            foreach (var b in bushes)
            {
                double r = b.r;
                if (b.p > 0.01)
                {
                    double hop = Math.sin(b.hop * Math.PI * 3) * b.hop * r * 0.25;
                    ctx.save();
                    ctx.beginPath(); ctx.rect(b.x - r * 2, 0, r * 4, b.y + r * (b.kind == 0 ? 0.1 : b.kind == 1 ? 0 : -0.25)); ctx.clip();
                    critter(b.a.e, b.x, b.y + r * 0.75 - b.p * r * (b.kind == 0 ? 1.85 : b.kind == 3 ? 1.65 : 1.35) - Math.abs(hop), r * 1.85, b.hop > 0 ? 1 : b.p > 0.8 ? 0.45 : 0);
                    ctx.restore();
                }
                double sway = Math.sin(t * 1.5 + b.seed) * 0.02;
                double sh = Math.sin(t * 40) * b.shake * r * 0.08;
                ctx.save(); ctx.translate(b.x + sh, b.y); if (b.kind == 0) ctx.rotate(sway); hideout(b.kind, r);
                ctx.restore();
            }
            double fs = Math.max(44, baseR() * 0.85);
            foreach (var f in flies)
            {
                ctx.save(); ctx.translate(f.x, f.y); ctx.scale((f.sp > 0 ? -1 : 1) * (0.55 + 0.45 * Math.abs(Math.sin(t * 11 + f.ph))), 1);
                animalArt("🦋", 0, 0, fs * 1.15); ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            double fs = Math.max(44, baseR() * 0.85);
            var f = flies.FirstOrDefault(q => !q.away && Math.hypot(x - q.x, y - q.y) < fs * 0.9);
            if (f != null)
            {
                f.away = true; buzz(12);
                var ns = new[] { 988.0, 1319, 1568 }; for (int i = 0; i < 3; i++) tone(ns[i], 0.2, "sine", 0.12, 0, i * 0.08);
                burst(f.x, f.y, "#ff9ad5", 14, 200); say("Motýlek!", true);
                return;
            }
            var b = bushes.FirstOrDefault(q => Math.hypot(x - q.x, y - (q.y - (q.up ? q.r * 0.6 : 0))) < q.r * 1.5);
            if (b == null) return;
            b.shake = 1; buzz(15);
            if (!b.up)
            {
                if (Math.random() < 0.15)
                {
                    particles.Add(new Particle { emoji = pick(new[] { "🎈", "🎈", "🎁" }), x = b.x, y = b.y - b.r * 0.4, vx = rand(-25, 25), vy = -150, g = 0, life = 3, size = b.r * 1.1 });
                    fanfare(); say("Balónek!", true);
                    burst(b.x, b.y - b.r, "#ffffff", 16, 260);
                    return;
                }
                b.up = true; b.wasUp = true; b.timer = 2.6;
                tone(660, 0.12, "triangle", 0.2, 880); tone(880, 0.18, "triangle", 0.2, 1175, 0.13);
                var bb = b; setTimeout(() => animalSay(bb.a, "Kuk! "), 280);
                burst(b.x, b.y - b.r, "#ffffff", 12, 220);
            }
            else { b.hop = 1; b.timer = 2.2; animalSay(b.a); }
        }
    }
}
