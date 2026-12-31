# QPA 0.4.0 Preview — Quick Start

## Install and launch
1. Download **QPA-Setup-win-x64.exe** from the latest preview release.
2. Run the installer. QPA installs per user and upgrades the existing installation in place.
3. Optionally create a desktop shortcut.
4. The **Print with Qaem Print Assistant** Explorer command is registered for supported image files.

On Windows 11, the command may appear under **Show more options**. Select several images and invoke the command once. QPA should bring up one window containing the full batch. If Windows launches separate shell activations, QPA forwards them to the existing window and combines the files.

## Everyday printing
- Select one or more JPG, PNG, BMP, TIFF or GIF files in Explorer and choose **Print with Qaem Print Assistant**, or use **Add images** inside QPA.
- The left strip shows a larger, numbered thumbnail for each image. Drag thumbnails up or down to change print order.
- QPA selects the Windows default printer when available. In the Print tab, choose **QPA quick print** for direct printing, or **Windows print dialog** to open the standard Windows printer dialog each time you press **Print**. QPA remembers this choice for your Windows account; change it back at any time in the same menu. The **Open empty Windows print dialog** command opens the native dialog without requiring an image or sending a job. After a successful physical print job, QPA closes by default; disable **Close QPA after sending a print job** to keep the workspace open.
- When the Windows dialog is used, QPA carries the selected printer, supported paper size, copies, and duplex mode back into the job where the driver reports them. Custom driver paper sizes are passed to the printer even when they do not match one of QPA's built-in preview presets.
- Set paper, portrait/landscape orientation, copies, one-sided/two-sided, colour or grayscale, and images per sheet in the compact Print tab.
- **Save as PDF** continues to use Microsoft Print to PDF and opens the Windows save prompt.

## Image size and page layout
- The initial image mode is **Fit entire document**. It preserves the complete source, including landscape images on portrait paper; it does not crop the sides merely to fill the page.
- Choose **Fill page** only when you deliberately want the image to cover the printable area and accept cropping overflow.
- Change paper orientation independently from rotating the image.
- Select an image in the left strip to navigate to the page containing it and display its controls.
- Adjust **Image size** from 10% to 400%, use the lower-right handle to resize directly on the page, or use the rotate handle for a 90° turn.
- Drag the image on the page to position it. The same layout model is used by the preview and print/PDF document.
- Adjust brightness and contrast as needed. Use Undo/Redo or **Restore original image** to reverse edits.

## Two-sided printing
Choose **Two-sided — long edge** or **Two-sided — short edge** in the Print tab. A compact strip appears directly below the main page preview and shows the physical sheet pairings:
- Sheet 1: page 1 front, page 2 back.
- Sheet 2: page 3 front, page 4 back.
- Sheet 3: page 5 front, page 6 back.

The strip follows the current image order and page layout. Reordering thumbnails changes the page sequence and the pairings. An odd final page is shown with a blank reverse side.

## Offline document cleanup
Open the **Scan** tab for local processing tools:
- **Detect edges & adjust 4 points** looks for the page boundary, then opens four draggable corners so you can correct imperfect automatic detection.
- **Clarify text** increases local luminance contrast while preserving page colour.
- **Reduce shadows** estimates uneven lighting and fold shading.
- **Denoise / sharpen** reduces colour noise and applies restrained edge sharpening.
- **JPEG artifact cleanup** uses edge-preserving smoothing to reduce visible block noise and ringing around compressed text.
- **Text document mode** combines JPEG cleanup, shadow flattening, local contrast enhancement and adaptive black-and-white conversion for a cleaner scan-like result.
- **Trim margins** removes clearly blank outer margins while retaining a safety border.
- **Auto levels**, **Clean B&W**, **Contrast** and **Grayscale** provide additional document output modes.

All these operations run locally. They are classical image processing, not generative AI. JPEG cleanup can reduce visible compression artefacts but cannot recover detail already discarded by compression. Text document mode can improve contrast and thresholding, but faint or missing characters may still be lost; always inspect the result before printing. Shadow reduction can make some fold shading less visible; it cannot promise removal of deep physical creases or reconstruct missing paper. Inspect the preview before printing important documents.

## Undo and keyboard
- **Ctrl+Z**: undo the last edit.
- **Ctrl+Y** or **Ctrl+Shift+Z**: redo.
- **Ctrl+O**: add images.
- **Ctrl+P**: print to the selected printer.
- **Ctrl+0**: fit the full sheet in the preview.
- **Ctrl+R**: rotate the selected image.

Text fields keep their normal text-editing undo behaviour.

## Other tools and limitations
- **Crop** opens a manual crop editor.
- **Poster / Tiling** splits one large image across multiple sheets.
- PDF and Word/Office document import is not implemented in this preview.
- OCR, editable text recovery, an offline generative AI model, model-based super-resolution and reliable physical crease reconstruction are not included.
- Printer margins, duplex flipping and colour output depend on the installed driver and require validation on your own printer.

Original files on disk are not overwritten by QPA edits.
