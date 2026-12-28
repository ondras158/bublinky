using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>The thin darker edge that every shape gets: it belongs to the colour inside, only deeper and a little violet.</summary>
    public static partial class Scenes
    {
        static readonly Dictionary<(string, double), string> inks = new Dictionary<(string, double), string>();
        public static string ink(string c, double k = 0.46)
        {
            if (inks.TryGetValue((c, k), out var q)) return q; if (inks.Count > 3000) inks.Clear();
            var m = Css.Parse(c); bool pale = m.r > 0.93f && m.g > 0.9f && m.b > 0.86f; return inks[(c, k)] = mix(c, "#4a1f58", pale ? k * 0.78 : k);
        }
        /// <summary>Do shapes get their edge now? Not in line drawings, not while a silhouette is made, not where Cook draws its own edges.</summary>
        public static bool inked = true;
        static bool wantsInk(string c, double small) => inked && small >= 7 && !(inGame && current is Cook) && !Ctx.lineArt && !CookArt.solid && !c.StartsWith("rgba");
        static void inkNow(string c, double small, double max = 2.6) { ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.lineWidth = Math.max(1, Math.min(max, small * 0.05)); ctx.strokeStyle = ink(c); ctx.stroke(); }
        /// <summary>A group of round puffs drawn as one thing: an edge around all of them, shade below, light above. Crowns, bushes, clouds, steam.</summary>
        public static void puffs(double lw, string c, string light, string dark, string rim, double x, double y, double s, params (double u, double v, double r)[] q)
        {
            void all(double dx, double dy, double grow, double k) { ctx.beginPath(); foreach (var (u, v, r) in q) { ctx.moveTo(x + u * s + dx + r * s * k + grow, y + v * s + dy); ctx.arc(x + u * s + dx, y + v * s + dy, r * s * k + grow, 0, TAU); } }
            all(0, 0, lw, 1); ctx.fillStyle = rim; ctx.fill(); all(0, 0, 0, 1); ctx.fillStyle = dark; ctx.fill(); all(-s * 0.035, -s * 0.07, 0, 0.95); ctx.fillStyle = c; ctx.fill();
            // a light sickle on the upper left of every puff
            foreach (var (u, v, r) in q) { double a = r * s; if (a < 5) continue; ctx.beginPath(); ctx.arc(x + u * s - s * 0.035, y + v * s - s * 0.07, a * 0.7, 3.3, 4.75); ctx.lineWidth = a * 0.2; ctx.lineCap = "round"; ctx.strokeStyle = light; ctx.stroke(); }
        }
    }
}
