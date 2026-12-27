using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Everything drawn for the cooking games: food, tools, kitchens and the street with houses. Soft colour areas, no outlines.</summary>
    public static class CookArt
    {
        const double TAU = Math.PI * 2;
        static string dk(string c, double k = 0.18) => Toon.deep(c, k);
        static string lt(string c, double k = 0.3) => shade(c, k);
        /// <summary>A round thing lit from the top left.</summary>
        static void O(double x, double y, double rx, double ry, string c, double rot = 0) => ball(x, y, rx, ry, lt(c, 0.4), c, dk(c, 0.2), rot);
        static void shine(double x, double y, double rx, double ry, double a = 0.55, double rot = -0.5) => flat(x, y, rx, ry, "rgba(255,255,255," + a.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")", rot);
        static void ring(double x, double y, double rx, double ry, double w, string c) { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, 0, 0, TAU); ctx.lineWidth = w; ctx.strokeStyle = c; ctx.stroke(); }
        static void curve(string c, double w, double x0, double y0, double cx, double cy, double x1, double y1) { ctx.beginPath(); ctx.moveTo(x0, y0); ctx.quadraticCurveTo(cx, cy, x1, y1); ctx.lineWidth = w; ctx.lineCap = "round"; ctx.strokeStyle = c; ctx.stroke(); }
        public static void face(double x, double y, double s) { foreach (var sd in new[] { -1, 1 }) { flat(x + sd * 14 * s, y, 5 * s, 6.6 * s, "#2a1a3a"); flat(x + sd * 14 * s + 1.7 * s, y - 2.4 * s, 2.1 * s, 2.4 * s, "#ffffff"); flat(x + sd * 25 * s, y + 9 * s, 6 * s, 4 * s, "rgba(255,95,130,.45)"); } ctx.beginPath(); ctx.arc(x, y + 6 * s, 8 * s, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); }

        // ---------- food in a box of 100 units ----------
        /// <summary>What is poured: the stream has this colour and the packet goes back to the shelf.</summary>
        public static readonly Dictionary<string, string> POUR = new Dictionary<string, string> { { "flour", "#fffaf0" }, { "sugar", "#ffffff" }, { "salt", "#ffffff" }, { "water", "#7fd0ff" }, { "oil", "#ffd23f" }, { "🥛", "#ffffff" }, { "cocoa", "#8a5230" }, { "p_red", "#ff4b5e" }, { "p_yellow", "#ffd12e" }, { "p_blue", "#3d8bff" }, { "p_white", "#ffffff" }, { "p_pink", "#ff8fc8" }, { "p_green", "#4fd06a" } };
        public static void food(string id, double x, double y, double s)
        {
            if (id.Length > 1 && char.IsSurrogate(id[0])) { foodArt(id, x, y, s); return; }
            double k = Math.max(0.5, Math.ceil(s / 100 * 2) / 2); ctx.save(); ctx.translate(x, y); ctx.scale(s / 100, s / 100); Build.put(Build.pic("cf" + id, 104, 104, k, () => paint(id)), 0, 0, 104, 104); ctx.restore();
        }
        static void bag(string label) { vbox(-31, -34, 62, 80, 10, "#fff8ea", "#ecd9b4"); shape("#f7e8c8", -31, -26, -25, -44, 25, -44, 31, -26); for (int i = -2; i <= 2; i++) line("rgba(160,120,60,.25)", 2, i * 11, -42, i * 12, -28); box(-24, -14, 48, 46, 10, label); shine(-22, 8, 3, 26, 0.6, 0); }
        static void bottle(string c)
        {   // a round flask with a glowing drink
            box(-10, -42, 20, 30, 6, "#d9ecfa"); box(-12, -48, 24, 12, 5, "#b87a45"); O(0, 14, 34, 34, "#d9ecfa"); flat(0, 16, 29, 29, c); flat(0, 4, 26, 9, lt(c, 0.45)); box(-6, -22, 12, 22, 3, lt(c, 0.2)); foreach (var (u, v, r) in new[] { (-10.0, 22.0, 4.0), (8.0, 28.0, 3.0), (12.0, 14.0, 5.0) }) flat(u, v, r, r, "rgba(255,255,255,.5)"); shine(-18, 2, 5, 12);
        }
        static void paint(string id)
        {
            if (id.StartsWith("p_")) { bottle(id == "p_white" ? "#fff6fb" : POUR[id]); return; }
            switch (id)
            {
                case "flour": bag("#ffd66b"); line("#a8762a", 3, 0, 26, 0, -4); for (int i = 0; i < 3; i++) foreach (var sd in new[] { -1, 1 }) flat(sd * 6, -4 + i * 8, 6, 3, "#c98a2c", sd * -0.7); break;
                case "sugar": bag("#ff9dc4"); box(-13, -2, 18, 18, 4, "#ffffff"); box(-3, 8, 18, 18, 4, "#fff0f6"); break;
                case "salt": vbox(-25, -22, 50, 68, 13, "#e4eefc", "#a9c2e6"); box(-20, -38, 40, 24, 11, "#5b86d6"); foreach (var u in new[] { -9, 0, 9 }) flat(u, -30, 2.6, 2.6, "#ffffff"); box(-15, 0, 30, 26, 7, "#5b86d6"); flat(0, 13, 7, 7, "#ffffff"); break;
                case "water": case "oil":
                    { string c = POUR[id]; if (id == "water") { ring(30, 4, 14, 18, 7, "#cfe6f6"); vbox(-30, -34, 58, 78, 12, "#eaf7ff", "#c5e2f5"); vbox(-25, -12, 48, 51, 9, lt(c, 0.4), c); flat(-1, -12, 24, 6, lt(c, 0.6)); shine(-18, 8, 4, 20, 0.7, 0); shape("#eaf7ff", -30, -34, -40, -38, -30, -20); } else { box(-9, -46, 18, 22, 5, "#7aa644"); vbox(-22, -28, 44, 74, 14, "#ffe88a", "#f0b81e"); box(-15, -4, 30, 28, 7, "#fff8e2"); O(0, 10, 7, 9, "#7aa644"); shine(-15, -8, 3, 14, 0.7, 0); } break; }
                case "cocoa": vbox(-28, -28, 56, 70, 9, "#a5673f", "#7a4526"); box(-31, -40, 62, 16, 7, "#ffd23f"); O(0, 8, 17, 12, "#5a2f1a", -0.5); curve("#c98a5a", 2.5, -12, 14, 0, 4, 12, 2); break;
                case "butter": flat(0, 28, 46, 11, "#e3eefa"); shape("#e8b92e", -34, 0, 34, 0, 34, 26, -34, 26); vbox(-34, -8, 68, 30, 7, "#fff0a0", "#ffd84a"); box(12, -8, 22, 30, 6, "#ffe88a"); shine(-16, -1, 12, 3, 0.6, 0); break;
                case "egg": O(0, 4, 29, 37, "#ffe6cc"); shine(-10, -12, 6, 10); break;
                case "shell": ctx.beginPath(); ctx.moveTo(-29, 0); ctx.quadraticCurveTo(-26, 38, 0, 38); ctx.quadraticCurveTo(26, 38, 29, 0); ctx.lineTo(18, -9); ctx.lineTo(9, 2); ctx.lineTo(0, -9); ctx.lineTo(-10, 2); ctx.lineTo(-19, -9); ctx.closePath(); ctx.fillStyle = "#ffdcb8"; ctx.fill(); shine(-14, 14, 4, 9); break;
                case "yolk": O(0, 0, 40, 34, "#ffffff"); O(0, -4, 21, 19, "#ffb81e"); shine(-7, -11, 5, 3); break;
                // vegetables
                case "mushroom": case "s_mushroom": vbox(-13, -6, 26, 46, 11, "#fff6e6", "#ead6b8"); ctx.beginPath(); ctx.moveTo(-42, 2); ctx.bezierCurveTo(-44, -52, 44, -52, 42, 2); ctx.quadraticCurveTo(0, 16, -42, 2); ctx.closePath(); ctx.fillStyle = id == "mushroom" ? "#d8a878" : "#f3e0c4"; ctx.fill(); if (id == "mushroom") shine(-16, -24, 10, 5); else { curve("#c9a57c", 5, -30, 2, 0, 12, 30, 2); } break;
                case "pepper": case "s_pepper":
                    if (id == "pepper") { box(-5, -46, 10, 20, 4, "#4aa53c"); foreach (var u in new[] { -18, 18 }) O(u, 6, 24, 36, "#ff4b3e"); O(0, 8, 20, 36, "#ff5a48"); flat(0, -26, 17, 6, "#4aa53c"); shine(-22, -8, 5, 12, 0.55, 0.2); }
                    else { foreach (var (rr, c) in new[] { (1.0, "#e2372e"), (0.86, "#ff6a55"), (0.66, "#ffe6cf") }) { ctx.beginPath(); for (int i = 0; i <= 48; i++) { double a = i * TAU / 48, r = (36 + 6 * Math.cos(a * 4)) * rr; if (i == 0) ctx.moveTo(r, 0); else ctx.lineTo(Math.cos(a) * r, Math.sin(a) * r); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } foreach (var (u, v) in new[] { (-6.0, -4.0), (7.0, 2.0), (-2.0, 8.0) }) flat(u, v, 3.4, 2.4, "#ffd98a"); } break;
                case "cucumber": ctx.save(); ctx.rotate(-0.6); vbox(-46, -17, 92, 34, 17, "#7fd05a", "#3a9a42"); for (int i = 0; i < 5; i++) flat(-30 + i * 15, -2 + i % 2 * 7, 2.6, 1.8, "#c8f0a0"); shine(-8, -9, 26, 3.5, 0.45, 0); ctx.restore(); break;
                case "s_cucumber": O(0, 0, 38, 38, "#3f9e46"); flat(0, 0, 33, 33, "#d9f5b4"); flat(0, 0, 22, 22, "#eefad2"); for (int i = 0; i < 8; i++) { double a = i * TAU / 8; flat(Math.cos(a) * 15, Math.sin(a) * 15, 4.6, 2.2, "#b4dc84", a); } break;
                case "s_tomato": O(0, 0, 38, 38, "#f0402e"); flat(0, 0, 33, 33, "#ff7058"); for (int i = 0; i < 6; i++) { double a = i * TAU / 6 + 0.3; flat(Math.cos(a) * 18, Math.sin(a) * 18, 10, 7, "#ffb08a", a); flat(Math.cos(a) * 18, Math.sin(a) * 18, 3, 2, "#ffe9a8", a); } flat(0, 0, 6, 6, "#ffd6c0"); break;
                case "onion": curve("#7fbf4a", 6, 0, -28, -4, -44, -12, -48); curve("#7fbf4a", 6, 0, -28, 4, -44, 10, -48); O(0, 6, 38, 34, "#c86aa8"); curve("rgba(255,255,255,.4)", 3, -8, -24, -30, 6, -8, 36); curve("rgba(255,255,255,.4)", 3, 8, -24, 30, 6, 8, 36); shine(-18, -8, 5, 9); break;
                case "s_onion": ring(0, 0, 34, 34, 7, "#c86aa8"); ring(0, 0, 28, 28, 6, "#fbe6f4"); ring(0, 0, 17, 17, 6, "#f3cfe6"); break;
                case "potato": O(0, 4, 42, 32, "#d9a05a", -0.2); foreach (var (u, v) in new[] { (-18.0, -4.0), (8.0, 14.0), (20.0, -8.0), (-6.0, 16.0) }) flat(u, v, 3.4, 2.2, "#a8702f"); shine(-16, -12, 9, 4); break;
                case "pumpkin": box(-6, -44, 12, 20, 4, "#6aa53c"); foreach (var u in new[] { -26, 26 }) O(u, 6, 22, 32, "#f58a1f"); foreach (var u in new[] { -12, 12 }) O(u, 6, 20, 35, "#ff9d2e"); shine(-22, -6, 4, 11); break;
                case "peas": ctx.save(); ctx.rotate(-0.4); ctx.beginPath(); ctx.moveTo(-46, 0); ctx.quadraticCurveTo(0, -36, 46, 0); ctx.quadraticCurveTo(0, 36, -46, 0); ctx.closePath(); ctx.fillStyle = "#4fb04a"; ctx.fill(); for (int i = -2; i <= 2; i++) O(i * 14, 0, 9 - Math.abs(i), 9 - Math.abs(i), "#a4e25c"); ctx.restore(); break;
                case "olive": O(0, 0, 30, 30, "#4a4a5e"); flat(0, 0, 13, 13, "#f7d9a0"); flat(0, 0, 9, 9, "#ff7a55"); break;
                case "salami": O(0, 0, 40, 40, "#d8402e"); flat(0, 0, 35, 35, "#ef6a50"); for (int i = 0; i < 9; i++) flat(Math.cos(i * 2.4) * (8 + i * 2.4), Math.sin(i * 2.4) * (8 + i * 2.4), 3.6, 3, "#ffc9b4"); break;
                case "ham": ctx.save(); ctx.rotate(0.3); box(-34, -26, 68, 52, 18, "#ef7f94"); box(-29, -21, 58, 42, 14, "#ffb0bd"); shine(-8, -8, 12, 4, 0.5, 0); ctx.restore(); break;
                case "basil": foreach (var (r, q) in new[] { (-0.9, 0.9), (0.9, 0.9), (0.0, 1.1) }) { ctx.save(); ctx.translate(0, 18); ctx.rotate(r); Toon.leaf(0, 0, 15 * q, 48 * q, 0, "#46b550", 0.4); line("#8fe07c", 2.4, 0, -4, 0, -34 * q); ctx.restore(); } break;
                case "cheese": for (int i = 0; i < 14; i++) { double a = i * 2.4, r = 4 + i * 2; ctx.save(); ctx.translate(Math.cos(a) * r, Math.sin(a) * r * 0.8); ctx.rotate(i * 1.3); box(-15, -4, 30, 8, 4, i % 2 == 0 ? "#ffd84a" : "#ffe98f"); ctx.restore(); } break;
                case "pineapple": ctx.beginPath(); ctx.arc(0, -26, 60, 0.28 * Math.PI, 0.72 * Math.PI); ctx.lineTo(-13, -14); ctx.arc(0, -26, 18, 0.72 * Math.PI, 0.28 * Math.PI, true); ctx.closePath(); ctx.fillStyle = "#ffd23f"; ctx.fill(); ctx.lineWidth = 6; ctx.lineJoin = "round"; ctx.strokeStyle = "#f2b01e"; ctx.stroke(); foreach (var (u, v) in new[] { (-14.0, 14.0), (0.0, 6.0), (14.0, 14.0), (0.0, 24.0) }) line("#f2b01e", 3, u - 3, v - 5, u + 3, v + 5); break;
                // sweet things
                case "cream": for (int i = 0; i < 4; i++) { flat(0, 26 - i * 17, 40 - i * 10, 18 - i * 3, "#e8c9b0"); O(0, 24 - i * 17, 38 - i * 10, 17 - i * 3, "#fff6ea"); }; shine(-14, 14, 9, 4); break;
                case "choco": for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) { box(-32 + i * 32, -32 + j * 32, 32, 32, 6, "#5e3018"); box(-29 + i * 32, -30 + j * 32, 26, 24, 5, "#8a4d2a"); shine(-20 + i * 32, -24 + j * 32, 7, 2.5, 0.35, 0); } break;
                case "sugarstar": starPath(0, 2, 34); ctx.lineJoin = "round"; ctx.lineWidth = 14; ctx.fillStyle = ctx.strokeStyle = "#ffc21a"; ctx.stroke(); ctx.fill(); starPath(-1, 0, 24); ctx.fillStyle = "#ffe27a"; ctx.fill(); break;
                case "heart": path("heart", 0.36); ctx.fillStyle = "#ff4f8b"; ctx.fill(); shine(-15, -12, 8, 5); break;
                case "s_kiwi": O(0, 0, 38, 38, "#9a6b3c"); flat(0, 0, 34, 34, "#8fd84a"); flat(0, 0, 25, 25, "#a8e860"); flat(0, 0, 9, 11, "#f6ffd8"); for (int i = 0; i < 12; i++) { double a = i * TAU / 12; flat(Math.cos(a) * 17, Math.sin(a) * 17, 3.4, 1.7, "#2f3a28", a); } break;
                case "s_banana": O(0, 0, 34, 34, "#f5d24a"); flat(0, 0, 29, 29, "#fff3c0"); for (int i = 0; i < 3; i++) { double a = i * TAU / 3; flat(Math.cos(a) * 8, Math.sin(a) * 8, 4.5, 2, "#c9a24a", a); } break;
                case "sprinkles": for (int i = 0; i < 11; i++) { double a = i * 2.4, r = 6 + i * 3; ctx.save(); ctx.translate(Math.cos(a) * r, Math.sin(a) * r); ctx.rotate(i * 1.7); box(-9, -3.6, 18, 7.2, 3.6, KINDS[i % 6].color); ctx.restore(); } break;
                case "wafer": ctx.save(); ctx.rotate(0.35); box(-11, -46, 22, 92, 7, "#c98a48"); box(-8, -44, 16, 86, 5, "#f0bd78"); for (int i = 0; i < 6; i++) line("#d39a55", 3, -8, -34 + i * 14, 8, -26 + i * 14); ctx.restore(); break;
                case "eyes": foreach (var sd in new[] { -1, 1 }) { O(sd * 21, 0, 19, 19, "#ffffff"); flat(sd * 19, 2, 11, 12, "#2a1a3a"); flat(sd * 19 + 4, -3, 4, 4.5, "#ffffff"); } break;
                case "smile": ctx.beginPath(); ctx.arc(0, -8, 26, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); flat(0, 9, 13, 7, "#ff7e9a"); break;
                // magic
                case "feather": ctx.save(); ctx.rotate(0.6); Toon.leaf(0, 40, 17, 84, 0, "#8fd8ff", 0.25); line("#ffffff", 3, 0, 46, 0, -32); for (int i = 0; i < 4; i++) { line("rgba(255,255,255,.7)", 2, 0, 24 - i * 14, 11, 14 - i * 14); line("rgba(255,255,255,.7)", 2, 0, 24 - i * 14, -11, 14 - i * 14); } ctx.restore(); break;
                case "soapy": foreach (var (u, v, r) in new[] { (-14.0, 10.0, 26.0), (22.0, -4.0, 19.0), (0.0, -28.0, 14.0) }) BuildArt.bubble(u, v, r); break;
                case "rainbow": BuildArt.rainbow(0, 26, 44, 1); foreach (var sd in new[] { -1, 1 }) { flat(sd * 32, 27, 17, 11, "#ffffff"); flat(sd * 24, 21, 11, 10, "#ffffff"); } break;
                case "toadstool": vbox(-13, -4, 26, 44, 11, "#fff6e6", "#ead6b8"); ctx.beginPath(); ctx.moveTo(-44, 4); ctx.bezierCurveTo(-46, -56, 46, -56, 44, 4); ctx.quadraticCurveTo(0, 18, -44, 4); ctx.closePath(); ctx.fillStyle = "#ff4b4b"; ctx.fill(); foreach (var (u, v, r) in new[] { (-20.0, -12.0, 8.0), (4.0, -28.0, 9.0), (24.0, -8.0, 7.0), (2.0, -4.0, 5.0) }) flat(u, v, r, r * 0.85, "#ffffff"); break;
                case "bean": ctx.save(); ctx.rotate(-0.5); O(0, 0, 40, 23, "#58c46a"); flat(0, 17, 14, 9, "rgba(255,255,255,.35)"); shine(-14, -8, 9, 4); ctx.restore(); break;
                case "clover": foreach (var a in new[] { 0.0, 1.57, 3.14, 4.71 }) { ctx.save(); ctx.rotate(a + 0.78); O(-9, -22, 13, 14, "#3cb85c"); O(9, -22, 13, 14, "#3cb85c"); ctx.restore(); } curve("#2f9a48", 5, 0, 0, 6, 26, 18, 40); break;
                // tools, for the picture in the bubble
                case "whisk": ctx.save(); ctx.rotate(0.5); whisk(0, 40, 0.75); ctx.restore(); break;
                case "spoon": ctx.save(); ctx.rotate(0.5); spoon(0, 36, 0.8, null); ctx.restore(); break;
                case "pin": ctx.save(); ctx.rotate(-0.6); pin(0, 0, 0.36); ctx.restore(); break;
                case "cutter": cutter(0, 0, 0.9, 0); break;
                case "knife": ctx.save(); ctx.rotate(0.5); knife(4, 30, 0.55); ctx.restore(); break;
                case "peeler": ctx.save(); ctx.rotate(0.5); peeler(0, 0, 0.85); ctx.restore(); break;
                case "flame": flame(0, 40, 80); break;
                case "flake": flake(0, 0, 40); break;
                case "pan": box(20, -7, 32, 14, 7, "#5b4a55"); O(-10, 0, 36, 36, "#53607e"); flat(-10, 0, 28, 28, "#3c4660"); flat(-10, 0, 17, 17, "#ffd98a"); break;
                case "jug": food("water", 0, 0, 100); break;
                case "s_carrot": O(0, 0, 36, 36, "#f07f1f"); flat(0, 0, 31, 31, "#ffa03a"); flat(0, 0, 13, 13, "#ffc46a"); for (int i = 0; i < 8; i++) { double a = i * TAU / 8; line("#ffc46a", 2.5, Math.cos(a) * 15, Math.sin(a) * 15, Math.cos(a) * 25, Math.sin(a) * 25); } break;
                case "chip": ctx.save(); ctx.rotate(0.5); box(-10, -44, 22, 88, 5, "#e8c860"); box(-10, -44, 17, 88, 5, "#fff0b0"); ctx.restore(); break;
                case "crouton": ctx.save(); ctx.rotate(0.3); box(-26, -20, 52, 46, 10, "#c8803a"); box(-26, -26, 52, 44, 10, "#f5c47c"); foreach (var (u, v) in new[] { (-10.0, -10.0), (10.0, -2.0), (-4.0, 8.0) }) flat(u, v, 4, 3, "#d99a50"); ctx.restore(); break;
                case "noodle": curve("#f0c050", 13, -36, 12, -18, -34, 0, 4); curve("#f0c050", 13, 0, 4, 18, 36, 36, -10); curve("#ffe08a", 7, -36, 12, -18, -34, 0, 4); curve("#ffe08a", 7, 0, 4, 18, 36, 36, -10); break;
            }
        }

        // ---------- tools ----------
        public static void whisk(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); foreach (var u in new[] { -20.0, -8.0, 8.0, 20.0 }) { ctx.beginPath(); ctx.moveTo(0, -58); ctx.bezierCurveTo(u * 1.6, -36, u * 1.5, 0, 0, 2); ctx.lineWidth = 4; ctx.strokeStyle = u < 0 ? "#dfe8f5" : "#aab8d2"; ctx.stroke(); } vbox(-8, -132, 16, 78, 8, "#ff8a6b", "#e2482f"); shine(-3, -106, 2, 16, 0.6, 0); ctx.restore(); }
        public static void spoon(double x, double y, double s, string filled) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); vbox(-6, -128, 12, 112, 6, "#eebf82", "#c98a48"); O(0, -4, 21, 26, "#d9a05a"); flat(0, -4, 15, 19, filled ?? "#b87a3c"); ctx.restore(); }
        public static void pin(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(4, 30, 120, 12, "rgba(60,30,10,.18)"); foreach (var sd in new[] { -1, 1 }) vbox(sd * 122 - 24, -11, 48, 22, 11, "#ff8a6b", "#d9402e"); vbox(-106, -26, 212, 52, 20, "#ffe0b0", "#e8b06a", "#c98a48"); shine(-20, -13, 70, 4, 0.55, 0); ctx.restore(); }
        public static void cutter(double x, double y, double s, double a) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); line("#ff6b4a", 13, 8, -8, 34, -38); line("#ff9d80", 5, 10, -12, 32, -38); O(0, 0, 22, 22, "#dfe8f5"); ctx.save(); ctx.rotate(a); for (int i = 0; i < 4; i++) { ctx.rotate(Math.PI / 2); flat(12, 0, 3.4, 3.4, "#a9b7d6"); } ctx.restore(); flat(0, 0, 6, 6, "#ff6b4a"); ctx.restore(); }
        public static void knife(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.beginPath(); ctx.moveTo(-10, 0); ctx.lineTo(-10, -88); ctx.lineTo(16, -88); ctx.quadraticCurveTo(20, -20, -10, 0); ctx.closePath(); ctx.fillStyle = lin(-10, 0, 18, 0, "#ffffff", "#dbe5f3", "#a9b7d6"); ctx.fill(); vbox(-12, -144, 26, 60, 10, "#6fc4f2", "#2f7dd0"); flat(1, -126, 3, 3, "#ffffff"); flat(1, -104, 3, 3, "#ffffff"); ctx.restore(); }
        public static void peeler(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); box(-26, -7, 52, 12, 6, "#dfe8f5"); box(-20, -3, 40, 4, 2, "#8794b4"); line("#a9b7d6", 6, -24, -4, -10, -24, 10, -24, 24, -4); vbox(-8, -84, 16, 62, 8, "#7ee08c", "#2fa85a"); ctx.restore(); }
        public static void flame(double x, double y, double h, bool eyes = true)
        {
            void drop(string c, double k) { double w = h * 0.42 * k, q = h * k; ctx.beginPath(); ctx.moveTo(x + w * 0.1, y - q); ctx.bezierCurveTo(x + w * 0.3, y - q * 0.7, x + w, y - q * 0.55, x + w, y - q * 0.28); ctx.bezierCurveTo(x + w, y + q * 0.04, x - w, y + q * 0.04, x - w, y - q * 0.28); ctx.bezierCurveTo(x - w, y - q * 0.5, x - w * 0.25, y - q * 0.55, x + w * 0.1, y - q); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
            drop("#ff6a1f", 1); drop("#ffa52a", 0.78); drop("#ffe45c", 0.5); if (eyes) face(x, y - h * 0.3, h * 0.0085);
        }
        public static void flake(double x, double y, double r) { for (int i = 0; i < 6; i++) { double a = i * TAU / 6, c = Math.cos(a), s = Math.sin(a); line("#7fcfff", r * 0.2, x, y, x + c * r, y + s * r); foreach (var sd in new[] { -1, 1 }) line("#7fcfff", r * 0.14, x + c * r * 0.6, y + s * r * 0.6, x + Math.cos(a + sd * 0.5) * r * 0.95, y + Math.sin(a + sd * 0.5) * r * 0.95); } flat(x, y, r * 0.42, r * 0.42, "#c4ecff"); face(x, y - r * 0.03, r * 0.012); }

        // ---------- shapes that are cut out: points about 100 units from the middle ----------
        static readonly Dictionary<string, List<(double x, double y)>> outlines = new Dictionary<string, List<(double, double)>>();
        static List<(double x, double y)> smooth(List<(double x, double y)> p, int n) { for (int q = 0; q < n; q++) { var o = new List<(double, double)>(); for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; o.Add((a.x * 0.75 + b.x * 0.25, a.y * 0.75 + b.y * 0.25)); o.Add((a.x * 0.25 + b.x * 0.75, a.y * 0.25 + b.y * 0.75)); } p = o; } return p; }
        static List<(double x, double y)> round(params (double x, double y, double r)[] cs)
        {   // the outer edge of several circles, seen from the middle
            var p = new List<(double, double)>(); for (int i = 0; i < 120; i++) { double a = -Math.PI / 2 + i * TAU / 120, c = Math.cos(a), s = Math.sin(a), best = 10; foreach (var q in cs) { double b = c * q.x + s * q.y, d = b * b - (q.x * q.x + q.y * q.y - q.r * q.r); if (d >= 0) best = Math.max(best, b + Math.sqrt(d)); } p.Add((c * best, s * best)); } return p;
        }
        public static List<(double x, double y)> outline(string shape)
        {
            if (outlines.TryGetValue(shape, out var p)) return p; p = new List<(double x, double y)>();
            switch (shape)
            {
                case "heart": for (int i = 0; i < 96; i++) { double a = i * TAU / 96, s = Math.sin(a); p.Add((s * s * s * 112, -(13 * Math.cos(a) - 5 * Math.cos(2 * a) - 2 * Math.cos(3 * a) - Math.cos(4 * a)) * 7 - 6)); } break;
                case "star": for (int i = 0; i < 10; i++) { double a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 == 0 ? 132 : 78; p.Add((Math.cos(a) * r, Math.sin(a) * r + 6)); } p = smooth(p, 3); break;
                case "cat": p = round((0, 12, 100)); for (int i = 0; i < p.Count; i++) { double a = Math.atan2(p[i].y, p[i].x); foreach (var e in new[] { -0.98, -2.16 }) { double d = Math.abs(a - e); if (d < 0.36) { double k = 1 + (1 - d / 0.36) * 0.62; p[i] = (p[i].x * k, p[i].y * k); } } } p = smooth(p, 1); break;
                case "bear": p = smooth(round((0, 14, 98), (-72, -66, 40), (72, -66, 40)), 1); break;
                case "flower": { var c = new (double, double, double)[7]; for (int i = 0; i < 6; i++) c[i] = (Math.cos(i * TAU / 6) * 66, Math.sin(i * TAU / 6) * 66, 46); c[6] = (0, 0, 70); p = smooth(round(c), 1); break; }
                case "fish": for (int i = 0; i <= 60; i++) { double a = Math.PI * 0.88 - i / 60.0 * Math.PI * 1.76; p.Add((18 + Math.cos(a) * 104, -Math.sin(a) * 74)); } p.Reverse(); p.Add((-128, 62)); p.Add((-112, 0)); p.Add((-128, -62)); p = smooth(p, 2); break;
                case "rocket": p = smooth(new List<(double, double)> { (0, -140), (46, -80), (52, 30), (84, 78), (84, 112), (34, 92), (-34, 92), (-84, 112), (-84, 78), (-52, 30), (-46, -80) }, 3); break;
                default: p = round((0, 0, 112)); break;
            }
            return outlines[shape] = p;
        }
        /// <summary>The outline as the current path, k times as big.</summary>
        public static void path(string shape, double k = 1, double dx = 0, double dy = 0) { var p = outline(shape); ctx.beginPath(); for (int i = 0; i < p.Count; i++) if (i == 0) ctx.moveTo(p[0].x * k + dx, p[0].y * k + dy); else ctx.lineTo(p[i].x * k + dx, p[i].y * k + dy); ctx.closePath(); }
        public static bool inside(string shape, double x, double y, double k = 1) { var p = outline(shape); bool r = false; for (int i = 0, j = p.Count - 1; i < p.Count; j = i++) { double yi = p[i].y * k, yj = p[j].y * k; if (yi > y != yj > y && x < (p[j].x * k - p[i].x * k) * (y - yi) / (yj - yi) + p[i].x * k) r = !r; } return r; }

        // ---------- vegetables lying on the board, 220 x 130 ----------
        public static void whole(string id, bool peeled = false)
        {
            switch (id)
            {
                case "carrot": { string c = peeled ? "#ffb04a" : "#f07f1f"; if (!peeled) foreach (var (r, l) in new[] { (-0.5, 40.0), (0.0, 48.0), (0.5, 40.0) }) { ctx.save(); ctx.translate(66, 0); ctx.rotate(Math.PI / 2 + r); Toon.leaf(0, 0, 9, l, 0, "#4fb04a", 0.4); ctx.restore(); } ctx.beginPath(); ctx.moveTo(70, -36); ctx.bezierCurveTo(88, -20, 88, 20, 70, 36); ctx.bezierCurveTo(10, 36, -60, 14, -104, 2); ctx.bezierCurveTo(-60, -20, 10, -40, 70, -36); ctx.closePath(); ctx.fillStyle = lin(0, -38, 0, 38, lt(c, 0.35), c, dk(c, 0.15)); ctx.fill(); if (!peeled) for (int i = 0; i < 4; i++) curve("rgba(150,60,0,.35)", 3, 50 - i * 32, -26 + i * 5, 56 - i * 32, -12, 52 - i * 32, -4); shine(20, -20, 34, 5, 0.45, 0.06); break; }
                case "cucumber": { string c = peeled ? "#d9f5b4" : "#4fae46"; ctx.beginPath(); rrect(ctx, -104, -34, 208, 68, 34); ctx.fillStyle = lin(0, -34, 0, 34, lt(c, 0.35), c, dk(c, 0.15)); ctx.fill(); if (!peeled) for (int i = 0; i < 12; i++) flat(-84 + i * 15, -14 + i * 7 % 30, 4, 2.6, "#a4dc70"); shine(-10, -21, 60, 5, 0.45, 0); break; }
                case "tomato": O(0, 4, 74, 62, "#ff4b32"); foreach (var a in new[] { -1.2, -0.6, 0.0, 0.6, 1.2 }) { ctx.save(); ctx.translate(0, -48); ctx.rotate(a * 1.3); Toon.leaf(0, 0, 7, 28, 0, "#4aa53c", 0.2); ctx.restore(); } shine(-34, -20, 11, 18); break;
                case "pepper": box(76, -8, 30, 16, 7, "#4aa53c"); foreach (var v in new[] { -26, 26 }) O(4, v, 78, 34, "#ffb21f"); O(4, 0, 82, 30, "#ffc83a"); flat(76, 0, 9, 24, "#4aa53c"); shine(-20, -34, 26, 6, 0.6, 0); break;
                case "mushroom": vbox(-90, -22, 90, 44, 20, "#fff6e6", "#ead6b8"); ctx.beginPath(); ctx.moveTo(-6, -58); ctx.bezierCurveTo(100, -66, 100, 66, -6, 58); ctx.quadraticCurveTo(-28, 0, -6, -58); ctx.closePath(); ctx.fillStyle = lin(0, -60, 0, 60, "#ecc698", "#c48a55"); ctx.fill(); shine(36, -26, 16, 8); break;
                case "onion": O(-4, 0, 70, 56, "#c86aa8"); curve("#7fbf4a", 10, 62, -4, 84, -8, 98, -22); curve("#7fbf4a", 10, 62, 4, 86, 6, 100, 12); foreach (var v in new[] { -34, 0, 34 }) curve("rgba(255,255,255,.35)", 4, 58, v * 0.2, 0, v * 1.5, -64, v * 0.2); shine(-30, -24, 14, 7); break;
                case "potato": { string c = peeled ? "#ffe9a0" : "#c98a48"; O(0, 0, 94, 54, c, -0.06); if (!peeled) foreach (var (u, v) in new[] { (-50.0, -8.0), (-10.0, 20.0), (34.0, -14.0), (56.0, 14.0), (0.0, -26.0) }) flat(u, v, 5, 3.4, "#8f5a26"); shine(-30, -28, 22, 7, 0.45, -0.1); break; }
                case "kiwi": { string c = peeled ? "#a8e05a" : "#9a6b3c"; O(0, 0, 88, 56, c); if (!peeled) for (int i = 0; i < 26; i++) line("rgba(80,45,15,.4)", 2, -70 + i * 53 % 140, -34 + i * 31 % 68, -66 + i * 53 % 140, -38 + i * 31 % 68); else for (int i = 0; i < 12; i++) flat(-56 + i * 41 % 112, -20 + i * 23 % 40, 3, 1.8, "#3c5a28"); shine(-28, -28, 20, 7, 0.45, -0.1); break; }
                case "banana": { string c = peeled ? "#fff0b8" : "#ffd23f"; ctx.beginPath(); ctx.moveTo(-96, -24); ctx.bezierCurveTo(-60, 74, 60, 74, 96, -24); ctx.bezierCurveTo(104, -34, 90, -40, 84, -30); ctx.bezierCurveTo(48, 10, -48, 10, -84, -30); ctx.bezierCurveTo(-90, -40, -104, -34, -96, -24); ctx.closePath(); ctx.fillStyle = lin(0, -30, 0, 52, lt(c, 0.3), c, dk(c, 0.12)); ctx.fill(); if (!peeled) { curve("#e0a81e", 4, -80, -12, 0, 54, 80, -12); flat(-95, -30, 6, 6, "#7a5a26"); flat(95, -30, 6, 6, "#7a5a26"); } break; }
                case "strawberry": O(-4, 0, 62, 50, "#ff3f55"); for (int i = 0; i < 14; i++) flat(-48 + i * 37 % 90, -30 + i * 23 % 60, 3.2, 4.4, "#ffd98a"); foreach (var a in new[] { -0.9, -0.3, 0.3, 0.9 }) { ctx.save(); ctx.translate(54, 0); ctx.rotate(Math.PI / 2 + a); Toon.leaf(0, 0, 8, 30, 0, "#4aa53c", 0.3); ctx.restore(); } shine(-24, -24, 14, 7); break;
            }
        }
        public static readonly Dictionary<string, string> SLICE = new Dictionary<string, string> { { "carrot", "s_carrot" }, { "cucumber", "s_cucumber" }, { "tomato", "s_tomato" }, { "pepper", "s_pepper" }, { "mushroom", "s_mushroom" }, { "onion", "s_onion" }, { "kiwi", "s_kiwi" }, { "banana", "s_banana" }, { "strawberry", "🍓" }, { "potato", "chip" } };

        // ---------- vessels, about 280 wide; the rim is where things fall in ----------
        public static (double y, double rx, double ry) rim(string kind) => kind == "blender" ? (-128, 66, 16) : kind == "bowl" ? (-24, 128, 44) : (-40, 122, 40);
        public static void vesselBack(string kind, string c)
        {
            var (y, rx, ry) = rim(kind); glow(0, 118, 150, 20, "70,35,10", 0.35);
            switch (kind)
            {
                case "bowl": ctx.beginPath(); ctx.moveTo(-rx - 8, y); ctx.bezierCurveTo(-rx, 70, -78, 116, -56, 116); ctx.lineTo(56, 116); ctx.bezierCurveTo(78, 116, rx, 70, rx + 8, y); ctx.closePath(); ctx.fillStyle = lin(-rx, 0, rx, 0, lt(c, 0.35), c, dk(c, 0.15)); ctx.fill(); for (int i = 0; i < 7; i++) { double u = -96 + i * 32; flat(u * 0.94, 46 - Math.abs(i - 3) * 3, 9, 9, "rgba(255,255,255,.55)"); } flat(0, y, rx + 10, ry + 8, lt(c, 0.4)); flat(0, y, rx, ry, dk(c, 0.22)); break;
                case "pot": foreach (var sd in new[] { -1, 1 }) box(sd * 140 - 20, -14, 40, 22, 10, dk(c, 0.25)); ctx.beginPath(); ctx.moveTo(-rx - 6, y); ctx.lineTo(-rx + 2, 84); ctx.quadraticCurveTo(-rx + 6, 116, -rx + 40, 116); ctx.lineTo(rx - 40, 116); ctx.quadraticCurveTo(rx - 6, 116, rx - 2, 84); ctx.lineTo(rx + 6, y); ctx.closePath(); ctx.fillStyle = lin(-rx, 0, rx, 0, lt(c, 0.35), c, dk(c, 0.18)); ctx.fill(); shine(-92, 40, 7, 44, 0.4, 0.03); flat(0, y, rx + 9, ry + 7, "#eef4fb"); flat(0, y, rx, ry, "#8f9fc4"); break;
                case "cauldron": foreach (var sd in new[] { -1, 1 }) box(sd * 70 - 9, 84, 18, 36, 7, "#33304a"); ctx.beginPath(); ctx.moveTo(-rx + 4, y); ctx.bezierCurveTo(-rx - 52, 60, -78, 112, 0, 112); ctx.bezierCurveTo(78, 112, rx + 52, 60, rx - 4, y); ctx.closePath(); ctx.fillStyle = lin(-rx, 0, rx, 0, "#7a74a8", "#4e4874", "#35304f"); ctx.fill(); shine(-96, 28, 9, 30, 0.35, 0.3); starPath(0, 44, 24); ctx.fillStyle = "#ffd12e"; ctx.fill(); flat(0, y, rx + 10, ry + 8, "#6a639a"); flat(0, y, rx, ry, "#2c2844"); break;
                case "blender": vbox(-76, 58, 152, 60, 18, lt(c, 0.25), c, dk(c, 0.12)); box(-56, 46, 112, 18, 6, dk(c, 0.25)); shape("rgba(215,238,252,.75)", -72, y, 72, y, 54, 50, -54, 50); ring(82, -50, 22, 44, 12, "rgba(200,225,242,.9)"); break;
            }
        }
        /// <summary>Glass and lights in front of what is inside.</summary>
        public static void vesselFront(string kind, string c) { var (y, rx, _) = rim(kind); if (kind != "blender") return; for (int i = 0; i < 4; i++) line("rgba(120,160,190,.6)", 3, 34 - i * 2, -84 + i * 30, 54 - i * 4, -84 + i * 30); shine(-46, -40, 6, 58, 0.55, 0.1); box(-rx - 10, y - 10, rx * 2 + 20, 12, 6, "#ffffff"); }

        // ---------- dishes ----------
        public static void waffle(double x, double y, double w, double h) { ctx.save(); ctx.beginPath(); ctx.moveTo(x - w / 2, y); ctx.lineTo(x + w / 2, y); ctx.quadraticCurveTo(x + 9, y + h * 0.9, x, y + h); ctx.quadraticCurveTo(x - 9, y + h * 0.9, x - w / 2, y); ctx.closePath(); ctx.fillStyle = lin(x - w / 2, 0, x + w / 2, 0, "#ffd08a", "#f0a850", "#cf7f30"); ctx.fill(); ctx.clip(); for (int i = -5; i < 9; i++) { line("rgba(160,85,20,.45)", 4, x - w / 2 + i * 24, y, x - w / 2 + i * 24 + h * 0.6, y + h); line("rgba(160,85,20,.45)", 4, x + w / 2 - i * 24, y, x + w / 2 - i * 24 - h * 0.6, y + h); } ctx.restore(); box(x - w / 2 - 8, y - 12, w + 16, 24, 11, "#ffc06a"); }
        public static void scoop(double x, double y, double r, string c, double dots = 1) { for (int i = 0; i < 7; i++) flat(x - r * 0.9 + i * r * 0.3, y + r * 0.58 + i % 2 * r * 0.1, r * 0.24, r * 0.22, dk(c, 0.08)); O(x, y, r, r * 0.94, c); shine(x - r * 0.38, y - r * 0.45, r * 0.22, r * 0.13); if (dots > 0) for (int i = 0; i < 9; i++) flat(x + Math.cos(i * 2.4) * r * (0.25 + i * 0.06), y + Math.sin(i * 2.4) * r * (0.22 + i * 0.055), r * 0.045, r * 0.035, dk(c, 0.22)); }
        /// <summary>The sponge with cream between its layers; drip 0 to 1 = the icing runs down.</summary>
        public static void cake(string sponge, string icing, double drip)
        {
            const double w = 236, h = 96, ey = 32, y = -46; void side(double y0, double hh, string c) { ctx.beginPath(); ctx.moveTo(-w / 2, y0); ctx.lineTo(-w / 2, y0 + hh); ctx.ellipse(0, y0 + hh, w / 2, ey, 0, Math.PI, 0, true); ctx.lineTo(w / 2, y0); ctx.ellipse(0, y0, w / 2, ey, 0, 0, Math.PI); ctx.closePath(); ctx.fillStyle = lin(-w / 2, 0, w / 2, 0, dk(c, 0.08), lt(c, 0.25), c, dk(c, 0.16)); ctx.fill(); }
            side(y, h, sponge); double rimY(double u) => ey * Math.sqrt(Math.max(0, 1 - u * u)); if (icing != null) foreach (var v in new[] { 0.42, 0.74 }) { ctx.beginPath(); for (int i = 0; i <= 24; i++) { double u = -1 + i / 12.0, yy = y + rimY(u) + h * v; if (i == 0) ctx.moveTo(u * w / 2, yy); else ctx.lineTo(u * w / 2, yy); } ctx.lineCap = "butt"; ctx.lineWidth = 13; ctx.strokeStyle = "#fff6ea"; ctx.stroke(); ctx.lineWidth = 5; ctx.strokeStyle = "#ff6f91"; ctx.stroke(); }
            flat(0, y, w / 2, ey, lt(sponge, 0.18)); if (icing == null) { for (int i = 0; i < 16; i++) flat(Math.cos(i * 2.4) * (8 + i * 6), Math.sin(i * 2.4) * (8 + i * 6) * 0.27 + y, 3.4, 1.8, dk(sponge, 0.12)); return; }
            ctx.beginPath(); ctx.moveTo(-w / 2, y); int n = 10; for (int i = 0; i < n; i++) { double u0 = -1 + 2.0 * i / n, u1 = -1 + 2.0 * (i + 1) / n, um = (u0 + u1) / 2, len = h * (0.24 + 0.4 * (i * 37 % 5) / 5) * drip; ctx.lineTo(u0 * w / 2, y + rimY(u0) + 6 * drip); ctx.bezierCurveTo((u0 + 0.012) * w / 2, y + rimY(um) + len * 1.45, (u1 - 0.012) * w / 2, y + rimY(um) + len * 1.45, u1 * w / 2, y + rimY(u1) + 6 * drip); }
            ctx.lineTo(w / 2, y); ctx.ellipse(0, y, w / 2, ey, 0, 0, Math.PI, true); ctx.closePath(); ctx.fillStyle = lin(-w / 2, 0, w / 2, 0, icing, lt(icing, 0.35), icing, dk(icing, 0.1)); ctx.fill(); double q = Math.min(1, 0.3 + drip); flat(0, y, w / 2 * q, ey * q, lt(icing, 0.25)); shine(-50, y - 12, 36, 5, 0.6, 0);
        }
        /// <summary>One layer of a burger seen from the side, about 200 wide; returns how high it is.</summary>
        public static double layerH(string id) => id == "bun" ? 34 : id == "patty" ? 30 : id == "cheese" ? 9 : id == "lettuce" ? 14 : id == "yolk" ? 16 : id == "ketchup" ? 8 : 15;
        public static void layer(string id, int seed = 0)
        {
            switch (id)
            {
                case "bun": vbox(-100, -16, 200, 36, 16, "#ffcf87", "#e59a45", "#c8752a"); break;
                case "top": ctx.beginPath(); ctx.moveTo(-104, 16); ctx.bezierCurveTo(-112, -74, 112, -74, 104, 16); ctx.quadraticCurveTo(100, 26, 84, 26); ctx.lineTo(-84, 26); ctx.quadraticCurveTo(-100, 26, -104, 16); ctx.closePath(); ctx.fillStyle = lin(0, -54, 0, 26, "#ffd894", "#f0a850", "#cf7a2c"); ctx.fill(); for (int i = 0; i < 13; i++) flat(-72 + i * 12, -14 - Math.sin(i / 12.0 * Math.PI) * 24 + i % 3 * 7, 5, 3, "#fff3d0", i); shine(-48, -26, 18, 6, 0.4, -0.4); break;
                case "patty": vbox(-102, -15, 204, 32, 15, "#a5633a", "#7a4024"); for (int i = 0; i < 9; i++) flat(-84 + i * 21, -4 + i % 2 * 9, 7, 4, "rgba(60,25,10,.25)"); break;
                case "chicken": vbox(-102, -15, 204, 30, 15, "#ffc96a", "#e08a2a"); for (int i = 0; i < 12; i++) flat(-88 + i * 16, -6 + i % 3 * 6, 5, 3.4, "rgba(150,70,0,.25)"); break;
                case "cheese": shape("#ffc21a", -104, -4, 104, -4, 96, 6, 74, 6, 58, 24, 40, 6, -20, 6, -38, 20, -56, 6, -96, 6); box(-104, -6, 208, 7, 3, "#ffdc5a"); break;
                case "lettuce": ctx.beginPath(); ctx.moveTo(-110, 0); for (int i = 0; i < 11; i++) ctx.quadraticCurveTo(-100 + i * 20, i % 2 == 0 ? 24 : 4, -90 + i * 20, 6); ctx.quadraticCurveTo(116, -10, 100, -8); ctx.lineTo(-100, -8); ctx.closePath(); ctx.fillStyle = lin(0, -8, 0, 20, "#a8e860", "#4fb83e"); ctx.fill(); break;
                case "tomato": foreach (var u in new[] { -52, 44 }) { box(u - 46, -8, 96, 16, 8, "#e8382a"); box(u - 42, -6, 88, 7, 3, "#ff7a62"); } break;
                case "cucumber": foreach (var u in new[] { -70, 0, 68 }) { box(u - 33, -7, 68, 14, 7, "#3f9e46"); box(u - 28, -5, 58, 7, 3, "#d9f5b4"); } break;
                case "onion": foreach (var u in new[] { -48, 48 }) { box(u - 44, -6, 90, 13, 6, "#c86aa8"); box(u - 38, -4, 78, 6, 3, "#fbe6f4"); } break;
                case "yolk": box(-98, -5, 196, 14, 7, "#ffffff"); flat(-86, 10, 14, 8, "#ffffff"); flat(70, 11, 18, 8, "#ffffff"); ctx.beginPath(); ctx.arc(0, -2, 26, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#ffb81e"; ctx.fill(); shine(-9, -16, 6, 4); break;
                case "ketchup": box(-88, -5, 176, 10, 5, "#e8281f"); foreach (var (u, h) in new[] { (-64.0, 16.0), (-10.0, 22.0), (48.0, 14.0) }) box(u - 7, -3, 14, h, 7, "#e8281f"); break;
            }
        }
        /// <summary>A plate seen a little from above.</summary>
        public static void dishPlate(double y, double rx = 150) { glow(0, y + 14, rx * 1.05, 16, "70,35,10", 0.35); flat(0, y + 6, rx, rx * 0.17, "#c3d3e8"); flat(0, y, rx, rx * 0.17, "#ffffff"); flat(0, y + 1, rx * 0.72, rx * 0.105, "#e6eef8"); }

        // ---------- kitchens ----------
        public sealed class Look { public string wall, tile, wood, cloth, accent; }
        public static readonly Dictionary<string, Look> LOOKS = new Dictionary<string, Look> {
            { "pizza", new Look { wall = "#ffe0b0", tile = "#ffd08a", wood = "#e08a4a", cloth = "#ff8a6b", accent = "#e2482f" } }, { "cakes", new Look { wall = "#ffdceb", tile = "#ffc4dc", wood = "#f59ac0", cloth = "#ff9dc4", accent = "#e2568f" } },
            { "ice", new Look { wall = "#c9f0ff", tile = "#a8e2fa", wood = "#6fc4ea", cloth = "#7fd0f5", accent = "#2f8fd8" } }, { "burger", new Look { wall = "#fff0b8", tile = "#ffe08a", wood = "#e8a83a", cloth = "#ffc84a", accent = "#d9602a" } },
            { "soup", new Look { wall = "#d9f5c8", tile = "#c0eaa8", wood = "#7fc05a", cloth = "#8fd46a", accent = "#3f9a42" } }, { "magic", new Look { wall = "#7a5cc8", tile = "#8a6cd8", wood = "#54409a", cloth = "#9a7ae8", accent = "#ffd12e" } } };
        /// <summary>The kitchen seen from the front; gy = where the worktop begins.</summary>
        public static void kitchen(string id, double gy)
        {
            var c = LOOKS[id]; double k = Math.min(W, H) / 720, q = 86 * k; vfill(0, 0, W, gy, lt(c.wall, 0.25), c.wall); bool magic = id == "magic";
            if (magic) { for (int i = 0; i < 40; i++) { double x = i * 0.618 % 1 * W, y = i * 0.377 % 1 * gy; if (i % 5 == 0) { starPath(x, y, 9 * k); ctx.fillStyle = "rgba(255,226,120,.8)"; ctx.fill(); } else flat(x, y, 2.6 * k, 2.6 * k, "rgba(255,255,255,.55)"); } flat(W * 0.86, gy * 0.42, 62 * k, 62 * k, "#ffe9a0"); flat(W * 0.86 + 24 * k, gy * 0.42 - 12 * k, 54 * k, 54 * k, "#8064cc"); }
            else for (int r = 0; gy - r * q > -q; r++) for (double x = r % 2 * q / 2 - q; x < W; x += q) box(x + 2, gy - (r + 1) * q + 2, q - 4, q - 4, 9 * k, (int)(x / q + r * 2 + 40) % 5 == 0 ? c.tile : "rgba(255,255,255,.38)");
            // shelves with jars left and right
            if (W > H) foreach (var sd in new[] { -1, 1 })
                {
                    double x = W / 2 + sd * W * 0.36, y = gy * 0.66, w = 190 * k; box(x - w / 2, y + 5 * k, w, 12 * k, 5, dk(c.wood, 0.2)); box(x - w / 2, y, w, 12 * k, 5, c.wood);
                    for (int i = 0; i < 3; i++) { double u = x + (i - 1) * 58 * k; string jc = new[] { "#ff7a6b", "#ffd12e", "#5cc8ff", "#7ed957", "#ff9dc4", "#b48cff" }[(i + (sd > 0 ? 3 : 0)) % 6]; if (magic) { ctx.save(); ctx.translate(u, y - 40 * k); ctx.scale(k * 0.85, k * 0.85); bottle(jc); ctx.restore(); } else { vbox(u - 20 * k, y - 50 * k, 40 * k, 50 * k, 9 * k, "rgba(255,255,255,.95)", "rgba(225,238,250,.95)"); box(u - 16 * k, y - 32 * k, 32 * k, 29 * k, 6 * k, jc); box(u - 22 * k, y - 60 * k, 44 * k, 13 * k, 5 * k, c.accent); } }
                }
            // worktop
            vfill(0, gy, W, H - gy, lt(c.wood, 0.42), lt(c.wood, 0.12)); vfill(0, gy, W, 12 * k, "rgba(255,255,255,.75)", "rgba(255,255,255,.35)"); double th = Math.min(H - gy, 150 * k); vfill(0, gy + th, W, Math.max(0, H - gy - th), c.wood, dk(c.wood, 0.15)); vfill(0, gy + th, W, 14 * k, "rgba(60,20,20,.25)", "rgba(60,20,20,0)");
            for (double x = 40 * k; x < W; x += 250 * k) { box(x, gy + th + 26 * k, 210 * k, H, 14 * k, lt(c.wood, 0.14)); box(x + 85 * k, gy + th + 44 * k, 40 * k, 9 * k, 4 * k, "#ffffff"); }
        }
        /// <summary>The table seen from above.</summary>
        public static void table(string id)
        {
            var c = LOOKS[id]; ctx.fillStyle = lt(c.cloth, 0.55); ctx.fillRect(0, 0, W, H); double q = Math.min(W, H) * 0.1; ctx.fillStyle = "rgba(255,255,255,.4)"; for (double x = 0; x < W; x += q * 2) ctx.fillRect(x, 0, q, H); for (double y = 0; y < H; y += q * 2) ctx.fillRect(0, y, W, q);
            glow(W / 2, H / 2, W * 0.7, H * 0.7, "255,255,255", 0.35);
        }
        /// <summary>A cutting board, w x h around the middle.</summary>
        public static void board(double w, double h, string c = "#e8b06a") { box(-w / 2 + 3, -h / 2 + 12, w, h, 34, "rgba(80,40,10,.22)"); box(-w / 2, -h / 2 + 6, w, h, 34, dk(c, 0.22)); vbox(-w / 2, -h / 2, w, h, 34, lt(c, 0.4), lt(c, 0.12)); for (int i = 0; i < 5; i++) { double y = -h / 2 + h * (i + 0.7) / 5.4; curve("rgba(150,85,30,.22)", 3, -w / 2 + 26 + i * 13 % 40, y, 0, y + (i % 2 == 0 ? 12 : -12), w / 2 - 30 - i * 17 % 50, y); } flat(w / 2 - 26, -h / 2 + 26, 9, 9, dk(c, 0.25)); }

        // ---------- the street ----------
        public static void streetYard(bool wide)
        {
            double k = Math.min(W, H) / 720, gy = Math.max(70, H * 0.17); BuildArt.season = BuildArt.SPRING; BuildArt.place(gy, false); int rows = wide ? 2 : 3; double top = TOP + 6, h = (H - top - 12 - SAFE_B) / rows, rw = 46 * k;
            for (int i = 0; i < rows; i++) { double y = top + h * (i + 1) - Math.min(h * 0.26, 74 * k); vfill(0, y - 7 * k, W, rw + 14 * k, "#fff6e2", "#e8d3ae"); vfill(0, y, W, rw, "#ffe2ae", "#f3c98a"); for (double x = (i % 2) * 40 * k; x < W; x += 84 * k) flat(x, y + rw * 0.5, 26 * k, 8 * k, "rgba(255,255,255,.5)"); }
        }
        static void door(double x, double y, string c, double s = 1) { box(x - 17 * s, y - 50 * s, 34 * s, 50 * s, 15 * s, "#ffffff"); vbox(x - 13 * s, y - 46 * s, 26 * s, 46 * s, 12 * s, lt(c, 0.25), c); flat(x + 7 * s, y - 20 * s, 2.6 * s, 2.6 * s, "#ffe27a"); }
        static void window(double x, double y, double r) { flat(x, y, r + 5, r + 5, "#ffffff"); flat(x, y, r, r, "#8fdcff"); shine(x - r * 0.3, y - r * 0.3, r * 0.35, r * 0.2, 0.8); }
        static void awning(double x, double y, double w, string c) { int n = 6; double q = w / n; for (int i = 0; i < n; i++) { string f = i % 2 == 0 ? c : "#ffffff"; box(x - w / 2 + i * q, y, q + 0.5, 20, 0, f); flat(x - w / 2 + (i + 0.5) * q, y + 20, q / 2, 7, f); } }
        /// <summary>A house in 220 x 190, standing on y = 82.</summary>
        public static void house(string id)
        {
            flat(0, 82, 100, 12, "rgba(60,40,20,.22)");
            switch (id)
            {
                case "pizza":
                    vbox(-70, -8, 140, 90, 14, "#fff0d2", "#ffcf96"); door(0, 82, "#e2482f"); window(-44, 34, 13); window(44, 34, 13);
                    ctx.beginPath(); ctx.moveTo(-104, 2); ctx.quadraticCurveTo(0, 30, 104, 2); ctx.lineTo(6, -92); ctx.quadraticCurveTo(0, -97, -6, -92); ctx.closePath(); ctx.fillStyle = lin(0, -92, 0, 14, "#ffe27a", "#ffc02e"); ctx.fill(); ctx.lineWidth = 17; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(-100, 0); ctx.quadraticCurveTo(0, 30, 100, 0); ctx.strokeStyle = "#c8752a"; ctx.stroke(); ctx.lineWidth = 11; ctx.strokeStyle = "#f0a850"; ctx.stroke(); foreach (var (u, v) in new[] { (-38.0, -12.0), (4.0, -46.0), (36.0, -14.0) }) { O(u, v, 14, 14, "#ef5a42"); flat(u - 4, v - 3, 3, 2.4, "#ffc9b4"); flat(u + 5, v + 4, 3, 2.4, "#ffc9b4"); } flat(-6, -14, 9, 5, "#46b550", 0.5); flat(18, -28, 8, 4.6, "#46b550", -0.6); break;
                case "cakes":
                    vbox(-84, 12, 168, 70, 16, "#ffe6a7", "#eec070"); vbox(-60, -44, 120, 60, 14, "#ffd9e6", "#ff9dc4"); foreach (var (x0, w, y, c) in new[] { (-88.0, 176.0, 6.0, "#ff7eb6"), (-64.0, 128.0, -52.0, "#fffaf4") }) { box(x0, y, w, 20, 10, c); int n = (int)(w / 22); for (int i = 0; i < n; i++) box(x0 + 5 + i * (w - 10) / n, y + 6, (w - 10) / n - 3, 18 + i * 5 % 3 * 6, 7, c); } door(0, 82, "#e2568f"); window(-50, 52, 11); window(50, 52, 11); foreach (var (u, c) in new[] { (-32.0, "#3d8bff"), (0.0, "#ffc21a"), (32.0, "#3cc46e") }) { box(u - 5, -82, 10, 32, 4, c); flame(u, -80, 18, false); } window(0, -16, 12); break;
                case "ice":
                    waffle(0, -6, 128, 104); vbox(-52, 10, 104, 72, 14, "#eafaff", "#a8e2fa"); awning(0, 6, 124, "#ff7eb6"); door(-20, 82, "#2f8fd8"); window(26, 54, 13); scoop(-34, -22, 38, "#ff9dc4", 0); scoop(34, -22, 38, "#8fe0b8", 0); scoop(0, -54, 38, "#fff0c0", 0); O(4, -88, 10, 10, "#f0303c"); break;
                case "burger":
                    vbox(-86, 24, 172, 58, 20, "#ffcf87", "#d98a3a"); ctx.save(); ctx.translate(0, 18); ctx.scale(0.92, 1); layer("lettuce"); ctx.translate(0, -18); layer("patty"); ctx.translate(0, -18); layer("cheese"); ctx.translate(0, -20); ctx.scale(1, 1.15); layer("top"); ctx.restore(); door(0, 84, "#d9602a", 0.92); window(-52, 56, 11); window(52, 56, 11); face(0, -46, 1); break;
                case "soup":
                    foreach (var sd in new[] { -1, 1 }) box(sd * 92 - 15, 6, 30, 18, 8, "#2f8a3c"); vbox(-82, -26, 164, 108, 26, "#8fe07c", "#3fa84a"); shine(-66, 22, 5, 30, 0.5, 0); door(0, 82, "#ff8a1f"); window(-46, 34, 13); window(46, 34, 13); box(-92, -38, 184, 18, 9, "#eef4fb"); ctx.beginPath(); ctx.moveTo(-84, -36); ctx.bezierCurveTo(-70, -78, 70, -78, 84, -36); ctx.closePath(); ctx.fillStyle = lin(0, -72, 0, -36, "#c8f5b4", "#58bf5a"); ctx.fill(); flat(0, -72, 12, 9, "#ff8a1f"); foreach (var u in new[] { -30, 30 }) curve("rgba(255,255,255,.85)", 7, u, -76, u - 12, -84, u, -92); break;
                case "magic":
                    ctx.beginPath(); ctx.moveTo(-62, 0); ctx.bezierCurveTo(-104, 40, -80, 82, -56, 82); ctx.lineTo(56, 82); ctx.bezierCurveTo(80, 82, 104, 40, 62, 0); ctx.closePath(); ctx.fillStyle = lin(0, 0, 0, 82, "#8a7ac8", "#4e4490"); ctx.fill(); door(0, 82, "#3cc46e"); window(-46, 42, 12); window(46, 42, 12); ctx.beginPath(); ctx.moveTo(-72, -2); ctx.quadraticCurveTo(-24, -40, -6, -78); ctx.quadraticCurveTo(8, -96, 34, -84); ctx.quadraticCurveTo(22, -76, 28, -52); ctx.quadraticCurveTo(38, -20, 72, -2); ctx.closePath(); ctx.fillStyle = lin(-70, 0, 70, 0, "#a57cf5", "#6a3fd0"); ctx.fill(); flat(0, 0, 100, 15, "#5a34b8"); flat(0, -3, 98, 12, "#8b5cf6"); box(-54, -20, 108, 13, 5, "#ffd12e"); foreach (var (u, v, r) in new[] { (0.0, -44.0, 13.0), (-28.0, -28.0, 7.0), (24.0, -30.0, 6.0) }) { starPath(u, v, r); ctx.fillStyle = "#ffe45c"; ctx.fill(); } foreach (var (u, v, r) in new[] { (76.0, -36.0, 10.0), (90.0, -58.0, 7.0), (-80.0, -34.0, 8.0) }) BuildArt.bubble(u, v, r); break;
            }
        }
    }
}
