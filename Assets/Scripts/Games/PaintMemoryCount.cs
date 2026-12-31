using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Malování: finger painting. A palette picks rainbow or a color, a stamp chip picks what a tap stamps,
    /// and a picture chip lays a coloring-book outline over the paper.</summary>
    public sealed class PaintGame : Game
    {
        Layer layer; Ctx lc; double lastNote; int sel, stampI, pic;
        sealed class Stroke { public double x, y, hue, moved; }
        readonly Dictionary<int, Stroke> strokes = new Dictionary<int, Stroke>();
        static readonly double[] SCALE = { 523.25, 587.33, 659.25, 783.99, 880, 1046.5, 1174.7, 1318.5 };
        sealed class Pal { public string t, c, n; }
        static readonly Pal[] PAL = {
            new Pal { t = "rainbow", n = "Duha" },
            new Pal { t = "c", c = "#ff5a4e", n = "červená" }, new Pal { t = "c", c = "#ffc21a", n = "žlutá" }, new Pal { t = "c", c = "#3cc46e", n = "zelená" },
            new Pal { t = "c", c = "#3d8bff", n = "modrá" }, new Pal { t = "c", c = "#a066ff", n = "fialová" },
            new Pal { t = "stamp" }, new Pal { t = "pic" },
        };
        static readonly string[] STAMPS = { "🐶", "🐱", "🐟", "⭐", "❤️", "🌸", "🚗", "☀️" };
        static readonly string[] PICS = { null, "Sluníčko", "🐰", "Rybička", "🐱", "Kytička", "🐘", "Domeček", "🐵", "🐻", "🐢", "🦁", "🐶", "🐬" };
        static AnimalDef animalPic(string p) => ANIMALS.FirstOrDefault(a => a.e == p);
        static double barTop() => H - 78 - SAFE_B;

        void makeLayer()
        {
            var old = layer;
            layer = new Layer((int)Math.round(W * DPR), (int)Math.round(H * DPR));
            lc = layer.getContext();
            lc.fillStyle = "#fffdf7"; lc.fillRect(0, 0, layer.width, layer.height);
            if (old == null) { for (int k = 0; k < 2200; k++) { lc.fillStyle = k % 2 == 1 ? "rgba(43,35,64,.035)" : "rgba(255,255,255,.8)"; lc.fillRect(Math.random() * layer.width, Math.random() * layer.height, 2, 2); } }
            if (old != null) { lc.drawImage(old, 0, 0, old.width, old.height); Gfx.Flush(); old.Release(); }
            lc.setTransform(DPR, 0, 0, DPR, 0, 0);
            lc.lineCap = "round"; lc.lineJoin = "round";
        }
        static double width() => Math.max(18, Math.min(W, H) * 0.045);
        void sparkle(double y)
        {
            double n = now(); if (n - lastNote < 110) return; lastNote = n;
            int i = (int)Math.max(0, Math.min(7, Math.floor((1 - y / H) * 8)));
            tone(SCALE[i], 0.3, "sine", 0.09); tone(SCALE[i] * 2, 0.15, "sine", 0.03);
        }
        sealed class Chip { public Pal p; public int i; public double x, y, r; }
        static List<Chip> chips()
        {
            int n = PAL.Length; double gap = 8, cs = Math.min(66, (W - 32 - gap * (n - 1)) / n);
            double total = n * cs + (n - 1) * gap, x0 = (W - total) / 2, cy = barTop() + 39;
            return PAL.Select((p, i) => new Chip { p = p, i = i, x = x0 + i * (cs + gap) + cs / 2, y = cy, r = cs / 2 }).ToList();
        }
        void outline()
        {
            if (PICS[pic] == null) return;
            if (animalPic(PICS[pic]) != null)
            {
                // the same animals as in the other games, as a colouring page
                cachedLayer("colouring", PICS[pic], () => { double k = Math.min(W * 0.9, barTop() - TOP - 16); Ctx.lineArt = true; try { critter(PICS[pic], W / 2, (TOP + barTop()) / 2, k); } finally { Ctx.lineArt = false; } });
                return;
            }
            double cx = W / 2, cy = (TOP + barTop()) / 2, S = Math.min(W - 40, barTop() - TOP - 10);
            ctx.save(); ctx.translate(cx, cy);
            ctx.strokeStyle = "#2b2340"; ctx.lineWidth = Math.max(5, S * 0.014); ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.beginPath();
            string name = PICS[pic];
            if (name == "Sluníčko")
            {
                ctx.arc(0, 0, S * 0.24, 0, Math.PI * 2);
                for (int i = 0; i < 10; i++) { double a = i * Math.PI / 5; ctx.moveTo(Math.cos(a) * S * 0.31, Math.sin(a) * S * 0.31); ctx.lineTo(Math.cos(a) * S * 0.45, Math.sin(a) * S * 0.45); }
                ctx.moveTo(S * 0.11, S * 0.05); ctx.arc(0, S * 0.05, S * 0.11, 0, Math.PI);
                ctx.stroke(); ctx.beginPath();
                ctx.arc(-S * 0.08, -S * 0.06, S * 0.022, 0, Math.PI * 2); ctx.moveTo(S * 0.1, -S * 0.06); ctx.arc(S * 0.08, -S * 0.06, S * 0.022, 0, Math.PI * 2);
                ctx.fillStyle = "#2b2340"; ctx.fill();
            }
            else if (name == "Rybička")
            {
                ctx.ellipse(-S * 0.06, 0, S * 0.3, S * 0.19, 0, 0, Math.PI * 2);
                ctx.moveTo(S * 0.22, 0); ctx.lineTo(S * 0.44, -S * 0.17); ctx.lineTo(S * 0.44, S * 0.17); ctx.closePath();
                ctx.moveTo(-S * 0.1, -S * 0.18); ctx.quadraticCurveTo(0, -S * 0.32, S * 0.1, -S * 0.15);
                ctx.moveTo(-S * 0.02, -S * 0.12); ctx.quadraticCurveTo(S * 0.06, 0, -S * 0.02, S * 0.12);
                ctx.stroke(); ctx.beginPath(); ctx.arc(-S * 0.22, -S * 0.04, S * 0.03, 0, Math.PI * 2); ctx.fillStyle = "#2b2340"; ctx.fill();
                ctx.beginPath(); ctx.arc(-S * 0.42, -S * 0.12, S * 0.03, 0, Math.PI * 2); ctx.moveTo(-S * 0.43, -S * 0.24); ctx.arc(-S * 0.46, -S * 0.24, S * 0.025, 0, Math.PI * 2); ctx.stroke();
            }
            else if (name == "Kytička")
            {
                double fy = -S * 0.16;
                for (int i = 0; i < 6; i++) { double a = i * Math.PI / 3, px = Math.cos(a) * S * 0.16, py = fy + Math.sin(a) * S * 0.16; ctx.moveTo(px + S * 0.1, py); ctx.arc(px, py, S * 0.1, 0, Math.PI * 2); }
                ctx.moveTo(S * 0.08, fy); ctx.arc(0, fy, S * 0.08, 0, Math.PI * 2);
                ctx.moveTo(0, fy + S * 0.26); ctx.lineTo(0, S * 0.45);
                ctx.moveTo(0, S * 0.3); ctx.quadraticCurveTo(S * 0.2, S * 0.12, S * 0.26, S * 0.22); ctx.quadraticCurveTo(S * 0.14, S * 0.34, 0, S * 0.3);
                ctx.stroke();
            }
            else if (name == "Domeček")
            {
                ctx.rect(-S * 0.3, -S * 0.05, S * 0.6, S * 0.48);
                ctx.moveTo(-S * 0.38, -S * 0.05); ctx.lineTo(0, -S * 0.4); ctx.lineTo(S * 0.38, -S * 0.05);
                ctx.rect(-S * 0.08, S * 0.18, S * 0.16, S * 0.25);
                ctx.rect(S * 0.12, S * 0.03, S * 0.12, S * 0.11); ctx.rect(-S * 0.24, S * 0.03, S * 0.12, S * 0.11);
                ctx.rect(S * 0.14, -S * 0.32, S * 0.08, S * 0.14);
                ctx.stroke();
            }
            ctx.restore();
        }
        string strokeColor(Stroke s) => PAL[sel].t == "rainbow" ? $"hsl({s.hue:0.##} 90% 58%)" : PAL[sel].c;

        /// <summary>Screenshots: the index of the picture.</summary>
        public override void debug(string arg) { pic = int.Parse(arg) % PICS.Length; lc.fillStyle = "#ffc21a"; lc.fillRect(W * 0.42, H * 0.3, W * 0.16, H * 0.3); }
        public override void enter(bool demo) { if (layer != null) layer.Release(); layer = null; makeLayer(); strokes.Clear(); }
        public override void resize() { if (layer != null) makeLayer(); }
        public override void clear()
        {
            if (layer != null) layer.Release();
            layer = null; makeLayer(); tone(900, 0.35, "sine", 0.15, 200);
            for (int i = 0; i < 20; i++) burst(rand(0, W), rand(0, H), pick(KINDS).color, 1, 200);
        }
        public override void draw()
        {
            ctx.drawImage(layer, 0, 0, W, H);
            outline();
            double bt = barTop();
            // the crayon box
            var cs = chips(); double bx = cs[0].x - cs[0].r - 22, bw = W - bx * 2; flat(W / 2, bt + 74, bw * 0.5, 8, "rgba(90,50,10,.16)"); box(bx, bt, bw, 72, 24, "#ffd98a", 3); box(bx + 9, bt + 9, bw - 18, 54, 16, "#fff3d0", 2);
            foreach (var c in cs)
            {
                bool active = c.i == sel;
                double r = c.r * (active ? 1 : 0.84);
                if (c.p.t == "rainbow") drawCrayon(c.x, c.y - 4, c.r * 0.95, c.r * 2.1, "#ff5a4e", active, new[] { "#ff5a4e", "#ff8a2a", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff" });
                else if (c.p.t == "c") drawCrayon(c.x, c.y - 4, c.r * 0.95, c.r * 2.1, c.p.c, active);
                else
                {
                    ctx.beginPath(); ctx.arc(c.x, c.y, r, 0, Math.PI * 2); ctx.fillStyle = "#ffffff"; ctx.fill(); edge("#ffd98a", 2);
                    if (c.p.t == "stamp") emoji(STAMPS[stampI], c.x, c.y + 1, r * 1.15);
                    else { box(c.x - r * 0.62, c.y - r * 0.52, r * 1.24, r * 1.04, r * 0.14, "#e8a75c", 2); box(c.x - r * 0.47, c.y - r * 0.37, r * 0.94, r * 0.74, r * 0.05, "#bfe6ff", 1.5); flat(c.x + r * 0.22, c.y - r * 0.15, r * 0.12, r * 0.12, "#ffc21a"); poly("#6fc46a", 0, c.x - r * 0.46, c.y + r * 0.36, c.x - r * 0.12, c.y - r * 0.12, c.x + r * 0.12, c.y + r * 0.16, c.x + r * 0.24, c.y + r * 0.03, c.x + r * 0.46, c.y + r * 0.36); }
                }
                if (active && c.p.t != "c" && c.p.t != "rainbow") { ctx.beginPath(); ctx.arc(c.x, c.y, r + 4, 0, Math.PI * 2); ctx.strokeStyle = "#2b2340"; ctx.lineWidth = 3; ctx.stroke(); }
            }
        }
        public override void down(double x, double y, int id)
        {
            if (y > barTop())
            {
                var c = chips().FirstOrDefault(q => Math.abs(x - q.x) < q.r + 4);
                if (c == null) return;
                buzz(10);
                if (c.p.t == "stamp") { stampI = (stampI + 1) % STAMPS.Length; boingSound(); }
                else if (c.p.t == "pic") { pic = (pic + 1) % PICS.Length; tone(660, 0.15, "triangle", 0.15, 990); var an = animalPic(PICS[pic]); if (PICS[pic] != null) say(an != null ? an.n : PICS[pic], true); }
                else { sel = c.i; tone(SCALE[c.i], 0.2, "triangle", 0.15); say(c.p.n, true); }
                return;
            }
            double hue = (strokes.Count * 70 + t * 90) % 360;
            var s = new Stroke { x = x, y = y, hue = hue };
            strokes[id] = s;
            lc.fillStyle = strokeColor(s); lc.beginPath(); lc.arc(x, y, width() / 2, 0, Math.PI * 2); lc.fill();
            sparkle(y);
        }
        public override void move(double x, double y, int id)
        {
            if (!strokes.TryGetValue(id, out var s)) return;
            double d = Math.hypot(x - s.x, y - s.y); if (d < 2) return;
            crayonLine(lc, s.x, s.y, x, y, width(), strokeColor(s));
            s.hue = (s.hue + d * 0.25) % 360; s.x = x; s.y = y; s.moved += d;
            sparkle(y);
            if (Math.random() < 0.15) particles.Add(new Particle { x = x, y = y, vx = rand(-60, 60), vy = rand(-80, -20), life = 0.7, g = 200, size = rand(5, 9), color = strokeColor(s), star = true });
        }
        public override void up(int id)
        {
            strokes.TryGetValue(id, out var s); strokes.Remove(id);
            if (s != null && s.moved < 8)
            {
                double sz = width() * 3.2;
                var st = Emoji.Sticker(Emoji.Key(STAMPS[stampI]));
                if (st != null) { double d = Emoji.StickerSize * (sz / Emoji.Q); lc.drawImage(st, s.x - d / 2, s.y - d / 2, d, d); }
                boingSound(); burst(s.x, s.y, "#ffffff", 6, 150);
            }
        }
    }

    /// <summary>Pexeso: find pairs of animals. 3 pairs, then 6, then 8.</summary>
    public sealed class Memory : Game
    {
        static readonly int[] LEVELS = { 3, 6, 8 };
        sealed class Card { public AnimalDef a; public bool face, matched; public double flip, glow, shake, @in, s, x, y; }
        List<Card> cards = new List<Card>(); List<Card> open = new List<Card>(); bool @lock; int level, done, pairs;

        void layout()
        {
            int n = cards.Count; bool land = W > H; if (n == 0) return;
            int cols = n == 6 ? (land ? 3 : 2) : n == 12 ? (land ? 4 : 3) : 4, rows = n / cols;
            double top = TOP, bottom = H - 16 - SAFE_B, gap = 12;
            double cw = (W - 32 - gap * (cols - 1)) / cols, ch = (bottom - top - gap * (rows - 1)) / rows;
            double s = Math.min(cw, ch, 215);
            double ox = (W - (cols * s + (cols - 1) * gap)) / 2, oy = top + (bottom - top - (rows * s + (rows - 1) * gap)) / 2;
            for (int i = 0; i < n; i++) { var c = cards[i]; c.s = s; c.x = ox + (i % cols) * (s + gap) + s / 2; c.y = oy + (i / cols) * (s + gap) + s / 2; }
        }
        void deal()
        {
            pairs = LEVELS[level];
            var @as = shuffle(ANIMALS).Take(pairs).ToList();
            cards = shuffle(@as.Concat(@as)).Select(a => new Card { a = a }).ToList();
            open = new List<Card>(); @lock = false; done = 0; layout();
        }
        public override void enter(bool demo) { level = 0; deal(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            foreach (var c in cards)
            {
                c.flip += ((c.face ? 1 : 0) - c.flip) * Math.min(1, dt * 9);
                c.glow = Math.max(0, c.glow - dt * 0.8); c.shake = Math.max(0, c.shake - dt * 2.5); c.@in = Math.min(1, c.@in + dt * 2);
            }
        }
        static void flatCard(double s, bool won) { ctx.fillStyle = won ? "#fff0b8" : "#fffdf7"; rrect(ctx, -s * 0.41, -s * 0.41, s * 0.82, s * 0.82, s * 0.09); ctx.fill(); }
        public override void draw()
        {
            cachedLayer("scene", "memory", () => { tabletop("#e9c08b"); double m = Math.min(W, H) * 0.03; if (Painted.nine("y_mat", 0.15, m, TOP - 14, W - m * 2, H - TOP + 14 - m, 46)) return; box(m, TOP - 14, W - m * 2, H - TOP + 14 - m, 30, "#5fd3a0", 3); ctx.setLineDash(new double[] { 12, 10 }); rrect(ctx, m + 10, TOP - 4, W - m * 2 - 20, H - TOP - 6 - m, 24); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(255,255,255,.7)"; ctx.stroke(); ctx.setLineDash(new double[0]); });
            for (int i = 0; i < cards.Count; i++)
            {
                var c = cards[i];
                double g = easeBack(Math.min(1, Math.max(0, c.@in * 1.6 - i * 0.04)));
                double sx = Math.max(0.04, Math.abs(1 - 2 * c.flip)); bool faceUp = c.flip > 0.5;
                double pop = 1 + Math.sin(c.glow * Math.PI) * 0.12;
                ctx.save(); ctx.translate(c.x + Math.sin(t * 35) * c.shake * 6, c.y); ctx.scale(sx * g * pop, g * pop);
                double s = c.s, r = s * 0.16;
                ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, -s / 2, -s / 2 + 5, s, s, r); ctx.fill();
                if (faceUp)
                {
                    if (!Painted.plate("#ffffff", -s / 2, -s / 2, s, s, s * 0.2)) { ctx.fillStyle = c.matched ? "#fff4c9" : "#fffdf7"; rrect(ctx, -s / 2, -s / 2, s, s, r); ctx.fill(); } else flatCard(s, c.matched); rrect(ctx, -s / 2, -s / 2, s, s, r);
                    if (c.matched) { ctx.lineWidth = 4; ctx.strokeStyle = "#ffc21a"; ctx.stroke(); }
                    flat(0, s * 0.36, s * 0.3, s * 0.05, "rgba(60,40,90,.1)"); critter(c.a.e, 0, -Math.abs(Math.sin(c.glow * 9)) * s * 0.06, s * 0.76, c.matched ? c.glow > 0 ? 1 : 0.35 : 0);
                }
                else if (!Painted.cardBack(s))
                {
                    var bg = ctx.createLinearGradient(-s / 2, -s / 2, s / 2, s / 2); bg.addColorStop(0, "#9a86ff"); bg.addColorStop(1, "#6d5be8"); ctx.fillStyle = bg; rrect(ctx, -s / 2, -s / 2, s, s, r); ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#ffffff"; ctx.stroke();
                    rrect(ctx, -s * 0.42, -s * 0.42, s * 0.84, s * 0.84, r * 0.7); ctx.lineWidth = 2; ctx.strokeStyle = "rgba(255,255,255,.4)"; ctx.stroke();
                    foreach (var (u, v) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) }) { double px = u * s * 0.29, py = v * s * 0.29; flat(px, py + s * 0.02, s * 0.045, s * 0.037, "rgba(255,255,255,.35)"); for (int k = -1; k <= 1; k++) flat(px + k * s * 0.04, py - s * 0.035 + Math.abs(k) * s * 0.012, s * 0.017, s * 0.021, "rgba(255,255,255,.35)"); }
                    starPath(0, s * 0.015, s * 0.2); ctx.fillStyle = "rgba(60,40,140,.35)"; ctx.fill(); starPath(0, 0, s * 0.2); ctx.fillStyle = "#ffd64d"; ctx.fill(); edge("#ffd64d", 2.5, -0.25); foreach (var sd in new[] { -1, 1 }) flat(sd * s * 0.045, -s * 0.005, s * 0.013, s * 0.019, INK); ctx.beginPath(); ctx.arc(0, s * 0.02, s * 0.035, 0.15 * Math.PI, 0.85 * Math.PI); ctx.lineWidth = s * 0.012; ctx.strokeStyle = INK; ctx.stroke();
                }
                ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            if (@lock) return;
            var c = cards.FirstOrDefault(q => Math.abs(x - q.x) < q.s / 2 && Math.abs(y - q.y) < q.s / 2);
            if (c == null || c.face || c.matched) return;
            c.face = true; tone(700, 0.08, "triangle", 0.12, 900); buzz(8);
            open.Add(c);
            if (open.Count < 2) return;
            @lock = true;
            var a = open[0]; var b = open[1];
            if (a.a == b.a)
            {
                setTimeout(() =>
                {
                    a.matched = b.matched = true; a.glow = b.glow = 1; open = new List<Card>(); @lock = false; done++;
                    animalSay(a.a); burst(a.x, a.y, "#ffc21a", 14, 220); burst(b.x, b.y, "#ffc21a", 14, 220);
                    if (done == pairs)
                    {
                        setTimeout(() =>
                        {
                            fanfare(); confetti(5); reward(); say("Výborně! Všechny dvojice jsou nalezené.", true);
                            level = System.Math.Min(level + 1, LEVELS.Length - 1);
                            setTimeout(() => { if (current == this) deal(); }, 3200);
                        }, 900);
                    }
                }, 450);
            }
            else setTimeout(() => { a.face = b.face = false; a.shake = b.shake = 1; open = new List<Card>(); @lock = false; tone(300, 0.15, "sine", 0.08, 250); }, 1100);
        }
    }
}
