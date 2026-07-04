@echo off
setlocal
cd /d "%~dp0\.."
echo Starting MeshPDA-CE Meshtastic USB proxy:
echo   COM3 -^> 127.0.0.1:4403
echo.
python tools\meshpda_usb_tcp_proxy.py --profile meshtastic --serial COM3 --listen 127.0.0.1 --port 4403
echo.
echo Proxy stopped. Press any key to close this window.
pause > nul
