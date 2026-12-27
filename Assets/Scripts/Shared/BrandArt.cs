using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Cheerful cars with animals inside for Lehké značky. Units: a car seen from the side is 200 wide, y = 0 is the ground.</summary>
    public static partial class BuildArt
    {
        public sealed class CarLook { public string kind, col, driver, friend; }
        public static readonly string[] CAR_KINDS = { "hatch", "sedan", "suv", "sport" };
        public static readonly string[] CAR_COLORS = { "#ff5148", "#3d8bff", "#3cc46e", "#ffb81f", "#a066ff", "#ff7eb6", "#ff8a2a", "#22bfc4" };
        /// <summary>Cabin below and above, roof, waist line, wheels.</summary>
        static (double x0, double x1, double t0, double t1, double top, double belt, double wr) form(string kind) => kind == "sedan" ? (-68, 58, -44, 14, -126, -72, 23) : kind == "suv" ? (-92, 54, -86, 20, -138, -78, 26) : kind == "sport" ? (-40, 46, 0, 0, -104, -64, 24) : (-86, 60, -74, 16, -130, -73, 23);
        /// <summary>Where the badge sits on the door.</summary>
        public const double BADGE_Y = -47, BADGE = 60;

        static void cabin(double x0, double x1, double t0, double t1, double top, double belt)
        {
            ctx.beginPath(); ctx.moveTo(x0, belt); ctx.lineTo(t0 - 5, top + 16); ctx.quadraticCurveTo(t0, top, t0 + 16, top); ctx.lineTo(t1 - 12, top); ctx.quadraticCurveTo(t1 + 2, top, t1 + 9, top + 10); ctx.lineTo(x1, belt); ctx.closePath();
        }
        static void windowPath(string kind) { var f = form(kind); cabin(f.x0 + 8, f.x1 - 10, f.t0 + 7, f.t1 - 4, f.top + 9, f.belt - 1); }
        static void wing(double belt, double dy)
        {
            ctx.beginPath(); ctx.moveTo(-90, -17 + dy); ctx.quadraticCurveTo(-100, -18 + dy, -100, -32 + dy); ctx.lineTo(-98, belt + 14 + dy); ctx.quadraticCurveTo(-96, belt - 3 + dy, -80, belt - 3 + dy); ctx.lineTo(50, belt - 3 + dy); ctx.quadraticCurveTo(84, belt + dy, 95, belt + 22 + dy); ctx.quadraticCurveTo(101, belt + 32 + dy, 101, -32 + dy); ctx.quadraticCurveTo(101, -17 + dy, 90, -17 + dy); ctx.closePath();
        }
        static void sideBody(string kind, string c)
        {
            var f = form(kind); string d = dk(c, 0.2), l = lt(c, 0.36); bool open = kind == "sport";
            if (open)
            {
                // windscreen and a rear wing
                shape("rgba(190,238,255,.9)", 38, f.belt, 49, f.belt, 30, -101, 23, -101); line("#ffffff", 4, 48, f.belt, 28, -102); box(-100, -92, 36, 9, 4.5, d); box(-100, -94, 36, 8, 4, c); shape(d, -90, -86, -80, -86, -74, f.belt + 4, -86, f.belt + 4);
            }
            else
            {
                if (kind == "suv") { box(-74, f.top - 8, 84, 5, 2.5, "#3a3350"); foreach (var x in new[] { -64.0, -4.0 }) box(x, f.top - 6, 5, 8, 1, "#3a3350"); }
                cabin(f.x0, f.x1, f.t0, f.t1, f.top, f.belt + 6); ctx.fillStyle = lin(0, f.top, 0, f.belt, l, c); ctx.fill(); box(f.t0 + 14, f.top + 3, f.t1 - f.t0 - 30, 3.5, 1.7, "rgba(255,255,255,.6)");
                windowPath(kind); ctx.fillStyle = lin(0, f.top, 0, f.belt, "#6aa6dc", "#c9efff"); ctx.fill();
            }
            wing(f.belt, 3); ctx.fillStyle = d; ctx.fill(); wing(f.belt, 0); ctx.fillStyle = lin(0, f.belt - 4, 0, -16, l, c, c, dk(c, 0.1)); ctx.fill();
            box(-78, f.belt + 2, 126, 4, 2, "rgba(255,255,255,.55)"); flat(66, f.belt + 7, 13, 3, "rgba(255,255,255,.55)", 0.2);
            // doors, handles, bumpers, lamps
            if (!open) { line("rgba(40,20,60,.2)", 2, -34, f.belt + 2, -34, -20); line("rgba(40,20,60,.2)", 2, 42, f.belt + 2, 34, -20); } box(-98, -26, 197, 8, 4, dk(c, 0.3)); box(-106, -34, 18, 13, 6, "#eef3fc"); box(-106, -28, 18, 7, 3.5, "#b9c5dc"); box(90, -34, 18, 13, 6, "#eef3fc"); box(90, -28, 18, 7, 3.5, "#b9c5dc");
            box(-101, f.belt + 15, 9, 15, 4, "#ff3f4e"); ball(92, f.belt + 25, 9, 10, "#ffffff", "#fff3b0", "#ffcf4a"); if (!open) { box(46, f.belt - 13, 13, 12, 5, d); box(47, f.belt - 14, 12, 11, 5, c); }
            foreach (var x in new[] { -60.0, 60.0 }) { ctx.save(); ctx.beginPath(); ctx.rect(x - 40, -70, 80, 54); ctx.clip(); flat(x, -f.wr + 1, f.wr + 7, f.wr + 7, d); flat(x, -f.wr + 1, f.wr + 4, f.wr + 4, "#2f2a44"); ctx.restore(); }
        }
        static void carWheel(double r)
        {
            flat(0, 0, r, r, "#2f2a44"); flat(0, 0, r * 0.86, r * 0.86, "#443c5e"); ball(0, 0, r * 0.62, r * 0.62, "#ffffff", "#dfe7f4", "#a5b2cd"); for (int i = 0; i < 5; i++) { double a = i * TAU / 5; flat(Math.cos(a) * r * 0.37, Math.sin(a) * r * 0.37, r * 0.12, r * 0.12, "#6b7896"); } flat(0, 0, r * 0.17, r * 0.17, "#ffc83a");
        }
        /// <summary>A car from the side, facing right. hop = 0 to 1 jumps, spin turns the wheels, joy makes the animals bounce.</summary>
        public static void sideCar(CarLook c, double x, double y, double s, double spin, double hop, double joy, Action badge)
        {
            var f = form(c.kind); bool open = c.kind == "sport"; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); glow(0, 2, 118, 11, "30,30,60", 0.5); ctx.translate(0, -hop * 34); double bob = Math.sin(t * 5 + c.col[3]) * 0.8;
            ctx.save(); ctx.translate(0, bob); double by = Math.abs(Math.sin(t * 11)) * joy * 7;
            if (open) { headPic(c.driver, 6, -96 - by, 62, s); headPic(c.friend, -42, -92 - Math.abs(Math.cos(t * 11)) * joy * 7, 52, s); }
            Build.put(Build.pic("sidecar" + c.kind + c.col, 230, 164, s, () => { ctx.translate(0, 68); sideBody(c.kind, c.col); }), 0, -68, 230, 164);
            if (!open)
            {
                double xl = f.x0 + 8, p = (f.x0 + f.x1) / 2 - 3; ctx.save(); windowPath(c.kind); ctx.clip(); headPic(c.friend, (xl + p) / 2 + 3, f.belt - 22 - Math.abs(Math.cos(t * 11)) * joy * 5, 50, s); headPic(c.driver, p + 30, f.belt - 23 - by, 54, s);
                shape("rgba(255,255,255,.28)", p + 8, f.belt, p + 26, f.top, p + 36, f.top, p + 18, f.belt); shape("rgba(255,255,255,.22)", xl + 8, f.belt, xl + 24, f.top, xl + 31, f.top, xl + 15, f.belt); ctx.restore(); box(p - 4, f.top + 6, 8, f.belt - f.top - 3, 1, c.col);
            }
            ctx.save(); ctx.translate(0, BADGE_Y); badge?.Invoke(); ctx.restore(); ctx.restore();
            foreach (var u in new[] { -60.0, 60.0 }) { ctx.save(); ctx.translate(u, -f.wr + 1); ctx.rotate(spin); Build.put(Build.pic("carwheel" + f.wr, 60, 60, s, () => carWheel(f.wr)), 0, 0, 60, 60); ctx.restore(); }
            ctx.restore();
        }

        static void frontBody(string c)
        {
            string d = dk(c, 0.2), l = lt(c, 0.36);
            foreach (var e in new[] { -1, 1 }) { box(e * 58 - 15, -30, 30, 32, 8, "#2f2a44"); box(e * 82 - 9, -96, 18, 15, 6, d); box(e * 82 - 8, -97, 16, 13, 6, c); }
            cabin(-62, 62, -40, 40, -146, -84); ctx.fillStyle = lin(0, -146, 0, -84, l, c); ctx.fill(); box(-32, -143, 64, 4, 2, "rgba(255,255,255,.6)"); cabin(-52, 52, -33, 33, -137, -86); ctx.fillStyle = lin(0, -137, 0, -86, "#6aa6dc", "#c9efff"); ctx.fill();
        }
        static void frontBonnet(string c)
        {
            string d = dk(c, 0.2), l = lt(c, 0.36);
            box(-80, -91, 160, 76, 28, d); vbox(-80, -94, 160, 74, 28, l, c, dk(c, 0.08)); box(-50, -90, 100, 5, 2.5, "rgba(255,255,255,.6)");
            foreach (var e in new[] { -1, 1 }) { flat(e * 56, -60, 18, 18, d); ball(e * 56, -61, 15.5, 15.5, "#ffffff", "#fff6c4", "#ffd45a"); flat(e * 56 - 5, -67, 4.5, 3.5, "#ffffff"); }
            box(-86, -32, 172, 17, 8, "#b9c5dc"); box(-86, -34, 172, 14, 7, "#f2f6fd"); foreach (var e in new[] { -1, 1 }) box(e * 60 - 9, -30, 18, 6, 3, "#ffab2e");
        }
        /// <summary>A car looking at us, 172 units wide.</summary>
        public static void frontCar(CarLook c, double x, double y, double s, double hop, double joy, Action badge)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); glow(0, 1, 100, 10, "30,30,60", 0.55); ctx.translate(0, -hop * 26);
            Build.put(Build.pic("frontcar" + c.col, 200, 160, s, () => { ctx.translate(0, 72); frontBody(c.col); }), 0, -72, 200, 160);
            ctx.save(); cabin(-52, 52, -33, 33, -137, -80); ctx.clip(); headPic(c.driver, 0, -111 - Math.abs(Math.sin(t * 11)) * joy * 5, 58, s); shape("rgba(255,255,255,.26)", -36, -84, -18, -140, -6, -140, -24, -84); ctx.restore();
            Build.put(Build.pic("frontnose" + c.col, 200, 100, s, () => { ctx.translate(0, 52); frontBonnet(c.col); }), 0, -52, 200, 100);
            if (joy > 0) foreach (var e in new[] { -1, 1 }) glow(e * 56, -61, 34, 34, "255,240,150", 0.7 * Math.abs(Math.sin(t * 9)));
            ctx.save(); ctx.translate(0, -56); ctx.scale(0.93, 0.93); badge?.Invoke(); ctx.restore(); ctx.restore();
        }

        // ---------- the garages ----------
        /// <summary>The long house with the garages; top = where its roof starts, gy = the ground in front of the doors.</summary>
        public static void garageHouse(double top, double gy, double k)
        {
            tripSky(); if (H > W || top > 60) town(top + 70 * k, k * 0.8, 260 * k, double.NaN, 0, 2);
            vfill(0, top + 20 * k, W, gy - top - 20 * k, "#fff3d6", "#ffdca0"); for (int r = 0; r < 14; r++) for (double x = r % 2 * 34 * k; x < W; x += 68 * k) { double y = top + (44 + r * 26) * k; if (y > gy - 50 * k) break; if (wrapTo(Math.round(x / k / 34) * 7 + r * 5, 11) < 3) box(x, y, 40 * k, 14 * k, 4 * k, "rgba(232,168,96,.28)"); }
            vfill(0, gy - 32 * k, W, 32 * k, "#e8a86a", "#c98548");
            // a striped awning along the roof
            double w = 46 * k; for (double x = -w * 0.2; x < W; x += w) { bool red = (int)Math.round(x / w) % 2 == 0; string a = red ? "#ff6b5c" : "#ffffff"; ctx.beginPath(); ctx.rect(x, top, w + 1, 24 * k); ctx.fillStyle = a; ctx.fill(); flat(x + w / 2, top + 24 * k, w / 2, 11 * k, a); } vfill(0, top, W, 9 * k, "rgba(255,255,255,.5)", "rgba(255,255,255,0)"); vfill(0, top + 35 * k, W, 16 * k, "rgba(120,70,20,.16)", "rgba(120,70,20,0)"); if (snowy) for (double x = 0; x < W + 40 * k; x += 40 * k) flat(x, top, 26 * k, 9 * k, "#ffffff");
            // the yard
            vfill(0, gy, W, H - gy, "#b9c2d8", "#929dba"); vfill(0, gy, W, 14 * k, "rgba(40,40,80,.28)", "rgba(40,40,80,0)"); double q = Math.max(1, (H - gy) / 130); for (int i = 0; i < 26; i++) flat(i * 137 % 1000 / 1000.0 * W, gy + (12 + i * 47 % 110) * q, 6 * k, 2.2 * k, i % 2 == 0 ? "rgba(255,255,255,.35)" : "rgba(50,50,90,.13)");
            for (int i = 0; i < 2; i++) { double x = W * (0.5 + (i * 2 - 1) * 0.47); if (W > H) treeAt(i == 0 ? 0 : 4, x, gy + 12 * k, 0.9 * k); }
        }
        const double DW = 200, DH = 160;
        /// <summary>One garage: a dark room, whatever stands in it, the rolling door (open = 0 to 1) and its frame.</summary>
        public static void garageDoor(double x, double gy, double s, double open, string c, Action inside)
        {
            ctx.save(); ctx.translate(x, gy); ctx.scale(s, s);
            if (open > 0.01)
            {
                ctx.save(); ctx.beginPath(); ctx.rect(-DW / 2, -DH * open, DW, DH * open); ctx.clip(); vfill(-DW / 2, -DH, DW, DH, "#4b5a8c", "#8fa3d4"); shape("#6f7fb0", -DW / 2, 0, -70, -26, 70, -26, DW / 2, 0); for (int i = 0; i < 3; i++) box(-86, -DH + 34 + i * 26, 26, 5, 2, "#ffcf6a"); glow(0, -DH + 8, 90, 60, "255,240,170", 0.8); ctx.restore();
            }
            Build.put(Build.pic("garframe" + c, 236, 190, s, () => { ctx.translate(0, 86); foreach (var u in new[] { -1, 1 }) { box(u * 107 - 8, -DH - 8, 16, DH + 10, 4, dk(c, 0.2)); box(u * 107 - 8, -DH - 8, 12, DH + 8, 4, c); } box(-116, -DH - 16, 232, 18, 7, dk(c, 0.2)); box(-116, -DH - 18, 232, 16, 7, c); box(-106, -DH - 15, 212, 4, 2, "rgba(255,255,255,.5)"); }), 0, -86, 236, 190);
            if (open < 0.99)
            {
                double h = DH * (1 - open) + 4; ctx.save(); ctx.beginPath(); ctx.rect(-DW / 2, -DH, DW, h); ctx.clip();
                Build.put(Build.pic("gardoor" + c, 200, 166, s, () => { ctx.translate(0, 83); vbox(-100, -166, 200, 166, 0, lt(c, 0.5), lt(c, 0.22)); for (int i = 0; i < 7; i++) { box(-100, -166 + i * 24, 200, 3, 0, dk(c, 0.08)); box(-100, -163 + i * 24, 200, 3, 0, "rgba(255,255,255,.5)"); } for (int i = 0; i < 3; i++) { box(-77 + i * 56, -112, 42, 30, 7, "#ffffff"); vbox(-73 + i * 56, -108, 34, 22, 4, "#4f6fae", "#86b4e6"); } box(-22, -20, 44, 8, 4, "#4d5b88"); }), 0, -DH + h - 83, 200, 166);
                ctx.restore();
            }
            ctx.restore(); if (open > 0.01) inside();
        }
        /// <summary>The part of the garage the car can be seen in while it still stands inside.</summary>
        public static void garageClip(double x, double gy, double s, double open) { ctx.beginPath(); ctx.rect(x - DW / 2 * s, gy - DH * open * s, DW * s, DH * open * s + 20 * s); ctx.clip(); }
    }
}
