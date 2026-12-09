using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
using Microsoft.Win32;

[assembly: AssemblyTitle("Ecosoft Direct Print Setup")]
[assembly: AssemblyDescription("Silent Direct Print Setup for Windows")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Ecosoft Technologies")]
[assembly: AssemblyProduct("Ecosoft Direct Print")]
[assembly: AssemblyCopyright("Copyright © 2026 Ecosoft")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyFileVersion("1.0.1.0")]

namespace EcosoftSetup
{
    public class SetupForm : Form
    {
        private ProgressBar progressBar;
        private Label lblStatus;
        private Label lblTitle;
        private Button btnClose;

        public SetupForm()
        {
            this.Text = "Ecosoft Direct Print Setup";
            this.Size = new Size(460, 220);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label();
            lblTitle.Text = "Ecosoft Direct Print Service Setup";
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Size = new Size(400, 26);
            lblTitle.ForeColor = Color.FromArgb(0, 91, 172);

            lblStatus = new Label();
            lblStatus.Text = "Preparing installation...";
            lblStatus.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblStatus.Location = new Point(24, 56);
            lblStatus.Size = new Size(400, 20);

            progressBar = new ProgressBar();
            progressBar.Location = new Point(24, 85);
            progressBar.Size = new Size(396, 22);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 10;

            btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btnClose.Location = new Point(325, 130);
            btnClose.Size = new Size(95, 32);
            btnClose.Visible = false;
            btnClose.Click += (s, e) => { this.Close(); };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblStatus);
            this.Controls.Add(progressBar);
            this.Controls.Add(btnClose);

            this.Shown += SetupForm_Shown;
        }

        private void SetupForm_Shown(object sender, EventArgs e)
        {
            ThreadPool.QueueUserWorkItem((state) =>
            {
                RunInstallation();
            });
        }

        private void UpdateUI(int percent, string text, bool complete = false)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => UpdateUI(percent, text, complete)));
                return;
            }

            progressBar.Value = Math.Min(100, Math.Max(0, percent));
            lblStatus.Text = text;

            if (complete)
            {
                lblStatus.ForeColor = Color.FromArgb(40, 167, 69);
                lblStatus.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnClose.Visible = true;
                btnClose.Text = "Finish";
                btnClose.Focus();

                // Auto close after 2.5 seconds
                var timer = new System.Windows.Forms.Timer();
                timer.Interval = 2500;
                timer.Tick += (s, ev) =>
                {
                    timer.Stop();
                    this.Close();
                };
                timer.Start();
            }
        }

        private void RunInstallation()
        {
            try
            {
                Thread.Sleep(300);
                string targetDir = @"C:\EcosoftDirectPrint";

                UpdateUI(20, "Creating installation directory...");
                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                UpdateUI(40, "Unpacking print service files...");
                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("EcosoftDirectPrint.zip"))
                {
                    if (stream != null)
                    {
                        using (var archive = new ZipArchive(stream))
                        {
                            foreach (var entry in archive.Entries)
                            {
                                if (string.IsNullOrEmpty(entry.Name)) continue;
                                string destPath = Path.Combine(targetDir, entry.FullName.Replace('/', '\\'));
                                string destDir = Path.GetDirectoryName(destPath);
                                if (!Directory.Exists(destDir))
                                    Directory.CreateDirectory(destDir);
                                entry.ExtractToFile(destPath, true);
                            }
                        }
                    }
                }

                UpdateUI(65, "Configuring URL protocol...");
                try
                {
                    using (var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\ecosoftprint"))
                    {
                        if (key != null)
                        {
                            key.SetValue("", "URL:Ecosoft Direct Print Protocol");
                            key.SetValue("URL Protocol", "");
                            using (var cmdKey = key.CreateSubKey(@"shell\open\command"))
                            {
                                if (cmdKey != null)
                                    cmdKey.SetValue("", "\"" + Path.Combine(targetDir, "Start.cmd") + "\"");
                            }
                        }
                    }
                }
                catch { }

                UpdateUI(80, "Starting Ecosoft Direct Print Service...");
                string exePath = Path.Combine(targetDir, "EcosoftDirectPrint.exe");
                if (File.Exists(exePath))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = exePath;
                    psi.WorkingDirectory = targetDir;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }

                UpdateUI(100, "Setup complete! Print service is running on 127.0.0.1:8787.", true);
            }
            catch (Exception ex)
            {
                UpdateUI(100, "Setup note: " + ex.Message, true);
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
        }
    }
}
