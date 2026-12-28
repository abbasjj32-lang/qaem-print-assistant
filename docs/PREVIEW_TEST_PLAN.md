# QPA 0.1.0 Preview — Test Plan

This is a hands-on test plan for the first Windows preview. It is not a production
certification checklist. Test on a non-critical Windows 10/11 x64 computer first.

## Added in the QPA 0.2 feature preview
- Per-image scale control (25–200%) with matching preview and print geometry.
- Manual per-image brightness and contrast sliders with reset and non-destructive adjustment.
- Explorer multi-select launch registration for image files; selected images load as a batch.
- Two images per sheet mode for printing a pair of imported images on one page.
- Poster / Tiling multi-sheet poster output.
- Interactive crop, independent selected-image rotation, and preview zoom controls.
- Printer selection, copies, and duplex preferences.
- Auto levels and adaptive document black-and-white processing.
- Explicit messaging for unsupported PDF/Office document import.

## Included in this preview
- Native WPF desktop shell with a compact print-dialog layout.
- Add multiple local JPG/JPEG, PNG, BMP, TIFF, and GIF images.
- File Explorer context menu entry: Print with Qaem Print Assistant.
- One, two, four, six, or nine images per page.
- A4, A5, and Letter page choices.
- Grayscale default and optional colour output.
- Rotate 90 degrees, auto-trim uniform dark/light borders, basic contrast adjustment.
- Apply adjustments to all images or selected images; Undo per image.
- Physical printing and Windows Microsoft Print to PDF route.

## Not included yet
- Online 16-digit activation and private licence administration service.
- Signed publisher certificate and production SmartScreen reputation.
- AI crease repair, object removal, advanced perspective restoration, and AI upscaling.
- Free-form drag placement, image text overlays, custom template editor/importer.
- Full per-printer advanced media/colour controls and measured ink-consumption estimates.
- Global replacement of Ctrl+P in unrelated applications.

## Installation tests
- [ ] Install on a clean Windows 10 x64 machine.
- [ ] Install on a clean Windows 11 x64 machine.
- [ ] Confirm application appears in Start Menu.
- [ ] Confirm optional desktop shortcut.
- [ ] Confirm image right-click command appears.
- [ ] Confirm selecting multiple images opens QPA with the selected batch.
- [ ] Test both the image-specific and generic “Print with Qaem Print Assistant” context-menu entries.
- [ ] Confirm paths with spaces and non-English characters are all imported from a multi-selection.
- [ ] Upgrade over the same preview without losing settings/templates.
- [ ] Uninstall and confirm the QPA right-click entry is removed.
- [ ] Confirm user image files were not moved or modified.

## Printing tests
- [ ] Open a single JPEG and verify preview.
- [ ] Open a mixed batch of JPG/PNG/BMP/TIFF images.
- [ ] Test 1/2/4/6/9 images per page.
- [ ] Import exactly two images, choose “2 per sheet (stacked)”, and verify both appear on the same printed page.
- [ ] Test A4, A5, and Letter selections.
- [ ] Test grayscale output and colour output.
- [ ] Print to a physical printer and compare page layout to preview.
- [ ] Save through Microsoft Print to PDF and confirm the resulting page size/order.
- [ ] Test portrait and landscape source images.
- [ ] Drag an image around the page and confirm the same placement is printed and saved to PDF.\n- [ ] Add text, change its size, drag it, and confirm the overlay appears in the preview and output.\n- [ ] Test a very large image and a small/low-resolution image.
- [ ] Test filenames containing spaces and non-English characters.

## Editing and printer controls
- [ ] Fit, zoom in, and zoom out the page preview; confirm scrollbars allow inspecting the enlarged page.
- [ ] Crop one image using a drag selection; confirm only that image changes.
- [ ] Rotate one selected image while other images remain unchanged.
- [ ] Select multiple images and rotate them independently.
- [ ] Confirm the default edit scope is Selected images and All images is an explicit choice.
- [ ] Confirm printer list populates and the chosen printer receives the job.
- [ ] Test copies and each duplex mode on a printer that supports duplex; confirm unsupported settings are handled by the driver.

## Poster / tiling tests
- [ ] Open Poster / Tiling for a selected image.
- [ ] Enter a known poster size and verify row/column and sheet count.
- [ ] Change A4/A3/Letter and portrait/landscape; verify the count updates.
- [ ] Change overlap and verify adjacent sheets include the shared image area.
- [ ] Print to PDF and confirm sheet order, labels, and registration marks.
- [ ] Assemble a physical sample and verify scale and alignment.

## Image correction tests
- [ ] Rotate one selected image.
- [ ] Select All images and rotate the batch.
- [ ] Apply Auto-trim to an image with a dark uniform border.
- [ ] Confirm Auto-trim leaves images without a detectable border unchanged.
- [ ] Apply contrast to selected images.
- [ ] Adjust brightness from minimum to maximum and confirm the preview changes immediately.
- [ ] Adjust contrast from minimum to maximum and confirm the preview changes immediately.
- [ ] Resize a single image from 25% to 200%; confirm other images remain unchanged and PDF/print match the preview.
- [ ] Select multiple images and confirm size/tone sliders apply to each selected image.
- [ ] Undo changes and confirm the previous preview is restored.
- [ ] Verify the original source files are unchanged.

## Report results
Send the QPA version, Windows edition/build, printer model/driver, the test step, and
what happened to **abbasjj@ymail.com**. Do not send private images or licence codes.
