using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWampSSL
{
    public partial class frmWampConfigurator : Form
    {
        public frmWampConfigurator()
        {
            InitializeComponent();

            buttonAddDomain.Click += buttonAddDomain_Click;
            buttonRemoveDomain.Click += buttonRemoveDomain_Click;
            buttonGenerateSSL.Click += buttonGenerateSSL_Click;
            buttonBrowseWampPath.Click += buttonBrowseWampPath_Click;

            textBoxWampPath.TextChanged += (_, _) => textBoxApacheVersion.Text = GetApacheVersion();
            Load += Form1_Load;

            ApplyLanguage();
            Loc.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            Text = Loc.T("app.title");
            groupBoxConfig.Text = Loc.T("group.config");
            labelWampPath.Text = Loc.T("label.wampPath");
            labelApacheVersion.Text = Loc.T("label.apacheVer");
            groupBoxDomains.Text = Loc.T("group.domains");
            dataGridViewTextBoxColumn1.HeaderText = Loc.T("col.domain");
            dataGridViewTextBoxColumn2.HeaderText = Loc.T("col.docRoot");
            buttonAddDomain.Text = Loc.T("btn.addDomain");
            buttonRemoveDomain.Text = Loc.T("btn.removeDomain");
            buttonGenerateSSL.Text = Loc.T("btn.generate");
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxWampPath.Text))
            {
                if (Directory.Exists(@"C:\wamp64")) textBoxWampPath.Text = @"C:\wamp64";
                else if (Directory.Exists(@"C:\wamp"))  textBoxWampPath.Text = @"C:\wamp";
            }
            textBoxApacheVersion.Text = GetApacheVersion();
        }

        private string GetApacheVersion()
        {
            try
            {
                string wampPath = textBoxWampPath.Text;
                if (string.IsNullOrWhiteSpace(wampPath) || !Directory.Exists(wampPath))
                    return "";

                string apacheBinDir = Path.Combine(wampPath, "bin", "apache");
                if (!Directory.Exists(apacheBinDir)) return "";

                foreach (var dir in Directory.GetDirectories(apacheBinDir))
                {
                    string httpdPath = Path.Combine(dir, "bin", "httpd.exe");
                    if (!File.Exists(httpdPath)) continue;

                    var psi = new ProcessStartInfo
                    {
                        FileName = httpdPath,
                        Arguments = "-v",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using var process = Process.Start(psi)!;
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    var match = Regex.Match(output, @"Server version:\s*Apache\/([^\s]+)");
                    if (match.Success) return match.Groups[1].Value;
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        private void buttonAddDomain_Click(object? sender, EventArgs e)
        {
            using var dialog = new DomainDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
                dataGridViewDomains.Rows.Add(dialog.DomainName, dialog.DocumentRoot);
        }

        private void buttonRemoveDomain_Click(object? sender, EventArgs e)
        {
            if (dataGridViewDomains.SelectedRows.Count > 0)
                dataGridViewDomains.Rows.RemoveAt(dataGridViewDomains.SelectedRows[0].Index);
        }

        private void buttonBrowseWampPath_Click(object? sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
                textBoxWampPath.Text = fbd.SelectedPath;
        }

        private string? ResolveOpenSslPath(string wampPath, string apacheVersion)
        {
            if (!string.IsNullOrWhiteSpace(apacheVersion))
            {
                string candidate = Path.Combine(wampPath, "bin", "apache", "apache" + apacheVersion, "bin", "openssl.exe");
                if (File.Exists(candidate)) return candidate;
            }

            if (Directory.Exists(wampPath))
            {
                string apacheBin = Path.Combine(wampPath, "bin", "apache");
                if (Directory.Exists(apacheBin))
                {
                    foreach (var dir in Directory.EnumerateDirectories(apacheBin))
                    {
                        var candidate = Path.Combine(dir, "bin", "openssl.exe");
                        if (File.Exists(candidate)) return candidate;
                    }
                }
            }

            var paths = (Environment.GetEnvironmentVariable("PATH") ?? "")
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in paths)
            {
                try
                {
                    var candidate = Path.Combine(p.Trim(), "openssl.exe");
                    if (File.Exists(candidate)) return candidate;
                }
                catch { }
            }

            var common = new[]
            {
                @"C:\Program Files\OpenSSL-Win64\bin\openssl.exe",
                @"C:\Program Files\OpenSSL-Win32\bin\openssl.exe",
                @"C:\OpenSSL-Win64\bin\openssl.exe",
                @"C:\OpenSSL-Win32\bin\openssl.exe",
                @"C:\Program Files\Git\usr\bin\openssl.exe"
            };
            foreach (var c in common)
                if (File.Exists(c)) return c;

            return null;
        }

        private void Log(string message)
        {
            if (richTextBoxLog.InvokeRequired)
                richTextBoxLog.Invoke(() => { richTextBoxLog.AppendText(message + Environment.NewLine); });
            else
                richTextBoxLog.AppendText(message + Environment.NewLine);
        }

        private async void buttonGenerateSSL_Click(object? sender, EventArgs e)
        {
            string wampPath = textBoxWampPath.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(wampPath) || !Directory.Exists(wampPath))
            {
                MessageBox.Show(Loc.T("msg.invalidWamp"), Loc.T("msg.validationTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var sites = new List<(string Domain, string DocRoot)>();
            foreach (DataGridViewRow row in dataGridViewDomains.Rows)
            {
                if (row.IsNewRow) continue;
                string? domain = row.Cells[0].Value?.ToString()?.Trim();
                string? root   = row.Cells[1].Value?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(domain) && !string.IsNullOrEmpty(root))
                    sites.Add((domain, root));
            }

            if (sites.Count == 0)
            {
                MessageBox.Show(Loc.T("msg.noDomains"), Loc.T("msg.validationTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string apacheVersion = textBoxApacheVersion.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(apacheVersion))
            {
                apacheVersion = GetApacheVersion();
                textBoxApacheVersion.Text = apacheVersion;
            }
            if (string.IsNullOrEmpty(apacheVersion))
            {
                MessageBox.Show(Loc.T("msg.noApacheVer"),
                    Loc.T("msg.validationTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string apacheDir = Path.Combine(wampPath, "bin", "apache", "apache" + apacheVersion);
            string vhostsPath = Path.Combine(apacheDir, "conf", "extra", "httpd-vhosts.conf");
            string httpdExe   = Path.Combine(apacheDir, "bin", "httpd.exe");
            if (!File.Exists(vhostsPath))
            {
                MessageBox.Show(Loc.T("msg.noVhosts") + "\n" + vhostsPath, Loc.T("msg.validationTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string? opensslExe = ResolveOpenSslPath(wampPath, apacheVersion);
            if (opensslExe is null)
            {
                MessageBox.Show(Loc.T("msg.opensslMissing"),
                    Loc.T("msg.opensslTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sslDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WampSSL");
            Directory.CreateDirectory(sslDir);

            string hostsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers", "etc", "hosts");
            string apacheLogsDir = Path.Combine(apacheDir, "logs");
            string? serviceName = ApacheService.DiscoverServiceName();

            buttonGenerateSSL.Enabled = false;
            richTextBoxLog.Clear();
            Log(Loc.F("log.openssl", opensslExe));
            Log(Loc.F("log.vhosts", vhostsPath));
            Log(Loc.F("log.sslDir", sslDir));
            Log(Loc.F("log.service", serviceName ?? Loc.T("log.serviceNotFound")));
            Log("");

            string? vhostsBackup = null;
            string? hostsBackup = null;
            bool restartedOk = false;

            try
            {
                await Task.Run(() =>
                {
                    vhostsBackup = vhostsPath + ".bak." + DateTime.Now.ToString("yyyyMMddHHmmss");
                    File.Copy(vhostsPath, vhostsBackup, overwrite: true);
                    Log(Loc.F("log.backedUpVhosts", vhostsBackup));

                    if (File.Exists(hostsPath))
                    {
                        hostsBackup = Path.Combine(Path.GetTempPath(),
                            "wampssl-hosts.bak." + DateTime.Now.ToString("yyyyMMddHHmmss"));
                        File.Copy(hostsPath, hostsBackup, overwrite: true);
                        Log(Loc.F("log.backedUpHosts", hostsBackup));
                    }
                    Log("");

                    var (caCert, caKey) = CertManager.EnsureRootCa(sslDir, opensslExe, Log);
                    CertManager.InstallRootCa(caCert, Log);
                    Log("");

                    foreach (var (domain, _) in sites)
                        CertManager.EnsureDomainCert(domain, sslDir, opensslExe, caCert, caKey, Log);
                    Log("");

                    string existing = File.ReadAllText(vhostsPath);
                    string merged = VhostsBuilder.Merge(existing, sites, sslDir);
                    File.WriteAllText(vhostsPath, merged);
                    Log(Loc.F("log.mergedVhosts", vhostsPath));

                    HostsFileManager.SyncEntries(sites.Select(s => s.Domain), Log);
                    Log("");

                    Log(Loc.T("log.validating"));
                    if (!RunHttpdCheck(httpdExe, apacheDir, out string httpdMsg))
                        throw new InvalidOperationException("httpd -t failed: " + httpdMsg);
                    Log(Loc.F("log.httpdResult", httpdMsg));
                    Log("");

                    if (serviceName is not null)
                    {
                        ApacheService.Restart(serviceName, apacheLogsDir, Log);
                        restartedOk = true;
                        Log("");
                        var results = HttpsVerifier.Verify(sites.Select(s => s.Domain), Log);
                        var failed = results.Where(r => !r.Ok).ToList();
                        if (failed.Count > 0)
                        {
                            Log("");
                            Log(Loc.F("log.httpsWarn", failed.Count));
                            foreach (var f in failed) Log(Loc.F("log.httpsFailLine", f.Domain, f.Error));
                            Log(Loc.T("log.httpsCheckApp"));
                        }
                    }
                    else
                    {
                        Log(Loc.T("log.serviceNotFoundManual"));
                    }
                });

                Log("");
                Log(Loc.T("log.done"));
            }
            catch (Exception ex)
            {
                Log("");
                Log(Loc.F("log.error", ex.Message));
                if (ex.InnerException != null) Log(Loc.F("log.inner", ex.InnerException.Message));

                if (vhostsBackup != null || hostsBackup != null)
                {
                    Log("");
                    Log(Loc.T("log.rollingBack"));
                    try
                    {
                        if (vhostsBackup != null && File.Exists(vhostsBackup))
                        {
                            File.Copy(vhostsBackup, vhostsPath, overwrite: true);
                            Log(Loc.F("log.restored", vhostsPath));
                        }
                        if (hostsBackup != null && File.Exists(hostsBackup))
                        {
                            File.Copy(hostsBackup, hostsPath, overwrite: true);
                            Log(Loc.F("log.restored", hostsPath));
                        }
                        if (serviceName is not null && restartedOk)
                        {
                            ApacheService.Restart(serviceName, apacheLogsDir, Log);
                        }
                        Log(Loc.T("log.rollbackComplete"));
                    }
                    catch (Exception rex)
                    {
                        Log(Loc.F("log.rollbackFailed", rex.Message));
                        Log(Loc.F("log.manualRestore", vhostsBackup!, vhostsPath, hostsBackup!, hostsPath));
                    }
                }
            }
            finally
            {
                buttonGenerateSSL.Enabled = true;
            }
        }

        private static bool RunHttpdCheck(string httpdExe, string apacheDir, out string message)
        {
            var psi = new ProcessStartInfo
            {
                FileName = httpdExe,
                WorkingDirectory = apacheDir,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            psi.ArgumentList.Add("-t");
            using var p = Process.Start(psi)!;
            string err = p.StandardError.ReadToEnd();
            string @out = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            message = (err + @out).Trim();
            return p.ExitCode == 0;
        }
    }
}
