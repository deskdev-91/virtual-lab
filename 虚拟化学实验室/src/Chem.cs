using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab
{
    public class Reagent
    {
        public string Id, Name, Formula;
        public Color Col;
        public bool Solid;
        public Reagent(string id, string name, string formula, string hex, bool solid)
        {
            Id = id; Name = name; Formula = formula; Solid = solid;
            Col = ColorTranslator.FromHtml(hex);
        }
    }

    public class Reaction
    {
        public string A, B, Eq, Note;
        public float Temp, Bub, Precip, Steam;
        public string Gas, Dissolve, Deposit, PrecipHex;
        public int[] Rgb;
        public bool None;
    }

    public class LogEntry
    {
        public string Time, Text;
        public bool Warn;
        public LogEntry(string t, string s, bool w) { Time = t; Text = s; Warn = w; }
    }

    public class BubbleP { public float X, Y, R, Vy, Wob, Life = 1; }
    public class SteamP { public float X, Y, R, Vy, Life = 1, Drift; }
    public class SolidP
    {
        public string Id; public float X, Y, Vx, Vy, R; public Color C; public bool Dissolve;
    }
    public class Pending { public float At; public string Id; public Pending(float a, string id) { At = a; Id = id; } }

    public class ChemState
    {
        public const float BLeft = 182, BRight = 378, BTop = 172, BBottom = 452;

        public static List<Reagent> Reagents = new List<Reagent> {
            new Reagent("h2o","蒸馏水","H₂O","#C3DCEA",false),
            new Reagent("hcl","稀盐酸","HCl","#D3E6EE",false),
            new Reagent("naoh","氢氧化钠溶液","NaOH","#D6E7EF",false),
            new Reagent("cuso4","硫酸铜溶液","CuSO₄","#2B82D6",false),
            new Reagent("nacl","氯化钠溶液","NaCl","#D2E1E9",false),
            new Reagent("agno3","硝酸银溶液","AgNO₃","#DAE6EC",false),
            new Reagent("na2co3","碳酸钠溶液","Na₂CO₃","#D5E3EA",false),
            new Reagent("caoh2","澄清石灰水","Ca(OH)₂","#DFEAEC",false),
            new Reagent("h2o2","过氧化氢溶液","H₂O₂","#D1E7F0",false),
            new Reagent("litmus","紫色石蕊试液","石蕊","#8A5FB0",false),
            new Reagent("phenol","无色酚酞试液","酚酞","#DDD6EA",false),
            new Reagent("fe","铁粉","Fe","#7D828A",true),
            new Reagent("zn","锌粒","Zn","#A9AEB6",true),
            new Reagent("mno2","二氧化锰","MnO₂","#33383F",true),
            new Reagent("cao","生石灰","CaO","#E9E6DE",true),
            new Reagent("h2so4","稀硫酸","H₂SO₄","#D8E7EE",false),
            new Reagent("bacl2","氯化钡溶液","BaCl₂","#D9E4EA",false),
            new Reagent("caco3","大理石","CaCO₃","#E6E2D8",true)
        };

        public static List<Reaction> Reactions = new List<Reaction> {
            new Reaction{ A="hcl",B="naoh", Eq="HCl + NaOH = NaCl + H₂O", Note="酸碱中和反应：溶液仍为无色，温度明显升高", Temp=16 },
            new Reaction{ A="hcl",B="na2co3", Eq="Na₂CO₃ + 2HCl = 2NaCl + H₂O + CO₂↑", Note="产生大量气泡，生成能使澄清石灰水变浑浊的二氧化碳", Bub=.85f, Gas="CO₂" },
            new Reaction{ A="hcl",B="zn", Eq="Zn + 2HCl = ZnCl₂ + H₂↑", Note="锌粒表面产生气泡，锌粒逐渐溶解", Bub=.6f, Gas="H₂", Dissolve="zn" },
            new Reaction{ A="hcl",B="fe", Eq="Fe + 2HCl = FeCl₂ + H₂↑", Note="铁粉溶解并产生气泡，溶液由无色变为浅绿色", Bub=.5f, Gas="H₂", Dissolve="fe", Rgb=new int[]{96,158,124} },
            new Reaction{ A="agno3",B="hcl", Eq="AgNO₃ + HCl = AgCl↓ + HNO₃", Note="立即出现白色沉淀，沉淀不溶于稀硝酸", Precip=.55f, PrecipHex="#F4F7F9" },
            new Reaction{ A="hcl",B="caoh2", Eq="2HCl + Ca(OH)₂ = CaCl₂ + 2H₂O", Note="酸碱中和，无明显现象，温度升高", Temp=11 },
            new Reaction{ A="cao",B="hcl", Eq="CaO + 2HCl = CaCl₂ + H₂O", Note="白色固体溶解，溶液温度升高，无明显气泡", Temp=14, Dissolve="cao", Rgb=new int[]{220,232,236} },
            new Reaction{ A="cuso4",B="naoh", Eq="CuSO₄ + 2NaOH = Cu(OH)₂↓ + Na₂SO₄", Note="产生蓝色絮状沉淀，溶液蓝色变浅", Precip=.6f, PrecipHex="#3F92DB", Rgb=new int[]{110,158,206} },
            new Reaction{ A="agno3",B="naoh", Eq="2AgNO₃ + 2NaOH = Ag₂O↓ + 2NaNO₃ + H₂O", Note="生成棕黑色沉淀，溶液变浑浊", Precip=.5f, PrecipHex="#6B4A34" },
            new Reaction{ A="cuso4",B="fe", Eq="Fe + CuSO₄ = FeSO₄ + Cu", Note="铁粉表面析出红色铜，蓝色溶液逐渐变为浅绿色", Rgb=new int[]{104,164,132}, Deposit="#B4553A", Dissolve="fe" },
            new Reaction{ A="cuso4",B="zn", Eq="Zn + CuSO₄ = ZnSO₄ + Cu", Note="锌粒表面覆盖一层红色物质，溶液蓝色变浅", Rgb=new int[]{122,172,196}, Deposit="#B4553A", Dissolve="zn" },
            new Reaction{ A="caoh2",B="cuso4", Eq="CuSO₄ + Ca(OH)₂ = Cu(OH)₂↓ + CaSO₄", Note="产生蓝色沉淀", Precip=.55f, PrecipHex="#3F92DB", Rgb=new int[]{112,160,206} },
            new Reaction{ A="cuso4",B="na2co3", Eq="2CuSO₄ + 2Na₂CO₃ + H₂O = Cu₂(OH)₂CO₃↓ + 2Na₂SO₄ + CO₂↑", Note="产生蓝绿色沉淀，伴有少量气泡", Precip=.5f, PrecipHex="#3F8F7E", Bub=.2f, Gas="CO₂", Rgb=new int[]{100,150,170} },
            new Reaction{ A="agno3",B="nacl", Eq="AgNO₃ + NaCl = AgCl↓ + NaNO₃", Note="立即出现白色沉淀，是检验氯离子的特征反应", Precip=.55f, PrecipHex="#F4F7F9" },
            new Reaction{ A="agno3",B="na2co3", Eq="2AgNO₃ + Na₂CO₃ = Ag₂CO₃↓ + 2NaNO₃", Note="生成淡黄色沉淀", Precip=.5f, PrecipHex="#E8DFAE" },
            new Reaction{ A="caoh2",B="na2co3", Eq="Ca(OH)₂ + Na₂CO₃ = CaCO₃↓ + 2NaOH", Note="出现白色沉淀，溶液由澄清变浑浊", Precip=.5f, PrecipHex="#F2F5F6", Rgb=new int[]{228,236,238} },
            new Reaction{ A="h2o2",B="mno2", Eq="2H₂O₂ --MnO₂--> 2H₂O + O₂↑", Note="剧烈冒泡，二氧化锰作催化剂且质量不变；带火星木条可复燃", Bub=1f, Gas="O₂", Rgb=new int[]{214,232,240} },
            new Reaction{ A="cao",B="h2o", Eq="CaO + H₂O = Ca(OH)₂", Note="放出大量热，水剧烈沸腾并产生白雾，溶液变浑浊（石灰乳）", Temp=52, Steam=.9f, Dissolve="cao", Rgb=new int[]{228,232,230} },
            new Reaction{ A="caoh2",B="h2o2", Eq="—", Note="两者混合未见明显现象", None=true },
            // ---- V1.6 新增 10 组：教材里的经典实验 ----
            new Reaction{ A="h2so4",B="zn", Eq="Zn + H₂SO₄ = ZnSO₄ + H₂↑", Note="锌粒表面均匀冒气泡，锌粒逐渐溶解，是实验室制氢的常用方法", Bub=.62f, Gas="H₂", Dissolve="zn" },
            new Reaction{ A="h2so4",B="fe", Eq="Fe + H₂SO₄ = FeSO₄ + H₂↑", Note="铁粉溶解并放出气泡，溶液变为浅绿色（Fe²⁺）", Bub=.5f, Gas="H₂", Dissolve="fe", Rgb=new int[]{96,158,124} },
            new Reaction{ A="h2so4",B="bacl2", Eq="H₂SO₄ + BaCl₂ = BaSO₄↓ + 2HCl", Note="立即生成不溶于稀硝酸的白色沉淀，是检验 SO₄²⁻ 的特征反应", Precip=.6f, PrecipHex="#F4F7F9" },
            new Reaction{ A="bacl2",B="na2co3", Eq="BaCl₂ + Na₂CO₃ = BaCO₃↓ + 2NaCl", Note="出现白色沉淀，但沉淀能溶于稀盐酸（与硫酸钡的区别）", Precip=.5f, PrecipHex="#EFF2F0" },
            new Reaction{ A="caco3",B="hcl", Eq="CaCO₃ + 2HCl = CaCl₂ + H₂O + CO₂↑", Note="大理石表面剧烈冒泡并逐渐溶解，是实验室制二氧化碳的方法", Bub=.95f, Gas="CO₂", Dissolve="caco3" },
            new Reaction{ A="caco3",B="h2so4", Eq="CaCO₃ + H₂SO₄ = CaSO₄ + H₂O + CO₂↑", Note="反应很快变慢：生成的硫酸钙微溶，覆盖在大理石表面阻止反应继续", Bub=.25f, Gas="CO₂", Precip=.35f, PrecipHex="#EDEEEA" },
            new Reaction{ A="h2so4",B="naoh", Eq="H₂SO₄ + 2NaOH = Na₂SO₄ + 2H₂O", Note="酸碱中和，无明显现象，温度升高；可借酚酞判断终点", Temp=15 },
            new Reaction{ A="litmus",B="naoh", Eq="—", Note="紫色石蕊遇碱变蓝", Rgb=new int[]{74,112,172} },
            new Reaction{ A="hcl",B="litmus", Eq="—", Note="紫色石蕊遇酸变红", Rgb=new int[]{192,88,74} },
            new Reaction{ A="naoh",B="phenol", Eq="—", Note="无色酚酞遇碱变红，是检验碱的常用指示剂", Rgb=new int[]{214,110,140} }
        };

        public List<string> Contents = new List<string>();
        public HashSet<string> Used = new HashSet<string>();
        public HashSet<string> Triggered = new HashSet<string>();
        public Color BaseColor = Theme.C(206, 224, 234);
        public Color DispColor = Theme.C(206, 224, 234);
        public float Level, Temp = 24, Bubbles, Precip, Steam, Pour, Stir, Time;
        public string PrecipHex = "#F2F5F6", Deposit, Gas;
        public float GasT;
        public Color PourColor = Theme.C(207, 227, 234);
        public List<SolidP> Solids = new List<SolidP>();
        public List<BubbleP> BubblesArr = new List<BubbleP>();
        public List<SteamP> SteamArr = new List<SteamP>();
        public List<LogEntry> Logs = new List<LogEntry>();
        public List<Pending> PendingAdds = new List<Pending>();
        public float PendT;
        public string Eq = "";
        public bool EqIdle = true;
        public bool HeatOn;
        public string Residue = "";
        public string ScaleRead = "";

        Random rnd = new Random(20261222);
        float spawnAcc;

        public ChemState()
        {
            Logs.Add(new LogEntry(NowStr(), "实验台已就绪，等待加入试剂", false));
        }

        public static string NowStr()
        {
            DateTime d = DateTime.Now;
            return d.ToString("HH:mm");
        }

        public static Reagent Get(string id)
        {
            foreach (Reagent r in Reagents) if (r.Id == id) return r;
            return null;
        }

        static Reaction FindReaction(string a, string b)
        {
            foreach (Reaction r in Reactions)
                if ((r.A == a && r.B == b) || (r.A == b && r.B == a)) return r;
            return null;
        }

        public void ToggleHeat()
        {
            HeatOn = !HeatOn;
            if (HeatOn) Log("点燃酒精灯，开始加热（约 100℃ 沸腾）");
            else { Steam = 0; Log("熄灭酒精灯，温度自然回落至室温"); }
        }

        public void Filter()
        {
            bool any = false;
            if (Precip > 0.05f) { Precip = 0; any = true; }
            if (Solids.Count > 0) { Solids.Clear(); any = true; }
            if (any)
            {
                Residue = "滤纸上的沉淀";
                Log("过滤：不溶物留在滤纸上，滤液变澄清");
            }
            else Log("杯中无明显不溶物，过滤后无残渣", true);
        }

        public void Weigh()
        {
            float liq = Level * 250f;
            float sol = Residue.Length > 0 ? 3.2f : 0f;
            ScaleRead = "液体 " + liq.ToString("0") + " g · 固体 " + sol.ToString("0.0") + " g";
            Log("天平称量：杯内液体约 " + liq.ToString("0") + " g，固体约 " + sol.ToString("0.0") + " g");
        }

        public void Log(string text) { Log(text, false); }
        public void Log(string text, bool warn)
        {
            Logs.Add(new LogEntry(NowStr(), text, warn));
            if (Logs.Count > 40) Logs.RemoveAt(0);
        }

        public float LiquidTopY()
        {
            float usable = BBottom - BTop - 30;
            return BBottom - 10 - Level * usable;
        }

        float HalfWidthAt(float y)
        {
            float t = (BBottom - y) / (BBottom - BTop);
            if (t < 0) t = 0; if (t > 1) t = 1;
            float a = (BRight - BLeft) / 2f - 8f;
            float b = (BRight - BLeft) / 2f - 2f;
            return a + (b - a) * t;
        }

        public void Add(string id)
        {
            Reagent r = Get(id);
            if (r == null) return;
            if (Contents.Contains(id))
            {
                Log("烧杯中已含有" + r.Name + "，未重复加入", true);
                return;
            }
            Contents.Add(id);
            Used.Add(id);

            if (!r.Solid)
            {
                Level = Math.Min(0.78f, Level + 0.155f);
                int liquids = 0;
                foreach (string c in Contents) if (!Get(c).Solid) liquids++;
                if (Contents.Count == 1 || Level <= 0.156f) BaseColor = r.Col;
                else BaseColor = Gfx.Mix(BaseColor, r.Col, 1f / Math.Max(2, liquids));
                Pour = 1f;
                PourColor = r.Col;
            }
            else
            {
                for (int i = 0; i < 7; i++)
                {
                    SolidP p = new SolidP();
                    p.Id = id;
                    p.X = 280 + (float)(rnd.NextDouble() - 0.5) * 70;
                    p.Y = BTop + 30 + (float)rnd.NextDouble() * 40;
                    p.Vx = (float)(rnd.NextDouble() - 0.5) * 70f;
                    p.Vy = (float)rnd.NextDouble() * 40f;
                    p.R = 2.2f + (float)rnd.NextDouble() * 2.6f;
                    p.C = r.Col;
                    Solids.Add(p);
                }
            }
            Stir = 1;
            Log("加入 " + r.Name + "（" + r.Formula + "）");

            int reacted = Resolve();
            if (reacted == 0 && Contents.Count == 2)
            {
                Eq = "混合后未观察到明显现象，两者不发生反应";
                EqIdle = true;
            }
            RefreshIndicator();
        }

        int Resolve()
        {
            int count = 0;
            for (int i = 0; i < Contents.Count; i++)
            {
                for (int j = i + 1; j < Contents.Count; j++)
                {
                    string a = Contents[i], b = Contents[j];
                    string key = string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a;
                    if (Triggered.Contains(key)) continue;
                    Reaction r = FindReaction(a, b);
                    if (r == null) continue;
                    Triggered.Add(key);
                    count++;
                    if (r.None) { Log(r.Note); continue; }
                    if (r.Rgb != null) BaseColor = Color.FromArgb(r.Rgb[0], r.Rgb[1], r.Rgb[2]);
                    if (r.Precip > 0) { Precip = Math.Min(1f, Precip + r.Precip); PrecipHex = r.PrecipHex; }
                    if (r.Bub > 0) Bubbles = Math.Min(1.2f, Bubbles + r.Bub);
                    if (r.Temp != 0) Temp = Math.Min(130f, Math.Max(4f, Temp + r.Temp));
                    if (r.Steam > 0) Steam = Math.Min(1f, Steam + r.Steam);
                    if (r.Dissolve != null) foreach (SolidP p in Solids) if (p.Id == r.Dissolve) p.Dissolve = true;
                    if (r.Deposit != null) Deposit = r.Deposit;
                    if (r.Gas != null) { Gas = r.Gas; GasT = 3.2f; }
                    Log(r.Note);
                    Eq = r.Eq; EqIdle = false;
                }
            }
            return count;
        }

        public float PH()
        {
            bool acid = Contents.Contains("hcl");
            bool strongBase = Contents.Contains("naoh") || Contents.Contains("caoh2");
            if (acid && strongBase) return 7.0f;
            if (acid && Contents.Contains("na2co3")) return 4.8f;
            if (acid) return 1.8f;
            if (Contents.Contains("naoh")) return 13.0f;
            if (Contents.Contains("caoh2")) return 12.4f;
            if (Contents.Contains("na2co3")) return 11.2f;
            if (Contents.Contains("cuso4")) return 4.6f;
            if (Contents.Contains("h2o2")) return 6.4f;
            if (Contents.Contains("agno3")) return 6.2f;
            return 7.0f;
        }

        void RefreshIndicator()
        {
            float ph = PH();
            if (Contents.Contains("litmus"))
            {
                DispColor = ph < 5 ? Theme.C(211, 74, 74) : ph > 8 ? Theme.C(52, 102, 196) : Theme.C(138, 95, 176);
                return;
            }
            if (Contents.Contains("phenol"))
            {
                DispColor = ph > 8.2f ? Theme.C(226, 64, 140) : BaseColor;
                return;
            }
            DispColor = BaseColor;
        }

        public void Wash()
        {
            Contents.Clear(); Used.Clear(); Triggered.Clear();
            BaseColor = Theme.C(206, 224, 234);
            DispColor = BaseColor;
            Level = 0; Temp = 24; Bubbles = 0; Precip = 0; Deposit = null;
            Steam = 0; Gas = null; GasT = 0; Pour = 0; Stir = 0;
            Solids.Clear(); BubblesArr.Clear(); SteamArr.Clear();
            Eq = ""; EqIdle = true;
            PendingAdds.Clear(); PendT = 0;
            Log("烧杯已清洗，实验台复位");
        }

        public void DoStir()
        {
            if (Level <= 0 && Solids.Count == 0) { Log("烧杯中还没有物质可搅拌", true); return; }
            Stir = 1;
            if (Precip > 0.05f) Precip = Math.Min(1f, Precip + 0.02f);
            Log("用玻璃棒搅拌，沉淀略有增多并向杯底聚集");
        }

        public void Demo()
        {
            Wash();
            Log("演示：硫酸铜溶液与氢氧化钠溶液反应，生成蓝色絮状沉淀");
            PendingAdds.Clear();
            PendingAdds.Add(new Pending(0.3f, "cuso4"));
            PendingAdds.Add(new Pending(1.1f, "naoh"));
            PendT = 0;
        }

        public void Step(float dt)
        {
            Time += dt;

            if (PendingAdds.Count > 0)
            {
                PendT += dt;
                while (PendingAdds.Count > 0 && PendingAdds[0].At <= PendT)
                {
                    string id = PendingAdds[0].Id;
                    PendingAdds.RemoveAt(0);
                    Add(id);
                }
            }

            float topY = LiquidTopY();

            if (Bubbles > 0.04f)
            {
                spawnAcc += Bubbles * 80f * dt;
                while (spawnAcc >= 1f)
                {
                    spawnAcc -= 1f;
                    if (BubblesArr.Count > 190) break;
                    float y = BBottom - 8 - (float)rnd.NextDouble() * Math.Max(20f, BBottom - topY - 12f);
                    float hw = HalfWidthAt(y) * 0.82f;
                    BubbleP p = new BubbleP();
                    p.X = 280 + (float)(rnd.NextDouble() - 0.5) * hw * 2f;
                    p.Y = y;
                    p.R = 1.3f + (float)rnd.NextDouble() * 3.4f;
                    p.Vy = 26f + (float)rnd.NextDouble() * 44f;
                    p.Wob = (float)rnd.NextDouble() * 6.28f;
                    BubblesArr.Add(p);
                }
            }
            for (int i = BubblesArr.Count - 1; i >= 0; i--)
            {
                BubbleP p = BubblesArr[i];
                p.Y -= p.Vy * dt;
                p.Wob += dt * 5f;
                p.R += dt * 0.6f;
                if (p.Y < topY + 3 || p.Y < BTop) BubblesArr.RemoveAt(i);
            }

            for (int i = Solids.Count - 1; i >= 0; i--)
            {
                SolidP p = Solids[i];
                float floor = BBottom - 14 - Precip * 16;
                if (p.Y < floor)
                {
                    p.Vy += 420 * dt;
                    p.Y += p.Vy * dt;
                    p.X += p.Vx * dt;
                }
                else
                {
                    p.Y = floor; p.Vy = 0; p.Vx *= 0.9f;
                }
                if (p.Dissolve) p.R -= dt * 2.4f;
                if (p.R <= 0.2f) Solids.RemoveAt(i);
            }

            if (Steam > 0.02f && Temp > 45f)
            {
                if ((float)rnd.NextDouble() < Steam * 22f * dt)
                {
                    SteamP p = new SteamP();
                    p.X = 280 + (float)(rnd.NextDouble() - 0.5) * 130f;
                    p.Y = topY - 6;
                    p.R = 13 + (float)rnd.NextDouble() * 16f;
                    p.Vy = 16 + (float)rnd.NextDouble() * 22f;
                    p.Drift = (float)(rnd.NextDouble() - 0.5) * 14f;
                    SteamArr.Add(p);
                }
            }
            for (int i = SteamArr.Count - 1; i >= 0; i--)
            {
                SteamP p = SteamArr[i];
                p.Y -= p.Vy * dt; p.X += p.Drift * dt; p.R += dt * 13f; p.Life -= dt * 0.34f;
                if (p.Life <= 0) SteamArr.RemoveAt(i);
            }

            if (HeatOn)
            {
                Temp += (101f - Temp) * 0.5f * dt;
                if (Temp > 60f) Steam = Math.Max(Steam, 0.42f);
                if (Temp > 96f && Level > 0.02f)
                {
                    Level -= 0.05f * dt;
                    if (Level <= 0.02f)
                    {
                        Level = 0;
                        if (Residue.Length == 0) Residue = "蒸发皿中的固体";
                        Log("水已蒸干，杯底留下固体残渣", false);
                    }
                }
            }
            else if (Temp > 24.2f) Temp = Temp + (24f - Temp) * (1f - (float)Math.Pow(0.985, dt * 60f));
            if (Bubbles > 0.02f) Bubbles = Math.Max(0, Bubbles - dt * 0.045f);
            if (Pour > 0) Pour = Math.Max(0, Pour - dt * 3.4f);
            if (Stir > 0) Stir = Math.Max(0, Stir - dt * 0.9f);
            if (Steam > 0) Steam = Math.Max(0, Steam - dt * 0.02f);
            if (GasT > 0) GasT = Math.Max(0, GasT - dt);
        }

        /* ================= 绘制（560 × 560 逻辑坐标） ================= */
        GraphicsPath BeakerPath()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(BLeft, BTop, BLeft + 3, BBottom - 18);
            Gfx.Quad(p, new PointF(BLeft + 3, BBottom - 18), new PointF(BLeft + 3, BBottom), new PointF(BLeft + 22, BBottom));
            p.AddLine(BLeft + 22, BBottom, BRight - 22, BBottom);
            Gfx.Quad(p, new PointF(BRight - 22, BBottom), new PointF(BRight - 3, BBottom), new PointF(BRight - 3, BBottom - 18));
            p.AddLine(BRight - 3, BBottom - 18, BRight, BTop);
            p.CloseFigure();
            return p;
        }

        public void Draw(Graphics g)
        {
            float topY = LiquidTopY();
            float t = Time;
            Color baseC = DispColor;

            // 台面阴影
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(70, BBottom - 12, 420, 74);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Theme.CA(26, 170, 200, 220);
                    b.SurroundColors = new Color[] { Theme.CA(0, 170, 200, 220) };
                    b.CenterPoint = new PointF(280, BBottom + 25);
                    g.FillPath(b, p);
                }
            }

            // 热光晕
            if (Temp > 34)
            {
                float a = Math.Min(0.30f, (Temp - 30) / 120f);
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddEllipse(80, BBottom - 114, 400, 200);
                    using (PathGradientBrush b = new PathGradientBrush(p))
                    {
                        b.CenterColor = Color.FromArgb((int)(a * 255), 255, 176, 104);
                        b.SurroundColors = new Color[] { Theme.CA(0, 255, 110, 50) };
                        b.CenterPoint = new PointF(280, BBottom - 20);
                        g.FillPath(b, p);
                    }
                }
            }

            // 玻璃背体
            using (GraphicsPath p = BeakerPath())
            {
                RectangleF gr = new RectangleF(BLeft, BTop, BRight - BLeft, BBottom - BTop);
                using (LinearGradientBrush b = new LinearGradientBrush(gr, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    b.InterpolationColors = new ColorBlend(3)
                    {
                        Colors = new Color[] { Theme.CA(14, 210, 235, 245), Theme.CA(3, 210, 235, 245), Theme.CA(16, 210, 235, 245) },
                        Positions = new float[] { 0f, 0.5f, 1f }
                    };
                    g.FillPath(b, p);
                }
            }

            // 杯底厚度
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(280 - 88, BBottom - 17, 176, 22);
                using (SolidBrush b = new SolidBrush(Theme.CA(26, 205, 232, 244))) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(70, 220, 242, 252), 1f)) g.DrawPath(pen, p);
            }

            // 液体
            if (Level > 0.001f)
            {
                GraphicsState st = g.Save();
                using (GraphicsPath bp = BeakerPath()) g.SetClip(bp, CombineMode.Intersect);

                RectangleF lr = new RectangleF(BLeft - 10, topY, BRight - BLeft + 20, BBottom - topY + 10);
                float luma = (0.3f * baseC.R + 0.59f * baseC.G + 0.11f * baseC.B) / 255f;
                int la = (int)(112 + 104 * (1 - luma));
                if (la < 110) la = 110; if (la > 214) la = 214;
                using (LinearGradientBrush b = new LinearGradientBrush(lr, Color.Transparent, Color.Transparent, LinearGradientMode.Vertical))
                {
                    b.InterpolationColors = new ColorBlend(4)
                    {
                        Colors = new Color[] {
                            Color.FromArgb(la - 12, Math.Min(255, baseC.R + 16), Math.Min(255, baseC.G + 14), Math.Min(255, baseC.B + 14)),
                            Color.FromArgb(la, baseC.R, baseC.G, baseC.B),
                            Color.FromArgb(la + 8, Math.Max(0, baseC.R - 18), Math.Max(0, baseC.G - 18), Math.Max(0, baseC.B - 18)),
                            Color.FromArgb(la + 18, Math.Max(0, baseC.R - 40), Math.Max(0, baseC.G - 40), Math.Max(0, baseC.B - 40)) },
                        Positions = new float[] { 0f, 0.35f, 0.75f, 1f }
                    };
                    g.FillRectangle(b, lr);
                }

                float hw = HalfWidthAt(topY) + 4;
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddEllipse(280 - hw, topY - 5f, hw * 2, 10);
                    using (SolidBrush b = new SolidBrush(Gfx.A(Gfx.Mix(baseC, Color.White, 0.30f), la + 6)))
                        g.FillPath(b, p);
                    using (Pen pen = new Pen(Theme.CA(105, 255, 255, 255), 1f)) g.DrawPath(pen, p);
                }

                // 沉淀
                if (Precip > 0.02f)
                {
                    Color pc = ColorTranslator.FromHtml(PrecipHex);
                    float ph = Precip * 34f;
                    List<PointF> top = new List<PointF>();
                    for (float x = BLeft - 6; x <= BRight + 6; x += 4)
                    {
                        float h = ph * (0.74f + 0.17f * (float)Math.Sin(x * 0.11 + 0.7) + 0.09f * (float)Math.Sin(x * 0.23 + 2.1));
                        if (h < 2) h = 2;
                        top.Add(new PointF(x, BBottom - h));
                    }
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddLine(BLeft - 6, BBottom + 4, top[0].X, top[0].Y);
                        p.AddLines(top.ToArray());
                        p.AddLine(top[top.Count - 1].X, top[top.Count - 1].Y, BRight + 6, BBottom + 4);
                        p.CloseFigure();
                        RectangleF pr = new RectangleF(BLeft, BBottom - ph - 4, BRight - BLeft, ph + 10);
                        using (LinearGradientBrush b = new LinearGradientBrush(pr, Gfx.A(pc, 208), Gfx.A(Gfx.Mix(pc, Color.Black, 0.28f), 252), LinearGradientMode.Vertical))
                            g.FillPath(b, p);
                        using (Pen pen = new Pen(Gfx.A(Gfx.Mix(pc, Color.White, 0.22f), 130), 1.4f))
                            g.DrawLines(pen, top.ToArray());
                    }
                    for (int i = 0; i < 34; i++)
                    {
                        float px = BLeft + 8 + ((i * 41) % (int)(BRight - BLeft - 16));
                        float py = BBottom - 6 - (i % 6) * (ph / 6f) - (float)Math.Sin(t * 0.5 + i) * 3;
                        float rr = 1.4f + (i % 4) * 0.9f;
                        using (SolidBrush b = new SolidBrush(Gfx.A(Gfx.Mix(pc, Color.Black, 0.12f + (i % 3) * 0.08f), 78)))
                            g.FillEllipse(b, px, py, rr * 2, rr * 2);
                    }
                }

                // 金属析出
                if (Deposit != null)
                {
                    using (SolidBrush b = new SolidBrush(Theme.CA(215, 190, 92, 60)))
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            float px = BLeft + 14 + (i * 53) % (int)(BRight - BLeft - 28);
                            float py = BBottom - 14 - (i % 4) * 5;
                            float rr = 1.6f + (i % 3) * 0.7f;
                            g.FillEllipse(b, px, py, rr * 2, rr * 2);
                        }
                    }
                }

                // 气泡（液面以下）
                GraphicsState bs = g.Save();
                using (GraphicsPath cp = new GraphicsPath())
                {
                    cp.AddRectangle(new RectangleF(BLeft - 4, topY, BRight - BLeft + 8, BBottom - topY + 6));
                    g.SetClip(cp, CombineMode.Intersect);
                }
                using (SolidBrush fb = new SolidBrush(Theme.CA(76, 255, 255, 255)))
                using (Pen sp = new Pen(Theme.CA(140, 255, 255, 255), 0.9f))
                {
                    foreach (BubbleP p in BubblesArr)
                    {
                        float x = p.X + (float)Math.Sin(p.Wob) * 1.4f;
                        g.FillEllipse(fb, x - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                        g.DrawEllipse(sp, x - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                    }
                }
                g.Restore(bs);

                // 搅拌涡流
                if (Stir > 0.05f)
                {
                    using (Pen pen = new Pen(Color.FromArgb((int)(36 * Stir), 255, 255, 255), 1.6f))
                        g.DrawEllipse(pen, 280 - hw * 0.8f, topY - 9 - (float)Math.Sin(t * 16) * 3, hw * 1.6f, 18 + (float)Math.Sin(t * 16) * 6);
                }

                g.Restore(st);
            }

            // 玻璃轮廓
            using (GraphicsPath p = BeakerPath())
            using (Pen pen = new Pen(Theme.CA(140, 215, 240, 250), 2.2f))
                g.DrawPath(pen, p);

            // 高光
            GraphicsState hs = g.Save();
            using (GraphicsPath bp = BeakerPath()) g.SetClip(bp, CombineMode.Intersect);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(BLeft, 0, 42, 1), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
            {
                b.InterpolationColors = new ColorBlend(3)
                {
                    Colors = new Color[] { Color.Transparent, Theme.CA(33, 255, 255, 255), Color.Transparent },
                    Positions = new float[] { 0f, 0.5f, 1f }
                };
                g.FillRectangle(b, BLeft, BTop, 42, BBottom - BTop);
            }
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(BRight - 26, 0, 28, 1), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
            {
                b.InterpolationColors = new ColorBlend(2)
                {
                    Colors = new Color[] { Color.Transparent, Theme.CA(26, 255, 255, 255) },
                    Positions = new float[] { 0f, 1f }
                };
                g.FillRectangle(b, BRight - 26, BTop, 28, BBottom - BTop);
            }
            g.Restore(hs);

            // 杯口
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(280 - (BRight - BLeft) / 2f, BTop - 9, BRight - BLeft, 18);
                using (Pen pen = new Pen(Theme.CA(190, 225, 245, 252), 2.4f)) g.DrawPath(pen, p);
            }
            using (Pen pen = new Pen(Theme.CA(170, 225, 245, 252), 2.2f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                g.DrawLine(pen, BRight - 1, BTop - 4, BRight + 9, BTop - 11);
                g.DrawLine(pen, BRight + 9, BTop - 11, BRight + 6, BTop + 3);
            }

            // 固体颗粒
            if (Solids.Count > 0)
            {
                GraphicsState ss = g.Save();
                using (GraphicsPath bp = BeakerPath()) g.SetClip(bp, CombineMode.Intersect);
                using (Pen sp = new Pen(Theme.CA(46, 255, 255, 255), 0.8f))
                {
                    foreach (SolidP p in Solids)
                    {
                        using (SolidBrush b = new SolidBrush(p.C))
                            g.FillEllipse(b, p.X - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                        g.DrawEllipse(sp, p.X - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                    }
                }
                g.Restore(ss);
            }

            // 刻度
            using (Pen pen = new Pen(Theme.CA(120, 255, 255, 255), 1.2f))
            {
                int[] ticks = new int[] { 50, 100, 150, 200 };
                for (int i = 0; i < ticks.Length; i++)
                {
                    float y = BBottom - 12 - (ticks[i] / 250f) * (BBottom - BTop - 30);
                    g.DrawLine(pen, BRight - 4, y, BRight - 22 - (i % 2 == 0 ? 6 : 0), y);
                    Gfx.TxtR(g, ticks[i].ToString(), Theme.M10, Theme.CA(90, 0, 0, 0), BRight - 27, y - 6);
                    Gfx.TxtR(g, ticks[i].ToString(), Theme.M10, Theme.CA(150, 232, 244, 252), BRight - 28, y - 7);
                }
            }

            // 倒液流
            if (Pour > 0.15f)
            {
                float sx = 342, sy = BTop - 2;
                float ey = Math.Max(topY - 2, BTop + 6);
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddBezier(sx, sy, sx + 4, sy + 30, sx - 7, ey - 24, sx - 1, ey);
                    using (Pen pen = new Pen(Color.FromArgb((int)(204 * Pour), PourColor), 5.5f))
                    {
                        pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                        g.DrawPath(pen, p);
                    }
                    using (Pen pen = new Pen(Color.FromArgb((int)(102 * Pour), 255, 255, 255), 1.6f))
                    {
                        pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                        g.DrawPath(pen, p);
                    }
                }
            }

            // 水汽
            foreach (SteamP p in SteamArr)
            {
                float lf = Math.Max(0, p.Life);
                using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(6 * lf), 238, 246, 255)))
                    g.FillEllipse(b, p.X - p.R * 1.5f, p.Y - p.R * 1.5f, p.R * 3f, p.R * 3f);
                using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(9 * lf), 238, 246, 255)))
                    g.FillEllipse(b, p.X - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(13 * lf), 246, 250, 255)))
                    g.FillEllipse(b, p.X - p.R * 0.6f, p.Y - p.R * 0.6f, p.R * 1.2f, p.R * 1.2f);
            }

            // 气体标签
            if (GasT > 0 && Gas != null)
            {
                float a = Math.Min(1f, GasT);
                Gfx.Txt(g, Gas + " ↑", Theme.M13, Color.FromArgb((int)(255 * a), 125, 240, 224), BRight + 18, BTop - 22 - (3.2f - GasT) * 9);
            }

            // 酒精灯
            if (HeatOn)
            {
                using (Pen pen = new Pen(Theme.CA(150, 190, 210, 230), 2f))
                {
                    g.DrawLine(pen, 246, BBottom + 4, 252, BBottom + 52);
                    g.DrawLine(pen, 314, BBottom + 4, 308, BBottom + 52);
                }
                using (SolidBrush b = new SolidBrush(Theme.CA(40, 120, 160, 200)))
                    g.FillRectangle(b, 250, BBottom + 46, 60, 26);
                using (Pen pen = new Pen(Theme.CA(120, 160, 190, 220), 1.4f))
                    g.DrawRectangle(pen, 250, BBottom + 46, 60, 26);
                float fh = 20 + (float)Math.Sin(Time * 9f) * 4f;
                using (GraphicsPath fp = new GraphicsPath())
                {
                    fp.AddBezier(280, BBottom + 46, 262, BBottom + 26, 268, BBottom - fh, 280, BBottom - fh - 12);
                    fp.AddBezier(280, BBottom - fh - 12, 292, BBottom - fh, 298, BBottom + 26, 280, BBottom + 46);
                    using (PathGradientBrush pb = new PathGradientBrush(fp))
                    {
                        pb.CenterColor = Theme.CA(220, 255, 226, 150);
                        pb.SurroundColors = new Color[] { Theme.CA(120, 255, 140, 60) };
                        g.FillPath(pb, fp);
                    }
                }
                using (SolidBrush b = new SolidBrush(Theme.CA(90, 150, 200, 255)))
                    g.FillEllipse(b, 268, BBottom - 6, 24, 12);
            }

            // 滤纸与残渣
            if (Residue.Length > 0)
            {
                using (Pen pen = new Pen(Theme.CA(150, 200, 220, 235), 1.3f))
                {
                    g.DrawLine(pen, 430, 210, 512, 210);
                    g.DrawLine(pen, 470, 210, 470, 292);
                }
                using (GraphicsPath fp = new GraphicsPath())
                {
                    fp.AddLine(438, 214, 502, 214);
                    fp.AddLine(502, 214, 470, 286);
                    fp.AddLine(470, 286, 438, 214);
                    fp.CloseFigure();
                    using (SolidBrush b = new SolidBrush(Theme.CA(46, 255, 255, 255))) g.FillPath(b, fp);
                    using (Pen pen = new Pen(Theme.CA(110, 220, 236, 248), 1.2f)) g.DrawPath(pen, fp);
                }
                for (int i = 0; i < 9; i++)
                {
                    float rx = 452 + (i % 3) * 13f + (float)Math.Sin(i * 2.1) * 3f;
                    float ry = 250 + (i / 3) * 9f;
                    using (SolidBrush b = new SolidBrush(Theme.CA(190, 150, 120, 96))) g.FillEllipse(b, rx, ry, 4.6f, 4.6f);
                }
                Gfx.TxtC(g, "滤纸 · 残渣", Theme.F9, Theme.CA(150, 190, 210, 230), 470, 300);
            }
            // 空杯提示
            if (Level < 0.002f && Solids.Count == 0)
            {
                Gfx.TxtC(g, "从左侧试剂架点击试剂加入烧杯", Theme.F12, Theme.CA(66, 255, 255, 255), 280, BBottom + 46);
            }
        }
    }

    /* ================= 化学界面绘制 ================= */
    public partial class LabForm
    {
        void DrawChem(Graphics g)
        {
            float top = 72 + 18f, pad = 20f, h = H - top - 20f;
            RectangleF shelf = new RectangleF(pad, top, 284, h);
            RectangleF right = new RectangleF(W - pad - 326, top, 326, h);
            RectangleF center = new RectangleF(shelf.Right + 16, top, right.X - 16 - (shelf.Right + 16), h);
            DrawChemShelf(g, shelf);
            DrawChemStage(g, center);
            DrawChemReport(g, right);
        }

        void DrawChemShelf(Graphics g, RectangleF r)
        {
            Panel(g, r);
            PanelHeader(g, r, "试剂架", "点击加入");

            float x0 = r.X + 12, y0 = r.Y + 50;
            float gap = 8;
            float cw = (r.Width - 24 - gap) / 2f;
            float reserved = 92;
            int nR = ChemState.Reagents.Count;
            int rows = (nR + 1) / 2;
            if (rows < 8) rows = 8;
            float ch = Math.Min(56f, (r.Height - 50 - 52 - reserved) / rows - gap);
            if (ch < 34f) ch = 34f;
            for (int i = 0; i < nR; i++)
            {
                int col = i % 2, row = i / 2;
                RectangleF card = new RectangleF(x0 + col * (cw + gap), y0 + row * (ch + gap), cw, ch);
                DrawReagentCard(g, card, ChemState.Reagents[i]);
            }

            float noteY = y0 + rows * (ch + gap) + 4;
            using (Pen p = new Pen(Theme.CA(22, 255, 255, 255)))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawLine(p, r.X + 14, noteY, r.Right - 14, noteY);
            }
            Gfx.Wrap(g, "同一试剂仅可加入一次；液体会混合颜色并计入液位，固体沉在杯底。",
                Theme.F10, Theme.Dim, r.X + 14, noteY + 10, r.Width - 28, 2);

            // 底部：计数 + 自建实验入口
            RectangleF bar = new RectangleF(r.X + 10, r.Bottom - 92, r.Width - 20, 78);
            using (GraphicsPath p = Gfx.Round(bar, 12))
            {
                using (SolidBrush b = new SolidBrush(Theme.CA(8, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.CA(18, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.Txt(g, ChemState.Reagents.Count + " 种试剂 · " + ChemState.Reactions.Count + " 组反应", Theme.F9, Theme.Dim, bar.X + 12, bar.Y + 9);
            RectangleF eb = new RectangleF(bar.X + 12, bar.Y + 30, bar.Width - 24, 34);
            EdButton(g, eb, "＋ 自建实验：自制试剂 / 自制反应", true, null);
            AddHit(eb, "edit|reagent");
        }

        void DrawReagentCard(Graphics g, RectangleF r, Reagent rg)
        {
            bool used = Chem.Used.Contains(rg.Id);
            bool hover = r.Contains(mouse) && !used;
            using (GraphicsPath p = Gfx.Round(r, 11))
            {
                Color fill = used ? Theme.CA(8, 255, 255, 255)
                    : hover ? Theme.CA(30, 69, 214, 196) : Theme.CA(9, 255, 255, 255);
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                Color border = hover ? Theme.CA(120, 69, 214, 196) : Theme.CA(20, 255, 255, 255);
                using (Pen pen = new Pen(border, 1f)) g.DrawPath(pen, p);
            }
            int alpha = used ? 90 : 255;
            using (GraphicsPath p = Gfx.Round(new RectangleF(r.X + 10, r.Y + 10, 13, 13), 4))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(used ? 90 : 255, rg.Col))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(used ? 60 : 150, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.TxtEllipsis(g, rg.Formula, Theme.M11, Color.FromArgb(alpha, 223, 234, 246), new RectangleF(r.X + 29, r.Y + 9, r.Width - 66, 15));
            Gfx.TxtEllipsis(g, rg.Name, Theme.F10, Color.FromArgb((int)(alpha * 0.62f), 139, 155, 178), new RectangleF(r.X + 10, r.Y + 32, r.Width - 20, 14));

            // 类型标记
            string tag = used ? "✓" : (rg.Solid ? "固" : "液");
            RectangleF tr = new RectangleF(r.Right - 27, r.Y + 9, 18, 14);
            using (GraphicsPath p = Gfx.Round(tr, 4))
            {
                using (SolidBrush b = new SolidBrush(used ? Theme.CA(30, 69, 214, 196) : Theme.CA(10, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(used ? Theme.CA(90, 69, 214, 196) : Theme.CA(30, 255, 255, 255), 1f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, tag, Theme.F9, used ? Theme.Mint : Theme.CA(110, 255, 255, 255), tr.X + tr.Width / 2f, tr.Y + 1);

            AddHit(r, "reagent|" + rg.Id);
        }

        void DrawChemStage(Graphics g, RectangleF r)
        {
            Panel(g, r);
            // 标题
            Gfx.Txt(g, "综合实验台 · 250 mL 烧杯", Theme.F14, Theme.Text, r.X + 18, r.Y + 14);
            Gfx.Txt(g, "B E A K E R   /   A M B I E N T   1  a t m", Theme.F9, Theme.Dim, r.X + 19, r.Y + 36);

            string badge = "IDLE";
            Color bc = Theme.Dim;
            bool reacting = Chem.Bubbles > 0.1f;
            if (Chem.Temp > 60) { badge = "HOT · " + Math.Round(Chem.Temp) + "℃"; bc = Theme.Amber; }
            else if (reacting) { badge = "REACTING"; bc = Theme.Mint; }
            else if (Chem.Contents.Count > 0) { badge = "STANDING"; bc = Theme.CA(170, 255, 255, 255); }
            float bw = g.MeasureString(badge, Theme.M10).Width + 22;
            RectangleF br = new RectangleF(r.Right - bw - 18, r.Y + 16, bw, 24);
            using (GraphicsPath p = Gfx.Round(br, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(12, bc))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(90, bc), 1f)) g.DrawPath(pen, p);
            }
            Gfx.TxtC(g, badge, Theme.M10, bc, br.X + br.Width / 2f, br.Y + 5);

            // 画布
            float areaTop = r.Y + 62;
            float areaBottom = r.Bottom - 60;
            RectangleF area = new RectangleF(r.X, areaTop, r.Width, areaBottom - areaTop);

            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddEllipse(area.X + area.Width / 2f - 210, area.Bottom - 150, 420, 200);
                using (PathGradientBrush b = new PathGradientBrush(p))
                {
                    b.CenterColor = Theme.CA(22, 69, 214, 196);
                    b.SurroundColors = new Color[] { Theme.CA(0, 69, 214, 196) };
                    b.CenterPoint = new PointF(area.X + area.Width / 2f, area.Bottom - 70);
                    g.FillPath(b, p);
                }
            }

            float scale = Math.Min(area.Width / 560f, area.Height / 560f);
            if (scale > 1.6f) scale = 1.6f;
            GraphicsState st = g.Save();
            g.TranslateTransform(area.X + (area.Width - 560 * scale) / 2f, area.Y + (area.Height - 560 * scale) / 2f);
            g.ScaleTransform(scale, scale);
            Chem.Draw(g);
            g.Restore(st);

            // 仪器工具栏
            float ty = r.Bottom - 88;
            float tw = 96 + 10 + 82 + 10 + 96 + 10 + 118;
            float tx = r.X + (r.Width - tw) / 2f;
            RectangleF t1 = new RectangleF(tx, ty, 96, 30);
            RectangleF t2 = new RectangleF(t1.Right + 10, ty, 82, 30);
            RectangleF t3 = new RectangleF(t2.Right + 10, ty, 96, 30);
            RectangleF t4 = new RectangleF(t3.Right + 10, ty, 118, 30);
            GhostButton(g, t1, Chem.HeatOn ? "熄灭酒精灯" : "点燃酒精灯", t1.Contains(mouse), Chem.HeatOn, Theme.F11);
            GhostButton(g, t2, "过滤", t2.Contains(mouse), false, Theme.F11);
            GhostButton(g, t3, "天平称量", t3.Contains(mouse), false, Theme.F11);
            GhostButton(g, t4, Chem.Residue.Length > 0 ? "取下滤纸残渣" : "取用镊子夹取", t4.Contains(mouse), false, Theme.F11);
            AddHit(t1, "heat");
            AddHit(t2, "filter");
            AddHit(t3, "weigh");
            AddHit(t4, "clearres");
            if (Chem.ScaleRead.Length > 0)
                Gfx.TxtC(g, "天平读数：" + Chem.ScaleRead, Theme.F11, Theme.CA(190, 242, 169, 59), r.X + r.Width / 2f, ty - 20);

            // 按钮
            float by = r.Bottom - 46;
            float totalW = 82 + 10 + 96 + 10 + 120;
            float bx = r.X + (r.Width - totalW) / 2f;
            RectangleF b1 = new RectangleF(bx, by, 82, 32);
            RectangleF b2 = new RectangleF(b1.Right + 10, by, 96, 32);
            RectangleF b3 = new RectangleF(b2.Right + 10, by, 120, 32);
            GhostButton(g, b1, "搅拌", b1.Contains(mouse), false, Theme.F12);
            GhostButton(g, b2, "清洗烧杯", b2.Contains(mouse), false, Theme.F12);
            GhostButton(g, b3, "一键实验演示", b3.Contains(mouse), false, Theme.F12);
            AddHit(b1, "stir");
            AddHit(b2, "wash");
            AddHit(b3, "demo");
        }

        void DrawChemReport(Graphics g, RectangleF r)
        {
            Panel(g, r);
            PanelHeader(g, r, "实验记录", Chem.Logs.Count + " 条");

            float x = r.X + 14, w = r.Width - 28;
            float y = r.Y + 54;

            // 三个数据块
            float cw = (w - 14) / 3f;
            string[] labels = new string[] { "温度", "酸碱度", "液位" };
            string[] vals = new string[] { ((int)Math.Round(Chem.Temp)).ToString(), Chem.PH().ToString("0.0"), ((int)Math.Round(Chem.Level * 250)).ToString() };
            string[] units = new string[] { "℃", "", "mL" };
            Color[] vcol = new Color[] { Theme.Text, Chem.PH() < 6 ? Theme.C(255, 157, 157) : Chem.PH() > 8 ? Theme.C(143, 197, 255) : Theme.Text, Theme.Text };
            for (int i = 0; i < 3; i++)
            {
                RectangleF c = new RectangleF(x + i * (cw + 7), y, cw, 54);
                using (GraphicsPath p = Gfx.Round(c, 10))
                {
                    using (SolidBrush b = new SolidBrush(Theme.CA(9, 255, 255, 255))) g.FillPath(b, p);
                    using (Pen pen = new Pen(Theme.CA(18, 255, 255, 255), 1f)) g.DrawPath(pen, p);
                }
                Gfx.Txt(g, labels[i], Theme.F9, Theme.Dim, c.X + 9, c.Y + 8);
                Gfx.Txt(g, vals[i], Theme.M16, vcol[i], c.X + 9, c.Y + 23);
                if (units[i] != "")
                    Gfx.Txt(g, units[i], Theme.F9, Theme.Dim, c.X + 9 + g.MeasureString(vals[i], Theme.M16).Width - 2, c.Y + 31);
            }
            y += 54 + 16;

            Gfx.Txt(g, "烧杯内物质", Theme.F9, Theme.Dim, x, y);
            y += 18;

            // 物质标签
            if (Chem.Contents.Count == 0)
            {
                RectangleF chip = new RectangleF(x, y, 72, 22);
                using (GraphicsPath p = Gfx.Round(chip, 11))
                using (Pen pen = new Pen(Theme.CA(30, 255, 255, 255), 1f))
                {
                    pen.DashStyle = DashStyle.Dash;
                    g.DrawPath(pen, p);
                }
                Gfx.TxtC(g, "空烧杯", Theme.F10, Theme.Dim, chip.X + 36, chip.Y + 3);
                y += 30;
            }
            else
            {
                float cx = x, cy = y;
                foreach (string id in Chem.Contents)
                {
                    Reagent rg = ChemState.Get(id);
                    string txt = rg.Formula + " · " + rg.Name;
                    float tw = Math.Min(g.MeasureString(txt, Theme.F10).Width + 16, w);
                    if (cx + tw > x + w) { cx = x; cy += 27; }
                    RectangleF chip = new RectangleF(cx, cy, tw, 22);
                    using (GraphicsPath p = Gfx.Round(chip, 11))
                    {
                        using (SolidBrush b = new SolidBrush(Theme.CA(26, 69, 214, 196))) g.FillPath(b, p);
                        using (Pen pen = new Pen(Theme.CA(70, 69, 214, 196), 1f)) g.DrawPath(pen, p);
                    }
                    Gfx.TxtEllipsis(g, txt, Theme.F10, Theme.C(168, 240, 229), new RectangleF(chip.X + 8, chip.Y + 3, chip.Width - 14, 16));
                    cx += tw + 6;
                }
                y = cy + 30;
            }

            y += 8;
            Gfx.Txt(g, "反应方程式", Theme.F9, Theme.Dim, x, y);
            y += 18;

            string eq = Chem.Eq.Length > 0 ? Chem.Eq : "加入试剂后，这里显示反应方程式";
            bool idle = Chem.EqIdle;
            float eqH = Math.Max(44, Gfx.WrapHeight(g, eq, Theme.M11, w - 24) + 18);
            RectangleF eqR = new RectangleF(x, y, w, eqH);
            using (GraphicsPath p = Gfx.Round(eqR, 10))
            {
                using (SolidBrush b = new SolidBrush(idle ? Theme.CA(6, 255, 255, 255) : Theme.CA(20, 139, 124, 246))) g.FillPath(b, p);
                using (Pen pen = new Pen(idle ? Theme.CA(28, 255, 255, 255) : Theme.CA(72, 139, 124, 246), 1f))
                {
                    if (idle) pen.DashStyle = DashStyle.Dash;
                    g.DrawPath(pen, p);
                }
            }
            Gfx.Wrap(g, eq, Theme.M11, idle ? Theme.Dim : Theme.C(207, 200, 255), eqR.X + 12, eqR.Y + 10, eqR.Width - 24, 6);
            y = eqR.Bottom + 18;

            Gfx.Txt(g, "观察现象", Theme.F9, Theme.Dim, x, y);
            y += 18;

            // 日志（新→旧）
            float avail = r.Bottom - 104 - y;
            float usedH = 0;
            int limit = Math.Min(Chem.Logs.Count, 14);
            for (int i = Chem.Logs.Count - 1; i >= 0 && limit > 0; i--, limit--)
            {
                LogEntry e = Chem.Logs[i];
                string time = e.Time;
                float textX = x + 44;
                float textW = w - 44;
                float hh = Math.Max(17, Gfx.WrapHeight(g, e.Text, Theme.F11, textW));
                if (usedH + hh > avail) break;
                if (i == Chem.Logs.Count - 1)
                {
                    using (SolidBrush b = new SolidBrush(e.Warn ? Theme.Amber : Theme.CA(180, 69, 214, 196)))
                        g.FillEllipse(b, x + 2, y + 7, 4, 4);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Theme.CA(90, 255, 255, 255)))
                        g.FillEllipse(b, x + 2, y + 7, 4, 4);
                }
                Gfx.Txt(g, time, Theme.M10, Theme.CA(72, 255, 255, 255), x, y + 1);
                Gfx.Wrap(g, e.Text, Theme.F11, Theme.C(195, 207, 223), textX, y, textW, 4);
                y += hh + 6;
                usedH += hh + 6;
            }

            // 底部操作提示
            float tipTop = r.Bottom - 92;
            using (Pen pen = new Pen(Theme.CA(18, 255, 255, 255)))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, x, tipTop, x + w, tipTop);
            }
            Gfx.Txt(g, "操作提示", Theme.F9, Theme.CA(150, 69, 214, 196), x, tipTop + 9);
            Gfx.Wrap(g, "指示剂会改变溶液颜色，但不改变液位与温度；温度会随时间自然回落到室温。",
                Theme.F10, Theme.CA(112, 138, 158, 180), x, tipTop + 26, w, 3);
        }
    }
}
