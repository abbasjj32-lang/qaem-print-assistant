# QPA 0.3.0 Preview — Quick Start

## Install
1. Download **QPA-Setup-win-x64.exe** from the latest preview release.
2. Run the installer. This preview installs per user and does not require administrator
   elevation in the normal case.
3. Optionally select the desktop shortcut.
4. After installation, the **Print with Qaem Print Assistant** command is registered for
   image files in the current Windows user profile.

On Windows 11, the command may be under **Show more options** depending on the Windows
build and context-menu configuration.

## Start a print job
- Select one or more images in File Explorer and right-click **Print with Qaem Print Assistant**;
  or open QPA and use **Add images**.
- Explorer selection should open one QPA window with all selected image files already loaded.
- The application loads images in the background. The window remains responsive.
- Choose A4, A5, or Letter.
- Choose 1, 2, 4, 6, or 9 images per page. **2 per sheet (stacked)** places two imported images on one page.
- Grayscale is the default output. Select Colour when needed.

## Adjust the page
- Drag an image on the page preview to move it. The same position is used for print/PDF.
- Select one or more images, then use **Image size** to resize them independently from 25% to 200%.
- Use **Brightness** and **Contrast** sliders for manual tonal adjustment. Adjustments are non-destructive; use **Reset size, brightness & contrast** to restore defaults.
- For a single image per page, the first image determines automatic portrait/landscape
  orientation.
- Select All images or Selected images in Apply edits to.
- Use Rotate 90°, Auto-trim borders, Auto Levels, Document B&W, or Convert to grayscale.
- Use Undo adjustment to revert the last image operation.
- Enter text under Text overlay, choose a size, then choose Add / Update text.
- Drag the text overlay on the page to position it. Clear removes the overlay.

## Supported input formats

QPA currently imports JPG/JPEG, PNG, BMP, TIFF, and GIF images. PDF and Word/Office document rendering is not yet supported; if a document is passed to the app, QPA reports that limitation rather than silently treating it as an image.

## Create a multi-sheet poster
- Select an image in the image list, then choose **Poster / Tiling**.
- Enter the final poster width and height in centimetres.
- Choose A4, A3, or Letter and the sheet orientation.
- Set the overlap in millimetres so adjacent sheets can be aligned and joined.
- Review the full-poster grid and the selected sheet preview.
- Choose **Print poster…** and select a printer. You can also select Microsoft Print to PDF in the Windows printer dialog.

The poster is divided into sequential rows and columns. Each sheet includes a row/column label and registration marks. The printable content area uses a fixed safe margin; the printer driver may impose additional non-printable margins.

## Print or create a PDF
- Select **Print** to open the Windows printer dialog and select the physical printer.
- Select **Save as PDF** to target the Windows **Microsoft Print to PDF** queue.
  Follow the Windows save prompt to choose the PDF path.

## Important preview limitations
This is an early, unsigned x64 preview for hands-on testing. It does not yet include:
- online 16-digit activation or a production licence service;
- a publisher code-signing certificate or established SmartScreen reputation;
- AI crease repair, object removal, or advanced AI upscaling;
- freeform crop/resize handles, a user template editor, or full per-printer advanced controls;
- native replacement of every application's Ctrl+P dialog.

Auto-trim is a simple heuristic for uniform dark/light borders, not a document-restoration
AI. Always inspect the preview before printing important material.

## Uninstall
Open **Settings → Apps → Installed apps**, select **Qaem Print Assistant**, and uninstall.
The installer removes its per-user File Explorer command. Your original images are never
modified by the preview.


## 0.3.0 smart document workspace
- Use the **Print**, **Image**, **Scan**, and **Text** tabs to keep the common tasks grouped without a long settings panel.
- **Fill page** covers the printable area; **Fit entire document** preserves all document edges.
- Choose paper orientation separately from rotating the selected image.
- Drag the lower-right grip on the selected document to resize it directly on the preview; use the rotate grip at the upper-left for 90° rotation.
- Select an item in the left list to navigate to its sheet.
- Use **Auto detect & straighten** to detect the document's four corners and correct perspective; use **Clean background & clarify text** for local contrast enhancement.
- Use Ctrl+Z to undo, Ctrl+Y or Ctrl+Shift+Z to redo, Ctrl+O to add images, Ctrl+P to print, Ctrl+0 to fit the preview, and Ctrl+R to rotate.
