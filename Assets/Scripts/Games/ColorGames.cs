using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Four games to choose from in a painted place: every one shows itself moving above its name.</summary>
    public abstract class FourGames : Build
    {
        protected abstract void live(string id, double u); protected virtual void backdrop() => drawSky(true);
        static readonly string[] SIGNS = { "#e2584a", "#8a5ce0", "#2f8fe0", "#3aa856" };
        /// <summary>In a row, or on a phone held upright from left to right down the path.</summary>
        static (double x, double y, double s) spot(int i)
        {
            if (wide) return CookArt.yardSpot(i, true, 4, 4); double top = TOP + 62, step = (H - top - SAFE_B - 8) / 4, s = Math.min(step / 205, W * 0.6 / 235); return (W * (i % 2 == 0 ? 0.32 : 0.68), top + step * i + step - 46 * s, s);
        }
        protected override Rc cell(int i) { var (x, y, s) = spot(i); double w = wide ? W / 4 : W * 0.62; return new Rc(x - w / 2, y - (wide ? 205 : 160) * s, w, (wide ? 260 : 205) * s); }
        protected override void yard()
        {
            backdrop();
            for (int i = 0; i < 4; i++)
            {
                var (x, y, s) = spot(i); double b = i == pressed ? pressK * 0.07 : 0, big = s * (wide ? 1.35 : 1.05); ctx.save(); ctx.translate(x, y); ctx.scale(big * (1 + b), big * (1 - b)); ctx.translate(0, -78); live(SITES[i].id, clock + i * 1.3); ctx.restore();
                board(SITES[i].name, x, y + 36 * s, Math.max(15, 23 * s), SIGNS[i]);
                if ((stars >> i & 1) == 1) { double k = i == last ? 1 + Math.sin(Math.min(1, pop) * Math.PI) * 0.6 : 1; starPath(x + 92 * s, y + 34 * s + Math.sin(t * 2 + i) * 2, 17 * k * s); ctx.lineJoin = "round"; ctx.lineWidth = 12 * s; ctx.strokeStyle = "#b8702a"; ctx.stroke(); ctx.lineWidth = 8 * s; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.fillStyle = "#ffc21a"; ctx.fill(); }
            }
            CookArt.yardButterfly(clock);
        }
    }

    /// <summary>Barvičky: a meadow with four games about colours – find it, mix it, paint with it, feed the monster that loves it.</summary>
    public sealed class ColorGames : FourGames
    {
        static readonly Entry[] GAMES = { E("find", "Kde je?", () => new FindSite()), E("mix", "Míchání", () => new MixSite()), E("paint", "Vybarvi", () => new DyeSite()), E("feed", "Příšerka", () => new MonsterSite()) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-colorgames";
        protected override string ask => "Co si zahrajeme s barvami?";
        protected override void live(string id, double u) => ColorArt.live(id, u);
        public override void leave() { base.leave(); Painted.free(k => k == "k_magic"); }
    }

    /// <summary>What the four games have in common: Bublinka with the question on top, things that happen a little later, a shelf.</summary>
    public abstract class ColorSite : Site
    {
        protected readonly AskRow row = new AskRow(); readonly List<(double at, Action go)> later = new List<(double, Action)>(); protected double clock;
        protected void after(double sec, Action go) => later.Add((clock + sec, go));
        public override void update(double dt)
        {
            clock += dt; idle += dt; row.update(dt); for (int i = 0; i < later.Count; i++) if (later[i].at <= clock) { var g = later[i].go; later.RemoveAt(i--); g(); }
        }
        protected void tell(string text) { say(text, true); row.jump = 1; }
        protected static void shelf() { var r = Build.tray; rrect(ctx, r.x, r.y + 5, r.w, r.h, 24); ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.fill(); rrect(ctx, r.x, r.y, r.w, r.h, 24); ctx.fillStyle = "rgba(255,253,247,.94)"; ctx.fill(); }
        /// <summary>The middle of place i of n on the shelf and how much room there is.</summary>
        protected static (double x, double y, double s) place(int i, int n) { var r = Build.tray; double cw = wide ? r.w : r.w / n, ch = wide ? r.h / n : r.h; return (wide ? r.cx : r.x + cw * (i + 0.5), wide ? r.y + ch * (i + 0.5) : r.cy, Math.min(cw, ch)); }
        /// <summary>Everybody who took part dances in a row at the end.</summary>
        protected static void dance(IList<(Kind k, string s)> who, double feet, double k)
        {
            int n = who.Count; double r = Math.min((W - 30) / n / 2.7, area.h * 0.13), y = feet - r * 1.3; for (int i = 0; i < n; i++) { double g = easeBack(Math.max(0, Math.min(1, k * 2.2 - i * 0.18))), hop = Math.abs(Math.sin(t * 5 + i * 0.8)) * r * 0.5; if (g <= 0) continue; double x = area.cx + (i - (n - 1) / 2.0) * r * 2.65; if (!wide) x = W / 2 + (i - (n - 1) / 2.0) * r * 2.65; flat(x, y + r * 1.3, r * 0.8, r * 0.14, "rgba(40,40,60,.22)"); ctx.save(); ctx.translate(x, y - hop); ctx.scale(g, g); ColorArt.buddy(who[i].k, who[i].s, r, i, 1, 1); ctx.restore(); }
        }
    }

    /// <summary>"Kde je červená?", later also "Kde je hvězdička?". A wrong tap just names what it is. Five stars make a party.</summary>
    public sealed class FindSite : ColorSite
    {
        static readonly Dictionary<string, string> NAMES = new Dictionary<string, string> { { "circle", "kolečko" }, { "star", "hvězdička" }, { "triangle", "trojúhelník" }, { "square", "čtvereček" }, { "heart", "srdíčko" } };
        sealed class It { public Kind k; public string shape; public double x, y, r, shake, win, @in, seed, hop; }
        List<It> items = new List<It>(); It target, shown; int wins, good; bool shape, busy; double starPop, hopT;
        public override double show => 5;
        public override void start() { turn(); after(0.9, ask); }
        public override void layout()
        {
            row.layout(); double top = row.hy + row.hr * 1.3, bottom = H - (wide ? 62 : 84) - SAFE_B; int n = items.Count; if (n == 0) return;
            if (wide) { double r = Math.min(W / (n * 3.2), (bottom - top) / 3.5); for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.x = W / 2 + (i - (n - 1) / 2.0) * Math.min(W / n, r * 4); it.y = (top + bottom) / 2 - r * 0.25; } }
            else { double r = Math.min(W * 0.25, (bottom - top) / (n * 3.05)); for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.y = top + (bottom - top) * (i + 0.5) / n - r * 0.3; it.x = W / 2 + (n == 3 ? (i % 2 == 0 ? -1 : 1) * W * 0.17 : (i == 0 ? -1 : 1) * W * 0.08); } }
        }
        string question => shape ? "Kde je " + NAMES[target.shape] + "?" : "Kde je " + target.k.name + "?";
        string label(It i) => shape ? NAMES[i.shape] : i.k.name;
        void ask() { if (won >= 0) return; shown = target; tell(question); }
        void turn()
        {
            int n = wins >= 2 || round > 0 ? 3 : 2; var old = target; shape = (wins >= 3 || round > 1 && wins > 0) && Math.random() < 0.5; var ks = shuffle(KINDS).Take(n).ToList(); var ss = shuffle(SHAPES).Take(n).ToList(); if (!shape && Math.random() < 0.35) ss = ss.Select(_ => ss[0]).ToList();
            items = ks.Select((k, i) => new It { k = k, shape = ss[i], seed = rand(0, 4) }).ToList(); target = pick(items); if (old != null && target.k == old.k) target = items[(items.IndexOf(target) + 1) % n]; shown = target; busy = false; idle = 0; layout();
        }
        public override void update(double dt)
        {
            base.update(dt); starPop = Math.max(0, starPop - dt * 2); hopT -= dt; if (hopT < 0 && !busy) { hopT = rand(1.2, 2.4); pick(items).hop = 1; }
            foreach (var i in items) { i.shake = Math.max(0, i.shake - dt * 2); i.win = Math.max(0, i.win - dt * 0.55); i.hop = Math.max(0, i.hop - dt * 1.7); i.@in = Math.min(1, i.@in + dt * 2.2); }
            if (idle > 7 && !busy && won < 0) { idle = 0; target.hop = 1; ask(); }
        }
        public override void draw()
        {
            drawSky(true);
            row.draw(question, busy, 0.62, d => { if (shape) { ctx.save(); ctx.scale(0.86, 0.86); if (!Painted.dyedFit("c_" + shown.shape, new Kind { color = "#a9b2c8", dark = "#7c86a0" }, 0, 0, d * 3)) { shapePath(shown.shape, d * 0.74); ctx.fillStyle = "#8e98ad"; ctx.fill(); } ctx.restore(); } else ColorArt.ball(shown.k, d); });
            for (int i = 0; i < items.Count; i++)
            {
                var q = items[i]; double g = easeBack(Math.min(1, Math.max(0, q.@in * 1.3 - i * 0.12))), r = q.r, hop = Math.sin(q.hop * Math.PI) * r * 0.28 + (q.win > 0 ? Math.abs(Math.sin(q.win * Math.PI * 4)) * r * 0.55 : 0), cheer = busy && q != target ? 1 : 0, sy = q.y + r * 1.27;
                if (cheer > 0) hop += Math.abs(Math.sin(t * 7 + i)) * r * 0.1; double sq = q.hop > 0 ? Math.sin(q.hop * Math.PI * 2) * 0.05 : 0; ctx.save(); ctx.translate(q.x, sy); ctx.scale(g, g); flat(0, r * 0.62, r * 1.25, r * 0.16, "rgba(40,70,20,.25)"); if (!Painted.prop("p_stump", 0, -r * 0.2, r * 2.5, 0, 0.5, 0, false, 0.56)) box(-r, 0, r * 2, r * 0.4, r * 0.1, "#d9a05a"); flat(0, r * 0.02, r * (0.72 - hop / r * 0.3), r * 0.13, "rgba(90,50,10,.28)"); ctx.restore();
                ctx.save(); ctx.translate(q.x + Math.sin(t * 35) * q.shake * r * 0.1, sy - r * 1.27 * g - hop); ctx.rotate(q.win > 0.5 ? (1 - (q.win - 0.5) * 2) * Math.PI * 2 * 0 : 0); ctx.scale(g * (1 - sq), g * (1 + sq)); ColorArt.buddy(q.k, q.shape, r, q.seed, q.win > 0 || cheer > 0 ? 1 : 0, q.win > 0 ? 1 : cheer * 0.7 + (q.hop > 0 ? 0.6 : 0)); ctx.restore();
            }
            drawStarMeter(good, starPop);
        }
        public override void down(double x, double y, int id)
        {
            if (busy || won >= 0) return; idle = 0; if (row.hit(x, y)) { ask(); return; }
            var q = items.Where(i => Math.hypot(x - i.x, y - i.y) < i.r * 1.45).OrderBy(i => Math.hypot(x - i.x, y - i.y)).FirstOrDefault(); if (q == null) return;
            if (q != target) { q.shake = 1; softNo(); shown = q; tell("To je " + label(q) + "."); after(1.4, () => { if (!busy) ask(); }); return; }
            busy = true; wins++; good++; starPop = 1; q.win = 1; buzz(30); burst(q.x, q.y, q.k.color, 34, Math.max(300, q.r * 6)); burst(q.x, q.y, "#ffc21a", 14, 320); mallet(q.k.note);
            if (good >= 5) { after(0.5, () => { tell("Výborně! Hurá!"); balloonParty(); foreach (var i in items) i.win = 1; win(); }); return; }
            chime(); tell("Ano! " + label(q) + "!"); after(1.9, () => { turn(); after(0.35, ask); });
        }
        public override void debug(string a) { for (int n = 0; n < 60; n++) { wins = a.StartsWith("s") ? 4 : 2; turn(); if (shape == a.StartsWith("s")) break; } foreach (var i in items) i.@in = 1; if (a.EndsWith("w")) { busy = true; target.win = 0.86; good = 3; } }
    }

    /// <summary>Two paints are poured into the bowl and stirred with a finger until a friend of the new colour jumps out.</summary>
    public sealed class MixSite : ColorSite
    {
        static readonly (int a, int b, int c)[] RECIPES = { (1, 3, 2), (0, 1, 6), (0, 3, 5), (0, 7, 4) }; static Kind kind(int i) => i == 7 ? ColorArt.WHITE : KINDS[i]; static string acc(int i) => ColorArt.ACC[i]; static readonly string[] SHAPE = { "circle", "star", "heart", "square" };
        readonly List<(int a, int b, int c)> plan = new List<(int, int, int)>(); int cur; readonly List<int> pots = new List<int>(), inBowl = new List<int>(); int pouring = -1; double pourT, level, stir, turn, outT = -1, wrong; int wrongPot = -1; readonly List<(Kind k, string s)> done = new List<(Kind, string)>(); bool stirring; double lx, ly, bx, by, bw, gy, sx, sy;
        (int a, int b, int c) now => plan[Math.min(cur, plan.Count - 1)]; public override double show => 5.5;
        public override void start() { plan.AddRange(shuffle(RECIPES.Take(3))); plan.Add(RECIPES[3]); next(); after(0.9, () => tell(question)); }
        string question => stirring ? "Zamíchej to!" : "Namíchej " + acc(now.c) + "!";
        void next() { inBowl.Clear(); pouring = -1; level = stir = 0; outT = -1; stirring = false; idle = 0; pots.Clear(); pots.AddRange(cur < 3 ? new[] { 0, 1, 3 } : new[] { 0, 1, 3, 7 }); layout(); }
        public override void layout()
        {
            row.layout(); bw = Math.min(area.w * 0.74, area.h * 0.52); double foot = area.y + area.h - 6; bx = wide ? area.cx : W / 2; by = foot - bw * 0.51 - 4; gy = by + bw * 0.24; sx = bx + bw * 0.1; sy = by + bw * 0.05;
        }
        (double x, double y, double w) pot(int i) { var p = place(i, pots.Count); double w = p.s * 0.92; return (p.x, p.y, w); }
        public override void update(double dt)
        {
            base.update(dt); wrong = Math.max(0, wrong - dt * 2); if (won >= 0) return;
            if (pouring >= 0)
            {
                pourT += dt; double aim = (inBowl.Count + Math.max(0, Math.min(1, (pourT - 0.5) / 0.8))) * 0.5; level = Math.max(level, aim);
                if (pourT > 1.75) { inBowl.Add(pouring); pouring = -1; idle = 0; if (inBowl.Count == 2) { stirring = true; tell("Zamíchej to!"); } }
            }
            if (stirring && outT < 0 && idle > 9) { idle = 5; rub(bw * 0.35); }
            if (outT >= 0) outT += dt;
        }
        void rub(double d)
        {
            if (!stirring || outT >= 0) return; idle = Math.min(idle, 0); turn += d / bw * 4.5; int was = (int)(stir * 9); stir = Math.min(1, stir + d / bw / 5.2); if ((int)(stir * 9) != was) { tone(300 + stir * 420, 0.16, "sine", 0.13, 380 + stir * 520); buzz(8); }
            if (stir < 1) return; outT = 0; var m = now; string s = SHAPE[cur % 4]; mallet(kind(m.c).note); sparkleSound(0.06); burst(bx, by, kind(m.c).color, 36, bw * 1.1); burst(bx, by, "#ffffff", 12, bw * 0.9); buzz(35);
            tell(char.ToUpper(kind(m.a).name[0]) + kind(m.a).name.Substring(1) + " a " + kind(m.b).name + " je " + kind(m.c).name + "!"); after(0.35, fanfare);
            after(3.1, () => { done.Add((kind(m.c), s)); if (++cur >= plan.Count) { cur = plan.Count - 1; stirring = false; tell("Výborně! Hurá!"); win(); } else { next(); tell(question); } });
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || outT >= 0) return; if (row.hit(x, y)) { tell(question); return; } if (stirring) { lx = x; ly = y; grab(x, y); rub(bw * 0.06); return; } if (pouring >= 0) return;
            for (int i = 0; i < pots.Count; i++)
            {
                var p = pot(i); if (Math.abs(x - p.x) > p.w * 0.6 || Math.abs(y - p.y) > p.w * 0.62) continue; int k = pots[i]; idle = 0; if (inBowl.Contains(k)) { wrong = 1; wrongPot = i; softNo(); return; }
                if (k != now.a && k != now.b) { wrong = 1; wrongPot = i; softNo(); tell("To je " + kind(k).name + "."); return; }
                pouring = k; pourT = 0; popSound(kind(k).note * 0.7); after(0.5, () => { for (int j = 0; j < 7; j++) tone(260 + j * 38, 0.13, "sine", 0.1, 420 + j * 50, j * 0.1); noise(0.75, 0.05, 900); }); return;
            }
        }
        void grab(double x, double y) { double dx = (x - bx) / (bw * 0.3), dy = (y - by) / (bw * 0.085), l = Math.max(1, Math.hypot(dx, dy)); sx = bx + dx / l * bw * 0.3; sy = by + dy / l * bw * 0.085; }
        public override void move(double x, double y, int id) { if (!stirring || won >= 0) return; double d = Math.hypot(x - lx, y - ly); lx = x; ly = y; grab(x, y); rub(Math.min(d, bw * 0.3)); }
        public override void draw()
        {
            cachedLayer("scene", "colormix" + Math.round(gy), () => { if (!Painted.kitchen("magic", gy)) { vfill(0, 0, W, gy, "#e9dcff", "#d8c4fb"); vfill(0, gy, W, H - gy, "#c9a9f2", "#9a72d8"); } }); if (won >= 0) { finale(); return; }
            var m = now; Kind a = kind(m.a), b = kind(m.b), c = kind(m.c); bool over = outT >= 0; row.draw(question, over, 0.62, d => ColorArt.ball(c, d));
            // the recipe: what makes what
            double rr = Math.min(bw * 0.075, 26), ry = row.hy + row.hr * 1.35 + rr * 1.1, step = rr * 2.9; if (ry + rr * 1.4 < by - bw * 0.16)
            {
                box(bx - step * 2.6, ry - rr * 1.4, step * 5.2, rr * 2.8, rr * 1.4, "rgba(255,253,247,.92)"); void dot(Kind k, double x, bool on) { ctx.save(); ctx.translate(x, ry); double p = on ? 1 : 1 + Math.max(0, Math.sin(t * 4)) * 0.1; ctx.scale(p, p); if (k == ColorArt.WHITE) flat(0, 0, rr * 1.04, rr * 1.04, "#aab2ca"); ColorArt.ball(k, rr); if (on) { ctx.beginPath(); ctx.moveTo(-rr * 0.4, 0); ctx.lineTo(-rr * 0.08, rr * 0.34); ctx.lineTo(rr * 0.46, -rr * 0.34); ctx.lineCap = ctx.lineJoin = "round"; ctx.lineWidth = rr * 0.3; ctx.strokeStyle = k == ColorArt.WHITE ? "#3cc46e" : "#ffffff"; ctx.stroke(); } ctx.restore(); }
                dot(a, bx - step * 1.75, inBowl.Contains(m.a)); dot(b, bx, inBowl.Contains(m.b)); dot(c, bx + step * 1.75, over); ctx.font = $"800 {Math.round(rr * 1.7)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#6a5a8c"; ctx.fillText("+", bx - step * 0.875, ry + rr * 0.1); ctx.fillText("=", bx + step * 0.875, ry + rr * 0.1);
            }
            flat(bx, by + bw * 0.5, bw * 0.4, bw * 0.05, "rgba(50,20,90,.3)");
            Kind first = inBowl.Count > 0 ? kind(inBowl[0]) : pouring >= 0 ? kind(pouring) : null, second = inBowl.Count > 1 ? kind(inBowl[1]) : inBowl.Count == 1 && pouring >= 0 && pourT > 0.6 ? kind(pouring) : null; double lv = over ? 1 - Math.min(1, outT / 0.5) * 0.3 : level; ctx.save(); ctx.translate(bx, by); ColorArt.bowl(bw, lv, first?.color, second?.color, c.color, over ? 1 : stir, turn + (second != null && !stirring ? pourT * 2 : 0)); ctx.restore();
            if (stirring && !over) { ctx.save(); ctx.translate(sx, sy); ColorArt.spoon(bw * 0.62); ctx.restore(); flat(sx, sy + bw * 0.004, bw * 0.085, bw * 0.03, mix(stir < 0.5 ? second.color : first.color, c.color, stir)); if (idle > 2.5) { double u = t * 2.6; BuildArt.hand(bx + Math.cos(u) * bw * 0.26, by + Math.sin(u) * bw * 0.08 + 10); } }
            if (over) { double k = Math.min(1, outT / 0.55), up = Ease.S(k) * bw * 0.32 + (k >= 1 ? Math.abs(Math.sin((outT - 0.55) * 6)) * bw * 0.05 : Math.sin(k * Math.PI) * bw * 0.18), r = bw * 0.21 * (0.3 + 0.7 * k); ctx.save(); ctx.translate(bx, by - up); ColorArt.buddy(c, SHAPE[cur % 4], r, 0.4, 1, 1, false); ctx.restore(); }
            shelf(); for (int i = 0; i < pots.Count; i++) if (pots[i] != pouring) { var p = pot(i); bool need = !stirring && pouring < 0 && !inBowl.Contains(pots[i]) && (pots[i] == m.a || pots[i] == m.b), used = inBowl.Contains(pots[i]); double z = need && idle > 3 ? 1 + Math.abs(Math.sin(t * 4)) * 0.07 : 1; ctx.save(); ctx.globalAlpha = used || stirring ? 0.45 : 1; ctx.translate(p.x + (i == wrongPot ? Math.sin(t * 38) * wrong * 8 : 0), p.y + (need ? Math.sin(t * 2.4 + i) * 2 : 0)); ctx.scale(z, z); ColorArt.pot(kind(pots[i]), p.w); ctx.restore(); }
            if (pouring >= 0)
            {
                int i = pots.IndexOf(pouring); var p = pot(i); double k = Ease.S(pourT / 0.5) * (1 - Ease.S((pourT - 1.4) / 0.35)), tx = bx + bw * 0.3, ty = by - bw * 0.36, x = p.x + (tx - p.x) * k, y = p.y + (ty - p.y) * k, w = p.w + (bw * 0.36 - p.w) * k, tip = Math.max(0, Math.min(1, (k - 0.55) / 0.45));
                if (pourT > 0.5 && pourT < 1.4) { double sxx = x - w * 0.44, syy = y + w * 0.24, wob = Math.sin(t * 20) * 2; ctx.beginPath(); ctx.moveTo(sxx + w * 0.1, syy - w * 0.1); ctx.quadraticCurveTo(sxx - w * 0.12 + wob, syy + w * 0.05, sxx - w * 0.14, by + bw * 0.05); ctx.lineCap = "round"; ctx.lineWidth = bw * 0.062; ctx.strokeStyle = kind(pouring).dark; ctx.stroke(); ctx.lineWidth = bw * 0.048; ctx.strokeStyle = kind(pouring).color; ctx.stroke(); }
                ctx.save(); ctx.translate(x, y); ctx.rotate(-tip * 1.35); ColorArt.pot(kind(pouring), w); ctx.restore();
            }
            else if (idle > 4 && !stirring && !over) { int i = pots.FindIndex(k => !inBowl.Contains(k) && (k == m.a || k == m.b)); if (i >= 0) { var p = pot(i); Bus.tapHand(p.x, p.y + p.w * 0.1); } }
            small();
        }
        /// <summary>Those who are already made watch from the worktop.</summary>
        void small() { double r = Math.min(bw * 0.075, 24); for (int i = 0; i < done.Count; i++) { ctx.save(); ctx.translate((wide ? area.x + r * 1.8 : 10 + r * 1.5), by + bw * (wide ? 0.38 : 0.36) - i * r * 3.1 - Math.abs(Math.sin(t * 2.5 + i)) * r * 0.15); ColorArt.buddy(done[i].k, done[i].s, r, i, outT >= 0 ? 1 : 0, outT >= 0 ? 1 : 0); ctx.restore(); } }
        void finale() { row.draw("Výborně! Hurá!", true, 0.62, d => ColorArt.ball(KINDS[2], d)); ctx.save(); ctx.translate(bx, by); ColorArt.bowl(bw, 0.9, KINDS[4].color, KINDS[1].color, KINDS[4].color, 0.3, t * 2); ctx.restore(); dance(done, by - bw * 0.13, won); }
        public override void debug(string a) { if (a.Contains("p")) { cur = 3; next(); } if (a.Contains("1")) { inBowl.Add(now.a); level = 0.5; } if (a.Contains("o")) { inBowl.Add(now.a); level = 0.62; pouring = now.b; pourT = 1.0; } if (a.Contains("2")) { inBowl.Add(now.a); inBowl.Add(now.b); level = 1; stirring = true; stir = 0.3; turn = 1.2; } if (a.Contains("e")) { rub(bw * 9); outT = 1; } if (a.Contains("w")) { foreach (var p in plan) done.Add((kind(p.c), SHAPE[done.Count])); won = 1; } }
    }

    /// <summary>A white thing: choose the right pot, then rub the colour on with a finger.</summary>
    public sealed class DyeSite : ColorSite
    {
        static readonly string[] THINGS = { "v_race", "wha_0", "x_balloon", "din_0", "w_shirt", "oct_0", "x_tractor", "p_gift", "x_rocket", "h_cap", "h_bow", "dol_0" };
        readonly List<string> plan = new List<string>(); readonly List<(string key, Kind k)> done = new List<(string, Kind)>(); int cur; Kind want; List<Kind> pots; bool chosen, busy; Layer cover; bool dirty; readonly List<(double x, double y)> pts = new List<(double, double)>(); bool[] cells, wiped; int total, clean; double px, py, pw, ph, k0, outT = -1, wrong, fingerT, fx, fy; int wrongPot = -1; bool finger; double qx, qy;
        const int G_ = Painted.GRID; public override double show => 5.5;
        public override void start() { plan.AddRange(shuffle(THINGS).Take(4)); if (round == 0) { plan.Remove("v_race"); plan.Insert(0, "v_race"); while (plan.Count > 4) plan.RemoveAt(4); } next(); after(0.9, () => tell(question)); }
        string key => plan[Math.min(cur, plan.Count - 1)]; int wi => Array.IndexOf(KINDS, want); string question => chosen ? "Maluj prstem!" : "Vybarvi " + ColorArt.ACC[wi] + "!";
        void next()
        {
            var used = done.Select(d => d.k).ToList(); want = pick(KINDS.Where(k => !used.Contains(k)).ToList()); int n = cur == 0 && round == 0 ? 2 : cur < 2 ? 3 : 4; pots = shuffle(KINDS.Where(k => k != want).ToList()).Take(n - 1).ToList(); pots.Insert((int)(Math.random() * n), want); chosen = busy = false; outT = -1; k0 = 0; clean = 0; idle = 0; finger = false; Painted.dyed(key, ColorArt.PLAIN.color, ColorArt.PLAIN.dark); cells = Painted.cells(key); wiped = new bool[G_ * G_]; total = cells == null ? 1 : cells.Count(c => c); layout();
        }
        public override void layout()
        {
            row.layout(); var i = Painted.dyed(key, ColorArt.PLAIN.color, ColorArt.PLAIN.dark); double top = row.hy + row.hr * 1.4, h = area.y + area.h - top - 14, aw = area.w * 0.82, r = i == null ? 1 : (double)i.height / i.width; pw = Math.min(aw, h * 0.84 / r); ph = pw * r; px = wide ? area.cx : W / 2; py = top + h * 0.52; dirty = true;
        }
        /// <summary>The white picture lies over the coloured one; the finger wipes it away.</summary>
        void paintCover()
        {
            dirty = false; int w = (int)Math.max(8, Math.ceil(pw * DPR)), h = (int)Math.max(8, Math.ceil(ph * DPR)); if (cover == null || cover.width != w || cover.height != h) { cover?.Release(); cover = new Layer(w, h); } var x = cover.x; x.ResetState(); x.setTransform(1, 0, 0, 1, 0, 0); x.clearRect(0, 0, w, h); x.setTransform(DPR, 0, 0, DPR, 0, 0); var i = Painted.dyed(key, ColorArt.PLAIN.color, ColorArt.PLAIN.dark); if (i != null) x.drawImage(i, 0, 0, pw, ph);
            for (int c = 0; c < wiped.Length; c++) if (wiped[c]) pts.Add(((c % G_ + 0.5) / G_ * pw, (c / G_ + 0.5) / G_ * ph));
        }
        double brush => Math.max(pw, ph) * 0.105;
        void rub(double x, double y)
        {
            if (!chosen || busy || cells == null) return; double ux = x - px + pw / 2, uy = y - py + ph / 2; var step = Wash.along(qx, qy, ux, uy, brush * 0.6); pts.AddRange(step); qx = ux; qy = uy; double r = brush * 1.15; bool any = false; foreach (var p in step) for (int c = 0; c < wiped.Length; c++) if (!wiped[c]) { double cx = (c % G_ + 0.5) / G_ * pw, cy = (c / G_ + 0.5) / G_ * ph; if (Math.hypot(cx - p.x, cy - p.y) < r) { wiped[c] = true; if (cells[c]) { clean++; any = true; } } }
            if (any) { idle = 0; if (clean % 5 == 0) tone(want.note * (0.5 + 0.5 * clean / total), 0.2, "marimba", 0.14); } if (clean < total * 0.86) return;
            busy = true; outT = 0; done.Add((key, want)); mallet(want.note); chime(); buzz(35); burst(px, py, want.color, 34, pw * 1.2); burst(px, py, "#ffc21a", 14, pw); tell("Ano! " + want.name + "!");
            after(2.3, () => { if (++cur >= plan.Count) { cur = plan.Count - 1; tell("To je krásně vybarvené!"); win(); } else { next(); tell(question); } });
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || busy) return; if (row.hit(x, y)) { tell(question); return; }
            if (chosen) { finger = true; fx = x; fy = y; qx = x - px + pw / 2; qy = y - py + ph / 2; rub(x, y); return; }
            for (int i = 0; i < pots.Count; i++) { var p = place(i, pots.Count); if (Math.abs(x - p.x) > p.s * 0.55 || Math.abs(y - p.y) > p.s * 0.55) continue; idle = 0; if (pots[i] != want) { wrong = 1; wrongPot = i; softNo(); tell("To je " + pots[i].name + "."); return; } chosen = true; fingerT = 0; fx = p.x; fy = p.y; popSound(want.note * 0.8); burst(p.x, p.y, want.color, 14, 200); tell("Maluj prstem!"); return; }
            if (Math.abs(x - px) < pw / 2 && Math.abs(y - py) < ph / 2) { softNo(); tell(question); idle = 3; }
        }
        public override void move(double x, double y, int id) { if (!finger || busy) return; fx = x; fy = y; rub(x, y); }
        public override void up(int id) { finger = false; }
        public override void update(double dt) { base.update(dt); k0 = Math.min(1, k0 + dt * 2.2); wrong = Math.max(0, wrong - dt * 2); if (outT >= 0) outT += dt; if (chosen && !finger) { fingerT += dt; if (fingerT < 1.2) { double e = Math.min(1, dt * 7); fx += (px + pw * 0.1 - fx) * e; fy += (py + ph * 0.05 - fy) * e; } } }
        public override void draw()
        {
            double fl = wide ? H * 0.6 : H * 0.52; cachedLayer("scene", "colorroom", () => { if (!Painted.place("room", 0.566, fl, 0.355, 0.475)) playroom(fl); }); if (won >= 0) { finale(); return; }
            row.draw(question, busy, 0.62, d => ColorArt.ball(want, d)); if (dirty) paintCover(); if (pts.Count > 0) { if (!busy) Wash.erase(cover.x, pts, brush); pts.Clear(); }
            double g = easeBack(k0), hop = outT >= 0 ? Math.abs(Math.sin(outT * 6)) * ph * 0.09 : 0, off = outT > 1.75 ? Ease.S((outT - 1.75) / 0.5) * (W * 0.6 + pw) : 0, sq = outT >= 0 ? Math.sin(outT * 12) * 0.03 : 0; flat(px + off, py + ph * 0.52, pw * 0.42, pw * 0.05, "rgba(60,30,60,.22)");
            ctx.save(); ctx.translate(px + off, py - hop); ctx.scale(g * (1 + sq), g * (1 - sq)); var i1 = Painted.dyed(key, want.color, want.dark); if (chosen && i1 != null) ctx.drawImage(i1, -pw / 2, -ph / 2, pw, ph); if (cover != null && outT < 0.35) { ctx.globalAlpha = outT < 0 ? 1 : 1 - outT / 0.35; ctx.drawImage(cover, -pw / 2, -ph / 2, pw, ph); ctx.globalAlpha = 1; } if (key == "v_race") foreach (var u in new[] { 0.238, 0.742 }) Painted.prop("m_wheel", -pw / 2 + u * pw, ph * 0.5 - pw * 0.075, pw * 0.225, off / pw * 6); ctx.restore();
            shelf(); for (int i = 0; i < pots.Count; i++) { var p = place(i, pots.Count); bool me = pots[i] == want; double z = me && !chosen && idle > 4 ? 1 + Math.abs(Math.sin(t * 4)) * 0.07 : 1; ctx.save(); ctx.globalAlpha = chosen && !me ? 0.4 : 1; ctx.translate(p.x + (i == wrongPot ? Math.sin(t * 38) * wrong * 8 : 0), p.y); ctx.scale(z, z); ColorArt.pot(pots[i], p.s * 0.9); ctx.restore(); if (me && !chosen && idle > 5) Bus.tapHand(p.x, p.y + p.s * 0.1); }
            if (chosen && !busy) { double b = Math.min(W, H) * 0.26, x = fx, y = fy; if (!finger && idle > 2.5) { x = px + Math.sin(t * 2.6) * pw * 0.3; y = py + Math.sin(t * 5.2) * ph * 0.12; } double wag = finger ? Math.sin(t * 14) * 0.08 : 0; ctx.save(); ctx.translate(x, y); ctx.rotate(2.7 + wag); Painted.prop("m_brush", 0, 0, b * 0.54, 0, 0.5, 0.06); ctx.restore(); flat(x, y, b * 0.13, b * 0.1, want.dark); flat(x, y - b * 0.012, b * 0.12, b * 0.088, want.color); }
            for (int i = 0; i < done.Count - (busy ? 1 : 0); i++) { double s = Math.min(58, Math.min(W, H) * 0.13); Painted.dyedFit(done[i].key, done[i].k, (wide ? area.x + s * 0.7 : s * 0.75 + i * s * 1.15), wide ? H * 0.36 + i * s * 1.1 : row.hy + row.hr * 1.4 + s * 0.45, s, Math.sin(t * 2 + i) * 0.06); }
        }
        void finale()
        {
            row.draw("To je krásně vybarvené!", true, 0.62, d => ColorArt.ball(KINDS[1], d)); double cw = Math.min(W * 0.42, area.h * 0.34), cx = wide ? area.cx : W / 2, cy = area.y + area.h * 0.58; int cols = wide ? 4 : 2; if (wide) cw = Math.min(area.w / 4.3, area.h * 0.5);
            for (int i = 0; i < done.Count; i++) { double g = easeBack(Math.max(0, Math.min(1, won * 2.2 - i * 0.18))), x = cx + (i % cols - (cols - 1) / 2.0) * cw * 1.08, y = cy + (wide ? 0 : (i / cols - 0.5) * cw * 1.05) - Math.abs(Math.sin(t * 5 + i * 0.8)) * cw * 0.12; if (g <= 0) continue; ctx.save(); ctx.translate(x, y); ctx.scale(g, g); Painted.dyedFit(done[i].key, done[i].k, 0, 0, cw * 0.94, Math.sin(t * 3 + i) * 0.06); if (done[i].key == "v_race") foreach (var u in new[] { 0.238, 0.742 }) Painted.prop("m_wheel", (u - 0.5) * cw * 0.94, cw * 0.94 * (0.21 - 0.075), cw * 0.21, t * 3); ctx.restore(); }
        }
        public override void debug(string a) { if (a.Length > 0 && char.IsLower(a[0]) && a[0] != 'w') { int n = a[0] - 'a'; if (n < THINGS.Length) { plan[0] = THINGS[n]; next(); } } k0 = 1; if (a.Contains("+")) { chosen = true; fingerT = 9; qx = pw * 0.1; qy = ph * 0.2; rub(px - pw * 0.05, py + ph * 0.1); rub(px - pw * 0.3, py + ph * 0.3); fx = px - pw * 0.3; fy = py + ph * 0.3; finger = true; } if (a.StartsWith("w")) { foreach (var p in plan) done.Add((p, KINDS[done.Count])); won = 1; } }
    }

    /// <summary>A monster that loves its own colour: drag (or tap) the right things into its mouth. Three monsters come, each full after four bites.</summary>
    public sealed class MonsterSite : ColorSite
    {
        static readonly Dictionary<int, string[]> OWN = new Dictionary<int, string[]> { { 0, new[] { "x_apple", "x_strawberry", "x_tomato", "x_cherries" } }, { 1, new[] { "x_banana", "x_cheese", "p_star", "x_corn" } }, { 2, new[] { "x_broccoli", "x_pear", "x_leaves", "x_bamboo" } }, { 3, new[] { "x_blueberry", "x_bike" } }, { 4, new[] { "x_blossom", "x_tulip" } }, { 5, new string[0] }, { 6, new[] { "x_carrot", "x_jigsaw", "x_honey" } } }; static readonly string[] SWEET = { "x_candy", "l_lolly", "x_yoyo", "x_balloon" };
        sealed class Food { public string key; public int c; public double px, py, s, fly = -1, fx, fy; public int slot; public bool held; }
        readonly List<Food> foods = new List<Food>(); readonly List<(int n, int c)> guests = new List<(int, int)>(); int cur, bites; double mx, my, mr, open, chew, joy, no, idle2, enter, lookX, lookY; bool leaving; Food held; int pid = -1; double gx, gy; readonly List<string> bag = new List<string>(); const int NEED = 4, SLOTS = 3;
        public override double show => 6; (int n, int c) now => guests[Math.min(cur, guests.Count - 1)]; string question => "Příšerka chce " + ColorArt.ACC[now.c] + "!";
        public override void start() { var cs = shuffle(new[] { 0, 1, 2, 3, 4, 5, 6 }).Take(3).ToList(); var ns = shuffle(new[] { 0, 1, 2 }).ToList(); for (int i = 0; i < 3; i++) guests.Add((ns[i], cs[i])); next(); after(1.1, () => tell(question)); }
        void next() { foods.Clear(); bag.Clear(); bites = 0; enter = 0; leaving = false; joy = 0; idle = 0; layout(); for (int i = 0; i < SLOTS; i++) fill(i); }
        public override void layout() { row.layout(); double top = row.hy + row.hr * 1.45, h = area.y + area.h - top; mr = Math.min(area.w * 0.36, h / (wide ? 3.1 : 2.95)); mx = wide ? area.cx : W / 2; my = top + h - mr * (wide ? 1.52 : 1.32); foreach (var f in foods) if (!f.held && f.fly < 0) { var p = place(f.slot, SLOTS); f.px = p.x; f.py = p.y; } }
        string treat(int c) { var all = OWN[c].Concat(SWEET).Where(k => !foods.Any(f => f.key == k && f.c == c) && !bag.Contains(k + c)).ToList(); if (all.Count == 0) { bag.Clear(); all = SWEET.ToList(); } var own = all.Where(k => OWN[c].Contains(k)).ToList(); string r = own.Count > 0 && Math.random() < 0.7 ? pick(own) : pick(all); bag.Add(r + c); return r; }
        void fill(int slot)
        {
            int right = foods.Count(f => f.c == now.c && f.fly < 0), free = SLOTS - foods.Count(f => f.fly < 0); bool want = right == 0 && free <= 1 || right < 2 && Math.random() < 0.45; int c = now.c; if (!want) { var seen = foods.Select(f => f.c).ToList(); c = pick(Enumerable.Range(0, 7).Where(k => k != now.c && !seen.Contains(k)).ToList()); }
            var p = place(slot, SLOTS); foods.Add(new Food { key = treat(c), c = c, slot = slot, px = p.x, py = p.y });
        }
        (double x, double y) mouth => (mx, my + mr * 0.34);
        void eat(Food f) { f.held = false; held = null; pid = -1; f.fly = 0; f.fx = f.px; f.fy = f.py; idle = 0; }
        void taste(Food f)
        {
            if (f.c != now.c) { softNo(); no = 1; f.fly = -1; tell("To je " + KINDS[f.c].name + "."); after(1.6, () => { if (!leaving && won < 0) tell(question); }); return; }
            foods.Remove(f); bites++; chew = 1; burst(mouth.x, mouth.y, KINDS[f.c].color, 14, mr * 2); buzz(20); for (int i = 0; i < 4; i++) { noise(0.06, 0.12, 1500 - i * 150, i * 0.17); tone(210 - i * 12, 0.08, "triangle", 0.12, 150, i * 0.17); } mallet(392 * Math.pow(2, new[] { 0, 4, 7, 12 }[Math.min(3, bites - 1)] / 12.0)); if (bites < NEED) { int sl = f.slot; tell("Mňam!"); after(0.35, () => { if (!leaving) fill(sl); }); return; }
            leaving = true; after(0.9, () => { tone(150, 0.32, "sawtooth", 0.1, 85); tone(95, 0.35, "sine", 0.2, 60, 0.05); tell("Krk!"); open = 1; }); after(1.9, () => { joy = 1; chime(); tell("Děkuju!"); burst(mx, my, "#ffc21a", 20, mr * 3); });
            after(3.7, () => { if (++cur >= guests.Count) { cur = guests.Count - 1; tell("Výborně! Hurá!"); win(); } else { next(); after(0.8, () => tell(question)); } });
        }
        public override void update(double dt)
        {
            base.update(dt); enter += dt; no = Math.max(0, no - dt * 1.4); chew = Math.max(0, chew - dt * 1.3); var m = mouth; double near = 0; Food look = held ?? foods.FirstOrDefault(f => f.fly >= 0);
            foreach (var f in foods.ToList())
            {
                if (f.fly >= 0) { f.fly += dt * 2.6; double k = Math.min(1, f.fly); f.px = f.fx + (m.x - f.fx) * k; f.py = f.fy + (m.y - f.fy) * k - Math.sin(k * Math.PI) * mr * 0.4; f.s = 1 - k * 0.45; near = 1; if (f.fly >= 1) taste(f); continue; }
                if (f.held) { f.s += (1.25 - f.s) * Math.min(1, dt * 12); near = Math.max(near, 1 - Math.max(0, Math.hypot(f.px - m.x, f.py - m.y) - mr * 0.5) / (mr * 1.6)); continue; }
                var p = place(f.slot, SLOTS); double e = Math.min(1, dt * 9); f.px += (p.x - f.px) * e; f.py += (p.y - f.py) * e; f.s += (1 - f.s) * e;
            }
            double aim = Math.max(near, chew > 0 ? Math.abs(Math.sin(chew * 13)) * 0.4 : 0); if (leaving && chew <= 0 && joy <= 0) aim = Math.max(aim, 0.1); open += (aim - open) * Math.min(1, dt * 12); double tx = 0, ty = 0.1; if (look != null) { double d = Math.max(1, Math.hypot(look.px - mx, look.py - my)); tx = (look.px - mx) / d; ty = (look.py - my) / d; } else if (won < 0) { tx = Math.sin(t * 0.8); ty = 0.5; } lookX += (tx - lookX) * Math.min(1, dt * 8); lookY += (ty - lookY) * Math.min(1, dt * 8);
        }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || held != null) return; if (row.hit(x, y)) { tell(question); return; } if (leaving) return;
            var f = foods.Where(q => q.fly < 0 && Math.hypot(q.px - x, q.py - y) < place(0, SLOTS).s * 0.6).OrderBy(q => Math.hypot(q.px - x, q.py - y)).FirstOrDefault(); if (f == null) { if (Math.hypot(x - mx, y - my) < mr) { chew = 0.5; boingSound(); } return; } held = f; f.held = true; pid = id; gx = f.px - x; gy = f.py - y; idle2 = 0; popSound(520);
        }
        public override void move(double x, double y, int id) { if (held == null || id != pid) return; idle2 += Math.hypot(x + gx - held.px, y + gy - held.py); held.px = x + gx; held.py = y + gy; }
        public override void up(int id)
        {   // a tap without moving sends it as well
            if (held == null || id != pid) return; var f = held; if (idle2 < 14 || Math.hypot(f.px - mouth.x, f.py - mouth.y) < mr * 1.25) { eat(f); return; } f.held = false; held = null; pid = -1;
        }
        void picture(Food f, double size) { if (OWN[f.c].Contains(f.key)) Painted.fit(f.key, 0, 0, size); else Painted.dyedFit(f.key, KINDS[f.c], 0, 0, size); }
        public override void draw()
        {
            double hz = wide ? H * 0.5 : H * 0.4; cachedLayer("scene", "colorforest", () => { if (!Painted.place("forest", 0.4, hz)) CookArt.meadow(); }); Painted.clouds(H * 0.04, Math.min(W, H) * 0.16); if (won >= 0) { finale(); return; }
            var g = now; row.draw(question, false, 0.62, d => ColorArt.ball(KINDS[g.c], d)); double e = Math.min(1, enter / 0.8), side = (1 - Ease.S(e)) * -(W * 0.5 + mr * 1.5), step = e < 1 ? Math.abs(Math.sin(enter * 12)) * mr * 0.12 : 0, jump = joy > 0 ? Math.abs(Math.sin(t * 7)) * mr * 0.2 : 0, fat = 1 + bites * 0.018 + chew * 0.03;
            flat(mx + side, my + mr * 1.2, mr * 0.95, mr * 0.15, "rgba(30,60,20,.3)"); ctx.save(); ctx.translate(mx + side, my + mr * 1.18 - step - jump); ctx.scale(fat, 2 - fat); ctx.translate(0, -mr * 1.18); ColorArt.monster(g.n, KINDS[g.c], mr, open, joy, lookX, lookY, no); ctx.restore();
            // four bites, one light each
            for (int i = 0; i < NEED; i++) { double q = Math.min(12, mr * 0.09), x = mx + (i - 1.5) * q * 3.2, y = my + mr * 1.42; if (y > area.y + area.h - 4) y = area.y + area.h - 6; flat(x, y, q * 1.25, q * 1.25, "#ffffff"); flat(x, y, q, q, i < bites ? KINDS[g.c].color : "#d5dcea"); }
            shelf(); foreach (var f in foods.OrderBy(q => q.held || q.fly >= 0 ? 1 : 0)) { double s = place(f.slot, SLOTS).s * 0.78 * Math.max(0.05, f.s); ctx.save(); ctx.translate(f.px, f.py + (f.held || f.fly >= 0 ? 0 : Math.sin(t * 2.4 + f.slot) * 2)); if (f.fly >= 0) ctx.rotate(f.fly * 3); if (f.held) flat(4, s * 0.42, s * 0.36, s * 0.08, "rgba(43,35,64,.2)"); picture(f, s); ctx.restore(); }
            if (idle > 5 && held == null && !leaving) { var f = foods.FirstOrDefault(q => q.c == g.c && q.fly < 0); if (f != null) { double k = Ease.S(idle % 2.6 / 1.5); BuildArt.hand(f.px + (mouth.x - f.px) * k, f.py + (mouth.y - f.py) * k); } }
        }
        void finale() { row.draw("Výborně! Hurá!", true, 0.62, d => ColorArt.ball(KINDS[now.c], d)); double r = wide ? Math.min(W / 3 / 2.7, area.h * 0.24) : W * 0.23, cx = W / 2, y0 = wide ? area.y + area.h * 0.62 : H * 0.5; foreach (int i in new[] { 0, 2, 1 }) { double g = easeBack(Math.max(0, Math.min(1, won * 2.2 - i * 0.2))), x = cx + (wide ? (i - 1) * r * 2.6 : (i - 1) * r * 1.12), y = y0 + (wide || i != 1 ? 0 : r * 2.1), hop = Math.abs(Math.sin(t * 5 + i)) * r * 0.35; if (g <= 0) continue; flat(x, y + r * 1.18, r * 0.9, r * 0.13, "rgba(30,60,20,.28)"); ctx.save(); ctx.translate(x, y - hop); ctx.scale(g, g); ColorArt.monster(guests[i].n, KINDS[guests[i].c], r, 0.35 + 0.2 * Math.sin(t * 5 + i), 1, 0, 0); ctx.restore(); } }
        public override void debug(string a) { if (a.Length > 1) { guests[0] = (a[0] - 'a', a[1] - 'a'); next(); } enter = 9; if (a.Contains("+")) { var f = foods.First(q => q.c == now.c); f.held = true; held = f; f.px = mx + mr * 0.5; f.py = my + mr * 0.7; f.s = 1.2; open = 1; bites = 2; } foreach (var f in foods) f.s = Math.max(f.s, 1); if (a.EndsWith("w")) won = 1; }
    }
}
