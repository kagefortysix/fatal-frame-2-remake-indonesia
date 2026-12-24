@echo off
chcp 65001 >nul
echo ============================================================
echo   FATAL FRAME II: Crimson Butterfly REMAKE
echo   Kembalikan Bahasa Inggris Asli (Uninstall Mod)
echo ============================================================
echo.
if "%~1"=="" (
    python "%~dp0ff2r_tool.py" uninstall
) else (
    python "%~dp0ff2r_tool.py" --game-dir "%~1" uninstall
)
echo.
pause
