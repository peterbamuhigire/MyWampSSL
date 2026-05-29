# WAMP SSL Automator

A Windows Forms tool that takes the pain out of running local WAMP development sites over trusted HTTPS. One button does the entire pipeline: local Root CA, per-domain certificates, Apache vhost merge, hosts file, service restart, and end-to-end verification — with automatic rollback if something fails.

Designed for the local-dev case where you have several `.peter`, `.local`, or `.test` domains pointing at WAMP and you want browsers to stop nagging about certificates.

## What it does

When you click **Generate SSL Configuration**, the app — in this order — runs the following pipeline against your live WAMP install:

1. **Backs up** `httpd-vhosts.conf` (next to the original, timestamped) and the Windows hosts file (`%TEMP%\wampssl-hosts.bak.<ts>`).
2. **Generates a local Root CA** (RSA 4096, SHA-256, 10-year validity) once at `%AppData%\WampSSL\rootCA.{crt,key}`. Reused on subsequent runs.
3. **Installs the Root CA** into the Windows `LocalMachine\Root` trust store via `X509Store` — idempotent (skipped on subsequent runs by thumbprint match).
4. **Issues per-domain certificates** signed by the Root CA, with the `SubjectAltName=DNS:<domain>` and `extendedKeyUsage=serverAuth` extensions modern browsers require. 825-day validity. Existing certs are reused if still valid and signed by the current CA (≥30 days from expiry).
5. **Merges new vhost blocks** into `httpd-vhosts.conf`. Only blocks whose `ServerName` matches one of your new domains are removed; everything else — `<VirtualHost _default_:80>` for localhost, unrelated vhosts, your comments — is preserved verbatim. Fresh `:80` redirect blocks and `:443` SSL blocks are appended at the end inside a marked WampSSL section.
6. **Updates the Windows hosts file** with `127.0.0.1 <domain>` entries inside `# BEGIN WampSSL` / `# END WampSSL` markers, written atomically (temp file + `File.Replace`). Re-runs cleanly replace the block; everything outside the markers is left alone.
7. **Validates** the Apache config with `httpd -t`. **If this fails: rolls back both files and aborts** before touching the service.
8. **Restarts** the `wampapache*` Windows service via `ServiceController` with status polling (auto-discovers the service name — `wampapache64`, `wampapache`, etc.). **If the service won't restart: rolls back, restarts with old config, aborts.** Error log tail is included in the failure message.
9. **Verifies each domain** over HTTPS using the default Windows trust chain (same as the browser). Any 2xx/3xx/4xx/5xx response counts as success — only network/TLS failures count as failures. Verification failures **warn but do not roll back**, since the cause is usually app-level (the cert and Apache config are already known-good).

The whole pipeline runs on a background thread, streaming log lines to the UI in real time.

## Features

