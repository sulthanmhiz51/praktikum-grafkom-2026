@echo off
setlocal

set "NO_PAUSE=0"
if /i "%~1"=="--no-pause" set "NO_PAUSE=1"

set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)
if not exist "%CSC%" (
    echo [ERROR] csc.exe ^(.NET Framework 4.5^) tidak ditemukan di %SystemRoot%\Microsoft.NET\
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

if not exist "bin\Release" mkdir "bin\Release"

echo Building Praktikum1.exe with .NET Framework 4.5 csc.exe (C# 5.0)...
"%CSC%" /nologo /langversion:5 /target:winexe /optimize+ /warn:4 ^
    /out:bin\Release\Praktikum1.exe ^
    /r:System.dll ^
    /r:System.Core.dll ^
    /r:System.Drawing.dll ^
    /r:System.Windows.Forms.dll ^
    DoubleBufferedPanel.cs GdiRenderer.cs MainForm.cs Program.cs

if errorlevel 1 (
    echo [FAILED] Build Praktikum1 gagal.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo [OK] Build sukses: bin\Release\Praktikum1.exe
endlocal
