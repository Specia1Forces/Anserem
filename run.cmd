@echo off
setlocal
cd /d "%~dp0"
set "DOTNET=dotnet"
if exist "%USERPROFILE%\.dotnet\dotnet.exe" set "DOTNET=%USERPROFILE%\.dotnet\dotnet.exe"
set "APP=Anserem\bin\Release\net8.0\Anserem.dll"
"%DOTNET%" build Anserem\Anserem.csproj -c Release --nologo -v:q
if errorlevel 1 exit /b 1
"%DOTNET%" "%APP%"
