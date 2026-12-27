@echo off
chcp 936 >nul
cd /d "%~dp0"
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
echo ���ڱ��� ��������ʵ���� ...
"%CSC%" /nologo /target:winexe /codepage:65001 /optimize+ /define:PHYS_ONLY /win32icon:"app.ico" /out:"��������ʵ����.exe" "src\Ui.cs" "src\Chem.cs" "src\Physics.cs" "src\PhysicsExtra.cs" "src\Custom.cs" "src\Tools.cs" "src\Bench.cs" "src\Skin.cs" "src\SkinUi.cs" "src\Textbook.cs"
if errorlevel 1 ( echo. & echo ����ʧ�ܣ��������ı����������� & pause & exit /b 1 )
echo. & echo ����ɹ�����������?...
start "" "��������ʵ����.exe"
timeout /t 2 >nul