using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant.Models;

public sealed class DuplexSheetPreview
{
    public int SheetNumber { get; }
    public string SheetTitle => $"Sheet {SheetNumber}";
    public string FrontLabel { get; }
    public string BackLabel { get; }
    public BitmapSource FrontThumbnail { get; }
    public BitmapSource BackThumbnail { get; }

    public DuplexSheetPreview(
        int sheetNumber,
        int frontPageNumber,
        int? backPageNumber,
        BitmapSource frontThumbnail,
        BitmapSource backThumbnail)
    {
        SheetNumber = sheetNumber;
        FrontLabel = $"Front {frontPageNumber}";
        BackLabel = backPageNumber.HasValue ? $"Back {backPageNumber.Value}" : "Back blank";
        FrontThumbnail = frontThumbnail;
        BackThumbnail = backThumbnail;
    }
}
