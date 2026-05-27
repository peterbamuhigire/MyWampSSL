using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace MyWampSSL;

public static class HostsFileManager
{
    private const string BeginMarker = "# BEGIN WampSSL — managed block, do not edit";
    private const string EndMarker = "# END WampSSL";

    private static readonly Regex DomainRegex = new(
        @"^[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)+$",
        RegexOptions.Compiled);

    public static int SyncEntries(IEnumerable<string> domains, Action<string> log)
    {
        if (domains is null) throw new ArgumentNullException(nameof(domains));
        if (log is null) throw new ArgumentNullException(nameof(log));

        string hostsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            "drivers", "etc", "hosts");

        string existing = File.Exists(hostsPath) ? File.ReadAllText(hostsPath) : string.Empty;

        string[] lines = existing.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].EndsWith("\r")) lines[i] = lines[i][..^1];
        }

        int beginIdx = -1, endIdx = -1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (beginIdx == -1 && lines[i].Trim() == BeginMarker) beginIdx = i;
            else if (beginIdx != -1 && lines[i].Trim() == EndMarker) { endIdx = i; break; }
        }

        List<string> preserved = new();
        if (beginIdx >= 0 && endIdx >= 0)
        {
            for (int i = 0; i < beginIdx; i++) preserved.Add(lines[i]);
            int after = endIdx + 1;
            if (after < lines.Length && lines[after].Length == 0) after++;
            for (int i = after; i < lines.Length; i++) preserved.Add(lines[i]);
            log("Hosts file: removed existing WampSSL block");
        }
        else if (beginIdx >= 0 || endIdx >= 0)
        {
            log("Hosts file: WARNING — found only one of the BEGIN/END markers; leaving existing content intact and appending a fresh block");
            preserved.AddRange(lines);
        }
        else
        {
            log("Hosts file: no prior WampSSL block found");
            preserved.AddRange(lines);
        }

        while (preserved.Count > 0 && preserved[^1].Length == 0)
            preserved.RemoveAt(preserved.Count - 1);

        List<string> validDomains = new();
        HashSet<string> seen = new(StringComparer.Ordinal);
        foreach (string raw in domains)
        {
            if (raw is null) { log("Hosts file: WARNING — skipping null domain entry"); continue; }
            string d = raw.Trim().ToLowerInvariant();
            if (d.Length == 0) { log("Hosts file: WARNING — skipping empty domain entry"); continue; }
            if (!DomainRegex.IsMatch(d)) { log($"Hosts file: WARNING — skipping invalid domain '{raw}'"); continue; }
            if (seen.Add(d)) validDomains.Add(d);
        }

        StringBuilder sb = new();
        for (int i = 0; i < preserved.Count; i++)
        {
            sb.Append(preserved[i]);
            sb.Append("\r\n");
        }

        if (validDomains.Count > 0)
        {
            if (preserved.Count > 0) sb.Append("\r\n");
            sb.Append(BeginMarker).Append("\r\n");
            sb.Append("# Generated ").Append(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")).Append("\r\n");
            foreach (string d in validDomains)
                sb.Append("127.0.0.1 ").Append(d).Append("\r\n");
            sb.Append(EndMarker).Append("\r\n");
        }

        string finalContent = sb.ToString();
        string dir = Path.GetDirectoryName(hostsPath)!;
        string tempPath = Path.Combine(dir, "hosts.wampssl.tmp");
        UTF8Encoding utf8NoBom = new(false);

        try
        {
            File.WriteAllText(tempPath, finalContent, utf8NoBom);

            if (File.Exists(hostsPath))
            {
                try
                {
                    File.Replace(tempPath, hostsPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
                }
                catch
                {
                    File.Move(tempPath, hostsPath, overwrite: true);
                }
            }
            else
            {
                File.Move(tempPath, hostsPath, overwrite: true);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            throw new IOException("hosts file write denied — run the app as Administrator", ex);
        }
        catch
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            throw;
        }

        log($"Hosts file: added {validDomains.Count} entries");
        return validDomains.Count;
    }
}
