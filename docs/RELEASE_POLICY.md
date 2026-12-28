# Release and Distribution Policy

## Release channels
- **Preview:** Controlled testing only; may contain incomplete features.
- **Stable:** Signed installer, documented compatibility, and completed release checks.

## Required release assets
- Signed installer and uninstaller.
- SHA-256 checksum file.
- Version number and release notes.
- Supported Windows builds and known limitations.
- EULA, privacy notice, and support address.
- Publisher signature verification instructions.

A release must not be described as production-ready until clean install, upgrade,
activation, print output, PDF output, uninstall, signature validation, and representative
printer/driver tests pass.

Never publish unsigned experimental binaries as official installers. Do not put
activation signing keys, private certificates, payment credentials, or customer data
in GitHub Releases or repository files.
