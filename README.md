# Qaem Print Assistant (QPA)

**A lightweight, Windows-native photo printing assistant.**  
**Print smarter. Not harder.**

Qaem Print Assistant (QPA) is a planned commercial desktop utility for Windows 10 and Windows 11. It is designed to make everyday image printing fast and predictable through a compact, live-preview dialog that feels at home in Windows.

> **Project status:** An installable Windows x64 preview is available. Preview 0.3.0 adds page Fill/Fit modes, compact task tabs, direct on-page resizing, automatic document edge detection, perspective correction, local-contrast text enhancement, direct on-page resize/rotate handles, compact task tabs and undo/redo history. This preview still requires hands-on Windows and printer validation. It is not yet a production or commercial release; licensing, code signing, advanced restoration, and physical-printer validation remain outstanding.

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
- **Commercial licensing:** Online activation using a unique 16-digit license code, with device binding and controlled recovery/transfer.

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
- **QPA.Licensing.Client** — activation UI, signed license state, and bounded offline grace.
- **QPA.Integration** — File Explorer entry points and future ecosystem hooks.

The licensing authority and code-issuance tools belong on the server side, not in the desktop executable. See [Licensing Architecture](docs/LICENSING.md).

## Commercial licensing and source distribution

QPA is a **proprietary commercial product**. This public repository is the product's public home for product information, brand assets, documentation, release notes, and support entry points. The production application source, signing material, license-signing keys, and private licensing administration service must remain in restricted repositories and secret stores.

A public GitHub repository is readable by anyone. A proprietary notice does not technically prevent copying of visible source. Keeping the implementation and signing secrets private is therefore part of the product's protection model.

## Contact and orders

- Website: [qaemsystem.ir](https://qaemsystem.ir)
- License orders and support: [abbasjj@ymail.com](mailto:abbasjj@ymail.com)
- Telegram: [@abbasjj32](https://t.me/abbasjj32)

For the initial release, customers request a license by email. Payment instructions are provided in the reply, and license codes are issued manually after payment confirmation. Website checkout and payment automation are future integrations.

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

## Current release state

The repository contains an installable WPF preview. The current 0.2.0 preview supports JPG/JPEG, PNG, BMP, TIFF, and GIF imports; Explorer context-menu launch; multi-image pages; draggable per-image placement; 25–200% per-image scaling; manual brightness/contrast; crop and rotation; poster tiling; printer selection; and PDF/physical print output. PDF/Office document rendering is not included. Preview builds are for user testing only. Online activation, publisher code signing, advanced AI restoration/upscaling, and a full template editor are not part of this preview. A production release requires Windows/printer testing, a live licensing service, code signing, privacy/EULA review, and installer verification.
