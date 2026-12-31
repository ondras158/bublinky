using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Stíny: find the right shadow. One friend and more shadows, one shadow and more friends, or pairs to put together – and every few turns another place.</summary>
    public sealed class Shadows : Game
    {
        sealed class Theme { public string id; public double line; public (string e, string n)[] items; }
        static (string, string)[] beasts(Func<AnimalDef, bool> w) => ANIMALS.Where(w).Select(a => (a.e, a.n)).ToArray();
        static readonly Theme[] THEMES = {
            new Theme { id = "forest", line = 0.42, items = beasts(a => a.h == "farm" || a.h == "forest" && a.e != "🐝") },
            new Theme { id = "room", line = 0.566, items = new[] { ("x_plane", "Letadlo"), ("x_rocket", "Raketa"), ("x_bike", "Kolo"), ("x_tractor", "Traktor"), ("x_kite", "Drak"), ("x_balloon", "Balónek"), ("x_blocks", "Kostky"), ("x_rings", "Pyramida"), ("x_bucket", "Kyblík") } },
            new Theme { id = "water", line = 0.6, items = beasts(a => a.h == "water" && a.e != "🐧" && a.e != "🐸") },
            new Theme { id = "picnic", line = 0.42, items = new[] { ("x_apple", "Jablko"), ("x_banana", "Banán"), ("x_carrot", "Mrkev"), ("x_strawberry", "Jahoda"), ("x_cheese", "Sýr"), ("x_bread", "Chleba"), ("x_broccoli", "Brokolice"), ("x_pear", "Hruška") } },
            new Theme { id = "zoo", line = 0.41, items = beasts(a => a.h == "zoo") } };
        sealed class Slot { public string e, n; public double s, x, y, shake, glow, seed; public bool done; }
        sealed class Hero { public string e, n; public double x, y, hx, hy, s, @in, k = -1, sx, sy, no; public Slot to, home; }
        List<Slot> slots = new List<Slot>(); List<Hero> heroes = new List<Hero>(); Hero held; int pid = -1, turn, stars, theme, visit; double dx, dy, moved, pop, idle; bool busy; string last;
        Theme now => THEMES[theme % THEMES.Length]; bool wide => W > H;
        // 0 = one friend and more shadows, 1 = one shadow and more friends, 2 = pairs
        int kind => turn < 2 ? 0 : turn % 3;

        void layout()
        {
            int k = slots.Count, h = heroes.Count; if (k == 0) return; double top = TOP + (wide ? 34 : 78), bottom = H - SAFE_B - 66, half = (bottom - top) * 0.5;
            void line(int n, double cy, double big, Action<int, double, double, double> put) { int cols = !wide && n == 4 ? 2 : n, rows = (n + cols - 1) / cols; double s = Math.min((W - 24) / cols * 0.84, Math.min(half / rows * 0.86, big)); for (int i = 0; i < n; i++) put(i, W / 2 + (i % cols - (cols - 1) / 2.0) * Math.min((W - 24) / cols, s * 1.5), cy + (i / cols - (rows - 1) / 2.0) * half / rows, s); }
            line(k, top + half * 0.5, k == 1 ? 250 : 210, (i, x, y, s) => { slots[i].x = x; slots[i].y = y; slots[i].s = s; });
            line(h, top + half * 1.5, h == 1 ? 230 : 200, (i, x, y, s) => { var q = heroes[i]; q.hx = x; q.hy = y; q.s = s; if (q != held && q.k < 0 && q.home == null) { q.x = x; q.y = y; } if (q.home != null) { q.x = q.home.x; q.y = q.home.y; q.s = q.home.s; } });
        }
        void round()
        {
            int k = kind == 2 ? (turn > 5 ? 3 : 2) : turn >= 6 ? 4 : turn >= 1 ? 3 : 2; var pool = shuffle(now.items).Take(k).ToList(); var one = pool.FirstOrDefault(p => p.e != last); if (one.e == null) one = pool[0]; last = one.e;
            slots = (kind == 1 ? new List<(string e, string n)> { one } : pool).Select(p => new Slot { e = p.e, n = p.n, seed = rand(0, 6) }).ToList(); heroes = (kind == 0 ? new List<(string e, string n)> { one } : shuffle(pool).ToList()).Select(p => new Hero { e = p.e, n = p.n }).ToList(); held = null; busy = false; idle = 0; layout();
            setTimeout(() => { if (current == this) ask(); }, 500);
        }
        void ask() => say(kind == 0 ? heroes[0].n + ". Kde je můj stín?" : kind == 1 ? "Čí je to stín?" : "Najdi stíny!", true);
        public override void enter(bool demo) { turn = 0; stars = 0; theme = visit++ % THEMES.Length; round(); }
        public override void resize() => layout();
        void fly(Hero h, double x, double y, Slot to) { h.k = 0; h.sx = h.x; h.sy = h.y; h.to = to; }
        void cry(string e, string n) { var a = ANIMALS.FirstOrDefault(q => q.e == e); if (a != null) animalSay(a); else say(n + "!", true); }
        void land(Hero h, Slot sl)
        {
            sl.done = true; sl.glow = 1; h.home = sl; h.to = null; h.k = -1; h.x = sl.x; h.y = sl.y; h.s = sl.s; idle = 0; cry(h.e, h.n); burst(sl.x, sl.y, "#ffc21a", 26, 300); buzz(20); if (kind == 2 && slots.Any(q => !q.done)) { chime(); return; }
            busy = true; stars++; pop = 1; turn++; fanfare(); if (stars < 5) { setTimeout(() => { if (current == this) round(); }, 2400); return; }
            setTimeout(() => { if (current != this) return; balloonParty(); say("Výborně!", true); reward(); }, 1200); setTimeout(() => { if (current != this) return; stars = 0; theme++; iris = 0.001; round(); }, 4600);
        }
        void drop(Hero h, Slot sl) { if (sl != null && !sl.done) { if (sl.e == h.e) { fly(h, sl.x, sl.y, sl); h.k = 0.6; return; } sl.shake = 1; h.no = 1; softNo(); say("To není můj stín.", true); } fly(h, h.hx, h.hy, null); }
        public override void update(double dt)
        {
            pop = Math.max(0, pop - dt * 2); idle += dt; foreach (var s in slots) { s.shake = Math.max(0, s.shake - dt * 2.5); s.glow = Math.max(0, s.glow - dt * 0.6); }
            foreach (var h in heroes) { h.@in = Math.min(1, h.@in + dt * 2); h.no = Math.max(0, h.no - dt * 2); if (h.k < 0) continue; h.k = Math.min(1, h.k + dt * 2.4); double tx = h.to?.x ?? h.hx, ty = h.to?.y ?? h.hy, e = Ease.S(h.k); h.x = h.sx + (tx - h.sx) * e; h.y = h.sy + (ty - h.sy) * e - Math.sin(e * Math.PI) * 50; if (h.k >= 1) { var to = h.to; h.k = -1; if (to != null) land(h, to); } }
            if (idle > 10 && !busy) { idle = 3; ask(); }
        }
        static void sway(double x, double y, double s, double seed) { ctx.translate(x, y + s * 0.5); ctx.rotate(Math.sin(t * 1.6 + seed) * 0.035); ctx.translate(0, -s * 0.5); }
        public override void draw()
        {
            var th = now; double fl = wide ? H * 0.5 : H * 0.44; if (th.id == "room") fl = H * 0.62; cachedLayer("scene", "shadows" + th.id, () => { if (!Painted.place(th.id, th.line, fl)) playroom(fl, "#e4dcff"); });
            foreach (var sl in slots)
            {
                double x = sl.x + Math.sin(t * 35) * sl.shake * 8, q = sl.s * 0.56; glow(x, sl.y, q * 1.5, q * 1.5, sl.done ? "255,226,110" : "255,255,255", 0.9); flat(x, sl.y, q * 1.04, q * 1.04, sl.done ? "rgba(255,244,190,.95)" : "rgba(255,255,255,.82)"); ctx.beginPath(); ctx.arc(x, sl.y, q * 1.04, 0, Math.PI * 2); ctx.lineWidth = Math.max(4, sl.s * 0.028); ctx.strokeStyle = sl.done ? "#ffc21a" : "#ffffff"; ctx.stroke();
                if (sl.done) continue; double peep = Math.pow(Math.max(0, Math.sin(t * 0.9 + sl.seed)), 8), z = sl.s * 0.86; var si = artSilhouette(sl.e, z); ctx.save(); sway(x, sl.y - Math.abs(Math.sin(t * 6)) * peep * sl.s * 0.05, z, sl.seed); ctx.drawImage(si, -si.d / 2, -si.d / 2, si.d, si.d); ctx.restore();
            }
            foreach (var h in heroes.OrderBy(q => q == held || q.k >= 0 ? 1 : 0))
            {
                bool home = h.home != null; double g = easeBack(Math.min(1, h.@in)), lift = h == held ? 1.12 : 1, z = home ? h.s * 0.86 : h.s * 0.94, up = home ? Math.abs(Math.sin(t * 6)) * h.s * 0.07 : h == held || h.k >= 0 ? 0 : Math.abs(Math.sin(t * 2.5 + h.hx)) * 5; if (!home && h.k < 0 && h != held) flat(h.x, h.y + z * 0.5, z * 0.38, z * 0.06, "rgba(40,40,60,.24)");
                ctx.save(); ctx.translate(h.x + Math.sin(t * 36) * h.no * 6, h.y - up); ctx.scale(g * lift, g * lift); if (home) ctx.rotate(Math.sin(t * 5) * 0.05); figure(h.e, 0, 0, z, home ? 1 : h == held ? 0.5 : 0); ctx.restore();
            }
            drawStarMeter(stars, pop); if (idle > 5 && held == null && !busy) { var h = heroes.FirstOrDefault(q => q.home == null && slots.Any(s => s.e == q.e)); if (h != null && h.k < 0) { var s = slots.First(q => q.e == h.e); double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(h.hx + (s.x - h.hx) * k, h.hy + (s.y - h.hy) * k); } }
        }
        public override void down(double x, double y, int id)
        {
            if (busy || held != null) return; var h = heroes.Where(q => q.home == null && q.k < 0 && Math.hypot(x - q.x, y - q.y) < q.s * 0.6).OrderBy(q => Math.hypot(x - q.x, y - q.y)).FirstOrDefault(); idle = 0;
            if (h != null) { held = h; pid = id; dx = h.x - x; dy = h.y - y; moved = 0; tone(600, 0.08, "sine", 0.1, 800); buzz(8); return; }
            var sl = slots.FirstOrDefault(q => !q.done && Math.hypot(x - q.x, y - q.y) < q.s * 0.6); if (sl == null) return; if (kind == 0) { if (heroes[0].k < 0) drop2(heroes[0], sl); } else { sl.shake = 0.6; popSound(420); }
        }
        void drop2(Hero h, Slot sl) { if (sl.e == h.e) fly(h, sl.x, sl.y, sl); else { sl.shake = 1; softNo(); say("To není můj stín.", true); } }
        public override void move(double x, double y, int id) { if (held == null || id != pid) return; moved += Math.hypot(x + dx - held.x, y + dy - held.y); held.x = x + dx; held.y = y + dy; }
        public override void up(int id)
        {
            if (held == null || id != pid) return; var h = held; held = null; pid = -1; if (moved < 12) { if (kind == 1) { drop2(h, slots[0]); if (h.k < 0) { h.no = 1; fly(h, h.hx, h.hy, null); } } else { cry(h.e, h.n); fly(h, h.hx, h.hy, null); } return; }
            drop(h, slots.Where(q => !q.done && Math.hypot(h.x - q.x, h.y - q.y) < q.s * 0.75).OrderBy(q => Math.hypot(h.x - q.x, h.y - q.y)).FirstOrDefault());
        }
        public override void debug(string a) { theme = a[0] - '0'; turn = a.Length > 1 ? a[1] - '0' : 0; round(); foreach (var h in heroes) h.@in = 1; if (a.EndsWith("+")) { var h = heroes[0]; land(h, slots.First(s => s.e == h.e)); } }
    }
}
