using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using Microsoft.Win32;
using System.Windows.Forms;

namespace EcosoftSetup
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                string targetDir = @"C:\EcosoftDirectPrint";
                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                // Extract embedded zip resource
                var asm = typeof(Program).Assembly;
                using (var stream = asm.GetManifestResourceStream("EcosoftDirectPrint.zip"))
                {
                    if (stream == null)
                    {
                        MessageBox.Show("Embedded package missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    using (var archive = new ZipArchive(stream))
                    {
                        foreach (var entry in archive.Entries)
                        {
                            if (string.IsNullOrEmpty(entry.Name)) continue;
                            string destPath = Path.Combine(targetDir, entry.FullName.Replace('/', '\\'));
                            string destDir = Path.GetDirectoryName(destPath);
                            if (!Directory.Exists(destDir))
                            {
                                Directory.CreateDirectory(destDir);
                            }
                            entry.ExtractToFile(destPath, true);
                        }
                    }
                }

                // Register ecosoftprint:// protocol in HKCU
                using (var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\ecosoftprint"))
                {
                    key.SetValue("", "URL:Ecosoft Direct Print Protocol");
                    key.SetValue("URL Protocol", "");
                    using (var cmdKey = key.CreateSubKey(@"shell\open\command"))
                    {
                        string startCmd = Path.Combine(targetDir, "Start.cmd");
                        cmdKey.SetValue("", "\"" + startCmd + "\"");
                    }
                }

                // Add to Windows Startup folder
                try
                {
                    string startupDir = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                    string shortcutPath = Path.Combine(startupDir, "EcosoftDirectPrint.lnk");
                    Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                    if (shellType != null)
                    {
                        dynamic shell = Activator.CreateInstance(shellType);
                        dynamic shortcut = shell.CreateShortcut(shortcutPath);
                        shortcut.TargetPath = Path.Combine(targetDir, "Start.cmd");
                        shortcut.WorkingDirectory = targetDir;
                        shortcut.WindowStyle = 7; // Minimized
                        shortcut.Save();
                    }
                }
                catch { }

                // Kill old process if running to refresh DLLs/Exe
                try
                {
                    foreach (var p in Process.GetProcessesByName("EcosoftDirectPrint"))
                    {
                        try { p.Kill(); } catch { }
                    }
                }
                catch { }

                // Start service
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Path.Combine(targetDir, "EcosoftDirectPrint.exe");
                psi.WorkingDirectory = targetDir;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(psi);

                MessageBox.Show(
                    "Ecosoft Direct Print Service installed and started successfully!\n\n" +
                    "- Installed to: " + targetDir + "\n" +
                    "- Auto-startup: Enabled (Starts with Windows)\n" +
                    "- Status: Running on 127.0.0.1:8787\n\n" +
                    "You can now return to your browser and click Print!",
                    "Ecosoft Direct Print - Setup Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Setup error: " + ex.Message, "Ecosoft Direct Print Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
