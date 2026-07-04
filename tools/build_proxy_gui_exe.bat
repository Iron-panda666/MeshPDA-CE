@echo off
setlocal
cd /d "%~dp0\.."
py -m PyInstaller --noconfirm --clean --windowed --onefile --name MeshPDA-Proxy-GUI --distpath MeshPDA-CE\bin\Release --workpath build\pyinstaller --specpath build\pyinstaller tools\meshpda_proxy_gui.py
echo.
echo Built: MeshPDA-CE\bin\Release\MeshPDA-Proxy-GUI.exe
pause
