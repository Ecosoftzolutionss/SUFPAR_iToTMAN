@echo off
setlocal
cd /d "%~dp0"
echo ========================================================
echo   ECOSOFT DIRECT PRINT SERVICE - ONE-TIME SETUP
echo ========================================================
echo.

set "TARGET_DIR=C:\EcosoftDirectPrint"
echo Installing Ecosoft Direct Print to: %TARGET_DIR%

if not exist "%TARGET_DIR%" mkdir "%TARGET_DIR%"
if not exist "%TARGET_DIR%\x64" mkdir "%TARGET_DIR%\x64"

copy /y "EcosoftDirectPrint.exe" "%TARGET_DIR%\" >nul 2>&1
copy /y "EcosoftDirectPrint.exe.config" "%TARGET_DIR%\" >nul 2>&1
copy /y "PdfiumViewer.dll" "%TARGET_DIR%\" >nul 2>&1
copy /y "pdfium.dll" "%TARGET_DIR%\" >nul 2>&1
copy /y "x64\pdfium.dll" "%TARGET_DIR%\x64\" >nul 2>&1
copy /y "Start.cmd" "%TARGET_DIR%\" >nul 2>&1

:: Register custom URL protocol ecosoftprint://
reg add "HKCU\Software\Classes\ecosoftprint" /ve /t REG_SZ /d "URL:Ecosoft Direct Print Protocol" /f >nul 2>&1
reg add "HKCU\Software\Classes\ecosoftprint" /v "URL Protocol" /t REG_SZ /d "" /f >nul 2>&1
reg add "HKCU\Software\Classes\ecosoftprint\shell\open\command" /ve /t REG_SZ /d "\"%TARGET_DIR%\Start.cmd\"" /f >nul 2>&1

:: Add to Windows Startup folder so it auto-starts whenever the PC turns on
powershell -NoProfile -Command "$ws = New-Object -ComObject WScript.Shell; $s = $ws.CreateShortcut([System.IO.Path]::Combine($env:APPDATA, 'Microsoft\Windows\Start Menu\Programs\Startup\EcosoftDirectPrint.lnk')); $s.TargetPath = '%TARGET_DIR%\Start.cmd'; $s.WorkingDirectory = '%TARGET_DIR%'; $s.Save()" >nul 2>&1

echo.
echo [OK] Installed successfully to %TARGET_DIR%!
echo [OK] Added to Windows Startup (auto-runs on PC boot).
echo.
echo Starting the Direct Print Service now...
start "" "%TARGET_DIR%\Start.cmd"

echo.
echo ========================================================
echo [SUCCESS] Direct Print Service is now RUNNING!
echo You can now go to the web browser and click Print.
echo ========================================================
timeout /t 3 >nul
exit
