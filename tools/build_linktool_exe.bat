@echo off
setlocal
cd /d "%~dp0\.."
py -m PyInstaller --noconfirm --clean --windowed --onefile --name MeshPDA-LinkTool --distpath MeshPDA-CE\bin\Release --workpath build\pyinstaller-linktool --specpath build\pyinstaller-linktool tools\meshpda_linktool.py
echo.
echo Built: MeshPDA-CE\bin\Release\MeshPDA-LinkTool.exe
pause
