# QPA v1 — Product Specification

## Product
- Name: Qaem Print Assistant (QPA)
- Publisher: Qaem System
- Platforms: Windows 10 and Windows 11; supported builds are listed per release.
- UI language: English initially, with Persian (fa-IR, RTL) and English (en-US, LTR) as the planned complete language options.
- Distribution: free for everyone, including personal, educational, organisational and commercial use. No activation, account, subscription, trial or paid edition.

## Experience
- Compact, non-maximised print dialog; no full-screen editor as the default.
- Microsoft Fluent-inspired layout and Microsoft Fluent UI System Icons.
- Accessible tooltips, keyboard navigation, focus states, and Windows light/dark theme support.
- Progressive disclosure: routine controls stay visible; advanced tools appear only when requested.
- The window must appear before heavy image-processing or network operations finish.
- No decorative or non-functional controls in release builds.

## Free access and privacy
- All published application features are available without payment or activation.
- No user account, activation code, device binding, subscription, trial expiry or paid tier.
- Printing and image preparation work offline. Network access is used only for optional public update checks and accepted update downloads.
- Personal images, documents and print contents remain on the user's PC; QPA does not upload them.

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
- Branded installer/uninstaller; detect OS, architecture, existing version and prerequisites.
- Preserve templates/settings during upgrades.
- Register and remove the File Explorer command cleanly.

## Built-in updates
- Check the public GitHub stable-release feed after the main window appears, without delaying startup.
- Provide a manual **Check for updates** command.
- Display version and release notes and ask before applying an update.
- Download the public installer and SHA-256 manifest over HTTPS; verify the exact installer hash.
- Apply the update over the existing per-user installation using the same Inno Setup AppId and path.
- Preserve settings under Local AppData; never require the user to uninstall or manually reinstall.
- Never install silently, force a restart, or block offline printing when the network is unavailable.
- Offer stable releases only; preview releases are separate.

## v1 acceptance gates
Clean install and in-place upgrade, update rollback/failure handling, multi-image input,
physical print and PDF output, preview/output geometry, printer capability reporting,
non-destructive editing, batch cancellation, low-memory tests, SHA-256 update verification,
privacy notice, and Windows manual test matrix must pass before a production release.

## QPA 0.5 — Settings centre and differentiating workflows

The next product milestone is tracked in [Issue #7](https://github.com/abbasjj32-lang/qaem-print-assistant/issues/7).

### Professional settings centre
Settings are organised into General, Printing, Workflow, Performance, Updates, and About & Diagnostics. The settings window must provide search, contextual descriptions, persistent preferences, reset-to-defaults, and safe Apply/Cancel behaviour. The UI language selector must support Persian (fa-IR) with a complete right-to-left layout and English (en-US) with left-to-right layout. Language selection must apply consistently to navigation, dialogs, tooltips, status messages and accessibility names.

The Printing category exposes two independent preferences: the default QPA print action (QPA quick print or the native Windows driver dialog), and whether QPA closes after a successfully submitted physical print job. The user can also open an empty native Windows print dialog for driver configuration. PDF export and failed/cancelled jobs must not trigger close-after-print. QPA may register as the default image print handler or Explorer command where Windows supports it; it must not claim to replace every application's private print dialog.

The Updates category exposes automatic update checks, current and available versions, release notes, update download progress, checksum verification status, and a clear install-now/postpone choice. The updater must preserve the user's preferences and must not interrupt a print job.

### Differentiating capability 1: Print Readiness Inspector
Before printing, inspect each output page for content outside printable bounds, clipping, low effective resolution, blank or near-blank pages, unusually large source files, likely readability problems, and mismatches between requested paper/duplex settings and driver capabilities. Present page-level findings with severity and safe suggested fixes. Never modify source images silently; user confirmation is required for any change.

### Differentiating capability 2: Smart Job Recipes
Allow users to save named, reusable print workflows covering paper, orientation, colour, fit/fill, layout, margins, copies, duplex, cleanup settings and per-job overrides. Suggest relevant recipes from file dimensions and content type, but always show the resulting preview and require explicit application. Recipes are portable declarative data, not executable scripts.

These two differentiating workflows and the complete QPA 0.5 settings centre remain planned requirements; do not describe them as implemented until the application code and validation are complete.
