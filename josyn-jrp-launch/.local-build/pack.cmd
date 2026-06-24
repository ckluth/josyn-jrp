@echo off
CHCP 1252
cd /d "%~dp0.."

dotnet pack JOSYN.Jrp.Launch --output "..\..\local-packages"
if %ERRORLEVEL% neq 0 (
    echo [FEHLER] Pack JOSYN.Jrp.Launch fehlgeschlagen.
    exit /b %ERRORLEVEL%
)

echo.
echo [OK] Paket erfolgreich gepackt.
REM pause
