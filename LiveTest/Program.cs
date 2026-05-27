using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using MyWampSSL;

const string WampPath = @"C:\wamp64";

var Sites = new (string Domain, string DocRoot)[]
{
    ("test-site.peter",       @"C:\wamp64\www\test-site\public"),
    ("server.peter",          @"C:\wamp64\www\server-manager\public"),
    ("maduuka.peter",         @"C:\wamp64\www\maduuka"),
    ("dynapharm.peter",       @"C:\wamp64\www\dms_web"),
    ("demo.peter",            @"C:\wamp64\www\saas-seeder\public"),
    ("web.maduuka.peter",     @"C:\wamp64\www\maduuka-website\dist"),
    ("erp.longhorn.peter",    @"C:\wamp64\www\longhorn-erp\public"),
    ("aqar.peter",            @"C:\wamp64\www\Aqar-Property-MS\public"),
    ("academiapro.peter",     @"C:\wamp64\www\AcademiaPro\public"),
    ("medic8.peter",          @"C:\wamp64\www\Medic8\public"),
};

string apacheVer = DetectApacheVersion(WampPath) ?? throw new InvalidOperationException("no apache version");
string apacheDir = Path.Combine(WampPath, "bin", "apache", "apache" + apacheVer);
string opensslExe = Path.Combine(apacheDir, "bin", "openssl.exe");
string vhostsPath = Path.Combine(apacheDir, "conf", "extra", "httpd-vhosts.conf");
string httpdExe   = Path.Combine(apacheDir, "bin", "httpd.exe");
string sslDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WampSSL");

string logPath = @"C:\tmp\wampssl-livetest.log";
Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
using var logWriter = new StreamWriter(logPath, append: false);
void Log(string s) { Console.WriteLine(s); logWriter.WriteLine(s); logWriter.Flush(); }

try
{
    Log($"=== WampSSL live test  {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
    Log($"apacheVer: {apacheVer}");
    Log($"opensslExe: {opensslExe}");
    Log($"vhostsPath: {vhostsPath}");
    Log($"sslDir: {sslDir}");
    Log("");

    string backup = vhostsPath + ".bak." + DateTime.Now.ToString("yyyyMMddHHmmss");
    File.Copy(vhostsPath, backup, overwrite: true);
    Log($"vhosts backup -> {backup}");

    Directory.CreateDirectory(sslDir);
    var (caCert, caKey) = CertManager.EnsureRootCa(sslDir, opensslExe, Log);
    CertManager.InstallRootCa(caCert, Log);
    foreach (var (d, _) in Sites)
        CertManager.EnsureDomainCert(d, sslDir, opensslExe, caCert, caKey, Log);

    string existing = File.ReadAllText(vhostsPath);
    string content = VhostsBuilder.Merge(existing, Sites, sslDir);
    File.WriteAllText(vhostsPath, content);
    Log($"merged vhosts -> {vhostsPath}");

    HostsFileManager.SyncEntries(Sites.Select(s => s.Domain), Log);

    Log("");
    Log("running httpd -t ...");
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
    Log($"httpd -t exit={p.ExitCode}");
    if (!string.IsNullOrWhiteSpace(err)) Log("stderr: " + err.Trim());
    if (!string.IsNullOrWhiteSpace(@out)) Log("stdout: " + @out.Trim());
    if (p.ExitCode != 0) { Environment.ExitCode = 2; return; }

    Log("");
    string? svc = ApacheService.DiscoverServiceName();
    Log($"service: {svc}");
    if (svc is not null)
    {
        ApacheService.Restart(svc, Path.Combine(apacheDir, "logs"), Log);
        Log("");
        var verifyResults = HttpsVerifier.Verify(Sites.Select(s => s.Domain), Log);
        int bad = verifyResults.Count(r => !r.Ok);
        if (bad > 0) Log($"WARNING: {bad} domain(s) did not verify");
    }

    Log("");
    Log("OK");
}
catch (Exception ex)
{
    Log("");
    Log("FAIL: " + ex.GetType().Name + ": " + ex.Message);
    if (ex.InnerException != null) Log("  inner: " + ex.InnerException.Message);
    Log(ex.StackTrace ?? "");
    Environment.ExitCode = 1;
}

static string? DetectApacheVersion(string wampPath)
{
    string apacheBin = Path.Combine(wampPath, "bin", "apache");
    if (!Directory.Exists(apacheBin)) return null;
    return Directory.EnumerateDirectories(apacheBin)
        .Select(Path.GetFileName)
        .Where(n => n != null && n.StartsWith("apache", StringComparison.OrdinalIgnoreCase))
        .Select(n => n!.Substring("apache".Length))
        .OrderByDescending(v => v, StringComparer.Ordinal)
        .FirstOrDefault();
}
