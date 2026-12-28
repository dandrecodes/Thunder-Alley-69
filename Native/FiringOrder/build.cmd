@echo off
setlocal
rem Build with the static runtime so the game needs no separate VC++ install.
if "%VSCMD_ARG_TGT_ARCH%"=="x64" goto compile
set "vswhere=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%vswhere%" goto missing
for /f "tokens=*" %%i in ('"%vswhere%" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath') do set "vs=%%i"
if not defined vs goto missing
call "%vs%\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
:compile
cl.exe /nologo /std:c++17 /O2 /EHsc /utf-8 /MT /LD /Fo"%~dp1Bridge.obj" "%~dp0Bridge.cpp" /link /OUT:"%~f1" /NOIMPLIB /NOEXP
exit /b %errorlevel%
:missing
echo Firing Order requires Visual Studio Build Tools with Desktop development with C++.
exit /b 1
