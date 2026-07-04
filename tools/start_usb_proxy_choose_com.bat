@echo off
setlocal
cd /d "%~dp0\.."
set /p SERIAL_COM=Enter Heltec serial port, for example COM3 or COM7: 
if "%SERIAL_COM%"=="" set SERIAL_COM=COM3
echo Starting MeshPDA-CE Meshtastic USB proxy:
echo   %SERIAL_COM% -^> 127.0.0.1:4403
echo.
python tools\meshpda_usb_tcp_proxy.py --profile meshtastic --serial %SERIAL_COM% --listen 127.0.0.1 --port 4403
echo.
echo Proxy stopped. Press any key to close this window.
pause > nul
