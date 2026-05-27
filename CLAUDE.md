# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

WAMP SSL Automator — a single-project Windows Forms (.NET 8, `net8.0-windows`) desktop app that automates generating local SSL certificates and Apache vhost entries for a WampServer install.

Note: the README describes a broader feature set (local Root CA installed into the Windows Trust Store, hosts-file management, repair of `httpd.conf` / `httpd-ssl.conf`, HTTP→HTTPS redirects). The current code implements only a subset — per-domain self-signed certs via `openssl req -x509` and rebuilding `httpd-vhosts.conf`. Treat the README as the intended direction, not a description of current behavior.

## Build / run

```powershell
dotnet build MyWampSSL.sln
dotnet run --project MyWampSSL.csproj   # must be launched elevated; app.manifest requires administrator
```

There are no tests, no linter config, and no CI. The output is `WinExe`; startup is `MyWampSSL.Program` → `frmWampConfigurator`.

## Architecture

Three files carry essentially all the logic:

- `Program.cs` — standard WinForms entry point.
- `frmWampConfigurator.cs` — the main form. Owns the full pipeline in `buttonGenerateSSL_Click`:
  1. Validate WAMP path and read domain rows from `dataGridViewDomains`.
  2. Locate the Apache vhosts file at `{wamp}\bin\apache\apache{ApacheVersion}\conf\extra\httpd-vhosts.conf`. The Apache version string comes from `textBoxApacheVersion`, which is auto-populated on form load by shelling out to `httpd.exe -v` (`GetApacheVersion`).
  3. If any requested domain already appears in the vhosts file, prompt the user and strip the existing `<VirtualHost>…</VirtualHost>` blocks line-by-line.
  4. Resolve `openssl.exe` via `ResolveOpenSslPath` (WAMP apache bin → recursive WAMP scan → `PATH` → common install dirs) and locate a matching `openssl.cnf` nearby.
  5. Emit a PowerShell script into `%AppData%\WampSSL\generate_ssl.ps1` that generates per-domain key+cert and appends `<VirtualHost *:443>` blocks to the vhosts file, then run it with `powershell.exe -Verb runas` and stream stdout/stderr into `richTextBoxLog`.
- `DomainDialog.cs` — small modal for adding a `(DomainName, DocumentRoot)` row to the grid.

Key things to know before editing:

- **The PowerShell script is built as a string in C# and then executed.** Anything that needs to happen at SSL-generation time lives inside the `StringBuilder` in `buttonGenerateSSL_Click`, not in C# methods. Paths interpolated into it (`opensslExe`, `opensslCfg`, `apacheVhostPath`, `sslDir`, domain `dir`) are wrapped in `"…"` with no escaping — embedded quotes or backslash-quotes in those paths will break the generated script.
- **Cert/key output goes to `%AppData%\WampSSL\`, not to Apache's `conf\ssl` directory.** The vhosts entry references that AppData path directly via `SSLCertificateFile` / `SSLCertificateKeyFile`.
- **Admin elevation is required twice:** `app.manifest` forces the app itself to launch elevated, and the PowerShell child process is also launched with `Verb = "runas"`.
- **`async void` event handler:** `buttonGenerateSSL_Click` is `async void` and awaits `Process.Start(...).StandardOutput.ReadToEndAsync()`; exceptions surface only via the `try/catch` around the `Process.Start` block.
- **Designer files (`*.Designer.cs`, `*.resx`)** are owned by the WinForms designer — prefer editing them through Visual Studio rather than hand-editing unless the change is trivial.
