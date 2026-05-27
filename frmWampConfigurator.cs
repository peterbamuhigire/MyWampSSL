using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MyWampSSL
{
    public partial class frmWampConfigurator : Form
    {
        public frmWampConfigurator()
        {
            InitializeComponent();

            // Wire up button click events
            buttonAddDomain.Click += buttonAddDomain_Click;
            buttonRemoveDomain.Click += buttonRemoveDomain_Click;
            buttonGenerateSSL.Click += buttonGenerateSSL_Click;
            buttonBrowseWampPath.Click += buttonBrowseWampPath_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxWampPath.ReadOnly = true;
            textBoxWampPath.Click += textBoxWampPath_Click;

            // Try to get Apache version and populate the field
            string apacheVersion = GetApacheVersion();
            textBoxApacheVersion.Text = apacheVersion;
        }

        // Add this helper method to your frmWampConfigurator class
        private string GetApacheVersion()
        {
            try
            {
                // Assume WAMP path is set, and apache exe is in bin\apache\apache2.x.x\bin\httpd.exe
                string wampPath = textBoxWampPath.Text;
                if (string.IsNullOrWhiteSpace(wampPath) || !Directory.Exists(wampPath))
                    return "WAMP path not set";

                // Find apache bin directory
                string apacheBinDir = Path.Combine(wampPath, "bin", "apache");
                if (!Directory.Exists(apacheBinDir))
                    return "Apache not found";

                // Find httpd.exe in subdirectories
                var dirs = Directory.GetDirectories(apacheBinDir);
                foreach (var dir in dirs)
                {
                    string httpdPath = Path.Combine(dir, "bin", "httpd.exe");
                    if (File.Exists(httpdPath))
                    {
                        var psi = new ProcessStartInfo
                        {
                            FileName = httpdPath,
                            Arguments = "-v",
                            RedirectStandardOutput = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };
                        using (var process = Process.Start(psi))
                        {
                            string output = process.StandardOutput.ReadToEnd();
                            process.WaitForExit();
                            var match = Regex.Match(output, @"Server version:\s*Apache\/([^\s]+)");
                            if (match.Success)
                                return match.Groups[1].Value;
                        }
                    }
                }
                return "Apache not found";
            }
            catch
            {
                return "Error retrieving version";
            }
        }

        private void textBoxWampPath_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                    textBoxWampPath.Text = fbd.SelectedPath;
            }
        }

        private void buttonAddDomain_Click(object sender, EventArgs e)
        {
            using (var dialog = new DomainDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    dataGridViewDomains.Rows.Add(dialog.DomainName, dialog.DocumentRoot);
                }
            }
        }

        private void buttonRemoveDomain_Click(object sender, EventArgs e)
        {
            // Remove selected row
            if (dataGridViewDomains.SelectedRows.Count > 0)
            {
                dataGridViewDomains.Rows.RemoveAt(dataGridViewDomains.SelectedRows[0].Index);
            }
        }

        // Add this method to your frmWampConfigurator class
        private void buttonBrowseWampPath_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                    textBoxWampPath.Text = fbd.SelectedPath;
            }
        }

        // Resolve OpenSSL executable path. Search common WAMP locations, PATH, and known install locations.
        private string ResolveOpenSslPath(string wampPath)
        {
            // 1) Check typical WAMP apache bin folder (uses the textBoxApacheVersion content)
            if (!string.IsNullOrWhiteSpace(wampPath) && Directory.Exists(wampPath) && !string.IsNullOrWhiteSpace(textBoxApacheVersion.Text))
            {
                try
                {
                    string apacheFolderName = "apache" + textBoxApacheVersion.Text; // matches your folder naming style
                    string candidate = Path.Combine(wampPath, "bin", "apache", apacheFolderName, "bin", "openssl.exe");
                    if (File.Exists(candidate))
                        return candidate;
                }
                catch { /* ignore and continue searching */ }
            }

            // 2) Search entire WAMP tree (fast exit on first match)
            if (!string.IsNullOrWhiteSpace(wampPath) && Directory.Exists(wampPath))
            {
                try
                {
                    var found = Directory.EnumerateFiles(wampPath, "openssl.exe", SearchOption.AllDirectories).FirstOrDefault();
                    if (!string.IsNullOrEmpty(found))
                        return found;
                }
                catch { /* may throw on unauthorized dirs - ignore */ }
            }

            // 3) Check PATH environment variable
            var paths = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in paths)
            {
                try
                {
                    var candidate = Path.Combine(p.Trim(), "openssl.exe");
                    if (File.Exists(candidate))
                        return candidate;
                }
                catch { }
            }

            // 4) Check common OpenSSL install locations
            var common = new[]
            {
                @"C:\Program Files\OpenSSL-Win64\bin\openssl.exe",
                @"C:\Program Files\OpenSSL-Win32\bin\openssl.exe",
                @"C:\OpenSSL-Win64\bin\openssl.exe",
                @"C:\OpenSSL-Win32\bin\openssl.exe",
                @"C:\Program Files\Git\usr\bin\openssl.exe"
            };
            foreach (var c in common)
                if (File.Exists(c))
                    return c;

            return null;
        }

        // Add validation before running SSL generation
        private async void buttonGenerateSSL_Click(object sender, EventArgs e)
        {
            // Validate WAMP path
            if (string.IsNullOrWhiteSpace(textBoxWampPath.Text) || !Directory.Exists(textBoxWampPath.Text))
            {
                MessageBox.Show("Please select a valid WAMP path.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var domains = new List<(string Domain, string Root)>();
            foreach (DataGridViewRow row in dataGridViewDomains.Rows)
            {
                if (!row.IsNewRow)
                {
                    string domain = row.Cells[0].Value?.ToString();
                    string root = row.Cells[1].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(domain) && !string.IsNullOrWhiteSpace(root))
                        domains.Add((domain, root));
                }
            }

            if (domains.Count == 0)
            {
                MessageBox.Show("No domains to process.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check for existing domain entries in WAMP
            string wampPath = textBoxWampPath.Text;
            string apacheVhostPath = Path.Combine(wampPath, "bin", "apache", "apache"+textBoxApacheVersion.Text, "conf", "extra", "httpd-vhosts.conf"); // Adjust version as needed
            if (!File.Exists(apacheVhostPath))
            {
                MessageBox.Show("Could not find Apache vhosts file." + apacheVhostPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existingDomains = new List<string>();
            string vhostContent = File.ReadAllText(apacheVhostPath);
            foreach (var (domain, _) in domains)
            {
                if (vhostContent.Contains(domain, StringComparison.OrdinalIgnoreCase))
                    existingDomains.Add(domain);
            }

            if (existingDomains.Count > 0)
            {
                var result = MessageBox.Show(
                    $"The following domains already exist in WAMP:\n{string.Join("\n", existingDomains)}\n\nDo you want to delete their entries before adding fresh ones?",
                    "Confirm Domain Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    MessageBox.Show("Operation aborted by user.", "Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Remove existing domain entries from vhosts file
                var lines = File.ReadAllLines(apacheVhostPath).ToList();
                var newLines = new List<string>();
                bool skip = false;
                foreach (var line in lines)
                {
                    // Detect start of a domain block
                    if (existingDomains.Any(d => line.Contains(d, StringComparison.OrdinalIgnoreCase)))
                        skip = true;
                    if (!skip)
                        newLines.Add(line);
                    // Detect end of a domain block
                    if (skip && line.Trim().Equals("</VirtualHost>", StringComparison.OrdinalIgnoreCase))
                    {
                        skip = false;
                        continue;
                    }
                }
                File.WriteAllLines(apacheVhostPath, newLines);
            }

            // Resolve openssl location
            string opensslExe = ResolveOpenSslPath(wampPath);
            if (string.IsNullOrEmpty(opensslExe))
            {
                MessageBox.Show(
                    "OpenSSL executable not found. Please ensure openssl.exe is available in one of the following locations:\n\n" +
                    "- Inside WAMP's Apache bin directory (e.g., WAMP\\bin\\apache\\apacheX.X.X\\bin)\n" +
                    "- In a directory listed in your system's PATH environment variable.\n" +
                    "- In a standard installation folder (e.g., C:\\Program Files\\OpenSSL-Win64\\bin)\n\n" +
                    "Please install OpenSSL or configure your WAMP installation correctly.",
                    "OpenSSL Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Find openssl.cnf
            string opensslCfg = null;
            string opensslDir = Path.GetDirectoryName(opensslExe);
            var confPaths = new[]
            {
                Path.Combine(opensslDir, "openssl.cnf"),
                Path.Combine(opensslDir, "..", "openssl.cnf"),
                Path.Combine(opensslDir, "..", "conf", "openssl.cnf"),
                Path.Combine(opensslDir, "..", "ssl", "openssl.cnf"),
                Path.Combine(opensslDir, "..", "..", "ssl", "openssl.cnf")
            };
            foreach (var path in confPaths)
            {
                if (File.Exists(path))
                {
                    opensslCfg = path;
                    break;
                }
            }
            if (string.IsNullOrEmpty(opensslCfg))
            {
                MessageBox.Show("Could not find openssl.cnf configuration file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Paths
            string sslDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WampSSL");
            Directory.CreateDirectory(sslDir);

            // Build PowerShell script
            var sb = new StringBuilder();
            sb.AppendLine("# ============================================");
            sb.AppendLine("#  CLEAN & REBUILD ALL VHOSTS WITH SSL");
            sb.AppendLine("# ============================================");
            sb.AppendLine();
            sb.AppendLine($"$openssl   = \"{opensslExe}\"");
            sb.AppendLine($"$opensslCfg = \"{opensslCfg}\"");
            sb.AppendLine($"$apacheVhosts = \"{apacheVhostPath}\"");
            sb.AppendLine($"$sslFolder = \"{sslDir}\"");
            sb.AppendLine();
            sb.AppendLine("Write-Host \"`nCLEANING SSL DIRECTORY...\" -ForegroundColor Yellow");
            sb.AppendLine("Remove-Item \"$sslFolder\\*\" -Force -Recurse");
            sb.AppendLine("Write-Host \"SSL folder cleaned.\" -ForegroundColor Green");
            sb.AppendLine();
            sb.AppendLine("Write-Host \"`nRESETTING VHOSTS FILE...\" -ForegroundColor Yellow");
            sb.AppendLine("Set-Content $apacheVhosts -Value \"\" -Encoding UTF8");
            sb.AppendLine("Write-Host \"vhosts file cleared.\" -ForegroundColor Green");
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("# =================================");
            sb.AppendLine("#  DEFINE ALL HOSTS");
            sb.AppendLine("# =================================");
            sb.AppendLine("$sites = @(");
            foreach (var (domain, root) in domains)
            {
                string dir = root.Replace("\\", "/");
                sb.AppendLine($"    @{{ name=\"{domain}\";         dir=\"{dir}\" }}");
            }
            sb.AppendLine(")");
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("# =================================");
            sb.AppendLine("#  GENERATE SSL + VHOSTS");
            sb.AppendLine("# =================================");
            sb.AppendLine("foreach ($site in $sites) {");
            sb.AppendLine();
            sb.AppendLine("    $name = $site.name");
            sb.AppendLine("    $dir  = $site.dir.Replace(\"\\\", \"/\")");
            sb.AppendLine();
            sb.AppendLine("    $cert = \"$sslFolder\\$name.crt\"");
            sb.AppendLine("    $key  = \"$sslFolder\\$name.key\"");
            sb.AppendLine();
            sb.AppendLine("    Write-Host \"`nCreating SSL for $name ...\" -ForegroundColor Yellow");
            sb.AppendLine();
            sb.AppendLine("    # Generate ONLY if missing");
            sb.AppendLine("    if (!(Test-Path $cert) -or !(Test-Path $key)) {");
            sb.AppendLine("        & $openssl req -x509 -nodes -days 3650 -newkey rsa:2048 `");
            sb.AppendLine("            -keyout $key -out $cert `");
            sb.AppendLine("            -config $opensslCfg `");
            sb.AppendLine("            -subj \"/CN=$name\"");
            sb.AppendLine();
            sb.AppendLine("        Write-Host \"SSL files created for $name\" -ForegroundColor Green");
            sb.AppendLine("    } else {");
            sb.AppendLine("        Write-Host \"SSL already exists for $name\" -ForegroundColor Cyan");
            sb.AppendLine("    }");
            sb.AppendLine();
            sb.AppendLine("    # Add VirtualHost entry");
            sb.AppendLine("    $entry = @\"");
            sb.AppendLine("<VirtualHost *:443>");
            sb.AppendLine("    ServerName $name");
            sb.AppendLine();
            sb.AppendLine("    DocumentRoot \"$dir\"");
            sb.AppendLine("    <Directory \"$dir\">");
            sb.AppendLine("        Options Indexes FollowSymLinks");
            sb.AppendLine("        AllowOverride All");
            sb.AppendLine("        Require all granted");
            sb.AppendLine("    </Directory>");
            sb.AppendLine();
            sb.AppendLine("    SSLEngine on");
            sb.AppendLine("    SSLCertificateFile \"$cert\"");
            sb.AppendLine("    SSLCertificateKeyFile \"$key\"");
            sb.AppendLine("</VirtualHost>");
            sb.AppendLine();
            sb.AppendLine("@\"");
            sb.AppendLine();
            sb.AppendLine("    Add-Content $apacheVhosts $entry -Encoding UTF8");
            sb.AppendLine("    Write-Host \"Added vhost for $name\" -ForegroundColor Green");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("# -------------------------------");
            sb.AppendLine("Write-Host \"`n=====================================\"");
            sb.AppendLine("Write-Host \"ALL VIRTUAL HOSTS REBUILT SUCCESSFULLY!\"");
            sb.AppendLine("Write-Host \"Restart Apache from WAMP tray to apply.\"");
            sb.AppendLine("Write-Host \"=====================================`n\"");

            // Save script
            string scriptPath = Path.Combine(sslDir, "generate_ssl.ps1");
            File.WriteAllText(scriptPath, sb.ToString());

            // Run PowerShell as admin and capture output
            richTextBoxLog.Clear();
            richTextBoxLog.AppendText("Running SSL generation script...\n");

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\"",
                Verb = "runas",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            try
            {
                using (var process = Process.Start(psi))
                {
                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();
                    process.WaitForExit();

                    richTextBoxLog.AppendText(output);
                    if (!string.IsNullOrWhiteSpace(error))
                        richTextBoxLog.AppendText("\nERRORS:\n" + error);
                }
            }
            catch (Exception ex)
            {
                richTextBoxLog.AppendText($"Error: {ex.Message}\n");
            }
        }
    }
}
