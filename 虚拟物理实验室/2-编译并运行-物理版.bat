@echo off
chcp 936 >nul
cd /d "%~dp0"
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
echo 正在编译 虚拟物理实验室 ...
"%CSC%" /nologo /target:winexe /codepage:65001 /optimize+ /define:PHYS_ONLY /win32icon:"app.ico" /out:"虚拟物理实验室.exe" "src\Ui.cs" "src\Chem.cs" "src\Physics.cs" "src\PhysicsExtra.cs" "src\Custom.cs" "src\Tools.cs"
if errorlevel 1 ( echo. & echo 编译失败，请把上面的报错发给助手 & pause & exit /b 1 )
echo. & echo 编译成功，正在启动 ...
start "" "虚拟物理实验室.exe"
timeout /t 2 >nul