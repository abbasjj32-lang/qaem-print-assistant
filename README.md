# Qaem Print Assistant (QPA)

**A free Windows printing and document-preparation application.**  
**Print smarter. Not harder.**

Qaem Print Assistant (QPA) is a Windows desktop utility for preparing images and documents for predictable printing. It is free for everyone: individuals, schools, organisations and businesses. No payment, account, activation code, subscription or trial limit is required.

> **Project status:** QPA 0.4.0 is an installable Windows x64 preview focused on quick batch printing, duplex-sheet review, on-page image sizing/rotation and offline document cleanup. CI builds the installer and portable package; Explorer behaviour, image-quality results and physical printer output still require hands-on Windows testing. The preview is not yet a production release.

## Free for everyone

- Every published feature is available without payment.
- No paid editions, licence keys, activation, subscriptions, trials, account registration or device limits.
- No server is required for normal use. Images and print preparation stay on the user's PC.
- Stable updates are free and delivered through the application's built-in updater.

## Product at a glance

- **Windows-first experience:** Familiar Windows controls, keyboard support and accessible tooltips.
- **Fast print workflow:** Open from File Explorer with **Print with QPA**.
- **Live page preview:** Arrange, move, resize, rotate, crop, fit and fill images on a page.
- **Useful defaults:** A4 paper, grayscale output, automatic orientation, safe margins and no unintended cropping.
- **Flexible layouts:** One image per page, multiple images per sheet, repeated copies and free placement.
- **Image cleanup:** Deskew, perspective correction, crop, border removal, background cleanup, shadow/noise reduction and contrast tuning.
- **Batch editing:** Apply adjustments to one image, selected images or the whole batch, with per-image overrides.
- **PDF output:** Export composed pages to PDF.
- **Templates:** Built-in layouts and safe, declarative template files.

## Updates without manual reinstallation

QPA checks the public GitHub stable-release feed after its window opens. When a newer stable version is available, it displays the version and release notes. The user chooses whether to install it now or postpone it.

When accepted, QPA downloads the official installer, verifies its SHA-256 checksum, closes itself and runs the installer in quiet upgrade mode over the existing installation. The user does not need to uninstall the old version, find a new download or manually reinstall the application. Preferences are stored separately under the Windows user's Local AppData folder and are preserved during upgrades. A **Check for updates** command is also available in the main window.

- Update checks are non-blocking; network failures never prevent printing or offline use.
- Updates are not installed without user consent.
- The update installer does not overwrite the user's settings or source images.
- Only stable releases are offered by the in-app updater; previews remain separate.
- The update feed and downloads are public GitHub assets. QPA contains no GitHub token or private credential.

See [Free Distribution and Update Policy](docs/LICENSING.md).

## Design principles

1. **Small, not limited.** The main window is a compact print workspace.
2. **Progressive disclosure.** Everyday actions stay visible; advanced tools appear only when requested.
3. **Native feel.** Use Windows conventions and familiar keyboard behaviour.
4. **Preview before commitment.** The page preview should reflect the actual printable layout and warn about clipping or low resolution.
5. **Protect originals.** Editing is non-destructive; source image files are never silently overwritten.
6. **Honest capabilities.** Printer-specific settings depend on the installed driver; enhancement cannot reconstruct detail absent from the source.

## Default print profile

| Setting | Default |
|---|---|
| Paper | A4 |
| Color mode | Grayscale |
| Orientation | Automatic |
| Image scaling | Preserve aspect ratio |
| Cropping | No unexpected crop |
| Margins | Safe printable margins |
| Quality | Balanced / standard |
| Enhancement | Suggested, not forced |
| Destination | Last selected printer; PDF available |

The actual printable area and supported options are determined by the selected printer driver.

## Intended Windows workflow

