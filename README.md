# Qaem Print Assistant (QPA)

**A lightweight, Windows-native photo printing assistant.**  
**Print smarter. Not harder.**

Qaem Print Assistant (QPA) is a planned commercial desktop utility for Windows 10 and Windows 11. It is designed to make everyday image printing fast and predictable through a compact, live-preview dialog that feels at home in Windows.

> **Project status:** QPA 0.4.0 is an installable Windows x64 preview focused on quick batch printing, duplex-sheet review, on-page image sizing/rotation and offline document cleanup. The build is CI-verified; Explorer behaviour, image-quality results and physical printer output still require hands-on Windows testing. It is not a production or commercial release.

## Product at a glance

- **Windows-first experience:** English interface, Microsoft Fluent-inspired layout, Fluent UI System Icons, keyboard and accessibility support.
- **Fast print workflow:** Open from File Explorer with **Print with QPA**; target a familiar 3–4-click workflow for common jobs.
- **Live page preview:** Arrange, move, resize, rotate, crop, and fit images on a page without opening a full-screen editor.
- **Useful defaults:** A4 paper, grayscale output, automatic orientation, safe margins, and no unintended cropping.
- **Flexible layouts:** One image per page, multiple images per sheet, repeated copies, and free placement anywhere within the printable page area.
- **Image cleanup:** Deskew, perspective correction, crop, border removal, background cleanup, shadow/noise reduction, contrast tuning, and optional upscaling.
- **Batch editing:** Apply an adjustment to one image, selected images, or the whole batch; retain per-image exceptions and overrides.
- **Ink-aware output:** Eco/Draft options and background/coverage reduction that preserve text readability, with a before-print preview.
- **PDF output:** Export the designed pages to PDF with the selected paper size and layout.
- **Templates:** Built-in layouts plus import/export of safe, declarative QPA template files.
- **Commercial licensing plan:** Serverless-first offline signed licenses for the first commercial phase; online activation can be added later when sales justify hosting.

## Design principles

1. **Small, not limited.** The main window is a compact print dialog, not a cockpit or full-screen editor.
2. **Progressive disclosure.** Keep everyday actions visible; reveal advanced tools only when requested.
3. **Native feel.** Use Windows conventions, Fluent design language, familiar keyboard behavior, and Fluent UI System Icons.
4. **Preview before commitment.** The page preview must reflect the actual printable layout and warn about clipping, low resolution, and unsupported printer options.
5. **Protect originals.** Editing is non-destructive; source image files are never silently overwritten.
6. **Fast first, heavy work on demand.** Image enhancement and upscaling run asynchronously and never block dialog startup.
7. **Honest capabilities.** Printer-specific settings depend on the installed driver; enhancement cannot reconstruct detail that is absent from the source.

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
| Ink saving | Optional Eco mode |
| Destination | Last selected printer; PDF available |

Defaults are starting points. The actual printable area and supported options are determined by the selected printer driver.

## Intended Windows workflow

- **File Explorer:** Select one or more images → right-click → **Print with QPA**.
- **Keyboard:** Ctrl+P integration is planned where the host application supports a registered print workflow. QPA cannot globally replace every application's private print dialog.
- **Print destination:** Physical printer or **Save as PDF**.
- **Multi-image jobs:** Batch editing, per-image overrides, multi-up sheets, and automatic pagination.

## Product architecture

The product is planned as independently testable modules:

- **QPA.Desktop** — compact Windows desktop experience and Fluent-style controls.
- **QPA.Printing** — printer discovery, page composition, print spooler integration, and PDF output.
- **QPA.Imaging** — non-destructive image transforms and batch operations.
- **QPA.Templates** — built-in and importable layout definitions.
- **QPA.Licensing.Client** — offline activation requests, signed-license verification, device binding, and protected local entitlement storage.
- **QPA.Integration** — File Explorer entry points and future ecosystem hooks.

The first licensing phase does not require a server: the desktop app verifies signed offline license files, while a publisher-only issuer keeps the private signing key outside the public repository and build pipeline. Public GitHub Releases can host installers and update metadata, but not private customer records. See [Licensing Architecture](docs/LICENSING.md).

## Commercial licensing and source distribution

