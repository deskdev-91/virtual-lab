# 虚拟化学实验室 · Virtual Chemistry Lab

C# WinForms + GDI+ 全自绘的虚拟化学实验台，纯本地单文件 exe：不用浏览器内核、不联网、不写注册表。

当前版本：**v1.5.0**

## 功能
- **15 种内置试剂**：H₂O、HCl、NaOH、CuSO₄、NaCl、AgNO₃、Na₂CO₃、Ca(OH)₂、H₂O₂、石蕊、酚酞、Fe、Zn、MnO₂、CaO
- **19 组反应方程式**：点击左侧试剂即加入 250 mL 烧杯，同种试剂只能加一次
- **自建实验（V1.2 新增）**：编辑器里填名称 / 化学式 / 颜色 / 液固，选一个可与它混合的试剂，勾选「生成沉淀 / 产生气泡 / 明显放热」，保存后立刻出现在试剂架，可像内置试剂一样混合并演出反应
- 溶液按加入顺序与颜色亮度混合，透明度自适应，液面有弯月面与刻度
- 实时读数：温度、pH、液位 mL、杯内溶质；指示剂变色；放热后自然回落到 24 ℃；气体反应冒泡
- 搅拌、清洗烧杯、一键实验演示；右侧实验记录逐条记录现象与方程式
- **仪器工具栏（V1.2.1 新增）**：酒精灯加热蒸发、过滤（滤纸残渣）、天平称量
- **空白实验台（V1.3 新增 · V1.4 扩到 47 件）**：顶栏「空白实验台」或按 B 键，五个页签（玻璃 / 加热 / 测量 / 力电 / 自建），47 件器材自由摆放；酒精灯 / 秒表 / 天平 / 温度计可实际使用；「＋ 自建器材」可自己起名、选外形、选颜色，存 `data/bench-kit.txt`；布局存 `data/bench.txt`
- **界面库（V1.5 新增）**：顶栏「界面库」或按 U（Esc 关闭），7 套 UI 点卡片当场加载、立即生效不重启；「保存为默认」存 `data/ui.txt`；另有 Fluent 浅灰 / Ant 纯白 / 羊皮纸暖白三套浅色界面
- 自建内容存于程序目录 `data/chem.txt`，下次打开仍在

![主界面](preview/01-化学实验台.png)

## 运行
双击 `虚拟化学实验室.exe`（Windows 7+，系统自带 .NET Framework 4.x 即可），或双击 `1-编译并运行-化学版.bat` 先重编再启动。
快捷键：`空格` 暂停、`R` 复位、`Esc` 退出；窗口自适应缩放（最小 1180×800）。

## 编译
```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /codepage:65001 ^
  /optimize+ /define:CHEM_ONLY /win32icon:app.ico /out:虚拟化学实验室.exe ^
  src\Ui.cs src\Chem.cs src\Physics.cs src\PhysicsExtra.cs src\Custom.cs
```

## 目录
```
src\Ui.cs            界面框架、主题、控件与绘图工具、入口（含 --shot 离屏自检）
src\Chem.cs          化学实验台：试剂、反应、溶液与气泡渲染
src\Custom.cs        自建试剂 / 自建反应 的编辑器与 data\ 持久化
src\Physics*.cs      物理模块源码（共用 Ui.cs，加 /define:CHEM_ONLY 时不参与界面）
preview\             界面效果图
```
