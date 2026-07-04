@echo off
cd /d "%~dp0\.."
echo Starting MeshPDA-CE MeshCore USB proxy:
echo   COM4 -^> 127.0.0.1:4404
echo.
powershell -ExecutionPolicy Bypass -File tools\meshcore_usb_tcp_proxy.ps1 -Serial COM4 -Listen 127.0.0.1 -Port 4404
pause
