using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Lab
{
    // 一套界面皮肤的参数：明暗翻转 / 色相偏移 / 饱和度 / 亮度 / 对比 / 染色
    class SkinDef
    {
        public string Name = "";
        public string Tag = "";
        public string Desc = "";
        public bool Invert = false;       // 明暗整体翻转（用来生成浅色肤）
        public double Hue = 0;            // 色相偏移（度）
        public double Sat = 1;            // 饱和度倍数
        public double Lum = 1;            // 亮度倍数
        public double Con = 1;            // 对比度倍数
        public int TintR = -1;            // 叠加色（-1 表示不叠加）
        public int TintG = 0;
        public int TintB = 0;
        public double TintA = 0;
    }

    static class Skins
    {
        public static List<SkinDef> All = new List<SkinDef>();
        public static int Cur = 0;
        public static string FilePath { get { return Path.Combine(Store.Dir, "ui.txt"); } }

        static Skins() { Build(); }

        static void Build()
        {
            All.Add(new SkinDef { Name = "暗玻璃 · 默认", Tag = "暗", Desc = "自带的深色玻璃拟态：冷色光晕加青绿强调，器材色最还原，久看不刺眼。" });
            All.Add(new SkinDef { Name = "深海蓝调", Tag = "暗", Desc = "更深的蓝黑底，色相偏冷偏蓝，像夜里闭灯做实验。", Hue = 26, Sat = 1.08, Lum = 0.96, Con = 1.03 });
            All.Add(new SkinDef { Name = "极光紫", Tag = "暗", Desc = "整体罩一层紫罗兰，光晕更梦幻，投影演示时更抓眼。", Sat = 0.98, Lum = 1.0, Con = 1.0, TintR = 152, TintG = 112, TintB = 255, TintA = 0.17 });
            All.Add(new SkinDef { Name = "赛博青", Tag = "暗", Desc = "青绿高饱和加高对比，像仪器荧光屏，数字和读数特别跳。", Hue = -16, Sat = 1.24, Lum = 1.02, Con = 1.07 });
            All.Add(new SkinDef { Name = "Fluent 浅灰", Tag = "浅", Desc = "Win11 风浅灰界面：底与字明暗翻转，彩色器材色保留。", Invert = true, Sat = 0.86, Lum = 1.0, Con = 1.03, TintR = 246, TintG = 249, TintB = 253, TintA = 0.10 });
            All.Add(new SkinDef { Name = "Ant 纯白", Tag = "浅", Desc = "Ant Design 风纯白：白底深字、边框更硬，最清爽。", Invert = true, Sat = 1.0, Lum = 1.03, Con = 1.16, TintR = 255, TintG = 255, TintB = 255, TintA = 0.16 });
            All.Add(new SkinDef { Name = "羊皮纸暖白", Tag = "浅", Desc = "米黄暖白底加降饱和，像纸质实验记录本。", Invert = true, Sat = 0.88, Lum = 1.0, Con = 1.02, TintR = 250, TintG = 240, TintB = 222, TintA = 0.22 });
        }

        public static int Count { get { return All.Count; } }

        public static void Apply(int idx)
        {
            if (idx < 0 || idx >= All.Count) idx = 0;
            Cur = idx;
            SkinMap.Clear();
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    int v = 0;
                    if (int.TryParse(File.ReadAllText(FilePath).Trim(), out v)) Apply(v);
                }
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                if (!Directory.Exists(Store.Dir)) Directory.CreateDirectory(Store.Dir);
                File.WriteAllText(FilePath, Cur.ToString());
            }
            catch { }
        }
    }

    static class SkinMap
    {
        static Dictionary<int, Color> cache = new Dictionary<int, Color>();

        public static void Clear() { cache.Clear(); }

        public static Color Map(int skin, Color c)
        {
            if (c.A < 3) return c;
            int key = (skin << 24) | (c.ToArgb() & 0xFFFFFF);
            Color r;
            if (cache.TryGetValue(key, out r)) return r;
            r = Make(skin, c);
            cache[key] = r;
            return r;
        }

        static Color Make(int skin, Color c)
        {
            if (skin < 0 || skin >= Skins.All.Count) return c;
            SkinDef s = Skins.All[skin];
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double h, sat, l;
            RgbToHsl(r, g, b, out h, out sat, out l);
            double chroma = Max3(r, g, b) - Min3(r, g, b);

            if (s.Invert)
            {
                int a2 = c.A;
                if (chroma < 0.22)
                {
                    // 近中性色（底色、文字、边框、玻璃反光）：明暗翻转
                    l = 1 - l;
                    sat = sat * 0.30;
                    if (a2 > 100 && a2 < 252) a2 = (int)Math.Min(255, a2 * 1.18);   // 浅色底上弱化字要提一点不透明度
                }
                else
                {
                    // 彩色（强调色、试剂液体、器材塑料）：保留色相，压住亮度保证白底上读得清
                    if (l > 0.46) l = 0.46;
                    sat = sat * s.Sat;
                }
                l = 0.5 + (l - 0.5) * s.Con;
                l = l * s.Lum;
                c = Color.FromArgb(a2, c.R, c.G, c.B);
            }
            else
            {
                h = (h + s.Hue + 360) % 360;
                sat = sat * s.Sat;
                l = 0.5 + (l * s.Lum - 0.5) * s.Con;
            }

            HslToRgb(h, Clamp01(sat), Clamp01(l), out r, out g, out b);

            if (s.TintA > 0 && s.TintR >= 0)
            {
                r = r + (s.TintR / 255.0 - r) * s.TintA;
                g = g + (s.TintG / 255.0 - g) * s.TintA;
                b = b + (s.TintB / 255.0 - b) * s.TintA;
            }

            return Color.FromArgb(c.A,
                (int)Math.Round(Clamp01(r) * 255),
                (int)Math.Round(Clamp01(g) * 255),
                (int)Math.Round(Clamp01(b) * 255));
        }

        static double Max3(double a, double b, double c) { double m = a > b ? a : b; return m > c ? m : c; }
        static double Min3(double a, double b, double c) { double m = a < b ? a : b; return m < c ? m : c; }
        static double Clamp01(double v) { if (v < 0) return 0; if (v > 1) return 1; return v; }

        static void RgbToHsl(double r, double g, double b, out double h, out double s, out double l)
        {
            double max = Max3(r, g, b), min = Min3(r, g, b);
            l = (max + min) / 2.0;
            if (Math.Abs(max - min) < 0.000001) { h = 0; s = 0; return; }
            double d = max - min;
            s = l > 0.5 ? d / (2.0 - max - min) : d / (max + min);
            if (max == r) h = (g - b) / d + (g < b ? 6.0 : 0.0);
            else if (max == g) h = (b - r) / d + 2.0;
            else h = (r - g) / d + 4.0;
            h = h * 60.0;
        }

        static void HslToRgb(double h, double s, double l, out double r, out double g, out double b)
        {
            if (s <= 0.000001) { r = l; g = l; b = l; return; }
            double q = l < 0.5 ? l * (1.0 + s) : l + s - l * s;
            double p = 2.0 * l - q;
            r = Hue2Rgb(p, q, h / 360.0 + 1.0 / 3.0);
            g = Hue2Rgb(p, q, h / 360.0);
            b = Hue2Rgb(p, q, h / 360.0 - 1.0 / 3.0);
        }

        static double Hue2Rgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6.0) return p + (q - p) * 6.0 * t;
            if (t < 1.0 / 2.0) return q;
            if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6.0;
            return p;
        }

        // 供皮肤预览用：把给定颜色按第 k 套皮肤映射
        public static Color M(int skin, int r, int g, int b) { return Map(skin, Color.FromArgb(r, g, b)); }
        public static Color MA(int skin, int a, int r, int g, int b) { return Color.FromArgb(a, Map(skin, Color.FromArgb(r, g, b))); }
    }
}
