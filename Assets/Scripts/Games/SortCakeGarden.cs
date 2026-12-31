using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Uklízení / Třídění: drag things into the right box. By color for the little ones, by kind for 3–5.</summary>
    public sealed class Sort : Game
    {
        const double TAU = Math.PI * 2;
        readonly string mode;
        public Sort(string mode) { this.mode = mode; }
        static readonly Kind[] COLOR_BOXES = KINDS.Where(k => new[] { "červená", "modrá", "žlutá", "zelená" }.Contains(k.name)).GroupBy(k => k.name).Select(g => g.First()).ToArray();
        sealed class Cat { public string n, c; public string[] show; public (string e, string n)[] items; }
        static readonly Cat[] CATS = {
            new Cat { show = new[] { "🍎", "🍌" }, n = "jídlo", c = "#ff8a2a", items = new[] { ("🍎", "Jablko"), ("🍌", "Banán"), ("🥕", "Mrkev"), ("🍓", "Jahoda"), ("🧀", "Sýr"), ("🍞", "Chleba"), ("🥦", "Brokolice"), ("🍐", "Hruška") } },
            new Cat { show = new[] { "🐶", "🐱" }, n = "zvířátka", c = "#3cc46e", items = new[] { ("🐶", "Pejsek"), ("🐱", "Kočička"), ("🐰", "Králíček"), ("🐸", "Žabka"), ("🐻", "Medvěd"), ("🐵", "Opička") } },
            new Cat { show = new[] { "🚗", "🚌" }, n = "doprava", c = "#3d8bff", items = new[] { ("🚗", "Auto"), ("🚌", "Autobus"), ("🚜", "Traktor"), ("🚀", "Raketa"), ("🚲", "Kolo"), ("✈️", "Letadlo") } },
            new Cat { show = new[] { "⚽", "blocks" }, n = "hračky", c = "#a066ff", items = new[] { ("⚽", "Míč"), ("🪁", "Drak"), ("🎈", "Balónek"), ("blocks", "Kostky"), ("rings", "Pyramida"), ("bucket", "Kyblík") } },
            new Cat { show = new[] { "w_shirt", "h_cap" }, n = "oblečení", c = "#ff6fa8", items = new[] { ("w_shirt", "Tričko"), ("h_cap", "Čepice"), ("w_shoes", "Boty"), ("w_scarf", "Šála"), ("w_shorts", "Kraťasy"), ("h_bow", "Mašle") } },
            new Cat { show = new[] { "🐟", "🐙" }, n = "moře", c = "#27bfb4", items = new[] { ("🐟", "Rybička"), ("🐙", "Chobotnice"), ("🐳", "Velryba"), ("🐬", "Delfín"), ("🦀", "Krab") } },
        };
        static readonly int[][] LEVELS = { new[] { 2, 4 }, new[] { 2, 6 }, new[] { 3, 6 }, new[] { 4, 8 } };
        sealed class Box { public object key; public string c, n; public string[] show; public double j, shake, open, x, y, w, h; }
        sealed class It { public Box box; public Kind k; public string shape, n, e, state; public int slot; public double ak, @in, j, seed, s, hx, hy, x, y, bs; }
        sealed class Drag { public It it; public int id; public double dx, dy; }
        int level, rounds; double ride = 9, wiggle, doneT = -1, gone; List<Box> boxes = new List<Box>(); List<It> items = new List<It>(); Drag drag; bool @lock; It hint; double hintT, idle, px, py, pw, ph;

        // big boxes close together, the things in one tidy group right above them
        void layout()
        {
            int n = boxes.Count; if (n == 0) return;
            int br = W < H && n > 3 ? 2 : 1, bc = (n + br - 1) / br; double peek = 0.42;
            double bh = Math.min(H * (br == 2 ? 0.15 : W > H ? 0.37 : 0.24), 300), bw = Math.min((W - 24) / bc - 14, bh * 1.3); bh = Math.min(bh, bw * 1.15);
            double pitch = Math.min((W - 24) / bc, bw * 1.22 + 14), step = bh * (1 + peek) + 8, bottom = H - SAFE_B - 14;
            for (int i = 0; i < n; i++) { var b = boxes[i]; b.w = bw; b.h = bh; b.x = W / 2 + (i % bc - (bc - 1) / 2.0) * pitch - bw / 2; b.y = bottom - bh - (br - 1 - i / bc) * step; }
            bool wide = W > H * 1.5; double gs = Math.max(22, Math.min(38, Math.min(W, H) * 0.046)), top = TOP + (wide ? 6 : gs * 3.1 + 12), h = Math.max(60, boxes[0].y - bh * peek - 8 - top), left = wide ? Math.min(W * 0.37, 28 + gs * 13.2) : 14, w = W - left - 24; int k = Math.max(1, items.Count), cols = 1; double cell = 0;
            for (int c = 1; c <= k; c++) { double q = Math.min(w / c, h / ((k + c - 1) / c)); if (q > cell + 0.5 || (q > cell - 0.5 && k % c == 0)) { cell = q; cols = c; } }
            int rows = (k + cols - 1) / cols; double cw = Math.min(w / cols, cell * 1.25), ch = Math.min(h / rows, cell * 1.12), s = cell * 0.78;
            pw = cw * cols; ph = ch * rows; px = Math.max(left + 10, W / 2 - pw / 2); // the helper with its speech bubble sits at the left
            py = top + (h - ph) / 2;
            foreach (var it in items) { it.s = s; it.hx = px + (it.slot % cols + 0.5) * cw; it.hy = py + (it.slot / cols + 0.5) * ch; if (it.state == "idle") { it.x = it.hx; it.y = it.hy; } }
            settle();
        }
        // tidied things stay visible: they peek out of their box side by side
        void settle()
        {
            foreach (var b in boxes)
            {
                var mine = items.Where(q => q.box == b).ToList(); var got = mine.Where(q => q.state == "in").ToList(); double size = Math.min(b.h * 0.62, b.w * 0.86 / Math.max(2, mine.Count) * 1.25);
                for (int i = 0; i < got.Count; i++) { var it = got[i]; it.bs = size; it.hx = b.x + b.w * (0.5 + (i - (got.Count - 1) / 2.0) * 0.86 / Math.max(2, mine.Count)); it.hy = b.y - size * (it.e != null && VEHICLE_BY_EMOJI.ContainsKey(it.e) ? 0.3 : 0.12); }
            }
        }
        void round()
        {
            int nb = LEVELS[level][0], ni = LEVELS[level][1];
            if (mode == "color")
            {
                boxes = shuffle(COLOR_BOXES).Take(nb).Select(k => new Box { key = k, c = k.color, n = k.name }).ToList();
                items = Enumerable.Range(0, ni).Select(i => { var b = boxes[i % nb]; var k = (Kind)b.key; return new It { box = b, k = k, shape = pick(SHAPES), n = k.name }; }).ToList();
            }
            else
            {
                var cats = shuffle(CATS).ToList(); if (cats.IndexOf(CATS[1]) < cats.IndexOf(CATS[5])) cats.Remove(CATS[5]); else cats.Remove(CATS[1]); cats = cats.Take(nb).ToList(); // "animals" and "the sea" never stand side by side
                boxes = cats.Select(c => new Box { key = c, c = c.c, show = c.show, n = c.n }).ToList();
                var bags = boxes.Select(b => shuffle(((Cat)b.key).items).ToList()).ToList(); // no two same things in one round
                items = Enumerable.Range(0, ni).Select(i => { var b = boxes[i % nb]; var (e, n) = bags[i % nb][i / nb]; return new It { box = b, e = e, n = n }; }).ToList();
            }
            var slots = shuffle(Enumerable.Range(0, items.Count)).ToList();
            for (int i = 0; i < items.Count; i++) { var it = items[i]; it.slot = slots[i]; it.state = "idle"; it.ak = 0; it.@in = 0; it.j = 0; it.seed = rand(0, 6); }
            drag = null; @lock = false; hint = null; idle = 0; ride = 0; doneT = -1; gone = 0; rounds++; layout(); foreach (var it in items) it.@in = -1.1;
            setTimeout(() => { if (current == this) say(mode == "color" ? "Ukliď hračky do krabic podle barvy." : "Roztřiď věci do správných krabic.", true); }, 500);
        }
        Box boxAt(double x, double y) => boxes.Where(b => x > b.x - 26 && x < b.x + b.w + 26 && y > b.y - b.h * 0.65 && y < b.y + b.h + 30).OrderBy(b => Math.hypot(x - b.x - b.w / 2, y - b.y - b.h * 0.4)).FirstOrDefault();
        void showHint(It it) { hint = it; hintT = 0; idle = 0; }
        static void thing(string e, double x, double y, double s) { if (e.IndexOf('_') > 0) { Painted.fit(e, x, y, s); return; } if (toy(e, x, y, s)) return; if (ART_BY_EMOJI.ContainsKey(e)) critter(e, x, y, s * 1.05); else itemArt(e, x, y, s); }
        void drawItem(It it, double x, double y, double sc, double size)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(sc, sc);
            if (mode == "color") ColorArt.buddy(it.k, it.shape, size * 0.375, it.seed, it.state == "in" || it.state == "drag" ? 1 : 0, it.state == "in" ? 0.7 : it.j > 0 || it.state == "drag" ? 1 : 0); else thing(it.e, 0, 0, size);
            ctx.restore();
        }

        /// <summary>Glossy toys, to go with the food pictures.</summary>
        static bool toy(string e, double x, double y, double s)
        {
            if (Painted.thing(e, x, y, s)) return true; if (e != "⚽" && e != "🪁" && e != "🎈" && e != "blocks" && e != "rings" && e != "bucket") return false;
            ctx.save(); ctx.translate(x, y); ctx.scale(s / 100, s / 100);
            switch (e)
            {
                case "⚽": // a beach ball in four colours
                    ctx.save(); ctx.beginPath(); ctx.arc(0, 0, 42, 0, TAU); ctx.clip(); ctx.rotate(-0.35);
                    string[] c4 = { "#ff5a4e", "#ffffff", "#3d8bff", "#ffffff", "#ffc21a", "#ffffff" };
                    for (int i = 0; i < 6; i++) { double a0 = i * TAU / 6, a1 = (i + 1) * TAU / 6 + 0.01; ctx.beginPath(); ctx.moveTo(-9, -12); ctx.quadraticCurveTo(Math.cos(a0 + 0.35) * 26 - 5, Math.sin(a0 + 0.35) * 26 - 6, Math.cos(a0) * 60, Math.sin(a0) * 60); ctx.lineTo(Math.cos((a0 + a1) / 2) * 90, Math.sin((a0 + a1) / 2) * 90); ctx.lineTo(Math.cos(a1) * 60, Math.sin(a1) * 60); ctx.quadraticCurveTo(Math.cos(a1 + 0.35) * 26 - 5, Math.sin(a1 + 0.35) * 26 - 6, -9, -12); ctx.closePath(); ctx.fillStyle = c4[i]; ctx.fill(); }
                    ctx.restore(); ball(0, 0, 42.5, 42.5, "rgba(255,255,255,.5)", "rgba(255,255,255,0)", "rgba(40,20,90,.42)"); flat(-9, -14, 6, 5, "#ffffff", -0.35); flat(-17, -23, 9, 5, "rgba(255,255,255,.75)", -0.6);
                    break;
                case "🪁":
                    ctx.translate(0, -8); ctx.rotate(0.3);
                    ctx.beginPath(); ctx.moveTo(0, 38); ctx.quadraticCurveTo(-12, 46, -2, 54); ctx.quadraticCurveTo(6, 60, -4, 66); ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.strokeStyle = "#8a6bd6"; ctx.stroke();
                    foreach (var (bx, by, bc) in new[] { (-6.0, 46.0, "#ff6fa8"), (1.0, 57.0, "#ffc21a") }) { poly(bc, 0, bx, by, bx - 9, by - 5, bx - 9, by + 5); poly(shade(bc, -0.12), 0, bx, by, bx + 9, by - 5, bx + 9, by + 5); ball(bx, by, 3, 3, "#ffffff", bc, shade(bc, -0.2)); }
                    foreach (var (q, a, bb) in new[] { (new double[] { 0, -44, -30, -8, 0, -8 }, "#6fe08d", "#2fae5c"), (new double[] { 0, -44, 30, -8, 0, -8 }, "#ff8a78", "#ee3f3a"), (new double[] { 0, 38, -30, -8, 0, -8 }, "#6cb2ff", "#2c6fe6"), (new double[] { 0, 38, 30, -8, 0, -8 }, "#ffe06a", "#f5a50c") })
                    { var g = ctx.createLinearGradient(-20, -44, 22, 38); g.addColorStop(0, a); g.addColorStop(1, bb); ctx.beginPath(); ctx.moveTo(q[0], q[1]); ctx.lineTo(q[2], q[3]); ctx.lineTo(q[4], q[5]); ctx.closePath(); ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = 3; ctx.lineJoin = "round"; ctx.strokeStyle = g; ctx.stroke(); }
                    line("rgba(255,255,255,.75)", 2.4, 0, -42, 0, 36); line("rgba(255,255,255,.75)", 2.4, -28, -8, 28, -8);
                    break;
                case "🎈":
                    ctx.beginPath(); ctx.moveTo(0, 28); ctx.quadraticCurveTo(-9, 36, 0, 42); ctx.quadraticCurveTo(7, 46, 1, 50); ctx.lineWidth = 2.6; ctx.lineCap = "round"; ctx.strokeStyle = "#b98aa0"; ctx.stroke();
                    poly("#d92f3c", 0, 0, 22, -7, 32, 7, 32); ball(0, -10, 31, 37, "#ffb3a6", "#ff4f52", "#c2203f"); flat(-13, -25, 6, 10, "rgba(255,255,255,.8)", 0.5); flat(-19, -9, 2.6, 4, "rgba(255,255,255,.55)", 0.2);
                    break;
                case "blocks":
                    foreach (var (bx, by, bc) in new[] { (-21.0, 20.0, "#ff5a4e"), (21.0, 20.0, "#3d8bff"), (0.0, -21.0, "#ffc21a") })
                    {
                        var g = ctx.createLinearGradient(bx - 19, by - 19, bx + 19, by + 19); g.addColorStop(0, shade(bc, 0.35)); g.addColorStop(0.45, bc); g.addColorStop(1, shade(bc, -0.2)); rrect(ctx, bx - 20, by - 20, 40, 40, 8); ctx.fillStyle = g; ctx.fill();
                        rrect(ctx, bx - 13, by - 13, 26, 26, 5); ctx.fillStyle = "rgba(255,255,255,.28)"; ctx.fill(); flat(bx - 12, by - 16, 5, 1.8, "rgba(255,255,255,.75)");
                    }
                    flat(-21, 20, 8, 8, "#ffffff"); poly("#ffffff", 0, 21, 11, 12, 27, 30, 27); rrect(ctx, -7, -28, 14, 14, 3); ctx.fillStyle = "#ffffff"; ctx.fill();
                    break;
                case "rings":
                    rrect(ctx, -5, -44, 10, 60, 5); ctx.fillStyle = "#e6a35a"; ctx.fill();
                    foreach (var (ry, rw, rc) in new[] { (34.0, 40.0, "#3d8bff"), (18.0, 33.0, "#3cc46e"), (3.0, 26.0, "#ffc21a"), (-11.0, 19.0, "#ff8a2a") })
                    { var g = ctx.createLinearGradient(-rw, ry - 8, rw * 0.5, ry + 10); g.addColorStop(0, shade(rc, 0.4)); g.addColorStop(0.5, rc); g.addColorStop(1, shade(rc, -0.2)); rrect(ctx, -rw, ry - 8.5, rw * 2, 17, 8.5); ctx.fillStyle = g; ctx.fill(); rrect(ctx, -rw + 7, ry - 5.5, rw * 0.6, 3.4, 1.7); ctx.fillStyle = "rgba(255,255,255,.65)"; ctx.fill(); }
                    ball(0, -31, 13, 13, "#ffb3a6", "#ff4f52", "#c2203f");
                    break;
                case "bucket":
                    ctx.save(); ctx.translate(17, -20); ctx.rotate(0.45); rrect(ctx, -3.5, -30, 7, 42, 3.5); ctx.fillStyle = "#3cc46e"; ctx.fill(); rrect(ctx, -11, -36, 22, 8, 4); ctx.fillStyle = "#2fae5c"; ctx.fill(); ctx.restore();
                    flat(0, -13, 34, 9, "#c98a10"); flat(-3, -14, 25, 8, "#ffe3a0"); flat(-10, -17, 12, 6, "#fff0c4");
                    { var g = ctx.createLinearGradient(-34, 0, 34, 0); g.addColorStop(0, "#ff9d8c"); g.addColorStop(0.35, "#ff5a4e"); g.addColorStop(1, "#cf2f3d"); ctx.beginPath(); ctx.moveTo(-35, -13); ctx.quadraticCurveTo(0, 2, 35, -13); ctx.lineTo(26, 38); ctx.quadraticCurveTo(0, 48, -26, 38); ctx.closePath(); ctx.fillStyle = g; ctx.fill(); }
                    ctx.beginPath(); ctx.moveTo(-35, -13); ctx.quadraticCurveTo(0, 2, 35, -13); ctx.lineWidth = 5; ctx.lineCap = "round"; ctx.strokeStyle = "#ffb0a2"; ctx.stroke(); star(0, 20, 11, "#ffe06a"); flat(-23, 8, 2.8, 10, "rgba(255,255,255,.55)", -0.15);
                    break;
            }
            ctx.restore(); return true;
        }
        static void star(double x, double y, double r, string c) { ctx.beginPath(); for (int i = 0; i < 10; i++) { double a = -Math.PI / 2 + i * Math.PI / 5, q = i % 2 == 0 ? r : r * 0.5; if (i == 0) ctx.moveTo(x + Math.cos(a) * q, y + Math.sin(a) * q); else ctx.lineTo(x + Math.cos(a) * q, y + Math.sin(a) * q); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }

        public override void debug(string arg) { level = int.Parse(arg.Substring(0, 1)); round(); foreach (var q in items) q.@in = 1; ride = 9; if (arg.EndsWith("t")) { foreach (var q in items) { q.state = "in"; q.ak = 1; } settle(); foreach (var q in items) { q.x = q.hx; q.y = q.hy; } @lock = true; doneT = 1.35; return; } if (arg.Length > 1) { items[0].state = "in"; items[0].ak = 1; settle(); items[0].x = items[0].hx; items[0].y = items[0].hy; showHint(items[1]); } }
        public override void enter(bool demo) { level = 0; round(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            ride += dt; if (doneT >= 0) doneT += dt; gone = Math.max(0, Math.min(1.4, (doneT - 2.4) / 1.3)); if (!@lock && (wiggle -= dt) < 0) { wiggle = rand(0.9, 1.8); var w = items.Where(i => i.state == "idle").ToList(); if (w.Count > 0) pick(w).j = 1; }
            if (!@lock && drag == null && hint == null) { idle += dt; if (idle > 6) { var q = items.FirstOrDefault(i => i.state == "idle"); if (q != null) showHint(q); } } // nobody moves: show where one thing goes
            if (hint != null) { hintT += dt; if (hintT > 3.4 || hint.state == "in") { hint = null; idle = 0; } }
            foreach (var b in boxes) { b.j = Math.max(0, b.j - dt * 1.6); b.shake = Math.max(0, b.shake - dt * 2.5); b.open += ((drag != null && boxAt(drag.it.x, drag.it.y) == b ? 1 : 0) - b.open) * Math.min(1, dt * 10); }
            foreach (var it in items)
            {
                it.@in = Math.min(1, it.@in + dt * 2); it.j = Math.max(0, it.j - dt * 2);
                if (it.state == "back") { it.ak = Math.min(1, it.ak + dt * 3); it.x += (it.hx - it.x) * Math.min(1, dt * 10); it.y += (it.hy - it.y) * Math.min(1, dt * 10); if (it.ak >= 1) { it.state = "idle"; it.x = it.hx; it.y = it.hy; } }
                if (it.state == "in") { it.ak = Math.min(1, it.ak + dt * 3); it.x += (it.hx - it.x) * Math.min(1, dt * 12); it.y += (it.hy - it.y) * Math.min(1, dt * 12); }
            }
        }
        static readonly (string id, double line)[] ROOMS = { ("room", 0.566), ("garden", 0.3), ("room", 0.566), ("beach", 0.45), ("room", 0.566), ("town", 0.42) };
        // a calm room: nothing behind the things but a light board
        void room(double fl)
        {
            var pl = ROOMS[(rounds + (mode == "color" ? 0 : 2)) % ROOMS.Length]; if (pl.id == "room" || !Painted.place(pl.id, pl.line, H * (W > H ? 0.42 : 0.3))) CookArt.nursery(fl, mode == "color" ? "#ffd9e6" : "#cfeeea", false, mode == "color" ? "#8fd0ff" : "#ffc25a");
            double m = 12; rrect(ctx, px - m, py - m + 5, pw + 2 * m, ph + 2 * m, 30); ctx.fillStyle = "rgba(60,60,110,.08)"; ctx.fill(); rrect(ctx, px - m, py - m, pw + 2 * m, ph + 2 * m, 30); ctx.fillStyle = "rgba(255,253,248,.92)"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#c9aecf"; ctx.stroke();
        }
        void sign(Box b)
        {
            double fs = Math.min(b.h * 0.19, b.w * 0.158); string name = Lang.T(b.n).ToUpper();
            if (b.show != null)
            {
                double m = b.w * 0.06, top = b.h * 0.09, ph2 = b.h * 0.62, z = Math.min(ph2 * 0.86, (b.w - 2 * m) * 0.5); rrect(ctx, m, top, b.w - 2 * m, ph2, 14); ctx.fillStyle = "#fffdf7"; ctx.fill();
                var pic = artPic("sort|" + b.n, b.w - 2 * m, ph2, () => { for (int i = 0; i < 2; i++) thing(b.show[i], (b.w - 2 * m) * (0.27 + 0.46 * i), ph2 * 0.5, VEHICLE_BY_EMOJI.ContainsKey(b.show[i]) ? z * 0.86 : z); }); ctx.drawImage(pic, m, top, b.w - 2 * m, ph2);
            }
            else
            {
                double ey = b.h * 0.3, r = b.h * 0.1;
                foreach (var ex in new[] { -1, 1 }) { flat(b.w / 2 + ex * r * 1.7, ey, r, r, "#ffffff"); flat(b.w / 2 + ex * r * 1.7, ey + r * 0.15, r * 0.58, r * 0.58, "#2b2340"); flat(b.w / 2 + ex * r * 1.7 - r * 0.2, ey - r * 0.15, r * 0.2, r * 0.2, "#ffffff"); flat(b.w / 2 + ex * r * 3.1, ey + r * 1.3, r * 0.7, r * 0.42, "rgba(255,255,255,.4)"); }
                if (b.open > 0.15) flat(b.w / 2, b.h * 0.5, r * 1.1, r * 0.9 * b.open + 2, "#2b2340");
                else { ctx.strokeStyle = "#2b2340"; ctx.lineWidth = Math.max(3, b.h * 0.025); ctx.lineCap = "round"; ctx.beginPath(); ctx.arc(b.w / 2, b.h * 0.42, r, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
            }
            ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = shade(b.c, -0.55); ctx.fillText(name, b.w / 2, b.h * 0.855 + 2); ctx.fillStyle = "#ffffff"; ctx.fillText(name, b.w / 2, b.h * 0.855);
        }
        public override void draw()
        {
            double fl = boxes.Count > 0 ? boxes[boxes.Count - 1].y + boxes[0].h * 0.35 : H * 0.7; cachedLayer("scene", $"sort|{mode}|{rounds % 6}|{fl}|{px}|{py}|{pw}|{ph}", () => room(fl));
            double come = 1 - Ease.S(ride / 1.15), off = @lock && gone > 0 ? gone * gone : 0, go = -come * (W + 60) + off * (W + 320); bool rolls = come > 0.001 || off > 0; Box over = drag != null ? boxAt(drag.it.x, drag.it.y) : null, want = hint != null ? hint.box : drag != null && level < 2 ? drag.it.box : null;
            void At(Box b, System.Action f)
            {
                double sx = Math.sin(t * 35) * b.shake * 8 + go, jy = -Math.abs(Math.sin(b.j * Math.PI * 2)) * 14 - (b == want ? Math.abs(Math.sin(t * 5)) * 9 : 0), k = 1 + b.open * 0.05;
                ctx.save(); ctx.translate(b.x + b.w / 2 + sx, b.y + b.h + jy); ctx.scale(k, k); ctx.translate(-b.w / 2, -b.h); f(); ctx.restore();
            }
            if (want != null) glow(want.x + want.w / 2, want.y + want.h * 0.45, want.w * 0.85, want.h * 0.95, "255,236,120", 0.95);
            foreach (var b in boxes)
            {
                flat(b.x + b.w / 2 + go, b.y + b.h + 3, b.w * 0.55, b.h * 0.06, "rgba(70,30,10,.22)");

                At(b, () => { box(b.w * 0.02, -b.h * 0.11, b.w * 0.96, b.h * 0.4, 14, shade(b.c, -0.12)); box(b.w * 0.06, -b.h * 0.06, b.w * 0.88, b.h * 0.34, 10, shade(b.c, -0.5)); });
                foreach (var it in items) if (it.state == "in" && it.box == b) drawItem(it, it.x + go, it.y - Math.abs(Math.sin(b.j * Math.PI * 2)) * 20, 1 + (it.bs / it.s - 1) * Math.min(1, it.ak * 1.5), it.s);
                At(b, () =>
                {
                    var g = ctx.createLinearGradient(0, 0, 0, b.h); g.addColorStop(0, shade(b.c, 0.16)); g.addColorStop(1, shade(b.c, -0.12)); rrect(ctx, 0, 0, b.w, b.h, 18); ctx.fillStyle = g; ctx.fill(); rrect(ctx, 10, b.h * 0.025, b.w - 20, b.h * 0.035, 4); ctx.fillStyle = "rgba(255,255,255,.45)"; ctx.fill(); sign(b);
                    if (b == want || b == over) { rrect(ctx, -3, -3, b.w + 6, b.h + 6, 20); ctx.lineWidth = 6; ctx.strokeStyle = "#ffffff"; ctx.stroke(); }
                });
            }
            if (rolls) foreach (var line in boxes.GroupBy(b => Math.round(b.y)))
            {   // the boxes are a little train: a tractor in front, wheels below
                var bs = line.OrderBy(b => b.x).ToList(); double wh = bs[0].h * 0.3, y = bs[0].y + bs[0].h - wh * 0.32, z = bs[0].h * 1.15, hx = bs[bs.Count - 1].x + bs[0].w + go; for (int i = 0; i < bs.Count; i++) { double x = bs[i].x + go; if (i > 0) box(bs[i - 1].x + bs[i - 1].w + go - 4, y - 5, x - bs[i - 1].x - bs[i - 1].w - go + 8, 9, 4, "#6b7590"); foreach (var u in new[] { 0.22, 0.78 }) if (!Painted.prop("m_wheel", x + bs[i].w * u, y, wh, (x + bs[i].w * u) / wh * 2)) flat(x + bs[i].w * u, y, wh / 2, wh / 2, "#3a3f55"); }
                box(hx - 4, y - 5, 34, 9, 4, "#6b7590"); Painted.fit("x_tractor", hx + 22 + z * 0.5, bs[0].y + bs[0].h - z * 0.46 - Math.abs(Math.sin(t * 16)) * 2, z); for (int i = 0; i < 4; i++) { double k = (t * 1.6 + i * 0.25) % 1; flat(hx + z * 0.6 - k * 60, bs[0].y + bs[0].h - z * 0.95 - k * 34, 7 + k * 13, 6 + k * 11, $"rgba(255,255,255,{((1 - k) * 0.6).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"); }
            }
            var rest = items.Where(q => q.state != "in").ToList();
            for (int i = 0; i < rest.Count; i++)
            {
                var it = rest[i];
                if (drag != null && drag.it == it) continue;
                double g = easeBack(Math.min(1, Math.max(0, it.@in * 1.4 - i * 0.06))), hop = Math.abs(Math.sin(it.j * Math.PI * 2)) * 16;
                if (it.state == "idle") flat(it.hx, it.hy + it.s * 0.5, it.s * 0.34, it.s * 0.05, "rgba(60,60,110,.13)");
                drawItem(it, it.x, it.y - hop, g * (it == hint ? 1.06 + Math.sin(t * 6) * 0.06 : 1), it.s);
            }
            if (hint != null && hint.state == "idle")
            { // dots walk from the thing to its box
                double x0 = hint.hx, y0 = hint.hy + hint.s * 0.42, x1 = hint.box.x + hint.box.w / 2, y1 = hint.box.y - hint.box.h * 0.1, mx = x0 * 0.75 + x1 * 0.25, my = y1 - 6; const int N = 9;
                for (int i = 0; i < N; i++) { double u = (i + (t * 1.6) % 1) / N, v = 1 - u, x = v * v * x0 + 2 * u * v * mx + u * u * x1, y = v * v * y0 + 2 * u * v * my + u * u * y1, r = Math.min(W, H) * 0.013 * (0.7 + 0.8 * u); flat(x, y, r + 3, r + 3, "#ffffff"); flat(x, y, r, r, hint.box.c); }
            }
            if (drag != null) drawItem(drag.it, drag.it.x, drag.it.y, 1.12, drag.it.s);
        }
        public override void down(double x, double y, int id)
        {
            if (@lock || drag != null) return;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var it = items[i];
                if (it.state != "idle" || Math.hypot(x - it.x, y - it.y) > it.s * 0.6) continue;
                drag = new Drag { it = it, id = id, dx = it.x - x, dy = it.y - y }; it.state = "drag"; hint = null; idle = 0;
                tone(600, 0.06, "sine", 0.09, 800); buzz(8);
                return;
            }
            var bx = boxes.FirstOrDefault(b => x > b.x && x < b.x + b.w && y > b.y && y < b.y + b.h);
            if (bx != null) { bx.j = 1; tone(520, 0.1, "sine", 0.1, 760); say(mode == "color" ? "Tahle krabice je " + bx.n + "." : "Sem patří " + bx.n + ".", true); }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.it.x = x + drag.dx; drag.it.y = y + drag.dy; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var it = drag.it; double moved = Math.hypot(it.x - it.hx, it.y - it.hy); drag = null;
            if (moved < 12) { it.state = "idle"; it.x = it.hx; it.y = it.hy; it.j = 1; say(it.n, true); showHint(it); return; }
            var b = boxAt(it.x, it.y);
            if (b != null && b == it.box)
            {
                it.state = "in"; it.ak = 0; settle(); b.j = 1; buzz(15);
                popSound(523 + boxes.IndexOf(b) * 120); say(mode == "color" ? it.n : it.n + "!", true);
                burst(b.x + b.w / 2, b.y, "#ffffff", 10, 200);
                if (items.All(q => q.state == "in"))
                {
                    @lock = true; doneT = 0; setTimeout(() => { if (current == this) { tone(392, 0.25, "square", 0.05); tone(392, 0.4, "square", 0.05, 0, 0.3); for (int i = 0; i < 8; i++) noise(0.07, 0.1, 500, 0.5 + i * 0.14); } }, 2300);
                    setTimeout(() => { foreach (var bb in boxes) bb.j = 1; hint = null; fanfare(); confetti(4); say("Hurá! Všechno je uklizené.", true); reward(); }, 500);
                    setTimeout(() => { if (current == this) { level = System.Math.Min(level + 1, LEVELS.Length - 1); round(); } }, 4000);
                }
            }
            else
            {
                if (b != null) { b.shake = 1; softNo(); say(mode == "color" ? "Tahle krabice je " + b.n + "." : it.n + " sem nepatří.", true); setTimeout(() => { if (current == this && it.state == "idle" && drag == null) showHint(it); }, 700); }
                it.state = "back"; it.ak = 0;
            }
        }
    }

    /// <summary>Zahrádka: plant seeds, water them, the sun helps them grow, then harvest everything into the basket.</summary>
    public sealed class Garden : Game
    {
        sealed class Plant { public string e, n; }
        /// <summary>Every visit is in another garden with other plants; keys with _ are painted things.</summary>
        static readonly (string place, double line, Plant[] plants)[] LANDS = {
            ("garden", 0.478, null),
            ("meadow", 0.36, new[] { new Plant { e = "🌻", n = "Slunečnice" }, new Plant { e = "🌷", n = "Tulipán" }, new Plant { e = "🌸", n = "Kytička" }, new Plant { e = "l_mushroom", n = "Houbička" }, new Plant { e = "🫐", n = "Borůvka" }, new Plant { e = "🍓", n = "Jahoda" }, new Plant { e = "🍒", n = "Třešničky" } }),
            ("beach", 0.45, new[] { new Plant { e = "l_palm", n = "Palma" }, new Plant { e = "l_cactus", n = "Kaktus" }, new Plant { e = "🍌", n = "Banán" }, new Plant { e = "🎋", n = "Bambus" }, new Plant { e = "🍐", n = "Hruška" }, new Plant { e = "🌽", n = "Kukuřice" } }),
            ("candy", 0.44, new[] { new Plant { e = "l_lolly", n = "Lízátko" }, new Plant { e = "🍬", n = "Bonbón" }, new Plant { e = "🍪", n = "Sušenka" }, new Plant { e = "l_cone", n = "Zmrzlina" }, new Plant { e = "l_cane", n = "Cukrová hůl" }, new Plant { e = "l_lolly2", n = "Lízátko" } }) };
        static readonly string[] GUESTS = { "🐭", "🦔", "🐰", "🐸", "🐥", "🐿️", "🐢" };
        static readonly Plant[] PLANTS = { new Plant { e = "🥕", n = "Mrkev" }, new Plant { e = "🌻", n = "Slunečnice" }, new Plant { e = "🍓", n = "Jahoda" }, new Plant { e = "🍅", n = "Rajče" }, new Plant { e = "🌽", n = "Kukuřice" }, new Plant { e = "🌷", n = "Tulipán" }, new Plant { e = "🥦", n = "Brokolice" } };
        sealed class Plot { public Plant plant; public bool seed, harvested; public double water, grown, fly, j, seedDrop, x, y, w; public string guest; public double pop, big = 1; public int pulls; }
        sealed class Ptr { public double x, y; public int id; }
        List<Plot> plots = new List<Plot>(); int step, tour = -1, land; Ptr ptr; double idle, bee, sunJoy, lastSnd; int basket;
        static double soilTop() => H * (W > H ? 0.56 : 0.6);

        void layout()
        {
            int n = plots.Count; double top = soilTop(), room = W > H ? W - Math.max(74, Math.min(W, H) * 0.13) * 1.75 : W;
            for (int i = 0; i < n; i++) { var p = plots[i]; p.x = room * (i + 0.5) / n; p.y = top + 62; p.w = Math.min(room / n * 0.8, 150 * U); }
        }
        void reset()
        {
            int n = W > H ? 5 : 3;
            tour++; land = tour % LANDS.Length; if (tour >= 4) land = (int)(Math.random() * LANDS.Length); if (land > 0 && !(land == 1 ? Painted.meadow() : Painted.hasPlace(LANDS[land].place))) land = 0; var ps = shuffle(LANDS[land].plants ?? PLANTS);
            plots = Enumerable.Range(0, n).Select(i => new Plot { plant = ps[i % ps.Count] }).ToList();
            // somebody hides under one plant, and every other time one plant grows huge
            int who = (int)(Math.random() * n), huge = (int)(Math.random() * n); plots[who].guest = pick(GUESTS); if (tour % 2 == 1) { if (huge == who) huge = (huge + 1) % n; plots[huge].big = 1.55; plots[huge].pulls = 3; }
            step = 0; basket = 0; sunJoy = 0; layout(); int now = tour;
            setTimeout(() => { if (current == this && tour == now) say(land == 3 ? "Sladká zahrádka! Ťukni na každý dolík." : "Zasadíme semínka! Ťukni na každý dolík.", true); }, 500);
        }
        public override void enter(bool demo) { reset(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            sunJoy = Math.max(0, sunJoy - dt * 0.4); bee = Math.max(0, bee - dt * 0.7); idle = ptr == null ? idle + dt : 0;
            foreach (var p in plots)
            {
                p.j = Math.max(0, p.j - dt * 2); if (p.guest != null && p.harvested && p.fly >= 1) p.pop = Math.min(1, p.pop + dt * 2.4); p.seedDrop = Math.max(0, p.seedDrop - dt * 2);
                if (step == 2 && p.grown < 1) p.grown = Math.min(1, p.grown + dt * 1.2);
                if (p.fly > 0 && p.fly < 1) p.fly = Math.min(1, p.fly + dt * 1.8);
            }
            if (step == 1 && ptr != null)
            {
                double tx = ptr.x - 66, ty = ptr.y + 2;
                for (int i = 0; i < 2; i++) particles.Add(new Particle { x = tx + rand(-6, 6), y = ty, vx = rand(-40, 10), vy = rand(80, 140), g = 700, life = 0.6, size = rand(4, 7), color = "#5ec8f2" });
                double n = now(); if (n - lastSnd > 160) { lastSnd = n; noise(0.2, 0.05, 3500); }
                foreach (var p in plots)
                {
                    if (p.water < 1 && Math.abs(tx - p.x) < p.w * 0.55 && ty < p.y + 20)
                    {
                        p.water = Math.min(1, p.water + dt * 0.8);
                        if (p.water >= 1) { p.j = 1; chime(); }
                    }
                }
                if (plots.All(p => p.water >= 1))
                {
                    step = 2; sunJoy = 1; ptr = null;
                    var fs = new[] { 523.25, 659.25, 783.99, 1046.5 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.4, "triangle", 0.15, 0, i * 0.12);
                    say("Sluníčko svítí a všechno roste! Teď sklidíme úrodu.", true);
                }
            }
        }
        public override void draw()
        {
            double st = soilTop(), k = Math.min(W, H); cachedLayer("scene", "garden" + land, () => { if (land == 0) garden(st); else Painted.place(LANDS[land].place, LANDS[land].line, st); }); sunFace(W * 0.82, TOP + k * 0.085, k * 0.075 * (1 + sunJoy * 0.35), sunJoy);
            for (int i = 0; i < 2; i++) { double x = (t * (20 + i * 9) + i * W * 0.6) % (W + 80) - 40, y = st - k * (0.16 - i * 0.05) + Math.sin(t * 2.3 + i * 2) * k * 0.05, f = 0.3 + 0.7 * Math.abs(Math.sin(t * 11 + i)), r = k * 0.017; string c = i == 0 ? "#ff8ac0" : "#ffb02e"; flat(x - r * f, y - r * 0.4, r * f, r, c, -0.4); flat(x + r * f, y - r * 0.4, r * f, r, c, 0.4); flat(x, y, r * 0.22, r * 0.9, "#5a4570"); }
            double bx = W * 0.09 + Math.sin(t * 0.9) * 6, bh = Math.abs(Math.sin(bee * Math.PI * 2)) * k * 0.12; animalArt("🐞", bx, H - SAFE_B - k * 0.1 - bh, k * 0.095);
            var next = plots.FirstOrDefault(p => step == 0 ? !p.seed : step == 1 ? p.water < 1 : !p.harvested);
            foreach (var p in plots)
            {
                double wet = p.water, px = p.x, py = p.y + 14, w = p.w * 0.46; string soil = $"rgb({Math.round(142 - wet * 46)},{Math.round(94 - wet * 32)},{Math.round(58 - wet * 20)})";
                bool pic = Painted.prop("l_hole"); if (pic) { string hk = p.seed ? "l_soil" : "l_hole"; double hw = w * 2.15 * (!p.seed && p == next && idle > 2.5 ? 1 + Math.sin(t * 5) * 0.05 : 1); Painted.standing(hk, px, py + w * 0.42, hw * Painted.ratio(hk)); if (wet > 0) { var im = Painted.picture(hk); double ih = hw * Painted.ratio(hk); ctx.globalAlpha = 0.4 * wet; ctx.drawTinted(im, px - hw / 2, py + w * 0.42 - ih * 0.985, hw, ih, "#2a1408"); ctx.globalAlpha = 1; } }
                else { flat(px, py + 9, w * 1.06, w * 0.3 + 6, "rgba(40,20,5,.25)"); soft(px, py, w, w * 0.3 + 5, soil, 2.5); for (int i = 0; i < 7; i++) flat(px + Math.cos(i * 2.2) * w * 0.7, py + Math.sin(i * 2.2) * w * 0.17, 4, 3, "rgba(60,30,10,.3)"); }
                if (!p.seed) { double q = p == next && idle > 2.5 ? 1 + Math.sin(t * 5) * 0.1 : 1; if (!pic) { flat(px, py - 2, w * 0.5 * q, (w * 0.13 + 3) * q, "#5b3a22"); flat(px, py + 1, w * 0.4 * q, w * 0.08 * q, "#442a17"); } if (p == next && idle > 2.5) { ctx.setLineDash(new double[] { 9, 9 }); ctx.beginPath(); ctx.ellipse(px, py - 2, w * 0.68, w * 0.2 + 5, 0, 0, Math.PI * 2); ctx.lineWidth = 4; ctx.strokeStyle = "#ffe07a"; ctx.stroke(); ctx.setLineDash(new double[0]); seedBag(px + w * 0.35, py - w * 0.75 - Math.abs(Math.sin(t * 4)) * 10, w * 0.8, -0.7); } continue; }
                if (p.seedDrop > 0) for (int s = 0; s < 3; s++) flat(px + (s - 1) * 12, py - 6 - p.seedDrop * 70, 5, 7, "#c58b4e");
                if (p.harvested && p.fly >= 1)
                {
                    if (p.guest != null) { double up = easeBack(p.pop), z = p.w * 0.86, feet = py + w * 0.1, all = plots.All(q => q.harvested) ? 1 : 0; ctx.save(); ctx.beginPath(); ctx.rect(px - z, 0, z * 2, feet + w * 0.14); ctx.clip(); critter(p.guest, px, feet + z * 0.22 - z * 0.62 * up - Math.abs(Math.sin(t * 5)) * z * 0.12 * all, z, p.pop); ctx.restore(); }
                    continue;
                }
                if (step < 2)
                {
                    double g = 0.22 + p.water * 0.78, hg = p.w * 0.5 * g; if (pic) { Painted.standing(p.water > 0.45 ? "l_plant" : "l_sprout", px, py - w * 0.12, p.w * (p.water > 0.45 ? 0.35 + p.water * 0.55 : 0.26 + p.water * 0.5), Math.sin(t * 2 + px) * 0.04); if (step == 1 && p == next && ptr == null && idle > 2.5) wateringCan(px + p.w * 0.55, py - p.w * 0.85 + Math.sin(t * 3) * 6, p.w * 0.8, 0.75); continue; } ctx.save(); ctx.translate(px, py - 4); ctx.rotate(Math.sin(t * 2 + px) * 0.07); line("#2f8f4a", 9 * g + 3, 0, 0, 2, -hg * 0.5, 0, -hg); line("#58c46a", 6 * g + 1.5, 0, 0, 2, -hg * 0.5, 0, -hg);
                    foreach (var (sd, v) in new[] { (-1, 1.0), (1, 1.0), (-1, 0.5), (1, 0.55) }) if (v > 0.9 || p.water > 0.45) soft(sd * hg * 0.26, -hg * v, hg * 0.27, hg * 0.12, "#6fd07a", 2, sd * -0.45); if (p.water >= 1) soft(0, -hg * 1.08, hg * 0.13, hg * 0.17, "#ffd66b", 2);
                    foreach (var sd in new[] { -1, 1 }) flat(sd * 5 * g, -hg * 0.78, 1.8 + g, 2.4 + g, INK); ctx.restore(); // the sprout watches
                    if (step == 1 && p == next && ptr == null && idle > 2.5) wateringCan(px + p.w * 0.55, py - p.w * 0.85 + Math.sin(t * 3) * 6, p.w * 0.8, 0.75);
                }
                else
                {
                    double g = easeBack(p.grown), size = p.w * 0.9 * p.big, x = px, y = py - size * 0.42; if (p.harvested) { double q = p.fly; x = px + (basketX - px) * q; y += (basketY - y) * q - Math.sin(q * Math.PI) * 130; }
                    else { foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(px, py - 4); ctx.rotate(sd * (0.75 + Math.sin(t * 2 + px) * 0.05)); soft(0, -size * 0.2 * g, size * 0.075 * g, size * 0.22 * g, "#4fb562", 2); ctx.restore(); } }
                    double hop = p.harvested ? 0 : Math.abs(Math.sin(p.j * Math.PI * 2)) * 14 + (p == next && idle > 4 ? Math.abs(Math.sin(t * 4)) * 12 : 0), sc = g * (p.harvested ? 1 - p.fly * 0.5 : 1); ctx.save(); ctx.translate(x, y - hop + Math.sin(t * 2 + p.x) * 2); ctx.scale(sc, sc); ctx.rotate(p.big > 1 && !p.harvested ? Math.sin(t * 40) * p.j * 0.08 : 0); plantArt(p.plant.e, 0, 0, size); ctx.restore();
                }
            }
            if (step == 2) drawBasket();
            else
            {
                tray(3); for (int i = 0; i < 3; i++) { var p = toolbarPos(3, i); bool act = i == step; double r = p.r * (act ? 1 + 0.05 * Math.sin(t * 5) : 0.86); flat(p.x, p.y, r, r, act ? "#ffe7a3" : i < step ? "#d6f3cf" : "#eef1f8"); ctx.globalAlpha = act || i < step ? 1 : 0.45; if (i == 0) seedBag(p.x, p.y, r * 1.35, 0); else if (i == 1) wateringCan(p.x + r * 0.08, p.y, r * 1.4, 0.1); else basket0(p.x, p.y + r * 0.1, r * 1.35, true); ctx.globalAlpha = 1; if (i < step) { double qx = p.x + r * 0.7, qy = p.y - r * 0.7; flat(qx, qy, 10, 10, "#3cc46e"); line("#ffffff", 3, qx - 5, qy, qx - 1, qy + 4, qx + 5, qy - 4); } }
            }
            if (step == 1 && ptr != null) wateringCan(ptr.x, ptr.y - 14, 108, 0.75);
        }
        static void plantArt(string e, double x, double y, double s) { if (e.IndexOf('_') > 0) Painted.fit(e, x, y, s); else itemArt(e, x, y, s); }
        double basketX => W - Math.max(74, Math.min(W, H) * 0.13); double basketY => H - SAFE_B - Math.max(66, Math.min(W, H) * 0.12);
        void drawBasket()
        {
            double s = Math.max(110, Math.min(W, H) * 0.21), x = basketX, y = basketY; basket0(x, y, s, true); var got = plots.Where(p => p.harvested && p.fly >= 1).ToList(); for (int i = 0; i < got.Count; i++) plantArt(got[i].plant.e, x + (i - (got.Count - 1) / 2.0) * s * 0.15, y - s * (0.16 + (i % 2) * 0.06), s * 0.42); basket0(x, y, s, false);
        }
        static void basket0(double x, double y, double s, bool back)
        { if (Painted.basket(x, y, s, !back)) return;
            if (back) { ctx.beginPath(); ctx.ellipse(x, y - s * 0.08, s * 0.36, s * 0.42, 0, Math.PI, Math.PI * 2); ctx.lineWidth = s * 0.085; ctx.lineCap = "round"; ctx.strokeStyle = "#8a5a30"; ctx.stroke(); ctx.lineWidth = s * 0.05; ctx.strokeStyle = "#c98f58"; ctx.stroke(); flat(x, y - s * 0.08, s * 0.43, s * 0.11, "#7a4e2a"); if (s > 100) return; }
            ctx.beginPath(); ctx.moveTo(x - s * 0.43, y - s * 0.08); ctx.quadraticCurveTo(x, y + s * 0.06, x + s * 0.43, y - s * 0.08); ctx.lineTo(x + s * 0.33, y + s * 0.36); ctx.quadraticCurveTo(x, y + s * 0.44, x - s * 0.33, y + s * 0.36); ctx.closePath(); ctx.fillStyle = "#dba468"; ctx.fill(); edge("#dba468", Math.max(2, s * 0.022)); ctx.save(); ctx.clip(); for (int i = 0; i < 4; i++) for (int j = 0; j < 7; j++) if ((i + j) % 2 == 0) box(x + (j - 3.5) * s * 0.125, y - s * 0.03 + i * s * 0.115, s * 0.125, s * 0.075, s * 0.03, "#c0854a"); ctx.restore();
        }
        static void seedBag(double x, double y, double s, double rot)
        { if (Painted.fit("l_seeds", x, y, s * 0.84, rot)) return;
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); box(-s * 0.28, -s * 0.36, s * 0.56, s * 0.74, s * 0.07, "#fff3d6", Math.max(2, s * 0.03)); box(-s * 0.28, -s * 0.36, s * 0.56, s * 0.15, s * 0.05, "#58c46a", Math.max(1.5, s * 0.025)); flower(0, -s * 0.01, s * 0.075, "#ff8a5c"); line("#3cb46e", s * 0.04, 0, s * 0.1, 0, s * 0.26); soft(s * 0.08, s * 0.2, s * 0.08, s * 0.035, "#58c46a", 0, -0.5); ctx.restore();
        }
        /// <summary>A watering can; rot tips it to the left. The rose ends up near (x - 0.6 s, y).</summary>
        static void wateringCan(double x, double y, double s, double rot)
        { if (Painted.prop("l_can", x, y, s * 1.2, -rot * 0.6, 0.55, 0.5)) return;
            double lw = Math.max(2, s * 0.028); const string c = "#4b9df0"; ctx.save(); ctx.translate(x, y); ctx.rotate(-rot * 0.6); ctx.beginPath(); ctx.arc(s * 0.26, 0, s * 0.19, -1.35, 1.35); ctx.lineWidth = s * 0.09; ctx.lineCap = "round"; ctx.strokeStyle = shade(c, -0.4); ctx.stroke(); ctx.lineWidth = s * 0.05; ctx.strokeStyle = c; ctx.stroke();
            poly(c, lw, -s * 0.2, s * 0.14, -s * 0.5, -s * 0.2, -s * 0.44, -s * 0.25, -s * 0.18, -s * 0.03); soft(-s * 0.49, -s * 0.24, s * 0.055, s * 0.11, "#ffd23f", lw, 0.75); box(-s * 0.24, -s * 0.2, s * 0.5, s * 0.46, s * 0.09, c, lw); soft(s * 0.01, -s * 0.2, s * 0.24, s * 0.06, "#2f78c8", lw); ctx.fillStyle = "rgba(255,255,255,.35)"; rrect(ctx, -s * 0.18, -s * 0.08, s * 0.06, s * 0.26, s * 0.03); ctx.fill(); flower(s * 0.06, s * 0.06, s * 0.055, "#ffffff"); ctx.restore();
        }
        static void garden(double st) { if (!Painted.place("garden", 0.478, st)) Scenes.vegetableGarden(st); }
        /// <summary>Screenshots: "0" holes, "1" watering, "2" grown; "m", "b", "s" after it = meadow, beach, sweets.</summary>
        public override void debug(string arg) { tour = Math.max(0, "gmbs".IndexOf(arg[arg.Length - 1])) - 1; reset(); step = arg[0] - '0'; foreach (var p in plots) { p.seed = step > 0 || p.x < W * 0.4; p.water = step == 2 ? 1 : step == 1 ? plots.IndexOf(p) * 0.3 : 0; p.grown = step == 2 ? 1 : 0; } if (step == 2) { plots[0].harvested = true; plots[0].fly = 1; plots[0].guest = "🐭"; plots[0].pop = 1; basket = 1; } }
        public override void down(double x, double y, int id)
        {
            idle = 0; double lk = Math.min(W, H); if (hitR(x, y, W * 0.09, H - SAFE_B - lk * 0.1, lk * 0.06)) { bee = 1; tone(900, 0.1, "sine", 0.1, 1500); return; }
            if (hitR(x, y, W * 0.82, TOP + lk * 0.085, lk * 0.1)) { sunJoy = 1; chime(); if (step != 1) return; }
            if (step == 0)
            {
                var p = plots.FirstOrDefault(q => !q.seed && Math.abs(x - q.x) < q.w * 0.55 && Math.abs(y - q.y) < 90);
                if (p == null) return;
                p.seed = true; p.seedDrop = 1; p.j = 1; buzz(12); tone(700, 0.1, "triangle", 0.14, 500);
                if (plots.All(q => q.seed)) { step = 1; chime(); setTimeout(() => say("Teď zalij! Jezdi prstem nad záhonkem.", true), 400); }
            }
            else if (step == 1) ptr = new Ptr { x = x, y = y, id = id };
            else if (step == 2)
            {
                var p = plots.FirstOrDefault(q => !q.harvested && q.grown >= 1 && Math.abs(x - q.x) < q.w * 0.6 && y > q.y - q.w && y < q.y + 40);
                if (p == null) return;
                if (p.pulls > 0) { p.pulls--; p.j = 1; buzz(20); tone(180 + (3 - p.pulls) * 60, 0.22, "sine", 0.18, 260 + (3 - p.pulls) * 80); burst(p.x, p.y, "#a5713f", 8, 160); say(p.pulls == 2 ? "To je obr! Táhni!" : "Ještě! Táhni!", true); return; }
                p.harvested = true; p.fly = 0.001; basket++; buzz(15); popSound(659);
                if (p.guest != null) { var gone = p; setTimeout(() => { if (current != this || !plots.Contains(gone)) return; boingSound(); burst(gone.x, gone.y, "#a5713f", 12, 220); say("Kuk! Kdo se tu schoval?", true); var a = ANIMALS.FirstOrDefault(q => q.e == gone.guest); if (a != null) animalSound(a); }, 620); }
                say(p.plant.n + "!", true);
                if (plots.All(q => q.harvested))
                {
                    setTimeout(() => { fanfare(); confetti(4); say("Hurá! Košík je plný.", true); reward(); }, plots.Any(q => q.guest != null && q.pop <= 0) ? 1900 : 700);
                    int now = tour; setTimeout(() => { if (current == this && tour == now) reset(); }, 7000);
                }
            }
        }
        public override void move(double x, double y, int id) { if (ptr != null && ptr.id == id) { ptr.x = x; ptr.y = y; } }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
