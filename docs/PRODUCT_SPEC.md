# QPA v1 — Product Specification

## Product
- Name: Qaem Print Assistant (QPA)
- Publisher: Qaem System
- Platforms: Windows 10 and Windows 11; supported builds are listed per release.
- UI language: English.
- Commercial model: single-device licence with online activation.

## Experience
- Compact, non-maximised print dialog; no full-screen editor as the default.
- Microsoft Fluent-inspired layout and Microsoft Fluent UI System Icons.
- English controls, accessible tooltips, keyboard navigation, focus states, and Windows
  light/dark theme support.
- Progressive disclosure: routine controls stay visible; advanced tools appear only
  when requested.
- The window must appear before heavy image-processing or network operations finish.
- No decorative or non-functional controls in release builds.

## Default print profile

| Property | Default |
|---|---|
| Paper | A4 |
| Colour mode | Grayscale |
| Orientation | Automatic |
| Scaling | Preserve aspect ratio |
| Crop | No unexpected crop |
| Margins | Printer-safe printable area |
| Quality | Balanced / standard |
| Ink saving | Optional Eco mode |
| Destination | Last selected printer; PDF available |

The preview uses the printable area reported by the selected driver. Do not promise
borderless output if the printer or driver does not support it.

## Core workflow
1. Select one or more images in File Explorer and choose **Print with QPA**.
2. QPA opens a compact window with thumbnails and a live A4 page preview.
3. The app suggests corrections and warns about clipping or low resolution.
4. The user optionally edits, accepts suggestions, or prints immediately.
5. Send the composition to a physical printer or save it as PDF.

The design target for routine jobs is 3–4 meaningful clicks after the dialog opens.
This is a usability target, not a measured performance guarantee. Ctrl+P integration is
possible only in host apps or explicit integrations that support it; QPA cannot
universally replace every unrelated application's private print dialog.

## Page composition
- One image per page, multiple images per sheet, repeated copies, and free placement.
- Built-in grids, custom layouts, and automatic pagination.
- Precise image size and location in millimetres/centimetres.
- A4, A5, Letter, common photo media, and custom media where supported by the driver.
- Per-image crop, rotation, scale, spacing, alignment, duplication, and cut marks.
- Preview and final printer/PDF output use the same page-composition model.

## Live editing
- Crop, straighten, rotate, flip, resize, move, fit, and fill.
- Text overlay with font, size, colour, alignment, and rotation.
- Brightness, contrast, levels, grayscale, and threshold.
- Background cleanup, shadow reduction, speckle/noise reduction, and border removal.
- Perspective correction for document images.
- Optional upscale with warnings for low-resolution sources.
- Undo/redo and before/after comparison.
- All edits are non-destructive; originals are never silently overwritten.

## Document and Photo modes

**Document mode:** page-edge detection, perspective correction, deskew, shadow/uneven
illumination reduction, background cleanup, speckle removal, text-preserving threshold
adjustment, and dark/empty border crop.

**Photo mode:** preserve natural tones, crop/straighten, exposure and contrast, modest
noise reduction/sharpening, and optional upscale.

Crease/fold repair and object removal are best-effort advanced restoration. Never
promise perfect reconstruction of every crease, stain, or missing detail. Heavy
restoration runs only on demand.

## Batch editing
- Apply an effect to one image, selected images, or the whole batch.
- Copy/paste adjustments; retain per-image overrides and exclusions.
- Clearly show inherited versus custom settings.
- Support progress, cancellation, bounded concurrency, and per-image failure isolation.
- A batch action should be undoable as one step where practical.

## Ink and toner optimisation
- Optional Eco and Draft profiles.
- Background suppression and removal of unnecessary dark areas.
- Grayscale conversion and restrained black-level tuning.
- Preview before printing and warn when readability may be reduced.
- Expose driver economy settings only when supported.
- Do not claim exact ink-saving percentages without validated device-specific evidence.

## PDF and templates
- Save composed pages to PDF with page size, orientation, positioning, and order preserved.
- Ask before overwriting an existing file.
- Built-in single-image, contact-sheet, repeated-photo, ID/photo, and free-layout templates.
- Import/export declarative QPA template files containing data only, never scripts/macros.
- Validate imported template dimensions, object counts, and ranges.

## Performance and installer
- Display the dialog before optional processing completes.
- Generate thumbnails/previews asynchronously with bounded memory/cache.
- Keep idle background resource use close to zero; no always-running heavyweight service.
- Branded signed installer/uninstaller; detect OS, architecture, existing version, and
  prerequisites; preserve templates/settings during upgrades.
- Register and remove the File Explorer command cleanly.

## Licensing
Online activation with a unique 16-digit code, server-side validation, device binding,
controlled recovery/transfer, and bounded offline grace. No issuance secret or signing
private key is embedded in the desktop client. Initial email orders and manual issuance
must use the same service that later website checkout will use.

## v1 acceptance gates
Clean install/upgrade/uninstall, activation and transfer, multi-image input, physical
print and PDF output, preview/output geometry, printer capability reporting,
non-destructive editing, batch cancellation, low-memory tests, signed release artifacts,
privacy notice, and EULA must all pass before a production release.
