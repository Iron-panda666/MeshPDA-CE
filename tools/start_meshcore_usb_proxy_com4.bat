@echo off
cd /d "%~dp0\.."
echo Starting MeshPDA-CE MeshCore USB proxy:
echo   COM4 -^> 127.0.0.1:4404
echo.
python tools\meshpda_usb_tcp_proxy.py --profile meshcore --serial COM4 --listen 127.0.0.1 --port 4404 --verbose
pause
