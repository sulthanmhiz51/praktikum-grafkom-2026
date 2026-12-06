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

if not exist "bin\Tests" mkdir "bin\Tests"

echo Building Praktikum2Tests.exe with .NET Framework 4.5 csc.exe (C# 5.0)...
"%CSC%" /nologo /langversion:5 /target:exe /optimize+ /warn:4 ^
    /out:bin\Tests\Praktikum2Tests.exe ^
    /r:System.dll ^
    /r:System.Core.dll ^
    Core\PrimitiveAlgorithms.cs Tests\TestRunner.cs

if errorlevel 1 (
    echo [FAILED] Kompilasi test gagal.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo Running Praktikum2Tests.exe...
bin\Tests\Praktikum2Tests.exe --no-pause

if errorlevel 1 (
    echo [FAILED] Ada pengujian yang gagal.
    if "%NO_PAUSE%"=="0" pause
    exit /b 1
)

echo [OK] Semua pengujian Praktikum 2 berhasil.
endlocal
