@echo off
chcp 65001 >nul
echo ============================================================
echo   FATAL FRAME II: Crimson Butterfly REMAKE
echo   Instalasi Mod Terjemahan Bahasa Indonesia
echo ============================================================
echo.
if "%~1"=="" (
    python "%~dp0ff2r_tool.py" install
) else (
    python "%~dp0ff2r_tool.py" --game-dir "%~1" install
)
echo.
pause
