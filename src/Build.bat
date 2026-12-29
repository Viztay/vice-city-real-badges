@echo off
setlocal EnableExtensions DisableDelayedExpansion
rem Optional developer build. Local environment changes end with this script.
set "LIB="
set "LIBPATH="
set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo The Microsoft .NET Framework 4 compiler is missing.
    exit /b 1
)
pushd "%~dp0" || exit /b 1
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /debug- /warn:4 /warnaserror+ /win32icon:Badge.ico /out:"..\Vice City Real Badges.exe" /reference:System.dll,System.Core.dll,System.IO.Compression.dll,System.Data.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Web.Extensions.dll Textures.cs Ports.cs Setup.cs Studio.cs Window.cs ViseManager.cs Updates.cs Program.cs
set "RESULT=%ERRORLEVEL%"
popd
exit /b %RESULT%
