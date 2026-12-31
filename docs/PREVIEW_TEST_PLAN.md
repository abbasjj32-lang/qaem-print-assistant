# QPA 0.4.0 Preview — Windows x64 Test Plan

This is a hands-on preview test plan, not production certification. Test on a non-critical Windows 10/11 x64 machine first.

## Release scope
- One-window handling for Explorer multi-select, including app-level forwarding/aggregation.
- Numbered larger thumbnails with drag-and-drop print-order changes.
- Direct quick print to the selected/default printer; separate Save as PDF flow.
- Fit (preserve entire source) as the default image mode; Fill (crop to cover) as an explicit choice.
- Independent paper orientation and image rotation; 10–400% image scaling and on-canvas handles.
- Inline duplex-sheet review showing front/back page pairing.
- Offline four-point perspective correction and document image cleanup filters.
- Consistent Segoe MDL2 glyphs and modern Windows-style buttons in the main and utility dialogs.

## Installation and Explorer
- [ ] Install over the previous QPA preview and confirm the same per-user application path is upgraded.
- [ ] Select 3–10 different images in Explorer and use **Print with Qaem Print Assistant** once.
- [ ] Confirm one QPA window appears and every selected image is loaded in the left list.
- [ ] Repeat while QPA is already open; new images should be added to that same window rather than opening another editor.
- [ ] Test file names with spaces, accented characters and non-Latin text.
- [ ] Test images with duplicate paths and a mix of supported/unsupported formats.
- [ ] Confirm uninstall removes the QPA Explorer context entries.

## Image order and selection
- [ ] Confirm thumbnails are larger and each has a visible sequence number.
- [ ] Drag image 4 above image 2; confirm the numbers update and page preview sequence changes.
- [ ] With duplex enabled, confirm the physical pairs also update after reordering.
- [ ] Click a distant item in the left strip and verify the page preview navigates to the sheet containing it.
- [ ] Use Ctrl/Shift to select multiple images and apply a batch filter; confirm the intended selection is affected.

## Fit, Fill, scale and rotation
- [ ] Open a landscape image with portrait paper and **Fit entire document**; the full image must remain visible without side cropping.
- [ ] Open a portrait image with landscape paper and verify the full source fits.
- [ ] Switch to **Fill page** and confirm cropping is deliberate and visible in the preview.
- [ ] Change paper orientation without rotating the source image.
- [ ] Resize with the slider across small and large values; test 10%, 100%, 200% and 400%.
- [ ] Drag the on-page resize grip and verify the image changes size; confirm one Ctrl+Z returns the previous size.
- [ ] Rotate with the on-page handle and with the toolbar; confirm the paper orientation does not change.
- [ ] Compare the preview against a saved PDF and a physical print.

## Duplex front/back pairing
- [ ] Select two-sided long edge and verify the in-window strip shows 1 front / 2 back, 3 / 4, 5 / 6, etc.
- [ ] Select two-sided short edge and verify the same sheet pairing is shown.
- [ ] Select one-sided printing and verify the strip collapses.
- [ ] Test an odd page count; the last sheet should show a blank back.
- [ ] Switch from 1-up to 2/4/6/9-up and verify pairings use actual printed pages, not raw image numbers.
- [ ] Reorder images and verify thumbnails, page preview, and front/back pairing all agree.
- [ ] On a physical duplex printer, confirm the driver flips on the selected edge.

## Fast print workflow
- [ ] Confirm the Windows default printer is preselected when it is available.
- [ ] Press **Print** and verify the job is sent directly without an unnecessary second dialog.
- [ ] Verify copies, paper, orientation, duplex and grayscale/colour choices reach the driver.
- [ ] Select **Save as PDF** and confirm the Windows save prompt appears.
- [ ] Compare page order and paper dimensions in the generated PDF.

## Offline document cleanup
- [ ] Use automatic detection on a well-lit photographed page with a visible paper/background contrast.
- [ ] Move all four corner handles manually and verify the corrected page follows the chosen quadrilateral.
- [ ] Try auto detection on a low-contrast/occluded document; verify that the manual fallback is available.
- [ ] Compare Clarify text, Reduce shadows, Denoise/sharpen, Trim margins, Auto levels, Clean B&W and Grayscale.
- [ ] Test handwritten notes, fine serif text, stamps, coloured marks and diagrams for unwanted loss.
- [ ] Verify every operation can be undone and source files on disk remain unchanged.
- [ ] Use a deeply creased page; document what shadow reduction can and cannot remove. Do not expect physical crease reconstruction.
- [ ] Test a low-resolution source; verify sharpening does not falsely create readable details.

## Undo, usability and stability
- [ ] Verify Ctrl+Z / Ctrl+Y for crop, perspective correction, filters, scale, tone, rotation and placement.
- [ ] Verify slider dragging is one undo step, not many.
- [ ] Confirm normal Ctrl+Z remains available inside text fields.
- [ ] Confirm every visible action button has a Windows glyph and a useful hover tooltip.
- [ ] Confirm Print, Image, Scan and Text controls remain compact and do not require excessive scrolling.
- [ ] Leave a large batch loaded and adjust the tone/size sliders; confirm the UI remains responsive and duplex previews update after editing pauses.
- [ ] Verify no unexpected second QPA window or image duplicates appear during repeated Explorer launches.

## Known limitations
- This preview does not include PDF/Word rendering, OCR/editable text recovery, an offline generative AI model, AI super-resolution, object removal, or guaranteed physical crease reconstruction.
- Document edge detection and enhancement are deterministic local computer-vision operations; results vary with image quality and background contrast.
- A successful CI build proves compilation/package creation only. Explorer integration, image quality, printer margins and physical duplex output still require device-level testing.
- Production licensing, publisher code signing and a full replacement of all third-party applications' private print dialogs are not included.

Record QPA version, Windows build, printer model/driver, test steps and results. Do not send private images or activation codes.
