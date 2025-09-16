# WAMP SSL Automator

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://github.com/) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

A simple but powerful Windows Forms tool for developers to fully automate the tedious and error-prone process of setting up a trusted SSL/HTTPS environment on a local WAMP server.

This application handles everything from creating a local Certificate Authority to configuring Apache and the Windows hosts file, turning a multi-hour headache into a one-click process.



---

## Features

* **One-Click Setup:** Automates the entire SSL configuration process with a single button press.
* **Local Root CA:** Generates a local Root Certificate Authority (CA) and automatically installs it in the Windows Trust Store, eliminating browser security warnings.
* **Domain Certificate Generation:** Creates unique, trusted SSL certificates for each of your local development domains.
* **Apache Auto-Configuration:**
    * Intelligently repairs common WAMP configuration issues (`httpd.conf`, `httpd-ssl.conf`).
    * Ensures `Listen 443` is active and disables conflicting default settings.
    * Generates a clean `httpd-vhosts.conf` file from scratch.
* **Automatic HTTPS Redirects:** Configures all port 80 virtual hosts to automatically redirect to their HTTPS equivalent.
* **Hosts File Management:** Automatically adds and cleans up entries in the Windows `hosts` file.
* **Real-time Logging:** Provides a detailed log of all operations, making troubleshooting simple.

---

## Prerequisites

* Windows 10 or newer.
* [WampServer](https://www.wampserver.com/en/) installed.
* .NET Framework 4.7.2 or later.

---

## How to Use

1.  **Download:** Grab the latest `.exe` from the [Releases](https://github.com/) page.
2.  **Run as Administrator:** Right-click `WampSslAutomator.exe` and select **"Run as administrator"**. This is required to modify system files and the certificate store.
3.  **Configure Paths:** Verify that the WAMP installation path and Apache version folder are correct.
4.  **Add Domains:** Use the "Add Domain" button to populate the grid with your local domain names and their full document root paths.
5.  **Generate:** Click the **"Generate SSL Configuration"** button.
6.  **Restart WAMP:** Once the tool reports success, start or restart your WAMP server services. Your local sites will now be running on HTTPS!

---

## How It Works

The tool follows a robust, multi-step process to ensure a working configuration:

1.  **System Audit:** It first reads the core Apache configuration files (`httpd.conf`, `httpd-ssl.conf`) and automatically fixes common issues like missing `Include` directives, duplicate `Listen` commands, and conflicting default virtual hosts.
2.  **Cleanup:** It cleans the Windows `hosts` file of any old entries and clears the Apache `ssl` directory.
3.  **Root CA Creation:** It generates a new Root CA and uses C#'s `X509Store` class to install it into the Windows `Trusted Root Certification Authorities` store. This is the key step to making all subsequent certificates trusted.
4.  **Certificate Generation:** For each domain you've listed, it uses the `openssl.exe` that comes with WAMP to generate a private key and a certificate, which is then signed by the newly created Root CA.
5.  **Configuration Generation:** It creates a complete `httpd-vhosts.conf` file in memory with proper redirects and correct, forward-slashed paths before writing it to disk.
6.  **Hosts File Update:** Finally, it adds the new `127.0.0.1 -> yourdomain.name` mappings to the Windows `hosts` file.

---

## Disclaimer

This tool is designed to modify system files, including Apache configuration files, the Windows `hosts` file, and the Windows Certificate Store. It is intended for local development environments only. While tested, you use this tool at your own risk. It is always a good idea to back up your Apache `conf` directory before running.