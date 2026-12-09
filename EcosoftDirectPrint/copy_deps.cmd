@echo off
setlocal
cd /d "%~dp0"
copy /y "..\bin\PdfiumViewer.dll" "PdfiumViewer.dll"
if not exist "x64" mkdir x64
copy /y "..\bin\x64\pdfium.dll" "x64\pdfium.dll"
copy /y "..\bin\x64\pdfium.dll" "pdfium.dll"
echo Dependencies copied!
