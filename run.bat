@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
  echo Install .NET 8 SDK first: https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
set ASPNETCORE_ENVIRONMENT=Development
dotnet run --project BloomCare.csproj --no-launch-profile --urls http://127.0.0.1:5080
if errorlevel 1 pause
