using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Painted parts "y_…": bars, bells, buttons, bricks, frames and small instruments, and the parrot "par_…". R O Y G T B V P W = the colour.</summary>
    public static partial class Painted
    {
        static readonly Dictionary<string, string> TINT = new Dictionary<string, string>();
        /// <summary>The painted colour nearest to a CSS colour; pale and grey ones are W.</summary>
        public static string tint(string c)
        {
            if (TINT.TryGetValue(c, out var k)) return k; UnityEngine.Color.RGBToHSV(Css.Parse(c), out float h, out float s, out _); h *= 360;
            return TINT[c] = s < 0.42f ? "W" : h < 14 || h > 345 ? "R" : h < 36 ? "O" : h < 62 ? "Y" : h < 166 ? "G" : h < 195 ? "T" : h < 236 ? "B" : h < 290 ? "V" : "P";
        }
        static bool toy(string key) => !CookArt.solid && prop(key);
        /// <summary>A picture whose edge (the part e on every side) keeps its shape, q wide, while the middle stretches to fill the box.</summary>
        public static bool nine(string key, double e, double x, double y, double w, double h, double q)
        {
            if (!toy(key)) return false; var i = get(key); q = Math.min(q, Math.min(w, h) / 2); double[] u = { 0, e, 1 - e, 1 }, a = { x, x + q, x + w - q, x + w }, b = { y, y + q, y + h - q, y + h };
            for (int r = 0; r < 3; r++) for (int c = 0; c < 3; c++) if (a[c + 1] - a[c] > 0.1 && b[r + 1] - b[r] > 0.1) slice(i, u[c], u[r], u[c + 1], u[r + 1], a[c], b[r], a[c + 1] - a[c], b[r + 1] - b[r]);
            return true;
        }
        public static bool plate(string c, double x, double y, double w, double h, double q) => nine("y_sq" + tint(c), 0.2, x, y, w, h, q);
        /// <summary>A round push button; pale colours are a white button with a coloured face.</summary>
        public static bool button(double x, double y, double r, string c)
        {
            string k = tint(c); if (!toy("y_btn" + k)) return false; PetArt.flat(x, y + r * 0.1, r * 1.01, r, "rgba(43,35,64,.22)"); prop("y_btn" + k, x, y, r * 2.04);
            if (k == "W") { ctx.save(); ctx.globalAlpha *= 0.6; PetArt.flat(x, y, r * 0.8, r * 0.8, c); ctx.restore(); }
            return true;
        }
        /// <summary>A bar of the xylophone: both ends with their screws keep their shape.</summary>
        public static bool bar(string c, double x, double y, double w, double h, bool upright)
        {
            string key = "y_bar" + tint(c); if (!toy(key)) return false; var i = get(key); double thick = upright ? w : h, len = upright ? h : w, e = 0.22, end = Math.min(len * 0.45, e * i.height / i.width * thick);
            ctx.save(); ctx.translate(x + w / 2, y + h / 2); if (!upright) ctx.rotate(-Math.PI / 2); double X = -thick / 2, Y = -len / 2;
            slice(i, 0, 0, 1, e, X, Y, thick, end); slice(i, 0, e, 1, 1 - e, X, Y + end, thick, len - end * 2); slice(i, 0, 1 - e, 1, 1, X, Y + len - end, thick, end); ctx.restore(); return true;
        }
        public static bool pianoKey(double x, double y, double w, double h, bool black)
        {
            if (!toy("y_key")) return false; var i = get("y_key"); if (black) { slice(i, 0.285, 0, 0.715, 0.525, x, y, w, h); return true; }
            double e = 0.14, q = w * e, low = Math.min(h * 0.3, 0.16 * i.height * w / i.width); double[] u = { 0, e, 1 - e, 1 }, a = { x, x + q, x + w - q, x + w };
            for (int c = 0; c < 3; c++) { slice(i, u[c], 0.6, u[c + 1], 0.8, a[c], y, a[c + 1] - a[c], h - low); slice(i, u[c], 0.84, u[c + 1], 1, a[c], y + h - low, a[c + 1] - a[c], low); }
            return true;
        }
        /// <summary>A brick made of several cells: the raised edge goes only around the outside.</summary>
        public static bool brick(IList<(int c, int r)> cells, int cols, int rows, double z, string col)
        {
            string key = "y_brick" + tint(col); if (!toy(key)) return false; var i = get(key); double x0 = -cols * z / 2, y0 = -rows * z / 2, m = 0.8; bool Has(int a, int b) => cells.Contains((a, b));
            foreach (var (a, b) in cells)
            {
                bool l = Has(a - 1, b), r = Has(a + 1, b), t = Has(a, b - 1), d = Has(a, b + 1); double x = x0 + a * z + (l ? 0 : m), y = y0 + b * z + (t ? 0 : m), w = z - (l ? 0 : m) - (r ? 0 : m), h = z - (t ? 0 : m) - (d ? 0 : m), q = z * 0.15;
                double[] us = { l ? 0.10 : 0, 0.15, 0.85, r ? 0.9 : 1 }, vs = { t ? 0.10 : 0, 0.15, 0.85, d ? 0.9 : 1 }, X = { x, x + q, x + w - q, x + w }, Y = { y, y + q, y + h - q, y + h };
                for (int n = 0; n < 9; n++) { int c = n % 3, k = n / 3; slice(i, us[c], vs[k], us[c + 1], vs[k + 1], X[c], Y[k], X[c + 1] - X[c] + (c < 2 || r ? 0.4 : 0), Y[k + 1] - Y[k] + (k < 2 || d ? 0.4 : 0)); }
            }
            return true;
        }
        /// <summary>The square back of a memory card around (0, 0): the painted card is taller, so its plain middle is left out.</summary>
        public static bool cardBack(double s)
        {
            if (!toy("y_card")) return false; var i = get("y_card"); double k = (double)i.height / i.width * s, e = 0.255 * k, o = -s / 2;
            slice(i, 0, 0, 1, 0.255, o, o, s, e); slice(i, 0, 0.256, 1, 0.260, o, o + e - 0.5, s, s - 2 * e + 1); slice(i, 0, 0.742, 1, 1, o, o + s - 0.258 * k, s, 0.258 * k);
            // the star in three strips, so that it does not cover the paws
            foreach (var (u, v0, v1) in new[] { (0.35, 0.245, 0.4), (0.15, 0.395, 0.605), (0.26, 0.6, 0.755) }) { double g = 0.74; slice(i, u, v0, 1 - u, v1, (u - 0.5) * s * g, (v0 - 0.5) * k * g, (1 - 2 * u) * s * g, (v1 - v0) * k * g); }
            return true;
        }
        /// <summary>The wooden table over the whole screen.</summary>
        public static bool table() { if (!hasPlace("table")) return false; double s = Math.max(W, H); ctx.drawImage(get("b_table"), (W - s) / 2, (H - s) / 2, s, s); return true; }

        /// <summary>The parrot, s = the size of the drawn one it replaces.</summary>
        public static bool parrot(double x, double y, double s, int face)
        {
            string key = "par_" + face; if (!toy(key)) return false; double h = s * 1.025; return prop(key, x, y - 0.59 * s, h / ratio(key), 0, face == LAUGH ? 0.5 : 0.46, 0);
        }
        public static bool parrotHead(double x, double y, double s) => toy("par_0") && part("par_0", 0.15, 0, 0.77, 0.64, x - 0.317 * s, y - 0.59 * s, 0.633 * s, 0.656 * s);
        public static bool parrotFor(double x, double y, double s, double flap, bool headOnly) => headOnly ? parrotHead(x, y, s) : parrot(x, y, s, flap > 0.25 ? LAUGH : Toon.talk > 0.25 ? WIDE : t % 4.1 < 0.14 ? SHUT : CALM);
    }
}
