using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Lab
{
    static class Theme
    {
        // 所有颜色都经过皮肤映射：默认肤原样返回，浅色肤做明暗翻转
        public static Color C(int r, int g, int b) { return SkinMap.Map(Skins.Cur, Color.FromArgb(r, g, b)); }
        public static Color CA(int a, int r, int g, int b) { return Color.FromArgb(a, SkinMap.Map(Skins.Cur, Color.FromArgb(r, g, b))); }
        public static Color Cr(Color c) { return SkinMap.Map(Skins.Cur, c); }

        public static Color BgTop { get { return C(11, 17, 30); } }
        public static Color BgBottom { get { return C(7, 12, 20); } }
        public static Color Text { get { return C(233, 239, 248); } }
        public static Color Dim { get { return C(138, 154, 178); } }
        public static Color Dim2 { get { return C(165, 183, 203); } }
        public static Color Cyan { get { return C(69, 214, 196); } }
        public static Color Mint { get { return C(125, 240, 224); } }
        public static Color Amber { get { return C(242, 169, 59); } }
        public static Color Pink { get { return C(226, 100, 140); } }
        public static Color Violet { get { return C(139, 124, 246); } }
        public static Color Line { get { return CA(24, 255, 255, 255); } }
        public static Color White { get { return C(255, 255, 255); } }

        public static readonly Font F9 = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F10 = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F11 = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F12 = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F12B = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font F13 = new Font("Microsoft YaHei UI", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F13B = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font F14 = new Font("Microsoft YaHei UI", 14f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font F15B = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font F17B = new Font("Microsoft YaHei UI", 17f, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font F20B = new Font("Microsoft YaHei UI", 20f, FontStyle.Bold, GraphicsUnit.Pixel);

        public static readonly Font M10 = new Font("Consolas", 10f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M11 = new Font("Consolas", 11f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M12 = new Font("Consolas", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M13 = new Font("Consolas", 13f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M15 = new Font("Consolas", 15f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M16 = new Font("Consolas", 16f, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font M20 = new Font("Consolas", 20f, FontStyle.Regular, GraphicsUnit.Pixel);
    }

    static class Gfx
    {
        public static void Setup(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0.1f) { p.AddRectangle(r); return p; }
            float d = rad * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void FillRound(Graphics g, Brush b, RectangleF r, float rad)
        {
            using (GraphicsPath p = Round(r, rad)) g.FillPath(b, p);
        }
        public static void StrokeRound(Graphics g, Pen pen, RectangleF r, float rad)
        {
            using (GraphicsPath p = Round(r, rad)) g.DrawPath(pen, p);
        }
        public static void Quad(GraphicsPath p, PointF p0, PointF c, PointF p1)
        {
            PointF c1 = new PointF(p0.X + (c.X - p0.X) * 2f / 3f, p0.Y + (c.Y - p0.Y) * 2f / 3f);
            PointF c2 = new PointF(p1.X + (c.X - p1.X) * 2f / 3f, p1.Y + (c.Y - p1.Y) * 2f / 3f);
            p.AddBezier(p0, c1, c2, p1);
        }

        public static void Txt(Graphics g, string s, Font f, Color c, float x, float y)
        {
            using (SolidBrush b = new SolidBrush(c)) g.DrawString(s, f, b, x, y);
        }
        public static void Txt(Graphics g, string s, Font f, Color c, PointF p)
        {
            using (SolidBrush b = new SolidBrush(c)) g.DrawString(s, f, b, p);
        }
        public static void TxtC(Graphics g, string s, Font f, Color c, float cx, float y)
        {
            float w = g.MeasureString(s, f).Width;
            Txt(g, s, f, c, cx - w / 2f, y);
        }
        public static void TxtR(Graphics g, string s, Font f, Color c, float rx, float y)
        {
            float w = g.MeasureString(s, f).Width;
            Txt(g, s, f, c, rx - w, y);
        }
        public static void TxtEllipsis(Graphics g, string s, Font f, Color c, RectangleF r)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                using (SolidBrush b = new SolidBrush(c)) g.DrawString(s, f, b, r, sf);
            }
        }
        public static float WrapHeight(Graphics g, string s, Font f, float w)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            string[] raw = s.Split('\n');
            float total = 0;
            foreach (string para in raw)
            {
                if (para.Length == 0) { total += g.MeasureString("国", f).Height; continue; }
                float lh = g.MeasureString("国", f).Height + 2f;
                string line = "";
                int lines = 0;
                foreach (char ch in para)
                {
                    string test = line + ch;
                    if (g.MeasureString(test, f).Width > w && line.Length > 0)
                    {
                        lines++; line = ch.ToString();
                    }
                    else line = test;
                }
                lines++;
                total += lines * lh;
            }
            return total;
        }
        public static void Wrap(Graphics g, string s, Font f, Color c, float x, float y, float w, int maxLines)
        {
            if (string.IsNullOrEmpty(s)) return;
            float lh = g.MeasureString("国", f).Height + 2f;
            int lineNo = 0;
            const string noStart = "，。、；：？！）》」』%·";
            foreach (string para in s.Split('\n'))
            {
                string line = "";
                foreach (char ch in para)
                {
                    string test = line + ch;
                    bool over = g.MeasureString(test, f).Width > w && line.Length > 0;
                    if (over && noStart.IndexOf(ch) < 0)
                    {
                        if (lineNo >= maxLines) return;
                        Txt(g, line, f, c, x, y + lineNo * lh);
                        lineNo++; line = ch.ToString();
                    }
                    else if (over)
                    {
                        if (lineNo >= maxLines) return;
                        Txt(g, line + ch, f, c, x, y + lineNo * lh);
                        lineNo++; line = "";
                    }
                    else line = test;
                }
                if (line.Length > 0)
                {
                    if (lineNo >= maxLines) return;
                    Txt(g, line, f, c, x, y + lineNo * lh);
                    lineNo++;
                }
            }
        }

        public static Color A(Color c, int alpha) { return Color.FromArgb(alpha, c.R, c.G, c.B); }
        public static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
        public static Color FromArgb565(int r, int g, int b) { return Color.FromArgb(r, g, b); }
    }

    class Hit
    {
        public RectangleF R;
        public string Act;
        public Hit(RectangleF r, string act) { R = r; Act = act; }
    }

    class SliderDef
    {
        public string Key;
        public string Label;
        public string Unit;
        public float Min, Max, Step, Val;
        public RectangleF Track;   // 可点击/拖动区域
        public RectangleF Row;     // 整行
    }

    public static class Build
    {
#if CHEM_ONLY
        public const string Mode = "chem";
#elif PHYS_ONLY
        public const string Mode = "phys";
#else
        public const string Mode = "both";
#endif
        public const string Ver = "1.6.0";
        public static string Title
        {
            get { return Mode == "chem" ? "虚拟化学实验室" : Mode == "phys" ? "虚拟物理实验室" : "虚拟实验室"; }
        }
        public static string Sub
        {
            get
            {
                if (Mode == "chem") return "V I R T U A L   C H E M I S T R Y   L A B";
                if (Mode == "phys") return "V I R T U A L   P H Y S I C S   L A B";
                return "V I R T U A L   L A B   ·   C H E M I S T R Y   &   P H Y S I C S";
            }
        }
    }

    public partial class LabForm : Form
    {
        public ChemState Chem = new ChemState();
        public PhysState Phys = new PhysState();
        public string View = "chem";

        int Wv = 1440, Hv = 900;
        public int W { get { return Wv; } }
        public int H { get { return Hv; } }

        List<Hit> hits = new List<Hit>();
        List<SliderDef> sliders = new List<SliderDef>();
        SliderDef drag;
        Point mouse = new Point(-100, -100);
        Timer timer;
        System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        bool shotMode = false;

        RectangleF ChemTabR, PhysTabR, CloseR, MinR;
        RectangleF BenchR;

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        public LabForm()
        {
            Text = Build.Title;
            View = Build.Mode == "both" ? "chem" : Build.Mode;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int cw = Math.Min(1720, wa.Width - 60);
            int ch = Math.Min(1100, wa.Height - 50);
            ClientSize = new Size(cw, ch);
            MinimumSize = new Size(1180, 800);
            BackColor = Theme.BgBottom;
            DoubleBuffered = true;
            KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            timer = new Timer();
            timer.Interval = 16;
            Store.LoadAll();
            Skins.Load();
            BackColor = Theme.BgBottom;
            timer.Tick += OnTick;
            sw.Start();
            timer.Start();
        }

        void OnTick(object sender, EventArgs e)
        {
            float dt = (float)sw.Elapsed.TotalSeconds;
            sw.Restart();
            if (dt > 0.05f) dt = 0.05f;
            if (View == "chem") Chem.Step(dt);
            else { Phys.Step(dt); PhysToolsStep(dt); }
            if (BenchOn) BenchTick(dt);
            Invalidate(false);
        }

        public void AddHit(RectangleF r, string act) { hits.Add(new Hit(r, act)); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Wv = ClientSize.Width;
            Hv = ClientSize.Height;
            DrawCore(e.Graphics);
        }

        public void RenderTo(Graphics g, int w, int h)
        {
            Wv = w; Hv = h;
            DrawCore(g);
        }

        void DrawCore(Graphics g)
        {
            Gfx.Setup(g);
            hits.Clear();
            sliders.Clear();
            DrawBg(g);
            DrawHeader(g);
            if (bookOpen) DrawBook(g);
            else if (BenchOn) DrawBench(g);
            else if (View == "chem") DrawChem(g);
            else DrawPhys(g);
            if (edOpen) DrawEditor(g);
            if (uiOpen) DrawUiLib(g);
        }

        void DrawBg(Graphics g)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, W, H), Theme.BgTop, Theme.BgBottom, LinearGradientMode.Vertical))
                g.FillRectangle(b, 0, 0, W, H);

            // 顶部两处冷色光晕
            DrawGlow(g, new RectangleF(-180, -420, 1150, 840), Theme.Cyan, 26);
            DrawGlow(g, new RectangleF(W - 780, -460, 1050, 820), Theme.Violet, 30);
            DrawGlow(g, new RectangleF(W / 2f - 460, H - 300, 920, 520), Theme.Amber, 10);

            using (Pen p = new Pen(Theme.CA(7, 255, 255, 255), 1f))
            {
                for (int x = 0; x < W; x += 46) g.DrawLine(p, x, 72, x, H);
                for (int y = 72; y < H; y += 46) g.DrawLine(p, 0, y, W, y);
            }
        }

        public static void DrawGlow(Graphics g, RectangleF r, Color c, int alpha)
        {
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(r);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Color.FromArgb(alpha, c.R, c.G, c.B);
                    b.SurroundColors = new Color[] { Color.FromArgb(0, c.R, c.G, c.B) };
                    b.CenterPoint = new PointF(r.X + r.Width / 2f, r.Y + r.Height / 2f);
                    g.FillPath(b, p);
                }
            }
        }

        void DrawHeader(Graphics g)
        {
            // 底板
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, W, 72), Theme.CA(240, 10, 16, 27), Theme.CA(190, 10, 16, 27), LinearGradientMode.Vertical))
                g.FillRectangle(b, 0, 0, W, 72);
            using (Pen p = new Pen(Theme.Line)) g.DrawLine(p, 0, 71.5f, W, 71.5f);

            // 品牌标
            RectangleF mark = new RectangleF(24, 17, 38, 38);
            using (GraphicsPath p = Gfx.Round(mark, 12))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(mark, Theme.CA(64, 69, 214, 196), Theme.CA(64, 139, 124, 246), 45f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(90, 69, 214, 196), 1.2f)) g.DrawPath(pen, p);
            }
            using (Pen pen = new Pen(Theme.Mint, 1.6f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                // 烧瓶
                g.DrawLine(pen, 37, 27, 49, 27);
                g.DrawLine(pen, 39.5f, 27, 39.5f, 33);
                g.DrawLine(pen, 46.5f, 27, 46.5f, 33);
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddLine(39.5f, 33, 33.5f, 45);
                    p.AddBezier(33.5f, 45, 32.8f, 47.4f, 34.4f, 48, 37, 48);
                    p.AddLine(37, 48, 49, 48);
                    p.AddBezier(49, 48, 51.6f, 48, 53.2f, 47.4f, 52.5f, 45);
                    p.AddLine(52.5f, 45, 46.5f, 33);
                    g.DrawPath(pen, p);
                }
                g.DrawLine(pen, 36.5f, 42.5f, 49.5f, 42.5f);
            }

            Gfx.Txt(g, Build.Title, Theme.F17B, Theme.Text, 74, 14);
            Gfx.Txt(g, Build.Sub, Theme.F9, Theme.Dim, 75, 38);

            if (Build.Mode == "both")
            {
                // 视图切换
                float tabW = 116, tabH = 38, gap = 4;
                float boxW = tabW * 2 + gap * 2 + 8;
                RectangleF box = new RectangleF((W - boxW) / 2f, 16, boxW, 40);
                using (GraphicsPath p = Gfx.Round(box, 12))
                {
                    using (SolidBrush b = new SolidBrush(Theme.CA(12, 255, 255, 255))) g.FillPath(b, p);
                    using (Pen pen = new Pen(Theme.Line)) g.DrawPath(pen, p);
                }
                ChemTabR = new RectangleF(box.X + 4, box.Y + 4, tabW, tabH);
                PhysTabR = new RectangleF(ChemTabR.Right + gap, box.Y + 4, tabW, tabH);

                DrawTab(g, ChemTabR, "化学实验室", View == "chem");
                DrawTab(g, PhysTabR, "物理实验室", View == "phys");
            }
            else
            {
                // 单模块版本：静态标识
                ChemTabR = RectangleF.Empty;
                PhysTabR = RectangleF.Empty;
                string lb = Build.Mode == "chem" ? "化学实验室" : "物理实验室";
                float pw = 132;
                RectangleF pill = new RectangleF((W - pw) / 2f, 17, pw, 38);
                using (GraphicsPath p = Gfx.Round(pill, 11))
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(pill, Theme.C(87, 227, 208), Theme.C(62, 198, 180), 45f))
                        g.FillPath(b, p);
                }
                Gfx.TxtC(g, lb, Theme.F13B, Theme.C(4, 18, 15), pill.X + pw / 2f, pill.Y + 11);
            }

            // 教材入口
            BookBtnR = new RectangleF(W - 500, 17, 104, 38);
            DrawBookTab(g, BookBtnR);

            // 界面库入口
            UiLibR = new RectangleF(W - 386, 17, 126, 38);
            DrawUiTab(g, UiLibR);

            // 空白实验台入口
            BenchR = new RectangleF(W - 246, 17, 126, 38);
            DrawBenchTab(g, BenchR);

            // 窗口按钮
            CloseR = new RectangleF(W - 56, 18, 36, 36);
            MinR = new RectangleF(W - 100, 18, 36, 36);
            DrawWinBtn(g, MinR, false);
            DrawWinBtn(g, CloseR, true);

            using (Pen pen = new Pen(Color.FromArgb(220, Theme.Dim2), 1.3f))
            {
                g.DrawLine(pen, MinR.X + 12, MinR.Y + 19, MinR.X + 24, MinR.Y + 19);
                g.DrawLine(pen, CloseR.X + 13, CloseR.Y + 13, CloseR.X + 23, CloseR.Y + 23);
                g.DrawLine(pen, CloseR.X + 23, CloseR.Y + 13, CloseR.X + 13, CloseR.Y + 23);
            }
        }

        void DrawWinBtn(Graphics g, RectangleF r, bool close)
        {
            bool hover = r.Contains(mouse);
            if (!hover) return;
            using (GraphicsPath p = Gfx.Round(r, 9))
            {
                using (SolidBrush b = new SolidBrush(close ? Theme.CA(70, 226, 100, 140) : Theme.CA(26, 255, 255, 255)))
                    g.FillPath(b, p);
            }
        }

        void DrawTab(Graphics g, RectangleF r, string text, bool active)
        {
            bool hover = r.Contains(mouse);
            if (active)
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.C(87, 227, 208), Theme.C(62, 198, 180), 45f))
                        g.FillPath(b, p);
                }
                Gfx.TxtC(g, text, Theme.F13B, Theme.C(4, 18, 15), r.X + r.Width / 2f, r.Y + 11);
            }
            else
            {
                if (hover)
                {
                    using (GraphicsPath p = Gfx.Round(r, 9))
                    using (SolidBrush b = new SolidBrush(Theme.CA(16, 255, 255, 255))) g.FillPath(b, p);
                }
                Gfx.TxtC(g, text, Theme.F13, hover ? Theme.Text : Theme.Dim, r.X + r.Width / 2f, r.Y + 11);
            }
            AddHit(r, "tab|" + (text.StartsWith("化学") ? "chem" : "phys"));
        }

        void DrawBenchTab(Graphics g, RectangleF r)
        {
            bool hover = r.Contains(mouse);
            if (BenchOn)
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.C(240, 178, 96), Theme.C(214, 138, 58), 45f))
                        g.FillPath(b, p);
                }
                Gfx.TxtC(g, "空白实验台", Theme.F13B, Theme.C(24, 14, 4), r.X + r.Width / 2f, r.Y + 11);
            }
            else
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                {
                    using (SolidBrush b = new SolidBrush(hover ? Theme.CA(34, 255, 255, 255) : Theme.CA(16, 255, 255, 255)))
                        g.FillPath(b, p);
                    using (Pen pen = new Pen(hover ? Theme.CA(110, 240, 178, 96) : Theme.CA(40, 240, 178, 96), 1f))
                        g.DrawPath(pen, p);
                }
                Gfx.TxtC(g, "空白实验台", Theme.F13, hover ? Theme.C(240, 200, 140) : Theme.CA(190, 206, 222, 238), r.X + r.Width / 2f, r.Y + 11);
            }
            AddHit(r, "bench|toggle");
        }

        void DoAction(string act)
        {
            string[] parts = act.Split('|');
            string kind = parts[0];
            string arg = parts.Length > 1 ? parts[1] : "";
            if (kind == "tab") { View = arg; Phys.Running = true; }
            else if (kind == "book") { if (arg == "load") LoadLesson(); else if (arg == "close") bookOpen = false; else ToggleBook(); }
            else if (kind == "uitoggle") ToggleUiLib();
            else if (kind == "uiclose") uiOpen = false;
            else if (kind == "uisave") { Skins.Save(); uiOpen = false; }
            else if (kind == "uireset") ApplySkin(0);
            else if (kind == "ui") ApplySkin(int.Parse(arg));
            else if (kind == "bench") BenchToggle();
            else if (kind == "bplace") { if (!BenchOn) BenchOn = true; BenchPlace(arg); }
            else if (kind == "bfill") BenchFill();
            else if (kind == "bclear") BenchClear();
            else if (kind == "bsave") BenchSave();
            else if (kind == "btab") bTab = int.Parse(arg);
            else if (kind == "bnew") OpenKit();
            else if (kind == "reagent") Chem.Add(arg);
            else if (kind == "wash") Chem.Wash();
            else if (kind == "stir") Chem.DoStir();
            else if (kind == "demo") Chem.Demo();
            else if (kind == "heat") Chem.ToggleHeat();
            else if (kind == "filter") Chem.Filter();
            else if (kind == "weigh") Chem.Weigh();
            else if (kind == "clearres") { Chem.Residue = ""; Chem.ScaleRead = ""; Chem.Log("取下滤纸，清空残渣"); }
            else if (kind == "module") SetModule(arg);
            else if (kind == "play")
            {
                Phys.Running = !Phys.Running;
            }
            else if (kind == "reset") Phys.ResetAll(true);
            else if (kind == "nudge") Phys.Nudge();
            else if (kind == "mode") Phys.Mode = arg;
            else if (kind == "charge") { Phys.LorSign = arg == "1" ? 1 : -1; }
            else if (kind == "coltype") { Phys.ColType = arg; Phys.ResetCollision(); }
            else if (kind == "edit") OpenEditor(arg);
            else if (kind == "tool") ToolAction(arg);
            Invalidate();
        }

        public void SetModule(string m)
        {
            Phys.Module = m;
            Phys.T = 0; Phys.ProjT = 0; Phys.Theta = 0.42f; Phys.Omega = 0; Phys.Trail.Clear();
            if (m == "collision") Phys.ResetCollision();
            Phys.Running = true;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            mouse = e.Location;
            if (uiOpen) { UiMouseDown(e.Location); return; }
            if (edOpen) { HandleEditorClick(e.Location); return; }
            if (CloseR.Contains(e.Location)) { Close(); return; }
            if (MinR.Contains(e.Location)) { WindowState = FormWindowState.Minimized; return; }
            if (ChemTabR.Contains(e.Location)) { DoAction("tab|chem"); return; }
            if (PhysTabR.Contains(e.Location)) { DoAction("tab|phys"); return; }
            if (BookBtnR.Contains(e.Location)) { ToggleBook(); return; }
            if (bookOpen) { BookMouseDown(e.Location); return; }
            if (UiLibR.Contains(e.Location)) { DoAction("uitoggle|open"); return; }
            if (BenchR.Contains(e.Location)) { DoAction("bench|toggle"); return; }
            if (e.Y < 72)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
                return;
            }
            if (BenchOn) { BenchMouseDown(e.Location); return; }
            foreach (SliderDef s in sliders)
            {
                if (s.Track.Contains(e.Location))
                {
                    drag = s;
                    SetSliderFromX(s, e.X);
                    Invalidate();
                    return;
                }
            }
            for (int i = hits.Count - 1; i >= 0; i--)
            {
                if (hits[i].R.Contains(e.Location)) { DoAction(hits[i].Act); return; }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            mouse = e.Location;
            if (BenchOn) { BenchMouseMove(e.Location); Invalidate(false); return; }
            if (drag != null) SetSliderFromX(drag, e.X);
            Invalidate(false);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (BenchOn) BenchMouseUp();
            drag = null;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            mouse = new Point(-100, -100);
            Invalidate(false);
        }

        void SetSliderFromX(SliderDef s, float x)
        {
            float t = (x - s.Track.X) / s.Track.Width;
            if (t < 0) t = 0; if (t > 1) t = 1;
            float v = s.Min + (s.Max - s.Min) * t;
            if (s.Step > 0) v = (float)Math.Round(v / s.Step) * s.Step;
            if (v < s.Min) v = s.Min; if (v > s.Max) v = s.Max;
            Phys.SetParam(s.Key, v);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84 && WindowState == FormWindowState.Normal)
            {
                Point p = PointToClient(new Point((short)((int)m.LParam & 0xFFFF), (short)(((int)m.LParam >> 16) & 0xFFFF)));
                int edge = 6;
                bool l = p.X < edge, r = p.X > ClientSize.Width - edge;
                bool t = p.Y < edge, b = p.Y > ClientSize.Height - edge;
                if (l && t) { m.Result = (IntPtr)13; return; }
                if (r && t) { m.Result = (IntPtr)14; return; }
                if (l && b) { m.Result = (IntPtr)16; return; }
                if (r && b) { m.Result = (IntPtr)17; return; }
                if (l) { m.Result = (IntPtr)10; return; }
                if (r) { m.Result = (IntPtr)11; return; }
                if (t) { m.Result = (IntPtr)12; return; }
                if (b) { m.Result = (IntPtr)15; return; }
            }
            base.WndProc(ref m);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            if (mouse.Y < 72)
                WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
            base.OnDoubleClick(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (uiOpen)
            {
                if (keyData == Keys.Escape) { uiOpen = false; Invalidate(); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (bookOpen)
            {
                if (keyData == Keys.Escape) { bookOpen = false; Invalidate(); return true; }
                if (keyData == Keys.Up) { bookSel = Math.Max(0, bookSel - 1); bookTextScroll = 0; Invalidate(); return true; }
                if (keyData == Keys.Down) { bookSel = Math.Min(bookVis.Count - 1, bookSel + 1); bookTextScroll = 0; Invalidate(); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (keyData == Keys.Escape)
            {
                if (WindowState == FormWindowState.Maximized) { WindowState = FormWindowState.Normal; return true; }
                Close();
                return true;
            }
            if (bkOpen)
            {
                if (keyData == Keys.Escape) { CloseKit(); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (edOpen)
            {
                if (keyData == Keys.Escape) { CloseEditor(); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (keyData == Keys.B) { BenchToggle(); return true; }
            if (keyData == Keys.L) { ToggleBook(); return true; }
            if (keyData == Keys.U) { ToggleUiLib(); return true; }
            if (keyData == Keys.D1 && Build.Mode == "both") { DoAction("tab|chem"); return true; }
            if (keyData == Keys.D2 && Build.Mode == "both") { DoAction("tab|phys"); return true; }
            if (keyData == Keys.Space) { if (View == "phys") { DoAction("play"); return true; } }
            if (keyData == Keys.R) { DoAction("reset"); return true; }
            if (keyData == Keys.T && View == "phys") { Lap(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // 通用面板
        public static void Panel(Graphics g, RectangleF r)
        {
            using (GraphicsPath p = Gfx.Round(r, 16))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.CA(18, 255, 255, 255), Theme.CA(8, 255, 255, 255), LinearGradientMode.Vertical))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(26, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
        }

        public static void PanelHeader(Graphics g, RectangleF r, string title, string hint)
        {
            Gfx.Txt(g, title, Theme.F12B, Theme.C(205, 214, 230), r.X + 16, r.Y + 15);
            if (!string.IsNullOrEmpty(hint))
                Gfx.TxtR(g, hint, Theme.F9, Theme.Dim, r.Right - 16, r.Y + 16);
            using (Pen p = new Pen(Theme.CA(14, 255, 255, 255)))
                g.DrawLine(p, r.X + 1, r.Y + 42, r.Right - 1, r.Y + 42);
        }

        public static void GhostButton(Graphics g, RectangleF r, string text, bool hover, bool primary, Font f)
        {
            using (GraphicsPath p = Gfx.Round(r, 9))
            {
                if (primary)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.C(87, 227, 208), Theme.C(62, 198, 180), 45f))
                        g.FillPath(b, p);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(hover ? Theme.CA(26, 255, 255, 255) : Theme.CA(14, 255, 255, 255)))
                        g.FillPath(b, p);
                    using (Pen pen = new Pen(hover ? Theme.CA(60, 255, 255, 255) : Theme.CA(34, 255, 255, 255), 1f))
                        g.DrawPath(pen, p);
                }
            }
            Color tc = primary ? Theme.C(4, 18, 15) : Theme.C(215, 226, 239);
            Gfx.TxtC(g, text, f, tc, r.X + r.Width / 2f, r.Y + (r.Height - 15f) / 2f);
        }

        public void PrepareShot(string mode)
        {
            shotMode = true;
            timer.Stop();
            if (mode.StartsWith("bookload-"))
            {
                int k = 0;
                int.TryParse(mode.Substring(9), out k);
                if (!bookOpen) ToggleBook();
                if (k >= 0 && k < bookVis.Count) bookSel = k;
                LoadLesson();
                return;
            }
            if (mode == "book" || mode.StartsWith("book-"))
            {
                if (bookOpen) bookOpen = false;
                ToggleBook();
                if (mode.StartsWith("book-"))
                {
                    int k = 0;
                    int.TryParse(mode.Substring(5), out k);
                    if (k >= 0 && k < bookVis.Count) bookSel = k;
                }
                return;
            }
            if (mode == "ui" || mode.StartsWith("ui-"))
            {
                int k = 0;
                if (mode.Length > 3) int.TryParse(mode.Substring(3), out k);
                ApplySkin(k);
                uiOpen = true;
                return;
            }
            if (mode.StartsWith("skin-"))
            {
                string[] sp = mode.Split('-');
                int k = 0;
                if (sp.Length > 1) int.TryParse(sp[1], out k);
                ApplySkin(k);
                bool lightBench = sp.Length > 2 && sp[2] == "bench";
                mode = lightBench ? "bench-fill" : (Build.Mode == "phys" ? "phys-circuit" : "chem-demo");
            }
            if (mode == "bench" || mode == "bench-fill" || mode.StartsWith("bench-"))
            {
                BenchOn = true;
                LoadKits();
                bItems.Clear();
                bTipT = 0;
                if (mode == "bench-fill")
                {
                    BenchFill();
                    bTipT = 0;
                    if (bItems.Count > 14) bItems[14].On = true;
                    if (bItems.Count > 3) bItems[3].V = 12.4f;
                    if (bItems.Count > 2) bItems[2].V = 76f;
                    bThermo = 31.5f;
                    return;
                }
                if (mode == "bench") return;
                if (mode == "bench-glass") bTab = 0;
                else if (mode == "bench-heat") bTab = 1;
                else if (mode == "bench-meas") bTab = 2;
                else if (mode == "bench-power") bTab = 3;
                else bTab = 4;
                if (mode == "bench-kit" || mode == "bench-new")
                {
                    if (bKit.Count == 0)
                    {
                        bKit.Add(new CustomKit("大号烧杯", 0, 0));
                        bKit.Add(new CustomKit("我的装置", 1, 6));
                        bKit.Add(new CustomKit("样品盒", 2, 2));
                    }
                    if (mode == "bench-kit")
                    {
                        bItems.Add(new BenchItem("u:大号烧杯", 0.30f, 0.58f));
                        bItems.Add(new BenchItem("u:我的装置", 0.50f, 0.58f));
                        bItems.Add(new BenchItem("u:样品盒", 0.70f, 0.58f));
                        BenchTip("自建器材已摆上台面");
                        bTipT = 0;
                    }
                    else bkOpen = true;
                    return;
                }
                string[] pk = Kits[bTab];
                for (int i = 0; i < pk.Length; i++)
                {
                    BenchItem bi = new BenchItem(pk[i], 0.10f + (i % 7) * 0.135f, i < 7 ? 0.44f : 0.76f);
                    if (bi.Type == "thermo") bi.V = 24f;
                    bItems.Add(bi);
                }
                return;
            }
            if (mode == "edit-reagent" || mode == "edit-preset")
            {
                View = mode == "edit-reagent" ? "chem" : "phys";
                if (View == "phys") SetModule("projectile");
                edKind = mode == "edit-reagent" ? "reagent" : "preset";
                edOpen = true;
                if (edKind == "preset" && Store.Presets.Count == 0)
                {
                    Preset a = new Preset(); a.Name = "远射炮"; a.Module = "projectile";
                    a.Keys.Add("v0"); a.Vals.Add(46f); a.Keys.Add("ang"); a.Vals.Add(38f);
                    Store.Presets.Add(a);
                    Preset b = new Preset(); b.Name = "月球抛体"; b.Module = "projectile";
                    b.Keys.Add("v0"); b.Vals.Add(20f); b.Keys.Add("ang"); b.Vals.Add(60f);
                    Store.Presets.Add(b);
                }
                for (int i = 0; i < 60; i++) { if (View == "chem") Chem.Step(1f / 60f); else Phys.Step(1f / 60f); }
                return;
            }
            if (mode.StartsWith("phys"))
            {
                if (Build.Mode == "chem") { View = "chem"; return; }
                View = "phys";
                string[] sp = mode.Split('-');
                string m = sp.Length > 1 ? sp[1] : "pendulum";
                if (m == "tools") m = sp.Length > 2 ? sp[2] : "pendulum";
                SetModule(m);
                if (m == "circuit" && sp.Length > 2 && sp[2] == "par") Phys.Mode = "parallel";
                if (mode.StartsWith("phys-tools"))
                {
                    ToolRuler = true; ToolForce = true; ToolStop = true; stopRun = true;
                    stopT = 2.4f; lapT = 1.8f;
                    AddRecord(); stopT = 3.1f; AddRecord(); stopT = 4.6f; AddRecord();
                    ToolMsg("秒表计时中，可随时记录与导出");
                }
            }
            else View = Build.Mode == "phys" ? "phys" : "chem";

            if (mode == "chem-demo")
            {
                Chem.Add("cuso4"); Chem.Add("naoh");
            }
            else if (mode == "chem-gas")
            {
                Chem.Add("hcl"); Chem.Add("na2co3");
            }
            else if (mode == "chem-cao")
            {
                Chem.Add("cao"); Chem.Add("h2o");
            }
            else if (mode == "chem-none")
            {
                Chem.Add("h2o"); Chem.Add("nacl");
            }
            else if (mode == "chem-tools")
            {
                Chem.Add("cuso4"); Chem.Add("naoh");
                for (int i = 0; i < 50; i++) Chem.Step(1f / 60f);
                Chem.Filter();
                Chem.ToggleHeat();
                Chem.Weigh();
            }
            else if (mode == "chem-custom")
            {
                Reagent nr = new Reagent("u9", "高锰酸钾溶液", "KMnO₄", "#6B3FA0", false);
                ChemState.Reagents.Add(nr);
                Reaction rx = new Reaction();
                rx.A = nr.Id; rx.B = "h2o2";
                rx.Eq = "2KMnO₄ + 3H₂O₂ = 2MnO₂↓ + 2KOH + 3O₂↑";
                rx.Note = "自建实验：高锰酸钾紫红色褪去，剧烈冒泡并出现褐色沉淀";
                rx.Bub = 0.9f; rx.Gas = "O₂"; rx.Precip = 0.35f; rx.PrecipHex = "#4A3A34";
                rx.Rgb = new int[] { 132, 104, 166 };
                ChemState.Reactions.Add(rx);
                Chem.Add("h2o2"); Chem.Add(nr.Id);
            }
            int frames = 110;
            for (int i = 0; i < frames; i++)
            {
                if (View == "chem") Chem.Step(1f / 60f);
                else Phys.Step(1f / 60f);
            }
        }

        public void RefreshHits()
        {
            using (Bitmap bmp = new Bitmap(Math.Max(1, Wv), Math.Max(1, Hv)))
            using (Graphics g = Graphics.FromImage(bmp))
                DrawCore(g);
        }

        bool ClickAction(string act)
        {
            RefreshHits();
            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].Act == act)
                {
                    int x = (int)hits[i].R.X + (int)hits[i].R.Width / 2;
                    int y = (int)hits[i].R.Y + (int)hits[i].R.Height / 2;
                    OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
                    OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
                    return true;
                }
            }
            return false;
        }

        bool ClickSlider(string key, float t)
        {
            RefreshHits();
            foreach (SliderDef s in sliders)
            {
                if (s.Key == key)
                {
                    int x = (int)(s.Track.X + s.Track.Width * t);
                    int y = (int)(s.Track.Y + s.Track.Height / 2);
                    OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
                    OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
                    return true;
                }
            }
            return false;
        }

        public void RunSelfTest(string mode)
        {
            if (mode == "test-chem")
            {
                ClickAction("reagent|cao");
                ClickAction("reagent|h2o");
                for (int i = 0; i < 40; i++) Chem.Step(1f / 60f);
            }
            else if (mode == "test-wash")
            {
                ClickAction("reagent|zn");
                ClickAction("reagent|hcl");
                for (int i = 0; i < 30; i++) Chem.Step(1f / 60f);
                ClickAction("wash");
            }
            else if (mode == "test-phys")
            {
                ClickAction("tab|phys");
                ClickAction("module|circuit");
                ClickAction("mode|parallel");
                ClickSlider("U", 0.85f);
                ClickSlider("R1", 0.2f);
                for (int i = 0; i < 30; i++) Phys.Step(1f / 60f);
            }
            else if (mode == "test-custom")
            {
                OpenEditor("reagent");
                RefreshHits();
                edName.Text = "高锰酸钾";
                edFormula.Text = "KMnO₄";
                edColor = 6; edPColor = 4;
                for (int i = 0; i < ChemState.Reagents.Count; i++) if (ChemState.Reagents[i].Id == "h2o2") edTarget = i;
                edBub = true; edPrecip = true;
                SaveReagent();
                ClickAction("reagent|h2o2");
                ClickAction("reagent|u1");
                for (int i = 0; i < 70; i++) Chem.Step(1f / 60f);
            }
            else if (mode == "test-demo")
            {
                ClickAction("demo");
                for (int i = 0; i < 100; i++) Chem.Step(1f / 60f);
            }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            try { SetDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length >= 3 && args[0] == "--shot")
            {
                int tw = 1440, th = 900;
                if (args.Length >= 5)
                {
                    int.TryParse(args[3], out tw);
                    int.TryParse(args[4], out th);
                }
                using (LabForm f = new LabForm())
                {
                    bool isTest = args[1].StartsWith("test-");
                    f.PrepareShot(isTest ? "chem" : args[1]);
                    if (isTest) f.RunSelfTest(args[1]);
                    using (Bitmap bmp = new Bitmap(tw, th))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Theme.BgBottom);
                            f.RenderTo(g, tw, th);
                        }
                        bmp.Save(args[2], System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
                return;
            }

            if (args.Length >= 2 && args[0] == "--smoke")
            {
                try
                {
                    using (LabForm f = new LabForm())
                    {
                        IntPtr h = f.Handle;
                        f.PrepareShot("chem");
                        f.RefreshHits();
                        f.Size = new Size(1180, 760);
                        f.RefreshHits();
                        f.PrepareShot("phys-circuit");
                        f.RefreshHits();
                        for (int i = 0; i < 60; i++) { f.Chem.Step(1f / 60f); f.Phys.Step(1f / 60f); }
                        f.RefreshHits();
                        System.IO.File.WriteAllText(args[1], "ok handle=" + h.ToString() + " size=" + f.ClientSize.Width + "x" + f.ClientSize.Height);
                    }
                }
                catch (Exception ex)
                {
                    System.IO.File.WriteAllText(args[1], ex.ToString());
                }
                return;
            }
            Application.Run(new LabForm());
        }

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        static void SetDPIAware()
        {
            SetProcessDPIAware();
        }
    }
}
