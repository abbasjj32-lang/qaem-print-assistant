# Security Policy

Report vulnerabilities privately to **abbasjj@ymail.com**. Do not publish exploitable
details in public issues.

Include the affected component/version, impact, safe reproduction steps, and suggested
mitigation. Never include real licence codes, signing keys, API tokens, payment
credentials, or personal documents in public reports.

Product security commitments:
- Licence validation is authoritative on the server.
- Private signing keys and issuance credentials never ship in the desktop app.
- Activation uses HTTPS; privileged actions require server-side authorisation.
- Client-side checks are treated as tamperable.
- Release binaries and updates are signed.
- Imported templates are declarative data, never executable scripts.
- Image processing is non-destructive and never silently overwrites source images.
- Logs redact activation codes, secrets, and personal image/document content.

Security fixes will be prioritised for the latest supported stable release. The support
window will be published after the first stable release.
