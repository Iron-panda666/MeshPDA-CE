@echo off
cd /d "%~dp0"
echo Starting MeshPDA-CE MeshCore BLE proxy:
echo   MeshCore BLE -^> 127.0.0.1:4404
echo   If the device is not found, wake it and keep MeshCore mobile/BLE mode open.
python meshcore_ble_tcp_proxy.py --name MeshCore --scan-timeout 15 --fallback-address FC:A0:10:13:36:88 --retries 4 --retry-delay 4 --listen 127.0.0.1 --port 4404 --verbose
pause
