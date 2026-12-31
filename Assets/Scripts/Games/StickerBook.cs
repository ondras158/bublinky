using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Živý album: the collected stickers are stuck into four pictures. A tap brings a sticker to life: animals jump and call,
    /// the rocket flies away and comes back, the cake plays a tune. The pictures stay as the child left them.</summary>
    public sealed class StickerBook : Game
    {
        const double TAU = Math.PI * 2; const string PREF = "bublinky-page"; const int MOST = 16; static readonly CultureInfo CI = CultureInfo.InvariantCulture;
        static readonly (string id, double line, string icon)[] PAGES = { ("meadow", 0.36, "🌸"), ("water", 0.66, "🐠"), ("space", 0.5, "🚀"), ("winter", 0.42, "🐧") };
        /// <summary>Everybody has these from the beginning, so that there is something to play with.</summary>
        static readonly string[] GIFT = { "⭐", "🎈", "🐝", "🌸" };
        static readonly HashSet<string> FLY = new HashSet<string> { "🦋", "🐝", "🦜", "🐞" }, SWIM = new HashSet<string> { "🐬", "🐳", "🐠", "🐙" }, UP = new HashSet<string> { "🚀", "🛸", "🚁", "🎈" }, SHINE = new HashSet<string> { "⭐", "🌙", "🌈" }, FOOD = new HashSet<string> { "🍦", "🍉", "🍓", "🍭", "🍩", "🧁" };
        sealed class It { public string e; public double x, y, z = 1, live = -1, joy, seed, born; public bool alive; }
        readonly List<It> items = new List<It>(); List<string> mine = new List<string>(); int page, pid = -1, tpid = -1; It held; double gx, gy, moved, idle, scrollX, scrollV, tx, ty, lastX, clock, turnK; bool overTray, sliding; string picked; int added;
        bool wide => W > H; double trayH => wide ? Math.max(84, Math.min(120, H * 0.2)) : Math.max(92, Math.min(128, H * 0.15)); double trayY => H - SAFE_B - trayH - 8; double cell => trayH * 0.86;
        double size(double y) { double b = Math.min(W * 0.3, H * 0.2); return page == 2 ? b : b * (0.72 + 0.5 * Math.max(0, Math.min(1, (y / trayY - 0.2) / 0.8))); }
        static string kindOf(string e) => FLY.Contains(e) ? "fly" : SWIM.Contains(e) ? "swim" : UP.Contains(e) ? "up" : SHINE.Contains(e) ? "shine" : FOOD.Contains(e) ? "food" : e == "🚂" ? "train" : e == "🎁" ? "gift" : e == "🎂" ? "cake" : ANIMALS.Any(a => a.e == e) || ART_BY_EMOJI.ContainsKey(e) || "🦄🦖".Contains(e) ? "animal" : "thing";

        // ---------- keeping the pictures ----------
        void save() { PlayerPrefs.SetString(PREF + page, string.Join(";", items.Select(i => string.Join("|", i.e, (i.x / W).ToString("0.000", CI), (i.y / trayY).ToString("0.000", CI), i.alive ? "1" : "0")))); PlayerPrefs.Save(); }
        void load()
        {
            items.Clear(); held = null; foreach (var p in PlayerPrefs.GetString(PREF + page, "").Split(';')) { var f = p.Split('|'); if (f.Length < 4 || !double.TryParse(f[1], NumberStyles.Float, CI, out var x) || !double.TryParse(f[2], NumberStyles.Float, CI, out var y)) continue; items.Add(new It { e = f[0], x = x * W, y = y * trayY, alive = f[3] == "1", seed = rand(0, 6), born = 1 }); }
        }
        public override void enter(bool demo) { mine = loadStickers(); foreach (var g in GIFT) if (!mine.Contains(g)) mine.Add(g); mine.Reverse(); scrollX = 0; idle = 0; added = 0; page = PlayerPrefs.GetInt(PREF, 0) % PAGES.Length; load(); setTimeout(() => { if (current == this) say("Nalep nálepky do obrázku!", true); }, 1700); }
        public override void leave() { save(); }
        double oldW, oldY; public override void resize() { if (oldW > 0) foreach (var i in items) { i.x *= W / oldW; i.y *= trayY / oldY; } oldW = W; oldY = trayY; }
        void turn(int n) { if (n == page) return; save(); page = n; PlayerPrefs.SetInt(PREF, page); load(); turnK = 1; tone(523.25, 0.2, "triangle", 0.16); tone(783.99, 0.3, "triangle", 0.16, 0, 0.1); idle = 0; }
        double max => Math.max(0, mine.Count * cell - (W - 20));

        // ---------- coming to life ----------
        void wake(It i)
        {
            i.live = 0; i.alive = true; i.joy = 1; buzz(12); string k = kindOf(i.e); burst(i.x, i.y, "#ffe27a", 14, size(i.y) * 1.8);
            switch (k)
            {
                case "animal": case "fly": case "swim": { var a = ANIMALS.FirstOrDefault(q => q.e == i.e) ?? (i.e == "🦓" || i.e == "🦄" ? ANIMALS.FirstOrDefault(q => q.e == "🐴") : null); if (a != null) animalSound(a); else if (k == "swim") for (int j = 0; j < 4; j++) tone(420 + j * 130, 0.12, "sine", 0.1, 700 + j * 130, j * 0.09); else { boingSound(); tone(1320, 0.12, "sine", 0.08, 1700, 0.15); } break; }
                case "up": if (i.e == "🎈") tone(300, 1.2, "sine", 0.1, 900); else { noise(1.2, 0.12, 900); tone(160, 1.4, "sine", 0.14, 620); } break;
                case "train": tone(660, 0.35, "triangle", 0.14); tone(880, 0.5, "triangle", 0.12, 0, 0.02); for (int j = 0; j < 8; j++) noise(0.08, 0.08, 1400, 0.5 + j * 0.2); break;
                case "gift": confetti(3); fanfare(); break;
                case "cake": { var m = new[] { 392.0, 392, 440, 392, 523.25, 493.88 }; var d = new[] { 0, 0.22, 0.4, 0.75, 1.1, 1.45 }; for (int j = 0; j < m.Length; j++) tone(m[j], 0.5, "bell", 0.13, 0, d[j]); break; }
                case "food": for (int j = 0; j < 3; j++) noise(0.07, 0.12, 1500 - j * 150, j * 0.17); tone(660, 0.2, "sine", 0.1, 880, 0.55); break;
                case "shine": sparkleSound(0.07); chime(); break;
                default: popSound(560 + rand(0, 200)); boingSound(); break;
            }
        }
        static double length(string k) => k == "up" || k == "train" ? 3.2 : k == "fly" ? 3 : k == "swim" ? 1.9 : 1.6;
        /// <summary>Where a sticker that is alive is now: shift, turn, size.</summary>
        (double dx, double dy, double rot, double sx, double sy) pose(It i, double s)
        {
            string k = kindOf(i.e); double calm = i.alive ? 1 : 0, u = t + i.seed, dx = 0, dy = 0, rot = Math.sin(u * 1.7) * 0.05 * calm, sq = Math.sin(u * 3) * 0.018 * calm;
            if (k == "fly" || k == "swim" && page == 1 || UP.Contains(i.e) || page == 2) { dy = Math.sin(u * 1.6) * s * 0.07 * calm; dx = Math.cos(u * 0.9) * s * 0.06 * calm; }
            if (i.live < 0) return (dx, dy, rot, 1 - sq, 1 + sq); double L = length(k), p = Math.min(1, i.live / L), env = Math.sin(p * Math.PI);
            switch (k)
            {
                case "fly": dx += Math.sin(p * TAU * 2) * s * 0.9 * env; dy -= (1 - Math.cos(p * TAU)) * s * 0.7 + Math.sin(p * TAU * 5) * s * 0.06; rot = Math.cos(p * TAU * 2) * 0.35 * env; break;
                case "swim": dx += Math.sin(p * TAU) * s * 0.5; dy -= env * s * 1.1; rot = -Math.cos(p * Math.PI) * 0.7 * env * 1.4; break;
                case "up": { double q = p < 0.55 ? Ease.S(p / 0.55) : 1 - Ease.S((p - 0.55) / 0.45), top = i.y + s; dy -= q * top; dx += i.e == "🎈" ? Math.sin(p * 14) * s * 0.12 : p < 0.2 ? Math.sin(t * 60) * s * 0.03 : 0; if (i.e == "🛸") dx += Math.sin(p * TAU * 2) * s * 0.6; break; }
                case "train": { double q = Ease.S(p), go = W - i.x + s, back = i.x + s; dx += p < 0.5 ? Ease.S(p * 2) * go : -back + Ease.S(p * 2 - 1) * back; dy += -Math.abs(Math.sin(i.live * 14)) * s * 0.03; rot = 0; break; }
                case "food": { double b = p < 0.7 ? Math.floor(p / 0.7 * 3.99) * 0.13 : 0.4 * (1 - (p - 0.7) / 0.3); return (dx, dy, Math.sin(p * 30) * 0.1 * env, 1 - b, 1 - b); }
                case "shine": { double b = 1 + env * 0.35; return (dx, dy - env * s * 0.1, p * TAU * (i.e == "🌈" ? 0 : 1), b, b); }
                case "thing": rot = Math.sin(p * TAU * 2) * 0.3 * env; dy -= Math.abs(Math.sin(p * TAU)) * s * 0.25; break;
                default: dy -= Math.abs(Math.sin(p * Math.PI * 3)) * s * 0.42 * (1 - p * 0.4); sq = Math.sin(p * Math.PI * 6) * 0.07; break;
            }
            return (dx, dy, rot, 1 - sq, 1 + sq);
        }
        public override void update(double dt)
        {
            clock += dt; idle += dt; turnK = Math.max(0, turnK - dt * 2.4); if (oldW == 0) { oldW = W; oldY = trayY; }
            foreach (var i in items) { i.joy = Math.max(0, i.joy - dt * 0.5); i.born = Math.min(1, i.born + dt * 3.5); if (i.live < 0) continue; i.live += dt; string k = kindOf(i.e); double s = size(i.y); if (k == "up" && i.e != "🎈" && particles.Count < 150) { var p = pose(i, s); if (i.live < 1.7) particles.Add(new Particle { x = i.x + p.dx + rand(-0.1, 0.1) * s, y = i.y + p.dy + s * 0.45, vx = rand(-30, 30), vy = rand(80, 190), g = 0, life = 0.6, size = rand(6, 14), color = pick(new[] { "#ffc21a", "#ff8a2a", "#ffffff" }) }); } if (k == "shine" && Math.random() < dt * 14) particles.Add(new Particle { x = i.x + rand(-0.6, 0.6) * s, y = i.y + rand(-0.6, 0.6) * s, vx = 0, vy = -40, g = 0, life = 0.8, size = rand(6, 12), color = "#ffe27a", star = true }); if (i.live > length(k)) i.live = -1; }
            if (tpid < 0 && Math.abs(scrollV) > 4) { scrollX = Math.max(0, Math.min(max, scrollX + scrollV * dt)); scrollV *= Math.pow(0.03, dt); }
        }

        // ---------- drawing ----------
        /// <summary>A sticker in the white frame, or the living thing without it.</summary>
        static void sticker(string e, double s, bool alive, double joy)
        {
            if (!alive) { emoji(e, 0, 0, s * 0.8); return; } if (Painted.can(e)) { critter(e, 0, 0, s, joy); return; } if (Painted.thing(e, 0, 0, s * 0.92)) return; if (e == "⭐" && Painted.fit("p_star", 0, 0, s * 0.86) || e == "🎁" && Painted.fit("p_gift", 0, 0, s * 0.9) || e == "🍄" && Painted.fit("l_mushroom", 0, 0, s * 0.92) || e == "🍭" && Painted.fit("l_lolly", 0, 0, s * 0.96) || e == "🍦" && Painted.fit("l_cone", 0, 0, s * 0.98)) return; emoji(e, 0, 0, s * 0.86);
        }
        void shown(It i, double extra = 1)
        {
            double s = size(i.y) * extra; var p = pose(i, s); double g = easeBack(i.born); bool ground = page != 2 && !(page == 1 && i.y > H * 0.2) && !FLY.Contains(i.e) && !UP.Contains(i.e) && !SHINE.Contains(i.e) && i.y > trayY * PAGES[page].line * 0.9;
            if (ground) flat(i.x + p.dx, i.y + s * 0.46, s * 0.34 * g, s * 0.05 * g, "rgba(30,50,40,.22)"); if (g > 0.01) { ctx.save(); ctx.translate(i.x + p.dx, i.y + p.dy + s * 0.46); ctx.scale(g * p.sx, g * p.sy); ctx.translate(0, -s * 0.46); ctx.rotate(p.rot); sticker(i.e, s, i.alive, i.live >= 0 ? 1 : i.alive ? 0.15 + 0.15 * Math.sin(t * 2 + i.seed) : 0); ctx.restore(); }
        }
        (double x, double y, double r) dot(int i) { double r = Math.max(19, Math.min(26, Math.min(W, H) * 0.055)); return (W - r - 12, TOP + r + 10 + i * r * 2.4, r); }
        public override void draw()
        {
            var pg = PAGES[page]; double line = page == 1 ? H * 0.72 : page == 2 ? H * 0.5 : H * (wide ? 0.42 : 0.36); cachedLayer("scene", "book" + page, () => { if (!Painted.place(pg.id, pg.line, line)) CookArt.meadow(); }); if (page == 0) Painted.clouds(H * 0.03, Math.min(W, H) * 0.17);
            if (page == 1) for (int i = 0; i < 9; i++) { double k = (t * 0.1 + i / 9.0) % 1, r = 5 + i % 3 * 4; ctx.beginPath(); ctx.arc(W * ((i * 0.37 + 0.1) % 1) + Math.sin(t + i) * 10, trayY * (1 - k), r, 0, TAU); ctx.lineWidth = 2; ctx.strokeStyle = "rgba(255,255,255,.55)"; ctx.stroke(); }
            foreach (var i in items.OrderBy(q => q == held ? 1e9 : q.y)) if (i != held) shown(i);
            if (items.Count == 0 && held == null) { double q = Math.min(W, H) * 0.13, x = W / 2, y = trayY * 0.62; ctx.setLineDash(new[] { 12.0, 12 }); ctx.lineWidth = 5; ctx.strokeStyle = "rgba(255,255,255,.85)"; ctx.beginPath(); ctx.arc(x, y, q, 0, TAU); ctx.stroke(); ctx.setLineDash(new double[0]); }
            for (int i = 0; i < PAGES.Length; i++) { var d = dot(i); double r = d.r * (i == page ? 1.12 : 0.92); flat(d.x, d.y + 3, r, r, "rgba(43,35,64,.25)"); flat(d.x, d.y, r, r, i == page ? "#ffc21a" : "#ffffff"); flat(d.x, d.y, r * 0.84, r * 0.84, i == page ? "#fff3c4" : "#eef3fb"); LetterArt.at(d.x, d.y, 1, 0, () => emoji(PAGES[i].icon, 0, 0, r * 1.05)); }
            // the stickers at the bottom
            double y0 = trayY; box(10, y0 + 5, W - 20, trayH, 26, "rgba(43,35,64,.2)"); box(10, y0, W - 20, trayH, 26, overTray && held != null ? "#ffe0dc" : "rgba(255,253,247,.95)"); ctx.save(); rrect(ctx, 10, y0, W - 20, trayH, 26); ctx.clip(); double x0 = mine.Count * cell < W - 20 ? (W - mine.Count * cell) / 2 : 10 - scrollX;
            for (int i = 0; i < mine.Count; i++) { double x = x0 + (i + 0.5) * cell; if (x < -cell || x > W + cell) continue; double hop = i == 0 && idle > 4 && items.Count == 0 ? Math.abs(Math.sin(t * 4)) * trayH * 0.08 : 0; emoji(mine[i], x, y0 + trayH / 2 - hop, cell * 0.68); } ctx.restore();
            if (max > 0) { if (scrollX > 6) poly("#b9a7d6", 0, 26, y0 + trayH / 2 - 11, 15, y0 + trayH / 2, 26, y0 + trayH / 2 + 11); if (scrollX < max - 6) poly("#b9a7d6", 0, W - 26, y0 + trayH / 2 - 11, W - 15, y0 + trayH / 2, W - 26, y0 + trayH / 2 + 11); }
            if (held != null) shown(held, 1.15); if (turnK > 0) { ctx.fillStyle = $"rgba(255,255,255,{(turnK * 0.8).ToString("0.00", CI)})"; ctx.fillRect(0, 0, W, H); }
            if (idle > 4 && items.Count == 0 && held == null && mine.Count > 0) { double k = Ease.S(idle % 2.6 / 1.5), a = x0 + cell / 2; BuildArt.hand(a + (W / 2 - a) * k, y0 + trayH / 2 + (trayY * 0.62 - y0 - trayH / 2) * k); } else if (idle > 6 && held == null) { var s = items.FirstOrDefault(i => !i.alive); if (s != null) Bus.tapHand(s.x, s.y); }
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            idle = 0; if (held != null || tpid >= 0) return; for (int i = 0; i < PAGES.Length; i++) { var d = dot(i); if (Math.hypot(x - d.x, y - d.y) < d.r * 1.2) { turn(i); return; } }
            if (y > trayY) { tpid = id; tx = lastX = x; ty = y; scrollV = 0; sliding = false; double x0 = mine.Count * cell < W - 20 ? (W - mine.Count * cell) / 2 : 10 - scrollX; int n = (int)Math.floor((x - x0) / cell); picked = n >= 0 && n < mine.Count ? mine[n] : null; return; }
            var it = items.Where(i => Math.hypot(x - i.x, y - i.y) < size(i.y) * 0.55).OrderByDescending(i => i.y).FirstOrDefault(); if (it == null) { burst(x, y, page == 2 ? "#ffe27a" : "#ffffff", 7, 150); tone(500 + rand(0, 400), 0.1, "sine", 0.07, 900); return; } held = it; pid = id; gx = it.x - x; gy = it.y - y; moved = 0; overTray = false;
        }
        public override void move(double x, double y, int id)
        {
            idle = 0; if (id == tpid)
            {
                if (!sliding && picked != null && ty - y > 14 && ty - y > Math.abs(x - tx) * 0.8)
                {   // pulled up out of the row: a new sticker
                    if (items.Count >= MOST) { items.RemoveAt(0); } held = new It { e = picked, x = x, y = y - 20, seed = rand(0, 6), born = 0.6 }; items.Add(held); pid = id; tpid = -1; gx = 0; gy = -20; moved = 99; popSound(620); return;
                }
                if (Math.abs(x - tx) > 10) sliding = true; if (sliding) { scrollX = Math.max(0, Math.min(max, scrollX - (x - lastX))); scrollV = -(x - lastX) * 30; } lastX = x; return;
            }
            if (held == null || id != pid) return; moved += Math.hypot(x + gx - held.x, y + gy - held.y); held.x = Math.max(20, Math.min(W - 20, x + gx)); held.y = Math.max(TOP * 0.8, y + gy); overTray = y > trayY + 6;
        }
        public override void up(int id)
        {
            if (id == tpid)
            {
                tpid = -1; if (sliding || picked == null) return; if (items.Count >= MOST) items.RemoveAt(0); var n = new It { e = picked, x = W * rand(0.2, 0.8), y = trayY * rand(page == 2 ? 0.35 : 0.55, 0.86), seed = rand(0, 6), born = 0 }; items.Add(n); stuck(n); return;
            }
            if (held == null || id != pid) return; var h = held; held = null; if (overTray) { overTray = false; items.Remove(h); burst(h.x, h.y, "#ffffff", 10, 200); tone(520, 0.16, "sine", 0.12, 240); save(); return; } h.y = Math.min(h.y, trayY - size(h.y) * 0.3); var last = dot(PAGES.Length - 1); if (h.y < last.y + last.r + size(h.y) * 0.4) h.x = Math.min(h.x, last.x - last.r - size(h.y) * 0.45); if (moved < 14) { wake(h); save(); return; } if (!h.alive && moved > 90) stuck(h); else { popSound(480); save(); }
        }
        void stuck(It n) { popSound(700); buzz(12); burst(n.x, n.y, "#ffffff", 10, 200); added++; if (added == 1) setTimeout(() => { if (current == this) say("Teď na ni ťukni a ožije!", true); }, 700); save(); }
        /// <summary>Screenshots: "0" to "3" = page with stickers, "a" all alive, "all1" and so on = every sticker alive.</summary>
        public override void debug(string a)
        {
            page = a[a.Length - 1] - '0'; items.Clear(); mine = STICKERS.ToList(); bool all = a.StartsWith("all"); string[][] sets = { new[] { "🌈", "🦄", "🦋", "🍄", "🌻", "🦁", "🐸" }, new[] { "🐬", "🐙", "🐳", "🐠", "🐢", "⭐" }, new[] { "🚀", "🛸", "🌙", "⭐", "🐼", "🐧" }, new[] { "🐧", "🏰", "🎁", "🚂", "🦊", "🎂" } }; var set = all ? STICKERS : sets[page]; int cols = all ? (wide ? 10 : 5) : 3;
            for (int i = 0; i < set.Length; i++) items.Add(new It { e = set[i], x = W * (i % cols + 0.5) / cols, y = all ? TOP + 70 + (i / cols) * (trayY - TOP - 70) / (40 / cols) : trayY * (0.4 + 0.22 * (i / cols)), alive = all || !char.IsDigit(a[0]) || i % 2 == 0, seed = i, born = 1 }); if (a.StartsWith("+")) foreach (var i in items) i.live = 0.5;
        }
    }
}
