# QPA — Free Distribution and Update Policy

## Free access

Qaem Print Assistant is free for everyone to download and use, including for personal,
educational, organisational and commercial work. There are no paid editions, feature
paywalls, activation codes, subscriptions, trials, accounts, device quotas or online
licensing service. No server is needed for normal printing and document preparation.

The published application is freeware. The source-code ownership and reuse terms are
described in the repository's [LICENSE](../LICENSE); free application use does not, by
itself, make the source code an OSI-licensed open-source project.

## In-app stable updates

The WPF application uses the public GitHub Releases API:

`https://api.github.com/repos/abbasjj32-lang/qaem-print-assistant/releases/latest`

The updater follows this contract:

1. After the main window is displayed, QPA checks the latest stable release in the
   background. A manual **Check for updates** command is also available.
2. Only non-draft, non-prerelease releases are considered by the stable updater.
3. Stable release tags use the semantic format `vMAJOR.MINOR.PATCH`, for example
   `v1.0.0`. The release must contain `QPA-Setup-win-x64.exe` and
   `SHA256SUMS.txt`.
4. If a newer version exists, QPA shows its version and release notes. The user may
   install it immediately or postpone it.
5. After consent, QPA downloads the installer and checksum over HTTPS, verifies the
   SHA-256 hash, then launches Inno Setup in quiet upgrade mode.
6. The installer uses the same application ID and per-user installation path. It
   updates application files in place; it does not require the user to uninstall the
   previous version or manually download/reinstall it.
7. Preferences are kept in the user's Local AppData directory, outside the install
   directory, so normal application upgrades preserve them.

The updater never silently installs a release, never forces a restart, and never blocks
the app's ordinary offline functions when GitHub is unavailable. The user can dismiss
an update prompt and continue working. A cancelled, failed or checksum-mismatched
download must not launch the installer or change the current installation.

## Publishing a stable release

A maintainer publishes a stable release by pushing a version tag such as `v1.0.0`.
GitHub Actions then:

- builds the self-contained Windows x64 application;
- stamps the assembly and installer with the tag version;
- creates the setup executable and portable ZIP;
- creates SHA-256 checksums;
- publishes a non-prerelease GitHub Release with all three assets.

Preview builds remain prereleases and are never offered by the stable in-app updater.
The workflow contains no customer secrets, GitHub personal access tokens or license
signing keys; the built-in `GITHUB_TOKEN` is used only by GitHub Actions to publish
public release assets.

## Integrity and security notes

The updater requires HTTPS and checks the downloaded installer against the SHA-256
checksum shipped with the same release. This detects incomplete or corrupted downloads.
A checksum hosted alongside an installer is not an independent publisher signature;
a future production release should also use Windows Authenticode code signing and
verify the trusted publisher before launching the installer.

The app must not request GitHub write permissions. It only reads public release data
and assets. GitHub rate limits or network failures are handled as non-fatal update
check failures.

## Data and privacy

QPA does not upload users' images, documents, text, printer jobs or local settings.
The update check sends a normal HTTPS request to GitHub for public release information.
No account identifier, activation request, hardware fingerprint or private credential
is required.
