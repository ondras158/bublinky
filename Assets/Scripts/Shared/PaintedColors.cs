using System;
using System.Collections.Generic;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Painted pictures in another colour: the main colour of a picture is found by its hue and exchanged, light, shade and all the other colours stay.</summary>
    public static partial class Painted
    {
        /// <summary>The hue of the part that changes, how far around it still belongs to it, and how far down in the picture (0…1).</summary>
        static readonly Dictionary<string, (double hue, double span, double low)> DYE = new Dictionary<string, (double, double, double)>
        {
            ["bub_arm"] = (4, 30, 1), ["bub_foot"] = (4, 30, 1), ["m_pot0"] = (2, 24, 0.6), ["x_balloon"] = (2, 24, 0.72), ["v_race"] = (2, 22, 1), ["wha_0"] = (211, 32, 1), ["oct_0"] = (322, 22, 1), ["din_0"] = (172, 24, 1), ["w_shirt"] = (212, 30, 1), ["x_tractor"] = (118, 40, 1),
            ["p_gift"] = (274, 26, 1), ["x_rocket"] = (4, 22, 1), ["h_cap"] = (43, 18, 1), ["h_bow"] = (336, 26, 1), ["x_candy"] = (334, 28, 1), ["l_lolly"] = (334, 30, 1), ["x_yoyo"] = (2, 22, 1), ["dol_0"] = (211, 32, 1)
        };
        /// <summary>Which twelfths of a dyed picture hold something, row by row.</summary>
        public const int GRID = 12;
        static readonly Dictionary<string, bool[]> filled = new Dictionary<string, bool[]>();
        public static bool[] cells(string key) => filled.TryGetValue(key, out var f) ? f : null;
        public static bool canDye(string key) => !Ctx.lineArt && (key.StartsWith("c_") || DYE.ContainsKey(key)) && get(key) != null;

        static byte ch(string c, int i) => Convert.ToByte(c.Substring(1 + i * 2, 2), 16);
        /// <summary>The picture with its main colour changed to c; dark = the same colour in the shade.</summary>
        public static Img dyed(string key, string c, string dark)
        {
            string id = key + "#" + c; if (all.TryGetValue(id, out var known)) return known;
            Gfx.Flush(); Texture2D t = null; if (Packs.Pending("Painted/" + key)) return null; var b = Packs.Load<TextAsset>("Painted/" + key);
            if (b)
            {
                int w, h; var px = pixels(b.bytes, out w, out h); Resources.UnloadAsset(b);
                if (px != null) { dye(key, px, w, h, c, dark); t = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixels32(px); t.Apply(true, true); }
            }
            return all[id] = t ? new Img(t) : null;
        }
        static void dye(string key, Color32[] px, int w, int h, string c, string dark)
        {
            bool toy = key.StartsWith("c_"); var d = toy ? (hue: 2.0, span: 360.0, low: 1.0) : DYE[key]; double r1 = ch(c, 0), g1 = ch(c, 1), b1 = ch(c, 2), r0 = ch(dark, 0), g0 = ch(dark, 1), b0 = ch(dark, 2);
            if (!filled.ContainsKey(key))
            {
                var f = new bool[GRID * GRID]; for (int y = 0; y < GRID; y++) for (int x = 0; x < GRID; x++) { int n = 0; for (int q = 1; q < 4; q++) for (int p = 1; p < 4; p++) if (px[(h - 1 - (int)((y + q / 4.0) / GRID * h)) * w + (int)((x + p / 4.0) / GRID * w)].a > 128) n++; f[y * GRID + x] = n >= 5; }
                filled[key] = f;
            }
            bool inside(Color32 p, int i)
            {
                if (p.a == 0) return false; if (toy) return true; if (1 - (double)(i / w) / h > d.low) return false; int mx = Math.max(p.r, Math.max(p.g, p.b)), mn = Math.min(p.r, Math.min(p.g, p.b)), k = mx - mn; if (k < 14) return false;
                double u = mx == p.r ? (p.g - p.b) / (double)k : mx == p.g ? 2 + (p.b - p.r) / (double)k : 4 + (p.r - p.g) / (double)k; u = Math.abs((u * 60 - d.hue + 900) % 360 - 180); return u < d.span;
            }
            // the full colour of the original: the strong, but not the very strongest pixels
            double bx = 235, bn = 41;
            if (!toy)
            {
                var hist = new int[256]; int all = 0; for (int i = 0; i < px.Length; i += 3) if (inside(px[i], i)) { var p = px[i]; hist[Math.max(p.r, Math.max(p.g, p.b)) - Math.min(p.r, Math.min(p.g, p.b))]++; all++; }
                int sum = 0, lo = 255, hi = 255; for (int i = 255; i >= 0; i--) { sum += hist[i]; if (sum < all * 0.12) hi = i; if (sum < all * 0.5) lo = i; }
                double a = 0, n = 0, m = 0; for (int i = 0; i < px.Length; i += 3) if (inside(px[i], i)) { var p = px[i]; int mx = Math.max(p.r, Math.max(p.g, p.b)), mn = Math.min(p.r, Math.min(p.g, p.b)); if (mx - mn < lo || mx - mn > hi) continue; a += mx; m += mn; n++; }
                if (n > 0) { bx = a / n; bn = m / n; }
            }
            double span = Math.max(20, bx - bn);
            for (int i = 0; i < px.Length; i++)
            {
                var p = px[i]; if (!inside(p, i)) continue; int mx = Math.max(p.r, Math.max(p.g, p.b)), mn = Math.min(p.r, Math.min(p.g, p.b));
                // pixel = colour * a + white * v
                double a = (mx - mn) / span, v = Math.max(0, Math.min(0.96, (mn - a * bn) / 255)), k = a * bx / 235 / (1 - v), r, g, b; if (k > 1.12) k = 1.12;
                if (k >= 1) { r = r1 * k; g = g1 * k; b = b1 * k; }
                else if (k > 0.66) { double q = (k - 0.66) / 0.34; r = r0 + (r1 - r0) * q; g = g0 + (g1 - g0) * q; b = b0 + (b1 - b0) * q; }
                else { double q = 0.25 + 0.75 * k / 0.66; r = r0 * q; g = g0 * q; b = b0 * q; }
                px[i] = new Color32((byte)Math.min(255, r * (1 - v) + 255 * v), (byte)Math.min(255, g * (1 - v) + 255 * v), (byte)Math.min(255, b * (1 - v) + 255 * v), p.a);
            }
        }
        /// <summary>A dyed picture fitted into a square around (x, y).</summary>
        public static bool dyedFit(string key, Kind c, double x, double y, double size, double rot = 0)
        {
            if (!canDye(key)) return false; var i = dyed(key, c.color, c.dark); if (i == null) return false; double z = size / Math.max(i.width, i.height); ctx.save(); ctx.translate(x, y); if (rot != 0) ctx.rotate(rot); ctx.drawImage(i, -i.width * z / 2, -i.height * z / 2, i.width * z, i.height * z); ctx.restore(); return true;
        }
    }
}
