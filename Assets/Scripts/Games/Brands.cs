using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Lehké značky: "Kde je Škoda?" in three scenes that take turns: two cars on the street, two cars hidden in garages with
    /// signs above them, and a car that lost its badge. After five stars all five found cars drive by. Real logos from logos.json, drawn emblems as the fallback.</summary>
    public sealed class Brands : Game
    {
        // ---------- logos (baked from logos.json into Resources/Logos) ----------
        static Dictionary<string, Img> logos;
        static Img Logo(string name)
        {
            if (logos == null)
            {
                logos = new Dictionary<string, Img>();
                var idx = Resources.Load<TextAsset>("Logos/index");
                if (idx != null)
                    foreach (var line in idx.text.Split('\n'))
                    {
                        var parts = line.Split('\t'); if (parts.Length < 2) continue;
                        var tex = Resources.Load<Texture2D>("Logos/" + parts[1].Trim());
                        if (tex != null) logos[parts[0]] = new Img(tex);
                    }
            }
            return logos.TryGetValue(name, out var im) ? im : null;
        }

        const string SIL = "#8f97a8";
        static void tintEmoji(string ch, double size, string col, double x, double y)
        {
            var si = silhouette(ch, size); si.silColor = col;
            ctx.drawImage(si, x - si.d / 2, y - si.d / 2, si.d, si.d);
        }
        static void ring(double r, string col, double lw) { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.strokeStyle = col; ctx.lineWidth = lw; ctx.stroke(); }
        static void disc(double r, string col) { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fillStyle = col; ctx.fill(); }
        static void txt(string s, double x, double y, double size, string col, string style = "800") { ctx.font = $"{style} {Math.round(size)}px \"Baloo 2\""; ctx.fillStyle = col; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(s, x, y); }
        static void poly(double[][] pts, double r, string col) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(pts[i][0] * r, pts[i][1] * r); else ctx.moveTo(pts[i][0] * r, pts[i][1] * r); } ctx.closePath(); ctx.fillStyle = col; ctx.fill(); }
        static void line(double[][] pts, double r, string col, double lw) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(pts[i][0] * r, pts[i][1] * r); else ctx.moveTo(pts[i][0] * r, pts[i][1] * r); } ctx.strokeStyle = col; ctx.lineWidth = lw * r; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke(); }
        static double[][] Q(params double[] xy) { var r = new double[xy.Length / 2][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { xy[i * 2], xy[i * 2 + 1] }; return r; }

        static readonly Dictionary<string, Action<double>> EMBLEMS = new Dictionary<string, Action<double>>
        {
            ["BMW"] = r =>
            {
                disc(r * 0.95, "#1d1d1f"); disc(r * 0.6, "#ffffff");
                ctx.fillStyle = "#2f8fd6";
                foreach (var a in new[] { Math.PI, 0 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.arc(0, 0, r * 0.6, a + Math.PI, a + Math.PI * 1.5); ctx.closePath(); ctx.fill(); }
                ring(r * 0.6, "#c9cfdb", r * 0.05);
                var ls = new[] { "B", "M", "W" }; for (int i = 0; i < 3; i++) { double a = -Math.PI / 2 + (i - 1) * 0.6; txt(ls[i], Math.cos(a) * r * 0.78, Math.sin(a) * r * 0.78, r * 0.26, "#fff"); }
            },
            ["Audi"] = r => { for (int i = 0; i < 4; i++) { ctx.beginPath(); ctx.arc((i - 1.5) * r * 0.4, 0, r * 0.27, 0, Math.PI * 2); ctx.strokeStyle = "#6b7280"; ctx.lineWidth = r * 0.08; ctx.stroke(); } },
            ["Mercedes"] = r =>
            {
                ring(r * 0.85, SIL, r * 0.1);
                ctx.fillStyle = "#6b7280";
                for (int k = 0; k < 3; k++) { double a = -Math.PI / 2 + k * Math.PI * 2 / 3; ctx.beginPath(); ctx.moveTo(Math.cos(a) * r * 0.8, Math.sin(a) * r * 0.8); ctx.lineTo(Math.cos(a + 2.2) * r * 0.12, Math.sin(a + 2.2) * r * 0.12); ctx.lineTo(Math.cos(a - 2.2) * r * 0.12, Math.sin(a - 2.2) * r * 0.12); ctx.closePath(); ctx.fill(); }
            },
            ["Toyota"] = r =>
            {
                ctx.strokeStyle = "#d9262c"; ctx.lineWidth = r * 0.1;
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.9, r * 0.6, 0, 0, Math.PI * 2); ctx.stroke();
                ctx.beginPath(); ctx.ellipse(0, r * 0.08, r * 0.24, r * 0.48, 0, 0, Math.PI * 2); ctx.stroke();
                ctx.beginPath(); ctx.ellipse(0, -r * 0.28, r * 0.58, r * 0.2, 0, 0, Math.PI * 2); ctx.stroke();
            },
            ["Volkswagen"] = r =>
            {
                disc(r * 0.95, "#1f4fa8"); ring(r * 0.78, "#fff", r * 0.08);
                line(Q(-0.36, -0.62, 0, 0.02, 0.36, -0.62), r, "#fff", 0.1);
                line(Q(-0.66, -0.2, -0.32, 0.58, 0, 0.12, 0.32, 0.58, 0.66, -0.2), r, "#fff", 0.1);
            },
            ["Renault"] = r =>
            {
                poly(Q(0, -0.95, 0.62, 0, 0, 0.95, -0.62, 0), r, "#ffcc1a");
                line(Q(0, -0.85, 0.52, 0, 0, 0.85, -0.52, 0, 0, -0.85), r, "#3a3350", 0.12);
                line(Q(0, -0.45, 0.27, 0, 0, 0.45, -0.27, 0, 0, -0.45), r, "#3a3350", 0.1);
            },
            ["Opel"] = r =>
            {
                disc(r * 0.95, "#2b2340"); ring(r * 0.78, "#ffc21a", r * 0.1);
                poly(Q(-0.92, -0.07, 0.22, -0.07, 0.06, -0.3, 0.92, 0.07, -0.22, 0.07, -0.06, 0.3), r, "#ffc21a");
            },
            ["Citroën"] = r => { line(Q(-0.62, 0.0, 0, -0.38, 0.62, 0.0), r, "#b8233a", 0.2); line(Q(-0.62, 0.45, 0, 0.07, 0.62, 0.45), r, "#b8233a", 0.2); },
            ["Volvo"] = r =>
            {
                ctx.save(); ctx.translate(-r * 0.06, r * 0.06); ring(r * 0.62, "#3f6c94", r * 0.12); ctx.restore();
                line(Q(0.34, -0.38, 0.66, -0.7), r, "#3f6c94", 0.12); poly(Q(0.82, -0.86, 0.42, -0.78, 0.74, -0.46), r, "#3f6c94");
                ctx.fillStyle = "#3f6c94"; rrect(ctx, -r * 0.82, -r * 0.16, r * 1.6, r * 0.34, r * 0.06); ctx.fill(); txt("VOLVO", -r * 0.02, r * 0.02, r * 0.26, "#fff");
            },
            ["Mitsubishi"] = r => { for (int k = 0; k < 3; k++) { ctx.save(); ctx.rotate(k * Math.PI * 2 / 3); poly(Q(0, 0, 0.26, -0.45, 0, -0.9, -0.26, -0.45), r, "#e03a3a"); ctx.restore(); } },
            ["Honda"] = r =>
            {
                ctx.strokeStyle = SIL; ctx.lineWidth = r * 0.1; rrect(ctx, -r * 0.8, -r * 0.7, r * 1.6, r * 1.4, r * 0.4); ctx.stroke();
                poly(Q(-0.48, -0.5, -0.3, -0.5, -0.24, -0.08, 0.24, -0.08, 0.3, -0.5, 0.48, -0.5, 0.36, 0.5, 0.2, 0.5, 0.22, 0.1, -0.22, 0.1, -0.2, 0.5, -0.36, 0.5), r, "#6b7280");
            },
            ["Tesla"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.8, -r * 0.5); ctx.quadraticCurveTo(0, -r * 0.82, r * 0.8, -r * 0.5); ctx.quadraticCurveTo(0, -r * 0.62, -r * 0.8, -r * 0.5); ctx.fillStyle = "#e03a3a"; ctx.fill();
                poly(Q(-0.42, -0.42, 0.42, -0.42, 0.14, -0.3, 0.04, 0.85, -0.04, 0.85, -0.14, -0.3), r, "#e03a3a");
            },
            ["Hyundai"] = r =>
            {
                ctx.strokeStyle = "#1f4fa8"; ctx.lineWidth = r * 0.1; ctx.beginPath(); ctx.ellipse(0, 0, r * 0.9, r * 0.6, 0, 0, Math.PI * 2); ctx.stroke();
                line(Q(-0.28, -0.4, -0.44, 0.4), r, "#1f4fa8", 0.13); line(Q(0.44, -0.4, 0.28, 0.4), r, "#1f4fa8", 0.13); line(Q(-0.36, 0.05, 0.36, -0.05), r, "#1f4fa8", 0.11);
            },
            ["Ford"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.6, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f4fa8"; ctx.fill(); ctx.lineWidth = r * 0.06; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("Ford", 0, r * 0.04, r * 0.58, "#fff", "italic 800"); },
            ["Škoda"] = r =>
            {
                disc(r * 0.95, "#2b2340"); disc(r * 0.78, "#2e9b48");
                ctx.beginPath(); ctx.arc(-r * 0.05, r * 0.05, r * 0.5, Math.PI * 1.02, Math.PI * 1.62); ctx.lineTo(-r * 0.02, -r * 0.02); ctx.closePath(); ctx.fillStyle = "#fff"; ctx.fill();
                poly(Q(-0.1, -0.12, 0.52, -0.02, -0.1, 0.12), r, "#fff"); disc(r * 0.06, "#2b2340");
            },
            ["Tatra"] = r => { disc(r * 0.95, "#d93a32"); ring(r * 0.78, "#fff", r * 0.08); poly(Q(-0.48, -0.5, 0.48, -0.5, 0.48, -0.28, 0.12, -0.28, 0.12, 0.55, -0.12, 0.55, -0.12, -0.28, -0.48, -0.28), r, "#fff"); },
            ["Mazda"] = r => { ring(r * 0.85, SIL, r * 0.09); ctx.beginPath(); ctx.moveTo(-r * 0.6, r * 0.3); ctx.quadraticCurveTo(-r * 0.5, -r * 0.35, -r * 0.25, -r * 0.3); ctx.quadraticCurveTo(-r * 0.05, -r * 0.2, 0, r * 0.25); ctx.quadraticCurveTo(r * 0.05, -r * 0.2, r * 0.25, -r * 0.3); ctx.quadraticCurveTo(r * 0.5, -r * 0.35, r * 0.6, r * 0.3); ctx.strokeStyle = "#6b7280"; ctx.lineWidth = r * 0.1; ctx.lineCap = "round"; ctx.stroke(); },
            ["Subaru"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f4fa8"; ctx.fill(); starPath(-r * 0.38, -r * 0.1, r * 0.24); ctx.fillStyle = "#fff"; ctx.fill(); foreach (var (x, y) in new[] { (0.2, -0.3), (0.5, -0.18), (0.12, 0.12), (0.42, 0.2), (0.68, 0.02) }) { starPath(x * r, y * r, r * 0.11); ctx.fill(); } },
            ["Kia"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#d9262c"; ctx.stroke(); txt("KIA", 0, r * 0.04, r * 0.6, "#d9262c"); },
            ["Nissan"] = r => { ring(r * 0.72, SIL, r * 0.12); ctx.fillStyle = "#3a3350"; rrect(ctx, -r * 0.95, -r * 0.2, r * 1.9, r * 0.4, r * 0.06); ctx.fill(); txt("NISSAN", 0, r * 0.02, r * 0.28, "#fff"); },
            ["Peugeot"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.18); ctx.quadraticCurveTo(r * 0.58, r * 0.62, 0, r * 0.86); ctx.quadraticCurveTo(-r * 0.58, r * 0.62, -r * 0.62, r * 0.18); ctx.closePath();
                ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#2b2340"; ctx.lineJoin = "round"; ctx.stroke();
                ctx.save(); ctx.translate(0, r * 0.02); ctx.scale(1.3, 1.3);
                poly(Q(-0.4, -0.02, -0.24, -0.34, -0.02, -0.44, 0.06, -0.58, 0.16, -0.4, 0.36, -0.42, 0.26, -0.26, 0.42, -0.16, 0.28, -0.04, 0.42, 0.08, 0.26, 0.16, 0.34, 0.34, 0.1, 0.3, -0.06, 0.4, -0.12, 0.24, -0.28, 0.16, -0.42, 0.1), r, "#2b2340");
                ctx.beginPath(); ctx.arc(-r * 0.16, -r * 0.16, r * 0.05, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.restore();
            },
            ["Dacia"] = r =>
            {
                line(Q(-0.12, -0.36, -0.5, -0.36, -0.7, 0, -0.5, 0.36, -0.12, 0.36), r, "#3d4f45", 0.18);
                line(Q(0.12, -0.36, 0.5, -0.36, 0.7, 0, 0.5, 0.36, 0.12, 0.36), r, "#3d4f45", 0.18);
                txt("DACIA", 0, r * 0.72, r * 0.22, "#3d4f45");
            },
            ["Seat"] = r =>
            {
                poly(Q(-0.55, -0.55, 0.62, -0.55, 0.52, -0.25, -0.1, -0.25), r, "#3a3350");
                poly(Q(-0.55, -0.25, -0.12, -0.25, 0.55, 0.25, 0.12, 0.25), r, "#6b7280");
                poly(Q(0.55, 0.55, -0.62, 0.55, -0.52, 0.25, 0.1, 0.25), r, "#3a3350");
            },
            ["Cupra"] = r =>
            {
                poly(Q(-0.85, -0.42, -0.5, -0.42, -0.04, 0.62, -0.16, 0.62), r, "#b87333"); poly(Q(0.85, -0.42, 0.5, -0.42, 0.04, 0.62, 0.16, 0.62), r, "#b87333");
                poly(Q(-0.38, -0.42, -0.16, -0.42, -0.02, -0.02), r, "#b87333"); poly(Q(0.38, -0.42, 0.16, -0.42, 0.02, -0.02), r, "#b87333");
            },
            ["Suzuki"] = r => { poly(Q(0.55, -0.62, -0.15, -0.62, -0.55, -0.22, -0.2, 0.02, 0.2, -0.38, 0.55, -0.62), r, "#d9262c"); poly(Q(-0.55, 0.62, 0.15, 0.62, 0.55, 0.22, 0.2, -0.02, -0.2, 0.38, -0.55, 0.62), r, "#d9262c"); },
            ["Lexus"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.62, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.09; ctx.strokeStyle = SIL; ctx.stroke(); line(Q(0.22, -0.44, -0.32, 0.34, 0.62, 0.34), r, "#6b7280", 0.11); },
            ["Jeep"] = r => { txt("Jeep", 0, r * 0.05, r * 0.72, "#4b5320", "800"); },
            ["Land Rover"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.fillStyle = "#0f4d32"; ctx.fill(); ctx.lineWidth = r * 0.06; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("LAND", 0, -r * 0.14, r * 0.28, "#fff"); txt("ROVER", 0, r * 0.18, r * 0.28, "#fff"); },
            ["Porsche"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.quadraticCurveTo(0, -r * 0.82, r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.12); ctx.quadraticCurveTo(r * 0.55, r * 0.66, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.55, r * 0.66, -r * 0.62, r * 0.12); ctx.closePath();
                ctx.fillStyle = "#e8b400"; ctx.fill(); ctx.save(); ctx.clip();
                foreach (var (qx, qy) in new[] { (-1, -1), (1, 1) }) for (int k = 0; k < 3; k++) { ctx.fillStyle = k % 2 == 1 ? "#c8102e" : "#1d1d1f"; ctx.fillRect(qx < 0 ? -r * 0.7 : 0, (qy < 0 ? -r * 0.72 : 0) + k * r * 0.27, r * 0.7, r * 0.14); }
                ctx.restore(); ctx.lineWidth = r * 0.05; ctx.strokeStyle = "#8a6d00"; ctx.stroke();
                ctx.fillStyle = "#e8b400"; rrect(ctx, -r * 0.24, -r * 0.3, r * 0.48, r * 0.6, r * 0.1); ctx.fill(); ctx.stroke();
                tintEmoji("🐎", r * 0.42, "#1d1d1f", 0, 0);
            },
            ["Ferrari"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.55, -r * 0.75); ctx.lineTo(r * 0.55, -r * 0.75); ctx.lineTo(r * 0.55, r * 0.3); ctx.quadraticCurveTo(r * 0.5, r * 0.7, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.5, r * 0.7, -r * 0.55, r * 0.3); ctx.closePath();
                ctx.fillStyle = "#ffd300"; ctx.fill(); ctx.save(); ctx.clip();
                var fc = new[] { "#009246", "#ffffff", "#ce2b37" }; for (int k = 0; k < 3; k++) { ctx.fillStyle = fc[k]; ctx.fillRect(-r * 0.55 + k * r * 0.367, -r * 0.75, r * 0.37, r * 0.16); }
                ctx.restore(); ctx.lineWidth = r * 0.05; ctx.strokeStyle = "#1d1d1f"; ctx.stroke();
                tintEmoji("🐎", r * 0.85, "#1d1d1f", 0, r * 0.12);
            },
            ["Lamborghini"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.2); ctx.quadraticCurveTo(r * 0.55, r * 0.68, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.55, r * 0.68, -r * 0.62, r * 0.2); ctx.closePath();
                ctx.fillStyle = "#1d1d1f"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#d4a72c"; ctx.stroke();
                tintEmoji("🐂", r * 0.85, "#d4a72c", 0, r * 0.08);
            },
            ["Mini"] = r =>
            {
                foreach (var sd in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { ctx.fillStyle = "#3a3350"; ctx.fillRect(sd < 0 ? -r * (0.95 - k * 0.08) : r * 0.55, -r * 0.2 + k * r * 0.13, r * (0.4 - k * 0.08), r * 0.07); }
                disc(r * 0.5, "#1d1d1f"); ring(r * 0.42, "#fff", r * 0.05); txt("MINI", 0, r * 0.03, r * 0.3, "#fff");
            },
            ["Chevrolet"] = r =>
            {
                var o = Q(-0.9, -0.14, -0.32, -0.14, -0.26, -0.34, 0.32, -0.34, 0.26, -0.14, 0.9, -0.14, 0.84, 0.14, 0.32, 0.14, 0.26, 0.34, -0.32, 0.34, -0.26, 0.14, -0.9, 0.14);
                poly(o, r, "#d4a72c"); line(o.Concat(new[] { new[] { -0.9, -0.14 } }).ToArray(), r, "#9aa3b5", 0.05);
            },
            ["Lada"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f3a6b"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); poly(Q(-0.05, -0.45, 0.3, 0.18, -0.32, 0.18), r, "#c9cfdb"); line(Q(-0.45, 0.28, -0.3, 0.4, 0.32, 0.4, 0.45, 0.28), r, "#c9cfdb", 0.07); },
            ["Infiniti"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.6, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.09; ctx.strokeStyle = "#6b7280"; ctx.stroke(); poly(Q(-0.62, 0.42, 0, -0.32, 0.62, 0.42, 0.34, 0.42, 0, 0.02, -0.34, 0.42), r, "#6b7280"); },
            ["Polestar"] = r => { poly(Q(0, -0.82, 0.48, 0.02, 0, -0.22, -0.48, 0.02), r, "#3a3350"); poly(Q(0, 0.82, 0.48, -0.02, 0, 0.22, -0.48, -0.02), r, "#3a3350"); },
            ["BYD"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9262c"; ctx.stroke(); txt("BYD", 0, r * 0.04, r * 0.55, "#c9262c"); },
            ["MG"] = r => { var o = Enumerable.Range(0, 8).Select(k => { double a = Math.PI / 8 + k * Math.PI / 4; return new[] { Math.cos(a) * 0.9, Math.sin(a) * 0.9 }; }).ToArray(); poly(o, r, "#c9cfdb"); poly(o.Select(q => new[] { q[0] * 0.84, q[1] * 0.84 }).ToArray(), r, "#a51c30"); txt("MG", 0, r * 0.05, r * 0.66, "#e9edf3"); },
            ["Bentley"] = r =>
            {
                foreach (var sd in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double y = -r * 0.24 + k * r * 0.12, len = r * (0.55 - k * 0.08); ctx.fillStyle = "#6b7280"; ctx.beginPath(); ctx.moveTo(sd * r * 0.3, y); ctx.lineTo(sd * (r * 0.3 + len), y - r * 0.05); ctx.lineTo(sd * (r * 0.3 + len * 0.92), y + r * 0.05); ctx.lineTo(sd * r * 0.3, y + r * 0.08); ctx.fill(); }
                disc(r * 0.34, "#1d1d1f"); ring(r * 0.34, SIL, r * 0.06); txt("B", 0, r * 0.04, r * 0.44, "#fff");
            },
            ["Rolls-Royce"] = r => { ctx.fillStyle = "#c9cfdb"; rrect(ctx, -r * 0.55, -r * 0.68, r * 1.1, r * 1.36, r * 0.08); ctx.fill(); ctx.fillStyle = "#1d1d1f"; rrect(ctx, -r * 0.46, -r * 0.58, r * 0.92, r * 1.16, r * 0.05); ctx.fill(); txt("R", -r * 0.12, -r * 0.16, r * 0.62, "#c9cfdb"); txt("R", r * 0.12, r * 0.22, r * 0.62, "#c9cfdb"); },
            ["Maserati"] = r =>
            {
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.62, r * 0.92, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.07; ctx.strokeStyle = "#1f3f8a"; ctx.stroke();
                line(Q(0, 0.7, 0, -0.55), r, "#1f3f8a", 0.1); line(Q(-0.32, -0.3, -0.3, 0.05, 0.3, 0.05, 0.32, -0.3), r, "#1f3f8a", 0.09);
                foreach (var x in new[] { -0.32, 0, 0.32 }) { double o = x != 0 ? 0.3 : 0; poly(Q(x, -0.72 + o, x + 0.1, -0.5 + o, x - 0.1, -0.5 + o), r, "#1f3f8a"); }
            },
            ["Bugatti"] = r =>
            {
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#c8102e"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#ffffff"; ctx.stroke();
                for (int k = 0; k < 30; k++) { double a = k / 30.0 * Math.PI * 2; ctx.beginPath(); ctx.arc(Math.cos(a) * r * 0.84, Math.sin(a) * r * 0.52, r * 0.025, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); }
                txt("EB", 0, r * 0.05, r * 0.55, "#fff", "italic 800");
            },
            ["Fiat"] = r => { ctx.fillStyle = "#b8233a"; rrect(ctx, -r * 0.85, -r * 0.6, r * 1.7, r * 1.2, r * 0.45); ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("FIAT", 0, r * 0.04, r * 0.5, "#fff"); },
        };

        sealed class Brand { public string n, say; }
        static readonly Brand[] BRANDS = new[] {
            ("Škoda", "Škoda"), ("Tatra", "Tatra"), ("BMW", "bé em vé"), ("Audi", "Audi"), ("Mercedes", "Mercedes"), ("Volkswagen", "Folksvágn"),
            ("Toyota", "Tojota"), ("Renault", "Reno"), ("Opel", "Opel"), ("Citroën", "Citroen"), ("Volvo", "Volvo"), ("Mitsubishi", "Micubiši"),
            ("Honda", "Honda"), ("Tesla", "Tesla"), ("Hyundai", "Hjundaj"), ("Ford", "Ford"), ("Mazda", "Mazda"), ("Subaru", "Subaru"),
            ("Kia", "Kia"), ("Nissan", "Nisan"), ("Fiat", "Fiat"), ("Peugeot", "Pežo"), ("Dacia", "Dačija"),
            ("Seat", "Seat"), ("Cupra", "Kupra"), ("Suzuki", "Suzuki"), ("Lexus", "Lexus"), ("Jeep", "Džíp"), ("Land Rover", "Lend rouvr"),
            ("Porsche", "Porše"), ("Ferrari", "Ferrari"), ("Lamborghini", "Lamborgini"), ("Mini", "Mini"), ("Chevrolet", "Ševrolet"), ("Lada", "Lada"),
            ("Infiniti", "Infiniti"), ("Polestar", "Poulstár"), ("BYD", "bé ypsilon dé"), ("MG", "em dží"), ("Bentley", "Bentli"), ("Rolls-Royce", "Rols rojs"),
            ("Maserati", "Mazerati"), ("Bugatti", "Bugati"),
            ("Alfa Romeo", "Alfa Romeo"), ("Jaguar", "Jaguár"), ("Aston Martin", "Eston Martin"), ("Smart", "Smart"), ("DS", "dé es"), ("Alpine", "Alpín"),
            ("Abarth", "Abart"), ("Lancia", "Lančija"), ("Saab", "Sáb"), ("McLaren", "Meklaren"), ("Lotus", "Lotus"), ("Koenigsegg", "Kénigsek"),
            ("Pagani", "Pagani"), ("Chrysler", "Krajsler"), ("Dodge", "Dodž"), ("Cadillac", "Kadilak"), ("Lincoln", "Linkoln"), ("GMC", "dží em sí"),
            ("Buick", "Bjuik"), ("RAM", "Rem"), ("Hummer", "Hamr"), ("Rivian", "Rivien"), ("Genesis", "Dženesis"), ("SsangYong", "Sangjong"),
            ("Isuzu", "Isuzu"), ("Daihatsu", "Dajhacu"), ("Geely", "Džílí"), ("Chery", "Čeri"), ("Lynk & Co", "Link end ko"), ("NIO", "Nió"),
            ("XPeng", "Ikspeng"), ("Great Wall", "Grejt vól"), ("Mahindra", "Mahindra"), ("Tata", "Tata"), ("Rover", "Rouvr"),
        }.Select(b => new Brand { n = b.Item1, say = b.Item2 }).ToArray();
        static readonly string[] COMMON = { "Škoda", "Volkswagen", "BMW", "Audi", "Mercedes", "Toyota", "Ford", "Renault", "Tesla", "Hyundai", "Kia", "Ferrari" };
        static void badge(Brand b, double x, double y, double w, bool label = false, bool chrome = false)
        {
            double r = w / 2;
            ctx.save(); ctx.translate(x, y);
            if (chrome)
            {
                // a chrome-rimmed emblem stuck on the door
                ctx.beginPath(); ctx.arc(0, r * 0.06, r * 1.08, 0, Math.PI * 2); ctx.fillStyle = "rgba(0,0,0,.25)"; ctx.fill();
                var cg = ctx.createLinearGradient(0, -r, 0, r); cg.addColorStop(0, "#ffffff"); cg.addColorStop(0.5, "#aeb5c0"); cg.addColorStop(1, "#eef1f5");
                ctx.beginPath(); ctx.arc(0, 0, r * 1.08, 0, Math.PI * 2); ctx.fillStyle = cg; ctx.fill();
                ctx.beginPath(); ctx.arc(0, 0, r * 0.94, 0, Math.PI * 2); ctx.fillStyle = "#ffffff"; ctx.fill();
            }
            else { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fillStyle = "#ffffff"; ctx.fill(); ctx.lineWidth = Math.max(1.5, r * 0.06); ctx.strokeStyle = INK; ctx.stroke(); }
            var im = b.n == "Mercedes" ? null : Logo(b.n); // its picture is mostly tiny writing, the drawn star is easier to see
            if (im != null)
            {
                double k = Math.min(r * 1.56 / im.width, r * 1.56 / im.height);
                ctx.drawImage(im, -im.width * k / 2, -im.height * k / 2, im.width * k, im.height * k);
            }
            else if (EMBLEMS.TryGetValue(b.n, out var em)) em(r * 0.82);
            else { ctx.font = $"800 {Math.round(Math.min(r * 0.5, r * 2.6 / Math.max(3, b.n.Length)))}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(b.n, 0, r * 0.04); }
            ctx.restore();
            if (label)
            {
                ctx.font = $"800 {Math.round(r * 0.34)}px \"Baloo 2\""; double tw = ctx.measureText(b.n).width;
                ctx.fillStyle = INK; rrect(ctx, x - tw / 2 - 10, y + r * 1.02, tw + 20, r * 0.48, r * 0.24); ctx.fill();
                ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(b.n, x, y + r * 1.27);
            }
        }
        static void badgePic(Brand b, double d, double k)
        {
            ctx.save(); ctx.scale(d / 100, d / 100); Build.put(Build.pic("brand" + b.n, 116, 116, k * d / 100, () => badge(b, 0, 0, 100, false, true)), 0, 0, 116, 116); ctx.restore();
        }

        // ---------- the game ----------
        enum Place { Street, Garages, Sticker, Parade }
        sealed class CarB { public Brand b; public BuildArt.CarLook look; public double x, y, s, shake, j, honk, drive, puff, come, open, peek, outK; }
        static readonly string[] ANIMALS_IN = { "🐻", "🐱", "🐼", "🐶", "🐰", "🦊", "🐵", "🐸", "🦁", "🐯", "🐷", "🐭" };
        const string PREF = "bublinky-brandsets";
        readonly AskRow row = new AskRow(); readonly List<CarB> found = new List<CarB>(); List<CarB> cars = new List<CarB>(); CarB target, shown, bare; // bare = the car that lost its badge
        Place place; int stars, set, gen; double pop, fly, paradeT, gy, gy2, k; bool @lock, fresh; Brand prev;
        bool land => W > H;

        void later(Action a, double ms) { int g = gen; setTimeout(() => { if (current == this && inGame && g == gen) a(); }, ms); }
        void layout()
        {
            row.layout(76); k = land ? Math.min(H / 560, W / 900) : W / 560;
            if (place == Place.Garages)
            {
                gy = H * (land ? 0.83 : 0.68); double s = Math.min(W * (land ? 0.27 : 0.4) / 200, (gy - row.bottom - 14) / 292);
                for (int i = 0; i < cars.Count; i++) { cars[i].s = s; cars[i].x = W * (land ? 0.27 + i * 0.46 : 0.26 + i * 0.48); cars[i].y = gy; }
                return;
            }
            gy = H * (land ? 0.79 : 0.49); gy2 = H * 0.8; double room = gy - row.bottom - 16;
            if (place == Place.Sticker)
            {
                gy = H * (land ? 0.7 : 0.56); room = gy - row.bottom - 16; if (bare != null) { bare.s = Math.min(W * (land ? 0.4 : 0.8) / 214, room / 146); bare.x = W / 2; bare.y = gy; }
                for (int i = 0; i < cars.Count; i++) { cars[i].s = Math.min(land ? H * 0.3 : W * 0.36, H * 0.24) / 100; cars[i].x = land ? W * (0.13 + i * 0.74) : W * (0.27 + i * 0.46); cars[i].y = land ? H * 0.65 : H * 0.77; }
                return;
            }
            for (int i = 0; i < cars.Count; i++)
            {
                var c = cars[i]; c.s = land ? Math.min(W * 0.4 / 214, room / 146) : Math.min(W * 0.76 / 214, Math.min(room, gy2 - gy - 26 * k) / 146); c.x = land ? W * (0.26 + i * 0.48) : W / 2; c.y = land || i == 0 ? gy : gy2;
            }
        }
        string question() => (place == Place.Sticker ? "Nalep značku " + target.b.n + "!" : "Kde je " + target.b.n + "?");
        void ask() { shown = target; say(question(), true); row.jump = 1; }
        void round(Place p)
        {
            gen++; place = p; @lock = false; fly = 0; bare = null; guide.until = 0; particles.Clear();
            var bs = shuffle(BRANDS.Where(b => COMMON.Contains(b.n) && b != prev && found.All(f => f.b != b))).Take(2).ToList(); var cols = shuffle(BuildArt.CAR_COLORS); var kinds = shuffle(BuildArt.CAR_KINDS); var who = shuffle(ANIMALS_IN);
            BuildArt.CarLook look(int i) => new BuildArt.CarLook { col = cols[i], kind = kinds[i], driver = who[i * 2], friend = who[i * 2 + 1] };
            cars = bs.Select((b, i) => new CarB { b = b, look = look(i) }).ToList(); target = shown = pick(cars); prev = target.b;
            if (place == Place.Sticker) bare = new CarB { b = target.b, look = look(2) };
            layout(); if (place == Place.Street) later(() => { if (!playReal("drive", 0.35)) tone(130, 0.4, "soft", 0.1, 190); }, 150);
            later(ask, place == Place.Street ? 1300 : fresh ? 1100 : 700); fresh = false;
        }
        void next() { iris = 0.001; round((Place)((stars + set) % 3)); }
        void start(int n) { set = n; stars = 0; found.Clear(); BuildArt.season = new[] { BuildArt.SPRING, BuildArt.AUTUMN, BuildArt.WINTER }[n % 3]; Build.dropPics(); }
        public override void enter(bool demo) { warmReal(); prev = null; fresh = true; start(PlayerPrefs.GetInt(PREF, 0)); round((Place)(set % 3)); }
        /// <summary>Screenshots: s, g, n or p (street, garages, sticker, parade), the number of the set, then "o" = answered.</summary>
        public override void debug(string arg)
        {
            start(arg.Length > 1 ? arg[1] - '0' : 0);
            if (arg[0] == 'p') { for (int i = 0; i < 5; i++) { round(Place.Street); found.Add(target); } parade(); paradeT = arg.Length > 2 ? 2.6 : 0; return; }
            round(arg[0] == 'g' ? Place.Garages : arg[0] == 'n' ? Place.Sticker : Place.Street); foreach (var c in cars) c.come = 1; if (arg.Length > 2) right(target);
        }
        public override void resize() => layout();
        public override void update(double dt)
        {
            row.update(dt); pop = Math.max(0, pop - dt * 2); if (place == Place.Parade) paradeT += dt; if (fly > 0) fly = Math.min(1, fly + dt * 2.2);
            foreach (var c in bare == null ? cars : cars.Append(bare))
            {
                c.come = Math.min(1, c.come + dt * 0.95); c.shake = Math.max(0, c.shake - dt * 2.5); c.j = Math.max(0, c.j - dt * 1.4); c.honk = Math.max(0, c.honk - dt); c.peek = Math.max(0, c.peek - dt);
                double want = c.outK > 0 || c == target && @lock ? 1 : c.peek > 0 ? 1 : 0; c.open += Math.max(-dt * 2.4, Math.min(dt * 2.4, want - c.open)); if (c.outK > 0) c.outK = Math.min(1, c.outK + dt * 1.1);
                if (c.drive > 0) { c.drive = Math.min(1.6, c.drive + dt * 0.9); c.puff -= dt; if (c.puff <= 0) { c.puff = 0.07; particles.Add(new Particle { x = carX(c) - 104 * c.s, y = c.y - 24 * c.s, vx = -rand(20, 70), vy = -rand(15, 50), g = -10, life = 0.8, size = rand(9, 17), color = "rgba(240,244,252,.85)" }); } }
            }
        }
        double carX(CarB c) => c.x + Math.sin(t * 35) * c.shake * 8 + c.drive * c.drive * W - (place == Place.Street ? Math.pow(1 - c.come, 3) * W * 1.1 : 0);
        double spinOf(CarB c) => (carX(c) - c.x) / (23 * c.s);
        static double hopOf(CarB c) => Math.abs(Math.sin(c.j * Math.PI * 2)) * Math.min(1, c.j * 1.5);

        // ---------- pictures ----------
        void road(double y, double cam) { BuildArt.street(y, k, cam); }
        void street(double cam)
        {
            cachedLayer("scene", "brandway" + BuildArt.season, BuildArt.tripSky); double far = gy - 66 * k;
            for (int i = 0; i < 4; i++) { double span = W * 1.3, x = ((i * W * 0.33 - cam * 0.05 + t * 6) % span + span) % span - W * 0.15; Scenes.cloud(x, H * (0.14 + i * 37 % 4 * 0.05), Math.min(W, H) * (0.05 + i % 2 * 0.018)); }
            BuildArt.town(far, k, cam + 300 * k, double.NaN, 0, set % 7); road(gy, cam); BuildArt.lamps(gy, k, cam, null); if (!land && place != Place.Sticker) road(gy2, cam + 200 * k);
        }
        void drawSide(CarB c, bool withBadge, double x, double y) => BuildArt.sideCar(c.look, x, y, c.s, spinOf(c), hopOf(c), c.honk > 0 ? 1 : 0, () => { if (withBadge) badgePic(c.b, BuildArt.BADGE, c.s); else hole(); });
        /// <summary>The empty place for the badge.</summary>
        static void hole()
        {
            double r = BuildArt.BADGE * 0.5 * (1 + Math.sin(t * 5) * 0.05); PetArt.flat(0, 0, r, r, "rgba(255,255,255,.55)"); ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.lineWidth = 3.4; ctx.strokeStyle = "#ffffff"; ctx.setLineDash(new double[] { 9, 7 }); ctx.stroke(); ctx.setLineDash(new double[0]); txt("?", 0, 2, 38, "rgba(43,35,64,.55)");
        }
        public override void draw()
        {
            if (place == Place.Garages) garages(); else if (place == Place.Parade) drawParade();
            else
            {
                street(0); if (place == Place.Street) foreach (var c in cars) drawSide(c, true, carX(c), c.y);
                else
                {
                    drawSide(bare, fly >= 1, carX(bare), bare.y);
                    foreach (var c in cars)
                    {
                        double d = c.s * 100, x = c.x + Math.sin(t * 35) * c.shake * 8, y = c.y + Math.sin(t * 2.4 + c.x) * 5, z = 1; if (c == target && fly >= 1) continue;
                        if (c == target && fly > 0) { double q = fly * fly * (3 - 2 * fly); x += (bare.x - x) * q; y += (bare.y + BuildArt.BADGE_Y * bare.s - y) * q - Math.sin(q * Math.PI) * H * 0.08; z = 1 + (BuildArt.BADGE * bare.s / d - 1) * q; }
                        else PetArt.flat(c.x, c.y + d * 0.62, d * 0.36, d * 0.06, "rgba(43,35,64,.2)");
                        ctx.save(); ctx.translate(x, y); ctx.scale(z, z); ctx.rotate(Math.sin(t * 1.8 + c.x) * 0.06); double g = d * 0.56 + Math.sin(t * 4) * 2; PetArt.flat(0, 0, g, g, "#ffffff"); PetArt.flat(0, 0, d * 0.53, d * 0.53, c.look.col); badgePic(c.b, d * 0.92, 1); ctx.restore();
                    }
                }
            }
            BuildArt.falling(0.5, 0); if (target != null && place != Place.Parade) row.draw(question(), @lock, 0.84, d => badgePic(shown.b, d * 2, 1)); if (place != Place.Parade) drawStarMeter(stars, pop);
        }
        void garages()
        {
            double s = cars[0].s, top = gy - 292 * s; cachedLayer("scene", "brandgar" + BuildArt.season + "|" + set, () => BuildArt.garageHouse(Math.min(top, gy * 0.42), gy, k));
            foreach (var c in cars.OrderBy(c => c.outK))
            {
                double q = c.outK * c.outK * (3 - 2 * c.outK), shx = Math.sin(t * 35) * c.shake * 6;
                BuildArt.garageDoor(c.x, gy, s, c.open, c.look.col, () =>
                {
                    ctx.save(); if (c.outK < 0.12) BuildArt.garageClip(c.x, gy, s, c.open); BuildArt.frontCar(c.look, c.x + shx, gy + (H * (land ? 0.1 : 0.16) * q - 8 * s * (1 - q)), s * (0.92 + q * (land ? 0.26 : 0.4)), hopOf(c), c.honk > 0 ? 1 : 0, () => badgePic(c.b, BuildArt.BADGE, s)); ctx.restore();
                });
                // the sign above the door
                double y = gy - 230 * s, d = 100 * s; ctx.save(); ctx.translate(c.x, y); ctx.rotate(Math.sin(t * 2 + c.x) * 0.03); PetArt.flat(0, 3 * s, d * 0.57, d * 0.57, "rgba(90,50,10,.22)"); PetArt.flat(0, 0, d * 0.56, d * 0.56, c.look.col); badgePic(c.b, d * 0.92, 1); ctx.restore();
            }
        }
        double paradeS => Math.min(W * (land ? 0.27 : 0.56) / 214, (gy - row.bottom) / 150);
        void drawParade()
        {
            double s = paradeS, step = 236 * s, u = paradeT * (W + step * 5.4) / 6.2; street(paradeT * 60 * k); if (!land) road(gy2, paradeT * 60 * k + 200 * k);
            for (int i = 0; i < found.Count; i++) { var c = found[i]; double x = u - step * (0.6 + i), y = land || i % 2 == 0 ? gy : gy2; if (!land) x = u - step * (0.6 + i * 0.8); if (x > -step && x < W + step) BuildArt.sideCar(c.look, x, y, s, u / (23 * s), Math.max(0, Math.sin(t * 7 - i)) * 0.35, 1, () => badgePic(c.b, BuildArt.BADGE, s)); }
        }

        // ---------- playing ----------
        void honk() { if (!playReal("horn")) VX.Play("honk"); }
        void parade()
        {
            gen++; place = Place.Parade; paradeT = 0; iris = 0.001; layout(); guide.until = 0; balloonParty(); playReal("drive", 0.6); later(honk, 1500); later(honk, 3300);
            later(() => { reward(); say("Výborně! Znáš všechna auta!", true); }, 5600); later(() => { PlayerPrefs.SetInt(PREF, set + 1); PlayerPrefs.Save(); start(set + 1); next(); }, 9000);
        }
        void right(CarB c)
        {
            @lock = true; shown = c; stars++; pop = 1; found.Add(new CarB { b = c.b, look = (bare ?? c).look }); say("Ano! " + c.b.n + "!", true); row.jump = 1; burst(c.x, c.y - 50 * c.s, "#ffc21a", 24, 320);
            if (place == Place.Garages) { tone(180, 0.5, "soft", 0.14, 320); later(() => { c.outK = 0.01; playReal("drive", 0.5); }, 450); later(() => { c.honk = 1.4; c.j = 1; honk(); burst(c.x, gy - 60 * c.s, c.look.col, 26, 340); }, 1350); }
            else
            {
                var car = bare ?? c; double wait = bare != null ? 520 : 0; if (bare != null) { fly = 0.01; chime(); }
                later(() => { car.honk = 1.4; car.j = 1; honk(); if (bare != null) burst(car.x, car.y - 47 * car.s, "#ffffff", 26, 360); }, wait); later(() => { car.drive = 0.01; if (!playReal("drive")) VX.Play("driveOff"); }, wait + 1000);
            }
            later(() => { if (stars >= 5) parade(); else next(); }, place == Place.Street ? 2500 : 3100);
        }
        public override void down(double x, double y, int id)
        {
            if (place == Place.Parade) { if (paradeT < 5) { buzz(10); burst(x, y, pick(BuildArt.CAR_COLORS), 14, 240); tone(880, 0.12, "triangle", 0.15, 1175); } return; }
            if (@lock) return; if (row.hit(x, y)) { ask(); return; }
            CarB c;
            if (place == Place.Garages) c = cars.FirstOrDefault(q => Math.abs(x - q.x) < 118 * q.s && y > gy - 292 * q.s && y < gy + 40 * q.s);
            else if (place == Place.Sticker) c = cars.FirstOrDefault(q => Math.hypot(x - q.x, y - q.y) < 66 * q.s);
            else c = cars.FirstOrDefault(q => q.come > 0.6 && Math.abs(x - carX(q)) < 112 * q.s && y > q.y - 146 * q.s && y < q.y + 24 * q.s);
            if (c == null) { if (place == Place.Sticker && Math.abs(x - bare.x) < 110 * bare.s && Math.abs(y - bare.y + 60 * bare.s) < 80 * bare.s) { bare.j = 0.5; ask(); } return; }
            buzz(15); if (c == target) { right(c); return; }
            c.shake = 1; c.peek = 1.3; shown = c; softNo(); say("To je " + c.b.n + ".", true); later(() => { if (!@lock) ask(); }, 1500);
        }
    }
}
