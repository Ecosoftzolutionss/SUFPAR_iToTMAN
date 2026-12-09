@echo off
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "BASE=D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1"
set "ZIP=%BASE%\EcosoftDirectPrint.zip"
set "SRC=%BASE%\EcosoftDirectPrint\source\EcosoftPrinterSetup.cs"
set "OUT=%BASE%\EcosoftPrinterSetup.exe"

"%CSC%" /nologo /target:winexe /optimize+ /reference:System.dll /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll /resource:"%ZIP%",EcosoftDirectPrint.zip /out:"%OUT%" "%SRC%"

if %ERRORLEVEL% EQU 0 (
    echo SUCCESS: Created %OUT%
) else (
    echo FAILED with error %ERRORLEVEL%
)
