@echo off
setlocal
cd /d "%~dp0\.."
echo MeshCore passive monitor ^(read-only^) - 127.0.0.1:4414
py -u tools\meshcore_readonly_probe.py --tcp 127.0.0.1:4414 --passive-only --passive 3600 --timeout 0.5
pause
