---
name: Bug report
about: Report something that isn't working
title: "[Bug] "
labels: bug
assignees: ''
---

## Describe the bug

A clear and concise description of what went wrong.

## To reproduce

Steps to reproduce the behavior:

1. WAMP path: `...`
2. Domains added: `...`
3. Clicked **Generate SSL Configuration**
4. Saw error: `...`

## Expected behavior

What you expected to happen.

## In-app log

Paste the relevant lines from the on-screen log (the `richTextBoxLog` output).
Redact anything sensitive.

```
<log here>
```

## Environment

- Windows version: <e.g. Windows 11 23H2>
- WampServer version: <e.g. 3.3.x>
- Apache version (shown in the app): <e.g. 2.4.x>
- App version / commit: <e.g. v1.0.0 or git SHA>
- Build type: <self-contained release / built from source>

## Additional context

Backups are written next to `httpd-vhosts.conf` and to `%TEMP%\wampssl-hosts.bak.*`
— mention if rollback ran and whether it restored cleanly.
