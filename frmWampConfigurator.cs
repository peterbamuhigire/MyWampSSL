using System;
using System.Diagnostics;
using System.IO;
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
                    string domain = row.Cells["DomainName"].Value?.ToString();
                    string root = row.Cells["DocumentRoot"].Value?.ToString();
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
            string apacheVhostPath = Path.Combine(wampPath, "bin", "apache", "apache2.4.54", "conf", "extra", "httpd-vhosts.conf"); // Adjust version as needed
            if (!File.Exists(apacheVhostPath))
            {
                MessageBox.Show("Could not find Apache vhosts file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            // Paths
            string sslDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WampSSL");
            Directory.CreateDirectory(sslDir);
            string rootKey = Path.Combine(sslDir, "WampLocalRootCA.key");
            string rootCert = Path.Combine(sslDir, "WampLocalRootCA.pem");

            // Build PowerShell script
            var sb = new StringBuilder();
            sb.AppendLine("$ErrorActionPreference = 'Stop'");
            sb.AppendLine($"$sslDir = \"{sslDir}\"");
            sb.AppendLine("Set-Location $sslDir");

            // Stage 1: Create Root CA
            sb.AppendLine("if (!(Test-Path 'WampLocalRootCA.key')) {");
            sb.AppendLine("  Write-Output 'Generating Root CA private key...'");
            sb.AppendLine("  openssl genrsa -out WampLocalRootCA.key 4096");
            sb.AppendLine("}");
            sb.AppendLine("if (!(Test-Path 'WampLocalRootCA.pem')) {");
            sb.AppendLine("  Write-Output 'Generating Root CA certificate...'");
            sb.AppendLine("  openssl req -x509 -new -nodes -key WampLocalRootCA.key -sha256 -days 3650 -out WampLocalRootCA.pem -subj \"/C=US/ST=Local/L=Local/O=WampLocalCA/CN=WampLocalCA\"");
            sb.AppendLine("}");

            // Stage 2: Trust Root CA
            sb.AppendLine("Write-Output 'Importing Root CA certificate to Windows trust store...'");
            sb.AppendLine("Import-Certificate -FilePath WampLocalRootCA.pem -CertStoreLocation Cert:\\LocalMachine\\Root | Out-Null");

            // Stage 3: Issue certificates for each domain
            foreach (var (domain, root) in domains)
            {
                string domainKey = $"{domain}.key";
                string domainCsr = $"{domain}.csr";
                string domainCrt = $"{domain}.crt";
                sb.AppendLine($"Write-Output 'Generating private key for {domain}...'");
                sb.AppendLine($"openssl genrsa -out \"{domainKey}\" 2048");
                sb.AppendLine($"Write-Output 'Generating CSR for {domain}...'");
                sb.AppendLine($"openssl req -new -key \"{domainKey}\" -out \"{domainCsr}\" -subj \"/C=US/ST=Local/L=Local/O=WampLocalCA/CN={domain}\"");
                sb.AppendLine($"Write-Output 'Signing certificate for {domain}...'");
                sb.AppendLine($"openssl x509 -req -in \"{domainCsr}\" -CA WampLocalRootCA.pem -CAkey WampLocalRootCA.key -CAcreateserial -out \"{domainCrt}\" -days 825 -sha256");
            }
            sb.AppendLine("Write-Output 'All certificates generated.'");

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
