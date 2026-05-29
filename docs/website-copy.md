# WAMP SSL Automator — Website Copy

> Source copy for the project website / GitHub Pages landing page. Plain English, marketing-ready, ~2,000 words. Section headers double as suggested page sections.

---

## Hero

**Trusted local HTTPS for WampServer. One click. No more certificate warnings.**

WAMP SSL Automator turns your `http://myapp.test` development sites into fully trusted `https://` sites in seconds — with a real local Certificate Authority your browser actually believes, Apache vhosts wired up for you, your hosts file updated, Apache restarted, and every domain verified end-to-end. If anything goes wrong, it rolls itself back.

Free. Open source. Built for developers who are tired of clicking "Proceed anyway (unsafe)" twenty times a day.

**[⬇ Download for Windows]** · **[★ Star on GitHub](https://github.com/peterbamuhigire/MyWampSSL)** · **[Read the docs](https://github.com/peterbamuhigire/MyWampSSL#readme)**

---

## The problem

If you build on WampServer, you already know this dance.

Modern web apps assume HTTPS. OAuth callbacks, secure cookies, service workers, `SameSite=None`, the Payment Request API, geolocation, camera access, HTTP/2 — half of them silently refuse to work over plain `http://`. So you try to run your local sites over HTTPS, and you hit a wall:

- You generate a self-signed certificate, and the browser slaps a giant red **"Your connection is not private"** warning on it.
- You hand-edit `httpd-vhosts.conf`, fat-finger a directive, and Apache won't start — now your whole stack is down.
- You forget to add the domain to your Windows `hosts` file, so it doesn't resolve at all.
- You wrestle with OpenSSL command-line incantations, Subject Alternative Names, Extended Key Usage flags, and the cryptic reasons Chrome rejects certificates that "look fine."
- You finally get one site working, then have to do the whole thing again for the next project.

It's tedious, it's error-prone, and one wrong move takes your local environment offline. Most developers give up and just click through the warnings forever.

There's a better way.

---

## The solution

**WAMP SSL Automator does the entire job, correctly, in one click.**

Point it at your WampServer install, type in the domains you care about, and press **Generate SSL Configuration**. In a few seconds you get:

- A **local Root Certificate Authority** installed into the Windows trust store — so the certificates it issues are genuinely trusted, not self-signed warnings.
- **Per-domain certificates** with the exact modern profile browsers demand (SHA-256, RSA, Subject Alternative Name, `serverAuth` Extended Key Usage, 825-day validity).
- Your **Apache vhosts** merged — not overwritten — with clean `:443` SSL blocks and `:80 → :443` redirects.
- Your **Windows hosts file** updated so the domains resolve to localhost.
- **Apache restarted** automatically, after the config is validated.
- **Every domain fetched over HTTPS** to prove the chain is trusted and the server is actually answering.

And the safety net you'd build yourself if you had a spare afternoon:

- **It validates before it commits.** The tool runs `httpd -t` first. If your config wouldn't start, it never touches the running server.
- **It backs everything up.** Your vhosts file and hosts file are backed up, timestamped, every single run.
- **It rolls back on failure.** If Apache won't restart, it restores the old files, restarts with the known-good config, and tells you exactly what happened — including the tail of the Apache error log.

You go from "no SSL" to "green padlock, verified" without opening a terminal, a config file, or OpenSSL once.

---

## Why "trusted" is the whole point

Anyone can make a self-signed certificate in thirty seconds. The problem is that nobody trusts it — least of all your browser. That red warning screen isn't a formality; it's the browser correctly telling you the certificate has no chain of trust.

WAMP SSL Automator solves this the way the professionals do. It creates one **local Root CA** on your machine and installs it into the Windows certificate store, exactly once. Every per-domain certificate it issues afterward is **signed by that CA**. Because Windows — and therefore Edge and Chrome — trust the CA, they trust every certificate beneath it. No warnings. A real padlock. Green across the board.

The CA lives only on your machine. It never leaves, it's never uploaded anywhere, and it only signs the development domains you explicitly ask for. It's the same model used by professional tools, applied to your WAMP stack with zero ceremony.

---

## Features at a glance

**🔒 Genuinely trusted certificates**
A local Root CA installed into the Windows trust store. Browsers accept the certificates with no warning — not a yellow padlock, not an exception you have to click, an actual trusted connection.

**🧩 Modern certificate profile**
SHA-256 signatures, RSA-2048 domain keys, an RSA-4096 CA, Subject Alternative Name and Extended Key Usage extensions, and 825-day validity (the maximum browsers accept). Built to the spec Chrome and Edge enforce in 2026, not the loose rules of a decade ago.

**♻️ Idempotent — run it as often as you like**
Re-running with the same domains is completely safe. The CA is reused, still-valid certificates are reused, and the managed blocks in your hosts and vhosts files are cleanly replaced. No duplication, no drift, no mess.

**🛡️ Merge, never clobber**
Your existing `httpd-vhosts.conf` is preserved verbatim — your `localhost` block, your comments, your other projects. Only the domains *you* manage with this tool get touched, inside clearly marked sections.

**↩️ Backups and automatic rollback**
Every run timestamps a backup of both your vhosts and hosts files. If anything fails, the tool restores them and restarts Apache on the old config. Your environment is never left broken.

**✅ End-to-end verification**
After restarting Apache, the tool fetches each domain over HTTPS using the same trust chain your browser uses. You don't have to wonder if it worked — it tells you `N/N OK`.

**🔎 Auto-detection**
Finds your WAMP install (`C:\wamp64` or `C:\wamp`) and reads your exact Apache version straight from `httpd -v` on startup. Almost nothing to configure.

**🪟 One window, real-time log**
A single desktop window. Add your domains, press the button, and watch the entire pipeline stream by line-by-line so you can see precisely what changed.

---

## How it works

When you click **Generate SSL Configuration**, the tool runs this pipeline against your live WAMP install, in order:

1. **Backup** — timestamped copies of `httpd-vhosts.conf` and your Windows hosts file.
2. **Root CA** — generated once (RSA-4096, SHA-256, 10-year validity) and reused forever after.
3. **Trust** — the CA is installed into `LocalMachine\Root`, skipped automatically if it's already there.
4. **Certificates** — one per domain, signed by your CA, with SAN + EKU and 825-day validity. Still-valid certs are reused.
5. **Vhosts merge** — fresh `:80` redirect and `:443` SSL blocks appended inside a marked section; everything else left untouched.
6. **Hosts file** — `127.0.0.1 yourdomain` entries written atomically inside `# BEGIN WampSSL` / `# END WampSSL` markers.
7. **Validate** — `httpd -t` checks the config. If it fails, the tool rolls back and stops before touching the server.
8. **Restart** — the `wampapache` Windows service is restarted with status polling. If it won't come back, the tool rolls back and restores the working config.
9. **Verify** — each domain is fetched over HTTPS to confirm the chain is trusted and Apache is serving.

The whole thing runs on a background thread and streams every step to the on-screen log.

---

## Who it's for

- **WampServer developers** running multiple local projects on `.test`, `.local`, or custom domains.
- **PHP and full-stack devs** working with Laravel, Symfony, WordPress, Drupal, or any app that behaves differently — or breaks — without HTTPS.
- **Teams** who want every developer's local environment configured the same correct way, without a wiki page full of OpenSSL commands.
- **Anyone** who has ever clicked "Proceed to localhost (unsafe)" and wished it would just stop.

If you build for the web on Windows with WAMP, this was built for you.

---

## Quick start

1. **Download** the latest release, or build from source with `dotnet build -c Release`.
2. **Run as Administrator** — the app self-elevates; click **Yes** at the UAC prompt.
3. **Confirm your WAMP path** — `C:\wamp64` is filled in for you if it exists.
4. **Add your domains** — hostname plus document root, e.g. `myapp.test` → `C:\wamp64\www\myapp\public`.
5. **Click Generate SSL Configuration** and watch the log until you see `Verification: N/N OK`.

Open `https://myapp.test`. Green padlock. Done.

To remove a domain later, take it out of the list and re-run — its managed vhost block and hosts entry are cleanly removed.

---

## Requirements

- Windows 10 or 11.
- A working [WampServer](https://www.wampserver.com/en/) install (the bundled Apache ships the `openssl.exe` the tool uses).
- Administrator rights (needed to write to the certificate store, hosts file, and Apache config — the app prompts via UAC).
- The .NET 8 runtime, unless you grab the self-contained build that needs nothing pre-installed.

---

## Privacy and safety

**Everything stays on your machine.** WAMP SSL Automator has no servers, no accounts, no telemetry, and no network calls except the HTTPS check against your own localhost. Your Root CA and private keys are generated locally and never transmitted anywhere.

It's transparent about what it changes — your Apache vhosts, your Windows hosts file, and your Windows certificate store — and it's careful about all three: it backs them up, validates before committing, and rolls back on failure. It's intended for **local development environments**, and the full source is on GitHub for you to read, audit, and verify.

---

## Open source and free, forever

WAMP SSL Automator is released as open source under the MIT license. That means you can use it at work or at home, read every line of what it does, fork it, improve it, and ship those improvements back. There's no paid tier, no "pro" version, and nothing to unlock.

It's built and maintained in the open precisely because it touches sensitive parts of your system — your certificate store and your server config. You shouldn't have to trust a black box for that. You can read exactly what it does.

**[★ Star the repo](https://github.com/peterbamuhigire/MyWampSSL)** to follow along, **[open an issue](https://github.com/peterbamuhigire/MyWampSSL/issues)** if you hit a snag, and send a pull request if you'd like to make it better. Contributions, bug reports, and feature ideas are all welcome.

---

## FAQ

**Will my browser still show a warning?**
No. The certificates are signed by a Root CA installed in the Windows trust store, so Edge and Chrome trust them. (Firefox keeps its own store — flip `security.enterprise_roots.enabled` to `true` in `about:config` once and it will too.)

**Does it overwrite my existing Apache config?**
No. It merges. Only the domains you manage with the tool are added or replaced, inside clearly marked sections. Everything else is preserved, and every run is backed up first.

**What if Apache won't restart?**
The tool validates the config *before* restarting and rolls back automatically if the restart fails — restoring your old files and the working config, with the Apache error log included in the message.

**Do I need to know OpenSSL?**
Not at all. That's the entire point. You add domains and click a button.

**Is it really free?**
Yes — free and open source under the MIT license. No catch.

**Can I use it for production servers?**
No. It's designed for local development. Production sites should use a public CA such as [Let's Encrypt](https://letsencrypt.org/).

---

## About the author & contact

WAMP SSL Automator is built and maintained by **Peter Bamuhigire** (Tech Guy Peter) — a developer who got tired of clicking through certificate warnings and decided to fix it once, properly, for everyone.

Questions, feedback, consulting, or just want to say the tool saved you an afternoon? Get in touch:

- 🌐 Website: [www.techguypeter.com](https://www.techguypeter.com)
- ✉️ Email: [peter@techguypeter.com](mailto:peter@techguypeter.com)
- 💬 WhatsApp: [+256 784 464 178](https://wa.me/256784464178)
- 🐙 GitHub: [github.com/peterbamuhigire/MyWampSSL](https://github.com/peterbamuhigire/MyWampSSL)

For bugs and feature requests, the [GitHub issue tracker](https://github.com/peterbamuhigire/MyWampSSL/issues) is the fastest way to be heard. For security issues, please follow the private disclosure process in `SECURITY.md`.

---

## Final call to action

Stop fighting certificate warnings. Stop hand-editing config files and hoping Apache restarts. Get trusted local HTTPS on your WAMP sites in one click — and get back to building.

**[⬇ Download WAMP SSL Automator]** · **[★ Star it on GitHub](https://github.com/peterbamuhigire/MyWampSSL)**
