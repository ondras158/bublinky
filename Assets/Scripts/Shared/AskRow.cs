using System;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Bublinka in the middle at the top with a big speech bubble: a picture of what to look for and the words.</summary>
    public sealed class AskRow
    {
        public double hy, hr, jump, cut; double w; // cut = what a shelf at the side takes from both ends
        public double bottom => hy + hr * 1.15;
        public void layout(double most = 70) { bool land = W > H; hr = Math.min(most, land ? H * 0.105 : Math.min(W * 0.105, H * 0.06)); hy = (land ? 12 : TOP) + hr * 1.15; w = 0; }
        public void update(double dt) => jump = Math.max(0, jump - dt * 2);
        public bool hit(double x, double y) => Math.abs(y - hy) < hr * 1.15 && Math.abs(x - W / 2) < (w + hr * 2.8) / 2;
        /// <summary>What was just said, otherwise the question. d = radius of the picture in parts of Bublinka's radius, paint gets it in pixels.</summary>
        public void draw(string question, bool keep, double d, Action<double> paint)
        {
            string text = keep || now() / 1000 < guide.until ? guide.text : Lang.T(question); d *= hr;
            double fs = Math.round(hr * 0.72), pad = hr * 0.42, gap = hr * 0.5; ctx.font = $"800 {fs}px \"Baloo 2\"";
            double rest = pad * 2.4 + d * 2 + hr * 0.3, tw = Math.max(1, ctx.measureText(text).width), room = W - Math.max(cut, W > H ? 290 : 20) - hr * 2.3 - gap - rest, fit = Math.min(1, room / tw); string second = null;
            if (fit < 0.8)
            {   // a long sentence is written in two lines
                var ws = text.Split(' '); double best = tw; for (int i = 1; i < ws.Length; i++) { string a = string.Join(" ", ws, 0, i), b = string.Join(" ", ws, i, ws.Length - i); double m = Math.max(ctx.measureText(a).width, ctx.measureText(b).width); if (m < best) { best = m; text = a; second = b; } }
                tw = best; fit = Math.min(0.92, room / tw);
            }
            double want = rest + tw * fit; fs *= fit;
            w = w < 1 ? want : w + (want - w) * 0.25;
            double bh = Math.max(hr * 1.75, d * 2 + hr * 0.3), x0 = W / 2 - (hr * 2.3 + gap + w) / 2, mx = x0 + hr * 1.15, bx = x0 + hr * 2.3 + gap, by = hy - bh / 2, pop = 1 + Math.sin(jump * Math.PI * 2) * jump * 0.1;
            guideBody(mx, hy - Math.abs(Math.sin(jump * Math.PI * 2)) * hr * 0.14, hr);
            ctx.save(); ctx.translate(bx, hy); ctx.scale(pop, pop); ctx.translate(-bx, -hy);
            ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, bx, by + 5, w, bh, bh * 0.46); ctx.fill();
            ctx.fillStyle = "#fffdf7"; rrect(ctx, bx, by, w, bh, bh * 0.46); ctx.fill();
            ctx.beginPath(); ctx.moveTo(bx + 5, hy - hr * 0.3); ctx.lineTo(bx - gap * 0.72, hy + 3); ctx.lineTo(bx + 5, hy + hr * 0.3); ctx.fill();
            ctx.save(); ctx.translate(bx + pad + d, hy); paint(d); ctx.restore();
            ctx.font = $"800 {fs}px \"Baloo 2\""; ctx.fillStyle = "#2b2340"; ctx.textAlign = "left"; ctx.textBaseline = "middle"; double tx = bx + pad + d * 2 + hr * 0.3; if (second == null) ctx.fillText(text, tx, hy + fs * 0.06); else { ctx.fillText(text, tx, hy - fs * 0.46); ctx.fillText(second, tx, hy + fs * 0.58); }
            ctx.restore();
        }
    }
}
