# 虚拟实验室 · Virtual Lab

C# WinForms + GDI+ 全自绘的虚拟实验室，**一套源码编译出两个独立 exe**：化学实验台与物理实验台。纯本地、不联网、不写注册表，Windows 自带 .NET Framework 4.x 即可运行。

当前版本：**V1.2.1**

| | 化学版 | 物理版 |
|---|---|---|
| 产物 | `虚拟化学实验室.exe` | `虚拟物理实验室.exe` |
| 源码 | [`虚拟化学实验室/`](虚拟化学实验室/) | [`虚拟物理实验室/`](虚拟物理实验室/) |
| 编译开关 | `/define:CHEM_ONLY` | 无（物理全量） |
| 说明 | [README](虚拟化学实验室/README.md) | [README](虚拟物理实验室/README.md) |
| 直接下载 | [zip](虚拟化学实验室.zip) | [zip](虚拟物理实验室.zip) |

## 化学实验台

- **15 种内置试剂**：H₂O、HCl、NaOH、CuSO₄、NaCl、AgNO₃、Na₂CO₃、Ca(OH)₂、H₂O₂、石蕊、酚酞、Fe、Zn、MnO₂、CaO
- **19 组反应方程式**：点试剂即加入 250 mL 烧杯，同种试剂只能加一次
- **自建实验（V1.2 新增）**：填名称 / 化学式 / 颜色 / 液固，选一个可混合的试剂，勾选「生成沉淀 / 产生气泡 / 明显放热」，保存后立刻可像内置试剂一样混合并演出反应
- 溶液按加入顺序与颜色亮度混合、透明度自适应，液面有弯月面与刻度
- 实时读数：温度、pH、液位 mL、杯内溶质；指示剂变色；放热后自然回落到 24 ℃；气体反应冒泡
- 搅拌、清洗烧杯、一键实验演示；右侧实验记录逐条记录现象与方程式

![化学实验台](虚拟化学实验室/preview/01-化学实验台.png)

## 物理实验台

- **单摆、抛体运动、弹簧振子、并联电路、凸透镜成像、机械波、洛伦兹力、碰撞实验** 等实验场景
- 全套仪器与工具排，参数面板可拖拽调节后实时重算
- 「我的实验」可保存与载入

![物理实验台](虚拟物理实验室/preview/06-物理-单摆.png)

<table>
<tr>
<td><img src="虚拟化学实验室/preview/04-自建试剂与自建反应.png" width="420"></td>
<td><img src="虚拟物理实验室/preview/10-物理-凸透镜成像.png" width="420"></td>
</tr>
</table>

## 目录

```
虚拟化学实验室/     化学版：exe、src/、preview/、使用说明.txt、一键编译运行 bat
虚拟物理实验室/     物理版：同上（共用同一套 src）
虚拟化学实验室.zip  化学版整包
虚拟物理实验室.zip  物理版整包
```

两版 `src` 内容一致（Ui.cs / Chem.cs / Physics.cs / PhysicsExtra.cs / Custom.cs / Tools.cs），靠编译开关裁剪界面模块。

## 编译

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /codepage:65001 ^
  /optimize+ /define:CHEM_ONLY /win32icon:app.ico /out:虚拟化学实验室.exe ^
  src\Ui.cs src\Chem.cs src\Physics.cs src\PhysicsExtra.cs src\Custom.cs
```

去掉 `/define:CHEM_ONLY` 并把 `Tools.cs` 加进去即为物理版，或直接双击各目录下的一键编译 bat。

## 说明

- 仅支持 Windows。
- 实验现象为教学演示简化模型，不用于真实实验计算。

MIT License
