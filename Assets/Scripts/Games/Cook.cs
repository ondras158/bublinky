using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Vaření: a street with six houses. In each one a guest orders something, it is cooked in short steps and eaten.
    /// The recipes, shapes, colours, guests and what the food does to them change every time.</summary>
    public sealed class Cook : Build
    {
        static readonly Entry[] GAMES = { E("pizza", "Pizza", () => new Kitchen("pizza")), E("cakes", "Cukrárna", () => new Kitchen("cakes")), E("ice", "Zmrzlina", () => new Kitchen("ice")), E("burger", "Burger", () => new Kitchen("burger")), E("soup", "Polévka", () => new Kitchen("soup")), E("magic", "Kouzelná kuchyně", () => new Kitchen("magic")) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-cook";
        protected override string ask => "Co budeme vařit?";
        protected override void paintYard() => CookArt.streetYard(wide);
        protected override void paintIcon(string id) => CookArt.restaurant(id);
        static readonly string[] COOKS = { "🐻", "🐰", "🐧", "🐶", "🐷", "🐼" };
        protected override Rc cell(int i) { var (x, y, s) = CookArt.spot(i, wide); return new Rc(x - 135 * s, y - 205 * s, 270 * s, 250 * s); }
        /// <summary>The street: a house, its cook in front of it and the name on a board.</summary>
        protected override void yard()
        {
            if (Painted.ready) { painted(); return; }
            cachedLayer("scene", "yard" + id, paintYard);
            for (int i = 0; i < 6; i++)
            {
                var (x, y, s) = CookArt.spot(i, wide); int n = i; double b = i == pressed ? pressK * 0.07 : 0, side = i % 2 == 0 ? 112 : -112; if (i == 1 || i == 3) side = i == 1 ? 108 : 112; if (i == 5) side = -108;
                ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.save(); ctx.scale(1 + b, 1 - b); put(pic("home" + i, 300, 270, s, () => { ctx.translate(0, 110); CookArt.restaurant(SITES[n].id); }), 0, -110, 300, 270); ctx.restore();
                // smoke, steam, bubbles
                var (sx, sy, sc) = i == 0 ? (69.0, -190.0, "#ffffff") : i == 4 ? (-10.0, -168.0, "#ffffff") : i == 5 ? (76.0, -56.0, "#a5f56a") : (0.0, 0.0, null); if (sc != null) for (int j = 0; j < 3; j++) { double k = (t * 0.28 + j / 3.0) % 1; ctx.globalAlpha = Math.sin(k * Math.PI) * 0.75; flat(sx + Math.sin(k * 5 + j * 2) * 7 + (j - 1) * (i == 0 ? 0 : 12), sy - k * 36, (i == 5 ? 3 : 7) + k * 6, (i == 5 ? 3 : 6.5) + k * 6, sc); } ctx.globalAlpha = 1;
                // the cook
                double hop = i == pressed ? Math.sin(pressK * Math.PI) * 12 : 0, sway = Math.sin(t * 2 + i * 1.7); flat(side, 17, 26, 6, "rgba(90,50,100,.28)"); ctx.save(); ctx.translate(side, 18 - hop); ctx.rotate(sway * 0.03); ctx.scale(1, 1 + sway * 0.012);
                put(pic("cook" + i, 110, 140, s, () => { string was = Toon.style; double now = t; t = 1; Toon.style = "chef"; Toon.animal(COOKS[n], 0, 23, 92, 0.5); Toon.style = was; t = now; }), 0, -70, 110, 140); ctx.restore();
                if ((stars >> i & 1) == 1) { double k = i == last ? 1 + Math.sin(Math.min(1, pop) * Math.PI) * 0.6 : 1; starPath(-side * 0.92, -150 + Math.sin(t * 2 + i) * 3, 15 * k); ctx.lineJoin = "round"; ctx.lineWidth = 12; ctx.strokeStyle = "#b8702a"; ctx.stroke(); ctx.lineWidth = 8; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.fillStyle = "#ffc21a"; ctx.fill(); }
                ctx.restore();
                string col = CookArt.LOOKS[SITES[i].id].accent; if (SITES[i].id == "magic") col = "#7a45d8"; board(SITES[i].name, x, y + 34 * s, Math.max(13, 17 * s), col);
            }
        }
        /// <summary>The same street made of painted pictures: everything in it moves a little and one bear walks from house to house.</summary>
        void painted()
        {
            Painted.village();
            for (int i = 0; i < 6; i++)
            {
                var (x, y, s) = CookArt.spot(i, wide); x += Painted.drift(i < (wide ? 3 : 2) ? 0.8 : 1.1); ctx.save(); ctx.translate(x, y); ctx.scale(s, s);
                double q = (clock + i * 3.7) % 9, throwing = q < 0.5 ? Math.sin(q / 0.5 * Math.PI) * 0.06 : 0; meal(i, s, q, true); Painted.shop(SITES[i].id, i, i == pressed ? pressK * 0.07 : throwing, wide ? 0.85 : 1);
                if ((stars >> i & 1) == 1) { double k = i == last ? 1 + Math.sin(Math.min(1, pop) * Math.PI) * 0.6 : 1; starPath(-106, (wide ? -146 : -176) + Math.sin(t * 2 + i) * 3, 15 * k); ctx.lineJoin = "round"; ctx.lineWidth = 12; ctx.strokeStyle = "#b8702a"; ctx.stroke(); ctx.lineWidth = 8; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.fillStyle = "#ffc21a"; ctx.fill(); }
                ctx.restore();
            }
            for (int i = 0; i < 6; i++) { var (x, y, s) = CookArt.spot(i, wide); string col = CookArt.LOOKS[SITES[i].id].accent; if (SITES[i].id == "magic") col = "#7a45d8"; board(SITES[i].name, x + Painted.drift(i < (wide ? 3 : 2) ? 0.8 : 1.1), y + (wide ? 35 : 40) * s, Math.max(13, 17 * s), col); }
            for (int i = 0; i < 6; i++) { var (x, y, s) = CookArt.spot(i, wide); ctx.save(); ctx.translate(x + Painted.drift(i < (wide ? 3 : 2) ? 0.9 : 1.2), y); ctx.scale(s, s); meal(i, s, (clock + i * 3.7) % 9, false); ctx.restore(); }
            Painted.walkingBear(wide, pressed); Painted.butterflies();
        }
        static readonly string[] EATERS = { "🐱", "🐰", "🐧", "🐶", "🐷", "🐸" };
        /// <summary>The little dish a house throws out to its guest.</summary>
        static Dish sample(string id)
        {
            switch (id)
            {
                case "pizza": return new PizzaDish { sauce = "#f0452e", bake = 1 }.with("cheese", "salami", "olive", "salami", "basil", "cheese"); case "cakes": return new CakeDish { icing = "#ff8fc0", drip = 1, bake = 1, stand = false }.with("🍓", "🍓", "🫐", "🍒"); case "ice": { var d = new ConeDish(); d.scoops.Add("#ff9dc4"); d.scoops.Add("#a8e060"); return d; }
                case "burger": { var d = new BurgerDish { closed = true, stand = false }; d.layers.AddRange(new[] { "patty", "cheese", "lettuce" }); return d; } case "soup": return new SoupDish().with("🥕", "🌿", "🥕"); default: return new PotionDish();
            }
        }
        /// <summary>A guest next to house i: the house throws a dish out (from behind the roof), the guest catches it, eats it up and is happy. q = time in the round of 9 seconds.</summary>
        void meal(int i, double s, double q, bool behind)
        {
            double side = -Painted.bearSide(i, wide) * (wide ? 122 : 98), size = wide ? 92 : 78, x0 = CookArt.spot(i, wide).x, lim = size * 0.5 + 6; side = Math.max((lim * s - x0) / s, Math.min((W - x0) / s - lim, side)); double roof = wide ? -196 : -232, k = q / 1.15; if (behind && k >= 0.3) return;
            double eat = q < 1.4 ? 0 : Math.min(3, Math.floor((q - 1.4) / 0.65)), glad = q > 1.05 && q < 6 ? Math.min(1, Math.min((q - 1.05) * 4, (6 - q) * 2)) : 0, chew = q > 1.4 && q < 3.6 ? Math.abs(Math.sin(q * 11)) : 0; if (i == pressed) glad = 1;
            void dish(double x, double y, double z, double rot, double left) { if (z <= 0) return; ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.scale(z, z); if (left < 1) { ctx.beginPath(); ctx.rect(-170, -200, 340 * left, 400); ctx.clip(); } put(pic("meal" + i, 330, 330, s * 0.3, () => { double was = Kitchen.res; Kitchen.res = Math.max(0.35, s * 0.3); sample(SITES[i].id).draw(); Kitchen.res = was; }), 0, 0, 330, 330); ctx.restore(); }
            if (behind) { dish(side * k * 0.6, roof - 100 * Math.sin(Math.PI * Math.min(1, k * 0.94 + 0.06)) + 40 * (1 - k / 0.3), 0.24, k * 5, 1); return; }
            double hop = glad * (q > 3.6 || i == pressed ? Math.abs(Math.sin(q * 7)) * 14 : 0); flat(side, 25, size * 0.28, 6, "rgba(40,90,30,.3)"); ctx.save(); ctx.translate(side, 26 - hop); ctx.rotate(Math.sin(clock * 2 + i) * 0.03); ctx.scale(1 + chew * 0.03, 1 - chew * 0.035); string style = Toon.style; Toon.style = "day"; Toon.animal(EATERS[i], 0, -size * 0.49, size, q > 0.35 && q < 1.05 ? 0.9 : q > 3.6 ? glad * 0.9 : glad * 0.36); Toon.style = style; ctx.restore();
            double by = 26 - size * 0.24; if (k >= 0.3 && k < 1) { double y0 = roof, f = (k - 0.3) / 0.7, top = y0 - 100 * Math.sin(Math.PI * (0.3 * 0.94 + 0.06)); double y = (1 - f) * (1 - f) * top + 2 * f * (1 - f) * (y0 - 165) + f * f * by; dish(side * (0.18 + 0.82 * f), y, 0.24, k * Math.PI * 2, 1); }
            else if (k >= 1 && eat < 3) { dish(side, by - chew * 3, 0.24, Math.sin(clock * 5) * 0.04, 1 - eat / 3); if (q > 1.4) for (int j = 0; j < 4; j++) { double c = ((q - 1.4) * 2.2 + j / 4.0) % 1; flat(side + (j - 1.5) * 9 + Math.sin(j * 5) * 6 * c, by + c * 26, 2.4, 2, new[] { "#ffd98a", "#ff8f9f", "#c9803f", "#fff3c4" }[j]); } }
            if (q > 3.5 && q < 6.2) for (int j = 0; j < 3; j++) { double h = (q - 3.5 - j * 0.45) / 1.5; if (h <= 0 || h >= 1) continue; ctx.save(); ctx.globalAlpha *= Math.min(1, (1 - h) * 3); ctx.translate(side + (j - 1) * 20 + Math.sin(h * 6 + j) * 5, 26 - size * 0.95 - h * 46); ctx.scale(0.5 + h * 0.5, 0.5 + h * 0.5); shapePath("heart", 10); ctx.fillStyle = j == 1 ? "#ff9ac0" : "#ff5a8c"; ctx.fill(); ctx.restore(); }
        }
        public override void down(double x, double y, int id) { if (site == null && Painted.ready && Painted.tapped(x, y)) { popSound(520); return; } base.down(x, y, id); }
        /// <summary>The birthday song is played without the background music.</summary>
        public static double songUntil; public static bool quiet => now() < songUntil;
        public override void leave() { songUntil = 0; base.leave(); }
        static readonly (double f, double b)[] SONG = { (392, .75), (392, .25), (440, 1), (392, 1), (523.25, 1), (493.88, 2), (392, .75), (392, .25), (440, 1), (392, 1), (587.33, 1), (523.25, 2),
            (392, .75), (392, .25), (783.99, 1), (659.25, 1), (523.25, 1), (493.88, 1), (440, 2), (698.46, .75), (698.46, .25), (659.25, 1), (523.25, 1), (587.33, 1), (523.25, 2) };
        /// <summary>One note of the birthday song at a time, so it stops when the child leaves. Returns the time of the next note, below 0 at the end.</summary>
        public static double note(int i) { if (i >= SONG.Length) return -1; var (f, b) = SONG[i]; tone(f, b * 0.5, "triangle", 0.16); tone(f * 2, b * 0.3, "sine", 0.04); return b * 0.42; }
    }

    // ==================== what is being cooked ====================
    public sealed class Top { public string id; public double x, y, k = 1; }
    /// <summary>A dish, drawn around the middle about 280 units wide.</summary>
    public abstract class Dish
    {
        public readonly List<Top> tops = new List<Top>(); public double bake, left = 1; public bool stand = true;
        public abstract void draw();
        public virtual double topSize => 44;
        public virtual bool on(double x, double y) => Math.hypot(x, y) < 120;
        public virtual (double x, double y) spot() { for (int i = 0; i < 30; i++) { double x = rand(-120, 120), y = rand(-120, 120); if (on(x, y) && (i > 20 || tops.All(q => Math.hypot(q.x - x, q.y - y) > topSize * 0.8))) return (x, y); } return (0, 0); }
        /// <summary>The colour of what is spooned or drunk; null = the dish is bitten.</summary>
        public virtual string sip => null;
        protected void drawTops() { foreach (var q in tops) CookArt.food(q.id, q.x, q.y, topSize * easeBack(q.k)); }
        public Dish with(params string[] ids) { foreach (var id in ids) { var (x, y) = spot(); tops.Add(new Top { id = id, x = x, y = y }); } return this; }
        /// <summary>The dish with the eaten part missing.</summary>
        public void drawLeft()
        {
            if (sip != null || left >= 1) { draw(); return; } if (left <= 0) return;
            double x0 = -165 + 330 * (1 - left); ctx.save(); ctx.beginPath(); ctx.moveTo(400, -260); ctx.lineTo(400, 260); ctx.lineTo(x0, 260); for (double y = 260; y > -260; y -= 52) ctx.quadraticCurveTo(x0 + 34, y - 26, x0, y - 52); ctx.closePath(); ctx.clip(); draw(); ctx.restore();
        }
        public static Img art(string key, double w, double h, Action paint) => pic("d" + key, w, h, Kitchen.res, key == "flaskf" ? paint : () => CookArt.outlined("d" + key, paint, Kitchen.res, w, h, 2.1));
    }
    public sealed class PizzaDish : Dish
    {
        public string shape = "circle", dough = "#f7dca8", sauce; public const double K = 1.24;
        public override double topSize => 66;
        public override bool on(double x, double y) => CookArt.inside(shape, x, y, K * 0.72);
        public override void draw()
        {
            int b = (int)Math.round(bake * 4); string c = mix(dough, "#d98a35", b / 4.0 * 0.62);
            put(art("pz" + shape + dough + sauce + b, 330, 330, () =>
            {
                CookArt.path(shape, K, 0, 9); ctx.fillStyle = "rgba(80,40,10,.2)"; ctx.fill(); CookArt.path(shape, K, 0, 5); ctx.lineJoin = "round"; ctx.lineWidth = 16; ctx.strokeStyle = ctx.fillStyle = Toon.deep(c, 0.2); ctx.stroke(); ctx.fill();
                CookArt.path(shape, K); ctx.lineWidth = 16; ctx.strokeStyle = ctx.fillStyle = c; ctx.stroke(); ctx.fill(); CookArt.path(shape, K, -2, -3); ctx.lineWidth = 7; ctx.strokeStyle = shade(c, 0.35); ctx.stroke(); CookArt.path(shape, K * 0.93); ctx.fillStyle = shade(c, 0.12); ctx.fill();
                if (sauce != null) { CookArt.path(shape, K * 0.86); ctx.lineWidth = 7; ctx.strokeStyle = ctx.fillStyle = sauce; ctx.stroke(); ctx.fill(); for (int i = 0; i < 26; i++) { double a = i * 2.4, r = 14 + i * 4; if (CookArt.inside(shape, Math.cos(a) * r, Math.sin(a) * r, K * 0.8)) flat(Math.cos(a) * r, Math.sin(a) * r, 11, 6, shade(sauce, i % 2 == 0 ? 0.16 : -0.07), a); } }
            }), 0, 0, 330, 330); drawTops();
        }
    }
    public sealed class CakeDish : Dish
    {
        public string sponge = "#ffe08f", icing; public double drip, rise = 1; public bool[] lit; public double[] smoke = new double[3];
        public override double topSize => 52;
        public override bool on(double x, double y) => Math.abs(x) < 104 && y > -70 && y < 22;
        public override (double x, double y) spot() { int n = tops.Count; return (new[] { -84, 84, -30, 32, -62, 60, 2, -96, 98, 0, -44, 46 }[n % 12] + rand(-5, 5), new[] { -46, -46, -26, -26, 6, 6, 12, -14, -14, -62, -62, -62 }[n % 12] + rand(-3, 3)); }
        public override void draw()
        {
            if (stand) put(art("plate", 330, 80, () => CookArt.dishPlate(0)), 0, 74, 330, 80);
            string c = mix(shade(sponge, 0.35), sponge, bake); ctx.save(); ctx.translate(0, 84); ctx.scale(1, 0.45 + 0.55 * rise); ctx.translate(0, -84);
            if (icing != null && drip < 1) CookArt.cake(c, icing, drip); else put(art("ck" + c + icing, 260, 200, () => CookArt.cake(c, icing, 1)), 0, 0, 260, 200); ctx.restore();
            if (lit != null) for (int i = 0; i < 3; i++)
                {
                    double x = (i - 1) * 56, y = i == 1 ? -44 : -54; string q = new[] { "#ff7eb6", "#ffc21a", "#6fc4f2" }[i]; put(art("candle" + i, 20, 70, () => { box(-7, -33, 14, 66, 5, "#fffdf7"); for (int s = 0; s < 4; s++) line(q, 6, -5, -20 + s * 15, 5, -28 + s * 15); }), x, y - 30, 20, 70);
                    if (lit[i]) { glow(x, y - 82, 34, 34, "255,214,77", 0.6); CookArt.flame(x + Math.sin(t * 9 + i) * 1.5, y - 63, 34 * (1 + 0.08 * Math.sin(t * 20 + i * 3))); } else if (smoke[i] > 0) for (int s = 0; s < 3; s++) flat(x + Math.sin(t * 3 + s) * 7, y - 74 - s * 14 - (1 - smoke[i]) * 30, 7 + s * 3, 7 + s * 3, "rgba(190,190,205," + (smoke[i] * 0.55).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")");
                }
            drawTops();
        }
    }
    public sealed class PancakeDish : Dish
    {
        public int n; public string syrup; public override double topSize => 58;
        double y0 => 66 - n * 21;
        public override bool on(double x, double y) => Math.pow(x / 104, 2) + Math.pow((y - y0) / 40, 2) < 1;
        public override (double x, double y) spot() { int i = tops.Count; return (new[] { 0, -52, 52, -28, 28, -76, 76, 0, -52, 52 }[i % 10], y0 + new[] { -6, 4, 4, -20, -20, -8, -8, 14, -24, -24 }[i % 10]); }
        public override void draw()
        {
            if (stand) put(art("plate", 330, 80, () => CookArt.dishPlate(0)), 0, 74, 330, 80);
            for (int i = 0; i < n; i++) put(art("pancake", 260, 90, one), Math.sin(i * 2.3) * 5, 66 - i * 21, 260, 90);
            if (syrup != null && n > 0) { double y = y0 + 15; put(art("syrup" + syrup, 230, 120, () => { flat(0, -14, 84, 24, syrup); foreach (var (u, h) in new[] { (-62.0, 46.0), (-18.0, 62.0), (30.0, 40.0), (66.0, 52.0) }) box(u - 9, -14, 18, h, 9, syrup); flat(-24, -22, 30, 5, "rgba(255,255,255,.45)"); }), 0, y, 230, 120); }
            drawTops();
        }
        static void one() { flat(0, 8, 118, 32, "#b86a26"); flat(0, 3, 118, 32, "#f5c06a"); flat(0, -2, 114, 29, "#d98a3a"); flat(0, -4, 96, 22, "#e8a24e"); flat(-30, -10, 34, 6, "rgba(255,240,200,.35)"); }
    }
    public sealed class ConeDish : Dish
    {
        public readonly List<string> scoops = new List<string>(); public readonly List<double> pop = new List<double>(); public override double topSize => 46;
        public override bool on(double x, double y) { for (int i = 0; i < Math.max(1, scoops.Count); i++) if (Math.hypot(x, y - at(i)) < 40) return true; return false; }
        public static double at(int i) => 10 - i * 52;
        public override (double x, double y) spot() { int i = tops.Count, s = Math.max(1, scoops.Count); double a = i * 2.4; return (Math.cos(a) * 25, at(s - 1 - i % s) + Math.sin(a) * 20 - 4); }
        public override void draw()
        {
            put(art("cone", 130, 170, () => CookArt.waffle(0, -70, 100, 150)), 0, 104 - 20, 130, 170);
            for (int i = 0; i < scoops.Count; i++) { string c = scoops[i]; double q = i < pop.Count ? easeBack(Math.min(1, pop[i])) : 1; put(art("scoop" + c, 116, 116, () => CookArt.scoop(0, 0, 46, c)), 0, at(i), 116 * q, 116 * q); }
            drawTops();
        }
    }
    public sealed class LollyDish : Dish
    {
        public string shape = "star", col = "#ff7eb6"; public double fill = 1; public bool mould; public override double topSize => 68;
        public override bool on(double x, double y) => CookArt.inside(shape, x, y, 0.82);
        public override (double x, double y) spot() { int i = tops.Count; if (i == 0) return (0, -8); if (i == 1) return (0, 36); return base.spot(); }
        public override void draw()
        {
            put(art("stick", 40, 100, () => { box(-13, -46, 26, 94, 13, "#c98a48"); box(-13, -46, 21, 92, 11, "#f5cf94"); }), 0, 134, 40, 100);
            if (mould) { put(art("mould" + shape, 300, 310, () => { CookArt.path(shape, 1.02); ctx.lineJoin = "round"; ctx.lineWidth = 34; ctx.strokeStyle = "#5b86d6"; ctx.stroke(); CookArt.path(shape, 1.02); ctx.lineWidth = 24; ctx.strokeStyle = "#a9ccf7"; ctx.stroke(); ctx.fillStyle = "#6f9fe0"; ctx.fill(); }), 0, 0, 300, 310); if (fill < 1) { if (fill > 0.01) { ctx.save(); CookArt.path(shape); ctx.clip(); double y = 135 - 272 * fill; ctx.fillStyle = col; ctx.beginPath(); ctx.moveTo(-160, 170); for (int i = 0; i <= 16; i++) ctx.lineTo(-160 + i * 20, y + Math.sin(i * 0.9 + t * 7) * 4); ctx.lineTo(160, 170); ctx.closePath(); ctx.fill(); ctx.restore(); } return; } }
            put(art("lolly" + shape + col, 290, 300, () => { CookArt.path(shape, 1, 0, 6); ctx.fillStyle = Toon.deep(col, 0.2); ctx.fill(); CookArt.path(shape); ctx.fillStyle = lin(0, -130, 0, 130, shade(col, 0.45), col); ctx.fill(); CookArt.path(shape, 0.84); ctx.lineWidth = 5; ctx.strokeStyle = "rgba(255,255,255,.5)"; ctx.stroke(); flat(-44, -40, 9, 20, "rgba(255,255,255,.65)", 0.5); }), 0, 0, 290, 300);
            drawTops();
        }
    }
    public sealed class BurgerDish : Dish
    {
        public string patty = "patty"; public readonly List<string> layers = new List<string>(); public bool closed, fries; public double lid = 1, last = 1;
        public double height => 34 + layers.Sum(CookArt.layerH);
        static void one(string id, double x, double y) => put(art("bl" + id, 240, 130, () => CookArt.layer(id)), x, y, 240, 130);
        public override void draw()
        {
            if (stand) put(art("plate", 330, 80, () => CookArt.dishPlate(0)), 0, 92, 330, 80); if (fries) { ctx.save(); ctx.translate(108, 62); ctx.scale(0.62, 0.62); friesBox(1); ctx.restore(); ctx.save(); ctx.translate(-36, 18); ctx.scale(0.82, 0.82); ctx.translate(0, 0); }
            double y = 70; one("bun", 0, y); y -= 34; for (int i = 0; i < layers.Count; i++) { double h = CookArt.layerH(layers[i]), d = i == layers.Count - 1 ? (1 - Math.min(1, last)) * -60 : 0; one(layers[i], 0, y + 17 - h / 2 + d); y -= h; } if (closed) one("top", 0, y - 4 - (1 - lid) * 150);
            if (fries) ctx.restore();
        }
        public static void friesBox(double gold) { string c = mix("#fff6d8", "#ffc83a", gold); int g = (int)Math.round(gold * 4); put(art("fries" + g, 150, 190, () => { for (int i = 0; i < 9; i++) { ctx.save(); ctx.translate(-48 + i * 12, -20 - i * 7 % 24); ctx.rotate((i - 4) * 0.05); box(-7, -44, 15, 90, 4, Toon.deep(c, 0.14)); box(-7, -44, 11, 90, 4, c); ctx.restore(); } shape("#e2382c", -62, -6, 62, -6, 48, 86, -48, 86); shape("#ff5a48", -62, -6, 40, -6, 30, 86, -48, 86); flat(0, 40, 22, 22, "#ffd12e"); CookArt.face(0, 36, 0.6); }), 0, 0, 150, 190); }
    }
    public sealed class SoupDish : Dish
    {
        public string col = "#ff8a3a", bowl = "#5cc8ff"; public override double topSize => 54; public override string sip => col;
        public override bool on(double x, double y) => Math.pow(x / 96, 2) + Math.pow((y + 22) / 30, 2) < 1;
        public override (double x, double y) spot() { double a = tops.Count * 2.4, r = tops.Count == 0 ? 0 : 0.45 + tops.Count % 3 * 0.22; return (Math.cos(a) * r * 100, -20 + Math.sin(a) * r * 30); }
        public override void draw()
        {
            put(art("soup" + bowl, 320, 290, () => CookArt.vesselBack("bowl", bowl)), 0, 0, 320, 290); if (left <= 0.02) return; double q = 0.62 + 0.34 * left; flat(0, -24 + (1 - q) * 30, 128 * q, 44 * q, Toon.deep(col, 0.1)); flat(0, -26 + (1 - q) * 30, 122 * q, 40 * q, col); flat(-34 * q, -40 + (1 - q) * 30, 40 * q, 6 * q, "rgba(255,255,255,.35)");
            ctx.save(); ctx.translate(0, (1 - q) * 30); ctx.scale(q, q); for (int i = 0; i < tops.Count; i++) if (i < Math.ceil(tops.Count * left)) { var p = tops[i]; CookArt.food(p.id, p.x, p.y + Math.sin(t * 2 + i) * 1.5, topSize * easeBack(p.k)); } ctx.restore();
            for (int i = 0; i < 3; i++) { double k = (t * 0.35 + i / 3.0) % 1; ctx.globalAlpha = (1 - k) * Math.min(1, k * 5) * 0.55; flat((i - 1) * 46 + Math.sin(k * 6 + i) * 8, -60 - k * 60, 12 + k * 12, 10 + k * 10, "#ffffff"); } ctx.globalAlpha = 1;
        }
    }
    public sealed class PotionDish : Dish
    {
        public string col = "#a06cf5"; public override string sip => col;
        public override void draw()
        {
            put(art("flaskb", 220, 270, () => { flat(0, 118, 84, 12, "rgba(30,15,60,.3)"); box(-26, -118, 52, 90, 14, "rgba(220,238,252,.95)"); flat(0, 38, 88, 84, "rgba(220,238,252,.95)"); }), 0, 0, 220, 270); string c = col == "rainbow" ? Kitchen.hue(t * 0.35) : col;
            if (left > 0.02) { double h = 150 * left; ctx.save(); ctx.beginPath(); ctx.ellipse(0, 38, 77, 73, 0, 0, Math.PI * 2); ctx.clip(); ctx.fillStyle = c; ctx.fillRect(-90, 112 - h, 180, h + 10); flat(0, 112 - h, 78, 11, shade(c, 0.4)); for (int i = 0; i < 6; i++) { double k = (t * (0.4 + i * 0.07) + i * 0.3) % 1; flat(-46 + i * 19, 104 - k * h * 0.95, 4 + i % 3 * 2, 4 + i % 3 * 2, "rgba(255,255,255,.55)"); } ctx.restore(); }
            put(art("flaskf", 220, 270, () => { box(-32, -126, 64, 18, 8, "#ffffff"); flat(-46, 12, 10, 26, "rgba(255,255,255,.7)", 0.5); starPath(0, 44, 22); ctx.fillStyle = "#ffe45c"; ctx.fill(); }), 0, 0, 220, 270);
        }
    }

    // ==================== the kitchen that leads through the steps ====================
    public sealed class Guest { public Pet pet; public double x, y, s, jump, chew, open; public string react; public double rt; public int bites; public bool hat; }

    /// <summary>One house: puts a recipe together and leads through its steps.</summary>
    public sealed class Kitchen : Site
    {
        public readonly string house; public Kitchen(string house) { this.house = house; }
        public static double res = 1; public double S = 1, ox, oy, gy; public readonly AskRow row = new AskRow(); public Dish dish, want; public string dishName, effect; public List<Guest> guests = new List<Guest>();
        readonly List<Step> steps = new List<Step>(); int at; double slide = -1; bool swapped; public int n; public Step step => steps[at];
        /// <summary>What is peeled in this recipe (it is chopped without its skin).</summary>
        public IEnumerable<string> peeled => steps.OfType<PeelStep>().Select(q => q.id);
        public override double show => 5.5;
        static readonly string[] HUE = { "#ff5a6e", "#ff9a3a", "#ffd12e", "#6fd84a", "#3cc8c0", "#4b97ff", "#a06cf5", "#ff7ec8" };
        public static string hue(double k) { k = (k % 1 + 1) % 1 * 8; int i = (int)k; return mix(HUE[i % 8], HUE[(i + 1) % 8], Math.round((k - i) * 5) / 5); }

        public override void start() { string key = "bublinky-cook-" + house; int c = PlayerPrefs.GetInt(key, 0); PlayerPrefs.SetInt(key, c + 1); PlayerPrefs.Save(); plan(c); }
        static T of<T>(int n, params T[] a) => a[(n % a.Length + a.Length) % a.Length];
        void plan(int c)
        {
            n = c; steps.Clear(); at = 0; slide = -1; effect = null; guests = shuffle(PETS.Where(p => Painted.ready ? p.e != "🐻" : p.e != "🐘")).Take(house != "magic" && c % 3 == 2 ? 2 : 1).Select(p => new Guest { pet = p }).ToList();
            steps.Add(new OrderStep()); Debug.Log("Bublinky: cook " + house + " " + c);
            switch (house)
            {
                case "pizza":
                    {
                        dishName = "pizzu"; string sh = of(c, "circle", "heart", "star", "cat", "fish", "flower", "bear"), sauce = of(c, "#f0452e", "#ffc84a", "#7cc04a"), dough = of(c, "#f7dca8", "#f7dca8", "#ffc4d4", "#f7dca8", "#c8eab0"); string veg = of(c, "tomato", "pepper", "mushroom", "onion"); PizzaDish P() => new PizzaDish { shape = sh, sauce = sauce, dough = dough };
                        var d = P(); d.sauce = null; dish = d; var w = P(); w.bake = 1; var tops = new[] { "cheese", CookArt.SLICE[veg] }.Concat(shuffle(new[] { "salami", "olive", "basil", "ham", "s_mushroom", "pineapple", "s_tomato", "s_pepper" }.Where(q => q != CookArt.SLICE[veg])).Take(4)).ToArray(); want = w.with(tops[0], tops[1], tops[2], tops[3], tops[0], tops[2]);
                        var bowl = new Vessel("bowl", of(c, "#5cc8ff", "#ff9dc4", "#8fe07c")); steps.Add(new GatherStep(bowl, "Dej všechno do mísy!", "flour", "water", of(c, "oil", "butter"), "salt")); steps.Add(new StirStep(bowl, "Zamíchej těsto!", dough)); steps.Add(new RollStep(dough)); steps.Add(new CutStep(sh, dough)); steps.Add(new SpreadStep(sauce));
                        steps.Add(new ChopStep(veg)); steps.Add(new DecoStep("Ozdob pizzu!", tops)); steps.Add(new HeatStep("oven")); break;
                    }
                case "cakes":
                    if (c % 3 != 1)
                    {
                        dishName = "dortík"; string sp = of(c / 2, "#ffe08f", "#a5673f", "#ffb8cf"), ic = of(c, "#ff8fc0", "#7cc6f0", "#fffaf2", "#b48cff"); dish = new CakeDish { sponge = sp, rise = 0 }; var w = new CakeDish { sponge = sp, icing = ic, drip = 1, bake = 1, lit = new[] { true, true, true } }; var tops = shuffle(new[] { "🍓", "🍒", "🫐", "cream", "sugarstar", "heart", "choco", "🌸", "🍬", "s_kiwi" }).Take(6).ToArray(); want = w.with(tops[0], tops[1], tops[2], tops[0], tops[1]);
                        var bowl = new Vessel("bowl", of(c, "#ff9dc4", "#8fd8ff", "#ffd66b")); steps.Add(new GatherStep(bowl, "Dej všechno do mísy!", "egg", "flour", sp == "#a5673f" ? "cocoa" : "sugar", "egg", "🥛")); steps.Add(new StirStep(bowl, "Míchej, míchej!", shade(sp, 0.2))); steps.Add(new HeatStep("oven")); steps.Add(new IcingStep()); steps.Add(new DecoStep("Ozdob dort!", tops)); steps.Add(new CandleStep());
                    }
                    else
                    {
                        dishName = "palačinky"; string sy = of(c / 3, "#7a3f1e", "#ff4f6b", "#ffb21e"); dish = new PancakeDish(); var tops = shuffle(new[] { "🍓", "s_banana", "🫐", "cream", "butter", "s_kiwi", "🍒", "choco" }).Take(6).ToArray(); want = new PancakeDish { n = 3, syrup = sy }.with(tops[0], tops[1], tops[2]);
                        var bowl = new Vessel("bowl", "#8fe07c"); steps.Add(new GatherStep(bowl, "Dej všechno do mísy!", "egg", "flour", "🥛", "sugar")); steps.Add(new StirStep(bowl, "Míchej, míchej!", "#ffe6a8")); steps.Add(new FryStep(true)); steps.Add(new ChopStep(of(c / 3, "banana", "strawberry", "kiwi"))); steps.Add(new DecoStep("Ozdob palačinky!", tops) { sauce = sy });
                    }
                    break;
                case "ice":
                    {
                        var fr = of(c, ("🍓", "strawberry", "#ff7a9c"), ("🍌", "banana", "#ffe07a"), ("🫐", "kiwi", "#9a8cf5"), ("🍒", "strawberry", "#f0506e"), ("s_kiwi", "kiwi", "#a8e060")); var bl = new Vessel("blender", of(c, "#ff7eb6", "#5cc8ff", "#ffc21a")); steps.Add(new GatherStep(bl, "Hoď ovoce do mixéru!", fr.Item1, "🥛", fr.Item1, "sugar", fr.Item1)); steps.Add(new BlendStep(bl, fr.Item3));
                        if (c % 2 == 0)
                        {
                            dishName = "zmrzlinu"; var cs = new[] { fr.Item3 }.Concat(shuffle(new[] { "#fff3cf", "#8a5230", "#8fe0b8", "#ff9dc4", "#8fd0ff", "#ffb45a" }).Take(3)).ToArray(); dish = new ConeDish(); var w = new ConeDish(); w.scoops.AddRange(new[] { cs[1], cs[0], cs[2] }); var tops = shuffle(new[] { "sprinkles", "🍒", "choco", "wafer", "sugarstar", "heart", "🍓", "eyes" }).Take(6).ToArray(); want = w.with(tops[0], tops[1], tops[2]); steps.Add(new ScoopStep(cs)); steps.Add(new DecoStep("Ozdob zmrzlinu!", tops));
                        }
                        else
                        {
                            dishName = "nanuk"; string sh = of(c / 2, "cat", "star", "bear", "rocket", "heart", "fish"); dish = new LollyDish { shape = sh, col = fr.Item3, fill = 0, mould = true }; want = new LollyDish { shape = sh, col = fr.Item3 }.with("eyes", "smile", "sprinkles"); steps.Add(new FillStep()); steps.Add(new HeatStep("freezer")); steps.Add(new DecoStep("Ozdob nanuk!", "eyes", "smile", "sprinkles", "🍓", "sugarstar", "choco"));
                        }
                        break;
                    }
                case "burger":
                    {
                        dishName = "hamburger"; string pa = of(c, "patty", "chicken"), veg = of(c, "tomato", "cucumber", "onion"); bool fr = c % 2 == 1; dish = new BurgerDish { patty = pa }; var w = new BurgerDish { closed = true, fries = fr }; w.layers.AddRange(new[] { "lettuce", pa, "cheese", veg }); want = w;
                        steps.Add(new FryStep(false) { food = pa }); steps.Add(new ChopStep(veg)); if (fr) { steps.Add(new PeelStep("potato")); steps.Add(new ChopStep("potato")); steps.Add(new HeatStep("fryer")); } steps.Add(new StackStep(pa, "cheese", "lettuce", veg, "yolk", "ketchup")); break;
                    }
                case "soup":
                    {
                        dishName = "polévku"; var r = of(c, (new[] { "carrot", "onion", "potato" }, "#ffa23a"), (new[] { "tomato", "pepper", "onion" }, "#f2543a"), (new[] { "mushroom", "potato", "carrot" }, "#f0d9a0"), (new[] { "cucumber", "potato", "onion" }, "#8fcc5a")); dish = new SoupDish { col = r.Item2, bowl = of(c, "#5cc8ff", "#ffc21a", "#ff9dc4") }; var tops = new[] { "crouton", "noodle", CookArt.SLICE[r.Item1[0]] == "chip" ? "basil" : CookArt.SLICE[r.Item1[0]], "basil", "cream", "s_mushroom" }; want = new SoupDish { col = r.Item2, bowl = ((SoupDish)dish).bowl }.with(tops[0], tops[3], tops[2]);
                        var pot = new Vessel("pot", of(c, "#ff6b5c", "#4b97ff", "#a06cf5", "#3cc46e")) { liquid = "#a8e0ff", level = 0.55 }; string pe = r.Item1.First(q => q == "carrot" || q == "potato" || q == "cucumber" || q == "tomato"); if (pe != "tomato") steps.Add(new PeelStep(pe)); steps.Add(new ChopStep(r.Item1[0], r.Item1[1])); steps.Add(new GatherStep(pot, "Hoď to do hrnce!", r.Item1.Select(q => CookArt.SLICE[q] == "chip" ? "potato" : CookArt.SLICE[q]).Concat(new[] { "salt", "basil" }).ToArray()));
                        steps.Add(new HeatStep("pot") { pot = pot }); steps.Add(new StirStep(pot, "Zamíchej polévku!", r.Item2) { soup = true }); steps.Add(new DecoStep("Co dáme do polévky?", tops)); break;
                    }
                default:
                    { dishName = "lektvar"; dish = new PotionDish(); want = new PotionDish { col = "rainbow" }; var ca = new Vessel("cauldron", "#4e4874") { liquid = "#bfe8ff", level = 0.5, boil = 0.4 }; steps.Add(new BrewStep(ca)); steps.Add(new StirStep(ca, "Čáry máry! Zamíchej lektvar.", null) { soup = true }); break; }
            }
            steps.Add(new ServeStep()); foreach (var s in steps) s.k = this; begin();
        }
        void begin() { step.T = 0; step.idle = 0; layout(); step.start(); if (step.ask != null) { row.jump = 1; say(step.ask, true); } Debug.Log("Bublinky: step " + step.GetType().Name + " " + string.Join(" ", new[] { ox, oy, S }.Select(q => q.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))) + " | " + step.probe); }
        public override void layout()
        {
            row.layout(46); bool sh = step.shelf; double y0 = row.bottom + 10, x0 = wide && H < 520 ? 66 : 8, x1 = W - 8, y1 = H - 10 - SAFE_B; if (sh) { if (wide) x1 = Build.tray.x - 12; else y1 = Build.tray.y - 12; } double w = x1 - x0, h = y1 - y0; S = Math.min(w / 400, h / 330); ox = x0 + w / 2; oy = y0 + h / 2; if (!wide && !sh) oy -= h * 0.05; res = S; gy = oy + 66 * S;
            tr = Math.max(30, Math.min(46, Math.min(W, H) * 0.062)); tx = x1 - tr - 8; ty = y1 - tr - 8; foreach (var s in steps) s.layout();
        }
        double tr, tx, ty;
        // the green button that says "finished"
        public bool tickHit(double x, double y) => Math.hypot(x - tx, y - ty) < tr * 1.35;
        public void tick(bool on) { if (!on) return; double r = tr * (1 + Math.sin(t * 5) * 0.05); Bus.button(tx, ty, r, "#3cc46e"); line("#ffffff", r * 0.2, tx - r * 0.36, ty + r * 0.02, tx - r * 0.08, ty + r * 0.3, tx + r * 0.4, ty - r * 0.28); }
        public (double x, double y) tickAt => (tx, ty);
        public void done() { if (slide < 0) { slide = 0; swapped = false; } }
        public void end() => win();
        public override void update(double dt)
        {
            row.update(dt); happy = Math.max(0, happy - dt); if (slide >= 0)
            {
                slide += dt * 2.4; if (slide >= 0.5 && !swapped) { swapped = true; if (at < steps.Count - 1) at++; begin(); }
                if (slide >= 1) slide = -1; return;
            }
            var s = step; s.T += dt; s.idle += dt; foreach (var q in dish.tops) q.k = Math.min(1, q.k + dt * 4); s.update(dt); if (s.ended) { s.wait -= dt; if (s.wait <= 0 && !(s is ServeStep)) done(); }
        }
        public void backdrop(bool above) { if (above) cachedLayer("scene", "table" + house, () => CookArt.table(house)); else cachedLayer("scene", "kit" + house + Math.round(gy), () => { if (Painted.kitchen(house, gy)) { Gfx.Flush(); Painted.free(q => q.StartsWith("k_")); } else CookArt.kitchen(house, gy); }); }
        public override void draw()
        {
            var s = step; backdrop(s.above); double dx = 0; if (slide >= 0) { double k = slide < 0.5 ? slide * 2 : (1 - slide) * 2; dx = (slide < 0.5 ? -1 : 1) * k * k * W * 1.05; }
            ctx.save(); ctx.translate(ox + dx, oy); ctx.scale(S, S); drawCook(s); s.draw(); ctx.restore(); ctx.save(); ctx.translate(Math.abs(dx) * (wide ? 0.5 : 0), Math.abs(dx) * (wide ? 0 : 0.5)); s.over(); ctx.restore();
            if (slide >= 0) { double a = 1 - Math.abs(slide * 2 - 1); ctx.globalAlpha = a * a * 0.9; ctx.fillStyle = shade(CookArt.LOOKS[house].wall, 0.4); ctx.fillRect(0, 0, W, H); ctx.globalAlpha = 1; }
            row.draw(s.ask ?? "", true, s.sign == null ? 0.95 : 0.8, d => { if (s.sign == null) { ctx.scale(d / 165, d / 165); bool st = want.stand; want.stand = false; want.draw(); want.stand = st; } else CookArt.food(s.sign, 0, 0, d * 2.1); });
        }
        (double, double) un(double x, double y) => ((x - ox) / S, (y - oy) / S);
        public override void down(double x, double y, int id) { if (row.hit(x, y)) { row.jump = 1; if (step.ask != null) say(step.ask, true); return; } if (slide >= 0) return; var s = step; s.idle = 0; if (s.ended && !(s is ServeStep)) return; if (s.shelf && s.sh != null && s.sh.down(x, y, id)) return; var (u, v) = un(x, y); s.down(u, v, id, x, y); }
        public override void move(double x, double y, int id) { if (slide >= 0) return; var s = step; if (s.sh != null && s.sh.move(x, y, id)) { s.idle = 0; return; } if (s.ended && !(s is ServeStep)) return; var (u, v) = un(x, y); s.move(u, v, id); }
        public override void up(int id) { var s = step; if (s.sh != null && s.sh.up(id)) return; s.up(id); }
        /// <summary>g3.2 = the third variant of the recipe, at its second step; add e to finish that step.</summary>
        public override void debug(string a)
        {
            var p = a.TrimStart('g').TrimEnd('e').Split('.'); plan(int.Parse(p[0])); if (p.Length < 2) return; int to = Math.min(steps.Count - 1, int.Parse(p[1])); while (at < to) { step.skip(); at++; begin(); } if (a.EndsWith("e")) step.demo();
        }

        // ---------- guests ----------
        public void place(bool order)
        {
            int m = guests.Count; for (int i = 0; i < m; i++) { var g = guests[i]; g.s = m == 1 ? 74 : 60; g.x = m == 1 ? (order ? -82 : cook ? 58 : 0) : (i * 2 - 1) * 112; g.y = m == 1 ? -52 : -36; }
        }
        /// <summary>The bear who cooks stands behind the worktop.</summary>
        bool cook => Painted.ready; public double happy;
        void drawCook(Step s)
        {
            if (!cook || s.above || !(s.cookAt is double x)) return; double k = easeBack(Math.min(1, s.T * 2)), h = s.cookH;
            ctx.save(); ctx.beginPath(); ctx.rect(-900, -600, 1800, 666); ctx.clip(); x = Math.max(x, -ox / S + h * 0.47); ctx.translate(x, 66 + h * 0.4 + (1 - k) * h * 0.3 - Math.abs(Math.sin(happy * 6)) * 12); Painted.bear(h, s.T < 2.2 && s.T > 0.3 || happy > 0 ? 1 : 0, happy > 0 || s.T < 0.9 ? 1 : 0, 0, 0); ctx.restore();
        }
        public void drawGuest(Guest g, double pop = 1)
        {
            double s = g.s, rt = g.rt, bob = Math.sin(t * 2.4 + g.x) * 2 - Math.abs(Math.sin(g.jump * Math.PI * 2)) * g.jump * 30, rot = 0, size = 1, dx = 0; var pet = g.pet; bool go = g.react != null; string r = g.react ?? "";
            if (r == "dance" || r == "music") { dx = Math.sin(rt * 7) * 16; rot = Math.sin(rt * 7) * 0.14; bob -= Math.abs(Math.sin(rt * 7)) * 14; } if (r == "jump" || r == "hearts") bob -= Math.abs(Math.sin(rt * 6)) * 34; if (r == "spin") { double k = Math.min(1, rt % 1.8 / 1.1); rot = k * k * (3 - 2 * k) * Math.PI * 2; bob -= Math.sin(k * Math.PI) * 30; } if (r == "spicy") dx = Math.sin(rt * 40) * 2.5;
            if (r == "float") bob -= Math.min(1, rt * 0.7) * 22 + Math.sin(rt * 2) * 10; if (r == "giant") size = 1 + 0.42 * easeBack(Math.min(1, rt)); if (r == "tiny") size = 1 - 0.55 * easeBack(Math.min(1, rt));
            if (effect != null && go) { string c = r == "rainbow" ? hue(rt * 0.4) : effect; pet = new Pet { e = pet.e, n = pet.n, g = pet.g, ears = pet.ears, bow = pet.bow, c = mix(g.pet.c, c, 0.85), ear = mix(g.pet.ear, Toon.deep(c, 0.12), 0.85), light = mix(g.pet.light, shade(c, 0.6), 0.6) }; }
            ctx.save(); ctx.translate(g.x + dx, g.y + bob + (1 - pop) * 200 + s * 1.3); ctx.scale(size, size); ctx.rotate(rot); ctx.translate(0, -s * 1.3);
            if (r == "float") { flat(0, s * 0.35, s * 1.56, s * 1.56, "rgba(200,235,255,.35)"); }
            var (mx, my) = mouth(pet); bool wideOpen = g.open > 0.05 && g.chew <= 0, art = Painted.has(pet.e); double lift = go && r != "lick" && r != "spicy" ? 1 : g.jump;
            if (art)
            {
                double q = Math.abs(Math.sin(g.chew * 14)); int f = r == "spicy" || r == "lick" ? Painted.SHUT : go ? Painted.LAUGH : g.chew > 0 ? q > 0.55 ? Painted.LAUGH : Painted.SHUT : wideOpen ? Painted.WIDE : g.jump > 0.15 ? Painted.LAUGH : (t + g.x * 0.013) % 3.4 < 0.16 ? Painted.SHUT : Painted.CALM;
                string tint = r == "spicy" ? "#ff3c28" : effect != null && go ? r == "rainbow" ? hue(rt * 0.4) : effect : null; my = 0.5; Painted.animal(pet.e, s, f, lift, r == "spicy" ? Math.sin(rt * 26) * 0.03 : 0, g.chew > 0 ? q * 0.05 : wideOpen ? -0.03 : 0, tint, r == "spicy" ? 0.3 + Math.sin(rt * 8) * 0.08 : 0.42, r == "spicy");
            }
            else
            {
            Toon.plump(0, s * 1.5, s * 0.86, s * 0.92, pet.c); Toon.plump(0, s * 1.62, s * 0.55, s * 0.7, pet.light); Toon.petShirt(pet.e, 0, 0, s, s * 1.5, s * 0.86, s * 0.92); string sl = Toon.sleeveOf(pet.e); foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * s * 0.68, s * 1.06); ctx.rotate(sd * (-0.35 - lift * (1.9 + Math.sin(t * 12) * 0.2))); Toon.plump(0, s * 0.3, s * 0.2, s * 0.42, pet.c); if (sl != null) { Toon.plump(0, s * 0.18, s * 0.225, s * 0.31, sl); } ctx.restore(); }
            string mood = r == "spicy" ? "squint" : go || g.chew > 0 && g.chew < 0.4 ? "glad" : "normal"; head(pet, 0, 0, s, new PetFace { mood = mood, shake = r == "spicy" ? 0.4 : 0, lookY = wideOpen ? 0.6 : 0 });
            if (r == "spicy") flat(0, s * 0.1, s * 0.9, s * 0.8, "rgba(255,60,40," + (0.28 + Math.sin(rt * 8) * 0.08).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")");
            if (wideOpen) { flat(0, my * s + s * 0.1, s * 0.25 * g.open, s * 0.27 * g.open, "#8d2640"); flat(0, my * s + s * 0.21, s * 0.15 * g.open, s * 0.11 * g.open, "#ff7e9a"); }
            if (g.chew > 0) { double q = Math.abs(Math.sin(g.chew * 14)); foreach (var sd in new[] { -1, 1 }) Toon.plump(sd * s * 0.5, s * 0.36, s * (0.2 + q * 0.08), s * (0.18 + q * 0.06), pet.c); flat(0, my * s + s * 0.08, s * 0.13, s * (0.03 + q * 0.07), "#8d2640"); }
            }
            if (r == "lick") { double k = Math.sin(rt * 5); flat(k * s * 0.24, my * s + s * 0.13, s * 0.12, s * 0.17, "#ff7e9a", -k * 0.9); }
            if (!art && !g.hat && r != "spicy") Toon.petHat(pet.e, 0, 0, s);
            if (g.hat) { double hy = art ? Painted.hat(pet.e) * s : -s * 0.86; shape("#4b97ff", -s * 0.38, hy, s * 0.38, hy, 0, hy - s * 0.95); foreach (var (u, v) in new[] { (-0.12, -0.2), (0.12, -0.32), (0.0, -0.58) }) flat(u * s, hy + v * s, s * 0.07, s * 0.07, "#ffffff"); flat(0, hy - s * 0.95, s * 0.14, s * 0.14, "#ffd12e"); }
            if (r == "spicy") { foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { double k = (rt * 1.5 + i / 4.0) % 1; ctx.globalAlpha = 1 - k; flat(sd * s * (1.0 + k * 0.75), -s * (0.35 + k * 0.7), s * (0.1 + k * 0.18), s * (0.09 + k * 0.16), "#ffffff"); } ctx.globalAlpha = 1; if (rt % 1.2 < 0.7) { ctx.save(); ctx.translate(0, my * s + s * 0.1); ctx.rotate(Math.PI * 0.75); CookArt.flame(0, 0, s * (0.8 + Math.sin(rt * 30) * 0.08), false); ctx.restore(); } }
            if (r == "float") { flat(-s * 0.85, -s * 0.75, s * 0.32, s * 0.16, "rgba(255,255,255,.8)", -0.7); ctx.beginPath(); ctx.arc(0, s * 0.35, s * 1.56, 0, Math.PI * 2); ctx.lineWidth = 5; ctx.strokeStyle = "rgba(255,255,255,.75)"; ctx.stroke(); }
            ctx.restore();
            if (go) for (int i = 0; i < 6; i++)
                {
                    double k = (rt * 0.45 + i / 6.0) % 1, u = g.x + Math.sin(i * 2.4 + rt) * s * 1.25, v = g.y + s * 0.5 - k * s * 2.3; ctx.globalAlpha = Math.min(1, (1 - k) * 2.5) * Math.min(1, rt * 2);
                    if (r == "hearts") { ctx.save(); ctx.translate(u, v); CookArt.path("heart", 0.13 + i % 3 * 0.03); ctx.fillStyle = i % 2 == 0 ? "#ff4f8b" : "#ff8fb4"; ctx.fill(); ctx.restore(); } else if (r == "music" || r == "dance") { string c = KINDS[i].color; flat(u - 5, v + 9, 8, 6, c, -0.3); line(c, 4, u + 2, v + 8, u + 2, v - 14, u + 13, v - 9); } else if (r == "bubbles") BuildArt.bubble(u + Math.sin(k * 8 + i) * 12, v, 9 + i * 3); else if (r == "rainbow" || r == "giant" || r == "tiny" || r == "jump") { starPath(u, v, 8 + i % 3 * 4); ctx.fillStyle = KINDS[i].color; ctx.fill(); }
                } ctx.globalAlpha = 1;
        }
        static string lastReact = "";
        public void react(Guest g, string r = null)
        {
            if (r == null) { var a = new List<string> { "lick", "dance", "hearts", "music", "spin", "bubbles", "jump" }; if (house == "pizza" || house == "burger" || house == "soup") { a.Add("spicy"); a.Add("spicy"); } a.RemoveAll(q => q == lastReact); r = pick(a); } lastReact = r; g.react = r; g.rt = 0; g.hat = false;
            if (r == "spicy") { noise(0.9, 0.12, 1800); tone(300, 0.7, "sine", 0.14, 900); } else if (r == "bubbles") for (int i = 0; i < 6; i++) tone(500 + i * 120, 0.12, "sine", 0.12, 900 + i * 120, i * 0.16); else if (r == "music" || r == "dance") for (int i = 0; i < 8; i++) tone(523.25 * Math.pow(2, new[] { 0, 4, 7, 4, 9, 7, 4, 0 }[i] / 12.0), 0.3, "marimba", 0.2, 0, i * 0.2); else if (r == "float" || r == "giant") tone(260, 0.9, "sine", 0.16, 780); else if (r == "tiny") tone(900, 0.9, "sine", 0.14, 240); else boingSound();
            var def = ANIMALS.FirstOrDefault(q => q.e == g.pet.e); if (def != null && r != "spicy") setTimeout(() => { if (current == b && g.react != null) animalSound(def); }, 1500);
        }
    }

    // ==================== steps ====================
    /// <summary>One short thing to do. Everything is drawn and touched in units around the middle of the work place (about 400 x 330).</summary>
    public abstract class Step
    {
        public Kitchen k; public string ask, sign; public double T, idle, wait; public bool ended; public Shelf sh;
        /// <summary>There is a shelf with things to choose from; the table is seen from above.</summary>
        public virtual bool shelf => false; public virtual bool above => false;
        /// <summary>Where the cook stands in this step (null = he is not there) and how big he is.</summary>
        public virtual double? cookAt => wide ? -250 : (double?)null; public virtual double cookH => 270;
        public virtual void start() { }
        public virtual void layout() => sh?.layout();
        public virtual void update(double dt) { }
        public abstract void draw();
        /// <summary>Drawn in screen pixels: the shelf and the button.</summary>
        public virtual void over() { sh?.draw(k.S); }
        public virtual void down(double x, double y, int id, double sx, double sy) { }
        public virtual void move(double x, double y, int id) { }
        public virtual void up(int id) { }
        /// <summary>The state after this step, for the test pictures; demo shows it half done.</summary>
        public virtual void skip() { }
        public virtual void demo() { }
        protected void finish(double after = 0.9) { if (ended) return; ended = true; wait = after; k.happy = 1.4; chime(); buzz(25); for (int i = 0; i < 3; i++) burst(k.ox + rand(-120, 120) * k.S, k.oy + rand(-90, 60) * k.S, KINDS[i * 2].color, 9, 260); }
        /// <summary>Where to touch, for the automatic test: "x,y;x,y" on the screen, and the green button.</summary>
        public virtual string probe => (sh == null ? "-" : string.Join(";", sh.its.Select(i => (int)i.x + "," + (int)i.y))) + " | " + (int)k.tickAt.x + "," + (int)k.tickAt.y + " | " + k.guests.Count;
        protected bool hint => idle > 2.6 && !ended;
        protected void hand(double x, double y) { BuildArt.hand(x, y, 1 / (k.S * U) * U); }
        protected void drawPic(string key, double w, double h, double x, double y, Action paint) => put(Dish.art(key, w, h, paint), x, y, w, h);
        protected void splash(double x, double y, string c, int n = 10) { k.happy = Math.max(k.happy, 1);  burst(k.ox + x * k.S, k.oy + y * k.S, c, n, 220); }
    }

    /// <summary>The shelf with things to take: drag them out or tap them.</summary>
    public sealed class Shelf
    {
        public sealed class It { public string id; public bool used; public double x, y, s, k, back; }
        public readonly List<It> its; public Action<string, double, double> drop; readonly bool once; It held; int pid = -1; double hx, hy, x0, y0; bool moved;
        public Shelf(bool once, params string[] ids) { this.once = once; its = ids.Select(q => new It { id = q }).ToList(); }
        public void layout()
        {
            var r = Build.tray; int n = its.Count; bool flatIt = its[0].id.StartsWith("ly:"); int a = flatIt ? (wide ? 1 : 2) : wide ? (n > 4 || r.h / n < 62 ? 2 : 1) : (n > 4 && r.h > 150 ? 2 : 1), b = (n + a - 1) / a; double cw = r.w / (wide ? a : b), ch = r.h / (wide ? b : a); for (int i = 0; i < n; i++) { its[i].x = r.x + cw * ((wide ? i % a : i % b) + 0.5); its[i].y = r.y + ch * ((wide ? i / a : i / b) + 0.5); its[i].s = flatIt ? Math.min(cw * 0.92, ch * 2.4) : Math.min(cw, ch) * 1.02; }
        }
        public It next => its.FirstOrDefault(i => !i.used);
        public bool down(double x, double y, int id)
        {
            if (held != null) return true; It best = null; double bd = 1e9; foreach (var i in its) { double d = Math.hypot(x - i.x, y - i.y); if (!i.used && d < Math.max(38, i.s * 0.7) && d < bd) { bd = d; best = i; } } if (best == null) return Build.tray.has(x, y); held = best; pid = id; hx = x0 = x; hy = y0 = y; moved = false; popSound(520); buzz(10); return true;
        }
        public bool move(double x, double y, int id) { if (held == null || id != pid) return false; hx = x; hy = y; if (Math.hypot(x - x0, y - y0) > 14) moved = true; return true; }
        public bool up(int id)
        {
            if (held == null || id != pid) return false; var h = held; held = null; if (moved && Build.tray.has(hx, hy)) { h.back = 1; return true; } if (once) h.used = true; drop(h.id, moved ? hx : double.NaN, hy); return true;
        }
        public static void item(string id, double x, double y, double s)
        {
            if (id.StartsWith("ic:")) { string c = id.Substring(3); ctx.save(); ctx.translate(x, y); ctx.scale(s / 100, s / 100); put(pic("shb" + c, 104, 104, Math.max(0.5, Math.ceil(s / 50) / 2), () => CookArt.outlined("shb" + c, () => { ctx.beginPath(); ctx.moveTo(-42, -6); ctx.bezierCurveTo(-36, 46, 36, 46, 42, -6); ctx.closePath(); ctx.fillStyle = "#cfe4f5"; ctx.fill(); flat(0, -8, 44, 17, "#eef6fc"); flat(0, -8, 38, 13, c); flat(0, -16, 22, 11, shade(c, 0.2)); flat(3, -25, 10, 8, shade(c, 0.35)); }, Math.max(0.5, Math.ceil(s / 50) / 2), 104, 104, 1.9)), 0, 0, 104, 104); ctx.restore(); }
            else if (id.StartsWith("sc:")) { string c = id.Substring(3); ctx.save(); ctx.translate(x, y); ctx.scale(s / 100, s / 100); put(pic("shs" + c, 104, 104, Math.max(0.5, Math.ceil(s / 50) / 2), () => CookArt.outlined("shs" + c, () => { CookArt.scoop(0, -12, 32, c); vbox(-42, 6, 84, 36, 10, "#ffffff", "#cfe0ef"); box(-34, 14, 68, 18, 8, c); }, Math.max(0.5, Math.ceil(s / 50) / 2), 104, 104, 1.9)), 0, 0, 104, 104); ctx.restore(); }
            else if (id.StartsWith("ly:")) { string c = id.Substring(3); ctx.save(); ctx.translate(x, y); ctx.scale(s / 230, s / 230); put(pic("shl" + c, 240, 130, Math.max(0.25, Math.ceil(s / 50) / 5), () => CookArt.outlined("shl" + c, () => { if (c == "ketchup") { ctx.save(); ctx.rotate(0.3); box(-10, -62, 20, 26, 6, "#ffffff"); vbox(-30, -42, 60, 104, 18, "#ff5a48", "#d9281f"); box(-22, -8, 44, 40, 9, "#ffffff"); flat(0, 12, 12, 13, "#ff5a48"); ctx.restore(); } else { if (c != "patty" && c != "chicken") ctx.scale(1, 1.7); CookArt.layer(c); } }, Math.max(0.25, Math.ceil(s / 50) / 5), 240, 130, 3.2)), 0, 0, 240, 130); ctx.restore(); }
            else CookArt.food(id, x, y, s);
        }
        public void draw(double S)
        {
            var r = Build.tray; box(r.x, r.y + 5, r.w, r.h, 24, "rgba(43,35,64,.18)"); box(r.x, r.y, r.w, r.h, 24, "rgba(255,253,247,.95)"); foreach (var i in its) { i.k = Math.min(1, i.k + 0.06); i.back = Math.max(0, i.back - 0.05); if (i.used || i == held) continue; item(i.id, i.x, i.y + Math.sin(t * 2.2 + i.x + i.y) * 2, i.s * easeBack(i.k)); }
            if (held != null) item(held.id, hx, hy, Math.max(held.s, 78 * S));
        }
        /// <summary>The hand shows how a thing travels from the shelf.</summary>
        public void show(double tx, double ty) { var i = next; if (i == null || held != null) return; double q = Math.min(1, t * 0.7 % 1.25); q = q * q * (3 - 2 * q); BuildArt.hand(i.x + (tx - i.x) * q, i.y + (ty - i.y) * q); }
    }

    /// <summary>A bowl, a pot, a cauldron or a blender with what is in it.</summary>
    public sealed class Vessel
    {
        public readonly string kind, c; public string liquid; public double level, boil, mixed, turn; public string to; public readonly List<(string id, double a, double r)> bits = new List<(string, double, double)>();
        public Vessel(string kind, string c) { this.kind = kind; this.c = c; }
        public string colour => liquid == null ? "#ffffff" : to == null ? liquid : mix(liquid, to, Math.round(mixed * 12) / 12);
        public void add(string id) { bits.Add((id, bits.Count * 2.4 + 0.6, bits.Count == 0 ? 0.15 : 0.4 + bits.Count % 3 * 0.17)); }
        public (double y, double rx, double ry) rim => CookArt.rim(kind);
        public (double x, double y) on(double a, double r) { var (y, rx, ry) = rim; double q = 0.62 + 0.3 * level; return (Math.cos(a) * r * rx * q, y + (1 - level) * 14 + Math.sin(a) * r * ry * q); }
        public void draw(double fade = 1)
        {
            put(Dish.art("ves" + kind + c, 330, 300, () => CookArt.vesselBack(kind, c)), 0, 0, 330, 300); var (y, rx, ry) = rim; string col = colour;
            if (kind == "blender") { double top = 44 - level * 150, w0 = 53, w1 = 53 + (50 - top) / 178 * 18; if (level > 0.01) { shape(lin(-70, 0, 70, 0, shade(col, 0.2), col), -w1, top, w1, top, w0, 48, -w0, 48); flat(0, top, w1, 9, shade(col, 0.35)); } for (int i = 0; i < bits.Count; i++) { var q = bits[i]; double sp = turn * 0.4; CookArt.food(q.id, Math.cos(q.a + sp) * 28, 26 - i * 24 + Math.sin(q.a + sp * 1.7) * 8, 54 * fade); } if (turn > 0 && fade < 0.6) for (int i = 0; i < 4; i++) { double yy = 34 - i * 34; if (yy > top + 6) { ctx.beginPath(); ctx.ellipse(Math.sin(turn + i) * 8, yy, 34, 6, 0, 0, Math.PI * 2); ctx.lineWidth = 4; ctx.strokeStyle = "rgba(255,255,255,.45)"; ctx.stroke(); } } put(Dish.art("vesf" + kind, 330, 300, () => CookArt.vesselFront(kind, c)), 0, 0, 330, 300); return; }
            if (level > 0.01 && liquid != null)
            {
                double q = 0.62 + 0.3 * level, cy = y + (1 - level) * 14; flat(0, cy + 2, rx * q, ry * q, Toon.deep(col, 0.12)); flat(0, cy - 1, rx * q * 0.96, ry * q * 0.94, col);
                if (to != null && mixed < 1) { ctx.globalAlpha = (1 - mixed) * 0.75; for (int j = 0; j < 3; j++) { ctx.beginPath(); for (int i = 0; i <= 14; i++) { double r = 0.12 + i / 14.0 * 0.72, a = turn * 0.8 + j * 2.09 + i * 0.16; double px = Math.cos(a) * r * rx * q, py = cy + Math.sin(a) * r * ry * q; if (i == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py); } ctx.lineCap = "round"; ctx.lineWidth = 13; ctx.strokeStyle = to; ctx.stroke(); } ctx.globalAlpha = 1; }
                if (boil > 0) for (int i = 0; i < 7; i++) { double b = (t * (0.7 + i * 0.09) + i * 0.37) % 1, a = i * 2.4 + Math.floor(t * (0.7 + i * 0.09) + i * 0.37), r = (6 + i % 3 * 4) * b * Math.min(1, boil * 1.4); ctx.globalAlpha = b > 0.9 ? (1 - b) * 10 : 1; flat(Math.cos(a) * rx * q * 0.7, cy + Math.sin(a) * ry * q * 0.6 - r * 0.5, r, r * 0.86, shade(col, 0.3)); flat(Math.cos(a) * rx * q * 0.7 - r * 0.3, cy + Math.sin(a) * ry * q * 0.6 - r * 0.8, r * 0.3, r * 0.22, "rgba(255,255,255,.8)"); } ctx.globalAlpha = 1;
                flat(-rx * q * 0.4, cy - ry * q * 0.52, rx * 0.25, 4, "rgba(255,255,255,.4)");
            }
            foreach (var (id, a, r) in bits.OrderBy(z => Math.sin(z.a + turn * 0.6))) { var (bx, by) = on(a + turn * 0.6, r); CookArt.food(id, bx, by - 8 + Math.sin(t * 2 + a) * 1.5, 64 * fade); }
            if (boil > 0.3) for (int i = 0; i < 3; i++) { double b = (t * 0.45 + i / 3.0) % 1; ctx.globalAlpha = (1 - b) * Math.min(1, b * 5) * 0.6 * Math.min(1, boil); flat((i - 1) * 56 + Math.sin(b * 6 + i) * 10, y - 34 - b * 90, 15 + b * 16, 13 + b * 14, "#ffffff"); } ctx.globalAlpha = 1;
        }
    }

    /// <summary>The guest comes and says what it would like.</summary>
    public sealed class OrderStep : Step
    {
        public override double? cookAt => wide ? -262 : (double?)null; public override double cookH => 280;
        public override void start() { k.place(true); var g = k.guests; ask = g.Count == 1 ? g[0].pet.n + " si dá " + k.dishName + "!" : g[0].pet.n + " a " + g[1].pet.n + " si dají " + k.dishName + "!"; foreach (var q in g) { q.jump = 1; q.react = null; q.bites = 0; } wait = 3.4; ended = true; boingSound(); }
        public override void update(double dt) { foreach (var q in k.guests) q.jump = Math.max(0, q.jump - dt * 0.8); }
        public override void draw()
        {
            double pop = easeBack(Math.min(1, T * 1.8)); ctx.save(); ctx.beginPath(); ctx.rect(-900, -600, 1800, 666); ctx.clip(); foreach (var g in k.guests) k.drawGuest(g, pop); ctx.restore(); double q = Math.min(1, Math.max(0, T * 2 - 0.9)); if (q <= 0) return; q = easeBack(q); bool one = k.guests.Count == 1; double x = one ? 98 : 0, y = one ? -70 : -96, r = (one ? 84 : 60) * q; foreach (var (u, v, z) in one ? new[] { (4.0, -14.0, 9.0), (18.0, -34.0, 13.0) } : new[] { (-44.0, -44.0, 8.0), (44.0, -44.0, 8.0) }) { flat(u, v, z * q + 2, z * q + 2, "#b79ad0"); flat(u, v, z * q, z * q, "#ffffff"); } flat(x, y + 5, r * 1.06 + 2, r + 2, "rgba(43,35,64,.15)"); flat(x, y, r * 1.06 + 2, r + 2, "#b79ad0"); flat(x, y, r * 1.06, r, "#ffffff");
            ctx.save(); ctx.translate(x, y + Math.sin(t * 3) * 2); ctx.scale(r / 200, r / 200); k.want.draw(); ctx.restore();
        }
        public override void down(double x, double y, int id, double sx, double sy) { }
    }

    /// <summary>Put everything into the bowl.</summary>
    public sealed class GatherStep : Step
    {
        sealed class Fall { public string id; public double t, x, y; public bool hit; }
        readonly Vessel v; readonly List<Fall> falls = new List<Fall>(); int inside; readonly int need;
        public GatherStep(Vessel v, string ask, params string[] ids) { this.v = v; this.ask = ask; sign = ids[0]; need = ids.Length; sh = new Shelf(true, ids); sh.drop = drop; }
        public override bool shelf => true;
        void drop(string id, double sx, double sy) { double x = double.IsNaN(sx) ? (wide ? 190 : 0) : (sx - k.ox) / k.S, y = double.IsNaN(sx) ? (wide ? 0 : 150) : (sy - k.oy) / k.S; falls.Add(new Fall { id = id, x = x, y = y }); idle = 0; tone(420, 0.18, "sine", 0.14, 760); }
        static bool pours(string id) => CookArt.POUR.ContainsKey(id);
        void land(string id)
        {
            inside++; string c = pours(id) ? CookArt.POUR[id] : null; if (c != null) { v.liquid = v.liquid == null ? c : mix(v.liquid, c, id == "salt" ? 0.05 : id == "water" ? 0.12 : id == "oil" ? 0.16 : 0.4); v.level = Math.min(1, Math.max(v.level, 0.12) + (id == "salt" ? 0.03 : 0.2)); } else if (id == "egg") { v.add("yolk"); v.level = Math.max(0.2, v.level); v.liquid ??= "#fff6e0"; } else { v.add(id); if (v.kind == "pot") v.level = Math.min(1, v.level + 0.06); }
            splash(0, v.rim.y, c ?? "#ffffff"); mallet(523.25 * Math.pow(2, new[] { 0, 2, 4, 7, 9, 12 }[Math.min(5, inside - 1)] / 12.0)); if (!pours(id)) noise(0.16, 0.18, 700);
        }
        public override void update(double dt)
        {
            foreach (var f in falls) { double o = f.t; f.t += dt; bool egg = f.id == "egg", p = pours(f.id); if (egg && o < 0.55 && f.t >= 0.55) { noise(0.06, 0.4, 3200); tone(1400, 0.05, "square", 0.05, 500); } if (p && o < 0.4 && f.t >= 0.4) noise(0.6, f.id == "flour" || f.id == "sugar" || f.id == "salt" ? 0.06 : 0.12, f.id == "flour" ? 2600 : 1100); if (!f.hit && f.t > (egg ? 0.95 : p ? 0.7 : 0.68)) { f.hit = true; land(f.id); } } falls.RemoveAll(f => f.t > 1.35); if (inside == need && falls.Count == 0) finish(0.7);
        }
        public override void draw()
        {
            v.draw(); var (ry, _, _) = v.rim; double hy = ry - 78;
            foreach (var f in falls)
            {
                double q = Math.min(1, f.t / 0.35), e = q * (2 - q), x = f.x * (1 - e) + (pours(f.id) ? 62 : 0) * e, y = f.y + (hy - f.y) * e - Math.sin(q * Math.PI) * 30; if (pours(f.id))
                {
                    double z = Math.max(0, Math.min(1, (f.t - 0.35) * 5)) * (f.t > 1.1 ? Math.max(0, 1 - (f.t - 1.1) * 4) : 1), a = 1 - Math.max(0, (f.t - 1.15) * 5); if (f.t > 0.45 && f.t < 1.12) { string c = CookArt.POUR[f.id]; if (f.id == "flour" || f.id == "salt" || f.id == "sugar" || f.id == "cocoa") for (int i = 0; i < 14; i++) { double b = (f.t * 3 + i * 0.37) % 1; flat(14 + Math.sin(i * 2.4) * (4 + b * 14), y + 10 + b * (ry - y), 4.5, 4.5, i % 3 == 0 ? Toon.deep(c, 0.08) : c); } else { line(c, 13, 22, y + 6, 10, y + 30, 6, ry); line("rgba(255,255,255,.5)", 3, 18, y + 14, 7, y + 34, 3, ry); } }
                    ctx.save(); ctx.globalAlpha = Math.max(0, Math.min(1, a)); ctx.translate(x, y); ctx.rotate(-z * 2.0); CookArt.food(f.id, 0, 0, 92); ctx.restore();
                }
                else if (f.id == "egg")
                {
                    if (f.t < 0.55) CookArt.food("egg", x + (f.t > 0.35 ? Math.sin(f.t * 70) * 4 : 0), y, 82); else { double o = Math.min(1, (f.t - 0.55) * 4), d = Math.max(0, f.t - 0.6); foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.globalAlpha = Math.max(0, 1 - Math.max(0, f.t - 1.05) * 4); ctx.translate(sd * o * 40, hy - o * 6); ctx.rotate(sd * (Math.PI / 2 * 0.9 - 0.2 + o * 0.5) * -1); CookArt.food("shell", 0, 0, 76); ctx.restore(); } if (!f.hit) CookArt.food("yolk", 0, Math.min(ry, hy + d * d * 900), 56); }
                }
                else if (!f.hit) { double d = Math.max(0, f.t - 0.35); ctx.save(); ctx.translate(x, Math.min(ry, y + d * d * 900)); ctx.rotate(d * 3); CookArt.food(f.id, 0, 0, 78); ctx.restore(); }
            }
        }
        public override void over() { base.over(); if (hint && falls.Count == 0) sh.show(k.ox, k.oy + (v.rim.y - 30) * k.S); }
        public override void skip() { foreach (var i in sh.its) land(i.id); }
        public override void demo() { land(sh.its[0].id); land(sh.its[1].id); sh.its[0].used = sh.its[1].used = true; sh.its[2].used = true; falls.Add(new Fall { id = sh.its[2].id, t = 0.55 }); }
    }

    /// <summary>Stir with a finger; everything turns into one colour.</summary>
    public sealed class StirStep : Step
    {
        readonly Vessel v; readonly string to; public bool soup; double p, px = 60, py, lx, ly, snd; bool held; int pid = -1;
        public StirStep(Vessel v, string ask, string to) { this.v = v; this.ask = ask; this.to = to; sign = "whisk"; }
        public override void start() { v.to = to ?? v.colour; v.mixed = 0; py = v.rim.y; if (soup) sign = "spoon"; }
        void go(double x, double y)
        {
            double d = Math.hypot(x - lx, y - ly); lx = x; ly = y; var (ry, rx, rr) = v.rim; double u = x / (rx * 0.72), w = (y - ry) / (rr * 0.7), m = Math.max(1, Math.hypot(u, w)); px = u / m * rx * 0.72; py = ry + w / m * rr * 0.7; if (d < 1) return; p = Math.min(1, p + Math.min(d, 60) / 1150); v.turn += Math.min(d, 60) * 0.013; snd += d; if (snd > 120) { snd = 0; noise(0.14, 0.07, 700 + p * 700); tone(330 + p * 330, 0.12, "marimba", 0.09); } if (p >= 1) { v.level = Math.max(v.level, 0.75); finish(); }
        }
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; lx = px; ly = py; go(x, y); }
        public override void move(double x, double y, int id) { if (held && id == pid) { idle = 0; go(x, y); } }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { v.mixed += (p - v.mixed) * Math.min(1, dt * 6); if (ended) v.turn += dt * 2; }
        public override void draw()
        {
            v.draw(soup ? 1 - p * 0.2 : Math.max(0.01, 1 - p * 1.3)); if (!soup && v.bits.Count > 0 && p > 0.75) v.bits.Clear(); if (!ended) { ctx.save(); ctx.translate(px, py); ctx.rotate(px * 0.0022); if (soup) CookArt.spoon(0, 6, 1.15, null); else CookArt.whisk(0, 8, 1.15); ctx.restore(); flat(px, py + 4, 24, 8, v.colour); }
            bar(p); if (hint) { double a = t * 3.4; var (ry, rx, rr) = v.rim; hand(Math.cos(a) * rx * 0.62, ry + Math.sin(a) * rr * 0.62); }
        }
        public static void bar(double p) { box(-90, 138, 180, 15, 7.5, "rgba(43,35,64,.2)"); box(-87, 140, 174, 11, 5.5, "rgba(255,255,255,.85)"); if (p > 0.03) box(-87, 140, Math.max(11, 174 * p), 11, 5.5, "#3cc46e"); }
        public override void skip() { v.bits.Clear(); v.mixed = 1; if (k.dish is PotionDish d) d.col = k.effect ?? "#a06cf5"; }
        public override void demo() { p = 0.5; v.mixed = 0.5; v.turn = 2; }
    }

    /// <summary>Roll the dough out.</summary>
    public sealed class RollStep : Step
    {
        readonly string c; double p, y = -60, ly, snd; bool held; int pid = -1; public RollStep(string c) { this.c = c; ask = "Rozválej těsto!"; sign = "pin"; }
        public override bool above => true;
        public override void down(double x, double yy, int id, double sx, double sy) { held = true; pid = id; ly = yy; p = Math.min(1, p + 0.02); }
        public override void move(double x, double yy, int id) { if (!held || id != pid) return; double d = yy - ly; ly = yy; y = Math.max(-115, Math.min(115, y + d)); idle = 0; p = Math.min(1, p + Math.min(60, Math.abs(d)) / 950); snd += Math.abs(d); if (snd > 90) { snd = 0; noise(0.18, 0.08, 420); tone(262 + p * 260, 0.14, "marimba", 0.1); } if (p >= 1) finish(); }
        public override void up(int id) { if (id == pid) held = false; }
        public static void dough(double rx, double ry, string c, double th) { ctx.beginPath(); void ringOf(double q, double dy) { for (int i = 0; i <= 40; i++) { double a = i * Math.PI / 20, r = 1 + Math.sin(a * 3 + 1) * 0.025 + Math.sin(a * 5) * 0.018; if (i == 0) ctx.moveTo(Math.cos(a) * rx * r * q, Math.sin(a) * ry * r * q + dy); else ctx.lineTo(Math.cos(a) * rx * r * q, Math.sin(a) * ry * r * q + dy); } ctx.closePath(); } ringOf(1, th); ctx.fillStyle = Toon.deep(c, 0.2); ctx.fill(); ctx.beginPath(); ringOf(1, 0); ctx.fillStyle = c; ctx.fill(); ctx.beginPath(); ringOf(0.9, -3); ctx.fillStyle = shade(c, 0.2); ctx.fill(); }
        public override void draw() { drawPic("board", 380, 330, 0, 0, () => CookArt.board(370, 310)); for (int i = 0; i < 14; i++) flat(Math.cos(i * 2.4) * 160, Math.sin(i * 2.4) * 128, 5, 3.4, "rgba(255,255,255,.7)"); dough(58 + 92 * p, 50 + 92 * p, c, 14 - 8 * p); if (!ended) CookArt.pin(0, y, 1.35); if (hint) hand(0, Math.sin(t * 3) * 90); }
        public override void demo() { p = 0.6; y = 20; }
    }

    /// <summary>Cut the shape out along the dashed line.</summary>
    public sealed class CutStep : Step
    {
        readonly string shape, c; readonly List<(double x, double y)> p; int at; bool held; int pid = -1; double end = -1, lx, ly; public CutStep(string shape, string c) { this.shape = shape; this.c = c; ask = "Jeď prstem po čáře!"; sign = "cutter"; p = new List<(double, double)>(); var o = CookArt.outline(shape); for (int i = 0; i < o.Count; i++) { var a = o[i]; var b = o[(i + 1) % o.Count]; int m = (int)Math.max(1, Math.round(Math.hypot(b.x - a.x, b.y - a.y) / 6)); for (int j = 0; j < m; j++) p.Add((a.x + (b.x - a.x) * j / m, a.y + (b.y - a.y) * j / m)); } p.Add(p[0]); }
        public override bool above => true;
        void follow(double x, double y) { int best = at; for (int j = at + 1; j <= Math.min(p.Count - 1, at + 15); j++) if (Math.hypot(p[j].x - x, p[j].y - y) < 42) best = j; if (best == at) return; for (int j = at + 1; j <= best; j++) if (j % 9 == 0) tone(440 * Math.pow(2, new[] { 0, 2, 4, 7, 9, 12, 14, 16 }[j / 9 % 8] / 12.0), 0.25, "pluck", 0.14); at = best; idle = 0; if (at == p.Count - 1) { end = 0; popSound(700); finish(1.5); } }
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; lx = x; ly = y; follow(x, y); }
        public override void move(double x, double y, int id) { if (!held || id != pid) return; int m = (int)Math.ceil(Math.hypot(x - lx, y - ly) / 14); double a = lx, b = ly; lx = x; ly = y; for (int i = 1; i <= m && end < 0; i++) follow(a + (x - a) * i / m, b + (y - b) * i / m); }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { if (end >= 0) end += dt; }
        public override void draw()
        {
            drawPic("board", 380, 330, 0, 0, () => CookArt.board(370, 310)); double q = end < 0 ? 0 : Math.min(1, end * 2); if (q < 1) { ctx.globalAlpha = 1 - q; ctx.save(); ctx.scale(1 + q * 0.2, 1 + q * 0.2); RollStep.dough(152, 144, c, 6); ctx.restore(); ctx.globalAlpha = 1; }
            if (end >= 0) { double z = (0.8 + 0.2 * easeBack(q)); ctx.save(); ctx.rotate(Math.sin(end * 9) * 0.04); ctx.scale(z, z); k.dish.draw(); ctx.restore(); return; }
            ctx.lineJoin = ctx.lineCap = "round"; CookArt.path(shape); ctx.lineWidth = 24; ctx.strokeStyle = "rgba(255,255,255,.55)"; ctx.stroke(); CookArt.path(shape); ctx.lineWidth = 5; ctx.strokeStyle = "#c8752a"; ctx.setLineDash(new[] { 11.0, 13.0 }); ctx.stroke(); ctx.setLineDash(new double[0]);
            if (at > 0) { ctx.beginPath(); for (int i = 0; i <= at; i++) if (i == 0) ctx.moveTo(p[0].x, p[0].y); else ctx.lineTo(p[i].x, p[i].y); ctx.lineWidth = 15; ctx.strokeStyle = "#ff8a3a"; ctx.stroke(); ctx.lineWidth = 5; ctx.strokeStyle = "#ffe0a8"; ctx.stroke(); }
            var w = p[at]; double z2 = 1 + Math.sin(t * 5) * 0.06; CookArt.cutter(w.x, w.y, 1.25 * z2, at * 0.3); if (hint && !held) { int j = Math.min(p.Count - 1, at + (int)(idle % 1.8 / 1.8 * 24)); hand(p[j].x, p[j].y); }
        }
        public override string probe => string.Join(";", p.Where((q, i) => i % 6 == 0 || i == p.Count - 1).Select(q => (int)(k.ox + q.x * k.S) + "," + (int)(k.oy + q.y * k.S)));
        public override void demo() { at = p.Count / 2; }
    }

    /// <summary>Spread the sauce by rubbing.</summary>
    public sealed class SpreadStep : Step
    {
        sealed class Cell { public double x, y, k; public bool on; } readonly string c; readonly List<Cell> cells = new List<Cell>(); double px = 0, py = 0, snd; bool held; int pid = -1; public SpreadStep(string c) { this.c = c; ask = "Namaž omáčku!"; sign = "spoon"; }
        public override bool above => true;
        string shape => ((PizzaDish)k.dish).shape;
        public override void start() { cells.Clear(); for (int i = -6; i <= 6; i++) for (int j = -6; j <= 6; j++) { double x = i * 25 + (j & 1) * 12, y = j * 25; if (CookArt.inside(shape, x, y, PizzaDish.K * 0.8)) cells.Add(new Cell { x = x, y = y }); } }
        void rub(double x, double y) { px = Math.max(-150, Math.min(150, x)); py = Math.max(-140, Math.min(140, y)); int m = 0; foreach (var q in cells) if (!q.on && Math.hypot(q.x - x, q.y - y) < 44) { q.on = true; m++; } snd += m; if (snd > 5) { snd = 0; noise(0.16, 0.08, 520); tone(300 + 300.0 * cells.Count(q => q.on) / cells.Count, 0.14, "marimba", 0.12); } if (cells.Count(q => q.on) >= cells.Count * 0.84) { foreach (var q in cells) q.on = true; finish(0.8); } }
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; rub(x, y); }
        public override void move(double x, double y, int id) { if (held && id == pid) { double dx = x - px, dy = y - py; int m = (int)Math.ceil(Math.hypot(dx, dy) / 30); double a = px, b = py; idle = 0; for (int i = 1; i <= m && !ended; i++) rub(a + dx * i / m, b + dy * i / m); } }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { foreach (var q in cells) if (q.on) q.k = Math.min(1, q.k + dt * 5); if (ended && wait < 0.4) ((PizzaDish)k.dish).sauce = c; }
        public override void draw()
        {
            drawPic("board", 380, 330, 0, 0, () => CookArt.board(370, 310)); k.dish.draw(); if (((PizzaDish)k.dish).sauce == null && cells.Any(q => q.on)) { ctx.save(); CookArt.path(shape, PizzaDish.K * 0.885); ctx.clip(); foreach (var q in cells) if (q.k > 0) flat(q.x, q.y, 27 * q.k, 27 * q.k, c); foreach (var q in cells) if (q.k > 0.5 && (int)(q.x + q.y * 3 + 900) % 3 == 0) flat(q.x, q.y, 11, 6, shade(c, 0.16), q.x); ctx.restore(); }
            if (!ended) { ctx.save(); ctx.translate(px, py); ctx.rotate(0.5); CookArt.spoon(0, 6, 1.1, c); ctx.restore(); } if (hint && !held) { var q = cells.FirstOrDefault(z => !z.on); if (q != null) hand(q.x + Math.sin(t * 5) * 26, q.y); }
        }
        public override void skip() => ((PizzaDish)k.dish).sauce = c;
        public override void demo() { for (int i = 0; i < cells.Count / 2; i++) { cells[i].on = true; cells[i].k = 1; } }
    }

    /// <summary>Peel the skin off in stripes.</summary>
    public sealed class PeelStep : Step
    {
        public readonly string id; readonly double[] p = new double[4]; double px = -120, py = -40, lx; bool held; int pid = -1; double snd; public PeelStep(string id) { this.id = id; ask = id == "potato" ? "Oloupej bramboru!" : id == "carrot" ? "Oloupej mrkev!" : "Oloupej okurku!"; sign = "peeler"; }
        public override bool above => true; const double Z = 1.5;
        void rub(double x, double y, double d) { px = Math.max(-170, Math.min(170, x)); py = Math.max(-100, Math.min(100, y)); int i = (int)Math.max(0, Math.min(3, Math.floor((y / Z + 60) / 30))); if (p[i] >= 1) { int near = -1; for (int j = 0; j < 4; j++) if (p[j] < 1 && Math.abs(j - i) <= 1) near = j; if (near < 0) return; i = near; } double o = p[i]; p[i] = Math.min(1, p[i] + Math.abs(d) / 260); snd += Math.abs(d); if (snd > 70) { snd = 0; noise(0.12, 0.12, 1700); splash(x, y, id == "potato" ? "#c98a48" : id == "carrot" ? "#f07f1f" : "#4fae46", 3); } if (p[i] >= 1 && o < 1) { mallet(new[] { 523.25, 587.33, 659.25, 783.99 }[p.Count(q => q >= 1) - 1]); buzz(15); if (p.All(q => q >= 1)) finish(0.8); } }
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; lx = x; rub(x, y, 40); }
        public override void move(double x, double y, int id) { if (held && id == pid) { double d = x - lx; lx = x; idle = 0; rub(x, y, d); } }
        public override void up(int id) { if (id == pid) held = false; }
        /// <summary>A piece of the picture, u and v in its own units.</summary>
        public static void part(Img l, double w, double h, double u0, double v0, double u1, double v1, double x, double y, double z) { double q = l.width / (w + PAD * 2), r = l.height / (h + PAD * 2); if (u1 - u0 < 0.5) return; ctx.drawImage(l, (u0 + w / 2 + PAD) * q, (v0 + h / 2 + PAD) * r, (u1 - u0) * q, (v1 - v0) * r, x + u0 * z, y + v0 * z, (u1 - u0) * z, (v1 - v0) * z); }
        public override void draw()
        {
            drawPic("boardw", 400, 270, 0, 0, () => CookArt.board(390, 250)); Img a = pic("dwp" + id, 220, 130, Kitchen.res * Z, () => CookArt.outlined("dwp" + id, () => CookArt.whole(id, true), Kitchen.res * Z, 220, 130)), b = pic("dw" + id, 220, 130, Kitchen.res * Z, () => CookArt.outlined("dw" + id, () => CookArt.whole(id), Kitchen.res * Z, 220, 130)); flat(0, 74, 130, 14, "rgba(80,40,10,.2)"); if (p.Any(q => q > 0)) put(a, 0, 0, 220 * Z + (Z - 1) * PAD * 2, 130 * Z + (Z - 1) * PAD * 2);
            for (int i = 0; i < 4; i++) if (p[i] < 1) part(b, 220, 130, p[i] <= 0 ? -115 : -110 + p[i] * 222, i == 0 ? -70 : -60 + i * 30, 115, i == 3 ? 70 : -30 + i * 30, 0, 0, Z); if (!ended) CookArt.peeler(px, py, 1.1); if (hint && !held) { int i = Array.FindIndex(p, q => q < 1); hand(-110 + t * 0.7 % 1 * 220, (-45 + i * 30) * Z); }
        }
        public override void demo() { p[0] = 1; p[1] = 0.6; }
    }

    /// <summary>Chop: every tap cuts one slice.</summary>
    public sealed class ChopStep : Step
    {
        readonly string[] ids; int cur, cut; const int N = 5; const double Z = 1.45; double knife, fly = -1; readonly double[] gap = new double[N + 1]; double enter; public ChopStep(params string[] ids) { this.ids = ids; ask = "Krájej! Ťukej na čáru."; sign = "knife"; }
        public override bool above => true;
        string id => ids[cur]; double at(int i) => -92 + 184.0 * (i + 1) / (N + 1);
        void chop() { if (fly >= 0 || cut >= N) return; knife = 1; gap[cut] = 0.001; cut++; noise(0.07, 0.35, 2100); tone(200, 0.09, "sine", 0.25, 110); tone(440 + cut * 70, 0.2, "marimba", 0.16); buzz(14); splash(at(cut - 1) * Z, 0, "#ffffff", 5); if (cut == N) fly = 0; }
        public override void down(double x, double y, int id, double sx, double sy) => chop();
        double my; int mp = -1;
        public override void move(double x, double y, int id) { if (mp != id) { mp = id; my = y; } if (y - my > 110) { my = y; chop(); } else if (y < my) my = y; }
        public override void up(int id) => mp = -1;
        public override void update(double dt) { enter = Math.min(1, enter + dt * 2.5); knife = Math.max(0, knife - dt * 4.5); for (int i = 0; i < N; i++) if (gap[i] > 0) gap[i] = Math.min(1, gap[i] + dt * 5); if (fly >= 0) { double o = fly; fly += dt; if (o < 0.5 && fly >= 0.5) popSound(620); if (fly > 1.7 && !ended) { if (cur < ids.Length - 1) { cur++; cut = 0; fly = -1; enter = 0; Array.Clear(gap, 0, gap.Length); } else { fly = 1.7; finish(0.3); } } } }
        public override void draw()
        {
            drawPic("boardw", 400, 270, 0, 0, () => CookArt.board(390, 250)); if (fly > 0.5) { double q = Math.min(1, (fly - 0.5) * 2.5), z = easeBack(q); for (int i = 0; i < 5; i++) CookArt.food(CookArt.SLICE[id], (i - 2) * 68 * z, Math.sin(i * 2.2) * 24, 74 * z); return; }
            bool bare = k.peeled.Contains(id); Img b = pic((bare ? "dwp" : "dw") + id, 220, 130, Kitchen.res * Z, () => CookArt.outlined((bare ? "dwp" : "dw") + id, () => CookArt.whole(id, bare), Kitchen.res * Z, 220, 130)); double x0 = (1 - easeBack(enter)) * -420; ctx.save(); ctx.translate(x0, 0); flat(0, 70, 132, 14, "rgba(80,40,10,.2)"); double sh = 0; for (int i = 0; i <= N; i++) { double u0 = i == 0 ? -115 : at(i - 1), u1 = i == N ? 115 : at(i); if (i > 0) sh += easeBack(gap[i - 1]) * (gap[i - 1] > 0 ? 9 : 0); PeelStep.part(b, 220, 130, u0, -70, u1, 70, sh - cut * 4.5, 0, Z); }
            if (cut < N) { double x = at(cut) * Z + cut * 4.5; ctx.setLineDash(new[] { 12.0, 10.0 }); line("#ffffff", 9, x, -104, x, 104); line("#e2482f", 4.5, x, -104, x, 104); ctx.setLineDash(new double[0]); double d = knife > 0 ? Math.sin(knife * Math.PI) : 0; if (knife > 0) x = at(cut - 1) * Z; CookArt.knife(x + 4, -62 + d * 130 + (knife > 0 ? 0 : Math.sin(t * 4) * 5), 1.15); if (hint) { double q = Math.abs(Math.sin(t * 3)); hand(x + 8 * q, 20 + 12 * q); } } ctx.restore();
        }
        public override void demo() { enter = 1; for (int i = 0; i < 2; i++) { gap[i] = 1; cut++; } }
    }

    /// <summary>Decorate freely from the shelf; the green button ends it.</summary>
    public sealed class DecoStep : Step
    {
        const int MIN = 3, MAX = 12; public string sauce; bool poured; double lift; public DecoStep(string ask, params string[] ids) { this.ask = ask; sign = ids[0]; sh = new Shelf(false, ids); sh.drop = put; }
        public override bool shelf => true; public override bool above => k.dish is PizzaDish || k.dish is LollyDish;
        int count => k.dish.tops.Count;
        public override void start() { if (sauce != null && !poured && k.dish is PancakeDish p) { poured = true; p.syrup = sauce; noise(0.5, 0.08, 700); } if (k.dish is LollyDish l) l.mould = false; }
        void put(string id, double sx, double sy)
        {
            if (count >= MAX || ended) return; double x = (sx - k.ox) / k.S / z, y = ((sy - k.oy) / k.S - dy) / z; if (double.IsNaN(sx) || !k.dish.on(x, y)) (x, y) = k.dish.spot(); k.dish.tops.Add(new Top { id = id, x = x, y = y, k = 0.2 }); idle = 0; boingSound(); splash(x * z, y * z + dy, "#ffffff", 6); if (count == MAX) finish();
        }
        double z => k.dish is ConeDish ? 0.95 : k.dish is LollyDish ? 0.92 : 1; double dy => k.dish is ConeDish ? 12 : k.dish is LollyDish ? -16 : k.dish is SoupDish ? 0 : 10;
        public override void down(double x, double y, int id, double sx, double sy) { if (count >= MIN && k.tickHit(sx, sy)) { finish(); return; } lift = 1; }
        public override void update(double dt) => lift = Math.max(0, lift - dt * 3);
        public override void draw() { if (k.dish is PizzaDish) drawPic("board", 380, 330, 0, 0, () => CookArt.board(370, 310)); ctx.save(); ctx.translate(0, k.dish is PizzaDish ? 0 : dy); double q = z * (1 + Math.sin(lift * Math.PI) * 0.03); ctx.scale(q, q); k.dish.draw(); ctx.restore(); }
        public override void over() { base.over(); if (!ended) k.tick(count >= MIN); if (hint) { if (count < MIN) sh.show(k.ox, k.oy); else if (idle > 5) { var (x, y) = k.tickAt; Bus.tapHand(x, y); } } }
        public override void skip() { start(); foreach (var i in sh.its) { var (x, y) = k.dish.spot(); k.dish.tops.Add(new Top { id = i.id, x = x, y = y }); } }
        public override void demo() => skip();
    }

    /// <summary>Oven, freezer, fryer or stove: pop the flames (snowflakes, bubbles) and it is done.</summary>
    public sealed class HeatStep : Step
    {
        sealed class Fl { public double x, y, ph, k, pop = -1, sx; } readonly string kind; public Vessel pot; readonly List<Fl> fl = new List<Fl>(); int got, made; const int NEED = 5; double temp, ding = -1; public HeatStep(string kind) { this.kind = kind; ask = kind == "oven" ? "Chytej plamínky, ať se to upeče!" : kind == "freezer" ? "Chytej vločky, ať to zmrzne!" : kind == "fryer" ? "Praskej bublinky, ať jsou hranolky zlaté!" : "Chytej plamínky, ať se to uvaří!"; sign = kind == "freezer" ? "flake" : kind == "fryer" ? "soapy" : "flame"; }
        void add() { made++; double a = made * 2.4 + 0.5; fl.Add(new Fl { x = Math.cos(a) * 140, y = -20 + Math.sin(a) * 95, ph = made * 1.7 }); }
        public override void update(double dt)
        {
            if (T > 0.4 && ding < 0 && made < NEED && fl.Count(f => f.pop < 0) < 3 && T > made * 0.35) add(); temp += (got / (double)NEED - temp) * Math.min(1, dt * 4); if (kind == "pot") pot.boil = temp; else if (kind == "oven") k.dish.bake = temp; if (k.dish is CakeDish c && kind == "oven") c.rise = temp;
            foreach (var f in fl) { f.k = Math.min(1, f.k + dt * 3); if (f.pop >= 0) f.pop += dt * 2.6; } fl.RemoveAll(f => f.pop >= 1); if (got == NEED && fl.Count == 0 && ding < 0) { ding = 0; tone(1318.5, 1.1, "bell", 0.24); tone(1318.5, 1.1, "bell", 0.2, 0, 0.35); finish(1.5); } if (ding >= 0) ding += dt;
        }
        (double x, double y) pos(Fl f) => (f.x + Math.sin(t * 1.3 + f.ph) * 22, f.y + Math.cos(t * 1.1 + f.ph) * 15);
        public override void down(double x, double y, int id, double sx, double sy) { foreach (var f in fl.Where(q => q.pop < 0).OrderBy(q => Math.hypot(pos(q).x - x, pos(q).y - y))) { var (u, v) = pos(f); if (Math.hypot(u - x, v - y) > 56) break; f.x = u; f.y = v; f.pop = 0; got++; mallet(523.25 * Math.pow(2, new[] { 0, 4, 7, 12, 16 }[got - 1] / 12.0)); if (kind == "freezer") sparkleSound(); else noise(0.3, 0.14, kind == "fryer" ? 2800 : 900); buzz(18); break; } }
        public override void draw()
        {
            var c = CookArt.LOOKS[k.house]; string body = kind == "freezer" ? "#6fb8f0" : c.accent; double hot = temp;
            if (kind == "oven" || kind == "freezer")
            {
                string col = body; drawPic("oven" + col, 370, 320, 0, 0, () => { box(-160, -146, 320, 292, 30, Toon.deep(col, 0.22)); vbox(-160, -150, 320, 288, 30, shade(col, 0.3), col); box(-138, -134, 276, 46, 18, "#fff8ec"); for (int i = 0; i < 2; i++) { flat(-112 + i * 40, -111, 15, 15, Toon.deep(col, 0.1)); line("#ffffff", 4, -112 + i * 40, -111, -106 + i * 40, -121); } box(-138, -76, 276, 200, 24, "#ffffff"); box(-124, -62, 248, 172, 18, "#4a3f55"); box(-70, 116, 140, 11, 5, "#cfd9ea"); foreach (var u in new[] { -126, 126 }) box(u - 18, 140, 36, 14, 5, "#5b5470"); });
                string inner = kind == "freezer" ? mix("#4a5f80", "#c8f0ff", Math.round(hot * 8) / 8) : mix("#4a3f55", "#ffa23a", Math.round(hot * 8) / 8); box(-120, -58, 240, 164, 15, inner); glow(0, 30, 120, 80, kind == "freezer" ? "255,255,255" : "255,220,90", 0.25 + hot * 0.4); line("rgba(255,255,255,.5)", 5, -112, 84, 112, 84); ctx.save(); double z = k.dish is CakeDish ? 0.78 : k.dish is LollyDish ? 0.52 : 0.5; ctx.translate(0, k.dish is CakeDish ? 14 : k.dish is LollyDish ? 10 : 22); ctx.scale(z, k.dish is PizzaDish ? z * 0.82 : z); bool st = k.dish.stand; k.dish.stand = false; if (k.dish is CakeDish) { box(-128, 24, 256, 66, 16, "#aebbd2"); } k.dish.draw(); if (k.dish is CakeDish) { box(-128, 40, 256, 52, 16, "#c9d5e8"); box(-134, 36, 268, 13, 6, "#eef4fb"); } k.dish.stand = st; ctx.restore();
                flat(-70, -34, 40, 9, "rgba(255,255,255,.22)", -0.4); bar(-40, -118, 166); if (ding >= 0) for (int i = 0; i < 6; i++) { double b = (ding * 0.8 + i / 6.0) % 1; ctx.globalAlpha = (1 - b) * 0.6; flat(-90 + i * 36, -50 - b * 100, 12 + b * 14, 10 + b * 12, "#ffffff"); } ctx.globalAlpha = 1;
            }
            else if (kind == "fryer")
            {
                drawPic("fryer", 370, 320, 0, 0, () => { glow(0, 134, 160, 18, "70,35,10", 0.35); box(120, -20, 70, 20, 9, "#4a4560"); vbox(-140, -56, 280, 190, 28, "#e8eef8", "#a9b7d6"); box(-150, -66, 300, 24, 12, "#ffffff"); box(-122, -42, 244, 128, 18, "#d99a1e"); }); box(-118, -30, 236, 112, 15, mix("#f5c94a", "#ffb01e", hot)); for (int i = 0; i < 10; i++) { double b = (t * (0.5 + i * 0.05) + i * 0.31) % 1; flat(-104 + i * 23, 78 - b * 102, 3 + i % 3 * 2, 3 + i % 3 * 2, "rgba(255,255,255,.65)"); } string cc = mix("#fff6d8", "#ffcf3a", Math.round(hot * 6) / 6); for (int i = 0; i < 11; i++) { ctx.save(); ctx.translate(-92 + i * 18.4, 26 + i * 37 % 40 - 14 + Math.sin(t * 5 + i * 2) * 5); ctx.rotate(Math.sin(i * 2.1) * 0.7); box(-8, -36, 16, 72, 4, Toon.deep(cc, 0.16)); box(-8, -36, 11, 72, 4, cc); ctx.restore(); } line("#8794b4", 6, -112, -40, -112, 72, 112, 72, 112, -40); for (int i = 1; i < 6; i++) line("rgba(120,135,170,.45)", 3, -112 + i * 37, -36, -112 + i * 37, 72); bar(-83, 98, 166);
            }
            else { drawPic("stove", 370, 90, 0, 142, () => { box(-150, -10, 300, 34, 12, "#4a4560"); box(-150, -14, 300, 14, 7, "#7a7494"); }); for (int i = 0; i < 5; i++) CookArt.flame(-80 + i * 40, 140, (12 + 30 * hot) * (1 + Math.sin(t * 13 + i * 2) * 0.12), false); ctx.save(); ctx.translate(0, 4); ctx.scale(0.92, 0.92); pot.draw(); ctx.restore(); bar(-83, 54, 166); }
            foreach (var f in fl) { var (x, y) = f.pop < 0 ? pos(f) : (f.x * (1 - f.pop), f.y + ((kind == "fryer" ? 40 : kind == "pot" ? 120 : 0) - f.y) * f.pop); double s = easeBack(f.k) * (f.pop < 0 ? 1 + Math.sin(t * 6 + f.ph) * 0.06 : 1 - f.pop * 0.7); if (kind == "freezer") CookArt.flake(x, y, 34 * s); else if (kind == "fryer") { BuildArt.bubble(x, y, 32 * s); CookArt.face(x, y, 0.75 * s); } else CookArt.flame(x, y + 36 * s, 76 * s); }
            if (hint) { var f = fl.FirstOrDefault(q => q.pop < 0); if (f != null) { var (x, y) = pos(f); double q = Math.abs(Math.sin(t * 3)); hand(x + 8 * q, y + 12 * q); } }
        }
        void bar(double x, double y, double w) { box(x, y, w, 20, 10, "rgba(43,35,64,.25)"); if (temp > 0.02) { box(x + 3, y + 3, Math.max(14, (w - 6) * temp), 14, 7, kind == "freezer" ? "#5cc8ff" : "#ff7a2a"); box(x + 8, y + 5, Math.max(4, (w - 20) * temp), 4, 2, "rgba(255,255,255,.55)"); } }
        public override void skip() { if (kind == "oven") k.dish.bake = 1; if (k.dish is CakeDish c) c.rise = 1; if (k.dish is BurgerDish b && kind == "fryer") b.fries = true; if (pot != null) pot.boil = 1; }
        public override void demo() { got = 3; made = 2; temp = 0.6; add(); add(); foreach (var f in fl) f.k = 1; }
        public override void start() { if (kind == "fryer") k.dish.bake = 0; if (k.dish is BurgerDish b && kind == "fryer") b.fries = true; }
    }

    /// <summary>The pan: pour the batter or lay the meat, tap to toss it.</summary>
    public sealed class FryStep : Step
    {
        readonly bool pancakes; public string food = "patty"; double grow, toss = -1, move = -1, snd; int flips; bool on; public FryStep(bool pancakes) { this.pancakes = pancakes; ask = pancakes ? "Ťukni a nalij těsto na pánev!" : "Ťukni a dej maso na pánev!"; sign = "pan"; }
        public override bool above => true;
        PancakeDish pd => k.dish as PancakeDish; int need => pancakes ? 1 : 3;
        public override void down(double x, double y, int id, double sx, double sy)
        {
            if (move >= 0 || toss >= 0 || ended) return; if (!on) { on = true; grow = 0.01; noise(0.9, 0.18, 2600); tone(300, 0.3, "sine", 0.14, 520); if (pancakes ? pd.n == 0 : true) { ask = "Teď to otoč! Ťukni."; say(ask, true); } return; } if (grow < 1) return;
            toss = 0; flips++; tone(320, 0.4, "sine", 0.2, 980); buzz(18);
        }
        public override void update(double dt)
        {
            if (on && grow < 1) grow = Math.min(1, grow + dt * 1.8); snd += dt; if (on && snd > 0.55) { snd = 0; noise(0.5, 0.05, 3200); } if (toss >= 0) { toss += dt * 1.35; if (toss >= 1) { toss = -1; noise(0.7, 0.2, 2800); tone(180, 0.15, "sine", 0.22, 90); splash(20, 0, "#ffffff", 8); if (flips >= need) { if (pancakes) move = 0; else { flips = 9; finish(1.0); } } } }
            if (move >= 0) { move += dt * 1.6; if (move >= 1) { move = -1; on = false; grow = 0; flips = 0; pd.n++; popSound(600 + pd.n * 90); if (pd.n >= 3) finish(); } }
        }
        void cooked(double x, double y, double z, double flip, double brown)
        {
            double sy = Math.cos(flip); bool back = sy < 0; ctx.save(); ctx.translate(x, y); ctx.scale(z, z * Math.max(0.08, Math.abs(sy))); double b = Math.round((back ? 1 - brown : brown) * 4) / 4; string c = pancakes ? mix("#fff0c4", "#e0983f", b) : food == "chicken" ? mix("#ffe6d0", "#e8942e", b) : mix("#f08a88", "#8a4a28", b); double r = 84 * (pancakes ? Math.min(1, grow) : 1); flat(0, 8, r, r, Toon.deep(c, 0.22)); flat(0, 0, r, r, c); flat(-4, -5, r * 0.86, r * 0.84, shade(c, 0.12)); for (int i = 0; i < 9; i++) flat(Math.cos(i * 2.4) * r * (0.2 + i * 0.07), Math.sin(i * 2.4) * r * (0.2 + i * 0.07), r * 0.06, r * 0.045, Toon.deep(c, 0.16)); ctx.restore();
        }
        public override void draw()
        {
            double px = pancakes ? 34 : 0; drawPic("pan", 400, 300, 40 + px - 34, 0, () => { box(120, -18, 104, 36, 17, "#c8433a"); box(120, -18, 100, 26, 13, "#ff6b5c"); flat(-20, 12, 142, 134, "rgba(60,30,10,.22)"); flat(-20, 4, 142, 136, "#3a4460"); flat(-20, 0, 142, 134, "#6a7898"); flat(-20, 0, 126, 118, "#46526e"); flat(-54, -46, 46, 18, "rgba(255,255,255,.14)", -0.6); }); double cx = px - 14;
            if (on) { for (int i = 0; i < 9; i++) { double b = (t * (1.3 + i * 0.1) + i * 0.3) % 1, a = i * 0.7; flat(cx + Math.cos(a) * 98, Math.sin(a) * 92, 7 * b, 7 * b, "rgba(255,240,190," + (0.8 - b * 0.7).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")"); } double brown = flips % 2 == 0 && toss < 0 ? 0 : 1; if (!pancakes) brown = Math.min(1, flips / 3.0); if (toss >= 0) { double h = Math.sin(toss * Math.PI); flat(cx, 10, 70 * (1 - h * 0.3), 60 * (1 - h * 0.3), "rgba(20,20,40,.3)"); cooked(cx, -h * 70, 1 + h * 0.35, toss * Math.PI, pancakes ? 0 : Math.max(0, (flips - 1) / 3.0)); } else if (move >= 0) { double e = move * move * (3 - 2 * move); cooked(cx + (-132 - cx) * e, -Math.sin(move * Math.PI) * 60 + 80 * e, 1 - 0.45 * e, 0, 1); } else cooked(cx, 0, 1, 0, pancakes ? (flips > 0 ? 1 : 0) : brown); }
            if (pancakes) { ctx.save(); ctx.translate(-132, 112); ctx.scale(0.44, 0.44); pd.draw(); ctx.restore(); if (!on || grow < 1) { ctx.save(); ctx.translate(cx + 66, -112); double q = on ? 1 : 0; if (on) line("#ffe6a8", 13, -34, 6, -52, 40, -62, 104); ctx.rotate(-0.35 - q * 0.75); box(24, -8, 90, 15, 7, "#b8c4da"); flat(0, 6, 37, 30, "#dfe8f5"); flat(0, -4, 34, 15, "#ffe6a8"); ctx.restore(); } }
            else if (!on) { ctx.save(); ctx.translate(-136, 110); ctx.scale(0.48, 0.48); flat(0, 10, 130, 60, "#c3d3e8"); flat(0, 0, 130, 60, "#ffffff"); ctx.restore(); cooked(-136, 104, 0.5, 0, 0); }
            if (hint) { double q = Math.abs(Math.sin(t * 3)); hand(cx + 8 * q, 10 + 12 * q); }
        }
        public override void skip() { if (pancakes) pd.n = 3; }
        public override void demo() { on = true; grow = 1; flips = 1; toss = 0.4; if (pancakes) pd.n = 1; }
    }

    /// <summary>Hold the button of the blender.</summary>
    public sealed class BlendStep : Step
    {
        readonly Vessel v; readonly string to; double p, snd; bool held; int pid = -1; public BlendStep(Vessel v, string to) { this.v = v; this.to = to; ask = "Podrž tlačítko a mixuj!"; sign = "🍓"; }
        public override void start() { v.to = to; v.liquid ??= "#ffffff"; }
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; p = Math.min(1, p + 0.05); }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { if (held && !ended) { idle = 0; p = Math.min(1, p + dt / 2.3); v.turn += dt * 13; snd += dt; if (snd > 0.1) { snd = 0; tone(150 + p * 130, 0.14, "sawtooth", 0.045, 165 + p * 140); noise(0.12, 0.05, 900); } if (p >= 1) { v.level = 0.85; finish(); } } v.mixed = p; v.level = Math.max(v.level, 0.4 + p * 0.45); }
        public override void draw()
        {
            double sk = held && !ended ? 1 : 0; ctx.save(); ctx.translate(Math.sin(t * 60) * 2.4 * sk, Math.cos(t * 47) * 1.6 * sk); v.draw(Math.max(0.01, 1 - p * 1.25)); box(-72, -152, 144, 20, 9, v.c); box(-22, -166, 44, 18, 8, Toon.deep(v.c, 0.15)); double r = 25 * (held ? 0.9 : 1 + Math.sin(t * 5) * 0.06); flat(0, 92, r + 4, r + 4, "rgba(43,35,64,.3)"); flat(0, 90, r + 3, r + 3, "#ffffff"); flat(0, 90, r, r, held ? "#2fa85a" : "#3cc46e"); shape("#ffffff", -6, 80, 11, 90, -6, 100); ctx.restore(); StirStep.bar(p); if (hint && !held) { double q = Math.abs(Math.sin(t * 2)); hand(8 + 6 * q, 96 + 10 * q); }
        }
        public override void skip() { v.bits.Clear(); }
        public override void demo() { p = 0.5; v.turn = 3; }
    }

    /// <summary>Hold a finger to fill the shape of the ice lolly.</summary>
    public sealed class FillStep : Step
    {
        LollyDish d => (LollyDish)k.dish; bool held; int pid = -1; double snd; public FillStep() { ask = "Podrž prst a naplň formičku!"; sign = "jug"; }
        public override bool above => true;
        public override void down(double x, double y, int id, double sx, double sy) { held = true; pid = id; d.fill = Math.min(1, d.fill + 0.04); }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { if (!held || ended) return; idle = 0; d.fill = Math.min(1, d.fill + dt / 2.1); snd += dt; if (snd > 0.13) { snd = 0; tone(300 + d.fill * 420, 0.13, "sine", 0.09, 360 + d.fill * 440); noise(0.12, 0.04, 1200); } if (d.fill >= 1) finish(); }
        public override void draw()
        {
            ctx.save(); ctx.translate(-14, 4); ctx.scale(0.9, 0.9); if (held && d.fill < 1) { d.draw(); line(d.col, 15, 62, -156, 14, -120, 6, Math.min(110, 135 - 272 * d.fill)); } else d.draw(); ctx.restore(); if (!ended) { ctx.save(); ctx.translate(92, -112); ctx.rotate(held ? -1.0 : -0.25 + Math.sin(t * 3) * 0.05); drawPic("jug" + d.col, 130, 130, 0, 0, () => { ctx.beginPath(); ctx.ellipse(38, 0, 20, 26, 0, 0, Math.PI * 2); ctx.lineWidth = 10; ctx.strokeStyle = "#cfe6f6"; ctx.stroke(); vbox(-42, -46, 80, 96, 16, "#f4fbff", "#c5e2f5"); vbox(-35, -20, 66, 63, 11, shade(d.col, 0.3), d.col); shape("#f4fbff", -42, -46, -58, -52, -42, -26); flat(-24, 10, 5, 22, "rgba(255,255,255,.7)"); }); ctx.restore(); } if (hint && !held) { double q = Math.abs(Math.sin(t * 2)); hand(6 * q, 30 + 10 * q); }
        }
        public override void skip() => d.fill = 1;
        public override void demo() => d.fill = 0.5;
    }

    /// <summary>Scoops of ice cream onto the cone.</summary>
    public sealed class ScoopStep : Step
    {
        ConeDish d => (ConeDish)k.dish; public ScoopStep(string[] cs) { ask = "Dej tři kopečky do kornoutu!"; sign = "sc"; sh = new Shelf(false, cs.Select(c => "sc:" + c).ToArray()); sh.drop = drop; sign = "wafer"; } public override bool shelf => true;
        void drop(string id, double x, double y) { if (d.scoops.Count >= 3) return; idle = 0; d.scoops.Add(id.Substring(3)); d.pop.Add(0.1); boingSound(); say(new[] { "Jedna!", "Dvě!", "Tři!" }[d.scoops.Count - 1], true); splash(0, ConeDish.at(d.scoops.Count - 1), d.scoops.Last(), 10); if (d.scoops.Count == 3) finish(1.2); }
        public override void update(double dt) { for (int i = 0; i < d.pop.Count; i++) d.pop[i] = Math.min(1, d.pop[i] + dt * 3); }
        public override void draw() { ctx.save(); ctx.translate(0, 12); ctx.scale(0.95, 0.95); d.draw(); ctx.restore(); }
        public override void over() { base.over(); if (hint) sh.show(k.ox, k.oy + (ConeDish.at(d.scoops.Count) - 10) * k.S); }
        public override void skip() { for (int i = 0; i < 3; i++) { d.scoops.Add(sh.its[i].id.Substring(3)); d.pop.Add(1); } }
        public override void demo() { d.scoops.Add(sh.its[0].id.Substring(3)); d.pop.Add(1); }
    }

    /// <summary>Choose the icing; it runs down the cake.</summary>
    public sealed class IcingStep : Step
    {
        CakeDish d => (CakeDish)k.dish; public IcingStep() { ask = "Jakou polevu?"; sign = "cream"; sh = new Shelf(false, "ic:#ff8fc0", "ic:#7cc6f0", "ic:#fffaf2", "ic:#7a4a2c", "ic:#b48cff", "ic:#8fe08a"); sh.drop = (id, x, y) => { if (d.icing != null) return; d.icing = id.Substring(3); d.drip = 0; noise(0.8, 0.07, 800); tone(520, 0.8, "sine", 0.12, 240); finish(1.7); }; } public override bool shelf => true;
        public override void update(double dt) { if (d.icing != null) d.drip = Math.min(1, d.drip + dt * 1.1); }
        public override void draw() { ctx.save(); ctx.translate(0, 10); d.draw(); if (d.icing != null && d.drip < 0.75) line(d.icing, 26 * (1 - d.drip), 0, -230, 0, -46); ctx.restore(); }
        public override void over() { base.over(); if (hint) sh.show(k.ox, k.oy - 40 * k.S); }
        public override void skip() { d.icing = "#ff8fc0"; d.drip = 1; } public override void demo() { d.icing = "#7cc6f0"; d.drip = 0.5; }
    }

    /// <summary>Blow out the candles; then the birthday song is played and everybody dances.</summary>
    public sealed class CandleStep : Step
    {
        CakeDish d => (CakeDish)k.dish; int note = -1; double next, wave; public CandleStep() { ask = "Sfoukni svíčky! Ťukni na plamínky."; sign = "flame"; }
        public override void start() { d.lit = new[] { true, true, true }; k.place(false); int m = k.guests.Count; for (int i = 0; i < m; i++) { var g = k.guests[i]; g.hat = true; g.jump = 0; g.react = null; g.s = 50; g.x = m == 1 ? -138 : (i * 2 - 1) * 146; g.y = -28; } }
        public override void down(double x, double y, int id, double sx, double sy)
        {
            if (note >= 0) { burst(sx, sy, pick(KINDS).color, 14, 260); foreach (var g in k.guests) g.jump = 1; return; } for (int i = 0; i < 3; i++) if (d.lit[i] && Math.abs(x - (i - 1) * 56 * 0.86) < 30 && y < 20) { d.lit[i] = false; d.smoke[i] = 1; noise(0.4, 0.14, 700); buzz(14); tone(500 + i * 120, 0.2, "marimba", 0.14); break; }
            if (d.lit.All(q => !q)) { note = 0; next = 0.7; confetti(4); ask = "Hodně štěstí!"; row(); }
        }
        void row() { say(ask, true); Cook.songUntil = now() + 11500; }
        public override void update(double dt)
        {
            for (int i = 0; i < 3; i++) d.smoke[i] = Math.max(0, d.smoke[i] - dt * 0.8); foreach (var g in k.guests) g.jump = Math.max(0, g.jump - dt * 1.4); if (note < 0) return; wave += dt; next -= dt; while (next <= 0 && note >= 0 && !ended) { double b = Cook.note(note++); if (b < 0) { finish(0.8); break; } next += b; if (note % 3 == 0) foreach (var g in k.guests) g.jump = 1; }
        }
        public override void draw()
        {
            ctx.save(); ctx.beginPath(); ctx.rect(-900, -600, 1800, 666); ctx.clip(); foreach (var g in k.guests) k.drawGuest(g); ctx.restore(); ctx.save(); ctx.translate(k.guests.Count == 1 ? 26 : 0, 32); double z = 0.86; ctx.scale(z, z); if (note >= 0) ctx.rotate(Math.sin(wave * 5) * 0.02); d.draw(); ctx.restore();
            if (note >= 0) for (int i = 0; i < 6; i++) { double b = (wave * 0.4 + i / 6.0) % 1, u = Math.sin(i * 2.4) * 160, v = 40 - b * 210; string c = KINDS[i].color; ctx.globalAlpha = Math.min(1, (1 - b) * 3); flat(u - 5, v + 9, 9, 7, c, -0.3); line(c, 4.5, u + 3, v + 8, u + 3, v - 16, u + 15, v - 11); } ctx.globalAlpha = 1;
            if (hint && note < 0) { int i = Array.FindIndex(d.lit, q => q); double q2 = Math.abs(Math.sin(t * 3)); if (i >= 0) hand((k.guests.Count == 1 ? 26 : 0) + (i - 1) * 56 * 0.86 + 6 * q2, -78 + 10 * q2); }
        }
        public override void skip() { d.lit = new[] { false, false, false }; }
        public override void demo() { d.lit[0] = false; d.smoke[0] = 0.8; }
    }

    /// <summary>Build the burger in any order.</summary>
    public sealed class StackStep : Step
    {
        BurgerDish d => (BurgerDish)k.dish; public StackStep(params string[] ids) { ask = "Slož hamburger!"; sign = "s_tomato"; sh = new Shelf(false, ids.Select(c => "ly:" + c).ToArray()); sh.drop = drop; } public override bool shelf => true; bool fr;
        public override void start() { if (d.fries) { fr = true; d.fries = false; } }
        void drop(string id, double x, double y) { if (d.closed || d.layers.Count >= 7) return; idle = 0; d.layers.Add(id.Substring(3)); d.last = 0; tone(300 + d.layers.Count * 60, 0.25, "sine", 0.2, 500 + d.layers.Count * 60); noise(0.1, 0.16, 500); mallet(392 * Math.pow(2, new[] { 0, 2, 4, 7, 9, 12, 14 }[d.layers.Count - 1] / 12.0)); if (d.layers.Count == 7) close(); }
        void close() { d.closed = true; d.lid = 0; popSound(600); finish(1.5); }
        public override void down(double x, double y, int id, double sx, double sy) { if (!d.closed && d.layers.Count >= 2 && k.tickHit(sx, sy)) close(); }
        public override void update(double dt) { d.last = Math.min(1, d.last + dt * 5); if (d.closed) { double o = d.lid; d.lid = Math.min(1, d.lid + dt * 2.6); if (o < 1 && d.lid >= 1) boingSound(); } if (ended && wait < 0.15 && fr) d.fries = true; }
        public override void draw() { ctx.save(); ctx.translate(0, 22); ctx.scale(1.08, 1.08); d.draw(); ctx.restore(); }
        public override void over() { base.over(); if (!d.closed) k.tick(d.layers.Count >= 2); if (hint) { if (d.layers.Count < 2) sh.show(k.ox, k.oy + 40 * k.S); else if (idle > 5) { var (x, y) = k.tickAt; Bus.tapHand(x, y); } } }
        public override void skip() { foreach (var i in sh.its) d.layers.Add(i.id.Substring(3)); d.closed = true; } public override void demo() { for (int i = 0; i < 4; i++) d.layers.Add(sh.its[i].id.Substring(3)); }
    }

    /// <summary>The magic kitchen: two colours make a third one, then one magic thing decides what happens.</summary>
    public sealed class BrewStep : Step
    {
        readonly Vessel v; readonly List<string> cols = new List<string>(); double fall = -1; string id = "", todo; int phase; public BrewStep(Vessel v) { this.v = v; ask = "Vyber dvě barvy!"; sign = "p_red"; fill("p_red", "p_yellow", "p_blue", "p_white", "p_pink", "p_green"); } public override bool shelf => true;
        void fill(params string[] ids) { sh = new Shelf(false, ids); sh.drop = drop; if (k != null) sh.layout(); }
        static readonly Dictionary<string, string> MAGIC = new Dictionary<string, string> { { "feather", "float" }, { "soapy", "bubbles" }, { "rainbow", "rainbow" }, { "toadstool", "giant" }, { "bean", "tiny" }, { "clover", "dance" } };
        void drop(string q, double x, double y) { if (fall >= 0 || ended) return; id = q; fall = 0; idle = 0; tone(420, 0.2, "sine", 0.14, 760); }
        /// <summary>How paints mix.</summary>
        static string blend(string a, string b)
        {
            if (a == b) return CookArt.POUR[a]; bool two(string x, string y) => a == x && b == y || a == y && b == x; if (two("p_red", "p_yellow")) return "#ff8f1f"; if (two("p_red", "p_blue")) return "#9a4fe0"; if (two("p_yellow", "p_blue")) return "#46c04a"; if (two("p_red", "p_white")) return "#ff8fb0"; if (two("p_blue", "p_white")) return "#8fc8ff"; if (two("p_red", "p_green")) return "#a8703a"; if (two("p_blue", "p_green")) return "#22b8b0"; return mix(CookArt.POUR[a], CookArt.POUR[b], 0.5);
        }
        void land()
        {
            splash(0, v.rim.y, CookArt.POUR.TryGetValue(id, out var c) ? c : "#ffe45c", 18); sparkleSound(0.06); noise(0.3, 0.14, 800); if (phase == 0)
            {
                cols.Add(id); v.level = Math.min(1, v.level + 0.2); v.liquid = cols.Count == 1 ? c : blend(cols[0], cols[1]); k.effect = v.liquid; if (cols.Count == 2) { phase = 1; todo = "Teď přidej kouzlo!"; }
            }
            else { v.add(id); v.boil = 1; mood = MAGIC[id]; finish(1.1); }
        }
        public static string mood = "float";
        public override void update(double dt) { if (fall >= 0) { double o = fall; fall += dt; if (o < 0.75 && fall >= 0.75) land(); if (fall > 1.2) { fall = -1; if (todo != null) { ask = todo; todo = null; sign = "feather"; fill("feather", "soapy", "rainbow", "toadstool", "bean", "clover"); k.row.jump = 1; say(ask, true); } } } }
        public override void draw()
        {
            for (int i = 0; i < 5; i++) { ctx.save(); ctx.globalAlpha = 0.95; double h = 26 * (1 + Math.sin(t * 11 + i * 2) * 0.15); flat(-60 + i * 30, 126 - h * 0.4, 9, h * 0.6, i % 2 == 0 ? "#6fe08a" : "#b0f5a0"); ctx.restore(); } v.draw(); if (fall < 0) return; double q = Math.min(1, fall / 0.35), hy = v.rim.y - 84; if (phase == 0 && CookArt.POUR.TryGetValue(id, out var c)) { double z = Math.max(0, Math.min(1, (fall - 0.3) * 5)); if (fall > 0.45 && fall < 1.1) { line(c, 14, 20, hy + 8, 9, hy + 32, 6, v.rim.y); line("rgba(255,255,255,.5)", 4, 17, hy + 14, 6, hy + 34, 3, v.rim.y); } ctx.save(); ctx.globalAlpha = Math.max(0, Math.min(1, (1.2 - fall) * 6)); ctx.translate((1 - q) * 190 + 60 * q, hy); ctx.rotate(-z * 2); CookArt.food(id, 0, 0, 98); ctx.restore(); } else if (fall < 0.75) { double d = Math.max(0, fall - 0.35); ctx.save(); ctx.translate((1 - q) * 190, hy + d * d * 560); ctx.rotate(d * 5); CookArt.food(id, 0, 0, 90); ctx.restore(); }
        }
        public override void over() { base.over(); if (hint && fall < 0) sh.show(k.ox, k.oy + (v.rim.y - 30) * k.S); }
        public override void skip() { id = "p_red"; land(); id = "p_blue"; land(); id = new[] { "feather", "soapy", "rainbow", "toadstool", "bean", "clover" }[k.n % 6]; land(); ended = false; } public override void demo() { id = "p_yellow"; land(); id = "p_blue"; land(); fall = 1.19; }
    }

    /// <summary>Feed the guests; everybody reacts in its own way.</summary>
    public sealed class ServeStep : Step
    {
        public override double? cookAt => k.guests.Count == 1 ? -112 : wide ? -290 : (double?)null; public override double cookH => k.guests.Count == 1 ? 262 : 280;
        double fly = -1, fx, fy, end = -1; int bites; Guest to; bool held; int pid = -1; double hx, hy; int need => k.guests.Count * (k.house == "magic" ? 2 : 3); public ServeStep() { ask = "Dobrou chuť! Nakrm hosta."; }
        public override void start() { k.place(false); if (k.house == "magic") ask = "Dej mu ochutnat!"; else if (k.guests.Count > 1) ask = "Dobrou chuť! Nakrm hosty."; ended = false; foreach (var g in k.guests) { g.hat = false; g.react = null; g.bites = 0; g.jump = 1; } if (k.dish is PotionDish d) d.col = k.effect ?? "#a06cf5"; }
        (double x, double y) plate => (0, 92); double z => k.dish is PotionDish ? 0.62 : k.dish is ConeDish ? 0.52 : k.dish is LollyDish ? 0.5 : k.guests.Count > 1 ? 0.5 : 0.6;
        Guest hungry => k.guests.Where(g => g.react == null).OrderBy(g => g.bites).FirstOrDefault(); (double x, double y) lips(Guest g) => (g.x, g.y + g.s * 0.5);
        void feed(Guest g, double x, double y) { if (fly >= 0 || g == null) return; to = g; fx = x; fy = y; fly = 0; tone(420, 0.2, "sine", 0.14, 720); }
        public override void down(double x, double y, int id, double sx, double sy)
        {
            if (end >= 0) { burst(sx, sy, pick(KINDS).color, 12, 240); popSound(rand(420, 800)); foreach (var g in k.guests) if (Math.hypot(x - g.x, y - g.y) < g.s * 1.3) g.jump = 1; return; } if (fly >= 0 || bites >= need) return; foreach (var g in k.guests) if (g.react == null && g.bites * k.guests.Count <= bites && Math.hypot(x - g.x, y - g.y - 10) < g.s * 1.15) { feed(g, plate.x, plate.y); return; } held = true; pid = id; hx = x; hy = y;
        }
        public override void move(double x, double y, int id) { if (held && id == pid) { hx = x; hy = y; idle = 0; foreach (var g in k.guests) if (g.react == null && fly < 0) { var (u, v) = lips(g); if (Math.hypot(u - x, v - y) < g.s * 0.62) { held = false; feed(g, x, y); return; } } } }
        public override void up(int id) { if (held && id == pid) { held = false; var g = k.guests.Where(q => q.react == null).OrderBy(q => Math.hypot(q.x - hx, q.y - hy) + q.bites * 60).FirstOrDefault(); feed(g, hx, hy); } }
        public override void update(double dt)
        {
            foreach (var g in k.guests) { g.jump = Math.max(0, g.jump - dt * 1.2); g.chew = Math.max(0, g.chew - dt); if (g.react != null) g.rt += dt; double w = 0; if (g.react == null) { if (fly >= 0 && to == g) w = 1; else if (held) w = Math.max(0, 1 - Math.hypot(hx - g.x, hy - g.y) / 260); } g.open += (w - g.open) * Math.min(1, dt * 12); }
            if (fly >= 0) { fly += dt * 2.6; if (fly >= 1) { fly = -1; bites++; to.bites++; to.chew = 0.85; k.dish.left = Math.max(0, 1 - bites / (double)need); for (int i = 0; i < 3; i++) if (k.dish.sip == null) noise(0.07, 0.22, 1500 - i * 200, i * 0.17); else tone(260 + i * 90, 0.12, "sine", 0.18, 180 + i * 90, i * 0.13); buzz(16); var (u, v) = lips(to); splash(u, v, k.dish.sip ?? "#ffd98a", 7); if (bites == need) end = 0; } }
            if (end >= 0) { double o = end; end += dt; if (o < 0.95 && end >= 0.95) { k.happy = 2.6; foreach (var g in k.guests) k.react(g, k.house == "magic" ? BrewStep.mood : null); ask = k.house == "magic" ? "Páni! To je kouzlo!" : "Mňam! To byla dobrota!"; say(ask, true); } if (o < 1.9 && end >= 1.9) k.end(); }
        }
        void bite(double x, double y) { if (k.dish.sip != null && k.house != "magic") { ctx.save(); ctx.translate(x + 34, y + 26); ctx.rotate(2.2); CookArt.spoon(0, 0, 0.62, k.dish.sip); ctx.restore(); return; } ctx.save(); ctx.translate(x, y); double q = k.house == "magic" ? 0.42 : 0.24; if (k.house == "magic" && fly > 0.3) ctx.rotate(Math.min(1, (fly - 0.3) * 2) * 0.9); ctx.scale(q, q); bool st = k.dish.stand; double l = k.dish.left; k.dish.stand = false; k.dish.left = k.house == "magic" ? 0.8 : 1; if (k.dish is CakeDish c) { var li = c.lit; c.lit = null; c.draw(); c.lit = li; } else k.dish.draw(); k.dish.stand = st; k.dish.left = l; ctx.restore(); }
        public override void draw()
        {
            ctx.save(); ctx.beginPath(); ctx.rect(-900, -600, 1800, 666); ctx.clip(); foreach (var g in k.guests) if (g.react == null) k.drawGuest(g); ctx.restore(); foreach (var g in k.guests) if (g.react != null) { if (g.react == "float") { k.drawGuest(g); continue; } ctx.save(); ctx.beginPath(); ctx.rect(-900, -600, 1800, 666); ctx.clip(); k.drawGuest(g); ctx.restore(); }
            var (px, py) = plate; ctx.save(); ctx.translate(px, py); ctx.scale(z, z); if (k.dish is PizzaDish || k.dish is ConeDish || k.dish is LollyDish) drawPic("plateb", 330, 80, 0, k.dish is PizzaDish ? 70 : 130, () => CookArt.dishPlate(0)); if (k.dish is CakeDish c) { var li = c.lit; c.lit = null; k.dish.drawLeft(); c.lit = li; } else if (k.dish is PizzaDish) { ctx.scale(1, 0.78); k.dish.drawLeft(); } else k.dish.drawLeft(); ctx.restore();
            if (held) bite(hx, hy); else if (fly >= 0) { var (u, v) = lips(to); double e = fly * (2 - fly); bite(fx + (u - fx) * e, fy + (v - fy) * e - Math.sin(fly * Math.PI) * 24); }
            if (idle > 2.6 && fly < 0 && bites < need && !held) { var g = hungry; if (g != null) { var (u, v) = lips(g); double q = Math.min(1, t * 0.7 % 1.25); q = q * q * (3 - 2 * q); hand(px + (u - px) * q, py + (v - py) * q); } }
        }
        public override void demo() { bites = need; end = 0.9; k.dish.left = 0; }
    }
}
