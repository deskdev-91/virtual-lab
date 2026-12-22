using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab
{
    /* ================= 自定义实验存储 ================= */
    public class Preset
    {
        public string Name, Module;
        public List<string> Keys = new List<string>();
        public List<float> Vals = new List<float>();
    }

    public static class Store
    {
        public static string Dir
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data"); }
        }
        public static string ChemFile { get { return Path.Combine(Dir, "chem.txt"); } }
        public static string PhysFile { get { return Path.Combine(Dir, "phys.txt"); } }
        public static List<Preset> Presets = new List<Preset>();

        static void Ensure()
        {
            try { if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir); }
            catch { }
        }

        public static void LoadAll()
        {
            try
            {
                Ensure();
                if (File.Exists(ChemFile))
                {
                    string[] lines = File.ReadAllLines(ChemFile, Encoding.UTF8);
                    foreach (string ln in lines)
                    {
                        if (string.IsNullOrEmpty(ln)) continue;
                        string[] f = ln.Split('|');
                        if (f[0] == "R" && f.Length >= 6)
                        {
                            Reagent r = new Reagent(f[1], f[2], f[3], f[4], f[5] == "1");
                            if (ChemState.Get(r.Id) == null) ChemState.Reagents.Add(r);
                        }
                        else if (f[0] == "X" && f.Length >= 9)
                        {
                            Reaction rx = new Reaction();
                            rx.A = f[1]; rx.B = f[2];
                            rx.Rgb = new int[] { HexR(f[3]), HexG(f[3]), HexB(f[3]) };
                            rx.PrecipHex = f[4];
                            rx.Bub = f[5] == "1" ? 0.6f : 0f;
                            rx.Temp = f[6] == "1" ? 14f : 0f;
                            rx.Precip = f[7] == "1" ? 0.5f : 0f;
                            rx.Eq = f[8];
                            Reagent a = ChemState.Get(rx.A), b = ChemState.Get(rx.B);
                            rx.Note = "自建实验：" + (a != null ? a.Name : rx.A) + " + " + (b != null ? b.Name : rx.B)
                                + (rx.Precip > 0 ? "，生成沉淀" : "") + (rx.Bub > 0 ? "，产生气泡" : "")
                                + (rx.Temp > 0 ? "，明显放热" : "") + (rx.Precip <= 0 && rx.Bub <= 0 && rx.Temp <= 0 ? "，溶液变色" : "");
                            ChemState.Reactions.Add(rx);
                        }
                    }
                }
                if (File.Exists(PhysFile))
                {
                    string[] lines = File.ReadAllLines(PhysFile, Encoding.UTF8);
                    foreach (string ln in lines)
                    {
                        if (string.IsNullOrEmpty(ln)) continue;
                        string[] f = ln.Split('|');
                        if (f[0] != "P" || f.Length < 4) continue;
                        Preset p = new Preset();
                        p.Name = f[1]; p.Module = f[2];
                        string[] kv = f[3].Split(';');
                        foreach (string one in kv)
                        {
                            int eq = one.IndexOf('=');
                            if (eq <= 0) continue;
                            float v = 0;
                            if (!float.TryParse(one.Substring(eq + 1), out v)) continue;
                            p.Keys.Add(one.Substring(0, eq));
                            p.Vals.Add(v);
                        }
                        Presets.Add(p);
                    }
                }
            }
            catch { }
        }

        static int HexR(string h) { try { return ColorTranslator.FromHtml(h).R; } catch { return 128; } }
        static int HexG(string h) { try { return ColorTranslator.FromHtml(h).G; } catch { return 128; } }
        static int HexB(string h) { try { return ColorTranslator.FromHtml(h).B; } catch { return 128; } }

        public static void SaveChem()
        {
            try
            {
                Ensure();
                StringBuilder sb = new StringBuilder();
                foreach (Reagent r in ChemState.Reagents)
                {
                    if (!r.Id.StartsWith("u")) continue;
                    sb.AppendLine("R|" + r.Id + "|" + r.Name + "|" + r.Formula + "|" + ToHex(r.Col) + "|" + (r.Solid ? "1" : "0"));
                }
                foreach (Reaction rx in ChemState.Reactions)
                {
                    if (!rx.A.StartsWith("u") && !rx.B.StartsWith("u")) continue;
                    sb.AppendLine("X|" + rx.A + "|" + rx.B + "|" + RgbHex(rx.Rgb) + "|" + (rx.PrecipHex == null ? "#F2F5F6" : rx.PrecipHex)
                        + "|" + (rx.Bub > 0 ? "1" : "0") + "|" + (rx.Temp > 0 ? "1" : "0") + "|" + (rx.Precip > 0 ? "1" : "0") + "|" + rx.Eq);
                }
                File.WriteAllText(ChemFile, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        public static void SavePhys()
        {
            try
            {
                Ensure();
                StringBuilder sb = new StringBuilder();
                foreach (Preset p in Presets)
                {
                    sb.Append("P|" + p.Name + "|" + p.Module + "|");
                    for (int i = 0; i < p.Keys.Count; i++)
                    {
                        if (i > 0) sb.Append(";");
                        sb.Append(p.Keys[i] + "=" + p.Vals[i].ToString("0.###"));
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(PhysFile, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        static string ToHex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }
        static string RgbHex(int[] rgb)
        {
            if (rgb == null || rgb.Length < 3) return "#CEE0EA";
            return "#" + Clamp(rgb[0]).ToString("X2") + Clamp(rgb[1]).ToString("X2") + Clamp(rgb[2]).ToString("X2");
        }
        static int Clamp(int v) { return v < 0 ? 0 : (v > 255 ? 255 : v); }
    }

    /* ================= 编辑器界面 ================= */
    public partial class LabForm
    {
        public static Color[] Pal =
        {
            Color.FromArgb(43,130,214), Color.FromArgb(69,214,196), Color.FromArgb(96,178,124), Color.FromArgb(232,196,86),
            Color.FromArgb(242,150,59), Color.FromArgb(226,84,96), Color.FromArgb(139,124,246), Color.FromArgb(238,244,248)
        };

        bool edOpen;
        string edKind = "reagent";
        TextBox edName, edFormula;
        int edColor, edPColor = 7, edTarget = -1;
        bool edSolid, edPrecip, edBub, edHeat;
        string edTip = "";
        List<Hit> edHits = new List<Hit>();
        RectangleF edRect;

        void OpenEditor(string kind)
        {
            edKind = kind; edOpen = true; edTip = "";
            if (edName == null)
            {
                edName = new TextBox();
                edName.Font = new Font("Microsoft YaHei UI", 11f);
                edName.BackColor = Color.FromArgb(18, 26, 38);
                edName.ForeColor = Color.FromArgb(226, 238, 248);
                edName.BorderStyle = BorderStyle.FixedSingle;
                Controls.Add(edName);
                edFormula = new TextBox();
                edFormula.Font = new Font("Microsoft YaHei UI", 11f);
                edFormula.BackColor = Color.FromArgb(18, 26, 38);
                edFormula.ForeColor = Color.FromArgb(226, 238, 248);
                edFormula.BorderStyle = BorderStyle.FixedSingle;
                Controls.Add(edFormula);
            }
            edName.Visible = kind == "reagent" || kind == "preset";
            edFormula.Visible = kind == "reagent";
            if (edName.Visible) { edName.Clear(); edName.Focus(); }
            if (edFormula.Visible) edFormula.Clear();
            edColor = 0; edPColor = 7; edTarget = -1; edSolid = false; edPrecip = false; edBub = false; edHeat = false;
            Invalidate();
        }

        void CloseEditor()
        {
            edOpen = false;
            if (edName != null) { edName.Visible = false; edFormula.Visible = false; }
            Invalidate();
        }

        void EdButton(Graphics g, RectangleF r, string txt, bool accent, Color? tint)
        {
            bool hov = r.Contains(mouse);
            using (GraphicsPath p = Gfx.Round(r, 8))
            {
                Color fill = accent ? Color.FromArgb(hov ? 120 : 84, tint.HasValue ? tint.Value : Theme.Mint)
                                    : Color.FromArgb(hov ? 26 : 12, 255, 255, 255);
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                using (Pen pen = new Pen(accent ? Color.FromArgb(150, tint.HasValue ? tint.Value : Theme.Mint) : Color.FromArgb(24, 255, 255, 255), 1f))
                    g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, txt, Theme.F12, accent ? Color.FromArgb(240, 250, 252) : Theme.Dim, r.X + r.Width / 2f, r.Y + 9);
        }

        void DrawEditor(Graphics g)
        {
            edHits.Clear();
            float w = 640, h = edKind == "preset" ? (250f + Math.Max(1, Math.Min(8, Store.Presets.Count)) * 38f) : 424f;
            edRect = new RectangleF((Wv - w) / 2f, (Hv - h) / 2f, w, h);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.FillRectangle(b, 0, 0, Wv, Hv);
            using (GraphicsPath p = Gfx.Round(edRect, 16))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(edRect, Color.FromArgb(20, 28, 40), Color.FromArgb(12, 18, 28), 90f))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(46, 69, 214, 196), 1.2f)) g.DrawPath(pen, p);
            }
            float x = edRect.X + 28, y = edRect.Y + 20, cw = edRect.Width - 56;
            string title = edKind == "reagent" ? "自建实验试剂" : "我的实验";
            Gfx.Txt(g, title, Theme.M16, Theme.Text, x, y);
            Gfx.TxtR(g, "保存在程序目录 data\\ 下，下次打开仍在", Theme.F10, Theme.Dim, x + cw, y + 8);
            y += 40;

            if (edKind == "reagent")
            {
                Gfx.Txt(g, "名称", Theme.F11, Theme.Dim, x, y + 6);
                BoxHint(g, new RectangleF(x + 54, y, 250, 28), "例如：高锰酸钾溶液", edName != null && edName.Visible);
                PlaceBox(edName, new RectangleF(x + 54, y, 250, 28));
                Gfx.Txt(g, "化学式", Theme.F11, Theme.Dim, x + 330, y + 6);
                BoxHint(g, new RectangleF(x + 392, y, cw - 392, 28), "KMnO₄", edFormula != null && edFormula.Visible);
                PlaceBox(edFormula, new RectangleF(x + 392, y, cw - 392, 28));
                y += 44;

                Gfx.Txt(g, "颜色", Theme.F11, Theme.Dim, x, y + 4);
                for (int i = 0; i < Pal.Length; i++)
                {
                    RectangleF sw = new RectangleF(x + 54 + i * 32, y, 26, 26);
                    EdSwatch(g, sw, Pal[i], edColor == i, "ed|color|" + i);
                }
                y += 38;

                Gfx.Txt(g, "状态", Theme.F11, Theme.Dim, x, y + 4);
                EdButton(g, new RectangleF(x + 54, y, 64, 26), "液体", !edSolid, null);
                if (new RectangleF(x + 54, y, 64, 26).Contains(mouse)) edHits.Add(new Hit(new RectangleF(x + 54, y, 64, 26), "ed|solid|0"));
                EdButton(g, new RectangleF(x + 124, y, 64, 26), "固体", edSolid, null);
                if (new RectangleF(x + 124, y, 64, 26).Contains(mouse)) edHits.Add(new Hit(new RectangleF(x + 124, y, 64, 26), "ed|solid|1"));
                Gfx.Txt(g, "与它混合可反应的对象：", Theme.F11, Theme.Dim, x + 220, y + 4);
                EdButton(g, new RectangleF(x + 408, y, 148, 26), edTarget < 0 ? "不设定" : ChemState.Reagents[edTarget].Name, edTarget >= 0, Theme.Amber);
                edHits.Add(new Hit(new RectangleF(x + 408, y, 148, 26), "ed|target"));
                y += 38;

                Gfx.Txt(g, "反应现象", Theme.F11, Theme.Dim, x, y + 4);
                string[] fx = new string[] { "生成沉淀", "产生气泡", "明显放热" };
                bool[] on = new bool[] { edPrecip, edBub, edHeat };
                for (int i = 0; i < 3; i++)
                {
                    RectangleF r = new RectangleF(x + 78 + i * 100, y, 90, 26);
                    EdButton(g, r, fx[i], on[i], Theme.Amber);
                    edHits.Add(new Hit(r, "ed|fx|" + i));
                }
                y += 38;

                Gfx.Txt(g, "沉淀色", Theme.F11, Theme.Dim, x, y + 4);
                for (int i = 0; i < Pal.Length; i++)
                {
                    RectangleF sw = new RectangleF(x + 78 + i * 32, y, 26, 26);
                    EdSwatch(g, sw, Pal[i], edPColor == i, "ed|pcolor|" + i);
                }
                y += 40;

                using (SolidBrush b = new SolidBrush(Color.FromArgb(10, 255, 255, 255))) g.FillRectangle(b, x, y, cw, 40);
                string prev = "预览：";
                if (edName != null && edName.Text.Length > 0) prev += edName.Text; else prev += "未命名试剂";
                prev += edTarget < 0 ? "  ·  还没选反应对象，点右侧橙色按钮选择" : "  ·  与「" + ChemState.Reagents[edTarget].Name + "」混合 → 变色" + (edPrecip ? " + 沉淀" : "") + (edBub ? " + 气泡" : "") + (edHeat ? " + 放热" : "");
                Gfx.Txt(g, prev, Theme.F11, Color.FromArgb(170, 125, 240, 224), x + 12, y + 12);
                y += 52;

                RectangleF bs = new RectangleF(edRect.Right - 260, edRect.Bottom - 52, 110, 32);
                RectangleF bc = new RectangleF(edRect.Right - 140, edRect.Bottom - 52, 100, 32);
                EdButton(g, bs, "保存", true, null);
                EdButton(g, bc, "取消", false, null);
                edHits.Add(new Hit(bs, "ed|save"));
                edHits.Add(new Hit(bc, "ed|cancel"));
                if (edTip.Length > 0) Gfx.Txt(g, edTip, Theme.F11, Theme.Pink, x, edRect.Bottom - 48);
            }
            else
            {
                Gfx.Txt(g, "名称", Theme.F11, Theme.Dim, x, y + 6);
                BoxHint(g, new RectangleF(x + 54, y, 280, 28), "例如：我的远射炮", edName != null && edName.Visible);
                PlaceBox(edName, new RectangleF(x + 54, y, 280, 28));
                RectangleF bs = new RectangleF(x + 350, y, 150, 28);
                EdButton(g, bs, "保存当前参数", false, Theme.Mint);
                edHits.Add(new Hit(bs, "ed|presave"));
                y += 46;

                Gfx.Txt(g, "已保存的实验（点击载入）", Theme.F11, Theme.Dim, x, y);
                y += 24;
                if (Store.Presets.Count == 0)
                    Gfx.Txt(g, "还没有保存的实验。调好滑块后在上面命名并点「保存当前参数」。", Theme.F11, Color.FromArgb(120, 150, 170, 195), x, y + 8);
                for (int i = 0; i < Store.Presets.Count && i < 8; i++)
                {
                    Preset p = Store.Presets[i];
                    RectangleF row = new RectangleF(x, y, cw, 34);
                    bool hov = row.Contains(mouse);
                    using (GraphicsPath rp = Gfx.Round(row, 8))
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 24 : 10, 255, 255, 255))) g.FillPath(b, rp);
                    }
                    Gfx.Txt(g, p.Name, Theme.F12, Theme.Text, row.X + 14, row.Y + 9);
                    Gfx.Txt(g, PhysName(p.Module), Theme.F10, Theme.Dim, row.X + 220, row.Y + 11);
                    Gfx.Txt(g, p.Keys.Count + " 个参数", Theme.F10, Theme.Dim, row.X + 330, row.Y + 11);
                    RectangleF del = new RectangleF(row.Right - 66, row.Y + 6, 54, 22);
                    EdButton(g, del, "删除", false, null);
                    edHits.Add(new Hit(row, "ed|load|" + i));
                    edHits.Add(new Hit(del, "ed|del|" + i));
                    y += 38;
                }
                RectangleF bc = new RectangleF(edRect.Right - 140, edRect.Bottom - 52, 100, 32);
                EdButton(g, bc, "关闭", false, null);
                edHits.Add(new Hit(bc, "ed|cancel"));
                if (edTip.Length > 0) Gfx.Txt(g, edTip, Theme.F11, Theme.Mint, x, edRect.Bottom - 48);
            }
        }

        static string PhysName(string m)
        {
            if (m == "pendulum") return "单摆";
            if (m == "projectile") return "抛体运动";
            if (m == "spring") return "弹簧振子";
            if (m == "circuit") return "电路实验";
            if (m == "lens") return "凸透镜成像";
            if (m == "wave") return "机械波";
            if (m == "lorentz") return "洛伦兹力";
            if (m == "collision") return "碰撞实验";
            return m;
        }

        void EdSwatch(Graphics g, RectangleF r, Color c, bool sel, string act)
        {
            using (GraphicsPath p = Gfx.Round(r, 6))
            {
                using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
                using (Pen pen = new Pen(sel ? Color.White : Color.FromArgb(60, 255, 255, 255), sel ? 2f : 1f)) g.DrawPath(pen, p);
            }

            edHits.Add(new Hit(r, act));
        }

        void BoxHint(Graphics g, RectangleF r, string hint, bool real)
        {
            if (real) return;
            using (GraphicsPath p = Gfx.Round(r, 7))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(16, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(34, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.Txt(g, hint, Theme.F11, Color.FromArgb(110, 150, 168, 190), r.X + 9, r.Y + 6);
        }

        void PlaceBox(TextBox tb, RectangleF r)
        {
            if (tb == null || !tb.Visible) return;
            tb.Bounds = new Rectangle((int)r.X, (int)r.Y + 3, (int)r.Width, 26);
            tb.BringToFront();
        }

        void HandleEditorClick(Point p)
        {
            for (int i = edHits.Count - 1; i >= 0; i--)
            {
                if (!edHits[i].R.Contains(p)) continue;
                string[] f = edHits[i].Act.Split('|');
                if (f[1] == "cancel") { CloseEditor(); return; }
                if (f[1] == "color") { edColor = int.Parse(f[2]); Invalidate(); return; }
                if (f[1] == "pcolor") { edPColor = int.Parse(f[2]); Invalidate(); return; }
                if (f[1] == "solid") { edSolid = f[2] == "1"; Invalidate(); return; }
                if (f[1] == "target")
                {
                    edTarget++;
                    if (edTarget >= ChemState.Reagents.Count) edTarget = -1;
                    Invalidate(); return;
                }
                if (f[1] == "fx")
                {
                    if (f[2] == "0") edPrecip = !edPrecip;
                    if (f[2] == "1") edBub = !edBub;
                    if (f[2] == "2") edHeat = !edHeat;
                    Invalidate(); return;
                }
                if (f[1] == "save") { SaveReagent(); return; }
                if (f[1] == "presave") { SavePreset(); return; }
                if (f[1] == "load") { LoadPreset(int.Parse(f[2])); return; }
                if (f[1] == "del") { Store.Presets.RemoveAt(int.Parse(f[2])); Store.SavePhys(); Invalidate(); return; }
            }
        }

        void SaveReagent()
        {
            string nm = edName.Text.Trim();
            if (nm.Length == 0) { edTip = "请先填写试剂名称"; Invalidate(); return; }
            if (edTarget < 0) { edTip = "请选择与它混合能反应的试剂（点橙色按钮切换）"; Invalidate(); return; }
            int n = 1;
            foreach (Reagent r0 in ChemState.Reagents) if (r0.Id == "u" + n) n++;
            if (n > 6) { edTip = "自建试剂最多 6 种"; Invalidate(); return; }
            string fml = edFormula.Text.Trim();
            if (fml.Length == 0) fml = nm;
            Color c = Pal[edColor];
            Reagent nr = new Reagent("u" + n, nm, fml, "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"), edSolid);
            ChemState.Reagents.Add(nr);

            Reagent t = ChemState.Reagents[edTarget];
            Reaction rx = new Reaction();
            rx.A = nr.Id; rx.B = t.Id;
            rx.Eq = fml + " + " + t.Formula + " = 自建产物";
            Color pc = Pal[edPColor];
            rx.Rgb = new int[] { edColor >= 0 ? Pal[edColor].R : 200, Pal[edColor].G, Pal[edColor].B };
            rx.PrecipHex = "#" + pc.R.ToString("X2") + pc.G.ToString("X2") + pc.B.ToString("X2");
            rx.Precip = edPrecip ? 0.5f : 0f;
            rx.Bub = edBub ? 0.6f : 0f;
            rx.Gas = edBub ? "气泡" : null;
            rx.Temp = edHeat ? 14f : 0f;
            rx.Note = "自建实验：" + nm + " 与 " + t.Name + " 混合" + (edPrecip ? "，生成沉淀" : "") + (edBub ? "，剧烈冒泡" : "") + (edHeat ? "，明显放热" : "");
            ChemState.Reactions.Add(rx);
            Store.SaveChem();
            CloseEditor();
        }

        void SavePreset()
        {
            string nm = edName.Text.Trim();
            if (nm.Length == 0) { edTip = "请先给实验起个名字"; Invalidate(); return; }
            SliderDef[] arr = sliders.ToArray();
            if (arr.Length == 0) { edTip = "当前没有可保存的参数"; Invalidate(); return; }
            Preset p = new Preset();
            p.Name = nm; p.Module = Phys.Module;
            foreach (SliderDef s in arr) { p.Keys.Add(s.Key); p.Vals.Add(s.Val); }
            for (int i = Store.Presets.Count - 1; i >= 0; i--)
                if (Store.Presets[i].Name == nm) Store.Presets.RemoveAt(i);
            Store.Presets.Add(p);
            Store.SavePhys();
            edTip = "已保存「" + nm + "」，可在列表里点它载入";
            edName.Clear();
            Invalidate();
        }

        void LoadPreset(int idx)
        {
            if (idx < 0 || idx >= Store.Presets.Count) return;
            Preset p = Store.Presets[idx];
            SetModule(p.Module);
            for (int i = 0; i < p.Keys.Count; i++) Phys.SetParam(p.Keys[i], p.Vals[i]);
            edTip = "已载入「" + p.Name + "」";
            Invalidate();
        }
    }
}
