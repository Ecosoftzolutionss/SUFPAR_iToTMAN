@echo off
setlocal
cd /d "%~dp0"
set "PRINT_CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%PRINT_CSC%" set "PRINT_CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%PRINT_CSC%" (
  echo .NET Framework compiler not found.
  exit /b 1
)
"%PRINT_CSC%" /nologo /optimize+ /warnaserror- /target:exe /platform:anycpu /out:..\EcosoftDirectPrint.exe /reference:System.Drawing.dll /reference:System.Web.Extensions.dll /reference:..\PdfiumViewer.dll PrintServer.cs
if errorlevel 1 exit /b 1
echo Build Successful!
