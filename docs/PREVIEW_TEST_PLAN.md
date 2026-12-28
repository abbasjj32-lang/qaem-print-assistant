# QPA 0.2.0 Preview — Test Plan

Build package version: `0.2.0-preview` (Windows x64).

This is a hands-on Windows preview test plan, not a production certification. Test on a
non-critical Windows 10/11 x64 computer first.

## New in 0.2.0
- Explorer context-menu launch for one or multiple selected image files.
- Per-image scale from 25% to 200%, with the same geometry used in preview and print/PDF.
- Manual brightness and contrast sliders with non-destructive adjustments and reset.
- Two images per sheet (stacked) for printing a pair on one page.
- Existing poster tiling, crop, independent rotation, zoom, printer selection, copies,
  duplex preferences, Auto Levels, and adaptive document black-and-white.

## Supported input and output
- Input: JPG/JPEG, PNG, BMP, TIFF, and GIF images.
- PDF and Word/Office document rendering/import are not implemented in this preview.
- Output: physical printer through Windows print services, or Microsoft Print to PDF.
- Paper: A4, A5, and Letter in the main print workspace; poster mode also supports A3.

## Installation and Explorer integration
- [ ] Install on Windows 10 x64 and Windows 11 x64.
- [ ] Confirm Start Menu entry and optional desktop shortcut.
- [ ] Right-click one image and choose **Print with Qaem Print Assistant**; confirm it opens with that image already loaded.
- [ ] Select two or more images and use the same command; confirm one QPA window loads every selected image.
- [ ] Test image-specific and generic context-menu entries.
- [ ] Test file paths containing spaces and non-English characters.
- [ ] Upgrade over the previous QPA preview; confirm it updates the same installation rather than creating a parallel app.
- [ ] Uninstall and confirm QPA's Explorer commands are removed.
- [ ] Confirm original image files are not moved or modified.

## Preview and print layout
- [ ] Open a single image and verify preview.
- [ ] Import a mixed batch of JPG/PNG/BMP/TIFF images using Add images.
- [ ] Import exactly two images; choose **2 per sheet (stacked)** and verify both appear on one page.
- [ ] Test 1/2/4/6/9 images per page and verify page count/order.
- [ ] Test A4, A5, Letter, grayscale, and colour output.
- [ ] Drag images to different positions; compare preview with PDF and physical output.
- [ ] Save as PDF and verify page size, pagination, and image placement.
- [ ] Test portrait and landscape source images.

## Per-image editing
- [ ] Select one image and change its size from 25% to 200%.
- [ ] Confirm resizing one image does not resize unselected images.
- [ ] Adjust brightness and contrast separately; verify immediate preview updates.
- [ ] Use reset and confirm size/tone return to 100%, 0, and 1.00×.
- [ ] Select multiple images and verify the sliders apply to all selected images.
- [ ] Confirm printed/PDF image size and tone match the preview.
- [ ] Crop and rotate one image; confirm other images remain unchanged.
- [ ] Verify grayscale, Auto Levels, adaptive document B&W, Auto-trim, and Undo.
- [ ] Confirm the original source files remain unchanged.

## Poster / tiling
- [ ] Open Poster / Tiling for a selected image.
- [ ] Enter a known poster size and verify row/column and sheet count.
- [ ] Change paper size, orientation, and overlap; verify recalculation.
- [ ] Print to PDF and confirm sheet order, labels, and registration marks.
- [ ] Assemble a physical sample and verify scale and alignment.

## Printer controls
- [ ] Confirm printer discovery and selected printer.
- [ ] Test copies and duplex modes on a printer that supports duplex.
- [ ] Compare actual output with the preview; note any driver-specific margins or scaling.

## Known preview limitations
- Online 16-digit activation, production licensing, and publisher code signing are not included.
- AI restoration, crease repair, object removal, advanced upscaling, and template editor are not included.
- Physical printer compatibility and poster alignment require device-level testing.
- Universal replacement of Ctrl+P in unrelated applications is not supported.

Report the QPA version, Windows edition/build, printer model/driver, test step, and result to
**abbasjj@ymail.com**. Do not send private images or licence codes.


## QPA smart editor follow-up (PR #4 / issue #3)
- [ ] Verify Ctrl+Z and Ctrl+Y for crop, rotation, filters, scale, tone and image placement.
- [ ] Verify reset-all-edits restores the selected image to its imported original and can itself be undone.
- [ ] Verify dragging an image on the canvas is recorded as one undo step, not one step per pointer movement.
- [ ] Verify undo/redo affects only the intended selected image(s).
- [ ] Verify keyboard shortcuts do not interfere with ordinary text entry in text fields.
- [ ] Do not treat this partial history update as completion of smart edge detection, perspective correction, page fill/fit, or compact print setup; those remain tracked in issue #3.
