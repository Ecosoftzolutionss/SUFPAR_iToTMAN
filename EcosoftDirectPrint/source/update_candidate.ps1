$path = 'D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\RoyalEnfieldPackingHandler.ashx.cs'
$content = [System.IO.File]::ReadAllText($path)
$oldStr = 'c.Server.MapPath("~/EcosoftDirectPrint/EcosoftPrinterSetup.exe"),'
$newStr = @"
                    c.Server.MapPath("~/EcosoftDirectPrint/EcosoftPrinterSetup.exe"),
                    c.Server.MapPath("~/EcosoftDirectPrint/source/EcosoftPrinterSetup.exe"),
"@

if ($content.Contains($oldStr)) {
    $content = $content.Replace($oldStr, $newStr)
    [System.IO.File]::WriteAllText($path, $content)
    Write-Host "Candidate path added."
} else {
    Write-Host "String not found."
}
