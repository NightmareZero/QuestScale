@echo off
setlocal
set "BUILD_CONFIG=%~1"
if not defined BUILD_CONFIG set "BUILD_CONFIG=Release"
set "DOTNET=dotnet"
if exist "%USERPROFILE%\.dotnet-sdk10\dotnet.exe" set "DOTNET=%USERPROFILE%\.dotnet-sdk10\dotnet.exe"
"%DOTNET%" build "%~dp0..\1.7\mod.csproj" -c "%BUILD_CONFIG%"
exit /b %errorlevel%
