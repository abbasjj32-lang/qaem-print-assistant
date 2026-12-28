# QPA — Technical Architecture

## Design constraints
Windows 10/11 support, compact dialog startup, responsiveness on modest hardware,
optional heavyweight processing, and future embedding as an activatable feature in a
Qaem internet-cafe ecosystem.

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
| Licensing client | Activation flow, signed entitlement cache, status and recovery |
| Diagnostics | Redacted logs, support bundle, performance measurements |

UI code must not directly invoke image algorithms or printer-driver internals. Keep
interfaces explicit and testable.

## Technology decision

Use a native C#/.NET Windows desktop application. Before locking the UI framework, build
a small benchmark comparing:
- WinUI 3 / Windows App SDK for a first-party Windows visual language;
- WPF with a carefully maintained Fluent-style component layer for startup cost,
  deployment footprint, control maturity, and Windows 10 compatibility.

Choose based on measured cold-start time, idle memory, package size, accessibility,
printer integration, and the Windows 10 builds that will be supported. Do not select
a framework solely because a screenshot looks modern. Avoid embedding a browser runtime
for the main print dialog. Use Microsoft Fluent UI System Icons as local vector assets.

## Print pipeline

1. Receive paths and request context from shell integration.
2. Validate file existence, formats, and size limits.
3. Decode thumbnails asynchronously.
4. Read printer capabilities and compute printable area.
5. Create a page composition model independent of UI.
6. Render a low-cost live preview from that same model.
7. Render at device resolution and submit a managed spool job, or render the same model
   to PDF.
8. Report completion, cancellation, driver errors, and output location.

The page model is the single source of truth for preview, printer output, and PDF
geometry. Surface differences caused by driver margins or hardware.

## Image pipeline

Use non-destructive operation stacks. Each image record keeps source metadata, ordered
transforms, bounded thumbnail/preview caches, batch inheritance state, per-image
overrides, processing status, and errors.

Keep decoding, enhancement, and upscaling off the UI thread. Bound concurrency by
available memory and support cancellation. Advanced AI restoration is optional and
isolated behind an interface. The basic application must remain useful offline and
without a cloud AI service.

## Privacy and data

- Keep personal images on the device; do not upload them by default.
- Activation sends only minimum licence/device-binding information.
- Redact licence codes and personal paths in diagnostics where practical.
- Store preferences/templates in per-user application data.
- Do not collect print contents, photos, or document text for telemetry.
- Require explicit consent for optional diagnostic upload.

## Future ecosystem integration

Do not couple the QPA core to a specific internet-cafe product or account system.
Define an integration boundary that can accept signed entitlement/context from a Qaem
host application. Standalone and embedded modes must use shared printing/imaging APIs
and the same licence authority.
