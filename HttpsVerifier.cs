using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace MyWampSSL;

public sealed record HttpsVerifyResult(string Domain, bool Ok, int? StatusCode, string? Error);

public static class HttpsVerifier
{
    public static IReadOnlyList<HttpsVerifyResult> Verify(IEnumerable<string> domains, Action<string> log)
    {
        var unique = domains.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var results = new List<HttpsVerifyResult>(unique.Count);

        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) };

        log(Loc.F("log.verify.start", unique.Count));

        foreach (var d in unique)
        {
            try
            {
                using var response = client.GetAsync($"https://{d}/").Result;
                var code = (int)response.StatusCode;
                log(Loc.F("log.verify.ok", d, code));
                results.Add(new HttpsVerifyResult(d, true, code, null));
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                var message = inner.Message;
                log(Loc.F("log.verify.fail", d, message));
                results.Add(new HttpsVerifyResult(d, false, null, message));
            }
        }

        var okCount = results.Count(r => r.Ok);
        log(Loc.F("log.verify.result", okCount, results.Count));

        return results;
    }
}
