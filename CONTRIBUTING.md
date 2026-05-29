# Contributing to WAMP SSL Automator

Thanks for your interest in improving WAMP SSL Automator! Bug reports, feature
ideas, and pull requests are all welcome.

## Ground rules

- Be respectful. This project follows the [Code of Conduct](CODE_OF_CONDUCT.md).
- This tool runs **elevated** and modifies the Windows certificate store, the
  hosts file, and Apache config. Treat every change to those code paths as
  security-sensitive (see [SECURITY.md](SECURITY.md)).
- It targets **local development environments only** — never production servers.

## Prerequisites

- Windows 10 or 11.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- A working [WampServer](https://www.wampserver.com/en/) install for real-world
  testing (its bundled Apache ships the `openssl.exe` the app uses).
- Administrator rights to actually run the app (the manifest forces UAC).

## Build and run

```powershell
git clone https://github.com/peterbamuhigire/MyWampSSL.git
cd MyWampSSL

dotnet build MyWampSSL.csproj                 # debug build
dotnet build MyWampSSL.csproj -c Release      # release build

# Launch elevated (the manifest triggers UAC):
Start-Process bin\Release\net8.0-windows\MyWampSSL.exe -Verb RunAs
```

### Headless live test

`LiveTest/` is a console driver that exercises the same helpers without the UI,
useful for regression testing against a real WAMP install:

```powershell
dotnet build LiveTest\LiveTest.csproj -c Release
Start-Process LiveTest\bin\Release\net8.0-windows\LiveTest.exe -Verb RunAs -Wait
Get-Content C:\tmp\wampssl-livetest.log
```

Edit `LiveTest/Program.cs` to change the hardcoded site list before running.

## Project layout

See the **Repo layout** table in the [README](README.md#repo-layout). The short
version: almost all behavior lives in `frmWampConfigurator.cs` (orchestration +
rollback) and the helper classes `CertManager`, `VhostsBuilder`,
`HostsFileManager`, `ApacheService`, and `HttpsVerifier`.

> **Designer files** (`*.Designer.cs`, `*.resx`) are owned by the WinForms
> designer. Prefer editing them through Visual Studio rather than by hand unless
> the change is trivial.

## Submitting a pull request

1. Fork the repo and create a branch off `main` (`feature/...` or `fix/...`).
2. Make your change. Keep commits focused and write clear messages.
3. **Test against a real WAMP install** if you touched the cert, vhosts, hosts,
   or service code paths. Describe what you tested in the PR.
4. Make sure the project still builds: `dotnet build -c Release`.
5. Open the PR using the template. Link any related issue.

## Reporting bugs and requesting features

Use the [issue templates](https://github.com/peterbamuhigire/MyWampSSL/issues/new/choose).
For bugs, please include your Windows version, WampServer version, Apache
version, and the relevant lines from the in-app log.

## Security

Do **not** open a public issue for security vulnerabilities. Follow the private
disclosure process in [SECURITY.md](SECURITY.md).
