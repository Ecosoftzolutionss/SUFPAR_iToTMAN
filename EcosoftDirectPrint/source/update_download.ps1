$path = 'D:\SUFPAR\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\TOTMAN - Latest_1\RoyalEnfieldPackingHandler.ashx.cs'
$content = [System.IO.File]::ReadAllText($path)

$newMethod = @"
        private void DownloadAgent(HttpContext c)
        {
            try
            {
                string targetFile = null;
                string[] candidates = new string[]
                {
                    c.Server.MapPath("~/EcosoftPrinterSetup.exe"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EcosoftPrinterSetup.exe"),
                    c.Server.MapPath("~/EcosoftDirectPrint/EcosoftPrinterSetup.exe"),
                    c.Server.MapPath("~/EcosoftDirectPrint.zip"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EcosoftDirectPrint.zip"),
                    c.Server.MapPath("~/EcosoftDirectPrint/EcosoftDirectPrint.zip")
                };

                foreach (var p in candidates)
                {
                    if (File.Exists(p)) { targetFile = p; break; }
                }

                if (string.IsNullOrEmpty(targetFile))
                {
                    c.Response.StatusCode = 404;
                    c.Response.ContentType = "text/plain";
                    c.Response.Write("Printer setup package not found on server. Please ensure EcosoftPrinterSetup.exe is copied to the cloud server root directory.");
                    c.ApplicationInstance.CompleteRequest();
                    return;
                }

                string fileName = Path.GetFileName(targetFile);
                c.Response.Clear();
                c.Response.Buffer = true;
                c.Response.ContentType = fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) 
                    ? "application/octet-stream" 
                    : "application/zip";
                c.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                c.Response.AddHeader("Content-Length", new FileInfo(targetFile).Length.ToString());
                c.Response.TransmitFile(targetFile);
                c.Response.Flush();
                c.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex);
            }
        }
"@

$pattern = '(?s)private void DownloadAgent\(HttpContext c\)\s*\{.*?c\.Response\.End\(\);\s*\}'
$content = [System.Text.RegularExpressions.Regex]::Replace($content, $pattern, $newMethod)
[System.IO.File]::WriteAllText($path, $content)
Write-Host "DownloadAgent updated with robust TransmitFile."
