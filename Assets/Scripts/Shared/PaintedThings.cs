using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Painted things: tools, toys and furniture "p_…", clothes "w_…" and the children "kid…" who wear them.</summary>
    public static partial class Painted
    {
        public static bool prop(string key) => !Ctx.lineArt && get(key) != null;
        /// <summary>A painted thing w wide with its point (ax, ay), in parts of the picture, at (x, y). False = there is no such picture.</summary>
        public static bool prop(string key, double x, double y, double w, double rot = 0, double ax = 0.5, double ay = 0.5, bool flip = false, double tall = 1)
        {
            if (!prop(key)) return false; var i = get(key); double h = w * i.height / i.width * tall; ctx.save(); ctx.translate(x, y); if (flip) ctx.scale(-1, 1); if (rot != 0) ctx.rotate(rot); ctx.drawImage(i, -w * ax, -h * ay, w, h); ctx.restore(); return true;
        }
        /// <summary>The same, fitted into a square of the given size around (x, y).</summary>
        public static bool fit(string key, double x, double y, double size, double rot = 0) { if (!prop(key)) return false; var i = get(key); return prop(key, x, y, size * i.width / Math.max(i.width, i.height), rot); }
        /// <summary>Part of a picture (u0…u1, v0…v1) stretched into a box.</summary>
        static void slice(Img i, double u0, double v0, double u1, double v1, double x, double y, double w, double h) => ctx.drawImage(i, u0 * i.width, v0 * i.height, (u1 - u0) * i.width, (v1 - v0) * i.height, x, y, w, h);
        /// <summary>Stickers that have a painted picture.</summary>
        static readonly Dictionary<string, string> STICKERS = new Dictionary<string, string> { ["🧼"] = "p_soap", ["🚿"] = "p_shower", ["🛁"] = "p_tub", ["🩺"] = "p_stetho", ["🌡️"] = "p_thermo", ["🩹"] = "p_plaster", ["🎁"] = "p_gift", ["🧹"] = "p_broom", ["🧣"] = "p_scarf", ["🎩"] = "p_hat", ["🧺"] = "p_basket", ["🍭"] = "p_lolly", ["☂️"] = "w_umbrella", ["🌂"] = "w_umbrella", ["🕶️"] = "w_glasses" };
        public static bool sticker(string e, double x, double y, double size) => !Ctx.lineArt && STICKERS.TryGetValue(e, out var k) && fit(k, x, y, size * 1.08);

        // ---------- the bath and the doctor ----------
        /// <summary>The front of the bath: the rim at top, w wide, the feet at bottom.</summary>
        public static bool tub(double x, double top, double w, double bottom) { if (!prop("p_tub")) return false; var i = get("p_tub"); ctx.drawImage(i, x - w / 2, top, w, bottom - top); return true; }
        /// <summary>The bed: its ends keep their shape, the plain mattress between them stretches, the cloth hangs in the middle.</summary>
        public static bool bed(double x, double y, double w, double h)
        {
            if (!prop("p_bed")) return false; var i = get("p_bed"); double z = h / i.height, e = 0.29 * i.width * z, c = 0.49 * i.width * z * 1.25;
            for (int sd = 0; sd < 2; sd++) { ctx.save(); ctx.translate(x, y); if (sd == 1) ctx.scale(-1, 1); slice(i, 0, 0, 0.29, 1, -w / 2, 0, e, h); slice(i, 0.27, 0, 0.29, 0.62, -w / 2 + e - 1, 0, w / 2 - e + 2, h * 0.62); ctx.restore(); }
            slice(i, 0.325, 0, 0.815, 1, x - c / 2, y, c, h); return true;
        }

        // ---------- the children ----------
        static readonly string[] KIDS = { "kida", "kidb", "kidc", "kidd" }, SKIN = { "#f9bb9c", "#f9bb9c", "#b9703f", "#eda56d" };
        public static bool kids => prop("kida_0") && prop("w_shirt");
        static readonly Dictionary<string, string> WEAR = new Dictionary<string, string> { ["umbrella"] = "w_umbrella", ["raincoat"] = "w_raincoat", ["gumboots"] = "w_gumboots", ["coat"] = "w_coat", ["cap"] = "w_cap", ["scarf"] = "w_scarf", ["winterboots"] = "w_winterboots", ["glasses"] = "w_glasses", ["hat"] = "w_hat", ["shorts"] = "w_shorts", ["helm"] = "h_helm", ["vest"] = "h_vest", ["crown"] = "h_crown", ["bow"] = "h_bow", ["balloon"] = "x_balloon", ["kite"] = "x_kite" };
        /// <summary>One piece of clothing for the tray.</summary>
        public static bool cloth(string id, double x, double y, double r) => WEAR.TryGetValue(id, out var k) && fit(k, x, y, r * 1.9);
        /// <summary>A child in head units: the middle of the head is (0, 0), the feet are at y = 3.6. hl and hr are the hands, w the clothes on: body, legs, feet, neck, eyes, head, hand.</summary>
        public static void kid(int n, int face, (double x, double y) hl, (double x, double y) hr, Func<string, string> w, bool front, double hair)
        {
            string skin = SKIN[n], body = w("body"), legs = w("legs"), feet = w("feet"), head = w("head"); bool coat = body == "coat", brolly = w("hand") == "umbrella", holds = w("hand") != null;
            void put(string key, double x, double y, double wide, double ay = 0, double rot = 0) => prop(key, x, y, wide, rot, 0.5, ay);
            if (holds && !brolly) { bool kite = w("hand") == "kite"; double kx = 1.5, ky = kite ? -1.25 + Math.sin(t * 2.2) * 0.12 : -0.75 + Math.sin(t * 1.7) * 0.06, z = kite ? 1.7 : 1.5; ctx.beginPath(); ctx.moveTo(hr.x, hr.y); ctx.quadraticCurveTo(hr.x + 0.5, (hr.y + ky) / 2, kx, ky + z * 0.4); ctx.lineWidth = 0.05; ctx.strokeStyle = "#ffffff"; ctx.stroke(); fit(WEAR[w("hand")], kx, ky, z, kite ? Math.sin(t * 2.6) * 0.15 : Math.sin(t * 1.3) * 0.06); }
            if (brolly)
            {
                // the canopy above the head, the handle leaning to the hand; the head covers where they meet
                var u = get("w_umbrella"); double cx = 0.35, rim = -1.02; slice(u, 0, 0, 1, 0.6, cx - 1.75, rim - 1.42, 3.5, 1.5);
                double dx = hr.x - cx, dy = hr.y - rim, len = Math.sqrt(dx * dx + dy * dy) + 0.42; ctx.save(); ctx.translate(cx, rim); ctx.rotate(-Math.atan2(dx, dy)); slice(u, 0.4, 0.62, 0.72, 0.84, -0.32, 0, 1.02, len - 0.42); slice(u, 0.4, 0.84, 0.72, 1, -0.32, len - 0.43, 1.02, 0.44); ctx.restore();
            }
            if (body == "raincoat" && head == null) { Toon.plump(0, -0.18, 1.4, 1.36, "#ffcb1f"); Toon.plump(0, -0.1, 1.24, 1.2, "#d99a0c"); }
            // legs, then shoes or boots over them
            foreach (var sd in new[] { -1, 1 }) Toon.plump(sd * 0.39, 2.98, 0.25, 0.62, skin);
            string shoes = feet == null ? "w_shoes" : WEAR[feet]; var si = get(shoes); double sw = 1.62, sh = sw * si.height / si.width; ctx.drawImage(si, -sw / 2, 3.66 - sh, sw, sh);
            if (legs == null) { var j = get("w_jeans"); double jw = 1.56, x = -jw / 2; slice(j, 0, 0, 1, 0.5, x, 2.02, jw, 0.62); slice(j, 0, 0.5, 1, 0.74, x, 2.63, jw, 0.5); slice(j, 0, 0.74, 1, 1, x, 3.12, jw, 0.3); }
            else put("w_shorts", 0, 2.0, 1.76);
            void arm(int sd, (double x, double y) h)
            {
                string k = coat ? "w_coatarm" : body == "raincoat" ? "w_rainarm" : "w_arm"; var i = get(k); double sx = sd * 0.62, sy = 1.3, dx = (h.x - sx) * sd, dy = h.y - sy, len = Math.max(0.72, Math.min(1.15, Math.sqrt(dx * dx + dy * dy)));
                double u0 = coat ? 0.45 : 0.4, v0 = 0.14, ax = ((coat ? 0.6 : 0.62) - u0) * i.width, ay = ((coat ? 0.86 : 0.93) - v0) * i.height, z = len / Math.sqrt(ax * ax + ay * ay) * (coat ? 1.05 : 1), wide = Math.max(z, 0.0031);
                ctx.save(); ctx.translate(sx, sy); ctx.scale(sd, 1); ctx.rotate(Math.atan2(ax, ay) - Math.atan2(dx, dy)); if (!coat) Toon.plump(ax * z, ay * z + 0.1, 0.21, 0.2, skin); ctx.drawImage(i, -u0 * i.width * wide, -v0 * i.height * z, i.width * wide, i.height * z); ctx.restore();
            }
            if (!front) { arm(-1, hl); if (!holds) arm(1, hr); }
            Toon.plump(0, 1.05, 0.3, 0.3, skin);
            put(body == "raincoat" ? "w_raincoat" : coat ? "w_coat" : "w_shirt", 0, coat ? 0.78 : 0.9, coat ? 1.86 : body == "raincoat" ? 1.98 : 1.82);
            if (body == "vest") put("h_vest", 0, 0.98, 1.62);
            if (front || holds) { if (front) arm(-1, hl); arm(1, hr); }
            if (w("neck") == "bow") put("h_bow", 0, 1.0, 0.95); else if (w("neck") != null) prop("w_scarf", 0.08, 0.8, 1.5);
            var hd = get(KIDS[n] + "_" + face); double hw = 2.6, hh = hw * hd.height / hd.width, chin = 1.06; ctx.save(); ctx.translate(0, chin); ctx.rotate(hair); ctx.translate(0, -chin); ctx.drawImage(hd, -hw / 2, chin - hh, hw, hh); double ey = chin - hh * 0.345;
            if (w("eyes") != null) put("w_glasses", 0, ey, 1.62, 0.5); if (head == "cap") put("w_cap", 0, ey - 0.42, 2.14, 1); else if (head == "hat") put("w_hat", 0.05, ey - 0.3, 2.9, 1); else if (head == "helm") put("h_helm", 0, ey - 0.3, 2.3, 1); else if (head == "crown") put("h_crown", 0, ey - 0.62, 1.7, 1); ctx.restore();
        }

        // ---------- the snowman ----------
        /// <summary>A piece of the snowman in a box of size 1.</summary>
        public static bool snowPiece(string slot) { switch (slot) { case "nose": return prop("p_carrot", 0.02, 0, 1.0); case "hat": return prop("p_hat", 0, 0, 1.06); case "scarf": return prop("p_scarf", 0.03, 0.06, 1.12); default: return prop("p_broom", 0, 0, 0.62, Math.PI); } }
    }
}
