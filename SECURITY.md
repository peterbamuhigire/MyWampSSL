# Security Policy

WAMP SSL Automator runs with **administrator privileges** and modifies
security-sensitive parts of the system:

- the Windows certificate trust store (`LocalMachine\Root`),
- the Windows `hosts` file,
- Apache configuration (`httpd-vhosts.conf`),
- and it generates a local Root Certificate Authority and private keys under
  `%AppData%\WampSSL\`.

Because of this, we take security reports seriously and ask that you disclose
them responsibly.

## Supported versions

| Version | Supported |
| ------- | --------- |
| Latest release | ✅ |
| Older releases | ❌ (please upgrade) |

## Reporting a vulnerability

**Please do not open a public GitHub issue for security vulnerabilities.**

Instead, report privately using one of:

1. **GitHub private advisory** (preferred) — go to the repository's
   **Security → Report a vulnerability** tab to open a private draft advisory.
2. **Email** — peter.bamuhigire@gmail.com with the subject line
   `[SECURITY] WAMP SSL Automator`.

Please include:

- a description of the issue and its impact,
- steps to reproduce (and a proof of concept if you have one),
- affected version(s),
- and any suggested remediation.

## What to expect

- We aim to acknowledge your report within **5 business days**.
- We will work with you to validate and reproduce the issue.
- Once a fix is available, we will publish a new release and credit you in the
  release notes unless you prefer to remain anonymous.

## Scope and threat model

This tool is intended for **local development environments only**. It is not
designed to be exposed to untrusted networks or used on production servers.
The local Root CA and private keys never leave your machine and are not
transmitted anywhere.

Examples of in-scope reports:

- Improper handling of untrusted input that could lead to code execution or
  privilege escalation.
- Path/quote handling flaws in the generated commands or config that could be
  abused to write outside intended locations.
- Weaknesses in the certificate generation profile.

Out of scope:

- Issues that require an already-compromised administrator account.
- Use of the tool on production servers (explicitly unsupported).