- **File Explorer:** Select one or more images → right-click → **Print with QPA**.
- **Print destination:** Physical printer or **Save as PDF**.
- **Multi-image jobs:** Batch editing, per-image overrides, multi-up sheets and automatic pagination.
- **Windows dialog:** Users can choose QPA quick print or open the native Windows driver dialog.

## Product architecture

The product is organised into independently testable modules:

- **QPA.Desktop** — Windows desktop experience and controls.
- **QPA.Printing** — printer discovery, page composition, print spooler integration and PDF output.
- **QPA.Imaging** — non-destructive image transforms and batch operations.
- **QPA.Templates** — built-in and importable layout definitions.
- **QPA.Integration** — File Explorer entry points and Windows shell integration.
- **QPA.Updates** — public release discovery, checksum verification and in-place upgrade orchestration.

## Privacy

QPA does not require an account and does not upload images, documents or print contents. The updater contacts GitHub to check for public release metadata and, only after the user accepts an update, downloads the published installer and checksum. No private token is embedded in the app. Optional diagnostics, if introduced, must require explicit consent and exclude document contents.

## Support

- Website: [qaemsystem.ir](https://qaemsystem.ir)
- Technical support: [abbasjj@ymail.com](mailto:abbasjj@ymail.com)
- Telegram: [@abbasjj32](https://t.me/abbasjj32)

## Repository map

- [Product specification](docs/PRODUCT_SPEC.md)
- [Technical architecture](docs/ARCHITECTURE.md)
- [Free distribution and update policy](docs/LICENSING.md)
- [Roadmap](docs/ROADMAP.md)
- [Preview test plan](docs/PREVIEW_TEST_PLAN.md)
- [Quick start guide](docs/QUICK_START.md)
- [Brand assets](assets/brand/)
- [Security policy](SECURITY.md)
- [Support](SUPPORT.md)
- [Free-use terms](LICENSE)

## Download

The latest Windows x64 preview installer, portable package and SHA-256 checksums are published in [GitHub Releases](https://github.com/abbasjj32-lang/qaem-print-assistant/releases). Stable releases will appear there as well and will be detected by the in-app updater.

## Next milestone: QPA 0.5

The next planned milestone focuses on a professional settings centre, complete Persian/RTL interface support, and two differentiating workflows: **Print Readiness Inspector** (page-level preflight checks with safe fixes) and **Smart Job Recipes** (reusable, previewable print workflows). Settings categories will include General, Printing, Workflow, Performance, Updates, and About & Diagnostics. See [QPA 0.5 issue #7](https://github.com/abbasjj32-lang/qaem-print-assistant/issues/7) and the [product specification](docs/PRODUCT_SPEC.md).

**Important:** these QPA 0.5 items are planned and specified; they are not yet implemented in the current 0.4.0 preview. The current preview already includes the native Windows print dialog option and the independent close-after-print preference in the print workspace.

## Current release state

The latest development line is **0.4.0 Preview**. It focuses on reducing everyday print friction:

- Explorer multi-select is aggregated into one QPA window, including when Windows starts multiple shell activations.
- The left document strip uses larger numbered thumbnails that can be dragged to reorder the print sequence.
- Normal **Print** sends directly to the selected/default printer; **Save as PDF** remains a separate save workflow.
- **Fit entire document** is the default and preserves the full source. **Fill page** is an explicit crop-to-cover choice.
- Per-image sizing supports 10–400%; on-page handles provide direct resize and 90° rotation.
- Duplex mode shows front/back page pairings in the main workspace.
- Offline document tools include four-corner detection with manual adjustment, perspective correction, local text contrast, shadow/fold shading reduction, denoising/sharpening, JPEG artefact cleanup, a text-document cleanup pipeline, blank-margin trimming, grayscale and adaptive black-and-white.

These scan tools use local deterministic computer vision, not generative AI. They can reduce visible compression noise and improve document readability, but cannot reliably restore detail discarded by compression or physically reconstruct every crease. PDF/Word document import, OCR/editable-text recovery, offline generative AI and super-resolution are not included in this preview.
