# QPA — Technical Architecture

## Design constraints
Windows 10/11 support, compact dialog startup, responsiveness on modest hardware,
optional heavyweight processing, offline printing, and reliable public updates.

## Module boundaries

| Module | Responsibility |
|---|---|
| Desktop UI | Dialog lifecycle, Fluent-inspired controls, accessibility, theme |
| Print orchestration | Printer discovery, capabilities, job lifecycle, cancellation |
| Page composer | Physical page geometry, printable area, placement, pagination |
| Image engine | Decode, crop, rotate, transforms, enhancement, batch queue |
| PDF exporter | Render page composition to PDF |
| Template engine | Built-in and validated declarative templates |
| Windows integration | File Explorer command and user-approved shell integration |
| Update client | Public release discovery, semantic version comparison, download, checksum verification and installer handoff |
| Diagnostics | Redacted local logs, support bundle, performance measurements |

UI code must not directly invoke image algorithms or printer-driver internals. Keep
interfaces explicit and testable.

## Technology decision

The current application is a native C#/.NET WPF desktop app targeting Windows 10/11.
Keep the main print workflow lightweight and avoid embedding a browser runtime.

## Print pipeline

1. Receive paths and request context from shell integration.
2. Validate file existence, formats and size limits.
3. Decode thumbnails asynchronously.
4. Read printer capabilities and compute printable area.
5. Create a page composition model independent of UI.
6. Render a low-cost live preview from that same model.
7. Render at device resolution and submit a managed spool job, or render the same model
   to PDF.
8. Report completion, cancellation, driver errors and output location.

The page model is the single source of truth for preview, printer output and PDF
geometry. Surface differences caused by driver margins or hardware.

## Image pipeline

Use non-destructive operation stacks. Each image record keeps source metadata, ordered
transforms, bounded thumbnail/preview caches, batch inheritance state, per-image
overrides, processing status and errors.

Keep decoding, enhancement and upscaling off the UI thread. Bound concurrency by
available memory and support cancellation. Advanced AI restoration is optional and
isolated behind an interface. The basic application must remain useful offline and
without a cloud AI service.

## Update pipeline

The desktop updater reads only the public latest stable GitHub release endpoint. It
compares the release tag with the running assembly version, requires the known Windows
x64 installer and checksum assets, and never needs a GitHub token. It downloads only
after the user accepts the update, validates SHA-256 before launch, and hands off to
Inno Setup for an in-place per-user upgrade. Network failure is non-fatal. Updates do
not run silently and must not interrupt an active print operation.

Keep preferences and user data outside the installation directory. The installer must
retain a stable AppId and install path across releases so the update is an upgrade, not
a user-managed uninstall/reinstall cycle.

A checksum hosted beside the installer detects accidental corruption but is not an
independent publisher signature. Authenticode signing and trusted-publisher validation
are recommended before calling the update system fully production-hardened.

## Privacy and data

- Keep personal images and documents on the device; do not upload them by default.
- No account, activation, device fingerprinting or paid entitlement is required.
- Redact personal paths in diagnostics where practical.
- Store preferences/templates in per-user application data.
- Do not collect print contents, photos or document text for telemetry.
- Require explicit consent for optional diagnostic upload.
