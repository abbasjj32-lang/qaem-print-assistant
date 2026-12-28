# QPA 0.2.0 Preview — Quick Start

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

## Supported input formats\nQPA currently imports JPG/JPEG, PNG, BMP, TIFF, and GIF images. PDF and Word/Office document rendering is not yet supported; if a document is passed to the app, QPA reports that limitation rather than silently treating it as an image.\n\n## Create a multi-sheet poster\n- Select an image in the image list, then choose **Poster / Tiling**.\n- Enter the final poster width and height in centimetres.\n- Choose A4, A3, or Letter and the sheet orientation.\n- Set the overlap in millimetres so adjacent sheets can be aligned and joined.\n- Review the full-poster grid and the selected sheet preview.\n- Choose **Print poster…** and select a printer. You can also select Microsoft Print to PDF in the Windows printer dialog.\n\nThe poster is divided into sequential rows and columns. Each sheet includes a row/column label and registration marks. The printable content area uses a fixed safe margin; the printer driver may impose additional non-printable margins.\n\n## Print or create a PDF
- Select **Print** to open the Windows printer dialog and select the physical printer.
- Select **Save as PDF** to target the Windows **Microsoft Print to PDF** queue.
  Follow the Windows save prompt to choose the PDF path.

## Important preview limitations
This is an early, unsigned x64 preview for hands-on testing. It does not yet include:
- online 16-digit activation or a production licence service;
- a publisher code-signing certificate or established SmartScreen reputation;
- AI crease repair, object removal, or advanced AI upscaling;
- a full manual crop/resize editor, user template editor, or per-printer advanced controls;
- native replacement of every application's Ctrl+P dialog.

Auto-trim is a simple heuristic for uniform dark/light borders, not a document-restoration
AI. Always inspect the preview before printing important material.

## Uninstall
Open **Settings → Apps → Installed apps**, select **Qaem Print Assistant**, and uninstall.
The installer removes its per-user File Explorer command. Your original images are never
modified by the preview.
