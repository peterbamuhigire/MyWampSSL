using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MyWampSSL;

public static class CertManager
{
    public static (string CertPath, string KeyPath) EnsureRootCa(
        string sslDir,
        string opensslExe,
        Action<string> log)
    {
        if (string.IsNullOrWhiteSpace(sslDir)) throw new ArgumentException("sslDir is required", nameof(sslDir));
        if (string.IsNullOrWhiteSpace(opensslExe)) throw new ArgumentException("opensslExe is required", nameof(opensslExe));

        Directory.CreateDirectory(sslDir);
        string caCert = Path.Combine(sslDir, "rootCA.crt");
        string caKey = Path.Combine(sslDir, "rootCA.key");

        if (File.Exists(caCert) && File.Exists(caKey))
        {
            log("Root CA already exists");
            return (caCert, caKey);
        }

        log($"Generating Root CA at {caCert}");
        string? cnf = FindOpensslCnf(opensslExe);
        var args = new List<string> { "req", "-x509", "-newkey", "rsa:4096", "-sha256", "-days", "3650", "-nodes",
            "-keyout", caKey, "-out", caCert,
            "-subj", "/CN=WampSSL Local Root CA/O=WampSSL/OU=Development" };
        if (cnf is not null) { args.Add("-config"); args.Add(cnf); }
        RunOpenssl(opensslExe, args.ToArray(), sslDir, log);

        log($"Wrote {caCert}");
        log($"Wrote {caKey}");
        return (caCert, caKey);
    }

    public static bool InstallRootCa(string caCertPemPath, Action<string> log)
    {
        if (!File.Exists(caCertPemPath))
            throw new FileNotFoundException("Root CA certificate not found", caCertPemPath);

        using var cert = new X509Certificate2(caCertPemPath);
        using var store = new X509Store(StoreName.Root, StoreLocation.LocalMachine);
        store.Open(OpenFlags.ReadWrite);

        var found = store.Certificates.Find(X509FindType.FindByThumbprint, cert.Thumbprint, false);
        if (found.Count > 0)
        {
            log($"Root CA already trusted (thumbprint {cert.Thumbprint})");
            return false;
        }

        log("Installing Root CA into LocalMachine\\Root");
        store.Add(cert);
        return true;
    }

