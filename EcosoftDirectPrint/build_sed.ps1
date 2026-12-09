$baseDir = "D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1"
$srcDir = "$baseDir\EcosoftDirectPrint"
$sedPath = "$srcDir\package.sed"
$outExe = "$baseDir\EcosoftPrinterSetup.exe"

$sedContent = @"
[Version]
Class=IEXPRESS
SEDVersion=3
[Options]
PackagePurpose=InstallApp
ShowInstallProgramWindow=1
HideExtractAnimation=1
ArchiveFileName=$outExe
AppLaunched=cmd.exe /c Install.cmd
PostInstallCmd=<None>
AdminQuietInstCmd=
UserQuietInstCmd=
SourceFiles=SourceFiles
[Strings]
InstallPrompt=
DisplayLicense=
FinishMessage=Ecosoft Direct Print Service installed and running! You can now print from your browser.
TargetName=$outExe
FriendlyName=Ecosoft Direct Print Setup
AppLaunched=cmd.exe /c Install.cmd
PostInstallCmd=<None>
[SourceFiles]
SourceFiles0=$srcDir
[SourceFiles0]
%FILE0%=
%FILE1%=
%FILE2%=
%FILE3%=
%FILE4%=
%FILE5%=
[SourceFiles0]
[Strings]
FILE0="EcosoftDirectPrint.exe"
FILE1="EcosoftDirectPrint.exe.config"
FILE2="PdfiumViewer.dll"
FILE3="pdfium.dll"
FILE4="Start.cmd"
FILE5="Install.cmd"
"@

[System.IO.File]::WriteAllText($sedPath, $sedContent, [System.Text.Encoding]::ASCII)
Write-Host "SED written: $sedPath"
