using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab
{
    // 界面库：一套可点选即加载的皮肤中心（点卡片当场换肤，不用重启）
    public partial class LabForm
    {
        bool uiOpen = false;
        RectangleF[] uiCardR = new RectangleF[16];
        RectangleF UiLibR, UiCloseR, UiSaveR, UiResetR;

        public void ToggleUiLib()
        {
            uiOpen = !uiOpen;
            Invalidate();
        }

        public void ApplySkin(int k)
        {
            Skins.Apply(k);
            BackColor = Theme.BgBottom;
            Invalidate();
        }

        void DrawUiTab(Graphics g, RectangleF r)
        {
            bool hover = r.Contains(mouse);
            using (GraphicsPath p = Gfx.Round(r, 9))
            {
                using (SolidBrush b = new SolidBrush(Theme.CA(hover ? 30 : 16, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(hover ? 120 : 46, 139, 124, 246), 1f)) g.DrawPath(pen, p);
            }
            using (SolidBrush b = new SolidBrush(Theme.CA(230, 139, 124, 246)))
                Gfx.FillRound(g, b, new RectangleF(r.X + 12, r.Y + 13, 12, 12), 4f);
            Gfx.Txt(g, "界面库", Theme.F13, hover ? Theme.Text : Theme.Dim2, r.X + 32, r.Y + 11);
            if (Skins.Cur != 0)
            {
                using (SolidBrush b = new SolidBrush(Theme.CA(220, 69, 214, 196)))
                    Gfx.FillRound(g, b, new RectangleF(r.Right - 20, r.Y + 16, 6, 6), 3f);
            }
            AddHit(r, "uitoggle|open");
        }

        void DrawUiClose(Graphics g, RectangleF r)
        {
            bool hover = r.Contains(mouse);
            if (hover)
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                using (SolidBrush b = new SolidBrush(Theme.CA(70, 226, 100, 140))) g.FillPath(b, p);
            }
            using (Pen pen = new Pen(Theme.CA(215, 165, 183, 203), 1.4f))
            {
                g.DrawLine(pen, r.X + 12, r.Y + 12, r.X + 22, r.Y + 22);
                g.DrawLine(pen, r.X + 22, r.Y + 12, r.X + 12, r.Y + 22);
            }
            AddHit(r, "uiclose|1");
        }

        void DrawUiLib(Graphics g)
        {
            bool lightS = Skins.All[Skins.Cur].Invert;
            using (SolidBrush b = new SolidBrush(lightS ? Color.FromArgb(52, 0, 0, 0) : Theme.CA(170, 4, 8, 14))) g.FillRectangle(b, 0, 0, W, H);

            float px = 40, py = 92, pw = W - 80, ph = H - 148;
            RectangleF panel = new RectangleF(px, py, pw, ph);
            using (GraphicsPath p = Gfx.Round(panel, 20))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(panel, Theme.CA(248, 16, 22, 36), Theme.CA(248, 9, 13, 22), LinearGradientMode.Vertical))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(46, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }

            Gfx.Txt(g, "界面库", Theme.F17B, Theme.Text, px + 26, py + 22);
            Gfx.Txt(g, "点一张卡片就当场换成那套 UI，不用重启；要留住就点右下角「保存为默认」", Theme.F10, Theme.Dim, px + 110, py + 28);

            UiCloseR = new RectangleF(panel.Right - 54, py + 18, 34, 34);
            DrawUiClose(g, UiCloseR);

            float rightW = Math.Min(452f, pw * 0.34f);
            float gx = px + 26;
            float gw = pw - rightW - 26 * 3;
            float gap = 16;
            float cw = (gw - gap) / 2f;
            float rows = (float)Math.Ceiling(Skins.Count / 2.0);
            float availH = ph - 74 - 26;
            float ch = (availH - (rows - 1) * gap) / rows;
            if (ch > 216) ch = 216;
            if (ch < 108) ch = 108;
            float gy = py + 74;

            for (int i = 0; i < Skins.Count; i++)
            {
                int col = i % 2, row = i / 2;
                RectangleF r = new RectangleF(gx + col * (cw + gap), gy + row * (ch + gap), cw, ch);
                uiCardR[i] = r;
                DrawSkinCard(g, r, i);
                AddHit(r, "ui|" + i);
            }

            float vx = px + pw - rightW - 26;
            float y = py + 74;
            float pvH = Math.Min(288f, ph * 0.36f);
            if (pvH < 148) pvH = 148;
            RectangleF pv = new RectangleF(vx, y, rightW, pvH);
            DrawSkinMock(g, pv, Skins.Cur, true);
            y = pv.Bottom + 14;

            Gfx.Txt(g, "当前界面 · " + Skins.All[Skins.Cur].Name, Theme.F14, Theme.Text, vx + 2, y);
            y += 26;
            Gfx.Wrap(g, Skins.All[Skins.Cur].Desc, Theme.F11, Theme.Dim, vx + 2, y, rightW - 6, 3);
            y += 62;

            float bottomLimit = py + ph - 138;
            float room = bottomLimit - y;

            // 这套皮肤的配色一览（窗口足够高才画）
            if (room > 130)
            {
                Gfx.Txt(g, "这套皮肤的配色", Theme.F10, Theme.Dim, vx + 2, y);
                int[] swR = new int[] { 11, 10, 69, 242, 139, 233 };
                int[] swG = new int[] { 17, 16, 214, 169, 124, 239 };
                int[] swB = new int[] { 30, 27, 196, 59, 246, 248 };
                string[] swN = new string[] { "底", "栏", "强调", "暖色", "紫", "文字" };
                float swW = (rightW - 10) / 6f - 10f;
                if (swW > 46f) swW = 46f;
                for (int i = 0; i < 6; i++)
                {
                    RectangleF sw = new RectangleF(vx + 2 + i * (swW + 10), y + 22, swW, swW);
                    using (GraphicsPath p = Gfx.Round(sw, 10))
                    {
                        using (SolidBrush b = new SolidBrush(SkinMap.M(Skins.Cur, swR[i], swG[i], swB[i]))) g.FillPath(b, p);
                        using (Pen pen = new Pen(Theme.CA(52, 255, 255, 255), 1f)) g.DrawPath(pen, p);
                    }
                    Gfx.TxtC(g, swN[i], Theme.F9, Theme.Dim, sw.X + sw.Width / 2f, sw.Bottom + 6);
                }
                y += 24 + swW + 42;
            }

            // 怎么用（按剩余高度自动裁剪条数）
            if (bottomLimit - y > 96)
            {
                Gfx.Txt(g, "怎么用", Theme.F10, Theme.Dim, vx + 2, y);
                y += 24;
                string[] tips = new string[] {
                    "点左边任意一张卡片 = 立刻换成那套 UI",
                    "U 键开合本页，Esc 关掉弹层",
                    "「保存为默认」写进 data\\ui.txt，下次开还是它",
                    "「恢复默认」一键回到暗玻璃 · 默认"
                };
                int maxTips = (int)((bottomLimit - y) / 26f);
                for (int i = 0; i < tips.Length && i < maxTips; i++)
                    Gfx.Txt(g, "· " + tips[i], Theme.F11, Theme.Dim2, vx + 4, y + i * 26);
            }

            using (Pen pen = new Pen(Theme.CA(16, 255, 255, 255)))
                g.DrawLine(pen, vx, py + ph - 128, panel.Right - 26, py + ph - 128);

            Gfx.Wrap(g, "换肤只改颜色观感，器材、数据、布局都不变。不保存就关窗口，下次回来仍是上次保存的那套。", Theme.F10, Theme.Dim, vx + 2, py + ph - 118, rightW - 6, 2);

            float by = py + ph - 60;
            UiSaveR = new RectangleF(vx, by, 196, 44);
            UiResetR = new RectangleF(vx + 208, by, 118, 44);
            GhostButton(g, UiSaveR, "保存为默认", UiSaveR.Contains(mouse), true, Theme.F13B);
            GhostButton(g, UiResetR, "恢复默认", UiResetR.Contains(mouse), false, Theme.F13);
            AddHit(UiSaveR, "uisave|1");
            AddHit(UiResetR, "uireset|1");
        }

        void DrawSkinCard(Graphics g, RectangleF r, int i)
        {
            bool sel = i == Skins.Cur;
            bool hov = r.Contains(mouse);
            using (GraphicsPath p = Gfx.Round(r, 14))
            {
                using (SolidBrush b = new SolidBrush(sel ? Theme.CA(34, 69, 214, 196)
                    : hov ? Theme.CA(26, 255, 255, 255) : Theme.CA(13, 255, 255, 255)))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(sel ? Theme.CA(200, 69, 214, 196) : Theme.CA(hov ? 72 : 32, 255, 255, 255), sel ? 1.6f : 1f))
                    g.DrawPath(pen, p);
            }

            RectangleF thumb = new RectangleF(r.X + 12, r.Y + 13, r.Width * 0.40f, r.Height - 26);
            DrawSkinMock(g, thumb, i, false);

            float tx2 = thumb.Right + 16;
            float tw2 = r.Right - 14 - tx2;
            Gfx.Txt(g, Skins.All[i].Name, Theme.F13B, Theme.Text, tx2, r.Y + 16);
            Gfx.Wrap(g, Skins.All[i].Desc, Theme.F10, Theme.Dim, tx2, r.Y + 44, tw2, 4);

            if (sel) Gfx.TxtR(g, "已加载", Theme.F10, Theme.Cyan, r.Right - 14, r.Y + 16);
            else if (hov) Gfx.TxtR(g, "点击加载", Theme.F10, Theme.Dim2, r.Right - 14, r.Y + 16);
        }

        // 用第 k 套皮肤画一个迷你界面（预览 + 卡片缩略图共用）
        void DrawSkinMock(Graphics g, RectangleF r, int k, bool big)
        {
            GraphicsState st = g.Save();
            using (GraphicsPath clip = Gfx.Round(r, big ? 16 : 9)) g.SetClip(clip);

            using (LinearGradientBrush b = new LinearGradientBrush(r, SkinMap.M(k, 11, 17, 30), SkinMap.M(k, 7, 12, 20), LinearGradientMode.Vertical))
                g.FillRectangle(b, r);

            DrawGlow(g, new RectangleF(r.X - r.Width * 0.22f, r.Y - r.Height * 0.55f, r.Width * 0.95f, r.Height * 0.95f), SkinMap.M(k, 69, 214, 196), big ? 44 : 40);
            DrawGlow(g, new RectangleF(r.Right - r.Width * 0.72f, r.Y - r.Height * 0.5f, r.Width * 0.9f, r.Height * 0.9f), SkinMap.M(k, 139, 124, 246), big ? 50 : 44);

            float hh = r.Height * 0.155f;
            using (SolidBrush b = new SolidBrush(SkinMap.M(k, 10, 16, 27))) g.FillRectangle(b, r.X, r.Y, r.Width, hh);
            using (Pen pen = new Pen(SkinMap.MA(k, 44, 255, 255, 255), 1f)) g.DrawLine(pen, r.X, r.Y + hh, r.Right, r.Y + hh);

            float d = hh * 0.46f;
            using (SolidBrush b = new SolidBrush(SkinMap.M(k, 69, 214, 196)))
                Gfx.FillRound(g, b, new RectangleF(r.X + hh * 0.32f, r.Y + (hh - d) / 2f, d, d), d * 0.32f);

            float tx = r.X + hh * 0.32f + d + hh * 0.24f;
            using (SolidBrush b = new SolidBrush(SkinMap.MA(k, 220, 233, 239, 248)))
                Gfx.FillRound(g, b, new RectangleF(tx, r.Y + hh * 0.31f, r.Width * 0.17f, hh * 0.17f), hh * 0.08f);
            using (SolidBrush b = new SolidBrush(SkinMap.MA(k, 110, 138, 154, 178)))
                Gfx.FillRound(g, b, new RectangleF(tx, r.Y + hh * 0.58f, r.Width * 0.115f, hh * 0.11f), hh * 0.055f);

            RectangleF pill = new RectangleF(r.Right - r.Width * 0.235f, r.Y + hh * 0.27f, r.Width * 0.155f, hh * 0.46f);
            using (GraphicsPath p = Gfx.Round(pill, pill.Height / 2f))
            using (LinearGradientBrush b = new LinearGradientBrush(pill, SkinMap.M(k, 87, 227, 208), SkinMap.M(k, 62, 198, 180), 45f))
                g.FillPath(b, p);

            float pad = r.Width * 0.03f;
            if (pad < 4) pad = 4;
            float top = r.Y + hh + pad;
            float bodyH = r.Bottom - top - pad;

            float lw = r.Width * 0.26f;
            RectangleF left = new RectangleF(r.X + pad, top, lw, bodyH);
            MockPanel(g, left, SkinMap.MA(k, 16, 255, 255, 255), SkinMap.MA(k, 24, 255, 255, 255), big ? 10 : 6);
            for (int i = 0; i < 5; i++)
            {
                float ly = left.Y + pad * 1.2f + i * (left.Height * 0.165f);
                using (SolidBrush b = new SolidBrush(SkinMap.MA(k, i == 0 ? 150 : 85, 205, 220, 236)))
                    Gfx.FillRound(g, b, new RectangleF(left.X + pad, ly, left.Width - pad * 2f, left.Height * 0.05f), 2f);
            }

            float mx = left.Right + pad;
            float mw = r.Right - pad - mx;
            float c1h = bodyH * 0.6f;
            RectangleF c1 = new RectangleF(mx, top, mw, c1h);
            MockPanel(g, c1, SkinMap.MA(k, 16, 255, 255, 255), SkinMap.MA(k, 24, 255, 255, 255), big ? 10 : 6);

            // 折线
            using (Pen pen = new Pen(SkinMap.M(k, 125, 240, 224), big ? 2f : 1.3f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                PointF[] pts = new PointF[7];
                float bx = c1.X + pad * 1.4f, bw = c1.Width - pad * 2.8f;
                float byy = c1.Y + pad * 1.6f, bh = c1.Height - pad * 3.2f;
                double[] amp = new double[] { 0.62, 0.30, 0.78, 0.44, 0.70, 0.22, 0.48 };
                for (int i = 0; i < 7; i++)
                    pts[i] = new PointF(bx + bw * i / 6f, byy + bh * (float)amp[i]);
                g.DrawCurve(pen, pts);
            }

            float my2 = c1.Bottom + pad;
            float mh2 = bodyH - c1h - pad;
            float cwid = (mw - pad * 2f) / 3f;
            for (int i = 0; i < 3; i++)
            {
                RectangleF c2 = new RectangleF(mx + i * (cwid + pad), my2, cwid, mh2);
                MockPanel(g, c2, SkinMap.MA(k, 14, 255, 255, 255), SkinMap.MA(k, 22, 255, 255, 255), big ? 9 : 5);
                using (SolidBrush b = new SolidBrush(SkinMap.MA(k, 140, 205, 220, 236)))
                    Gfx.FillRound(g, b, new RectangleF(c2.X + pad * 0.8f, c2.Y + pad * 0.9f, c2.Width * 0.52f, Math.Max(2f, mh2 * 0.13f)), 2f);
                using (SolidBrush b = new SolidBrush(SkinMap.M(k, i == 1 ? 242 : 69, i == 1 ? 169 : 214, i == 1 ? 59 : 196)))
                    Gfx.FillRound(g, b, new RectangleF(c2.X + pad * 0.8f, c2.Bottom - pad * 1.4f, c2.Width * 0.3f, Math.Max(2f, mh2 * 0.11f)), 2f);
            }

            g.Restore(st);
            using (Pen pen = new Pen(SkinMap.MA(k, 40, 255, 255, 255), 1f))
            using (GraphicsPath p = Gfx.Round(r, big ? 16 : 9))
                g.DrawPath(pen, p);
        }

        static void MockPanel(Graphics g, RectangleF r, Color fill, Color stroke, float rad)
        {
            using (GraphicsPath p = Gfx.Round(r, rad))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, fill, Color.FromArgb((int)(fill.A * 0.5), fill.R, fill.G, fill.B), LinearGradientMode.Vertical))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(stroke, 1f)) g.DrawPath(pen, p);
            }
        }

        bool UiMouseDown(Point p)
        {
            if (!uiOpen) return false;
            if (UiCloseR.Contains(p)) { uiOpen = false; Invalidate(); return true; }
            for (int i = 0; i < Skins.Count; i++)
                if (uiCardR[i].Contains(p)) { ApplySkin(i); return true; }
            if (UiSaveR.Contains(p)) { Skins.Save(); uiOpen = false; Invalidate(); return true; }
            if (UiResetR.Contains(p)) { ApplySkin(0); return true; }
            return true; // 弹层内其它位置吞掉点击
        }
    }
}
