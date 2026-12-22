using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab
{
    public partial class PhysState
    {
        public const float PW = 700, PH = 500;
        public string Module = "pendulum";
        public string Mode = "series";
        public float L = 0.8f, G = 9.8f, Damp = 0.06f;
        public float V0 = 20f, Ang = 45f;
        public float M = 1f, K = 40f, A = 0.18f;
        public float Volt = 6f, R1 = 10f, R2 = 20f;
        public float T, Theta = 0.42f, Omega, ProjT;
        public List<float> Trail = new List<float>();
        public bool Running = true;
        float dotAcc;

        const float LampR = 6f;

        public void SetParam(string key, float v)
        {
            if (key == "L") { L = v; }
            else if (key == "G") { G = v; }
            else if (key == "damp") { Damp = v; }
            else if (key == "v0") { V0 = v; ProjT = 0; Trail.Clear(); }
            else if (key == "ang") { Ang = v; ProjT = 0; Trail.Clear(); }
            else if (key == "m") { M = v; }
            else if (key == "k") { K = v; }
            else if (key == "A") { A = v; }
            else if (key == "U") { Volt = v; }
            else if (key == "R1") { R1 = v; }
            else if (key == "R2") { R2 = v; }
            if (key == "L" || key == "G") { Theta = 0.42f; Omega = 0; Trail.Clear(); T = 0; }
            if (key == "k" || key == "m") T = 0;
            SetParamExtra(key, v);
        }

        public void ResetAll(bool hard)
        {
            T = 0; ProjT = 0; Trail.Clear();
            if (hard) { Theta = 0.42f; Omega = 0; }
            Running = true;
        }

        public void Nudge()
        {
            if (IsExtra(Module)) { NudgeExtra(); return; }
            if (Module == "pendulum") { Omega += 1.6f; Trail.Clear(); }
            else if (Module == "projectile") { ProjT = 0; Trail.Clear(); }
            else if (Module == "spring") { T = 0; }
            else { T = 0; }
        }

        public void Step(float dt)
        {
            if (!Running) return;
            if (IsExtra(Module)) { StepExtra(dt); return; }
            if (Module == "pendulum")
            {
                float sub = dt / 4f;
                for (int i = 0; i < 4; i++)
                {
                    float alpha = -(G / L) * (float)Math.Sin(Theta) - Damp * Omega;
                    Omega += alpha * sub;
                    Theta += Omega * sub;
                }
                T += dt;
                dotAcc += dt;
                if (dotAcc > 0.02f)
                {
                    dotAcc = 0;
                    Trail.Add(Theta);
                    if (Trail.Count > 320) Trail.RemoveAt(0);
                }
            }
            else if (Module == "projectile")
            {
                ProjT += dt;
                float vx = V0 * (float)Math.Cos(Ang * Math.PI / 180.0);
                float vy = V0 * (float)Math.Sin(Ang * Math.PI / 180.0);
                float flight = (2f * vy / Math.Max(0.1f, G));
                if (ProjT > flight + 1.0f) { ProjT = 0; Trail.Clear(); }
                dotAcc += dt;
                if (dotAcc > 0.01f)
                {
                    dotAcc = 0;
                    float yy = vy * ProjT - 0.5f * G * ProjT * ProjT;
                    if (yy >= 0) Trail.Add(ProjT);
                }
            }
            else if (Module == "spring") T += dt;
            else T += dt;
        }

        /* ---------- 通用绘制工具 ---------- */
        void Arrow(Graphics g, PointF from, PointF to, Pen pen)
        {
            g.DrawLine(pen, from, to);
            float ang = (float)Math.Atan2(to.Y - from.Y, to.X - from.X);
            float s = 8f;
            PointF p1 = new PointF(to.X - s * (float)Math.Cos(ang - 0.45f), to.Y - s * (float)Math.Sin(ang - 0.45f));
            PointF p2 = new PointF(to.X - s * (float)Math.Cos(ang + 0.45f), to.Y - s * (float)Math.Sin(ang + 0.45f));
            g.DrawLine(pen, to, p1);
            g.DrawLine(pen, to, p2);
        }

        public void Draw(Graphics g)
        {
            if (Module == "pendulum") DrawPendulum(g);
            else if (Module == "projectile") DrawProjectile(g);
            else if (Module == "spring") DrawSpring(g);
            else if (Module == "circuit") DrawCircuit(g);
            else if (Module == "lens") DrawLens(g);
            else if (Module == "wave") DrawWave(g);
            else if (Module == "lorentz") DrawLorentz(g);
            else DrawCollision(g);
        }

        /* ---------- 单摆 ---------- */
        void DrawPendulum(Graphics g)
        {
            float px = PW / 2, py = 118, scale = 300;
            float len = L * scale;
            float bx = px + len * (float)Math.Sin(Theta);
            float by = py + len * (float)Math.Cos(Theta);

            // 支架
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(px - 156, py - 8, 312, 9), Color.FromArgb(210, 170, 200, 230), Color.FromArgb(90, 110, 140, 170), LinearGradientMode.Vertical))
                Gfx.FillRound(g, b, new RectangleF(px - 156, py - 8, 312, 9), 4);
            using (Pen pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1f))
            {
                for (int i = 0; i < 13; i++)
                {
                    float x = px - 150 + i * 24;
                    g.DrawLine(pen, x, py - 8, x - 12, py - 24);
                }
            }
            using (Pen pen = new Pen(Color.FromArgb(70, 200, 220, 245), 2f))
                g.DrawLine(pen, px, py - 8, px, py - 2);

            // 参考弧
            using (Pen pen = new Pen(Color.FromArgb(46, 255, 255, 255), 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawArc(pen, px - len, py - len, len * 2, len * 2, 36, 108);
            }

            // 轨迹
            if (Trail.Count > 1)
            {
                for (int i = 1; i < Trail.Count; i++)
                {
                    float a1 = Trail[i - 1], a2 = Trail[i];
                    float x1 = px + len * (float)Math.Sin(a1), y1 = py + len * (float)Math.Cos(a1);
                    float x2 = px + len * (float)Math.Sin(a2), y2 = py + len * (float)Math.Cos(a2);
                    int alpha = (int)(60f * i / Trail.Count);
                    using (Pen pen = new Pen(Color.FromArgb(Math.Min(160, alpha + 20), 69, 214, 196), 2f))
                        g.DrawLine(pen, x1, y1, x2, y2);
                }
            }

            // 摆线
            using (Pen pen = new Pen(Color.FromArgb(190, 214, 236, 250), 2f))
                g.DrawLine(pen, px, py, bx, by);

            // 悬点
            using (SolidBrush b = new SolidBrush(Color.FromArgb(230, 220, 236, 248)))
                g.FillEllipse(b, px - 6, py - 6, 12, 12);
            using (Pen pen = new Pen(Color.FromArgb(110, 69, 214, 196), 2f))
                g.DrawEllipse(pen, px - 11, py - 11, 22, 22);

            // 摆球光晕
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(bx - 44, by - 44, 88, 88);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Color.FromArgb(80, 69, 214, 196);
                    b.SurroundColors = new Color[] { Color.FromArgb(0, 69, 214, 196) };
                    b.CenterPoint = new PointF(bx, by);
                    g.FillPath(b, p);
                }
            }
            // 摆球
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(bx - 20, by - 20, 40, 40), Color.FromArgb(120, 246, 236), Color.FromArgb(45, 172, 158), 60f))
                g.FillEllipse(b, bx - 20, by - 20, 40, 40);
            using (Pen pen = new Pen(Color.FromArgb(180, 190, 255, 245), 1.6f))
                g.DrawEllipse(pen, bx - 20, by - 20, 40, 40);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
                g.FillEllipse(b, bx - 11, by - 12, 8, 7);

            // 角度弧
            float ar = 70;
            float deg = Theta * 180f / (float)Math.PI;
            using (Pen pen = new Pen(Color.FromArgb(180, 242, 169, 59), 1.6f))
            {
                if (deg >= 0) g.DrawArc(pen, px - ar, py - ar, ar * 2, ar * 2, 90 - deg, deg);
                else g.DrawArc(pen, px - ar, py - ar, ar * 2, ar * 2, 90, deg);
            }
            float midRad = Theta / 2f;
            Gfx.Txt(g, "θ", Theme.M12, Color.FromArgb(210, 242, 169, 59),
                px + (ar + 16) * (float)Math.Sin(midRad) - 4, py + (ar + 16) * (float)Math.Cos(midRad) - 8);
            using (Pen pen = new Pen(Color.FromArgb(60, 242, 169, 59), 1f))
            {
                pen.DashStyle = DashStyle.Dot;
                g.DrawLine(pen, px, py, px, py + ar + 10);
            }

            // 文字
            Gfx.Txt(g, "g = " + G.ToString("0.0") + " m/s²", Theme.M13, Color.FromArgb(190, 214, 232, 248), 24, 30);
            Gfx.Txt(g, "L = " + L.ToString("0.00") + " m", Theme.M13, Color.FromArgb(150, 178, 198, 218), 24, 50);
            float Tt = (float)(2 * Math.PI * Math.Sqrt(L / Math.Max(0.1f, G)));
            Gfx.TxtR(g, "θ = " + (Theta * 180f / Math.PI).ToString("0.0") + "°", Theme.M13, Color.FromArgb(150, 178, 198, 218), PW - 24, 30);
            Gfx.TxtR(g, "T = " + Tt.ToString("0.000") + " s", Theme.M13, Color.FromArgb(150, 178, 198, 218), PW - 24, 50);

            // 摆长标注
            using (Pen pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, px + 12, py + 8, bx + 8, by - 10);
            }
        }

        /* ---------- 抛体 ---------- */
        void DrawProjectile(Graphics g)
        {
            float originX = 72, groundY = PH - 66;
            float ang = Ang * (float)Math.PI / 180f;
            float vx = V0 * (float)Math.Cos(ang), vy0 = V0 * (float)Math.Sin(ang);
            float gAcc = Math.Max(0.5f, G);

            List<PointF> pts = new List<PointF>();
            List<float> times = new List<float>();
            float maxX = 1, maxY = 1;
            for (float t = 0; t < 12f; t += 0.005f)
            {
                float x = vx * t;
                float y = vy0 * t - 0.5f * gAcc * t * t;
                if (y < 0 && t > 0.05f) break;
                pts.Add(new PointF(x, -y));
                times.Add(t);
                if (x > maxX) maxX = x;
                if (-y > maxY) maxY = -y;
            }
            float availW = PW - originX - 70, availH = groundY - 80;
            float scale = Math.Min(availW / Math.Max(1f, maxX), availH / Math.Max(1f, maxY));
            if (scale > 40f) scale = 40f;

            // 天空
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(0, groundY - 340, PW, 340), Color.FromArgb(0, 69, 214, 196), Color.FromArgb(16, 69, 214, 196), LinearGradientMode.Vertical))
                g.FillRectangle(b, 0, groundY - 340, PW, 340);

            // 高度参考线
            using (Pen pen = new Pen(Color.FromArgb(16, 255, 255, 255), 1f))
            {
                for (int i = 1; i <= 4; i++)
                {
                    float y = groundY - availH * i / 4f;
                    g.DrawLine(pen, 40, y, PW - 40, y);
                }
            }
            // 地面
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(0, groundY, PW, 60), Color.FromArgb(26, 69, 214, 196), Color.FromArgb(4, 69, 214, 196), LinearGradientMode.Vertical))
                g.FillRectangle(b, 0, groundY, PW, 60);
            using (Pen pen = new Pen(Color.FromArgb(110, 69, 214, 196), 2f))
                g.DrawLine(pen, 24, groundY, PW - 24, groundY);
            using (Pen pen = new Pen(Color.FromArgb(30, 69, 214, 196), 1f))
            {
                for (int x = 30; x < PW; x += 26) g.DrawLine(pen, x, groundY + 2, x - 10, groundY + 14);
            }

            // 预测轨迹
            using (Pen pen = new Pen(Color.FromArgb(70, 214, 232, 248), 1.4f))
            {
                pen.DashStyle = DashStyle.Dash;
                for (int i = 1; i < pts.Count; i++)
                    g.DrawLine(pen, originX + pts[i - 1].X * scale, groundY + pts[i - 1].Y * scale,
                                   originX + pts[i].X * scale, groundY + pts[i].Y * scale);
            }

            // 已飞轨迹
            float tNow = ProjT;
            int upTo = 0;
            while (upTo < times.Count && times[upTo] <= tNow) upTo++;
            for (int i = 1; i < upTo; i++)
            {
                int alpha = (int)(90 + 165f * i / Math.Max(1, upTo));
                using (Pen pen = new Pen(Color.FromArgb(Math.Min(255, alpha), 242, 169, 59), 3f))
                {
                    pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, originX + pts[i - 1].X * scale, groundY + pts[i - 1].Y * scale,
                                   originX + pts[i].X * scale, groundY + pts[i].Y * scale);
                }
            }

            // 等时间点
            float stepT = 0.1f;
            for (float t = 0; t <= times[times.Count - 1]; t += stepT)
            {
                float x = vx * t, y = vy0 * t - 0.5f * gAcc * t * t;
                if (y < -0.001f) continue;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(170, 242, 169, 59)))
                    g.FillEllipse(b, originX + x * scale - 2.5f, groundY - y * scale - 2.5f, 5, 5);
            }

            // 顶点与射程
            float apexT = vy0 / gAcc;
            float apexH = vy0 * apexT - 0.5f * gAcc * apexT * apexT;
            float apexX = vx * apexT;
            if (apexH > 0)
            {
                float ax = originX + apexX * scale, ay = groundY - apexH * scale;
                using (Pen pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    g.DrawLine(pen, ax, ay, ax, groundY);
                    g.DrawLine(pen, originX, ay, ax, ay);
                }
                Gfx.Txt(g, "H " + apexH.ToString("0.0") + " m", Theme.M11, Color.FromArgb(170, 214, 232, 248), ax + 10, ay - 40);
            }
            float range = maxX;
            using (Pen pen = new Pen(Color.FromArgb(90, 69, 214, 196), 1f))
            {
                g.DrawLine(pen, originX, groundY + 22, originX + range * scale, groundY + 22);
                g.DrawLine(pen, originX, groundY + 17, originX, groundY + 27);
                g.DrawLine(pen, originX + range * scale, groundY + 17, originX + range * scale, groundY + 27);
            }
            Gfx.TxtC(g, "R " + range.ToString("0.0") + " m", Theme.M11, Color.FromArgb(160, 125, 240, 224), originX + range * scale / 2f, groundY + 27);

            // 炮身
            float bl = 68f;
            float mx = originX + bl * (float)Math.Cos(ang), my = groundY - 6 - bl * (float)Math.Sin(ang);
            float px = originX, py = groundY - 6;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(210, 10, 16, 26)))
                g.FillEllipse(b, originX - 26, groundY - 9, 30, 12);
            using (Pen pen = new Pen(Color.FromArgb(245, 22, 30, 46), 20f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                g.DrawLine(pen, px, py, mx, my);
            }
            using (Pen pen = new Pen(Color.FromArgb(240, 168, 190, 216), 13f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                g.DrawLine(pen, px + 2 * (float)Math.Cos(ang), py - 2 * (float)Math.Sin(ang), mx, my);
            }
            using (Pen pen = new Pen(Color.FromArgb(235, 238, 246, 254), 6f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                g.DrawLine(pen, px + 4 * (float)Math.Cos(ang), py - 4 * (float)Math.Sin(ang), mx - 3 * (float)Math.Cos(ang), my + 3 * (float)Math.Sin(ang));
            }
            using (Pen pen = new Pen(Color.FromArgb(240, 226, 238, 250), 2.4f))
                g.DrawEllipse(pen, mx - 7, my - 7, 14, 14);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(245, 14, 20, 32)))
                Gfx.FillRound(g, b, new RectangleF(originX - 22, groundY - 16, 30, 12), 5);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(235, 120, 138, 162)))
                g.FillEllipse(b, originX - 30, groundY - 12, 12, 12);

            // 小球
            float curX = vx * tNow, curY = vy0 * tNow - 0.5f * gAcc * tNow * tNow;
            float bx = originX + curX * scale, by = groundY - curY * scale;
            if (tNow > 0 && curY >= -0.5f)
            {
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddEllipse(bx - 26, by - 26, 52, 52);
                    using (PathGradientBrush b = new PathGradientBrush(p))
                    {
                        b.CenterColor = Color.FromArgb(80, 242, 169, 59);
                        b.SurroundColors = new Color[] { Color.FromArgb(0, 242, 169, 59) };
                        b.CenterPoint = new PointF(bx, by);
                        g.FillPath(b, p);
                    }
                }
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 246, 214, 140)))
                    g.FillEllipse(b, bx - 9, by - 9, 18, 18);
                using (Pen pen = new Pen(Color.FromArgb(200, 255, 255, 255), 1.2f))
                    g.DrawEllipse(pen, bx - 9, by - 9, 18, 18);

                // 速度矢量
                float cvx = vx, cvy = vy0 - gAcc * tNow;
                using (Pen pen = new Pen(Color.FromArgb(225, 125, 240, 224), 2.4f))
                    Arrow(g, new PointF(bx, by), new PointF(bx + cvx * 4.6f, by - cvy * 4.6f), pen);
            }

            Gfx.Txt(g, "v₀ = " + V0.ToString("0.0") + " m/s", Theme.M13, Color.FromArgb(190, 214, 232, 248), 24, 30);
            Gfx.Txt(g, "θ = " + Ang.ToString("0") + "°   g = " + G.ToString("0.0") + " m/s²", Theme.M13, Color.FromArgb(150, 178, 198, 218), 24, 50);
            Gfx.TxtR(g, "t = " + tNow.ToString("0.00") + " s", Theme.M13, Color.FromArgb(150, 178, 198, 218), PW - 24, 30);
        }

        /* ---------- 弹簧振子 ---------- */
        void DrawSpring(Graphics g)
        {
            float cx = PW / 2f - 40;
            float ceil = 86;
            float natLen = 196;
            float pxPerM = 380;
            float omega = (float)Math.Sqrt(K / Math.Max(0.05f, M));
            float x = A * (float)Math.Cos(omega * T);
            float blockW = 74, blockH = 62;
            float blockTop = ceil + natLen + x * pxPerM;
            float blockCx = cx, blockCy = blockTop + blockH / 2f;

            // 天花板
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(cx - 110, ceil - 12, 220, 12), Color.FromArgb(200, 170, 200, 230), Color.FromArgb(80, 110, 140, 170), LinearGradientMode.Vertical))
                Gfx.FillRound(g, b, new RectangleF(cx - 110, ceil - 12, 220, 12), 4);
            using (Pen pen = new Pen(Color.FromArgb(44, 255, 255, 255), 1f))
            {
                for (int i = 0; i < 11; i++)
                    g.DrawLine(pen, cx - 100 + i * 20, ceil - 12, cx - 112 + i * 20, ceil - 26);
            }

            // 平衡位置
            using (Pen pen = new Pen(Color.FromArgb(44, 255, 255, 255), 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, cx - 96, ceil + natLen + blockH / 2f, cx + blockW / 2 + 70, ceil + natLen + blockH / 2f);
            }
            Gfx.TxtR(g, "平衡位置", Theme.F10, Color.FromArgb(100, 255, 255, 255), cx - 100, ceil + natLen + blockH / 2f - 16);

            // 弹簧
            using (Pen pen = new Pen(Color.FromArgb(220, 125, 240, 224), 2.4f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                List<PointF> pts = new List<PointF>();
                float top = ceil, bottom = blockTop - 4;
                pts.Add(new PointF(cx, top));
                int coils = 11;
                float span = (bottom - top - 24);
                pts.Add(new PointF(cx, top + 12));
                for (int i = 0; i < coils; i++)
                {
                    float y0 = top + 12 + span * i / coils;
                    float y1 = top + 12 + span * (i + 1) / coils;
                    pts.Add(new PointF(cx + (i % 2 == 0 ? 20 : -20), (y0 + y1) / 2f));
                }
                pts.Add(new PointF(cx, bottom - 10));
                pts.Add(new PointF(cx, bottom));
                for (int i = 1; i < pts.Count; i++) g.DrawLine(pen, pts[i - 1], pts[i]);
            }

            // 方块
            RectangleF blk = new RectangleF(blockCx - blockW / 2, blockTop, blockW, blockH);
            using (GraphicsPath p = Gfx.Round(blk, 9))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(blk, Color.FromArgb(150, 124, 246), Color.FromArgb(78, 66, 170), 60f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(150, 190, 180, 255), 1.4f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, "m", Theme.M13, Color.FromArgb(235, 240, 255), blockCx, blockTop + 20);

            // 位移标注
            using (Pen pen = new Pen(Color.FromArgb(150, 242, 169, 59), 1.4f))
            {
                float y0 = ceil + natLen + blockH / 2f;
                g.DrawLine(pen, cx + blockW / 2 + 18, y0, cx + blockW / 2 + 18, blockCy);
            }
            Gfx.Txt(g, "x = " + (x * 100).ToString("0.0") + " cm", Theme.M11, Color.FromArgb(190, 242, 169, 59), cx + blockW / 2 + 26, blockCy - 10);

            // 能量面板
            float panelX = PW - 158, panelY = 104, panelW = 132, panelH = 300;
            RectangleF pr = new RectangleF(panelX, panelY, panelW, panelH);
            using (GraphicsPath p = Gfx.Round(pr, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(10, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(26, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, "E N E R G Y", Theme.F9, Color.FromArgb(120, 255, 255, 255), panelX + panelW / 2f, panelY + 12);

            float ek = 0.5f * M * omega * omega * A * A * (float)Math.Sin(omega * T) * (float)Math.Sin(omega * T);
            float ep = 0.5f * K * A * A * (float)Math.Cos(omega * T) * (float)Math.Cos(omega * T);
            float et = Math.Max(0.0001f, ek + ep);
            float barY = panelY + 58, barH = 150, barW = 22;
            DrawEnergyBar(g, panelX + 22, barY, barW, barH, ek / et, Color.FromArgb(242, 169, 59), "Ek", ek);
            DrawEnergyBar(g, panelX + 70, barY, barW, barH, ep / et, Color.FromArgb(69, 214, 196), "Ep", ep);
            Gfx.TxtC(g, "E总 = " + et.ToString("0.000") + " J", Theme.M10, Color.FromArgb(180, 214, 232, 248), panelX + panelW / 2f, panelY + panelH - 26);

            // 顶部数据
            Gfx.Txt(g, "m = " + M.ToString("0.00") + " kg    k = " + K.ToString("0") + " N/m", Theme.M13, Color.FromArgb(190, 214, 232, 248), 24, 30);
            Gfx.Txt(g, "A = " + (A * 100).ToString("0") + " cm", Theme.M13, Color.FromArgb(150, 178, 198, 218), 24, 50);
        }

        void DrawEnergyBar(Graphics g, float x, float y, float w, float h, float ratio, Color c, string label, float val)
        {
            using (GraphicsPath p = Gfx.Round(new RectangleF(x, y, w, h), w / 2f))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
            {
                g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(22, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            float fh = Math.Max(4, h * Math.Max(0, Math.Min(1, ratio)));
            float rad = Math.Min(w / 2f, fh / 2f);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(x, y + h - fh, w, fh), c, Gfx.A(c, 80), LinearGradientMode.Vertical))
                Gfx.FillRound(g, b, new RectangleF(x, y + h - fh, w, fh), rad);
            Gfx.TxtC(g, label, Theme.M11, Color.FromArgb(190, 255, 255, 255), x + w / 2f, y + h + 8);
            Gfx.TxtC(g, val.ToString("0.00"), Theme.M10, Gfx.A(c, 220), x + w / 2f, y + h + 26);
        }

        /* ---------- 电路 ---------- */
        public float RTotal()
        {
            if (Mode == "parallel") return (R1 * R2) / Math.Max(0.01f, R1 + R2);
            return R1 + R2;
        }
        public float Current() { return Volt / Math.Max(0.01f, RTotal()); }
        public float LampPower() { return Current() * Current() * LampR; }

        void DrawCircuit(Graphics g)
        {
            float L = 104, R = PW - 104, T = 126, B = PH - 96;
            float midY = (T + B) / 2f;
            float w = R - L;
            bool par = Mode == "parallel";

            Pen wire = new Pen(Color.FromArgb(130, 198, 218, 240), 2.6f);
            Pen flow = new Pen(Color.FromArgb(150, 125, 240, 224), 2.6f);
            flow.DashPattern = new float[] { 2.2f, 9f };
            flow.DashOffset = -(T * 60f) % 100f;

            // 主回路分段（避开元件）
            List<PointF[]> segs = new List<PointF[]>();
            // 左竖：上→电池上，电池下→下
            segs.Add(new PointF[] { new PointF(L, T), new PointF(L, midY - 36) });
            segs.Add(new PointF[] { new PointF(L, midY + 36), new PointF(L, B) });
            // 底
            segs.Add(new PointF[] { new PointF(L, B), new PointF(R, B) });
            // 右竖
            segs.Add(new PointF[] { new PointF(R, B), new PointF(R, midY + 30) });
            segs.Add(new PointF[] { new PointF(R, midY - 30), new PointF(R, T) });

            if (!par)
            {
                float r1x = L + w * 0.34f, r2x = L + w * 0.66f;
                float rw = 62, rh = 34;
                segs.Add(new PointF[] { new PointF(L, T), new PointF(r1x - rw / 2, T) });
                segs.Add(new PointF[] { new PointF(r1x + rw / 2, T), new PointF(r2x - rw / 2, T) });
                segs.Add(new PointF[] { new PointF(r2x + rw / 2, T), new PointF(R, T) });
            }
            else
            {
                float xA = L + w * 0.30f, xB = L + w * 0.70f;
                float y1 = T + 72, y2 = T + 178;
                float mid = (xA + xB) / 2f, rw = 62;
                segs.Add(new PointF[] { new PointF(L, T), new PointF(xA, T) });
                segs.Add(new PointF[] { new PointF(xA, T), new PointF(xB, T) });
                segs.Add(new PointF[] { new PointF(xB, T), new PointF(R, T) });
                segs.Add(new PointF[] { new PointF(xA, T), new PointF(xA, y2) });
                segs.Add(new PointF[] { new PointF(xB, T), new PointF(xB, y2) });
                segs.Add(new PointF[] { new PointF(xA, y1), new PointF(mid - rw / 2, y1) });
                segs.Add(new PointF[] { new PointF(mid + rw / 2, y1), new PointF(xB, y1) });
                segs.Add(new PointF[] { new PointF(xA, y2), new PointF(mid - rw / 2, y2) });
                segs.Add(new PointF[] { new PointF(mid + rw / 2, y2), new PointF(xB, y2) });

                // 节点
                using (SolidBrush b = new SolidBrush(Color.FromArgb(230, 226, 240, 252)))
                {
                    g.FillEllipse(b, xA - 4, T - 4, 8, 8);
                    g.FillEllipse(b, xB - 4, T - 4, 8, 8);
                    g.FillEllipse(b, xA - 3, y1 - 3, 6, 6);
                    g.FillEllipse(b, xB - 3, y1 - 3, 6, 6);
                    g.FillEllipse(b, xA - 3, y2 - 3, 6, 6);
                    g.FillEllipse(b, xB - 3, y2 - 3, 6, 6);
                }
            }

            foreach (PointF[] s in segs)
            {
                g.DrawLine(wire, s[0], s[1]);
                g.DrawLine(flow, s[0], s[1]);
            }

            // 电池
            using (Pen pen = new Pen(Color.FromArgb(230, 226, 240, 252), 3.4f))
            {
                g.DrawLine(pen, L - 22, midY - 18, L + 22, midY - 18);
                g.DrawLine(pen, L - 13, midY - 5, L + 13, midY - 5);
                g.DrawLine(pen, L - 22, midY + 8, L + 22, midY + 8);
                g.DrawLine(pen, L - 13, midY + 21, L + 13, midY + 21);
            }
            Gfx.TxtR(g, "U = " + Volt.ToString("0.0") + " V", Theme.M11, Color.FromArgb(170, 214, 232, 248), L - 26, midY - 12);
            Gfx.Txt(g, "+", Theme.M12, Color.FromArgb(200, 255, 255, 255), L + 26, midY - 30);

            // 灯泡
            float lampP = LampPower();
            float bright = Math.Max(0.08f, Math.Min(1f, lampP / 10f));
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(R - 58, midY - 58, 116, 116);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Color.FromArgb((int)(90 * bright), 255, 208, 120);
                    b.SurroundColors = new Color[] { Color.FromArgb(0, 255, 208, 120) };
                    b.CenterPoint = new PointF(R, midY);
                    g.FillPath(b, p);
                }
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(70 + 170 * bright), 255, 226, 160)))
                g.FillEllipse(b, R - 22, midY - 22, 44, 44);
            using (Pen pen = new Pen(Color.FromArgb(225, 255, 240, 198), 1.8f))
                g.DrawEllipse(pen, R - 22, midY - 22, 44, 44);
            using (Pen pen = new Pen(Color.FromArgb(190, 120, 84, 26), 1.8f))
            {
                g.DrawLine(pen, R - 8, midY - 8, R + 8, midY + 8);
                g.DrawLine(pen, R + 8, midY - 8, R - 8, midY + 8);
            }
            Gfx.Txt(g, "LAMP", Theme.F9, Color.FromArgb(140, 255, 236, 190), R + 30, midY - 8);
            Gfx.Txt(g, "P = " + lampP.ToString("0.00") + " W", Theme.M11, Color.FromArgb(190, 255, 226, 160), R + 30, midY + 8);

            // 电阻
            if (!par)
            {
                float r1x = L + w * 0.34f, r2x = L + w * 0.66f;
                DrawResistor(g, r1x, T, 62, 34, "R₁ = " + R1.ToString("0") + " Ω");
                DrawResistor(g, r2x, T, 62, 34, "R₂ = " + R2.ToString("0") + " Ω");
            }
            else
            {
                float xA = L + w * 0.30f, xB = L + w * 0.70f;
                float y1 = T + 72, y2 = T + 178;
                DrawResistor(g, (xA + xB) / 2f, y1, 62, 34, "R₁ = " + R1.ToString("0") + " Ω");
                DrawResistor(g, (xA + xB) / 2f, y2, 62, 34, "R₂ = " + R2.ToString("0") + " Ω");
                Gfx.Txt(g, "并联", Theme.F10, Color.FromArgb(140, 125, 240, 224), xB + 12, y1 - 26);
            }

            // 电流方向箭头
            using (Pen pen = new Pen(Color.FromArgb(225, 242, 169, 59), 2f))
            {
                Arrow(g, new PointF(L + w * 0.16f, T), new PointF(L + w * 0.16f + 26, T), pen);
                Arrow(g, new PointF(L + w * 0.58f, B), new PointF(L + w * 0.58f - 26, B), pen);
                Arrow(g, new PointF(L, T + 62), new PointF(L, T + 36), pen);
                Arrow(g, new PointF(R, midY + 42), new PointF(R, midY + 68), pen);
            }

            Gfx.Txt(g, "I = " + Current().ToString("0.000") + " A", Theme.M13, Color.FromArgb(190, 214, 232, 248), 24, 30);
            Gfx.Txt(g, (par ? "并联" : "串联") + "电路    R总 = " + RTotal().ToString("0.0") + " Ω", Theme.M13, Color.FromArgb(150, 178, 198, 218), 24, 50);
        }

        void DrawResistor(Graphics g, float cx, float cy, float w, float h, string label)
        {
            RectangleF r = new RectangleF(cx - w / 2, cy - h / 2, w, h);
            using (GraphicsPath p = Gfx.Round(r, 6))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(240, 16, 24, 38))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(190, 214, 232, 248), 2f)) g.DrawPath(pen, p);
            }
            // 锯齿
            using (Pen pen = new Pen(Color.FromArgb(120, 214, 232, 248), 1.4f))
            {
                float x0 = r.X + 10, x1 = r.Right - 10, y = cy, amp = 7;
                PointF prev = new PointF(x0, y);
                int n = 6;
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + (x1 - x0) * (i + 0.5f) / n;
                    float yy = y + (i % 2 == 0 ? -amp : amp);
                    g.DrawLine(pen, prev, new PointF(x, yy));
                    prev = new PointF(x, yy);
                }
                g.DrawLine(pen, prev, new PointF(x1, y));
            }
            Gfx.TxtC(g, label, Theme.M11, Color.FromArgb(200, 214, 232, 248), cx, r.Y - 22);
        }
    }

    /* ================= 物理界面 ================= */
    public partial class LabForm
    {
        void DrawPhys(Graphics g)
        {
            float top = 72 + 18f, pad = 20f, h = H - top - 20f;
            RectangleF left = new RectangleF(pad, top, 212, h);
            RectangleF right = new RectangleF(W - pad - 300, top, 300, h);
            RectangleF center = new RectangleF(left.Right + 16, top, right.X - 16 - (left.Right + 16), h);
            DrawPhysModules(g, left);
            DrawPhysStage(g, center);
            DrawPhysPanel(g, right);
        }

        static string[] ModIds = new string[] { "pendulum", "projectile", "spring", "circuit", "lens", "wave", "lorentz", "collision" };
        static string[] ModNames = new string[] { "单摆", "抛体运动", "弹簧振子", "电路实验", "凸透镜成像", "机械波", "洛伦兹力", "碰撞实验" };
        static string[] ModSubs = new string[] { "简谐运动", "斜抛轨迹", "能量转化", "串并联", "高斯公式", "波的传播", "圆周运动", "动量守恒" };

        void DrawPhysModules(Graphics g, RectangleF r)
        {
            Panel(g, r);
            PanelHeader(g, r, "实验模块", "8 项");
            bool showCard = r.Height >= 700;
            float itemH = Math.Min(54f, (r.Height - 52 - (showCard ? 116 : 8) - 74) / 8f - 8);
            if (itemH < 38f) itemH = 38f;
            float gap = 8;
            for (int i = 0; i < 8; i++)
            {
                RectangleF item = new RectangleF(r.X + 10, r.Y + 52 + i * (itemH + gap), r.Width - 20, itemH);
                bool active = Phys.Module == ModIds[i];
                bool hover = item.Contains(mouse);
                using (GraphicsPath p = Gfx.Round(item, 12))
                {
                    Color fill = active ? Color.FromArgb(30, 69, 214, 196) : hover ? Color.FromArgb(16, 255, 255, 255) : Color.FromArgb(0, 255, 255, 255);
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                    if (active)
                        using (Pen pen = new Pen(Color.FromArgb(90, 69, 214, 196), 1f)) g.DrawPath(pen, p);
                }
                float ic = Math.Min(28f, itemH - 18f);
                DrawModIcon(g, new RectangleF(item.X + 10, item.Y + (itemH - ic) / 2f, ic, ic), ModIds[i], active);
                Gfx.Txt(g, ModNames[i], Theme.F13, active ? Theme.Text : Color.FromArgb(215, 226, 239), item.X + 48, item.Y + (itemH - 34) / 2f + 1);
                if (itemH >= 46)
                    Gfx.Txt(g, ModSubs[i], Theme.F9, active ? Color.FromArgb(160, 125, 240, 224) : Theme.Dim, item.X + 48, item.Y + (itemH - 34) / 2f + 20);
                if (active)
                    using (SolidBrush b = new SolidBrush(Theme.Cyan))
                        g.FillEllipse(b, item.Right - 14, item.Y + itemH / 2f - 2.5f, 5, 5);
                AddHit(item, "module|" + ModIds[i]);
            }

            float ny = r.Y + 52 + 8 * (itemH + gap) + 4;
            using (Pen p = new Pen(Color.FromArgb(22, 255, 255, 255)))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawLine(p, r.X + 14, ny, r.Right - 14, ny);
            }
            Gfx.Wrap(g, "八个模块共用一套参数面板：拖动滑块立即改变物理量，画布实时重算，切换模块自动恢复运行。",
                Theme.F10, Theme.Dim, r.X + 14, ny + 10, r.Width - 28, 6);
            RectangleF mb = new RectangleF(r.X + 10, ny + 76, r.Width - 20, 34);
            EdButton(g, mb, "★ 我的实验：保存 / 载入", true, Theme.Amber);
            AddHit(mb, "edit|preset");

            // 底部快捷键
            if (!showCard) return;
            RectangleF sc = new RectangleF(r.X + 10, r.Bottom - 96, r.Width - 20, 82);
            using (GraphicsPath p = Gfx.Round(sc, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(8, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.Txt(g, "快捷键", Theme.F9, Theme.Dim, sc.X + 12, sc.Y + 9);
            Gfx.Txt(g, "空格", Theme.M11, Color.FromArgb(170, 125, 240, 224), sc.X + 14, sc.Y + 30);
            Gfx.Txt(g, "暂停 / 继续", Theme.F10, Color.FromArgb(190, 205, 220, 236), sc.X + 56, sc.Y + 31);
            Gfx.Txt(g, "R", Theme.M11, Color.FromArgb(170, 125, 240, 224), sc.X + 14, sc.Y + 53);
            Gfx.Txt(g, "复位实验", Theme.F10, Color.FromArgb(190, 205, 220, 236), sc.X + 56, sc.Y + 53);
        }

        void DrawModIcon(Graphics g, RectangleF r, string id, bool active)
        {
            Color c = active ? Theme.Mint : Color.FromArgb(150, 168, 188, 210);
            using (Pen pen = new Pen(c, 1.5f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
                using (GraphicsPath bgp = Gfx.Round(r, 8))
                {
                    using (SolidBrush b = new SolidBrush(active ? Color.FromArgb(26, 69, 214, 196) : Color.FromArgb(10, 255, 255, 255)))
                        g.FillPath(b, bgp);
                    using (Pen bp = new Pen(active ? Color.FromArgb(70, 69, 214, 196) : Color.FromArgb(20, 255, 255, 255), 1f))
                        g.DrawPath(bp, bgp);
                }
                if (id == "pendulum")
                {
                    g.DrawLine(pen, cx, r.Y + 7, cx, r.Y + 14);
                    g.DrawLine(pen, cx - 7, r.Y + 7, cx + 7, r.Y + 7);
                    g.DrawLine(pen, cx, r.Y + 14, cx + 5, r.Y + 22);
                    using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, cx + 2, r.Y + 20, 6, 6);
                }
                else if (id == "projectile")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddBezier(r.X + 6, r.Y + 23, r.X + 10, r.Y + 8, r.X + 18, r.Y + 6, r.X + 23, r.Y + 14);
                        g.DrawPath(pen, p);
                    }
                    using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, r.X + 20, r.Y + 12, 5, 5);
                    g.DrawLine(pen, r.X + 5, r.Y + 23, r.X + 25, r.Y + 23);
                }
                else if (id == "spring")
                {
                    g.DrawLine(pen, cx - 8, r.Y + 6, cx + 8, r.Y + 6);
                    PointF prev = new PointF(cx, r.Y + 6);
                    for (int i = 0; i < 4; i++)
                    {
                        float y = r.Y + 9 + i * 4;
                        g.DrawLine(pen, prev, new PointF(cx + (i % 2 == 0 ? 6 : -6), y));
                        prev = new PointF(cx + (i % 2 == 0 ? 6 : -6), y);
                    }
                    g.DrawLine(pen, prev, new PointF(cx, r.Y + 25));
                    using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, cx - 7, r.Y + 25, 14, 4);
                }
                else if (id == "circuit")
                {
                    using (GraphicsPath p = Gfx.Round(new RectangleF(r.X + 7, r.Y + 8, 16, 14), 3))
                        g.DrawPath(pen, p);
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillRectangle(b, r.X + 13, r.Y + 8, 4, 5);
                        g.FillRectangle(b, r.X + 18, r.Y + 18, 4, 4);
                    }
                }
                else if (id == "lens")
                {
                    using (Pen lp = new Pen(c, 1.2f))
                        g.DrawEllipse(lp, cx - 4, r.Y + 6, 8, 19);
                    using (Pen ap = new Pen(Color.FromArgb(150, c.R, c.G, c.B), 1f))
                    {
                        ap.DashStyle = DashStyle.Dash;
                        g.DrawLine(ap, r.X + 4, r.Y + 15.5f, r.X + 26, r.Y + 15.5f);
                    }
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillEllipse(b, r.X + 7, r.Y + 13.5f, 4, 4);
                        g.FillEllipse(b, r.X + 19, r.Y + 13.5f, 4, 4);
                    }
                }
                else if (id == "wave")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddBezier(r.X + 5, r.Y + 15, r.X + 10, r.Y + 4, r.X + 15, r.Y + 4, r.X + 20, r.Y + 15);
                        p.AddBezier(r.X + 20, r.Y + 15, r.X + 22, r.Y + 22, r.X + 24, r.Y + 22, r.X + 25, r.Y + 20);
                        g.DrawPath(pen, p);
                    }
                    using (Pen ap = new Pen(Color.FromArgb(120, c.R, c.G, c.B), 1f))
                    {
                        ap.DashStyle = DashStyle.Dash;
                        g.DrawLine(ap, r.X + 5, r.Y + 15, r.X + 25, r.Y + 15);
                    }
                }
                else if (id == "lorentz")
                {
                    using (Pen ap = new Pen(Color.FromArgb(150, c.R, c.G, c.B), 1.1f))
                    {
                        ap.DashStyle = DashStyle.Dash;
                        g.DrawEllipse(ap, cx - 8, r.Y + 7, 16, 16);
                    }
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillEllipse(b, cx + 5, r.Y + 13, 4, 4);
                        g.FillEllipse(b, cx - 9, r.Y + 13, 4, 4);
                        g.FillEllipse(b, cx - 2, r.Y + 5, 4, 4);
                    }
                    g.DrawLine(pen, cx - 4, r.Y + 22, cx + 4, r.Y + 22);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillRectangle(b, r.X + 5, r.Y + 13, 8, 9);
                        g.FillRectangle(b, r.X + 17, r.Y + 13, 8, 9);
                    }
                    using (Pen ap = new Pen(Color.FromArgb(170, c.R, c.G, c.B), 1.1f))
                        ArrowX(g, new PointF(r.X + 3, r.Y + 9), new PointF(r.X + 13, r.Y + 9), ap, 4);
                }
            }
        }

        void DrawPhysStage(Graphics g, RectangleF r)
        {
            Panel(g, r);
            string title = "实验台", sub = "";
            if (Phys.Module == "pendulum") { title = "单摆 · 简谐运动"; sub = "θ'' = −(g/L)·sinθ − b·θ′"; }
            else if (Phys.Module == "projectile") { title = "抛体运动 · 轨迹分析"; sub = "x = v₀cosθ·t ,  y = v₀sinθ·t − ½gt²"; }
            else if (Phys.Module == "spring") { title = "弹簧振子 · 能量转化"; sub = "x = A·cos(ωt) ,  ω = √(k/m)"; }
            else if (Phys.Module == "circuit") { title = "电路实验 · 欧姆定律"; sub = "I = U / R总"; }
            else if (Phys.Module == "lens") { title = "凸透镜成像 · 高斯公式"; sub = "1/u + 1/v = 1/f ,  m = v/u"; }
            else if (Phys.Module == "wave") { title = "机械波 · 波的传播"; sub = "y = A·sin(ωt − kx) ,  v = λf"; }
            else if (Phys.Module == "lorentz") { title = "洛伦兹力 · 圆周运动"; sub = "r = mv / (qB) ,  T = 2πm / (qB)"; }
            else { title = "碰撞实验 · 动量守恒"; sub = "m₁v₁ + m₂v₂ = m₁v₁′ + m₂v₂′"; }

            Gfx.Txt(g, title, Theme.F14, Theme.Text, r.X + 18, r.Y + 14);
            Gfx.Txt(g, sub, Theme.M10, Color.FromArgb(120, 178, 198, 218), r.X + 19, r.Y + 36);

            string badge = Phys.Running ? "RUNNING" : "PAUSED";
            Color bc = Phys.Running ? Theme.Mint : Theme.Amber;
            float bw = g.MeasureString(badge, Theme.M10).Width + 22;
            RectangleF br = new RectangleF(r.Right - bw - 18, r.Y + 16, bw, 24);
            using (GraphicsPath p = Gfx.Round(br, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(14, bc))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(90, bc), 1f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, badge, Theme.M10, bc, br.X + br.Width / 2f, br.Y + 5);

            float areaTop = r.Y + 62, areaBottom = r.Bottom - 152;
            RectangleF area = new RectangleF(r.X, areaTop, r.Width, areaBottom - areaTop);
            float scale = Math.Min(area.Width / PhysState.PW, area.Height / PhysState.PH);
            if (scale > 1.62f) scale = 1.62f;

            // 画布底板
            RectangleF cv = new RectangleF(area.X + (area.Width - PhysState.PW * scale) / 2f,
                                           area.Y + (area.Height - PhysState.PH * scale) / 2f,
                                           PhysState.PW * scale, PhysState.PH * scale);
            using (GraphicsPath p = Gfx.Round(cv, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(10, 0, 0, 0))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(20, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            GraphicsState st = g.Save();
            g.SetClip(cv, CombineMode.Intersect);
            g.TranslateTransform(cv.X, cv.Y);
            g.ScaleTransform(scale, scale);
            Phys.Draw(g);
            g.Restore(st);

            // 全套仪器工具排
            float ty = r.Bottom - 88;
            float tw = 78f, tg = 8f;
            float tTotal = tw * 6 + tg * 5;
            float tx = r.X + (r.Width - tTotal) / 2f;
            RectangleF t1 = new RectangleF(tx, ty, tw, 28);
            RectangleF t2 = new RectangleF(t1.Right + tg, ty, tw, 28);
            RectangleF t3 = new RectangleF(t2.Right + tg, ty, tw, 28);
            RectangleF t4 = new RectangleF(t3.Right + tg, ty, tw, 28);
            RectangleF t5 = new RectangleF(t4.Right + tg, ty, tw, 28);
            RectangleF t6 = new RectangleF(t5.Right + tg, ty, tw, 28);
            GhostButton(g, t1, "刻度尺", t1.Contains(mouse), ToolRuler, Theme.F10);
            GhostButton(g, t2, "秒表", t2.Contains(mouse), stopRun, Theme.F10);
            GhostButton(g, t3, "归零", t3.Contains(mouse), false, Theme.F10);
            GhostButton(g, t4, "测力计", t4.Contains(mouse), ToolForce, Theme.F10);
            GhostButton(g, t5, "记录数据", t5.Contains(mouse), false, Theme.F10);
            GhostButton(g, t6, "导出 CSV", t6.Contains(mouse), false, Theme.F10);
            AddHit(t1, "tool|ruler");
            AddHit(t2, "tool|stop");
            AddHit(t3, "tool|stopreset");
            AddHit(t4, "tool|force");
            AddHit(t5, "tool|rec");
            AddHit(t6, "tool|csv");

            float by = r.Bottom - 46;
            float totalW = 96 + 10 + 82 + 10 + 110;
            float bx = r.X + (r.Width - totalW) / 2f;
            RectangleF b1 = new RectangleF(bx, by, 96, 32);
            RectangleF b2 = new RectangleF(b1.Right + 10, by, 82, 32);
            RectangleF b3 = new RectangleF(b2.Right + 10, by, 110, 32);
            GhostButton(g, b1, Phys.Running ? "暂停" : "继续", b1.Contains(mouse), !Phys.Running, Theme.F12);
            GhostButton(g, b2, "复位", b2.Contains(mouse), false, Theme.F12);
            GhostButton(g, b3, "初始扰动", b3.Contains(mouse), false, Theme.F12);
            AddHit(b1, "play");
            AddHit(b2, "reset");
            AddHit(b3, "nudge");
            DrawPhysTools(g, cv);
        }

        void AddSliderRow(Graphics g, RectangleF area, ref float y, string key, string label, string unit,
                          float min, float max, float step, float val, string fmt)
        {
            float w = area.Width;
            Gfx.Txt(g, label, Theme.F10, Theme.Dim2, area.X, y);
            string vs = val.ToString(fmt);
            Gfx.TxtR(g, vs + (unit.Length > 0 ? " " + unit : ""), Theme.M11, Theme.Text, area.X + w, y - 1);

            RectangleF track = new RectangleF(area.X, y + 24, w, 14);
            using (GraphicsPath p = Gfx.Round(new RectangleF(area.X, y + 29, w, 5), 2.5f))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                g.FillPath(b, p);

            float t = (val - min) / Math.Max(0.0001f, max - min);
            if (t < 0) t = 0; if (t > 1) t = 1;
            float fw = w * t;
            if (fw > 2)
                using (GraphicsPath p = Gfx.Round(new RectangleF(area.X, y + 29, fw, 5), 2.5f))
                using (LinearGradientBrush b = new LinearGradientBrush(area, Color.FromArgb(90, 69, 214, 196), Color.FromArgb(230, 69, 214, 196), LinearGradientMode.Horizontal))
                    g.FillPath(b, p);

            float kx = area.X + fw;
            bool hover = track.Contains(mouse);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 233, 250, 246)))
                g.FillEllipse(b, kx - (hover ? 7 : 6), y + 31.5f - (hover ? 7 : 6), (hover ? 14 : 12), (hover ? 14 : 12));
            using (Pen pen = new Pen(Color.FromArgb(120, 69, 214, 196), 2f))
                g.DrawEllipse(pen, kx - 9, y + 31.5f - 9, 18, 18);

            SliderDef sd = new SliderDef();
            sd.Key = key; sd.Label = label; sd.Unit = unit;
            sd.Min = min; sd.Max = max; sd.Step = step; sd.Val = val;
            sd.Track = new RectangleF(area.X - 6, y + 16, w + 12, 30);
            sd.Row = new RectangleF(area.X, y, w, 44);
            sliders.Add(sd);
            y += 52;
        }

        void DrawStatRow(Graphics g, float x, float y, float w, string label, string value, string unit, Color col)
        {
            Gfx.Txt(g, label, Theme.F10, Theme.Dim, x, y + 2);
            string s = value + (unit.Length > 0 ? " " + unit : "");
            Gfx.TxtR(g, s, Theme.M12, col, x + w, y);
            using (Pen pen = new Pen(Color.FromArgb(12, 255, 255, 255)))
                g.DrawLine(pen, x, y + 24, x + w, y + 24);
        }

        void DrawPhysPanel(Graphics g, RectangleF r)
        {
            Panel(g, r);
            PanelHeader(g, r, "参数与数据", "实时");

            float x = r.X + 16, w = r.Width - 32;
            float y = r.Y + 54;

            if (Phys.Module == "pendulum")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "L", "摆长 L", "m", 0.2f, 1.2f, 0.01f, Phys.L, "0.00");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "G", "重力加速度 g", "m/s²", 1.6f, 24.8f, 0.1f, Phys.G, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "damp", "阻尼系数 b", "", 0f, 0.6f, 0.01f, Phys.Damp, "0.00");
            }
            else if (Phys.Module == "projectile")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "v0", "初速度 v₀", "m/s", 5f, 40f, 0.5f, Phys.V0, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "ang", "发射角 θ", "°", 5f, 85f, 1f, Phys.Ang, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "G", "重力加速度 g", "m/s²", 1.6f, 24.8f, 0.1f, Phys.G, "0.0");
            }
            else if (Phys.Module == "spring")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "m", "质量 m", "kg", 0.2f, 2f, 0.05f, Phys.M, "0.00");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "k", "劲度系数 k", "N/m", 5f, 80f, 1f, Phys.K, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "A", "振幅 A", "m", 0.05f, 0.3f, 0.01f, Phys.A, "0.00");
            }
            else if (Phys.Module == "circuit")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "U", "电源电压 U", "V", 1.5f, 12f, 0.1f, Phys.Volt, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "R1", "电阻 R₁", "Ω", 2f, 50f, 1f, Phys.R1, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "R2", "电阻 R₂", "Ω", 2f, 50f, 1f, Phys.R2, "0");

                // 串并联
                y += 2;
                Gfx.Txt(g, "连接方式", Theme.F10, Theme.Dim2, x, y);
                RectangleF seg = new RectangleF(x, y + 20, w, 30);
                using (GraphicsPath p = Gfx.Round(seg, 9))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(12, 255, 255, 255)))
                    g.FillPath(b, p);
                RectangleF s1 = new RectangleF(seg.X + 3, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                RectangleF s2 = new RectangleF(s1.Right, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                DrawSeg(g, s1, "串联", Phys.Mode == "series");
                DrawSeg(g, s2, "并联", Phys.Mode == "parallel");
                AddHit(s1, "mode|series");
                AddHit(s2, "mode|parallel");
                y += 60;
            }
            else
            {
                DrawExtraSliders(g, x, ref y, w);
            }

            y += 4;
            using (Pen p = new Pen(Color.FromArgb(16, 255, 255, 255)))
                g.DrawLine(p, x, y, x + w, y);
            y += 14;
            Gfx.Txt(g, "实时数据", Theme.F9, Theme.Dim, x, y);
            y += 20;

            float omega = (float)Math.Sqrt(Phys.K / Math.Max(0.05f, Phys.M));
            if (Phys.Module == "pendulum")
            {
                float Tt = (float)(2 * Math.PI * Math.Sqrt(Phys.L / Math.Max(0.1f, Phys.G)));
                DrawStatRow(g, x, y, w, "周期 T", Tt.ToString("0.000"), "s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "频率 f", (1f / Tt).ToString("0.000"), "Hz", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "当前摆角", (Math.Abs(Phys.Theta) * 180f / (float)Math.PI).ToString("0.0"), "°", Theme.Amber); y += 30;
                DrawStatRow(g, x, y, w, "角速度 ω", Math.Abs(Phys.Omega).ToString("0.00"), "rad/s", Theme.Mint); y += 30;
            }
            else if (Phys.Module == "projectile")
            {
                float ang = Phys.Ang * (float)Math.PI / 180f;
                float vx = Phys.V0 * (float)Math.Cos(ang), vy = Phys.V0 * (float)Math.Sin(ang);
                float flight = 2 * vy / Math.Max(0.5f, Phys.G);
                float range = vx * flight;
                float hmax = vy * vy / (2 * Math.Max(0.5f, Phys.G));
                DrawStatRow(g, x, y, w, "飞行时间 t", flight.ToString("0.00"), "s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "水平射程 R", range.ToString("0.0"), "m", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "最大高度 H", hmax.ToString("0.0"), "m", Theme.Amber); y += 30;
                DrawStatRow(g, x, y, w, "当前速度 v", Math.Sqrt(vx * vx + Math.Pow(vy - Phys.G * Phys.ProjT, 2)).ToString("0.0"), "m/s", Theme.Text); y += 30;
            }
            else if (Phys.Module == "spring")
            {
                float Tt = (float)(2 * Math.PI / omega);
                DrawStatRow(g, x, y, w, "周期 T", Tt.ToString("0.000"), "s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "角频率 ω", omega.ToString("0.00"), "rad/s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "最大速度", (omega * Phys.A).ToString("0.00"), "m/s", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "总能量 E", (0.5f * Phys.K * Phys.A * Phys.A).ToString("0.000"), "J", Theme.Amber); y += 30;
            }
            else if (Phys.Module == "circuit")
            {
                float I = Phys.Current();
                float rl = (float)Math.Max(0.01, Phys.RTotal());
                DrawStatRow(g, x, y, w, "总电阻 R", rl.ToString("0.0"), "Ω", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "总电流 I", I.ToString("0.000"), "A", Theme.Mint); y += 30;
                if (Phys.Mode == "series")
                {
                    DrawStatRow(g, x, y, w, "I₁ = I₂", I.ToString("0.000"), "A", Theme.Text); y += 30;
                }
                else
                {
                    DrawStatRow(g, x, y, w, "I₁（R₁ 支路）", (Phys.Volt / Phys.R1).ToString("0.000"), "A", Theme.Text); y += 30;
                    DrawStatRow(g, x, y, w, "I₂（R₂ 支路）", (Phys.Volt / Phys.R2).ToString("0.000"), "A", Theme.Text); y += 30;
                }
                DrawStatRow(g, x, y, w, "灯泡功率 P", Phys.LampPower().ToString("0.00"), "W", Theme.Amber); y += 30;
            }
            else
            {
                DrawExtraStats(g, x, ref y, w);
            }

            // 提示
            float tipTop = Math.Max(y + 8, r.Bottom - 106);
            using (Pen p = new Pen(Color.FromArgb(20, 255, 255, 255)))
                g.DrawLine(p, x, tipTop, x + w, tipTop);
            string tip = "";
            if (Phys.Module == "pendulum") tip = "拖动滑块改变摆长与重力加速度；阻尼模拟空气阻力，摆角较大时周期会略偏离理论值。";
            else if (Phys.Module == "projectile") tip = "轨迹按解析解实时计算，虚线为完整预测路径，亮点间隔 0.1 s，绿色矢量为当前速度。";
            else if (Phys.Module == "spring") tip = "能量条显示动能与弹性势能的比例，忽略阻尼时总机械能守恒。";
            else if (Phys.Module == "circuit") tip = "灯泡亮度随功率变化；串联时电流处处相等，并联时两支路电压相同。";
            else tip = ExtraTip();
            Gfx.Wrap(g, tip, Theme.F10, Color.FromArgb(120, 148, 166, 188), x, tipTop + 10, w, 5);
        }

        void DrawSeg(Graphics g, RectangleF r, string text, bool active)
        {
            if (active)
            {
                using (GraphicsPath p = Gfx.Round(r, 8))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(60, 69, 214, 196)))
                    g.FillPath(b, p);
            }
            else if (r.Contains(mouse))
            {
                using (GraphicsPath p = Gfx.Round(r, 8))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(14, 255, 255, 255)))
                    g.FillPath(b, p);
            }
            Gfx.TxtC(g, text, Theme.F10, active ? Color.FromArgb(190, 255, 252, 247) : Theme.Dim, r.X + r.Width / 2f, r.Y + 6);
        }
    }
}
