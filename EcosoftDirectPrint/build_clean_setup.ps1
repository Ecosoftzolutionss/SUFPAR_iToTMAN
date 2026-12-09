$base = "D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$zip = "$base\EcosoftDirectPrint.zip"
$src = "$base\EcosoftDirectPrint\source\EcosoftPrinterSetup_New.cs"
$out = "$base\EcosoftDirectPrint\EcosoftPrinterSetup.exe"

$resArg = "/resource:" + $zip + ",EcosoftDirectPrint.zip"
$outArg = "/out:" + $out

$pinfo = New-Object System.Diagnostics.ProcessStartInfo
$pinfo.FileName = $csc
$pinfo.Arguments = "/nologo /target:winexe /optimize+ /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll `"$resArg`" `"$outArg`" `"$src`""
$pinfo.UseShellExecute = $false
$pinfo.RedirectStandardOutput = $true
$pinfo.RedirectStandardError = $true

$p = [System.Diagnostics.Process]::Start($pinfo)
$stdout = $p.StandardOutput.ReadToEnd()
$stderr = $p.StandardError.ReadToEnd()
$p.WaitForExit()

Write-Host "CSC Exit Code: $($p.ExitCode)"
if ($stdout) { Write-Host $stdout }
if ($stderr) { Write-Host $stderr }

if (Test-Path $out) {
    Write-Host ("Compiled successfully: {0} bytes" -f (Get-Item $out).Length)
    $signtool = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\signtool.exe"
    & $signtool sign /s My /n "Ecosoft Direct Print Service" /fd SHA256 $out
    Copy-Item $out "$base\EcosoftPrinterSetup.exe" -Force
    Write-Host "Signed and copied to root."
} else {
    Write-Host "Compilation failed."
}
