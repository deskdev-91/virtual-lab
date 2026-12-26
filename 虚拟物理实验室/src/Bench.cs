using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab
{
    /* ================= 空白实验台：器材齐全，自己摆、自己用 ================= */
    public class BenchItem
    {
        public string Type;
        public float Nx, Ny;      // 相对台面的归一化位置
        public bool On;
        public float V;
        public BenchItem(string t, float nx, float ny) { Type = t; Nx = nx; Ny = ny; }
    }

    public partial class LabForm
    {
        public bool BenchOn;
        List<BenchItem> bItems = new List<BenchItem>();
        BenchItem bDrag;
        float bDragDx, bDragDy;
        bool bMoved;
        Point bDownAt;
        RectangleF bCanvas;
        string bTip = "";
        float bTipT;
        float bRoom = 24f, bThermo = 24f;

        static readonly string[] KitA = { "beaker", "flask", "tube", "cylinder", "dish", "funnel", "paper", "rod", "dropper", "wash" };
        static readonly string[] KitB = { "lamp", "tripod", "scale", "weight", "ruler", "stopwatch", "force", "thermo", "ph", "spoon" };

        static string KitName(string t)
        {
            if (t == "beaker") return "烧杯";
            if (t == "flask") return "锥形瓶";
            if (t == "tube") return "试管";
            if (t == "cylinder") return "量筒";
            if (t == "dish") return "蒸发皿";
            if (t == "funnel") return "漏斗";
            if (t == "paper") return "滤纸";
            if (t == "rod") return "玻璃棒";
            if (t == "dropper") return "胶头滴管";
            if (t == "wash") return "洗瓶";
            if (t == "lamp") return "酒精灯";
            if (t == "tripod") return "三脚架";
            if (t == "scale") return "托盘天平";
            if (t == "weight") return "砝码";
            if (t == "ruler") return "刻度尺";
            if (t == "stopwatch") return "秒表";
            if (t == "force") return "测力计";
            if (t == "thermo") return "温度计";
            if (t == "ph") return "pH 试纸";
            if (t == "spoon") return "药匙";
            return t;
        }

        void BenchTip(string s) { bTip = s; bTipT = 3.2f; }

        public void BenchToggle()
        {
            BenchOn = !BenchOn;
            if (BenchOn && bItems.Count == 0) LoadBench();
            BenchTip(BenchOn ? "空白实验台：左边点器材，放上台面就能用" : "已回到原实验台");
            Invalidate();
        }

        void BenchTick(float dt)
        {
            if (bTipT > 0) bTipT -= dt;
            bool lampOn = false;
            foreach (BenchItem it in bItems) if (it.Type == "lamp" && it.On) lampOn = true;
            bRoom = lampOn ? 34f : 24f;
            foreach (BenchItem it in bItems)
            {
                if (it.Type == "stopwatch" && it.On) it.V += dt;
                if (it.Type == "thermo") it.V += ((lampOn ? 82f : 24f) - it.V) * Math.Min(1f, 0.6f * dt);
            }
            bThermo += (bRoom - bThermo) * Math.Min(1f, 0.5f * dt);
        }

        void BenchPlace(string type)
        {
            float nx = 0.5f + (float)(new Random(Guid.NewGuid().GetHashCode()).NextDouble() - 0.5) * 0.12f;
            float ny = 0.62f + (float)(new Random(Guid.NewGuid().GetHashCode()).NextDouble() - 0.5) * 0.06f;
            BenchItem it = new BenchItem(type, nx, ny);
            if (type == "stopwatch" || type == "thermo") it.V = type == "thermo" ? 24f : 0f;
            bItems.Add(it);
            BenchTip("已放上「" + KitName(type) + "」，按住可拖动，点一下用起来");
            Invalidate();
        }

        void BenchFill()
        {
            bItems.Clear();
            string[] full = { "ruler", "ph", "thermo", "stopwatch", "force", "weight", "scale",
                              "wash", "dropper", "spoon", "rod", "paper", "funnel", "dish",
                              "lamp", "tripod", "beaker", "flask", "tube", "cylinder" };
            float[] px = { 0.09f, 0.21f, 0.33f, 0.45f, 0.57f, 0.69f, 0.84f,
                           0.10f, 0.22f, 0.34f, 0.46f, 0.58f, 0.70f, 0.84f,
                           0.12f, 0.24f, 0.38f, 0.52f, 0.64f, 0.78f };
            float[] py = { 0.30f, 0.30f, 0.30f, 0.30f, 0.30f, 0.30f, 0.30f,
                           0.60f, 0.60f, 0.60f, 0.60f, 0.60f, 0.60f, 0.60f,
                           0.86f, 0.84f, 0.82f, 0.82f, 0.82f, 0.82f };
            for (int i = 0; i < full.Length; i++)
            {
                BenchItem it = new BenchItem(full[i], px[i], py[i]);
                if (it.Type == "thermo") it.V = 24f;
                bItems.Add(it);
            }
            BenchTip("标准器材已摆满：20 件，酒精灯 / 秒表 / 温度计 / 天平可点着用");
            Invalidate();
        }

        void BenchClear()
        {
            bItems.Clear();
            BenchTip("台面已清空");
            Invalidate();
        }

        string BenchFile { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "bench.txt"); } }

        void BenchSave()
        {
            try
            {
                string dir = Path.GetDirectoryName(BenchFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                StringBuilder sb = new StringBuilder();
                foreach (BenchItem it in bItems)
                    sb.AppendLine("B|" + it.Type + "|" + it.Nx.ToString("0.###") + "|" + it.Ny.ToString("0.###") + "|" + (it.On ? "1" : "0"));
                File.WriteAllText(BenchFile, sb.ToString(), Encoding.UTF8);
                BenchTip("台面布局已保存到 data\\bench.txt");
            }
            catch { BenchTip("保存失败，检查目录权限"); }
        }

        void LoadBench()
        {
            try
            {
                if (!File.Exists(BenchFile)) return;
                string[] lines = File.ReadAllLines(BenchFile, Encoding.UTF8);
                foreach (string ln in lines)
                {
                    if (string.IsNullOrEmpty(ln)) continue;
                    string[] f = ln.Split('|');
                    if (f[0] != "B" || f.Length < 5) continue;
                    float nx, ny;
                    if (!float.TryParse(f[2], out nx) || !float.TryParse(f[3], out ny)) continue;
                    BenchItem it = new BenchItem(f[1], nx, ny);
                    it.On = f[4] == "1";
                    bItems.Add(it);
                }
            }
            catch { }
        }

        void BenchItemClick(BenchItem it)
        {
            if (it.Type == "lamp") { it.On = !it.On; BenchTip(it.On ? "酒精灯已点燃" : "酒精灯已熄灭"); }
            else if (it.Type == "stopwatch") { it.On = !it.On; BenchTip(it.On ? "秒表开始计时" : "秒表停在 " + it.V.ToString("0.00") + " s"); }
            else if (it.Type == "scale")
            {
                int n = 0;
                foreach (BenchItem o in bItems) if (o.Type == "weight") n++;
                BenchTip(n > 0 ? "托盘天平读数：" + (n * 50f).ToString("0.0") + " g" : "天平上还没放砝码，读数为 0.0 g");
            }
            else if (it.Type == "force")
            {
                int n = 0;
                foreach (BenchItem o in bItems) if (o.Type == "weight") n++;
                BenchTip("测力计读数：" + (n * 0.49f).ToString("0.00") + " N");
            }
            else if (it.Type == "paper") BenchTip("滤纸已放好，配漏斗就能过滤");
            else if (it.Type == "ruler") BenchTip("刻度尺按屏幕实际尺寸标注，1 大格 = 1 cm");
            else BenchTip("「" + KitName(it.Type) + "」已拿在手上（拖动可移动位置）");
            Invalidate();
        }

        void BenchMouseDown(Point p)
        {
            bDownAt = p;
            bMoved = false;
            for (int i = hits.Count - 1; i >= 0; i--)
            {
                if (!hits[i].R.Contains(p)) continue;
                string[] f = hits[i].Act.Split('|');
                if (f[0] == "bitem")
                {
                    int idx = int.Parse(f[1]);
                    if (idx >= 0 && idx < bItems.Count)
                    {
                        bDrag = bItems[idx];
                        float cx = bCanvas.X + bDrag.Nx * bCanvas.Width;
                        float cy = bCanvas.Y + bDrag.Ny * bCanvas.Height;
                        bDragDx = p.X - cx; bDragDy = p.Y - cy;
                        return;
                    }
                }
                DoAction(hits[i].Act);
                return;
            }
        }

        void BenchMouseMove(Point p)
        {
            if (bDrag == null) return;
            if (Math.Abs(p.X - bDownAt.X) + Math.Abs(p.Y - bDownAt.Y) > 4) bMoved = true;
            if (!bMoved) return;
            float nx = (p.X - bDragDx - bCanvas.X) / Math.Max(1f, bCanvas.Width);
            float ny = (p.Y - bDragDy - bCanvas.Y) / Math.Max(1f, bCanvas.Height);
            bDrag.Nx = Math.Max(0.02f, Math.Min(0.98f, nx));
            bDrag.Ny = Math.Max(0.10f, Math.Min(0.95f, ny));
            Invalidate(false);
        }

        void BenchMouseUp()
        {
            if (bDrag != null && !bMoved) BenchItemClick(bDrag);
            if (bDrag != null && bMoved) BenchTip("「" + KitName(bDrag.Type) + "」已挪位置");
            bDrag = null;
        }

        /* ---------------- 绘制 ---------------- */
        void DrawBench(Graphics g)
        {
            float top = 88, bottom = H - 24;
            RectangleF left = new RectangleF(24, top, 272, bottom - top);
            RectangleF center = new RectangleF(left.Right + 16, top, W - left.Right - 16 - 344, bottom - top);
            RectangleF right = new RectangleF(center.Right + 16, top, 328, bottom - top);

            Panel(g, left);
            PanelHeader(g, left, "器材库", bItems.Count + " 件");
            float cx = left.X + 12, cy = left.Y + 54;
            Gfx.Txt(g, "玻璃器皿", Theme.F10, Theme.Dim2, cx, cy);
            cy += 20;
            for (int i = 0; i < KitA.Length; i++)
            {
                float col = i % 2, rowi = i / 2;
                RectangleF card = new RectangleF(left.X + 12 + col * 124, cy + rowi * 68, 116, 60);
                BenchKitCard(g, card, KitA[i]);
            }
            cy += 5 * 68 + 14;
            Gfx.Txt(g, "加热 · 测量 · 取用", Theme.F10, Theme.Dim2, cx, cy);
            cy += 20;
            for (int i = 0; i < KitB.Length; i++)
            {
                float col = i % 2, rowi = i / 2;
                RectangleF card = new RectangleF(left.X + 12 + col * 124, cy + rowi * 68, 116, 60);
                BenchKitCard(g, card, KitB[i]);
            }

            // 台面
            bCanvas = new RectangleF(center.X + 18, center.Y + 56, center.Width - 36, center.Height - 132);
            Panel(g, center);
            Gfx.Txt(g, "空白实验台 · 自由摆放", Theme.F14, Theme.Text, center.X + 18, center.Y + 14);
            Gfx.Txt(g, "点左侧器材放上台面；按住拖动摆位；点一下酒精灯 / 秒表 / 温度计 / 天平即可使用",
                Theme.F9, Color.FromArgb(130, 178, 198, 218), center.X + 19, center.Y + 36);

            BenchTop(g, bCanvas);

            // HUD 芯片
            float hx = center.X + 18, hy = center.Y + 52;
            hx = BenchChip(g, hx, hy, "室温 " + bThermo.ToString("0.0") + " ℃", Theme.Cyan);
            hx = BenchChip(g, hx, hy, "常压 1 atm", Color.FromArgb(160, 200, 220, 236));
            hx = BenchChip(g, hx, hy, "器材 " + bItems.Count + " 件", Theme.Mint);

            // 台面细网格
            using (Pen p = new Pen(Color.FromArgb(9, 255, 255, 255), 1f))
            {
                for (float x = bCanvas.X; x < bCanvas.Right; x += 44) g.DrawLine(p, x, bCanvas.Y, x, bCanvas.Bottom - 40);
                for (float y = bCanvas.Y; y < bCanvas.Bottom - 40; y += 44) g.DrawLine(p, bCanvas.X, y, bCanvas.Right, y);
            }
            // 台面后沿 + 桌面
            float tableY = bCanvas.Bottom - 46;
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(bCanvas.X, tableY, bCanvas.Width, 46),
                Color.FromArgb(30, 210, 226, 238), Color.FromArgb(8, 210, 226, 238), LinearGradientMode.Vertical))
                g.FillRectangle(b, bCanvas.X, tableY, bCanvas.Width, 46);
            using (Pen p = new Pen(Color.FromArgb(90, 226, 240, 250), 1.2f)) g.DrawLine(p, bCanvas.X, tableY, bCanvas.Right, tableY);

            if (bItems.Count == 0)
            {
                Gfx.TxtC(g, "台面空着 —— 从左边点一件器材放上来", Theme.F13, Color.FromArgb(170, 206, 226, 242),
                    bCanvas.X + bCanvas.Width / 2f, bCanvas.Y + bCanvas.Height / 2f - 10);
                Gfx.TxtC(g, "也可以点右下角「一键摆满标准器材」，20 件一次到位", Theme.F11, Color.FromArgb(140, 196, 214, 232),
                    bCanvas.X + bCanvas.Width / 2f, bCanvas.Y + bCanvas.Height / 2f + 18);
            }

            for (int i = 0; i < bItems.Count; i++)
            {
                BenchItem it = bItems[i];
                float ix = bCanvas.X + it.Nx * bCanvas.Width;
                float iy = bCanvas.Y + it.Ny * bCanvas.Height;
                BenchItemArt(g, it, ix, iy);
                RectangleF hr = new RectangleF(ix - 44, iy - 62, 88, 84);
                AddHit(hr, "bitem|" + i);
                if (hr.Contains(mouse) || it == bDrag)
                {
                    using (GraphicsPath p = Gfx.Round(hr, 10))
                    using (Pen pen = new Pen(Color.FromArgb(it == bDrag ? 120 : 60, 125, 240, 224), 1f))
                        g.DrawPath(pen, p);
                }
            }

            // 右侧提示
            Panel(g, right);
            PanelHeader(g, right, "怎么玩", "空白台 · 自由搭");
            float rx = right.X + 16, ry = right.Y + 58;
            string[] tips = new string[]
            {
                "器材分两组：玻璃器皿 / 加热·测量·取用。",
                "点一下卡片，器材就放上台面。",
                "",
                "按住 → 拖动摆位；位置可保存。",
                "点一下 → 用起来：",
                "酒精灯：点燃 / 熄灭，温度计跟着升",
                "秒表：开始 / 暂停，读数实时走",
                "天平：配砝码，直接读克数",
                "测力计：配砝码，读拉力 N",
                "刻度尺：1 大格 = 1 cm",
                "",
                "布局写在 data\\bench.txt，下次打开还在。",
                "按 B 键可随时回到原实验台。"
            };
            foreach (string s in tips)
            {
                if (s.Length == 0) { ry += 8; continue; }
                Gfx.Txt(g, s, Theme.F10, Color.FromArgb(178, 194, 214, 234), rx, ry);
                ry += 21;
            }

            float by = right.Bottom - 132;
            RectangleF b1 = new RectangleF(rx, by, right.Width - 32, 34);
            RectangleF b2 = new RectangleF(rx, by + 42, (right.Width - 40) / 2f, 32);
            RectangleF b3 = new RectangleF(b2.Right + 8, by + 42, (right.Width - 40) / 2f, 32);
            GhostButton(g, b1, "一键摆满标准器材（20 件）", b1.Contains(mouse), true, Theme.F12);
            AddHit(b1, "bfill");
            GhostButton(g, b2, "清空台面", b2.Contains(mouse), false, Theme.F11);
            AddHit(b2, "bclear");
            GhostButton(g, b3, "保存布局", b3.Contains(mouse), false, Theme.F11);
            AddHit(b3, "bsave");

            Gfx.Txt(g, "已放 " + bItems.Count + " 件 · 数据写在 data\\bench.txt", Theme.F9, Color.FromArgb(120, 160, 185, 208), rx, by - 22);

            if (bTipT > 0 && bTip.Length > 0)
            {
                float a = Math.Min(1f, bTipT);
                Gfx.TxtC(g, bTip, Theme.F11, Color.FromArgb((int)(230 * a), 242, 200, 120),
                    bCanvas.X + bCanvas.Width / 2f, bCanvas.Bottom + 6);
            }
        }

        float BenchWrap(Graphics g, string s, float x, float y, float w, Font f, Color c)
        {
            string line = "";
            foreach (char ch in s)
            {
                string test = line + ch;
                if (g.MeasureString(test, f).Width > w && line.Length > 0)
                {
                    Gfx.Txt(g, line, f, c, x, y);
                    y += f.Height + 4;
                    line = ch.ToString();
                }
                else line = test;
            }
            if (line.Length > 0) { Gfx.Txt(g, line, f, c, x, y); y += f.Height + 4; }
            return y;
        }

        float BenchChip(Graphics g, float x, float y, string s, Color c)
        {
            float w = g.MeasureString(s, Theme.F9).Width + 20;
            RectangleF r = new RectangleF(x, y, w, 22);
            using (GraphicsPath p = Gfx.Round(r, 11))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 12, 18, 28))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(90, c), 1f)) g.DrawPath(pen, p);
            }
            Gfx.Txt(g, s, Theme.F9, c, r.X + 10, r.Y + 5);
            return r.Right + 8;
        }

        void BenchKitCard(Graphics g, RectangleF r, string type)
        {
            bool hov = r.Contains(mouse);
            using (GraphicsPath p = Gfx.Round(r, 9))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 26 : 12, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(hov ? Color.FromArgb(70, 125, 240, 224) : Color.FromArgb(24, 255, 255, 255), 1f))
                    g.DrawPath(pen, p);
            }
            BenchItem art = new BenchItem(type, 0, 0);
            float ks = (type == "ruler" || type == "dish" || type == "scale" || type == "tripod" ||
                        type == "ph" || type == "rod" || type == "wash") ? 0.44f : 0.52f;
            BenchItemArt(g, art, r.X + 26, r.Y + 44, ks);
            Gfx.Txt(g, KitName(type), Theme.F10, hov ? Theme.Text : Color.FromArgb(200, 200, 216, 232), r.X + 56, r.Y + 24);
            AddHit(r, "bplace|" + type);
        }

        void BenchTop(Graphics g, RectangleF r)
        {
            using (GraphicsPath p = Gfx.Round(r, 12))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(16, 22, 32), Color.FromArgb(8, 12, 20), 90f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(26, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
        }

        /* ---------------- 器材画法 ---------------- */
        void BenchItemArt(Graphics g, BenchItem it, float cx, float cy)
        {
            BenchItemArt(g, it, cx, cy, 1f);
            if (it.Type == "stopwatch")
                Gfx.TxtC(g, it.V.ToString("0.00"), Theme.M10, Theme.Mint, cx, cy + 26);
            if (it.Type == "thermo")
                Gfx.TxtC(g, it.V.ToString("0.0") + "℃", Theme.M10, Theme.Amber, cx, cy + 26);
        }

        void BenchItemArt(Graphics g, BenchItem it, float cx, float cy, float s)
        {
            Color glass = Color.FromArgb(200, 214, 232, 244);
            Color water = Color.FromArgb(120, 120, 190, 236);
            using (Pen pen = new Pen(glass, 1.4f * s))
            using (SolidBrush gb = new SolidBrush(Color.FromArgb(40, 214, 232, 244)))
            using (SolidBrush wb = new SolidBrush(water))
            {
                if (it.Type == "beaker")
                {
                    RectangleF b = new RectangleF(cx - 26 * s, cy - 62 * s, 52 * s, 62 * s);
                    using (GraphicsPath p = Gfx.Round(b, 5 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    g.FillRectangle(wb, b.X + 2 * s, b.Y + 30 * s, b.Width - 4 * s, b.Height - 32 * s);
                    for (int i = 1; i <= 3; i++) g.DrawLine(pen, b.X + 4 * s, b.Y + 10 * s + i * 13 * s, b.X + 13 * s, b.Y + 10 * s + i * 13 * s);
                }
                else if (it.Type == "flask")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddLine(cx - 7 * s, cy - 78 * s, cx + 7 * s, cy - 78 * s);
                        p.AddLine(cx + 7 * s, cy - 78 * s, cx + 7 * s, cy - 42 * s);
                        p.AddLine(cx + 7 * s, cy - 42 * s, cx + 26 * s, cy);
                        p.AddLine(cx + 26 * s, cy, cx - 26 * s, cy);
                        p.AddLine(cx - 26 * s, cy, cx - 7 * s, cy - 42 * s);
                        p.AddLine(cx - 7 * s, cy - 42 * s, cx - 7 * s, cy - 78 * s);
                        p.CloseFigure();
                        g.FillPath(gb, p); g.DrawPath(pen, p);
                        using (SolidBrush lb = new SolidBrush(water)) g.FillRectangle(lb, cx - 20 * s, cy - 17 * s, 40 * s, 16 * s);
                    }
                }
                else if (it.Type == "tube")
                {
                    RectangleF b = new RectangleF(cx - 8 * s, cy - 74 * s, 16 * s, 70 * s);
                    using (GraphicsPath p = Gfx.Round(b, 8 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    g.FillRectangle(wb, b.X + 2 * s, b.Y + 34 * s, b.Width - 4 * s, b.Height - 38 * s);
                }
                else if (it.Type == "cylinder")
                {
                    RectangleF b = new RectangleF(cx - 13 * s, cy - 84 * s, 26 * s, 84 * s);
                    using (GraphicsPath p = Gfx.Round(b, 4 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    g.FillRectangle(wb, b.X + 2 * s, b.Y + 40 * s, b.Width - 4 * s, b.Height - 42 * s);
                    for (int i = 1; i <= 4; i++) g.DrawLine(pen, b.X + 3 * s, b.Y + 16 * s * i, b.X + 9 * s, b.Y + 16 * s * i);
                }
                else if (it.Type == "dish")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddBezier(cx - 34 * s, cy - 16 * s, cx - 30 * s, cy, cx - 10 * s, cy, cx, cy);
                        p.AddBezier(cx, cy, cx + 10 * s, cy, cx + 30 * s, cy, cx + 34 * s, cy - 16 * s);
                        p.AddLine(cx + 34 * s, cy - 16 * s, cx - 34 * s, cy - 16 * s);
                        p.CloseFigure();
                        g.FillPath(gb, p); g.DrawPath(pen, p);
                    }
                }
                else if (it.Type == "funnel")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddLine(cx - 26 * s, cy - 54 * s, cx + 26 * s, cy - 54 * s);
                        p.AddLine(cx + 26 * s, cy - 54 * s, cx + 5 * s, cy - 22 * s);
                        p.AddLine(cx + 5 * s, cy - 22 * s, cx + 5 * s, cy);
                        p.AddLine(cx + 5 * s, cy, cx - 5 * s, cy);
                        p.AddLine(cx - 5 * s, cy, cx - 5 * s, cy - 22 * s);
                        p.CloseFigure();
                        g.FillPath(gb, p); g.DrawPath(pen, p);
                    }
                }
                else if (it.Type == "paper")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddLine(cx - 24 * s, cy - 52 * s, cx + 24 * s, cy - 52 * s);
                        p.AddLine(cx + 24 * s, cy - 52 * s, cx, cy);
                        p.CloseFigure();
                        using (SolidBrush pb = new SolidBrush(Color.FromArgb(200, 240, 244, 248))) g.FillPath(pb, p);
                        g.DrawPath(pen, p);
                    }
                    for (int i = 0; i < 6; i++)
                        using (SolidBrush rb = new SolidBrush(Color.FromArgb(200, 150, 120, 96)))
                            g.FillEllipse(rb, cx - 10 * s + (i % 3) * 8 * s, cy - 40 * s + (i / 3) * 7 * s, 4 * s, 4 * s);
                }
                else if (it.Type == "rod")
                {
                    using (Pen rp = new Pen(Color.FromArgb(220, 226, 240, 250), 3.2f * s))
                    {
                        rp.StartCap = LineCap.Round; rp.EndCap = LineCap.Round;
                        g.DrawLine(rp, cx - 26 * s, cy - 6 * s, cx + 26 * s, cy - 44 * s);
                    }
                }
                else if (it.Type == "dropper")
                {
                    using (SolidBrush rb = new SolidBrush(Color.FromArgb(190, 226, 84, 96)))
                        g.FillEllipse(rb, cx - 11 * s, cy - 74 * s, 22 * s, 26 * s);
                    RectangleF t = new RectangleF(cx - 5 * s, cy - 50 * s, 10 * s, 44 * s);
                    using (GraphicsPath p = Gfx.Round(t, 5 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    g.DrawLine(pen, cx, cy - 6 * s, cx, cy);
                }
                else if (it.Type == "wash")
                {
                    RectangleF b = new RectangleF(cx - 20 * s, cy - 62 * s, 40 * s, 62 * s);
                    using (GraphicsPath p = Gfx.Round(b, 8 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    g.FillRectangle(wb, b.X + 3 * s, b.Y + 22 * s, b.Width - 6 * s, b.Height - 24 * s);
                    using (Pen sp = new Pen(glass, 2 * s)) g.DrawLine(sp, cx + 12 * s, cy - 58 * s, cx + 26 * s, cy - 78 * s);
                }
                else if (it.Type == "lamp")
                {
                    RectangleF body = new RectangleF(cx - 20 * s, cy - 30 * s, 40 * s, 30 * s);
                    using (GraphicsPath p = Gfx.Round(body, 6 * s))
                    {
                        using (SolidBrush lb = new SolidBrush(Color.FromArgb(210, 60, 84, 110))) g.FillPath(lb, p);
                        g.DrawPath(pen, p);
                    }
                    g.FillRectangle(new SolidBrush(Color.FromArgb(200, 220, 228, 236)), cx - 7 * s, cy - 38 * s, 14 * s, 9 * s);
                    if (it.On)
                    {
                        using (GraphicsPath fl = new GraphicsPath())
                        {
                            fl.AddBezier(cx, cy - 74 * s, cx - 13 * s, cy - 58 * s, cx - 8 * s, cy - 38 * s, cx, cy - 38 * s);
                            fl.AddBezier(cx, cy - 38 * s, cx + 8 * s, cy - 38 * s, cx + 13 * s, cy - 58 * s, cx, cy - 74 * s);
                            using (SolidBrush fb = new SolidBrush(Color.FromArgb(220, 242, 160, 70))) g.FillPath(fb, fl);
                        }
                        using (SolidBrush core = new SolidBrush(Color.FromArgb(230, 120, 190, 250)))
                            g.FillEllipse(core, cx - 4 * s, cy - 52 * s, 8 * s, 12 * s);
                    }
                }
                else if (it.Type == "tripod")
                {
                    using (Pen tp = new Pen(Color.FromArgb(220, 150, 168, 188), 2.4f * s))
                    {
                        g.DrawLine(tp, cx - 30 * s, cy, cx - 12 * s, cy - 42 * s);
                        g.DrawLine(tp, cx + 30 * s, cy, cx + 12 * s, cy - 42 * s);
                        g.DrawLine(tp, cx, cy, cx, cy - 42 * s);
                    }
                    using (Pen rp = new Pen(Color.FromArgb(220, 176, 194, 212), 3f * s))
                        g.DrawEllipse(rp, cx - 16 * s, cy - 52 * s, 32 * s, 12 * s);
                }
                else if (it.Type == "scale")
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(200, 150, 168, 188)), cx - 34 * s, cy - 8 * s, 68 * s, 8 * s);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(180, 170, 188, 206)), cx - 4 * s, cy - 52 * s, 8 * s, 46 * s);
                    using (Pen bp = new Pen(Color.FromArgb(220, 190, 208, 226), 2.2f * s))
                        g.DrawLine(bp, cx, cy - 52 * s, cx - 32 * s, cy - 40 * s);
                    using (Pen bp = new Pen(Color.FromArgb(220, 190, 208, 226), 2.2f * s))
                        g.DrawLine(bp, cx, cy - 52 * s, cx + 32 * s, cy - 40 * s);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(200, 200, 218, 236)), cx - 40 * s, cy - 42 * s, 18 * s, 7 * s);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(200, 200, 218, 236)), cx + 22 * s, cy - 42 * s, 18 * s, 7 * s);
                }
                else if (it.Type == "weight")
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddLine(cx - 16 * s, cy - 6 * s, cx - 11 * s, cy - 30 * s);
                        p.AddLine(cx - 11 * s, cy - 30 * s, cx + 11 * s, cy - 30 * s);
                        p.AddLine(cx + 11 * s, cy - 30 * s, cx + 16 * s, cy - 6 * s);
                        p.CloseFigure();
                        using (SolidBrush wb2 = new SolidBrush(Color.FromArgb(220, 176, 192, 208))) g.FillPath(wb2, p);
                        g.DrawPath(pen, p);
                    }
                    g.FillEllipse(new SolidBrush(Color.FromArgb(220, 190, 206, 222)), cx - 4 * s, cy - 38 * s, 8 * s, 9 * s);
                }
                else if (it.Type == "ruler")
                {
                    RectangleF rb = new RectangleF(cx - 44 * s, cy - 20 * s, 88 * s, 16 * s);
                    using (SolidBrush rbb = new SolidBrush(Color.FromArgb(220, 226, 196, 120))) g.FillRectangle(rbb, rb);
                    using (Pen rp = new Pen(Color.FromArgb(200, 60, 60, 40), 1f))
                    {
                        g.DrawRectangle(rp, rb.X, rb.Y, rb.Width, rb.Height);
                        for (int i = 0; i <= 8; i++)
                        {
                            float x = rb.X + i * (rb.Width / 8f);
                            g.DrawLine(rp, x, rb.Y, x, rb.Y + (i % 4 == 0 ? 8 * s : 5 * s));
                        }
                    }
                }
                else if (it.Type == "stopwatch")
                {
                    g.FillEllipse(new SolidBrush(Color.FromArgb(210, 40, 52, 68)), cx - 22 * s, cy - 54 * s, 44 * s, 44 * s);
                    g.DrawEllipse(pen, cx - 22 * s, cy - 54 * s, 44 * s, 44 * s);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(220, 200, 218, 236)), cx - 4 * s, cy - 62 * s, 8 * s, 8 * s);
                    float ang = it.V * 3f;
                    g.DrawLine(new Pen(Theme.Mint, 1.6f), cx, cy - 32 * s,
                        cx + (float)Math.Sin(ang) * 14 * s, cy - 32 * s - (float)Math.Cos(ang) * 14 * s);
                }
                else if (it.Type == "force")
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(200, 150, 168, 188)), cx - 9 * s, cy - 66 * s, 18 * s, 66 * s);
                    g.DrawRectangle(pen, cx - 9 * s, cy - 66 * s, 18 * s, 66 * s);
                    using (Pen sp = new Pen(Color.FromArgb(220, 200, 218, 236), 1.6f * s))
                    {
                        for (int i = 0; i < 6; i++)
                            g.DrawLine(sp, cx - 8 * s, cy - 56 * s + i * 8 * s, cx + 8 * s, cy - 52 * s + i * 8 * s);
                    }
                    g.DrawLine(pen, cx, cy, cx, cy + 8 * s);
                    using (Pen hp = new Pen(Color.FromArgb(220, 200, 218, 236), 1.6f * s))
                        g.DrawArc(hp, cx - 7 * s, cy + 6 * s, 14 * s, 12 * s, 0, 180);
                }
                else if (it.Type == "thermo")
                {
                    RectangleF t = new RectangleF(cx - 5 * s, cy - 72 * s, 10 * s, 64 * s);
                    using (GraphicsPath p = Gfx.Round(t, 5 * s)) { g.FillPath(gb, p); g.DrawPath(pen, p); }
                    float lv = Math.Max(0f, Math.Min(1f, (it.V - 0) / 100f));
                    float h = (64 * s - 8 * s) * lv;
                    g.FillRectangle(new SolidBrush(Color.FromArgb(220, 226, 84, 96)), t.X + 2 * s, t.Bottom - 4 * s - h, t.Width - 4 * s, h);
                    g.FillEllipse(new SolidBrush(Color.FromArgb(220, 226, 84, 96)), cx - 8 * s, cy - 12 * s, 16 * s, 16 * s);
                }
                else if (it.Type == "ph")
                {
                    RectangleF p2 = new RectangleF(cx - 8 * s, cy - 62 * s, 16 * s, 62 * s);
                    using (LinearGradientBrush b = new LinearGradientBrush(p2, Color.FromArgb(220, 226, 84, 96), Color.FromArgb(220, 120, 190, 236), 90f))
                        g.FillRectangle(b, p2);
                    g.DrawRectangle(pen, p2.X, p2.Y, p2.Width, p2.Height);
                }
                else if (it.Type == "spoon")
                {
                    using (Pen sp = new Pen(Color.FromArgb(220, 206, 222, 238), 2.6f * s))
                    {
                        sp.StartCap = LineCap.Round; sp.EndCap = LineCap.Round;
                        g.DrawLine(sp, cx - 22 * s, cy - 54 * s, cx + 12 * s, cy - 14 * s);
                    }
                    g.FillEllipse(new SolidBrush(Color.FromArgb(200, 210, 226, 242)), cx + 6 * s, cy - 20 * s, 20 * s, 12 * s);
                }
            }

            if (s >= 0.95f && it.Type != "stopwatch" && it.Type != "thermo")
                Gfx.TxtC(g, KitName(it.Type), Theme.F9, Color.FromArgb(150, 190, 208, 228), cx, cy + 20);
        }
    }
}
