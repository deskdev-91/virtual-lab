using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab
{
    // 一条实验教材：目的 / 原理 / 器材 / 步骤 / 现象结论 / 提示 + 一键载入参数
    public class Lesson
    {
        public string Chap = "";
        public string Name = "";
        public string Aim = "";
        public string Law = "";
        public string Tools = "";
        public List<string> Steps = new List<string>();
        public string Result = "";
        public string Tip = "";
        public string Chem = "";          // 化学实验：试剂 id，用 + 连接
        public string Module = "";        // 物理实验：模块 id
        public string PMode = "";         // 电路串并联等
        public string[] PKeys = new string[0];
        public float[] PVals = new float[0];
        public bool IsChem { get { return Chem.Length > 0; } }
    }

    public static class TextBook
    {
        public static List<Lesson> All = new List<Lesson>();

        static TextBook() { Fill(); }

        static Lesson L(string chap, string name, string aim, string law, string tools, string[] steps, string result, string tip)
        {
            Lesson l = new Lesson();
            l.Chap = chap; l.Name = name; l.Aim = aim; l.Law = law; l.Tools = tools;
            for (int i = 0; i < steps.Length; i++) l.Steps.Add(steps[i]);
            l.Result = result; l.Tip = tip;
            return l;
        }

        static void Fill()
        {
            // ================= 化学 =================
            string c1 = "第一章 酸碱盐与中和反应";
            All.Add(L(c1, "酸碱中和与温度变化",
                "认识中和反应，观察中和过程中的放热现象。",
                "HCl + NaOH = NaCl + H₂O（放热反应）",
                "烧杯 250 mL、稀盐酸、氢氧化钠溶液、温度计",
                new string[] { "量取 40 mL 稀盐酸倒入烧杯", "加入 40 mL 氢氧化钠溶液并轻轻搅拌", "观察溶液颜色与温度读数变化" },
                "溶液始终无色透明，温度由 24 ℃ 明显升高后缓慢回落——中和反应放热，但生成物 NaCl 溶于水，看不到沉淀。",
                "两者浓度不同时放热多少不同；若换成氢氧化钙，温度升高略小。"));
            All.Add(L(c1, "指示剂检验溶液的酸碱性",
                "用石蕊、酚酞判断溶液显酸性还是碱性。",
                "石蕊：遇酸变红、遇碱变蓝；酚酞：遇碱变红、遇酸不变色",
                "紫色石蕊试液、无色酚酞试液、稀盐酸、氢氧化钠溶液",
                new string[] { "向稀盐酸中加入石蕊，观察颜色", "清洗烧杯后向氢氧化钠溶液中加入石蕊", "换酚酞重复上述两步" },
                "石蕊遇酸变红、遇碱变蓝；酚酞只在碱性溶液中变红，遇酸仍无色——酚酞只能用来检验碱。",
                "一滴就够，加太多会把颜色叠得太深；清洗烧杯后现象才准。"));
            All.Add(L(c1, "酚酞法判断中和反应终点",
                "在无现象的中和反应里，用指示剂判断恰好反应。",
                "H₂SO₄ + 2NaOH = Na₂SO₄ + 2H₂O",
                "稀硫酸、氢氧化钠溶液、酚酞试液、胶头滴管",
                new string[] { "取氢氧化钠溶液，滴入 2 滴酚酞（变红）", "逐滴加入稀硫酸并搅拌", "红色恰好褪去时即到终点" },
                "红色恰好褪去说明碱已被完全中和；再多加酸，溶液显酸性但酚酞不再变色。",
                "判断终点要「边滴边搅」，过量一滴就会偏酸。"));
            All.Add(L(c1, "生石灰与水：剧烈的放热反应",
                "观察 CaO 与水化合放热、生成熟石灰的过程。",
                "CaO + H₂O = Ca(OH)₂（放出大量热）",
                "生石灰、蒸馏水、烧杯、温度计",
                new string[] { "烧杯中加入约 40 mL 蒸馏水", "加入两匙生石灰", "观察白雾、沸腾与温度变化" },
                "水剧烈沸腾并冒白雾，温度快速升到 70 ℃ 以上，溶液变浑浊（石灰乳）——这是典型的化合反应放热。",
                "真实操作会溅出，务必戴护目镜、少量取用。"));
            All.Add(L(c1, "熟石灰与纯碱制取烧碱",
                "用石灰水与碳酸钠溶液制取氢氧化钠，理解复分解反应条件。",
                "Ca(OH)₂ + Na₂CO₃ = CaCO₃↓ + 2NaOH",
                "澄清石灰水、碳酸钠溶液、滤纸、漏斗",
                new string[] { "把碳酸钠溶液倒入澄清石灰水", "观察白色沉淀（碳酸钙）", "过滤，滤液即较稀的氢氧化钠溶液" },
                "出现白色沉淀使石灰水变浑浊；过滤后滤纸上留下碳酸钙，滤液显碱性。",
                "这是工业上苛化法制烧碱的原理。"));
            All.Add(L(c1, "硫酸铜与氢氧化钠：蓝色絮状沉淀",
                "观察可溶性铜盐与碱反应生成蓝色沉淀。",
                "CuSO₄ + 2NaOH = Cu(OH)₂↓ + Na₂SO₄",
                "硫酸铜溶液、氢氧化钠溶液",
                new string[] { "向硫酸铜溶液中加入氢氧化钠溶液", "轻轻搅拌，观察沉淀形态与溶液颜色" },
                "立即出现蓝色絮状沉淀，溶液蓝色变浅；沉淀受热会分解为黑色氧化铜。",
                "蓝色沉淀的颜色随浓度不同略有深浅差别。"));

            string c2 = "第二章 气体的制取与检验";
            All.Add(L(c2, "二氧化碳的实验室制法",
                "用大理石与稀盐酸制取二氧化碳，并理解为什么不用硫酸。",
                "CaCO₃ + 2HCl = CaCl₂ + H₂O + CO₂↑",
                "大理石、稀盐酸、集气瓶、导管",
                new string[] { "向烧杯中加入稀盐酸", "投入几块大理石", "观察气泡速率，可收集气体做检验" },
                "大理石表面剧烈冒泡并逐渐溶解，产生能使澄清石灰水变浑浊的二氧化碳。",
                "改用稀硫酸会很快变慢——生成的硫酸钙微溶，包住大理石表面阻止反应继续。"));
            All.Add(L(c2, "大理石与稀硫酸：反应为什么变慢",
                "通过对比实验理解「微溶产物阻碍反应」。",
                "CaCO₃ + H₂SO₄ = CaSO₄ + H₂O + CO₂↑",
                "大理石、稀硫酸",
                new string[] { "向稀硫酸中投入大理石", "观察最初的气泡与随后的变化" },
                "开始有少量气泡，很快几乎停止——微溶的 CaSO₄ 覆盖在大理石表面，隔断了酸与碳酸钙的接触。",
                "所以实验室制 CO₂ 只用稀盐酸，不用稀硫酸。"));
            All.Add(L(c2, "石灰水检验二氧化碳",
                "掌握 CO₂ 的检验方法：使澄清石灰水变浑浊。",
                "Ca(OH)₂ + CO₂ = CaCO₃↓ + H₂O",
                "澄清石灰水、碳酸钠溶液（模拟 CO₂ 通入）",
                new string[] { "取澄清石灰水", "通入待检验气体（本实验用碳酸钠溶液模拟）", "观察浑浊现象" },
                "澄清石灰水变浑浊，出现白色碳酸钙沉淀，这是 CO₂ 的特征检验。",
                "若气体中混有较多 HCl，应先通过饱和碳酸氢钠除去再检验。"));
            All.Add(L(c2, "氧气的制取与催化剂",
                "用过氧化氢分解制氧气，认识催化剂「一变两不变」。",
                "2H₂O₂ --MnO₂--> 2H₂O + O₂↑",
                "过氧化氢溶液、二氧化锰、带火星木条",
                new string[] { "向过氧化氢溶液中加入二氧化锰", "观察气泡剧烈程度", "用带火星木条检验氧气" },
                "加入 MnO₂ 后立即剧烈冒泡，带火星木条复燃；MnO₂ 的质量和化学性质在反应前后不变。",
                "不加 MnO₂ 反应极慢；催化剂只改变速率，不改变生成物质量。"));
            All.Add(L(c2, "氢气的制取：锌与稀硫酸",
                "用活动金属与稀酸反应制取氢气，认识置换反应。",
                "Zn + H₂SO₄ = ZnSO₄ + H₂↑",
                "锌粒、稀硫酸、试管",
                new string[] { "向稀硫酸中加入锌粒", "观察气泡与锌粒溶解", "收集气体做爆鸣检验（真实操作须验纯）" },
                "锌粒表面均匀冒气泡并逐渐溶解，生成可燃的氢气，属于单质置换出单质的置换反应。",
                "氢气与空气混合遇火会爆炸，真实实验必须先验纯。"));

            string c3 = "第三章 金属活动性与置换反应";
            All.Add(L(c3, "金属活动性顺序：铁置换铜",
                "用铁与硫酸铜溶液验证 Fe 比 Cu 活泼。",
                "Fe + CuSO₄ = FeSO₄ + Cu",
                "铁粉、硫酸铜溶液",
                new string[] { "向蓝色硫酸铜溶液中加入铁粉", "静置观察表面与颜色变化" },
                "铁粉表面析出红色的铜，蓝色溶液逐渐变成浅绿色（Fe²⁺），证明铁比铜活泼。",
                "活动性顺序：K Ca Na Mg Al Zn Fe Sn Pb (H) Cu Hg Ag Pt Au。"));
            All.Add(L(c3, "锌置换铜与银的析出",
                "对比锌、铜、银三种金属的活动性。",
                "Zn + CuSO₄ = ZnSO₄ + Cu；Cu + 2AgNO₃ = Cu(NO₃)₂ + 2Ag",
                "锌粒、硫酸铜溶液、硝酸银溶液",
                new string[] { "向硫酸铜溶液中加入锌粒，观察红色物质析出", "另取硝酸银溶液加入铜（本实验用锌对比）", "比较反应剧烈程度" },
                "锌与硫酸铜反应后溶液蓝色变浅，锌粒表面覆盖红色铜，说明锌比铜活泼。",
                "银的析出需要铜参与，本模拟中以锌替代演示颜色变化。"));
            All.Add(L(c3, "铁与稀盐酸：浅绿色溶液",
                "观察铁与稀酸反应生成亚铁盐的颜色特征。",
                "Fe + 2HCl = FeCl₂ + H₂↑",
                "铁粉、稀盐酸",
                new string[] { "向稀盐酸中加入铁粉", "观察气泡与溶液颜色" },
                "铁粉溶解冒气泡，溶液由无色变为浅绿色（Fe²⁺ 的颜色），生成氢气。",
                "亚铁溶液易被氧化成黄色的铁盐，久置颜色会变。"));
            All.Add(L(c3, "锌与稀盐酸制氢气",
                "比较锌与铁和稀酸反应的快慢。",
                "Zn + 2HCl = ZnCl₂ + H₂↑",
                "锌粒、稀盐酸",
                new string[] { "向稀盐酸中加入锌粒", "与铁粉实验对比气泡速率" },
                "锌粒反应比铁粉更剧烈，说明锌比铁活泼，同为置换反应。",
                "粒状锌比粉末状反应慢，接触面积影响速率。"));

            string c4 = "第四章 离子检验与复分解反应";
            All.Add(L(c4, "氯离子的检验：硝酸银法",
                "掌握 Cl⁻ 的检验：加 AgNO₃ 生成不溶于稀硝酸的白色沉淀。",
                "AgNO₃ + NaCl = AgCl↓ + NaNO₃",
                "硝酸银溶液、氯化钠溶液、稀硝酸",
                new string[] { "向氯化钠溶液中滴加硝酸银溶液", "观察白色沉淀", "加稀硝酸，沉淀不溶解" },
                "立即出现白色沉淀，且不溶于稀硝酸——这是 Cl⁻ 的特征反应。",
                "碳酸银也是白色沉淀，但能溶于稀硝酸，必须加硝酸区分。"));
            All.Add(L(c4, "硫酸根的检验：氯化钡法",
                "掌握 SO₄²⁻ 的检验方法与干扰排除。",
                "H₂SO₄ + BaCl₂ = BaSO₄↓ + 2HCl",
                "稀硫酸、氯化钡溶液、稀硝酸",
                new string[] { "向稀硫酸中滴加氯化钡溶液", "观察白色沉淀", "加稀硝酸，沉淀不溶解" },
                "生成不溶于稀硝酸的白色沉淀 BaSO₄，是检验硫酸根的特征反应。",
                "先用盐酸酸化排除 CO₃²⁻、SO₃²⁻ 的干扰，再加 BaCl₂。"));
            All.Add(L(c4, "碳酸根的检验：加酸产气",
                "用稀盐酸与澄清石灰水两步检验 CO₃²⁻。",
                "Na₂CO₃ + 2HCl = 2NaCl + H₂O + CO₂↑",
                "碳酸钠溶液、稀盐酸、澄清石灰水",
                new string[] { "向碳酸钠溶液中加入稀盐酸", "观察气泡", "把气体通入澄清石灰水，观察浑浊" },
                "产生大量气泡，气体使澄清石灰水变浑浊，说明原溶液含碳酸根。",
                "碳酸氢钠也会产气，需结合其他现象判断。"));
            All.Add(L(c4, "碳酸钡与硫酸钡的区别",
                "理解「沉淀是否溶于酸」这一鉴别思路。",
                "BaCl₂ + Na₂CO₃ = BaCO₃↓ + 2NaCl（BaCO₃ 溶于酸）",
                "氯化钡溶液、碳酸钠溶液、稀盐酸",
                new string[] { "向碳酸钠溶液中加氯化钡，得到白色沉淀", "滴加稀盐酸，观察沉淀是否溶解并冒泡" },
                "碳酸钡是白色沉淀但能溶于盐酸并放出 CO₂；硫酸钡白色且不溶于酸，这就是两者鉴别的关键。",
                "两个都是白色沉淀，只看颜色无法区分，必须做酸溶实验。"));

            // 化学教材按上面的添加顺序绑定试剂组合（前 20 条为化学）
            string[] cids = new string[] {
                "hcl+naoh", "litmus+naoh", "naoh+phenol", "cao+h2o", "caoh2+na2co3", "cuso4+naoh",
                "caco3+hcl", "caco3+h2so4", "caoh2+na2co3", "h2o2+mno2", "zn+h2so4",
                "fe+cuso4", "zn+cuso4", "fe+hcl", "zn+hcl",
                "agno3+nacl", "h2so4+bacl2", "na2co3+hcl", "bacl2+na2co3"
            };
            for (int i = 0; i < cids.Length; i++) All[i].Chem = cids[i];

            // ================= 物理 =================
            string p1 = "第一章 力与运动";
            Lesson a;
            a = L(p1, "用单摆测重力加速度",
                "通过单摆周期公式反推当地重力加速度 g。",
                "T = 2π√(L/g)  ⟹  g = 4π²L / T²",
                "单摆（摆长可调）、秒表、刻度尺",
                new string[] { "设定摆长 L = 0.8 m，让摆角小于 5° 释放", "用秒表测 30 次全振动的时间，求平均周期 T", "代入 g = 4π²L/T² 计算" },
                "摆长越长周期越大；小角度下单摆近似简谐运动，测得的 g 接近 9.8 m/s²。",
                "摆角越大，周期越偏离理论值；记时从最低点开始误差最小。");
            a.PKeys = new string[] { "L", "G", "damp" }; a.PVals = new float[] { 0.8f, 9.8f, 0.02f }; a.Module = "pendulum";
            All.Add(a);

            a = L(p1, "摆长对周期的影响",
                "用控制变量法研究 T 与 L 的关系。",
                "T ∝ √L",
                "单摆、秒表",
                new string[] { "保持 g 不变，把摆长由 0.8 m 改为 1.6 m", "比较两种情况下的周期", "验证周期变为原来的 √2 ≈ 1.41 倍" },
                "摆长变为 4 倍时周期变为 2 倍——周期与摆长的平方根成正比。",
                "这是「单摆等时性」之外最重要的定量结论。");
            a.PKeys = new string[] { "L", "G", "damp" }; a.PVals = new float[] { 1.6f, 9.8f, 0.02f }; a.Module = "pendulum";
            All.Add(a);

            a = L(p1, "抛体运动：45° 射程最大",
                "研究抛射角对射程的影响。",
                "R = v₀²sin2θ / g",
                "抛体演示台、量角器",
                new string[] { "设定初速 v₀ = 30 m/s、抛射角 45°", "记录落点与射程", "改变角度重复，找出射程最大的角度" },
                "同一初速下 45° 射程最大，15° 与 75° 射程相同但轨迹高低不同。",
                "忽略空气阻力时射程完全由 v₀ 与 θ 决定。");
            a.PKeys = new string[] { "v0", "ang" }; a.PVals = new float[] { 30f, 45f }; a.Module = "projectile";
            All.Add(a);

            a = L(p1, "平抛运动：分运动独立性",
                "把平抛看成水平匀速 + 竖直自由落体。",
                "x = v₀t ,  y = ½gt²",
                "抛体演示台",
                new string[] { "把抛射角设为 0°，得到平抛", "观察轨迹上等时间间隔点的位置", "验证水平位移相等、竖直位移按 1:3:5 增大" },
                "平抛轨迹是一条抛物线；水平方向匀速、竖直方向自由落体，两个分运动互不影响。",
                "轨迹上亮点间隔 0.1 s，可用它读数。");
            a.PKeys = new string[] { "v0", "ang" }; a.PVals = new float[] { 20f, 0f }; a.Module = "projectile";
            All.Add(a);

            a = L(p1, "弹簧振子：周期与质量、劲度",
                "研究简谐运动周期与 m、k 的关系。",
                "T = 2π√(m/k)",
                "弹簧振子、砝码、秒表",
                new string[] { "取 m = 2 kg、k = 40 N/m 释放振子", "测量振动周期", "改变质量或劲度重复实验" },
                "质量增大周期变长，劲度增大周期变短，与振幅无关。",
                "能量条可看到动能与弹性势能的相互转化。");
            a.PKeys = new string[] { "m", "k", "A" }; a.PVals = new float[] { 2f, 40f, 0.18f }; a.Module = "spring";
            All.Add(a);

            a = L(p1, "碰撞中的动量守恒",
                "验证一维碰撞前后总动量守恒、动能是否守恒。",
                "m₁v₁ + m₂v₂ = m₁v₁′ + m₂v₂′",
                "气垫导轨、两辆小车、光电计时器",
                new string[] { "取 m₁ = 1 kg、m₂ = 2 kg，v₁ = 3 m/s、v₂ = −1 m/s", "记录碰后速度", "比较碰前碰后总动量与总动能" },
                "碰后总动量等于碰前总动量；弹性碰撞动能也守恒，完全非弹性碰撞动能减少。",
                "速度有方向，代入公式时注意正负号。");
            a.PKeys = new string[] { "cm1", "cm2", "cv1", "cv2" }; a.PVals = new float[] { 1f, 2f, 3f, -1f }; a.Module = "collision";
            All.Add(a);

            string p2 = "第二章 电与磁";
            a = L(p2, "探究欧姆定律（串联）",
                "用串联电路验证 I = U / R，理解分压。",
                "I = U / R总 ,  R总 = R₁ + R₂",
                "电源、开关、导线、两个定值电阻、电流表、电压表",
                new string[] { "接成串联电路，U = 6 V、R₁ = 10 Ω、R₂ = 20 Ω", "读出电流 I 与各电阻两端电压", "改变 R₂ 观察电流变化" },
                "串联电流处处相等，电压按电阻比例分配，总电阻变大则电流变小。",
                "灯泡亮度随功率 P = I²R 变化，可用来直观比较电流。");
            a.PKeys = new string[] { "U", "R1", "R2" }; a.PVals = new float[] { 6f, 10f, 20f }; a.Module = "circuit"; a.PMode = "series";
            All.Add(a);

            a = L(p2, "并联电路的分流作用",
                "研究并联电路电压相同、电流按电阻反比分配。",
                "1/R总 = 1/R₁ + 1/R₂ ,  I₁R₁ = I₂R₂",
                "电源、开关、两个定值电阻、电流表",
                new string[] { "接成并联电路，U = 6 V、R₁ = 10 Ω、R₂ = 20 Ω", "分别测量两条支路电流", "验证 I₁/I₂ = R₂/R₁" },
                "并联各支路电压相同，电阻小的支路电流大；总电阻小于任一支路电阻。",
                "并联是家庭电路的连接方式，用电器互不影响。");
            a.PKeys = new string[] { "U", "R1", "R2" }; a.PVals = new float[] { 6f, 10f, 20f }; a.Module = "circuit"; a.PMode = "parallel";
            All.Add(a);

            a = L(p2, "洛伦兹力与圆周运动半径",
                "研究带电粒子在磁场中的半径 r = mv/(qB)。",
                "r = mv / (qB) ,  T = 2πm / (qB)",
                "磁场演示台、可调速度与磁感应强度",
                new string[] { "取 v = 2.0、B = 0.20，观察圆周半径", "增大 B，观察半径变化", "比较正负电荷的偏转方向" },
                "磁感应强度越大半径越小，周期与速度无关；正负电荷偏转方向相反。",
                "可用左手定则判断洛伦兹力方向（正电荷）。");
            a.PKeys = new string[] { "lv", "lb" }; a.PVals = new float[] { 2f, 0.2f }; a.Module = "lorentz";
            All.Add(a);

            string p3 = "第三章 光与波";
            a = L(p3, "凸透镜成像：u > 2f 缩小实像",
                "掌握凸透镜成像规律的第一种情况。",
                "1/u + 1/v = 1/f",
                "凸透镜（f = 15 cm）、光屏、蜡烛",
                new string[] { "取 f = 15 cm，物距 u = 40 cm（大于 2f）", "移动光屏找到清晰像", "记录像距与像的大小" },
                "成倒立、缩小的实像，像距 f < v < 2f——照相机就是这个原理。",
                "三条特殊光线作图可快速判断像的位置与大小。");
            a.PKeys = new string[] { "lf", "lu" }; a.PVals = new float[] { 15f, 40f }; a.Module = "lens";
            All.Add(a);

            a = L(p3, "凸透镜成像：f < u < 2f 放大实像",
                "掌握投影仪原理对应的成像情况。",
                "1/u + 1/v = 1/f",
                "凸透镜（f = 15 cm）、光屏、蜡烛",
                new string[] { "取 u = 22 cm（介于 f 与 2f 之间）", "移动光屏得到清晰的像", "观察像的倒正与大小" },
                "成倒立、放大的实像，像距 v > 2f——投影仪、幻灯机就是这个原理。",
                "物距越小（越接近 f），像越大、像距越远。");
            a.PKeys = new string[] { "lf", "lu" }; a.PVals = new float[] { 15f, 22f }; a.Module = "lens";
            All.Add(a);

            a = L(p3, "凸透镜成像：u < f 放大虚像",
                "理解放大镜的成像条件。",
                "u < f 时不成实像，成正立放大虚像",
                "凸透镜（f = 15 cm）、蜡烛",
                new string[] { "取 u = 10 cm（小于 f）", "从透镜另一侧观察（光屏上找不到像）", "与 u > f 的情况对比" },
                "光屏上始终得不到像，透过透镜看到正立、放大的虚像——放大镜原理。",
                "虚像不能用光屏承接，这是实像与虚像的本质区别。");
            a.PKeys = new string[] { "lf", "lu" }; a.PVals = new float[] { 15f, 10f }; a.Module = "lens";
            All.Add(a);

            a = L(p3, "机械波：波长、频率与波速",
                "观察波的传播，理解 v = λf。",
                "v = λf ,  y = A·sin(ωt − kx)",
                "波形演示台、可调振幅/波长/频率",
                new string[] { "设振幅 26、波长 120、频率 1.0 Hz", "观察波峰向前平移", "改变频率，比较波速变化" },
                "介质中各质点只在平衡位置附近上下振动，波形整体向前传播；波速由介质决定，v = λf。",
                "质点不随波迁移，迁移的是振动形式和能量。");
            a.PKeys = new string[] { "wa", "wl", "wf" }; a.PVals = new float[] { 26f, 120f, 1f }; a.Module = "wave";
            All.Add(a);
        }

        // 当前 exe 该显示的教材（化学版只放化学，物理版只放物理）
        public static List<int> Visible()
        {
            List<int> r = new List<int>();
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].IsChem && Build.Mode == "phys") continue;
                if (!All[i].IsChem && Build.Mode == "chem") continue;
                r.Add(i);
            }
            return r;
        }
    }

    // 教材页（顶栏「教材」或 L 键）
    public partial class LabForm
    {
        bool bookOpen = false;
        int bookSel = 0, bookListScroll = 0, bookTextScroll = 0;
        List<int> bookVis = new List<int>();
        RectangleF[] bookRowR = new RectangleF[64];
        int[] bookRowIdx = new int[64];
        int bookRowN = 0;
        RectangleF BookBtnR, BookCloseR, bookListR, bookTextR;
        int bookTextMax;

        public bool BookOpen { get { return bookOpen; } }

        public void ToggleBook()
        {
            bookOpen = !bookOpen;
            if (bookOpen)
            {
                bookVis = TextBook.Visible();
                if (bookVis.Count == 0) bookOpen = false;
                bookSel = 0; bookListScroll = 0; bookTextScroll = 0;
            }
            Invalidate();
        }

        void DrawBookTab(Graphics g, RectangleF r)
        {
            bool hover = r.Contains(mouse);
            if (bookOpen)
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.C(87, 227, 208), Theme.C(62, 198, 180), 45f))
                    g.FillPath(b, p);
                Gfx.TxtC(g, "教材", Theme.F13B, Theme.C(4, 18, 15), r.X + r.Width / 2f, r.Y + 11);
            }
            else
            {
                using (GraphicsPath p = Gfx.Round(r, 9))
                {
                    using (SolidBrush b = new SolidBrush(Theme.CA(hover ? 30 : 16, 255, 255, 255))) g.FillPath(b, p);
                    using (Pen pen = new Pen(Theme.CA(hover ? 120 : 46, 125, 240, 224), 1f)) g.DrawPath(pen, p);
                }
                Gfx.TxtC(g, "教材", Theme.F13, hover ? Theme.Text : Theme.Dim2, r.X + r.Width / 2f, r.Y + 11);
            }
            AddHit(r, "book|toggle");
        }

        void DrawBook(Graphics g)
        {
            bookVis = TextBook.Visible();
            if (bookSel >= bookVis.Count) bookSel = bookVis.Count - 1;
            if (bookSel < 0) bookSel = 0;

            bookListR = new RectangleF(24, 88, 376, H - 112);
            bookTextR = new RectangleF(416, 88, W - 440, H - 112);
            Panel(g, bookListR);
            Panel(g, bookTextR);

            // ---------- 左：目录 ----------
            Gfx.Txt(g, "实验教材", Theme.F17B, Theme.Text, bookListR.X + 18, bookListR.Y + 16);
            Gfx.Txt(g, bookVis.Count + " 个实验 · 点一条看讲义", Theme.F9, Theme.Dim, bookListR.X + 18, bookListR.Y + 44);

            float ly = bookListR.Y + 74;
            float listBottom = bookListR.Bottom - 42;
            float rowH = 34;
            bookRowN = 0;
            string lastChap = "";
            int drawn = 0;
            // 先算总高度以便限制滚动
            float total = 0;
            lastChap = "";
            for (int i = 0; i < bookVis.Count; i++)
            {
                Lesson l = TextBook.All[bookVis[i]];
                if (l.Chap != lastChap) { total += 30; lastChap = l.Chap; }
                total += rowH;
            }
            float maxScroll = Math.Max(0, total - (listBottom - ly));
            if (bookListScroll > maxScroll) bookListScroll = (int)maxScroll;
            if (bookListScroll < 0) bookListScroll = 0;

            GraphicsState st = g.Save();
            g.SetClip(new RectangleF(bookListR.X + 8, ly - 4, bookListR.Width - 16, listBottom - ly + 8));
            float y = ly - bookListScroll;
            lastChap = "";
            for (int i = 0; i < bookVis.Count; i++)
            {
                Lesson l = TextBook.All[bookVis[i]];
                if (l.Chap != lastChap)
                {
                    lastChap = l.Chap;
                    Gfx.Txt(g, l.Chap, Theme.F10, Theme.Dim, bookListR.X + 20, y + 6);
                    y += 30;
                }
                RectangleF row = new RectangleF(bookListR.X + 12, y, bookListR.Width - 24, 30);
                bool sel = i == bookSel;
                bool hov = row.Contains(mouse);
                if (sel || hov)
                {
                    using (GraphicsPath p = Gfx.Round(row, 8))
                    {
                        if (sel)
                        {
                            using (LinearGradientBrush b = new LinearGradientBrush(row, Theme.CA(40, 69, 214, 196), Theme.CA(10, 69, 214, 196), LinearGradientMode.Horizontal))
                                g.FillPath(b, p);
                        }
                        else
                        {
                            using (SolidBrush b = new SolidBrush(Theme.CA(20, 255, 255, 255))) g.FillPath(b, p);
                        }
                    }
                    if (sel)
                        using (Pen pen = new Pen(Theme.C(69, 214, 196), 2.4f))
                            g.DrawLine(pen, row.X + 2, row.Y + 7, row.X + 2, row.Bottom - 7);
                }
                Gfx.Txt(g, (i + 1).ToString("00"), Theme.M11, sel ? Theme.C(125, 240, 224) : Theme.Dim, row.X + 12, row.Y + 6);
                Gfx.TxtEllipsis(g, l.Name, sel ? Theme.F12B : Theme.F12, sel ? Theme.Text : Theme.C(205, 214, 230), new RectangleF(row.X + 44, row.Y + 5, row.Width - 56, 20));
                bookRowR[bookRowN] = row;
                bookRowIdx[bookRowN] = i;
                bookRowN++;
                drawn++;
                y += rowH;
            }
            g.Restore(st);

            if (maxScroll > 0)
            {
                using (LinearGradientBrush fade = new LinearGradientBrush(
                    new RectangleF(bookListR.X + 8, listBottom - 26, bookListR.Width - 16, 30),
                    Color.FromArgb(0, Theme.BgBottom), Color.FromArgb(255, Theme.BgBottom), LinearGradientMode.Vertical))
                    g.FillRectangle(fade, bookListR.X + 8, listBottom - 26, bookListR.Width - 16, 30);
                float th = (listBottom - ly) * ((listBottom - ly) / total);
                float tTop = ly + (listBottom - ly - th) * (bookListScroll / maxScroll);
                using (SolidBrush b = new SolidBrush(Theme.CA(40, 255, 255, 255)))
                    Gfx.FillRound(g, b, new RectangleF(bookListR.Right - 10, tTop, 4, Math.Max(24, th)), 2f);
            }
            if (drawn == 0) Gfx.Txt(g, "这里还没有教材", Theme.F12, Theme.Dim, bookListR.X + 20, ly);

            // ---------- 右：讲义 ----------
            Lesson les = TextBook.All[bookVis[bookSel]];
            Gfx.Txt(g, les.Name, Theme.F20B, Theme.Text, bookTextR.X + 26, bookTextR.Y + 18);
            Gfx.TxtR(g, les.Chap + "  ·  " + (les.IsChem ? "化学实验" : "物理实验"), Theme.F10, Theme.Dim, bookTextR.Right - 26, bookTextR.Y + 26);
            using (Pen pen = new Pen(Theme.CA(16, 255, 255, 255)))
                g.DrawLine(pen, bookTextR.X + 24, bookTextR.Y + 56, bookTextR.Right - 24, bookTextR.Y + 56);

            float tx = bookTextR.X + 26;
            float tw = bookTextR.Width - 52;
            float top = bookTextR.Y + 70;
            float bottom = bookTextR.Bottom - 76;

            // 先整体测量高度，再按滚动量绘制
            float need = 0;
            need += SecH(g, "实验目的", les.Aim, tw) + 12;
            need += SecH(g, "原理 / 公式", les.Law, tw) + 12;
            need += SecH(g, "实验器材", les.Tools, tw) + 12;
            need += 26 + les.Steps.Count * 22 + 10;
            need += SecH(g, "现象与结论", les.Result, tw) + 12;
            need += SecH(g, "注意", les.Tip, tw) + 8;
            bookTextMax = (int)Math.Max(0, need - (bottom - top));
            if (bookTextScroll > bookTextMax) bookTextScroll = bookTextMax;
            if (bookTextScroll < 0) bookTextScroll = 0;

            st = g.Save();
            g.SetClip(new RectangleF(bookTextR.X + 8, top - 6, bookTextR.Width - 16, bottom - top + 12));
            float by = top - bookTextScroll;
            by = Sec(g, "实验目的", les.Aim, tx, by, tw);
            by = Sec(g, "原理 / 公式", les.Law, tx, by, tw);
            by = Sec(g, "实验器材", les.Tools, tx, by, tw);

            Gfx.Txt(g, "实验步骤", Theme.F13B, Theme.C(125, 240, 224), tx, by);
            by += 26;
            string[] num = new string[] { "①", "②", "③", "④", "⑤", "⑥" };
            for (int i = 0; i < les.Steps.Count; i++)
            {
                Gfx.Txt(g, num[i % 6] + " " + les.Steps[i], Theme.F12, Theme.C(214, 226, 239), tx + 4, by);
                by += 22;
            }
            by += 10;
            by = Sec(g, "现象与结论", les.Result, tx, by, tw);
            by = Sec(g, "注意", les.Tip, tx, by, tw);
            g.Restore(st);

            if (bookTextMax > 0)
            {
                float rh = bottom - top;
                float th = rh * (rh / need);
                float tTop = top + (rh - th) * (bookTextScroll / (float)bookTextMax);
                using (SolidBrush b = new SolidBrush(Theme.CA(40, 255, 255, 255)))
                    Gfx.FillRound(g, b, new RectangleF(bookTextR.Right - 10, tTop, 4, Math.Max(24, th)), 2f);
            }

            // 底部按钮
            Gfx.Txt(g, "— 共 " + les.Steps.Count + " 步 · 点「载入到实验台」自动摆好" + (les.IsChem ? "试剂" : "参数") + " —", Theme.F9, Theme.Dim, tx, bookTextR.Bottom - 46);
            BookBtnR = new RectangleF(bookTextR.Right - 26 - 216, bookTextR.Bottom - 62, 216, 46);
            BookCloseR = new RectangleF(BookBtnR.X - 132, bookTextR.Bottom - 62, 118, 46);
            GhostButton(g, BookBtnR, "载入到实验台", BookBtnR.Contains(mouse), true, Theme.F13B);
            GhostButton(g, BookCloseR, "关掉教材", BookCloseR.Contains(mouse), false, Theme.F13);
            AddHit(BookBtnR, "book|load");
            AddHit(BookCloseR, "book|close");
            Gfx.Txt(g, "滚轮翻看正文 · ↑↓ 切换实验 · L 关掉", Theme.F9, Theme.Dim, bookListR.X + 20, bookListR.Bottom - 30);
        }

        float SecH(Graphics g, string title, string body, float w)
        {
            float h = 26 + Math.Max(20, Gfx.WrapHeight(g, body, Theme.F12, w));
            return h;
        }

        float Sec(Graphics g, string title, string body, float x, float y, float w)
        {
            Gfx.Txt(g, title, Theme.F13B, Theme.C(125, 240, 224), x, y);
            y += 26;
            Gfx.Wrap(g, body, Theme.F12, Theme.C(214, 226, 239), x, y, w, 8);
            float h = Math.Max(20, Gfx.WrapHeight(g, body, Theme.F12, w));
            return y + h + 12;
        }

        bool BookMouseDown(Point p)
        {
            if (!bookOpen) return false;
            if (BookBtnR.Contains(p)) { LoadLesson(); return true; }
            if (BookCloseR.Contains(p)) { bookOpen = false; Invalidate(); return true; }
            for (int i = 0; i < bookRowN; i++)
            {
                if (bookRowR[i].Contains(p))
                {
                    bookSel = bookRowIdx[i];
                    bookTextScroll = 0;
                    Invalidate();
                    return true;
                }
            }
            return true;    // 教材页内的空白点击不再穿透到实验台
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (bookOpen)
            {
                if (bookTextR.Contains(e.Location) && !bookListR.Contains(e.Location))
                    bookTextScroll -= e.Delta / 3;
                else
                    bookListScroll -= e.Delta / 4;
                if (bookTextScroll < 0) bookTextScroll = 0;
                if (bookListScroll < 0) bookListScroll = 0;
                Invalidate();
                return;
            }
            base.OnMouseWheel(e);
        }

        public void LoadLesson()        {
            if (bookVis.Count == 0) return;
            Lesson l = TextBook.All[bookVis[bookSel]];
            BenchOn = false;
            bookOpen = false;
            if (l.IsChem)
            {
                View = "chem";
                Chem.Wash();
                string[] ids = l.Chem.Split('+');
                for (int i = 0; i < ids.Length; i++)
                {
                    string id = ids[i].Trim();
                    if (id.Length > 0) Chem.Add(id);
                }
            }
            else
            {
                View = "phys";
                SetModule(l.Module);
                if (l.PMode.Length > 0) Phys.Mode = l.PMode;
                for (int i = 0; i < l.PKeys.Length && i < l.PVals.Length; i++)
                    Phys.SetParam(l.PKeys[i], l.PVals[i]);
                if (l.Module == "collision") Phys.ResetCollision();
                Phys.Running = true;
            }
            Invalidate();
        }
    }
}
