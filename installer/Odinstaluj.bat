@echo off
chcp 65001 >nul
if not exist "%~dp0narzedzie\GgpkTool.exe" (
  echo Najpierw wypakuj caly plik zip do folderu, potem uruchom ten plik.
  pause
  exit /b 1
)
"%~dp0narzedzie\GgpkTool.exe" auto-uninstall "%~dp0." %1
echo.
pause