QPA is a **proprietary commercial product**. This public repository is the product's public home for product information, brand assets, documentation, release notes, and support entry points. Signing material and license-signing private keys must remain outside public repositories and automated build artifacts. Customer license records and any future private licensing administration service must remain in restricted storage.

A public GitHub repository is readable by anyone. A proprietary notice does not technically prevent copying of visible source. Keeping the implementation and signing secrets private is therefore part of the product's protection model.

## Contact and orders

- Website: [qaemsystem.ir](https://qaemsystem.ir)
- License orders and support: [abbasjj@ymail.com](mailto:abbasjj@ymail.com)
- Telegram: [@abbasjj32](https://t.me/abbasjj32)

For the initial release, customers request an activation file by email. Payment instructions are provided in the reply, and a signed license file is issued manually after payment confirmation. Website checkout and online license automation are future integrations.

## Search keywords

Windows photo printing, photo print assistant, image printing software, Windows print dialog, print multiple photos on one page, A4 photo printing, custom photo layout, batch image editing, document cleanup, scan enhancement, perspective correction, grayscale printing, ink saving, toner saving, print to PDF, photo crop, image upscaling, Windows 10, Windows 11, Microsoft Fluent Design, Qaem, QPA.

## Repository map

- [Product specification](docs/PRODUCT_SPEC.md)
- [Technical architecture](docs/ARCHITECTURE.md)
- [Licensing architecture](docs/LICENSING.md)
- [Roadmap](docs/ROADMAP.md)
- [Preview test plan](docs/PREVIEW_TEST_PLAN.md)
- [Quick start guide](docs/QUICK_START.md)
- [Brand assets](assets/brand/)
- [Security policy](SECURITY.md)
- [Support and orders](SUPPORT.md)
- [Commercial license](LICENSE)

## Download the preview

The latest Windows x64 preview installer, portable package, and SHA-256 checksums are published in [GitHub Releases](https://github.com/abbasjj32-lang/qaem-print-assistant/releases/latest). Read the [Quick Start](docs/QUICK_START.md) and [Preview Test Plan](docs/PREVIEW_TEST_PLAN.md) before testing.

## Next milestone: QPA 0.5

The next planned milestone focuses on a professional settings centre, complete Persian/RTL interface support, and two differentiating workflows: **Print Readiness Inspector** (page-level preflight checks with safe fixes) and **Smart Job Recipes** (reusable, previewable print workflows). The settings architecture includes General, Printing, Workflow, Performance, Account & Licence, and About & Diagnostics categories. See [QPA 0.5 issue #7](https://github.com/abbasjj32-lang/qaem-print-assistant/issues/7) and the [product specification](docs/PRODUCT_SPEC.md).

**Important:** these QPA 0.5 items are planned and specified; they are not yet implemented in the current 0.4.0 preview. The current preview already includes the native Windows print dialog option and the independent close-after-print preference in the print workspace.

## Current release state

The latest development line is **0.4.0 Preview**. It focuses on reducing everyday print friction:

- Explorer multi-select is aggregated into one QPA window, including when Windows starts multiple shell activations.
- The left document strip uses larger numbered thumbnails that can be dragged to reorder the print sequence.
- Normal **Print** sends directly to the selected/default printer; **Save as PDF** remains a separate save workflow.
- **Fit entire document** is the default and preserves the full source. **Fill page** is an explicit crop-to-cover choice.
- Per-image sizing supports 10–400%; on-page handles provide direct resize and 90° rotation.
- Duplex mode shows front/back page pairings in the main workspace: 1/2, 3/4, 5/6, and so on.
- Offline document tools include four-corner detection with manual adjustment, perspective correction, local text contrast, shadow/fold shading reduction, denoising/sharpening, JPEG artefact cleanup, a text-document cleanup pipeline, blank-margin trimming, grayscale and adaptive black-and-white.

These scan tools use local deterministic computer vision, not generative AI. JPEG cleanup and text mode can reduce visible compression noise and improve document readability, but cannot reliably restore detail discarded by compression or physically reconstruct every crease. PDF/Word document import, OCR/editable-text recovery, offline generative AI, super-resolution and production licensing are not included in this preview.