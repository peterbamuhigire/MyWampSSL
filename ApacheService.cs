using System;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;

namespace MyWampSSL;

public static class ApacheService
{
    public static string? DiscoverServiceName()
    {
        return ServiceController.GetServices()
            .FirstOrDefault(s => s.ServiceName.StartsWith("wampapache", StringComparison.OrdinalIgnoreCase))
            ?.ServiceName;
    }

    public static void Restart(string serviceName, string? apacheLogsDir, Action<string> log)
    {
        using var sc = new ServiceController(serviceName);
        var timeout = TimeSpan.FromSeconds(30);

        if (sc.Status != ServiceControllerStatus.Stopped)
        {
            log(Loc.F("log.svc.stopping", serviceName));
            try
            {
                if (sc.Status != ServiceControllerStatus.StopPending)
                {
                    sc.Stop();
                }
                sc.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
            }
            catch (Exception ex)
            {
                throw BuildFailure(serviceName, "stop", ex, apacheLogsDir);
            }
            log(Loc.T("log.svc.stopped"));
        }

        log(Loc.F("log.svc.starting", serviceName));
        try
        {
            sc.Refresh();
            if (sc.Status != ServiceControllerStatus.Running && sc.Status != ServiceControllerStatus.StartPending)
            {
                sc.Start();
            }
            sc.WaitForStatus(ServiceControllerStatus.Running, timeout);
        }
        catch (Exception ex)
        {
            throw BuildFailure(serviceName, "start", ex, apacheLogsDir);
        }
        log(Loc.T("log.svc.running"));
    }

    private static InvalidOperationException BuildFailure(string name, string action, Exception ex, string? apacheLogsDir)
    {
        var sb = new StringBuilder();
        sb.Append($"Apache service '{name}' failed to {action}: {ex.Message}");

        if (!string.IsNullOrEmpty(apacheLogsDir))
        {
            var errorLog = Path.Combine(apacheLogsDir, "error.log");
            if (File.Exists(errorLog))
            {
                try
                {
                    using var fs = new FileStream(errorLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var reader = new StreamReader(fs);
                    var lines = new System.Collections.Generic.List<string>();
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                    var tail = lines.Skip(Math.Max(0, lines.Count - 20));
                    sb.AppendLine();
                    sb.AppendLine("--- error.log tail ---");
                    foreach (var l in tail)
                    {
                        sb.AppendLine(l);
                    }
                }
                catch
                {
                }
            }
        }

        return new InvalidOperationException(sb.ToString(), ex);
    }
}
