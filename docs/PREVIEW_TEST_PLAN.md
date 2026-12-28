# QPA 0.3.0 Preview — Test Plan

Build package version: `0.3.0-preview` (Windows x64).

This is a hands-on Windows preview test plan, not a production certification. Test on a
non-critical Windows 10/11 x64 computer first.

## Added in 0.3.0
- Undo/redo history for image edits and page placement; Ctrl+Z, Ctrl+Y, and Ctrl+Shift+Z.
- Restore selected images to their imported originals.
- Compact Print, Image, Scan and Text tabs instead of one long print-settings scroll panel.
- Page Fill and Fit modes, explicit paper orientation, and larger page coverage.
- Direct resize and rotate handles on the selected document in the page preview.
- Local-contrast text enhancement that preserves document colours.
- OpenCV document boundary detection and perspective correction (automatic four-corner detection).
- Selecting an item in the document list navigates the preview to the page containing it.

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

## Page preview and print geometry
- [ ] Open a portrait image and confirm the entire paper is visible immediately without scrolling or zooming.
- [ ] Open a landscape source image and verify Auto orientation follows it.
- [ ] Set paper orientation to Portrait and Landscape independently of image rotation.
- [ ] Select **Fill page** and verify the image covers the printable area while cropping overflow.
- [ ] Select **Fit entire document** and verify the full image remains visible.
- [ ] Change image scale with the slider and with the on-page resize grip.
- [ ] Use the on-page rotate handle and confirm the rotation is recorded as one undoable edit.
- [ ] Move an image on the page and compare preview, PDF, and physical print.
- [ ] Import several images, click an image far down the left list, and verify preview navigates to its page and selects it.
- [ ] Test 1/2/4/6/9 images per page and verify page count/order.
- [ ] Compare PDF output with the preview for margins, image scale, orientation, cropping and text overlay.

## Document scanning and filters
- [ ] Use **Auto detect & straighten** on a photographed page with visible edges and a contrasting background.
- [ ] Verify the four page boundaries are detected and perspective is corrected.
- [ ] Test a rotated or skewed page and compare legibility before/after.
- [ ] Test a page with no clear boundary; verify QPA explains that detection failed rather than applying a destructive crop.
- [ ] Compare Auto Levels, adaptive document B&W, Auto-trim, contrast, grayscale, smart document correction, and local-contrast text enhancement.
- [ ] Confirm every correction can be undone and the source file on disk remains unchanged.
- [ ] Check that thin text, handwriting, diagrams, and coloured marks are not unintentionally removed.

## Undo, redo and reset
- [ ] Verify Ctrl+Z and Ctrl+Y after crop, rotation, filters, scale, tone and image placement.
- [ ] Verify Ctrl+Shift+Z also redoes an edit.
- [ ] Verify reset-to-original is undoable.
- [ ] Verify text-entry fields retain their normal Ctrl+Z/Ctrl+Y behavior.
- [ ] Verify edit history is independent per image and multi-select batch edits can be undone.

## Compact workspace and keyboard
- [ ] Verify Print, Image, Scan and Text tabs fit without a vertical scroll bar.
- [ ] Verify printer, copies, paper, orientation, duplex and colour settings remain available.
- [ ] Hover toolbar and scan actions; verify tooltips explain their purpose and shortcuts.
- [ ] Test Ctrl+O (add images), Ctrl+P (print), Ctrl+0 (fit page), Ctrl+R (rotate), Ctrl+Z and Ctrl+Y.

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
- PDF and Word/Office input are not rendered as editable source documents.
- Automatic document correction is a classical local computer-vision pipeline; it is not AI and may fail on low-contrast or heavily occluded documents.
- Manual four-corner adjustment, shadow reconstruction, crease repair, object removal, advanced upscaling and template editor are not included.
- Physical printer compatibility and poster alignment require device-level testing.
- Universal replacement of Ctrl+P in unrelated applications is not supported.

Report the QPA version, Windows edition/build, printer model/driver, test step, and result to
**abbasjj@ymail.com**. Do not send private images or licence codes.
