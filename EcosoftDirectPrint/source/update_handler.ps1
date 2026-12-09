$path = 'D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\RoyalEnfieldPackingHandler.ashx.cs'
$content = [System.IO.File]::ReadAllText($path)

$oldSnippet = @"
        private void DownloadAgent(HttpContext c)
        {
            string zipPath = c.Server.MapPath("~/EcosoftDirectPrint.zip");
            if (!File.Exists(zipPath))
            {
                c.Response.StatusCode = 404;
                c.Response.ContentType = "text/plain";
                c.Response.Write("EcosoftDirectPrint.zip not found on server.");
                return;
            }
            c.Response.Clear();
            c.Response.ContentType = "application/zip";
            c.Response.AddHeader("Content-Disposition", "attachment; filename=EcosoftDirectPrint.zip");
            c.Response.WriteFile(zipPath);
            c.Response.End();
        }
"@

$newSnippet = @"
        private void DownloadAgent(HttpContext c)
        {
            string exePath = c.Server.MapPath("~/EcosoftPrinterSetup.exe");
            if (File.Exists(exePath))
            {
                c.Response.Clear();
                c.Response.ContentType = "application/octet-stream";
                c.Response.AddHeader("Content-Disposition", "attachment; filename=EcosoftPrinterSetup.exe");
                c.Response.WriteFile(exePath);
                c.Response.End();
                return;
            }

            string zipPath = c.Server.MapPath("~/EcosoftDirectPrint.zip");
            if (!File.Exists(zipPath))
            {
                c.Response.StatusCode = 404;
                c.Response.ContentType = "text/plain";
                c.Response.Write("EcosoftDirectPrint package not found on server.");
                return;
            }
            c.Response.Clear();
            c.Response.ContentType = "application/zip";
            c.Response.AddHeader("Content-Disposition", "attachment; filename=EcosoftDirectPrint.zip");
            c.Response.WriteFile(zipPath);
            c.Response.End();
        }
"@

if ($content.Contains($oldSnippet)) {
    $content = $content.Replace($oldSnippet, $newSnippet)
    [System.IO.File]::WriteAllText($path, $content)
    Write-Host "DownloadAgent updated successfully."
} else {
    Write-Host "Snippet not found - trying regex replacement"
    $pattern = '(?s)private void DownloadAgent\(HttpContext c\)\s*\{.*?c\.Response\.End\(\);\s*\}'
    $content = [System.Text.RegularExpressions.Regex]::Replace($content, $pattern, $newSnippet)
    [System.IO.File]::WriteAllText($path, $content)
    Write-Host "DownloadAgent updated with regex."
}
