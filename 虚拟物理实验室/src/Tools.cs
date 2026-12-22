using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab
{
    /* ===== 物理“全套仪器”：刻度尺 / 秒表 / 测力计 / 数据记录 / 导出 ===== */
    public partial class LabForm
    {
        public bool ToolRuler;
        public bool ToolForce;
        public bool ToolStop;
        bool stopRun;
        float stopT, lapT;
        List<string> recs = new List<string>();
        string toolTip = "";
        float tipT;

        void PhysToolsStep(float dt)
        {
            if (stopRun) stopT += dt;
            if (tipT > 0) tipT -= dt;
        }

        void ToolMsg(string s) { toolTip = s; tipT = 3.4f; }

        public void ToolAction(string act)
        {
            if (act == "ruler") { ToolRuler = !ToolRuler; ToolMsg(ToolRuler ? "刻度尺已打开：按屏幕实际尺寸标注" : "刻度尺已收起"); }
            else if (act == "stop") { stopRun = !stopRun; ToolMsg(stopRun ? "秒表开始计时，按 T 计次" : "秒表暂停于 " + stopT.ToString("0.00") + " s"); }
            else if (act == "stopreset") { stopT = 0; lapT = 0; stopRun = false; ToolMsg("秒表已归零"); }
            else if (act == "force") { ToolForce = !ToolForce; ToolMsg(ToolForce ? "测力计已就位，实时读数如下" : "测力计已收起"); }
            else if (act == "rec") { AddRecord(); }
            else if (act == "csv") { ExportCsv(); }
            Invalidate();
        }

        public void Lap()
        {
            if (!stopRun && stopT <= 0) return;
            float d = stopT - lapT;
            lapT = stopT;
            ToolMsg("计次 t = " + stopT.ToString("0.00") + " s，本段 Δ = " + d.ToString("0.00") + " s");
        }

        string ForceValue()
        {
            string m = Phys.Module;
            if (m == "pendulum")
            {
                double T = (Phys.G * Math.Cos(Phys.Theta) + Phys.L * Phys.Omega * Phys.Omega) * Phys.M;
                return T.ToString("0.00") + " N";
            }
            if (m == "spring")
            {
                double w = Math.Sqrt(Phys.K / Math.Max(0.01f, Phys.M));
                double f = Phys.K * Math.Abs(Phys.A * Math.Cos(w * Phys.T));
                return f.ToString("0.00") + " N";
            }
            if (m == "lorentz") return Phys.LorForceN().ToString("0.00e+0") + " N";
            if (m == "collision") return (Phys.Cm1 * Phys.Cv1n + Phys.Cm2 * Phys.Cv2n).ToString("0.00") + " kg·m/s";
            if (m == "projectile") return (Phys.M * Phys.G).ToString("0.00") + " N";
            if (m == "circuit") return Phys.LampPower().ToString("0.00") + " W";
            return "该模块无受力读数";
        }

        void AddRecord()
        {
            string m = Phys.Module, key;
            if (m == "pendulum") key = "θ=" + (Phys.Theta * 180 / Math.PI).ToString("0.0") + "°";
            else if (m == "projectile") key = "x=" + (Phys.V0 * Math.Cos(Phys.Ang * Math.PI / 180) * Phys.ProjT).ToString("0.00") + " m";
            else if (m == "spring") key = "T=" + Phys.T.ToString("0.000") + " s";
            else if (m == "lens") key = "v=" + Phys.LensV().ToString("0.0") + " cm";
            else if (m == "wave") key = "v=" + (Phys.WaveLam / 100f * Phys.WaveF).ToString("0.00") + " m/s";
            else if (m == "lorentz") key = "r=" + Phys.LorRadiusMm().ToString("0.0") + " mm";
            else if (m == "collision") key = "p=" + (Phys.Cm1 * Phys.Cv1n + Phys.Cm2 * Phys.Cv2n).ToString("0.00");
            else key = "U=" + Phys.Volt.ToString("0.0") + " V";
            recs.Add("t=" + stopT.ToString("0.00") + " s  " + key);
            if (recs.Count > 60) recs.RemoveAt(0);
            ToolMsg("已记录第 " + recs.Count + " 条：" + key);
        }

        void ExportCsv()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("序号,模块,时间(s),读数");
                for (int i = 0; i < recs.Count; i++)
                    sb.AppendLine((i + 1) + "," + PhysName(Phys.Module) + "," + stopT.ToString("0.00") + ",\"" + recs[i].Replace("\"", "") + "\"");
                File.WriteAllText(Path.Combine(dir, "phys-data.csv"), sb.ToString(), Encoding.UTF8);
                ToolMsg("已导出 " + recs.Count + " 条数据 → data\\phys-data.csv");
            }
            catch { ToolMsg("导出失败，请检查目录写入权限"); }
        }

        float Chip(Graphics g, float x, float y, string s, Color c)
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

        void DrawPhysTools(Graphics g, RectangleF cv)
        {
            // 刻度尺：画布下方按屏幕实际尺寸（96 DPI，1 cm = 37.8 px）标注
            if (ToolRuler)
            {
                float x0 = cv.X + 26, x1 = cv.Right - 26, y = cv.Bottom + 6;
                using (Pen pen = new Pen(Color.FromArgb(140, 125, 240, 224), 1f))
                {
                    g.DrawLine(pen, x0, y, x1, y);
                    int n = (int)((x1 - x0) / 37.8f);
                    for (int i = 0; i <= n; i++)
                    {
                        float px = x0 + i * 37.8f;
                        bool big = i % 5 == 0;
                        g.DrawLine(pen, px, y, px, y - (big ? 9 : 5));
                        if (big) Gfx.TxtC(g, i + "cm", Theme.F9, Color.FromArgb(140, 170, 220, 232), px, y + 1);
                    }
                }
            }

            float cy = cv.Bottom + 24, cx = cv.X + 26;
            if (ToolStop || stopRun) cx = Chip(g, cx, cy, "秒表 " + stopT.ToString("0.00") + " s", Theme.Mint);
            if (ToolForce) cx = Chip(g, cx, cy, "测力计 " + ForceValue(), Theme.Amber);
            if (recs.Count > 0) cx = Chip(g, cx, cy, "已记录 " + recs.Count + " 条", Color.FromArgb(160, 200, 220, 236));

            if (tipT > 0 && toolTip.Length > 0)
            {
                float a = Math.Min(1f, tipT);
                Gfx.TxtR(g, toolTip, Theme.F9, Color.FromArgb((int)(230 * a), 242, 200, 120), cv.Right - 26, cy + 6);
            }

            // 最近几条记录（画布左下，不遮主体）
            if (recs.Count > 0)
            {
                int n = Math.Min(4, recs.Count);
                float h = 16 + n * 16;
                RectangleF r = new RectangleF(cv.X + 18, cv.Bottom - 34 - h, 300, h);
                using (GraphicsPath p = Gfx.Round(r, 10))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(110, 12, 18, 28))) g.FillPath(b, p);
                }
                Gfx.Txt(g, "数据记录 " + recs.Count + " 条", Theme.F9, Color.FromArgb(160, 160, 210, 235), r.X + 10, r.Y + 5);
                for (int i = 0; i < n; i++)
                    Gfx.Txt(g, recs[recs.Count - n + i], Theme.F9, Color.FromArgb(175, 200, 220, 236), r.X + 10, r.Y + 22 + i * 16);
            }
        }
    }
}
