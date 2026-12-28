using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Painted things of the last games: the cars of Veselá jízda "v_…", things along the road and in the garden "l_…", food and toys "x_…".</summary>
    public static partial class Painted
    {
        // the picture of a car: middles of the two wheels, the seat, the edge of the door the driver looks over (all in parts of the picture), the lamp on the roof
        sealed class Cab { public double a, b, seat, size, wheel, up; public double[] lip; public double lx, ly; }
        static readonly Dictionary<string, Cab> CABS = new Dictionary<string, Cab>
        {
            ["race"] = new Cab { a = 0.238, b = 0.742, seat = 0.47, size = 40, wheel = 12, up = 4, lip = new[] { 0.345, 0.27, 0.375, 0.40, 0.41, 0.48, 0.47, 0.505, 0.56, 0.495, 0.585, 0.45, 0.59, 0.25 } },
            ["police"] = new Cab { a = 0.214, b = 0.76, seat = 0.47, size = 40, wheel = 12, up = 4, lip = new[] { 0.33, 0.25, 0.37, 0.35, 0.41, 0.42, 0.47, 0.44, 0.56, 0.435, 0.585, 0.40, 0.59, 0.2 }, lx = 0.245, ly = 0.1 },
            ["fire"] = new Cab { a = 0.242, b = 0.753, seat = 0.66, size = 36, wheel = 12, up = 4, lip = new[] { 0.56, 0.40, 0.58, 0.50, 0.61, 0.54, 0.66, 0.55, 0.72, 0.545, 0.735, 0.50, 0.74, 0.35 }, lx = 0.435, ly = 0.07 },
            ["ambulance"] = new Cab { a = 0.228, b = 0.757, seat = 0.565, size = 36, wheel = 12, up = 4, lip = new[] { 0.46, 0.42, 0.48, 0.52, 0.51, 0.57, 0.55, 0.585, 0.61, 0.58, 0.64, 0.55, 0.645, 0.4 }, lx = 0.25, ly = 0.08 },
            ["monster"] = new Cab { a = 0.227, b = 0.765, seat = 0.51, size = 40, wheel = 15, up = 8, lip = new[] { 0.39, 0.2, 0.42, 0.28, 0.46, 0.335, 0.52, 0.35, 0.59, 0.345, 0.61, 0.3, 0.615, 0.15 } },
            ["ice"] = new Cab { a = 0.229, b = 0.766, seat = 0.635, size = 36, wheel = 12, up = 4, lip = new[] { 0.54, 0.53, 0.56, 0.62, 0.60, 0.665, 0.66, 0.67, 0.70, 0.66, 0.71, 0.6, 0.715, 0.48 } }
        };
        /// <summary>A car 100 units long that stands on y = 0; colour = its number in ToonCar.COLORS.</summary>
        public static bool car(string kind, int colour, string driver, double spin, bool lights)
        {
            string key = "v_" + kind + colour; if (!prop("v_" + kind) || !CABS.TryGetValue(kind, out var c)) return false; if (get(key) == null) key = "v_" + kind; const double w = 104; double h = w * ratio(key), x0 = -w / 2, y0 = -c.up - h; double X(double u) => x0 + u * w; double Y(double v) => y0 + v * h;
            prop(key, x0, y0, w, 0, 0, 0);
            if (driver != null)
            {
                var l = c.lip; int n = l.Length; ctx.save(); ctx.beginPath(); ctx.moveTo(X(l[0]) - 30, -200); ctx.lineTo(X(l[0]) - 30, Y(l[1])); for (int i = 0; i < n; i += 2) ctx.lineTo(X(l[i]), Y(l[i + 1])); ctx.lineTo(X(l[n - 2]) + 30, Y(l[n - 1])); ctx.lineTo(X(l[n - 2]) + 30, -200); ctx.closePath(); ctx.clip();
                double low = 0; for (int i = 1; i < n; i += 2) low = Math.max(low, l[i]); Toon.bust(driver, X(c.seat), Y(low) - c.size * 0.5 + Math.sin(t * 9) * 0.6, c.size); ctx.restore();
            }
            if (lights && c.lx > 0 && Math.sin(t * 14) > 0) Scenes.glow(X(c.lx), Y(c.ly), 17, 14, "255,240,170", 0.9);
            foreach (var u in new[] { c.a, c.b }) prop("m_wheel", X(u), -c.wheel, c.wheel * 2, spin); return true;
        }

        /// <summary>Things along the road: picture and height, when a car is 100 units long.</summary>
        static readonly Dictionary<string, (string k, double h)> ROADSIDE = new Dictionary<string, (string, double)>
        {
            ["tree"] = ("t_tree", 122), ["tree2"] = ("t_apple", 104), ["pine"] = ("t_fir", 130), ["bush"] = ("t_bush", 44), ["mushroom"] = ("l_mushroom", 44), ["flower"] = ("x_sunflower", 54), ["tulip"] = ("x_tulip", 46),
            ["snowpine"] = ("t_firW", 132), ["snowpine2"] = ("t_treeW", 108), ["snowbush"] = ("t_bushW", 42), ["snowman"] = ("l_snowman", 102), ["igloo"] = ("l_igloo", 78), ["snowball"] = ("p_snow", 28),
            ["lolly"] = ("l_lolly", 124), ["lolly2"] = ("l_lolly2", 98), ["cone"] = ("l_cone", 128), ["cane"] = ("l_cane", 92), ["gum"] = ("l_gum", 32), ["gum2"] = ("l_gum", 26),
            ["palm"] = ("l_palm", 138), ["palm2"] = ("l_palm", 108), ["umbrella"] = ("l_umbrella", 104), ["castle"] = ("l_castle", 92), ["shell"] = ("l_shell", 34), ["starfish"] = ("l_shell", 28), ["stone"] = ("l_rock", 26),
            ["acacia"] = ("l_acacia", 122), ["cactus"] = ("l_cactus", 88), ["rock"] = ("l_rock", 56), ["drygrass"] = ("l_drygrass", 38), ["star"] = ("p_star", 50), ["spring"] = ("l_spring", 38)
        };
        public static bool roadside(string n, double x, double y, double unit) => ROADSIDE.TryGetValue(n, out var p) && prop(p.k) && standing(p.k, x, y, p.h * unit);

        static readonly (string id, double line)[] LANDS = { ("meadow", 0.37), ("candy", 0.44), ("winter", 0.4), ("beach", 0.46), ("zoo", 0.41) };
        /// <summary>The land behind the road: the picture and its mirror image side by side, moving slowly past. y = where its ground begins, up = how far it may still move down.</summary>
        public static bool panorama(int land, double shift, double y, double lift, double up)
        {
            var (id, line) = LANDS[land]; var i = get(id == "meadow" ? id : "b_" + id); if (i == null || Ctx.lineArt) return false; double s = Math.max((y + up) / line, (H - y) / (1 - line) * 0.62), top = y + lift - line * s, off = (W - s) / 2 - shift; int a = (int)Math.floor(-off / s), b = (int)Math.floor((W - off) / s);
            for (int n = a; n <= b; n++) { double x = off + n * s; if ((n & 1) == 0) ctx.drawImage(i, x, top, s + 1, s); else { ctx.save(); ctx.translate(x + s, 0); ctx.scale(-1, 1); ctx.drawImage(i, -1, top, s + 1, s); ctx.restore(); } }
            return true;
        }
        /// <summary>A land inside a circle.</summary>
        public static bool landBall(int land, double x, double y, double r)
        {
            var (id, line) = LANDS[land]; var i = get(id == "meadow" ? id : "b_" + id); if (i == null || Ctx.lineArt) return false; double s = r * 2.5; ctx.drawImage(i, x - s / 2, y + r * 0.22 - line * s, s, s); return true;
        }

        // ---------- the garden ----------
        /// <summary>The basket; front = only the wall in front of the things inside.</summary>
        public static bool basket(double x, double y, double s, bool front)
        {
            if (!prop("l_basket")) return false; double w = s * 0.86, h = w * ratio("l_basket"), top = y - s * 0.5; if (!front) return prop("l_basket", x, top, w, 0, 0.5, 0); return part("l_basket", 0, 0.5, 1, 1, x - w / 2, top + h * 0.5, w, h * 0.5);
        }

        // ---------- food and toys ----------
        static readonly Dictionary<string, string> THINGS = new Dictionary<string, string>
        {
            ["🍎"] = "apple", ["🍐"] = "pear", ["🍓"] = "strawberry", ["🍞"] = "bread", ["🥦"] = "broccoli", ["🍪"] = "cookie", ["🍅"] = "tomato", ["🍒"] = "cherries", ["🫐"] = "blueberry", ["🍬"] = "candy", ["🥛"] = "milk", ["🥕"] = "carrot", ["🍌"] = "banana", ["🧀"] = "cheese", ["🍯"] = "honey", ["🌽"] = "corn",
            ["⚽"] = "football", ["🪁"] = "kite", ["🎈"] = "balloon", ["🧩"] = "jigsaw", ["🪀"] = "yoyo", ["🎨"] = "palette", ["🚲"] = "bike", ["🌻"] = "sunflower", ["🌷"] = "tulip", ["🦴"] = "bone", ["🌿"] = "leaves", ["🌰"] = "acorn", ["🎋"] = "bamboo", ["🌸"] = "blossom", ["blocks"] = "blocks", ["rings"] = "rings", ["🚜"] = "tractor", ["✈️"] = "plane", ["bucket"] = "bucket", ["🚀"] = "rocket"
        };
        public static bool thing(string e, double x, double y, double s) => !Ctx.lineArt && !CookArt.solid && THINGS.TryGetValue(e, out var k) && fit("x_" + k, x, y, s);
    }
}
