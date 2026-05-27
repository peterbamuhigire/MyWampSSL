using System.Text;
using System.Text.RegularExpressions;

namespace MyWampSSL;

public static class VhostsBuilder
{
    private static readonly Regex OpenTag  = new(@"^\s*<VirtualHost\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex CloseTag = new(@"^\s*</VirtualHost\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ServerNameLine = new(@"^\s*ServerName\s+(\S+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Merge(
        string existingContent,
        IEnumerable<(string Domain, string DocRoot)> sites,
        string sslDir)
    {
        var siteList = sites.ToList();
        var managed = new HashSet<string>(
            siteList.Select(s => s.Domain.Trim().ToLowerInvariant()),
            StringComparer.Ordinal);

        string preserved = StripBlocksForDomains(existingContent ?? "", managed);
        string fresh = BuildBlocks(siteList, sslDir);

        var sb = new StringBuilder(preserved.TrimEnd());
        if (sb.Length > 0) sb.AppendLine().AppendLine();
        sb.Append(fresh);
        return sb.ToString();
    }

    internal static string StripBlocksForDomains(string content, HashSet<string> domainsToStrip)
    {
        var lines = content.Split('\n');
        var output = new List<string>(lines.Length);
        int blockStart = -1;
        string? blockServerName = null;

        for (int i = 0; i < lines.Length; i++)
        {
            string raw = lines[i];
            string sansCr = raw.EndsWith('\r') ? raw[..^1] : raw;

            if (blockStart < 0)
            {
                output.Add(raw);
                if (OpenTag.IsMatch(sansCr))
                {
                    blockStart = output.Count - 1;
                    blockServerName = null;
                }
            }
            else
            {
                output.Add(raw);
                var m = ServerNameLine.Match(sansCr);
                if (m.Success) blockServerName = m.Groups[1].Value.Trim().ToLowerInvariant();

                if (CloseTag.IsMatch(sansCr))
                {
                    if (blockServerName != null && domainsToStrip.Contains(blockServerName))
                    {
                        output.RemoveRange(blockStart, output.Count - blockStart);
                        while (output.Count > 0 && string.IsNullOrWhiteSpace(output[^1].TrimEnd('\r')))
                            output.RemoveAt(output.Count - 1);
                    }
                    blockStart = -1;
                    blockServerName = null;
                }
            }
        }

        return string.Join('\n', output);
    }

    private static string BuildBlocks(IEnumerable<(string Domain, string DocRoot)> sites, string sslDir)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# ============================================================");
        sb.AppendLine($"# WampSSL managed block — generated {DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}");
        sb.AppendLine("# ============================================================");
        sb.AppendLine();

        string normSslDir = NormPath(sslDir);

        foreach (var (domain, docRoot) in sites)
        {
            if (string.IsNullOrWhiteSpace(domain) || string.IsNullOrWhiteSpace(docRoot)) continue;
            string d = domain.Trim();
            string root = NormPath(docRoot);
            string rootQ = Quote(root);

            sb.AppendLine("<VirtualHost *:80>");
            sb.AppendLine($"    ServerName {d}");
            sb.AppendLine($"    Redirect permanent / https://{d}/");
            sb.AppendLine("</VirtualHost>");
            sb.AppendLine();
            sb.AppendLine("<VirtualHost *:443>");
            sb.AppendLine($"    ServerName {d}");
            sb.AppendLine($"    DocumentRoot {rootQ}");
            sb.AppendLine();
            sb.AppendLine($"    <Directory {rootQ}>");
            sb.AppendLine("        Options Indexes FollowSymLinks");
            sb.AppendLine("        AllowOverride All");
            sb.AppendLine("        Require all granted");
            sb.AppendLine("    </Directory>");
            sb.AppendLine();
            sb.AppendLine("    SSLEngine on");
            sb.AppendLine($"    SSLCertificateFile {Quote($"{normSslDir}/{d}.crt")}");
            sb.AppendLine($"    SSLCertificateKeyFile {Quote($"{normSslDir}/{d}.key")}");
            sb.AppendLine();
            sb.AppendLine($"    ErrorLog \"logs/{d}-error.log\"");
            sb.AppendLine($"    CustomLog \"logs/{d}-access.log\" combined");
            sb.AppendLine("</VirtualHost>");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    internal static string NormPath(string p)
    {
        if (string.IsNullOrEmpty(p)) return string.Empty;
        string s = p.Replace('\\', '/');
        return s.TrimEnd('/');
    }

    private static string Quote(string s) => $"\"{s}\"";
}
