using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab
{
    /* ================= 扩展物理模块：状态 ================= */
    public partial class PhysState
    {
        // 凸透镜成像（cm）
        public float LensF = 15f, LensU = 40f, ObjectH = 6f;
        // 机械波（cm / Hz）
        public float WaveA = 26f, WaveLam = 120f, WaveF = 1.0f;
        // 洛伦兹力（10^5 m/s, T）
        public float LorV = 2.0f, LorB = 0.20f;
        public int LorSign = 1;
        // 碰撞（m/s, kg）
        public float Cm1 = 1.0f, Cm2 = 2.0f, Cv1 = 3.0f, Cv2 = -1.0f;
        public string ColType = "elastic";
        public float Cx1 = -1.3f, Cx2 = 0.9f, Cv1n = 3f, Cv2n = -1f;
        public bool ColHit;
        public float ColWait;

        public static bool IsExtra(string m)
        {
            return m == "lens" || m == "wave" || m == "lorentz" || m == "collision";
        }

        public void SetParamExtra(string key, float v)
        {
            if (key == "lf") LensF = v;
            else if (key == "lh") ObjectH = v;
            else if (key == "lu") LensU = v;
            else if (key == "wa") WaveA = v;
            else if (key == "wl") WaveLam = v;
            else if (key == "wf") WaveF = v;
            else if (key == "lv") LorV = v;
            else if (key == "lb") LorB = v;
            else if (key == "cm1") Cm1 = v;
            else if (key == "cm2") Cm2 = v;
            else if (key == "cv1") { Cv1 = v; ResetCollision(); }
            else if (key == "cv2") { Cv2 = v; ResetCollision(); }
        }

        public void ResetCollision()
        {
            Cx1 = -1.3f; Cx2 = 0.9f; Cv1n = Cv1; Cv2n = Cv2; ColHit = false; ColWait = 0;
        }

        public void NudgeExtra()
        {
            if (Module == "collision") ResetCollision();
            else if (Module == "lorentz") { LorSign = -LorSign; }
            else if (Module == "wave") { T = 0; }
            else if (Module == "lens") { }
        }

        public void StepExtra(float dt)
        {
            if (Module == "collision")
            {
                if (ColWait > 0) { ColWait -= dt; if (ColWait <= 0) ResetCollision(); return; }
                Cx1 += Cv1n * dt;
                Cx2 += Cv2n * dt;
                float gap = Cx2 - Cx1;
                if (!ColHit && gap <= 0.44f)
                {
                    ColHit = true;
                    float m1 = Math.Max(0.1f, Cm1), m2 = Math.Max(0.1f, Cm2);
                    if (ColType == "elastic")
                    {
                        float n1 = ((m1 - m2) * Cv1n + 2 * m2 * Cv2n) / (m1 + m2);
                        float n2 = ((m2 - m1) * Cv2n + 2 * m1 * Cv1n) / (m1 + m2);
                        Cv1n = n1; Cv2n = n2;
                    }
                    else
                    {
                        float vv = (m1 * Cv1n + m2 * Cv2n) / (m1 + m2);
                        Cv1n = vv; Cv2n = vv;
                    }
                    // 碰撞后若仍相互挤压，推开
                    if (Cv2n - Cv1n < 0.02f) { Cx1 -= 0.004f; Cx2 += 0.004f; }
                }
                float wallL = -2.30f, wallR = 2.30f;
                if (Cx1 - 0.26f < wallL) { Cx1 = wallL + 0.26f; Cv1n = Math.Abs(Cv1n) * 0.92f; }
                if (Cx2 + 0.26f > wallR) { Cx2 = wallR - 0.26f; Cv2n = -Math.Abs(Cv2n) * 0.92f; }
                if (Cx1 - 0.26f < wallL && Cv1n < 0) Cv1n = Math.Abs(Cv1n);
                if (Cx2 + 0.26f > wallR && Cv2n > 0) Cv2n = -Math.Abs(Cv2n);
                return;
            }
            T += dt;
        }

        public float ColV1After()
        {
            float m1 = Math.Max(0.1f, Cm1), m2 = Math.Max(0.1f, Cm2);
            if (ColType == "elastic") return ((m1 - m2) * Cv1 + 2 * m2 * Cv2) / (m1 + m2);
            return (m1 * Cv1 + m2 * Cv2) / (m1 + m2);
        }

        public float ColV2After()
        {
            float m1 = Math.Max(0.1f, Cm1), m2 = Math.Max(0.1f, Cm2);
            if (ColType == "elastic") return ((m2 - m1) * Cv2 + 2 * m1 * Cv1) / (m1 + m2);
            return (m1 * Cv1 + m2 * Cv2) / (m1 + m2);
        }

        public float ColEnergyBefore()
        {
            return 0.5f * Cm1 * Cv1 * Cv1 + 0.5f * Cm2 * Cv2 * Cv2;
        }

        public float ColEnergyAfter()
        {
            return 0.5f * Cm1 * ColV1After() * ColV1After() + 0.5f * Cm2 * ColV2After() * ColV2After();
        }

        /* 透镜：像距与放大率（cm） */
        public float LensV()
        {
            float u = Math.Max(0.5f, LensU), f = Math.Max(0.5f, LensF);
            if (Math.Abs(u - f) < 0.35f) return u > f ? 999f : -999f;
            return u * f / (u - f);
        }

        public float LensMag() { return LensV() / Math.Max(0.5f, LensU); }

        /* 洛伦兹：质子 m=1.67e-27, q=1.6e-19 */
        public float LorRadiusMm()
        {
            float v = LorV * 1e5f;
            float B = Math.Max(0.005f, LorB);
            return 1.6726e-27f * v / (1.6022e-19f * B) * 1000f;
        }

        public float LorPeriodNs()
        {
            float B = Math.Max(0.005f, LorB);
            return 6.556e-8f / B * 1e9f;
        }

        public float LorFreqMHz()
        {
            float B = Math.Max(0.005f, LorB);
            return 1.5356e7f * B / 1e6f;
        }

        public float LorForceN()
        {
            return 1.6022e-19f * (LorV * 1e5f) * Math.Max(0.005f, LorB);
        }
    }

    /* ================= 扩展物理模块：绘制（PhysState） ================= */
    public partial class PhysState
    {
        void ArrowX(Graphics g, PointF from, PointF to, Pen pen, float s)
        {
            g.DrawLine(pen, from, to);
            float ang = (float)Math.Atan2(to.Y - from.Y, to.X - from.X);
            g.DrawLine(pen, to, new PointF(to.X - s * (float)Math.Cos(ang - 0.42f), to.Y - s * (float)Math.Sin(ang - 0.42f)));
            g.DrawLine(pen, to, new PointF(to.X - s * (float)Math.Cos(ang + 0.42f), to.Y - s * (float)Math.Sin(ang + 0.42f)));
        }

        /* ---------- 凸透镜成像 ---------- */
        PointF RayEnd(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float t = 1e9f;
            if (dx > 0.001f) t = Math.Min(t, (688f - x0) / dx);
            else if (dx < -0.001f) t = Math.Min(t, (12f - x0) / dx);
            if (dy > 0.001f) t = Math.Min(t, (486f - y0) / dy);
            else if (dy < -0.001f) t = Math.Min(t, (14f - y0) / dy);
            if (t < 0 || t > 1e8f) t = 1f;
            return new PointF(x0 + dx * t, y0 + dy * t);
        }

        void DrawLens(Graphics g)
        {
            float axis = 250, LX = 320, pxC = 1.95f;
            float f = LensF, u = LensU;
            float v = LensV();
            bool virtualImg = v < 0;
            float oh = Math.Max(3f, ObjectH) * 7.2f;
            float fx = f * pxC;

            // 光具座
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(40, axis - 3, 620, 6), Color.FromArgb(40, 170, 196, 220), Color.FromArgb(12, 120, 150, 180), LinearGradientMode.Vertical))
                g.FillRectangle(b, 40, axis - 3, 620, 6);
            using (Pen p = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawLine(p, 30, axis, 690, axis);
            }

            // 焦点 / 二倍焦距
            using (Pen p = new Pen(Color.FromArgb(130, 242, 169, 59), 1.4f))
            {
                g.DrawLine(p, LX - fx, axis - 9, LX - fx, axis + 9);
                g.DrawLine(p, LX + fx, axis - 9, LX + fx, axis + 9);
            }
            using (Pen p = new Pen(Color.FromArgb(80, 242, 169, 59), 1.2f))
            {
                g.DrawLine(p, LX - fx * 2, axis - 6, LX - fx * 2, axis + 6);
                g.DrawLine(p, LX + fx * 2, axis - 6, LX + fx * 2, axis + 6);
            }
            Color fc = Color.FromArgb(180, 242, 169, 59), fc2 = Color.FromArgb(110, 242, 169, 59);
            Gfx.TxtC(g, "F", Theme.M10, fc, LX - fx, axis + 13);
            Gfx.TxtC(g, "2F", Theme.M10, fc2, LX - fx * 2, axis + 27);
            Gfx.TxtC(g, "F′", Theme.M10, fc, LX + fx, axis + 13);
            Gfx.TxtC(g, "2F′", Theme.M10, fc2, LX + fx * 2, axis + 27);

            // 透镜
            RectangleF lens = new RectangleF(LX - 11, axis - 116, 22, 232);
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(lens);
                using (LinearGradientBrush b = new LinearGradientBrush(lens, Color.FromArgb(64, 190, 225, 250), Color.FromArgb(22, 110, 160, 210), 0f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(140, 205, 230, 250), 1.6f)) g.DrawPath(pen, p);
            }

            // 物体
            float ox = LX - u * pxC, oy = axis - oh;
            Color objC = Color.FromArgb(235, 125, 240, 224);
            using (Pen p = new Pen(objC, 4f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, ox, axis, ox, oy);
            }
            ArrowX(g, new PointF(ox, oy + 13), new PointF(ox, oy - 11), new Pen(objC, 3f), 8);

            // 像的位置与大小
            float iv = v * pxC;
            bool hasImg = Math.Abs(iv) > 5 && Math.Abs(iv) < 400;
            float ih = -LensMag() * oh;
            float ix = LX + iv, iy = axis - ih;

            // 三条特殊光线（裁剪到画布内）
            using (Pen rp = new Pen(Color.FromArgb(120, 200, 226, 250), 1.1f))
            {
                // ① 平行主轴 → 过 F′
                g.DrawLine(rp, ox, oy, LX, oy);
                PointF e1 = RayEnd(LX, oy, LX + fx, axis);
                PointF q1 = (hasImg && !virtualImg) ? new PointF(ix + (ix - LX) * 0.28f, axis - ih * 1.28f) : e1;
                g.DrawLine(rp, new PointF(LX, oy), q1);
                // ② 过光心 → 不改变方向
                g.DrawLine(rp, ox, oy, LX, axis);
                PointF e2 = RayEnd(LX, axis, LX + (LX - ox), axis + (axis - oy));
                PointF q2 = (hasImg && !virtualImg) ? new PointF(ix + (ix - LX) * 0.28f, axis - ih * 1.28f) : e2;
                g.DrawLine(rp, new PointF(LX, axis), q2);
                // ③ 过前焦点 → 出射平行主轴
                float den = u * pxC - fx;
                if (den > 2f)
                {
                    float yL = axis + (axis - oy) * fx / den;
                    if (Math.Abs(yL - axis) < 116)
                    {
                        g.DrawLine(rp, new PointF(ox, oy), new PointF(LX, yL));
                        float xe2 = (hasImg && !virtualImg) ? Math.Min(688f, ix + 46f) : 688f;
                        g.DrawLine(rp, new PointF(LX, yL), new PointF(xe2, yL));
                    }
                }
            }

            // 像
            if (hasImg)
            {
                Color imgC = Color.FromArgb(virtualImg ? 170 : 240, 242, 169, 59);
                Pen ip = new Pen(imgC, 3.2f);
                if (virtualImg) ip.DashStyle = DashStyle.Dash;
                ip.StartCap = LineCap.Round; ip.EndCap = LineCap.Round;
                g.DrawLine(ip, ix, axis, ix, iy);
                ArrowX(g, new PointF(ix, iy + (ih < 0 ? 13 : -13)), new PointF(ix, iy + (ih < 0 ? -10 : 10)), new Pen(imgC, 2.6f), 7);

                Gfx.Txt(g, virtualImg ? "虚像" : "实像", Theme.F10, Color.FromArgb(210, 242, 169, 59), ix + 12, iy + (ih < 0 ? 24 : -22));
            }

            // 距离标注
            using (Pen p = new Pen(Color.FromArgb(110, 125, 240, 224), 1f))
            {
                g.DrawLine(p, ox, axis + 48, LX, axis + 48);
                g.DrawLine(p, ox, axis + 44, ox, axis + 52);
                g.DrawLine(p, LX, axis + 44, LX, axis + 52);
            }
            Gfx.TxtC(g, "u = " + u.ToString("0") + " cm", Theme.M10, Color.FromArgb(170, 125, 240, 224), (ox + LX) / 2f, axis + 52);
            if (hasImg)
            {
                bool right = iv > 0;
                float a = right ? LX : ix, b = right ? ix : LX;
                using (Pen p = new Pen(Color.FromArgb(110, 242, 169, 59), 1f))
                {
                    g.DrawLine(p, a, axis + 68, b, axis + 68);
                    g.DrawLine(p, a, axis + 64, a, axis + 72);
                    g.DrawLine(p, b, axis + 64, b, axis + 72);
                }
                Gfx.TxtC(g, "v = " + Math.Abs(v).ToString("0") + " cm", Theme.M10, Color.FromArgb(170, 242, 169, 59), (a + b) / 2f, axis + 72);
            }

            Gfx.Txt(g, "f = " + f.ToString("0") + " cm", Theme.M13, Color.FromArgb(190, 214, 232, 248), 24, 26);
            Gfx.Txt(g, "1/u + 1/v = 1/f ,  m = −v/u", Theme.M12, Color.FromArgb(125, 178, 198, 218), 24, 48);
            Gfx.TxtR(g, "物高 h = " + ObjectH.ToString("0.0") + " cm", Theme.M11, Color.FromArgb(150, 178, 198, 218), 676, 26);
        }
        /* ---------- 机械波 ---------- */
        void DrawWave(Graphics g)
        {
            float x0 = 76, x1 = 648, axis = 236;
            float pxC = 0.95f, ampPx = WaveA * 1.35f;
            if (ampPx > 104) ampPx = 104;
            float lam = Math.Max(5f, WaveLam) * pxC;
            float w = (float)(2 * Math.PI * WaveF);
            float k = (float)(2 * Math.PI / lam);

            // 基线
            using (Pen p = new Pen(Color.FromArgb(26, 255, 255, 255), 1f))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawLine(p, x0 - 10, axis, x1, axis);
            }
            // 包络
            using (Pen p = new Pen(Color.FromArgb(18, 125, 240, 224), 1f))
            {
                g.DrawLine(p, x0 - 4, axis - ampPx, x1, axis - ampPx);
                g.DrawLine(p, x0 - 4, axis + ampPx, x1, axis + ampPx);
            }

            // 波形
            List<PointF> pts = new List<PointF>();
            for (float x = x0; x <= x1; x += 2)
                pts.Add(new PointF(x, axis - ampPx * (float)Math.Sin(k * (x - x0) - w * T)));
            if (pts.Count > 1)
            {
                using (Pen glow = new Pen(Color.FromArgb(36, 125, 240, 224), 7f))
                    g.DrawLines(glow, pts.ToArray());
                using (Pen pen = new Pen(Color.FromArgb(235, 125, 240, 224), 2.4f))
                    g.DrawLines(pen, pts.ToArray());
            }

            // 波长标注
            float ya = axis + ampPx + 40;
            using (Pen p = new Pen(Color.FromArgb(150, 242, 169, 59), 1.2f))
            {
                g.DrawLine(p, x0 + 20, ya, x0 + 20 + lam, ya);
                g.DrawLine(p, x0 + 20, ya - 6, x0 + 20, ya + 6);
                g.DrawLine(p, x0 + 20 + lam, ya - 6, x0 + 20 + lam, ya + 6);
            }
            Gfx.TxtC(g, "λ = " + WaveLam.ToString("0") + " cm", Theme.M10, Color.FromArgb(190, 242, 169, 59), x0 + 20 + lam / 2f, ya + 7);

            // 振幅标注（画在左侧空白处）
            using (Pen p = new Pen(Color.FromArgb(150, 69, 214, 196), 1.2f))
            {
                g.DrawLine(p, 56, axis, 56, axis - ampPx);
                g.DrawLine(p, 50, axis, 62, axis);
                g.DrawLine(p, 50, axis - ampPx, 62, axis - ampPx);
            }
            Gfx.TxtC(g, "A", Theme.M11, Color.FromArgb(190, 69, 214, 196), 44, axis - ampPx / 2f - 8);

            // 质点 P
            float mx = x0 + 168, my = axis - ampPx * (float)Math.Sin(k * (mx - x0) - w * T);
            using (Pen p = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
            {
                p.DashStyle = DashStyle.Dot;
                g.DrawLine(p, mx, my, mx, axis);
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(245, 242, 169, 59)))
                g.FillEllipse(b, mx - 6, my - 6, 12, 12);
            using (Pen p = new Pen(Color.FromArgb(110, 242, 169, 59), 1.2f))
                g.DrawEllipse(p, mx - 11, my - 11, 22, 22);
            Gfx.Txt(g, "P", Theme.M10, Color.FromArgb(210, 242, 169, 59), mx + 14, my - 17);

            // 传播方向
            using (Pen p = new Pen(Color.FromArgb(150, 226, 100, 140), 1.6f))
                ArrowX(g, new PointF(x1 - 118, 44), new PointF(x1 - 42, 44), p, 8);
            Gfx.Txt(g, "传播方向", Theme.F10, Color.FromArgb(170, 226, 100, 140), x1 - 214, 37);

            // 质点 P 的振动图像（y–t）
            RectangleF box = new RectangleF(420, 336, 248, 138);
            using (GraphicsPath p = Gfx.Round(box, 10))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(14, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(22, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.Txt(g, "P 点振动图像  y–t", Theme.F10, Color.FromArgb(140, 168, 188, 210), box.X + 10, box.Y + 8);
            float bx0 = box.X + 14, bx1 = box.Right - 12, by = box.Y + box.Height / 2f + 8;
            using (Pen p = new Pen(Color.FromArgb(24, 255, 255, 255), 1f))
                g.DrawLine(p, bx0, by, bx1, by);
            float amp2 = 34f;
            List<PointF> cur = new List<PointF>();
            for (float u = 0; u <= 1.0001f; u += 0.01f)
            {
                float ph = 6f * (float)Math.PI * u + w * T;
                cur.Add(new PointF(bx0 + (bx1 - bx0) * u, by - amp2 * (float)Math.Sin(ph)));
            }
            using (Pen pen = new Pen(Color.FromArgb(220, 242, 169, 59), 2f))
                g.DrawLines(pen, cur.ToArray());
            using (Pen p = new Pen(Color.FromArgb(90, 255, 255, 255), 1f))
            {
                p.DashStyle = DashStyle.Dot;
                g.DrawLine(p, bx1, by - amp2, bx1, by + amp2);
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(245, 242, 169, 59)))
                g.FillEllipse(b, bx1 - 4, by - amp2 * (float)Math.Sin(6 * Math.PI + w * T) - 4, 8, 8);
            Gfx.Txt(g, "3 个周期内", Theme.F9, Color.FromArgb(110, 148, 166, 188), box.X + 10, box.Bottom - 22);

            Gfx.Txt(g, "y = A·sin(ωt − kx)", Theme.M12, Color.FromArgb(125, 178, 198, 218), 24, 26);
            Gfx.Txt(g, "v = λf = " + ((WaveLam / 100f) * WaveF).ToString("0.00") + " m/s", Theme.M11, Color.FromArgb(150, 178, 198, 218), 24, 48);
        }
        /* ---------- 洛伦兹力 ---------- */
        void DrawLorentz(Graphics g)
        {
            // 磁场区域
            RectangleF field = new RectangleF(56, 74, 588, 356);
            using (GraphicsPath p = Gfx.Round(field, 14))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(field, Color.FromArgb(26, 90, 130, 200), Color.FromArgb(12, 60, 90, 150), 90f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(40, 130, 170, 230), 1f)) g.DrawPath(pen, p);
            }
            // 磁场叉号
            using (Pen p = new Pen(Color.FromArgb(46, 170, 200, 240), 1f))
            {
                for (float x = field.X + 30; x < field.Right - 10; x += 46)
                    for (float y = field.Y + 26; y < field.Bottom - 10; y += 46)
                    {
                        g.DrawLine(p, x - 5, y - 5, x + 5, y + 5);
                        g.DrawLine(p, x + 5, y - 5, x - 5, y + 5);
                    }
            }
            Gfx.Txt(g, "B = " + LorB.ToString("0.00") + " T（垂直纸面向里）", Theme.M11, Color.FromArgb(150, 178, 198, 218), field.X + 14, field.Y + 10);

            float cx = field.X + field.Width / 2f, cy = field.Y + field.Height / 2f + 6;
            float rmm = LorRadiusMm();
            float rpx = rmm * 12f;
            if (rpx < 34) rpx = 34; if (rpx > 150) rpx = 150;

            // 圆轨道
            using (Pen p = new Pen(Color.FromArgb(52, 69, 214, 196), 1.4f))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawEllipse(p, cx - rpx, cy - rpx, rpx * 2, rpx * 2);
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(120, 125, 240, 224)))
                g.FillEllipse(b, cx - 2.5f, cy - 2.5f, 5, 5);

            float ang = T * 1.5f * LorSign;
            float px = cx + rpx * (float)Math.Cos(ang);
            float py = cy + rpx * (float)Math.Sin(ang);
            float tx = -rpx * (float)Math.Sin(ang) * LorSign;
            float ty = rpx * (float)Math.Cos(ang) * LorSign;

            // 半径\n            using (Pen rp = new Pen(Color.FromArgb(60, 200, 226, 250), 1f))\n            {\n                rp.DashStyle = DashStyle.Dash;\n                g.DrawLine(rp, cx, cy, px, py);\n            }\n            Gfx.Txt(g, "r", Theme.M10, Color.FromArgb(150, 200, 226, 250), (cx + px) / 2f + 6, (cy + py) / 2f - 16);\n\n            // 运动轨迹残影
            for (int i = 1; i <= 16; i++)
            {
                float a0 = ang - i * 0.13f * LorSign;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(70 - i * 4, 125, 240, 224)))
                    g.FillEllipse(b, cx + rpx * (float)Math.Cos(a0) - 2, cy + rpx * (float)Math.Sin(a0) - 2, 4, 4);
            }

            // 速度矢量
            using (Pen p = new Pen(Color.FromArgb(220, 125, 240, 224), 2.2f))
            {
                float len = 34 + LorV * 6;
                float nl = (float)Math.Sqrt(tx * tx + ty * ty);
                ArrowX(g, new PointF(px, py), new PointF(px + tx / nl * len, py + ty / nl * len), p, 9);
            }
            Gfx.Txt(g, "v", Theme.M11, Color.FromArgb(200, 125, 240, 224), px + tx * 0.62f + 8, py + ty * 0.62f - 8);

            // 洛伦兹力指向圆心
            using (Pen p = new Pen(Color.FromArgb(220, 242, 169, 59), 2.2f))
            {
                float dx = cx - px, dy = cy - py;
                float nl = (float)Math.Sqrt(dx * dx + dy * dy);
                ArrowX(g, new PointF(px, py), new PointF(px + dx / nl * 52, py + dy / nl * 52), p, 8);
            }
            Gfx.Txt(g, "F", Theme.M11, Color.FromArgb(200, 242, 169, 59), px + (cx - px) * 0.55f + 8, py + (cy - py) * 0.55f - 6);

            // 粒子
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(px - 20, py - 20, 40, 40);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Color.FromArgb(90, LorSign > 0 ? 125 : 226, LorSign > 0 ? 240 : 100, LorSign > 0 ? 224 : 140);
                    b.SurroundColors = new Color[] { Color.FromArgb(0, 125, 240, 224) };
                    b.CenterPoint = new PointF(px, py);
                    g.FillPath(b, p);
                }
            }
            using (SolidBrush b = new SolidBrush(LorSign > 0 ? Color.FromArgb(245, 125, 240, 224) : Color.FromArgb(245, 226, 100, 140)))
                g.FillEllipse(b, px - 8, py - 8, 16, 16);
            Gfx.TxtC(g, LorSign > 0 ? "+" : "−", Theme.M10, Color.FromArgb(20, 20, 30), px, py - 6);

            Gfx.Txt(g, "r = mv / (qB)", Theme.M12, Color.FromArgb(130, 178, 198, 218), 24, 26);
            Gfx.Txt(g, "v = " + LorV.ToString("0.0") + " ×10⁵ m/s", Theme.M11, Color.FromArgb(150, 178, 198, 218), 24, 48);
            Gfx.TxtR(g, "r = " + rmm.ToString("0.0") + " mm", Theme.M13, Color.FromArgb(200, 242, 169, 59), 676, 26);
        }

        /* ---------- 碰撞 ---------- */
        void DrawCollision(Graphics g)
        {
            float trackY = 402, x0 = 40, x1 = 660;
            float pxM = (x1 - x0) / 6.4f;          // 6.4 m 视野
            float midX = (x0 + x1) / 2f;

            // 轨道
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(x0, trackY, x1 - x0, 12), Color.FromArgb(140, 160, 185, 210), Color.FromArgb(40, 90, 110, 135), LinearGradientMode.Vertical))
                Gfx.FillRound(g, b, new RectangleF(x0, trackY, x1 - x0, 12), 4);
            using (Pen p = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
            {
                for (int i = 0; i <= 16; i++)
                    g.DrawLine(p, x0 + i * (x1 - x0) / 16f, trackY + 14, x0 + i * (x1 - x0) / 16f, trackY + 20);
            }
            Gfx.TxtC(g, "0", Theme.M10, Color.FromArgb(90, 255, 255, 255), midX, trackY + 22);
            // 挡板
            using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 120, 142, 170)))
            {
                g.FillRectangle(b, x0 - 12, trackY - 88, 10, 100);
                g.FillRectangle(b, x1 + 2, trackY - 88, 10, 100);
            }

            float bx1 = midX + Cx1 * pxM, bx2 = midX + Cx2 * pxM;
            float bw1 = (0.30f + 0.055f * Cm1) * pxM, bw2 = (0.30f + 0.055f * Cm2) * pxM, bh = 66;

            DrawCart(g, new RectangleF(bx1 - bw1 / 2, trackY - bh, bw1, bh), Cm1, Cv1n, Theme.Cyan, "m₁");
            DrawCart(g, new RectangleF(bx2 - bw2 / 2, trackY - bh, bw2, bh), Cm2, Cv2n, Theme.Violet, "m₂");

            // 动量守恒提示
            float p1 = Cm1 * Cv1n, p2 = Cm2 * Cv2n;
            Gfx.Txt(g, "初始动量 p₀ = " + (Cm1 * Cv1 + Cm2 * Cv2).ToString("0.00") + " kg·m/s", Theme.M11, Color.FromArgb(150, 178, 198, 218), 24, 26);
            Gfx.Txt(g, "当前动量 p = " + (p1 + p2).ToString("0.00") + " kg·m/s", Theme.M11, Color.FromArgb(130, 168, 188, 212), 24, 48);

            Gfx.TxtR(g, ColHit ? "已发生碰撞" : "接近中", Theme.M10,
                     ColHit ? Color.FromArgb(200, 242, 169, 59) : Color.FromArgb(160, 138, 154, 178), 676, 26);
        }

        void DrawCart(Graphics g, RectangleF r, float mass, float v, Color c, string label)
        {
            using (GraphicsPath p = Gfx.Round(r, 7))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(230, c.R, c.G, c.B), Color.FromArgb(170, (int)(c.R * 0.55f), (int)(c.G * 0.55f), (int)(c.B * 0.55f)), 90f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, label, Theme.F12B, Color.FromArgb(16, 20, 28), r.X + r.Width / 2f, r.Y + 16);
            Gfx.TxtC(g, mass.ToString("0.0") + " kg", Theme.M10, Color.FromArgb(210, 18, 22, 30), r.X + r.Width / 2f, r.Y + 34);

            // 速度箭头
            if (Math.Abs(v) > 0.02f)
            {
                float len = Math.Min(70f, Math.Abs(v) * 22f + 12f) * Math.Sign(v);
                float ay = r.Y - 16;
                using (Pen p = new Pen(Color.FromArgb(220, 242, 169, 59), 2f))
                    ArrowX(g, new PointF(r.X + r.Width / 2f, ay), new PointF(r.X + r.Width / 2f + len, ay), p, 7);
                Gfx.TxtC(g, v.ToString("0.0"), Theme.M10, Color.FromArgb(190, 242, 169, 59), r.X + r.Width / 2f + len / 2f, ay - 17);
            }
            // 轮子
            using (SolidBrush b = new SolidBrush(Color.FromArgb(200, 30, 40, 56)))
            {
                g.FillEllipse(b, r.X + 8, r.Bottom - 3, 10, 10);
                g.FillEllipse(b, r.Right - 18, r.Bottom - 3, 10, 10);
            }
        }

    }

    /* ================= 扩展模块：参数面板（LabForm） ================= */
    public partial class LabForm
    {
        void ArrowX(Graphics g, PointF from, PointF to, Pen pen, float s)
        {
            g.DrawLine(pen, from, to);
            float ang = (float)Math.Atan2(to.Y - from.Y, to.X - from.X);
            g.DrawLine(pen, to, new PointF(to.X - s * (float)Math.Cos(ang - 0.42f), to.Y - s * (float)Math.Sin(ang - 0.42f)));
            g.DrawLine(pen, to, new PointF(to.X - s * (float)Math.Cos(ang + 0.42f), to.Y - s * (float)Math.Sin(ang + 0.42f)));
        }

        void DrawExtraSliders(Graphics g, float x, ref float y, float w)
        {
            if (Phys.Module == "lens")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "lf", "焦距 f", "cm", 8f, 40f, 1f, Phys.LensF, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "lu", "物距 u", "cm", 10f, 120f, 1f, Phys.LensU, "0");
            }
            else if (Phys.Module == "wave")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "wa", "振幅 A", "cm", 4f, 40f, 1f, Phys.WaveA, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "wl", "波长 λ", "cm", 20f, 200f, 2f, Phys.WaveLam, "0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "wf", "频率 f", "Hz", 0.2f, 3f, 0.1f, Phys.WaveF, "0.0");
            }
            else if (Phys.Module == "lorentz")
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "lv", "速度 v", "×10⁵ m/s", 0.5f, 8f, 0.1f, Phys.LorV, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "lb", "磁感应强度 B", "T", 0.05f, 0.8f, 0.01f, Phys.LorB, "0.00");

                y += 2;
                Gfx.Txt(g, "电荷种类", Theme.F10, Theme.Dim2, x, y);
                RectangleF seg = new RectangleF(x, y + 20, w, 30);
                using (GraphicsPath p = Gfx.Round(seg, 9))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(12, 255, 255, 255)))
                    g.FillPath(b, p);
                RectangleF s1 = new RectangleF(seg.X + 3, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                RectangleF s2 = new RectangleF(s1.Right, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                DrawSeg(g, s1, "正电荷", Phys.LorSign > 0);
                DrawSeg(g, s2, "负电荷", Phys.LorSign < 0);
                AddHit(s1, "charge|1");
                AddHit(s2, "charge|-1");
                y += 58;
            }
            else
            {
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "cm1", "质量 m₁", "kg", 0.5f, 5f, 0.1f, Phys.Cm1, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "cm2", "质量 m₂", "kg", 0.5f, 5f, 0.1f, Phys.Cm2, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "cv1", "初速度 v₁", "m/s", -3f, 5f, 0.1f, Phys.Cv1, "0.0");
                AddSliderRow(g, new RectangleF(x, y, w, 44), ref y, "cv2", "初速度 v₂", "m/s", -3f, 3f, 0.1f, Phys.Cv2, "0.0");

                y += 2;
                Gfx.Txt(g, "碰撞类型", Theme.F10, Theme.Dim2, x, y);
                RectangleF seg = new RectangleF(x, y + 20, w, 30);
                using (GraphicsPath p = Gfx.Round(seg, 9))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(12, 255, 255, 255)))
                    g.FillPath(b, p);
                RectangleF s1 = new RectangleF(seg.X + 3, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                RectangleF s2 = new RectangleF(s1.Right, seg.Y + 3, (seg.Width - 6) / 2f, 24);
                DrawSeg(g, s1, "弹性碰撞", Phys.ColType == "elastic");
                DrawSeg(g, s2, "完全非弹性", Phys.ColType == "inelastic");
                AddHit(s1, "coltype|elastic");
                AddHit(s2, "coltype|inelastic");
                y += 58;
            }
        }

        void DrawExtraStats(Graphics g, float x, ref float y, float w)
        {
            if (Phys.Module == "lens")
            {
                float v = Phys.LensV(), mag = Math.Abs(Phys.LensMag());
                string nature;
                if (Phys.LensU < Phys.LensF) nature = "正立放大虚像";
                else if (Math.Abs(Phys.LensU - Phys.LensF) < 0.6f) nature = "不成像（平行光）";
                else if (mag > 1.02f) nature = "倒立放大实像";
                else if (mag < 0.98f) nature = "倒立缩小实像";
                else nature = "倒立等大实像";
                DrawStatRow(g, x, y, w, "像距 v", Math.Abs(v) > 900 ? "∞" : Math.Abs(v).ToString("0.0"), Math.Abs(v) > 900 ? "" : "cm", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "放大率 |m|", mag.ToString("0.00"), "×", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "像高 h′", (mag * Phys.ObjectH).ToString("0.0"), "cm", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "成像性质", nature, "", Theme.Amber); y += 30;
            }
            else if (Phys.Module == "wave")
            {
                float lam = Phys.WaveLam / 100f;
                DrawStatRow(g, x, y, w, "波速 v = λf", (lam * Phys.WaveF).ToString("0.00"), "m/s", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "周期 T", (1f / Phys.WaveF).ToString("0.000"), "s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "角频率 ω", (2 * Math.PI * Phys.WaveF).ToString("0.00"), "rad/s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "波数 k", (2 * Math.PI / Math.Max(0.01f, lam)).ToString("0.00"), "rad/m", Theme.Amber); y += 30;
            }
            else if (Phys.Module == "lorentz")
            {
                DrawStatRow(g, x, y, w, "轨道半径 r", Phys.LorRadiusMm().ToString("0.0"), "mm", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "回旋周期 T", Phys.LorPeriodNs().ToString("0"), "ns", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "回旋频率 f", Phys.LorFreqMHz().ToString("0.0"), "MHz", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "洛伦兹力 F", (Phys.LorForceN() * 1e15f).ToString("0.00"), "×10⁻¹⁵ N", Theme.Amber); y += 30;
            }
            else
            {
                DrawStatRow(g, x, y, w, "碰后 v₁′", Phys.ColV1After().ToString("0.00"), "m/s", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "碰后 v₂′", Phys.ColV2After().ToString("0.00"), "m/s", Theme.Mint); y += 30;
                DrawStatRow(g, x, y, w, "初始动量 p₀", (Phys.Cm1 * Phys.Cv1 + Phys.Cm2 * Phys.Cv2).ToString("0.00"), "kg·m/s", Theme.Text); y += 30;
                DrawStatRow(g, x, y, w, "动能损失 ΔE", Math.Max(0f, Phys.ColEnergyBefore() - Phys.ColEnergyAfter()).ToString("0.00"), "J", Theme.Amber); y += 30;
            }
        }

        string ExtraTip()
        {
            if (Phys.Module == "lens")
                return "u > 2f 成倒立缩小实像；f < u < 2f 成倒立放大实像；u < f 成正立放大虚像（虚线），u = f 时折射光平行、不成像。";
            if (Phys.Module == "wave")
                return "波速由介质决定，v = λf；改频率只改变波长，改振幅只改变能量与响度，不影响传播速度。";
            if (Phys.Module == "lorentz")
                return "速度垂直磁场时粒子做匀速圆周运动，r 与 v 成正比、与 B 成反比；周期与速度无关。动画已放慢显示。";
            return "弹性碰撞动量与动能都守恒；完全非弹性碰撞动量守恒、动能减少最多，两者碰后同速。";
        }
    }
}