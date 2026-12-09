@echo off
setlocal
pushd "%~dp0"
title Ecosoft Direct Print Service
set "PRINT_EXE=%CD%\EcosoftDirectPrint.exe"
set "PRINT_LOG=%TEMP%\EcosoftDirectPrint-startup.log"
echo ECOSOFT DIRECT PRINT STARTUP - %DATE% %TIME% > "%PRINT_LOG%"
echo Application folder: %CD% >> "%PRINT_LOG%"
echo.
echo ========================================================
echo   ECOSOFT DIRECT PRINT SERVICE (Windows Silent Printing)
echo ========================================================
echo Keep this window open while using the web application.
echo Local Service: http://127.0.0.1:8787
echo.

if not exist "%PRINT_EXE%" (
  echo Executable missing. Attempting to build...
  call source\build.cmd
)

if not exist "%PRINT_EXE%" (
  echo ERROR: EcosoftDirectPrint.exe not found.
  pause
  exit /b 1
)

"%PRINT_EXE%"
popd