- **Trusted certificates, not self-signed.** Per-domain certs are signed by a local Root CA that's installed once into the Windows trust store. Browsers (Edge, Chrome, Firefox-with-OS-trust-enabled) accept them with no warning.
- **Modern cert profile.** SHA-256, RSA-2048 domain keys, RSA-4096 CA, SAN + EKU extensions, 825-day domain validity (Apple's max), 10-year CA.
- **Idempotent.** Re-running with the same domains is safe: CA reused, valid certs reused, hosts block cleanly replaced, vhost block cleanly replaced.
- **Merge, not replace.** Your existing `httpd-vhosts.conf` content is preserved. Only your managed domains get replaced.
- **Backups + rollback.** Every run backs up vhosts and hosts; failures trigger automatic restoration and a service restart.
- **End-to-end verification.** After restart, each domain is fetched over HTTPS to confirm the chain is trusted and Apache is serving.
- **Auto-detect.** WAMP install path (`C:\wamp64` or `C:\wamp`) and Apache version (parsed from `httpd -v`) are detected on form load.
- **Bilingual (English / French).** A compact `EN | FR` toggle in the top-right switches the entire UI — labels, buttons, dialogs, message boxes, and the live pipeline log — instantly, no restart. English is the default; your choice is remembered in `%AppData%\WampSSL\language.txt`. Adding another language is a single dictionary in `Localization.cs`.

## Prerequisites

- Windows 10 or 11.
- A working [WampServer](https://www.wampserver.com/en/) install (the bundled Apache must include `openssl.exe`, which the WAMP installer ships under `bin\apache\apacheX.Y.Z\bin\`).
- .NET 8 runtime (or build from source).
- Administrator rights — the app's manifest auto-elevates, but you need to click **Yes** at the UAC prompt. Required for writing to `LocalMachine\Root`, the hosts file, and Apache config.

## How to use

1. **Build** (or grab the release): `dotnet build -c Release` produces `bin\Release\net8.0-windows\MyWampSSL.exe`.
2. **Run as Administrator.** The manifest forces UAC.
3. **Confirm the WAMP path** — `C:\wamp64` is filled in automatically if present. The Apache version field populates as soon as the path is valid.
4. **Add domains.** Click *Add Domain*, enter the hostname (e.g. `myapp.peter`) and document root (e.g. `C:\wamp64\www\myapp\public`). Repeat for as many sites as you want.
5. **Click *Generate SSL Configuration*.** Watch the log. You're done when you see `Verification: N/N OK`.

> **Language:** use the `EN | FR` toggle in the top-right corner to switch the whole interface between English and French at any time. The setting is remembered between sessions.

If you want to remove a domain, take it out of the grid and re-run — its WampSSL-managed vhost block and hosts entry will be cleanly removed on the next merge. (Its cert files stay on disk; delete them from `%AppData%\WampSSL\` if you want them gone.)

## Repo layout

| File | Purpose |
| --- | --- |
| `frmWampConfigurator.cs` | Main form, button click orchestration, validation, rollback. |
| `CertManager.cs` | Root CA generation + trust-store install, per-domain cert signing. Unsets stray `OPENSSL_CONF`. |
| `HostsFileManager.cs` | Idempotent marker-block edits to the Windows hosts file, atomic write. |
| `VhostsBuilder.cs` | `Merge(existing, sites, sslDir)` — strips matching vhost blocks, appends fresh `:80` + `:443` blocks. |
| `ApacheService.cs` | `wampapache*` service discovery + restart with polling and error-log tail on failure. |
| `HttpsVerifier.cs` | Per-domain HTTPS GET via default Windows trust chain. |
| `DomainDialog.cs` | Small modal for adding `(domain, docroot)` rows. |
| `Localization.cs` | `Loc` string table (English + French), language persistence, culture switching, and the `LanguageChanged` event. |
| `LanguageSwitcher.cs` | The themed `EN / FR` segmented toggle control. |
| `Program.cs` | WinForms entry point. |
| `LiveTest/` | Standalone console driver that exercises the same helpers headlessly (admin-elevated). Useful for regression and CI. |

## Build and run from source

```powershell
dotnet build MyWampSSL.csproj                                  # debug build
dotnet build MyWampSSL.csproj -c Release                       # release build
# Then launch elevated (manifest triggers UAC):
Start-Process bin\Release\net8.0-windows\MyWampSSL.exe -Verb RunAs
```

To run the headless live-test driver against your real WAMP:

```powershell
dotnet build LiveTest\LiveTest.csproj -c Release
Start-Process LiveTest\bin\Release\net8.0-windows\LiveTest.exe -Verb RunAs -Wait
Get-Content C:\tmp\wampssl-livetest.log
```

Edit `LiveTest\Program.cs` to change the hardcoded site list before running.

## Known gotchas

- **`OPENSSL_CONF` pollution.** Some installers (notably PostgreSQL's psqlODBC driver) set a system-wide `OPENSSL_CONF` env var pointing at a file that may not exist. The app explicitly resets `OPENSSL_CONF` to WAMP's own `openssl.cnf` for every openssl invocation, so this is handled — but worth knowing if you're debugging.
- **Firefox** has its own trust store and may not pick up the Root CA from `LocalMachine\Root` unless you enable `security.enterprise_roots.enabled` in `about:config`. Edge and Chrome use the Windows store directly and just work.
- **Multiple Apache versions** under `C:\wamp64\bin\apache\` — the app uses whichever version string is in the textbox; the auto-detect picks the first matching install. Override manually if you've got multiple.
- **The hosts file `WampSSL` block uses an em-dash** (`—`) in the marker line. Hosts files are read past `#` as comments by the Windows DNS Client; the em-dash is fine. If you edit by hand, leave the markers verbatim or the next run won't recognise them.

## Disclaimer

This tool modifies system files: `httpd-vhosts.conf` in your Apache install, the Windows hosts file, and the Windows certificate store. Intended for local development environments only. While automated rollback handles common failure modes, back up your `conf/` directory before first use if you've heavily customised it.

## License

MIT.
