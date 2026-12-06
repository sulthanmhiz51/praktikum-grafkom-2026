@echo off
setlocal

set "NO_PAUSE=0"
if /i "%~1"=="--no-pause" set "NO_PAUSE=1"

set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)
if not exist "%CSC%" (
    echo [ERROR] csc.exe ^(.NET Framework 4.5^) not found under %SystemRoot%\Microsoft.NET\
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

if not exist "bin\Release" mkdir "bin\Release"

echo Building TacticsBoard.exe with .NET Framework 4.5 csc.exe (C# 5.0)...
"%CSC%" /nologo /langversion:5 /target:winexe /optimize+ /warn:4 ^
    /out:bin\Release\TacticsBoard.exe ^
    /r:System.dll ^
    /r:System.Core.dll ^
    /r:System.Drawing.dll ^
    /r:System.Windows.Forms.dll ^
    Core\GeometryTypes.cs ^
    Core\MatrixMath.cs ^
    Core\Transform2D.cs ^
    Core\BresenhamLine.cs ^
    Core\BresenhamCircle.cs ^
    Core\CohenSutherlandClipper.cs ^
    Core\ViewportMapper.cs ^
    UI\PixelBuffer.cs ^
    UI\CanvasPanel.cs ^
    UI\TacticsState.cs ^
    UI\PlayAnimator.cs ^
    UI\FormationPresets.cs ^
    UI\PitchRenderer.cs ^
    UI\ZoomViewportRenderer.cs ^
    UI\MainForm.cs ^
    UI\Program.cs

if errorlevel 1 (
    echo [FAILED] Build TacticsBoard.exe failed.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo [OK] Build succeeded: bin\Release\TacticsBoard.exe
endlocal
