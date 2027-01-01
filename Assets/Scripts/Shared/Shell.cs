using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Bublinky
{
    public static partial class G
    {
        // ---------- Guide mascot, music and screen transition ----------
        public sealed class Guide { public string text = ""; public double until, k, jump; }
        public static readonly Guide guide = new Guide();
        public static void guideSay(string text) { text = Lang.T(text); guide.text = text; guide.until = now() / 1000 + 1.6 + text.Length * 0.055; GuideVoice.Say(text); }

        static List<string> wrapText(string text, double maxW)
        {
            var words = text.Split(' '); var lines = new List<string>(); string line = "";
            foreach (var w in words) { string test = line.Length > 0 ? line + " " + w : w; if (ctx.measureText(test).width > maxW && line.Length > 0) { lines.Add(line); line = w; } else line = test; }
            if (line.Length > 0) lines.Add(line);
            return lines.Take(3).ToList();
        }

        /// <summary>The talking Bublinka herself: feet, a waving hand and the face.</summary>
        public static void guideBody(double x, double y, double R)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(Math.sin(t * 3) * 0.06);
            if (Painted.ball) { Painted.bubble(R, GuideVoice.Busy ? GuideVoice.Mouth : guide.jump > 0.02 || t % 7 < 1.2, 1); ctx.restore(); return; }
            foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(sd * R * 0.42, R * 0.98, R * 0.26, R * 0.14, 0, 0, Math.PI * 2); ctx.fillStyle = "#d63e34"; ctx.fill();}
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * R * 0.92, R * 0.15); ctx.rotate(sd * (0.6 + (sd > 0 ? Math.sin(t * 9) * 0.6 : 0))); ctx.beginPath(); ctx.ellipse(0, -R * 0.28, R * 0.16, R * 0.32, 0, 0, Math.PI * 2); ctx.fillStyle = "#ff5a4e"; ctx.fill(); ctx.restore(); }
            drawBuddy("#ff5a4e", "#d63e34", "circle", R, 0.5);
            ctx.restore();
        }

        public static void drawGuide(double dt)
        {
            double n = now() / 1000; bool show = n < guide.until && !Is("paint") && !Is("brandsSmall") && !Is("peek") && !((Is("cook") || Is("colors") || Is("count") || Is("letters") || Is("shop") || Is("rescue")) && ((Build)current).playing) && rewardFx == null;
            guide.k += ((show ? 1 : 0) - guide.k) * Math.min(1, dt * 9); guide.jump = Math.max(0, guide.jump - dt * 1.5);
            if (guide.k < 0.02) return;
            double fs = Math.max(22, Math.min(38, Math.min(W, H) * 0.046)), R = fs * 1.55; if (guide.text.Length > 20) fs = Math.max(20, fs * 0.8); double x = 14 + R - (1 - guide.k) * R * 4, y = TOP + R - 2 - Math.abs(Math.sin(guide.jump * Math.PI * 3)) * 14;
            guideBody(x, y, R);
            ctx.globalAlpha = guide.k;
            ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\"";
            double maxW = Math.min(W - R * 2 - 28 - fs * 1.8, fs * 13); var lines = wrapText(guide.text, maxW);
            double bw = lines.Max(l => ctx.measureText(l).width) + fs * 1.5, lh = fs * 1.25, bh = lines.Count * lh + fs * 0.9;
            double bx = x + R + 16, by = Math.max(6, y - bh / 2), ty = Math.min(y, by + bh - fs * 0.9), rr = Math.min(bh / 2, fs * 0.95);
            ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, bx, by + 5, bw, bh, rr); ctx.fill();
            foreach (var (o, c) in new[] { (3.0, "#b79ad0"), (0.0, "#fffdf7") }) { ctx.fillStyle = c; rrect(ctx, bx - o, by - o, bw + o * 2, bh + o * 2, rr + o); ctx.fill(); ctx.beginPath(); ctx.moveTo(bx + 3, ty - fs * 0.42 - o); ctx.lineTo(bx - 13 - o * 1.6, ty + 2); ctx.lineTo(bx + 3, ty + fs * 0.42 + o); ctx.fill(); }
            ctx.fillStyle = "#2b2340"; ctx.textAlign = "left"; ctx.textBaseline = "middle";
            for (int i = 0; i < lines.Count; i++) ctx.fillText(lines[i], bx + fs * 0.75, by + fs * 0.45 + (i + 0.5) * lh);
            ctx.globalAlpha = 1;
        }

        public static double iris;
        public static void drawIris(double dt)
        {
            if (iris == 0) return;
            iris = Math.min(1, iris + dt * 1.8);
            double r = (1 - Math.pow(1 - iris, 3)) * Math.hypot(W, H) * 0.55;
            ctx.beginPath(); ctx.rect(0, 0, W, H); ctx.arc(W / 2, H / 2, Math.max(1, r), 0, Math.PI * 2, true);
            ctx.fillStyle = "#8b5cf6"; ctx.fill("evenodd");
            if (iris >= 1) iris = 0;
        }

        // Gentle background music: a looping ukulele-like arpeggio over C, Am, F, G
        public static bool musicOn = true;
        static double musicAt; static int musicStep;
        static readonly double[][] CHORDS = { new[] { 261.63, 329.63, 392 }, new[] { 220, 261.63, 329.63 }, new[] { 174.61, 220, 261.63 }, new[] { 196, 246.94, 293.66 } };
        static readonly int[] ARP = { 0, 1, 2, 1, 0, 2, 1, 2 };
        static readonly double[] MELODY = { 0, 0, 523.25, 0, 587.33, 0, 659.25, 0, 0, 0, 523.25, 0, 440, 0, 0, 0, 0, 0, 440, 0, 523.25, 0, 587.33, 0, 0, 0, 493.88, 0, 392, 0, 0, 0 };
        static bool NO_MUSIC() => Is("xylo") || (Is("cook") && Cook.quiet) || (Is("phone") && Phone.quiet) || (Is("bus") && Bus.quiet);
        public static void MusicTick()
        {
            if (Music.Tick(inGame && current != null ? current.id : "", soundOn && musicOn && !(inGame && NO_MUSIC()))) return;
            var A = Synth.I;
            if (A == null || !soundOn || !musicOn || !inGame || !Application.isFocused || NO_MUSIC()) { musicAt = 0; return; }
            double ct = A.CurrentTime;
            if (musicAt == 0 || musicAt < ct) musicAt = ct + 0.1;
            while (musicAt < ct + 0.3)
            {
                var ch = CHORDS[(musicStep / 8) % 4]; double dl = musicAt - ct;
                tone(ch[ARP[musicStep % 8]] * 2, 0.5, "pluck", 0.03, 0, dl, musicStep % 2 == 0 ? -0.35 : 0.35);
                if (musicStep % 4 == 0) tone(ch[0] / 2, 0.9, "soft", 0.05, 0, dl);
                double m = MELODY[musicStep % 32]; if (m > 0) tone(m, 0.6, "bell", 0.022, 0, dl, 0.15);
                musicAt += 0.26; musicStep++;
            }
        }

        // ---------- Sticker rewards: every finished task earns a sticker for the album ----------
        public static readonly string[] STICKERS = { "🦄", "🐼", "🦋", "🌈", "🚀", "🍦", "🎂", "🐬", "🦖", "🐙", "🍉", "🌻", "🐞", "🚂", "⭐", "🎈", "🦒", "🐧", "🍓", "🏰",
            "🐢", "🦊", "🍭", "🌙", "🐳", "🎁", "🦁", "🍩", "🚁", "🐝", "🌸", "🐸", "🍄", "🦜", "🐠", "🧁", "🎠", "🛸", "🦓", "🐨" };
        public sealed class RewardFx { public string e; public double k; }
        public static RewardFx rewardFx;
        public static List<string> loadStickers()
        {
            var v = PlayerPrefs.GetString("bublinky-stickers", "");
            return v.Length == 0 ? new List<string>() : v.Split('|').Where(s => s.Length > 0).ToList();
        }
        static void saveStickers(List<string> have) { PlayerPrefs.SetString("bublinky-stickers", string.Join("|", have)); PlayerPrefs.Save(); }
        public static void reward()
        {
            var have = loadStickers(); var left = STICKERS.Where(e => !have.Contains(e)).ToList();
            string e = left.Count > 0 ? pick(left) : pick(STICKERS);
            if (!have.Contains(e)) { have.Add(e); saveStickers(have); }
            rewardFx = new RewardFx { e = e, k = -1.0 }; guide.jump = 1;
            setTimeout(() => { var fs = new[] { 784.0, 988, 1175, 1568 }; for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.8, "bell", 0.12, 0, i * 0.09, -0.45 + i * 0.3); }, 1000);
            setTimeout(() => say("Nová nálepka!", true), 2300);
        }
        public static void drawReward(double dt)
        {
            if (rewardFx == null) return;
            rewardFx.k += dt; double k = rewardFx.k;
            if (k < 0) return;
            if (k > 3.3) { rewardFx = null; return; }
            double a = k < 0.3 ? k / 0.3 : k > 2.8 ? (3.3 - k) / 0.5 : 1;
            double sc = easeBack(Math.min(1, k / 0.55)), cx = W / 2, cy = H * 0.45, R = Math.min(W, H) * 0.2;
            ctx.globalAlpha = a * 0.4; ctx.fillStyle = "#2b2340"; ctx.fillRect(0, 0, W, H);
            ctx.globalAlpha = a;
            ctx.save(); ctx.translate(cx, cy); ctx.rotate(k * 0.6); ctx.fillStyle = "rgba(255,226,110,.65)";
            for (int i = 0; i < 12; i++) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.arc(0, 0, R * 2 * sc, i * Math.PI / 6, i * Math.PI / 6 + Math.PI / 12); ctx.closePath(); ctx.fill(); }
            ctx.restore();
            ctx.beginPath(); ctx.arc(cx, cy, R * sc, 0, Math.PI * 2); ctx.fillStyle = "#fffdf7"; ctx.fill();
            ctx.lineWidth = 8; ctx.strokeStyle = "#ffc21a"; ctx.stroke();
            ctx.save(); ctx.translate(cx, cy); ctx.rotate(Math.sin(k * 4) * 0.08); emoji(rewardFx.e, 0, R * 0.04, R * 1.25 * sc); ctx.restore();
            ctx.globalAlpha = a;
            ctx.font = $"800 {Math.round(Math.max(26, R * 0.3))}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.lineWidth = 8; ctx.strokeStyle = "#2b2340"; ctx.lineJoin = "round"; ctx.strokeText("Nová nálepka!", cx, cy + R * 1.45);
            ctx.fillStyle = "#fffdf7"; ctx.fillText("Nová nálepka!", cx, cy + R * 1.45);
            ctx.globalAlpha = 1;
        }

        // ================= Games =================
        public static readonly Dictionary<string, Game> games = new Dictionary<string, Game>();
        public static Game current;
        public static bool inGame;

        public static readonly Dictionary<string, string> GAME_NAMES = new Dictionary<string, string> {
            { "bubbles", "Bublinky" }, { "animals", "Zvířátka" }, { "peek", "Kuk!" }, { "colors", "Barvičky" }, { "xylo", "Hudba" }, { "paint", "Malování" },
            { "feed", "Krmení" }, { "cars", "Autíčka" }, { "memory", "Pexeso" }, { "count", "Počítání" }, { "letters", "Písmenka" }, { "stickers", "Nálepky" }, { "shadows", "Stíny" }, { "puzzle", "Skládačka" },
            { "ride", "Veselá jízda" }, { "brandsSmall", "Značky aut" }, { "drawlearn", "Kreslení" }, { "bath", "Koupání" }, { "snowman", "Sněhulák" }, { "dress", "Oblékání" },
            { "doctor", "Doktor" }, { "wash", "Myčka" }, { "sortColors", "Uklízení" }, { "sortCats", "Třídění" }, { "cook", "Vaření" }, { "garden", "Zahrádka" }, { "dots", "Spoj tečky" }, { "phone", "Telefon" }, { "build", "Stavba" }, { "bus", "Školní autobus" }, { "shop", "Obchod" }, { "rescue", "Záchranáři" } };

        public static void Register(string name, Game g) { g.id = name; games[name] = g; }
        public static bool Is(string name) => games.TryGetValue(name, out var g) && current == g;

        public static void startGame(string name)
        {
            if (!games.ContainsKey(name)) { App.Toast("Tahle hra ještě není hotová"); return; }
            if (!Packs.Ready(name)) { Packs.Open(name); return; } Packs.opening = null; if (!Packs.complete) Debug.Log("Bublinky: opened " + name);
            particles.Clear(); ripples.Clear(); Painted.freeAnimals();
            Toon.visit++; Toon.style = name == "bus" ? "school" : name == "snowman" ? "winter" : name == "doctor" ? "pyjama" : name == "animals" ? "bare" : "day"; current = games[name]; inGame = true; iris = 0.001; guide.until = 0;
            current.enter(false);
            say(GAME_NAMES[name], true);
            tone(523.25, 0.2, "triangle", 0.18); tone(783.99, 0.3, "triangle", 0.18, 0, 0.12);
            App.OnStartGame(name);
        }
        /// <summary>A game waits for its pictures: Bublinka bounces and the bar fills. The house goes back to the menu.</summary>
        static double waitShown; static string waitFor;
        public static void drawOpening(double dt)
        {
            var g = Packs.opening; if (g == null) return; if (waitFor != g) { waitFor = g; waitShown = 0; say("Už to bude!", true); } double p = Packs.Progress(g); waitShown += (p - waitShown) * Math.min(1, dt * 5);
            drawSky(true); double r = Math.min(W, H) * 0.15, hop = Math.abs(Math.sin(t * 4)), cy = H * 0.42 - hop * r * 0.7, w = Math.min(W * 0.66, 420), h = 26 * U, x = W / 2 - w / 2, y = H * 0.42 + r * 2.2; PetArt.flat(W / 2, H * 0.42 + r * 1.45, r * (0.9 - hop * 0.25), r * 0.13, "rgba(40,70,30,.25)");
            double sq = hop < 0.2 ? (0.2 - hop) * 0.6 : 0; ctx.save(); ctx.translate(W / 2, cy + r * 1.2); ctx.scale(1 + sq, 1 - sq); ctx.translate(0, -r * 1.2); if (Painted.ball) Painted.bubble(r, true, 1); else drawBuddy(KINDS[0], "circle", r, 0); ctx.restore();
            Scenes.box(x - 5, y - 5, w + 10, h + 10, h / 2 + 5, "#ffffff"); Scenes.box(x, y, w, h, h / 2, "#d9e6f7"); Scenes.box(x, y, Math.max(h, w * waitShown), h, h / 2, "#ff8a2a"); Scenes.box(x + h * 0.4, y + h * 0.18, Math.max(1, Math.max(h, w * waitShown) - h * 0.8), h * 0.2, h * 0.1, "rgba(255,255,255,.5)");
            for (int i = 0; i < 6; i++) { double k = (t * 0.16 + i / 6.0) % 1, q = 9 + i % 3 * 6; ctx.beginPath(); ctx.arc(W * ((i * 0.37 + 0.12) % 1) + Math.sin(t + i) * 12, H * (1.05 - k * 1.1), q, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "rgba(255,255,255,.85)"; ctx.stroke(); }
            double hx = 36, hy = TOP > 40 ? TOP - 20 : 34; PetArt.flat(hx, hy, 23, 23, "#ffffff"); PetArt.flat(hx, hy, 20, 20, "#ff8a2a"); Scenes.poly("#ffffff", 0, hx - 12, hy, hx, hy - 11, hx + 12, hy); Scenes.box(hx - 8, hy - 1, 16, 11, 2, "#ffffff");
            if (Packs.Ready(g)) startGame(g);
        }
        public static bool openingDown(double x, double y) { if (Packs.opening == null) return false; if (x < 72 && y < Math.max(74, TOP + 20)) Packs.opening = null; else { popSound(500 + Math.random() * 300); burst(x, y, pick(KINDS).color, 10, 200); } return true; }
        public static void goHome()
        {
            if (inGame && current != null) current.leave(); Toon.style = "day"; Painted.freeAnimals();
            inGame = false;
            particles.Clear(); ripples.Clear();
            current = games["bubbles"]; current.enter(true);
            tone(783.99, 0.2, "triangle", 0.15); tone(523.25, 0.3, "triangle", 0.15, 0, 0.12);
            App.OnGoHome();
        }

        // ---------- Drawn art (animals, food, vehicles) ----------
        public static readonly Dictionary<string, string> ART_BY_EMOJI = new Dictionary<string, string> {
            { "🐄", "Kravička" }, { "🐷", "Prasátko" }, { "🐑", "Ovečka" }, { "🐐", "Kozička" }, { "🐔", "Slepička" }, { "🐴", "Koník" }, { "🐶", "Pejsek" }, { "🐱", "Kočička" },
            { "🦆", "Kachnička" }, { "🐰", "Zajíček" }, { "🦉", "Sova" }, { "🐻", "Medvídek" }, { "🦔", "Ježek" }, { "🐿️", "Veverka" }, { "🦊", "Liška" }, { "🐺", "Vlk" }, { "🐝", "Včelka" },
            { "🐭", "Myška" }, { "🐘", "Slon" }, { "🦁", "Lev" }, { "🐵", "Opička" }, { "🦒", "Žirafa" }, { "🦓", "Zebra" }, { "🐯", "Tygr" }, { "🦛", "Hroch" }, { "🐊", "Krokodýl" },
            { "🐟", "Rybička" }, { "🐸", "Žabka" }, { "🐙", "Chobotnice" }, { "🐳", "Velryba" }, { "🐢", "Želva" }, { "🦀", "Krab" }, { "🐧", "Tučňák" }, { "🐬", "Delfín" },
            { "🐼", "Panda" }, { "🦋", "Motýlek" }, { "🐞", "Beruška" }, { "🐥", "Kuřátko" }, { "🦕", "Dinosaurus" } };

        public static Game drawlearn => games.TryGetValue("drawlearn", out var g) ? g : null;

        /// <summary>A drawn animal for an emoji, falling back to the emoji sticker.</summary>
        public static void animalArt(string e, double x, double y, double size)
        {
            if (Toon.Has(e) && !Ctx.lineArt) { Toon.face(e, x, y, size); return; }
            if (ART_BY_EMOJI.TryGetValue(e, out var n) && drawlearn != null && drawlearn.art(n, x, y, size)) return;
            emoji(e, x, y, size * 0.85);
        }
    }
}
