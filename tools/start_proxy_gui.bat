@echo off
setlocal
cd /d "%~dp0\.."
if exist MeshPDA-Proxy-GUI.exe (
    start "" MeshPDA-Proxy-GUI.exe
    exit /b
)
python tools\meshpda_proxy_gui.py