    public static void EnsureDomainCert(
        string domain,
        string sslDir,
        string opensslExe,
        string caCertPemPath,
        string caKeyPemPath,
        Action<string> log)
    {
        if (string.IsNullOrWhiteSpace(domain)) throw new ArgumentException("domain is required", nameof(domain));
        if (string.IsNullOrWhiteSpace(sslDir)) throw new ArgumentException("sslDir is required", nameof(sslDir));
        if (string.IsNullOrWhiteSpace(opensslExe)) throw new ArgumentException("opensslExe is required", nameof(opensslExe));
        if (!File.Exists(caCertPemPath)) throw new FileNotFoundException("CA cert not found", caCertPemPath);
        if (!File.Exists(caKeyPemPath)) throw new FileNotFoundException("CA key not found", caKeyPemPath);

        Directory.CreateDirectory(sslDir);
        string keyPath = Path.Combine(sslDir, $"{domain}.key");
        string crtPath = Path.Combine(sslDir, $"{domain}.crt");
        string csrPath = Path.Combine(sslDir, $"{domain}.csr");
        string extPath = Path.Combine(sslDir, $"{domain}.ext");

        if (File.Exists(keyPath) && File.Exists(crtPath))
        {
            try
            {
                using var existing = new X509Certificate2(crtPath);
                using var ca = new X509Certificate2(caCertPemPath);
                if (string.Equals(existing.Issuer, ca.Subject, StringComparison.Ordinal)
                    && existing.NotAfter.ToUniversalTime() > DateTime.UtcNow.AddDays(30))
                {
                    log($"Certificate for {domain} still valid until {existing.NotAfter:yyyy-MM-dd} — skipping");
                    return;
                }
            }
            catch
            {
            }
        }

        log($"Issuing certificate for {domain}");

        RunOpenssl(opensslExe, new[]
        {
            "genrsa", "-out", keyPath, "2048"
        }, sslDir, log);
        log($"Wrote {keyPath}");

        string? csrCnf = FindOpensslCnf(opensslExe);
        var csrArgs = new List<string> { "req", "-new", "-key", keyPath, "-out", csrPath, "-subj", $"/CN={domain}" };
        if (csrCnf is not null) { csrArgs.Add("-config"); csrArgs.Add(csrCnf); }
        RunOpenssl(opensslExe, csrArgs.ToArray(), sslDir, log);

        File.WriteAllText(extPath,
            $"subjectAltName=DNS:{domain}{Environment.NewLine}extendedKeyUsage=serverAuth{Environment.NewLine}");

        try
        {
            RunOpenssl(opensslExe, new[]
            {
                "x509", "-req",
                "-in", csrPath,
                "-CA", caCertPemPath,
                "-CAkey", caKeyPemPath,
                "-CAcreateserial",
                "-out", crtPath,
                "-days", "825",
                "-sha256",
                "-extfile", extPath
            }, sslDir, log);
            log($"Wrote {crtPath}");
        }
        finally
        {
            TryDelete(csrPath);
            TryDelete(extPath);
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }

    private static string? FindOpensslCnf(string opensslExe)
    {
        string dir = Path.GetDirectoryName(opensslExe) ?? "";
        foreach (var rel in new[] { "openssl.cnf", @"..\conf\openssl.cnf", @"..\ssl\openssl.cnf", @"..\..\ssl\openssl.cnf" })
        {
            try
            {
                string full = Path.GetFullPath(Path.Combine(dir, rel));
                if (File.Exists(full)) return full;
            }
            catch { }
        }
        return null;
    }

    private static void RunOpenssl(string opensslExe, string[] args, string workingDir, Action<string> log)
    {
        var psi = new ProcessStartInfo
        {
            FileName = opensslExe,
            WorkingDirectory = workingDir,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        psi.EnvironmentVariables.Remove("OPENSSL_CONF");
        string? cnf = FindOpensslCnf(opensslExe);
        if (cnf is not null) psi.EnvironmentVariables["OPENSSL_CONF"] = cnf;
        foreach (var a in args) psi.ArgumentList.Add(a);

        log($"> {QuoteForLog(opensslExe)} {FormatArgsForLog(args)}");

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException($"Failed to start openssl: {opensslExe}");

        string stderr = proc.StandardError.ReadToEnd();
        string stdout = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit();

        if (proc.ExitCode != 0)
        {
            var sb = new StringBuilder();
            sb.Append("openssl failed with exit code ").Append(proc.ExitCode).Append('.');
            if (!string.IsNullOrWhiteSpace(stderr)) sb.AppendLine().Append(stderr.Trim());
            if (!string.IsNullOrWhiteSpace(stdout)) sb.AppendLine().Append(stdout.Trim());
            throw new InvalidOperationException(sb.ToString());
        }

        if (!string.IsNullOrWhiteSpace(stderr)) log(stderr.Trim());
    }

    private static string FormatArgsForLog(IEnumerable<string> args)
    {
        var sb = new StringBuilder();
        bool first = true;
        foreach (var a in args)
        {
            if (!first) sb.Append(' ');
            sb.Append(QuoteForLog(a));
            first = false;
        }
        return sb.ToString();
    }

    private static string QuoteForLog(string s)
    {
        if (string.IsNullOrEmpty(s)) return "\"\"";
        bool needsQuotes = false;
        foreach (var c in s) { if (char.IsWhiteSpace(c) || c == '"') { needsQuotes = true; break; } }
        if (!needsQuotes) return s;
        return "\"" + s.Replace("\"", "\\\"") + "\"";
    }
}
