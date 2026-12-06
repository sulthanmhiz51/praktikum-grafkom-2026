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

if not exist "bin\Tests" mkdir "bin\Tests"

echo Building TacticsBoardTests.exe with .NET Framework 4.5 csc.exe (C# 5.0)...
"%CSC%" /nologo /langversion:5 /target:exe /optimize+ /warn:4 ^
    /out:bin\Tests\TacticsBoardTests.exe ^
    /r:System.dll ^
    /r:System.Core.dll ^
    Core\GeometryTypes.cs ^
    Core\MatrixMath.cs ^
    Core\Transform2D.cs ^
    Core\BresenhamLine.cs ^
    Core\BresenhamCircle.cs ^
    Core\CohenSutherlandClipper.cs ^
    Core\ViewportMapper.cs ^
    Tests\TestRunner.cs

if errorlevel 1 (
    echo [FAILED] Test compilation failed.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo Running TacticsBoardTests.exe...
bin\Tests\TacticsBoardTests.exe --no-pause

if errorlevel 1 (
    echo [FAILED] One or more tests failed.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo [OK] All TacticsBoard Core tests passed.
endlocal
