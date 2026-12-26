# 虚拟物理实验室 · Virtual Physics Lab

当前版本：**V1.3.0**

C# WinForms + GDI+ 全自绘的虚拟物理实验室，**8 个实验模块**按真实公式数值积分，
纯本地单文件 exe：不用浏览器内核、不联网、不写注册表。

## 模块
| # | 模块 | 物理模型 | 可调参数 |
|---|---|---|---|
| 1 | 单摆 | θ″ = −(g/L)sinθ − bθ′，大摆角周期非线性偏离 | 摆长 L、重力加速度 g、阻尼 b |
| 2 | 抛体运动 | 含空气阻力的一阶积分，落地判停并标 R、H | v₀、抛射角 θ、g、阻力 |
| 3 | 弹簧振子 | 动能 / 弹性势能 / 总能量实时对比，阻尼衰减 | 质量 m、劲度 k、阻尼 |
| 4 | 电路实验 | 串并联等效电阻、支路电流、功率与灯泡亮度 | 电压 U、R₁、R₂、串/并 |
| 5 | 凸透镜成像 | 1/u + 1/v = 1/f，三条特殊光线，实像/虚像 | 焦距 f、物距 u、物高 h |
| 6 | 机械波 | y = A·sin(ωt − kx) 行波 + 质点 y–t 振动图 | 振幅 A、波长 λ、频率 f |
| 7 | 洛伦兹力 | r = mv/(qB)、T = 2πm/(qB)，v 与 F 矢量指向圆心 | 速度 v、磁场 B、电荷正负 |
| 8 | 碰撞实验 | 动量守恒求解碰后速度，弹性/完全非弹性与动能损失 | m₁、m₂、v₁、v₂、类型 |

## 我的实验（V1.2 新增）
调好一套滑块 → 左栏「★ 我的实验」→ 起名 → 「保存当前参数」，这条实验（模块 + 全部参数）
就存进 `data/phys.txt`；以后点列表里的任意一条即可整套载入，也可逐条删除。

![我的实验](preview/14-我的实验保存与载入.png)

## 运行
双击 `虚拟物理实验室.exe`（Windows 7+，系统自带 .NET Framework 4.x 即可），或双击 `2-编译并运行-物理版.bat`。
`空格` 暂停/继续、`R` 复位、`Esc` 退出；窗口自适应缩放（最小 1180×800）。

## 编译
```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /codepage:65001 ^
  /optimize+ /define:PHYS_ONLY /win32icon:app.ico /out:虚拟物理实验室.exe ^
  src\Ui.cs src\Chem.cs src\Physics.cs src\PhysicsExtra.cs src\Custom.cs
```

## 目录
```
src\Ui.cs            界面框架、主题、滑块与绘图工具、入口（含 --shot 离屏自检）
src\Physics.cs       模块 1–4：单摆 / 抛体 / 弹簧 / 电路
src\PhysicsExtra.cs  模块 5–8：凸透镜 / 机械波 / 洛伦兹力 / 碰撞
src\Custom.cs        我的实验：参数快照、载入、data\ 持久化
src\Chem.cs          化学模块源码（共用 Ui.cs，加 /define:PHYS_ONLY 时不参与界面）
preview\             8 个模块与编辑器效果图
```
- **空白实验台（V1.3.0 新增）**：顶栏「空白实验台」或按 B 键，20 件器材自由摆放、酒精灯 / 秒表 / 天平 / 温度计可实际使用，布局存 `data/bench.txt`