using Microsoft.Win32;
using Qaem.PrintAssistant.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Windows.Input;

namespace Qaem.PrintAssistant;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<PrintImageItem> _images = new();
    private readonly ObservableCollection<DuplexSheetPreview> _duplexSheets = new();
    private readonly string[] _startupFiles;
    private readonly List<string> _pendingExternalFiles = new();
    private System.Windows.Threading.DispatcherTimer? _externalFilesTimer;
    private Point _listDragStartPoint;
    private PrintImageItem? _listDragItem;
    private int _pageIndex;
    private double _previewZoom = 1.0;
    private Border? _dragElement;
    private PrintImageItem? _dragItem;
    private Point _dragStart;
    private double _dragOffsetX;
    private double _dragOffsetY;
    private double _dragOriginLeft;
    private double _dragOriginTop;
    private string _overlayText = string.Empty;
    private double _textOffsetX;
    private double _textOffsetY;
    private bool _isDraggingText;
    private TextBlock? _draggingText;
    private Point _textDragStart;
    private double _textDragOffsetX;
    private double _textDragOffsetY;
    private bool _syncingImageControls;
    private bool _scaleEditActive;
    private bool _toneEditActive;
    private List<PrintImageItem> _scaleEditTargets = new();
    private List<PrintImageItem> _toneEditTargets = new();
    private System.Windows.Threading.DispatcherTimer? _tonePreviewTimer;
    private System.Windows.Threading.DispatcherTimer? _duplexPreviewTimer;
    private readonly QpaUserSettings _userSettings;
    private bool _loadingPreferences;

    public MainWindow() : this(null) { }

    public MainWindow(IEnumerable<string>? startupFiles)
    {
        _startupFiles = startupFiles?.ToArray() ?? Array.Empty<string>();
        InitializeComponent();
        ImagesList.ItemsSource = _images;
        DuplexSheetList.ItemsSource = _duplexSheets;

        // User preferences are kept per Windows account and can be changed at any time.
        _userSettings = QpaUserSettings.Load();
        _loadingPreferences = true;
        PrintModeCombo.SelectedIndex = _userSettings.UseWindowsPrintDialog ? 1 : 0;
        PrintModeCombo.SelectionChanged += PrintMode_Changed;
        CloseAfterPrintCheckBox.IsChecked = _userSettings.CloseAfterPrint;
        CloseAfterPrintCheckBox.Click += CloseAfterPrint_Changed;
        _loadingPreferences = false;
    }

    public void QueueExternalFiles(IEnumerable<string> paths)
    {
        var incoming = paths.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
        Dispatcher.BeginInvoke(new Action(() =>
        {
            _pendingExternalFiles.AddRange(incoming);
            _externalFilesTimer ??= new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(450)
            };
            _externalFilesTimer.Stop();
            _externalFilesTimer.Tick -= ExternalFilesTimer_Tick;
            _externalFilesTimer.Tick += ExternalFilesTimer_Tick;
            _externalFilesTimer.Start();
        }));
    }

    private async void ExternalFilesTimer_Tick(object? sender, EventArgs e)
    {
        _externalFilesTimer?.Stop();
        var batch = _pendingExternalFiles
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        _pendingExternalFiles.Clear();
        if (batch.Length == 0) return;
        await LoadFilesAsync(batch);
        ActivateFromExternalLaunch();
    }

    public void ActivateFromExternalLaunch()
    {
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Show();
        Activate();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        PopulatePrinters();
        var startupFiles = _startupFiles
            .Select(NormalizeShellPath)
            .Where(argument => !string.IsNullOrWhiteSpace(argument));
        await LoadFilesAsync(startupFiles);
        RenderPreview();
    }

    private void PopulatePrinters()
    {
        try
        {
            PrinterCombo.Items.Clear();
            var server = new LocalPrintServer();
            var defaultPrinterName = server.DefaultPrintQueue?.Name;
            foreach (var queue in server.GetPrintQueues())
            {
                try
                {
                    queue.Refresh();
                    PrinterCombo.Items.Add(new ComboBoxItem { Content = queue.Name, Tag = queue });
                }
                catch { /* Skip printers that are unavailable to this Windows account. */ }
            }
            if (PrinterCombo.Items.Count > 0)
            {
                var defaultIndex = PrinterCombo.Items.Cast<ComboBoxItem>()
                    .Select((item, index) => new { item, index })
                    .FirstOrDefault(x => string.Equals((x.item.Tag as PrintQueue)?.Name, defaultPrinterName,
                        StringComparison.OrdinalIgnoreCase))?.index ?? 0;
                PrinterCombo.SelectedIndex = defaultIndex;
            }
            else
                StatusText.Text = "No printers were found. Connect a printer or use Microsoft Print to PDF.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Printer discovery failed: {ex.Message}";
        }
    }

    private async void AddImages_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Add images to QPA",
            Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff;*.gif|All files|*.*",
            Multiselect = true
        };
        if (dialog.ShowDialog(this) == true)
            await LoadFilesAsync(dialog.FileNames);
    }

    private async Task LoadFilesAsync(IEnumerable<string> paths)
    {
        var added = 0;
        PrintImageItem? firstAddedItem = null;
        var candidates = paths
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        for (var index = 0; index < candidates.Length; index++)
        {
            var path = candidates[index];
            try
            {
                if (!File.Exists(path))
                {
                    StatusText.Text = $"The file passed by Windows could not be found: {path}";
                    continue;
                }
                if (_images.Any(x => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase)))
                    continue;

                var extension = Path.GetExtension(path).ToLowerInvariant();
                var supported = extension is ".jpg" or ".jpeg" or ".png" or ".bmp" or ".tif" or ".tiff" or ".gif";
                if (!supported)
                {
                    StatusText.Text = extension is ".pdf" or ".doc" or ".docx" or ".rtf"
                        ? $"Received {Path.GetFileName(path)}, but PDF/Office document rendering is not implemented yet. Add an image file instead."
                        : $"Unsupported file type: {extension}. QPA currently imports JPG, PNG, BMP, TIFF, and GIF.";
                    continue;
                }

                var info = new FileInfo(path);
                if (info.Length <= 0 || info.Length > 300L * 1024 * 1024)
                {
                    StatusText.Text = $"Skipped {Path.GetFileName(path)}: file is empty or larger than 300 MB.";
                    continue;
                }

                StatusText.Text = $"Loading {Path.GetFileName(path)} ({index + 1} of {candidates.Length})…";
                var image = await Task.Run(() => DecodeImage(path));
                var newItem = new PrintImageItem(path, image);
                _images.Add(newItem);
                firstAddedItem ??= newItem;
                added++;
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Could not load {Path.GetFileName(path)}: {ex.Message}";
            }
        }

        // Import a batch with one final preview render instead of repainting after
        // every file. Select the first new item so its controls and sheet are visible.
        if (firstAddedItem is not null)
        {
            ImagesList.SelectedItems.Clear();
            ImagesList.SelectedItem = firstAddedItem;
            var selectedIndex = _images.IndexOf(firstAddedItem);
            _pageIndex = Math.Max(0, selectedIndex) / Math.Max(1, ImagesPerPage);
        }
        else if (_images.Count > 0 && ImagesList.SelectedIndex < 0)
        {
            ImagesList.SelectedIndex = 0;
        }

        UpdateCounts();
        RenderPreview();
        if (added > 0)
            StatusText.Text = $"Added {added} image(s). Drag the thumbnails to reorder; select a thumbnail to edit its document.";
    }

    private static string NormalizeShellPath(string argument)
    {
        var path = argument.Trim().Trim('"');
        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) && uri.IsFile)
            path = uri.LocalPath;
        return path;
    }

    private static BitmapSource DecodeImage(string path)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
        image.UriSource = new Uri(Path.GetFullPath(path));
        image.EndInit();
        image.Freeze();
        return image;
    }

    private void RemoveImage_Click(object sender, RoutedEventArgs e)
    {
        var selected = ImagesList.SelectedItems.Cast<PrintImageItem>().ToList();
        if (selected.Count == 0 && ImagesList.SelectedItem is PrintImageItem current)
            selected.Add(current);

        foreach (var item in selected)
            _images.Remove(item);

        if (_images.Count > 0 && ImagesList.SelectedIndex < 0)
            ImagesList.SelectedIndex = 0;

        _pageIndex = 0;
        UpdateCounts();
        RenderPreview();
    }

    private void ImagesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ImagesList.SelectedItem is PrintImageItem selected)
        {
            var index = _images.IndexOf(selected);
            if (index >= 0)
                _pageIndex = index / Math.Max(1, ImagesPerPage);
        }
        SyncImageControls();
        RenderPreview();
    }

    private void Options_Changed(object sender, SelectionChangedEventArgs e)
    {
        RenderPreview();
    }

    private void PreviousPage_Click(object sender, RoutedEventArgs e)
    {
        if (_pageIndex > 0) _pageIndex--;
        RenderPreview();
    }

    private void NextPage_Click(object sender, RoutedEventArgs e)
    {
        var total = GetPageCount();
        if (_pageIndex + 1 < total) _pageIndex++;
        RenderPreview();
    }

    private double GetOverlayFontSize() => OverlaySizeCombo.SelectedIndex switch
    {
        0 => 16, 1 => 20, 3 => 32, _ => 24
    };

    private void AddText_Click(object sender, RoutedEventArgs e)
    {
        var value = OverlayTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            StatusText.Text = "Enter text before adding an overlay.";
            return;
        }

        _overlayText = value;
        _textOffsetX = 0;
        _textOffsetY = 0;
        RenderPreview();
        StatusText.Text = "Text added. Drag it on the page to position it.";
    }

    private void ClearText_Click(object sender, RoutedEventArgs e)
    {
        _overlayText = string.Empty;
        OverlayTextBox.Clear();
        _textOffsetX = 0;
        _textOffsetY = 0;
        RenderPreview();
        StatusText.Text = "Text overlay cleared.";
    }

    private void TextOverlay_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not TextBlock text)
            return;

        _draggingText = text;
        _isDraggingText = true;
        _textDragStart = e.GetPosition(PageCanvas);
        _textDragOffsetX = _textOffsetX;
        _textDragOffsetY = _textOffsetY;
        text.CaptureMouse();
        e.Handled = true;
    }

    private void TextOverlay_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDraggingText || _draggingText is null || !_draggingText.IsMouseCaptured)
            return;

        var current = e.GetPosition(PageCanvas);
        var deltaX = current.X - _textDragStart.X;
        var deltaY = current.Y - _textDragStart.Y;
        var margin = 42.0;
        var maxX = Math.Max(0, PageCanvas.Width - margin * 2 - _draggingText.ActualWidth);
        var maxY = Math.Max(0, PageCanvas.Height - margin * 2 - _draggingText.ActualHeight);
        _textOffsetX = Math.Clamp(_textDragOffsetX + deltaX, 0, maxX);
        _textOffsetY = Math.Clamp(_textDragOffsetY + deltaY, 0, maxY);
        Canvas.SetLeft(_draggingText, margin + _textOffsetX);
        Canvas.SetTop(_draggingText, margin + _textOffsetY);
        StatusText.Text = "Text position updated for print and PDF.";
    }

    private void TextOverlay_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_draggingText is not null)
            _draggingText.ReleaseMouseCapture();
        _draggingText = null;
        _isDraggingText = false;
    }

    private async void Rotate_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(source => Rotate(source, 90), "Rotated image(s).");

    private async void AutoDocument_Click(object sender, RoutedEventArgs e)
    {
        var targets = GetTargets().ToList();
        if (targets.Count == 0)
        {
            MessageBox.Show(this, "Select a document first.", "Smart scan", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (targets.Count > 1)
        {
            await ApplyToTargetsAsync(DocumentCorrection.DetectAndRectify,
                "Detected page edges and corrected perspective for the selected documents.");
            return;
        }

        var item = targets[0];
        try
        {
            Point[] corners;
            var detected = true;
            try
            {
                StatusText.Text = $"Detecting page boundary: {item.Name}…";
                corners = await Task.Run(() => DocumentCorrection.DetectCorners(item.Current));
            }
            catch
            {
                // The user can still place the four corner handles manually.
                corners =
                [
                    new Point(0, 0),
                    new Point(item.Current.PixelWidth - 1, 0),
                    new Point(item.Current.PixelWidth - 1, item.Current.PixelHeight - 1),
                    new Point(0, item.Current.PixelHeight - 1)
                ];
                detected = false;
            }

            var editor = new PerspectiveCorrectionWindow(item.Current, corners, detected) { Owner = this };
            if (editor.ShowDialog() == true && editor.CorrectedImage is not null)
            {
                item.Apply(editor.CorrectedImage);
                RenderPreview();
                StatusText.Text = $"Four-point perspective correction applied to {item.Name}. Use Ctrl+Z to undo.";
            }
            else
            {
                StatusText.Text = "Perspective correction cancelled; the source image was not changed.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Smart scan", MessageBoxButton.OK, MessageBoxImage.Warning);
            StatusText.Text = "Document correction could not be applied.";
        }
    }

    private async void AutoEnhanceDocument_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(DocumentCorrection.EnhanceTextAndBackground,
            "Local contrast and text clarity enhanced. Review the result before printing.");

    private async void ReduceShadows_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(DocumentCorrection.ReduceShadowsAndFoldShading,
            "Reduced uneven lighting and fold shadows. Strong physical creases may remain.");

    private async void DenoiseAndSharpen_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(DocumentCorrection.DenoiseAndSharpen,
            "Reduced image noise and applied restrained sharpening. Review fine details before printing.");

    private async void ReduceJpegArtifacts_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(DocumentCorrection.ReduceJpegArtifacts,
            "Reduced visible JPEG block noise and ringing. Inspect small text for detail loss.");

    private async void CleanTextDocument_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(source =>
            AdaptiveDocumentBlackWhite(
                DocumentCorrection.EnhanceTextAndBackground(
                    DocumentCorrection.ReduceShadowsAndFoldShading(
                        DocumentCorrection.ReduceJpegArtifacts(source)))),
            "Applied the text-document cleanup pipeline. Review faint characters before printing.");

    private async void Grayscale_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(ToGrayscale, "Converted image(s) to grayscale.");

    private async void Contrast_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(source => AdjustContrast(source, 1.22), "Improved contrast.");

    private async void AutoTrim_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(DocumentCorrection.TrimBlankMargins, "Trimmed blank outer margins while retaining a safety border.");

    private async void AutoLevels_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(AutoLevels, "Applied automatic tonal levels. Review the result before printing.");

    private async void DocumentBinarize_Click(object sender, RoutedEventArgs e) =>
        await ApplyToTargetsAsync(AdaptiveDocumentBlackWhite, "Applied adaptive document black and white. Review fine details before printing.");

    private void Undo_Click(object sender, RoutedEventArgs e)
    {
        var changed = 0;
        foreach (var item in GetTargets())
            if (item.Undo()) changed++;
        SyncImageControls();
        RenderPreview();
        StatusText.Text = changed == 0 ? "There are no adjustments to undo." : $"Undid the last adjustment on {changed} image(s).";
    }

    private void Redo_Click(object sender, RoutedEventArgs e)
    {
        var changed = 0;
        foreach (var item in GetTargets())
            if (item.Redo()) changed++;
        SyncImageControls();
        RenderPreview();
        StatusText.Text = changed == 0 ? "There are no adjustments to redo." : $"Restored {changed} adjustment(s).";
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        var control = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        var shift = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
        if (!control) return;

        // Preserve the text editing undo stack when a text input has focus.
        if (Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase &&
            e.Key is Key.Z or Key.Y)
            return;

        if (e.Key == Key.Z || (e.Key == Key.Z && shift))
        {
            if (shift) Redo_Click(this, new RoutedEventArgs());
            else Undo_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.Y)
        {
            Redo_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.O)
        {
            AddImages_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.P)
        {
            Print_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.D0 || e.Key == Key.NumPad0)
        {
            ZoomFit_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.R)
        {
            RotateSelected_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
    }

    private void ResetAllEdits_Click(object sender, RoutedEventArgs e)
    {
        var targets = GetTargets().ToList();
        foreach (var item in targets) item.ResetAll();
        SyncImageControls();
        RenderPreview();
        StatusText.Text = $"Restored {targets.Count} selected image(s) to their imported originals.";
    }

    private async Task ApplyToTargetsAsync(Func<BitmapSource, BitmapSource> operation, string message)
    {
        var targets = GetTargets().ToList();
        if (targets.Count == 0)
        {
            MessageBox.Show(this, "Add or select an image first.", "Qaem Print Assistant", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var processed = 0;
        foreach (var item in targets)
        {
            try
            {
                StatusText.Text = $"Processing {processed + 1} of {targets.Count}: {item.Name}…";
                var source = item.Current;
                var result = await Task.Run(() => operation(source));
                item.Apply(result);
                processed++;
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Skipped {item.Name}: {ex.Message}";
            }
        }

        RenderPreview();
        StatusText.Text = message;
    }

    private IEnumerable<PrintImageItem> GetTargets()
    {
        if (ApplyScopeCombo.SelectedIndex == 1)
        {
            var selected = ImagesList.SelectedItems.Cast<PrintImageItem>().ToList();
            if (selected.Count > 0) return selected;
            if (ImagesList.SelectedItem is PrintImageItem current) return new[] { current };
        }
        return _images.ToList();
    }

    private static BitmapSource Rotate(BitmapSource source, double angle)
    {
        var transformed = new TransformedBitmap(source, new RotateTransform(angle));
        transformed.Freeze();
        return transformed;
    }

    private static BitmapSource ToGrayscale(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Gray8, null, 0);
        converted.Freeze();
        return converted;
    }

    private static BitmapSource AdjustContrast(BitmapSource source, double factor)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var stride = converted.PixelWidth * 4;
        var pixels = new byte[stride * converted.PixelHeight];
        converted.CopyPixels(pixels, stride, 0);

        for (var i = 0; i < pixels.Length; i += 4)
        {
            for (var channel = 0; channel < 3; channel++)
                pixels[i + channel] = (byte)Math.Clamp((int)(((pixels[i + channel] - 128) * factor) + 128), 0, 255);
        }

        var result = BitmapSource.Create(converted.PixelWidth, converted.PixelHeight, converted.DpiX, converted.DpiY,
            PixelFormats.Bgra32, null, pixels, stride);
        result.Freeze();
        return result;
    }

    private static BitmapSource AutoLevels(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var width = converted.PixelWidth;
        var height = converted.PixelHeight;
        var stride = width * 4;
        var pixels = new byte[stride * height];
        converted.CopyPixels(pixels, stride, 0);

        var histogram = new int[256];
        for (var i = 0; i < pixels.Length; i += 4)
        {
            var luma = (int)Math.Clamp(Math.Round(pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114), 0, 255);
            histogram[luma]++;
        }

        var total = width * height;
        var lowTarget = (int)(total * 0.01);
        var highTarget = (int)(total * 0.99);
        var cumulative = 0;
        var low = 0;
        var high = 255;
        for (var i = 0; i < 256; i++)
        {
            cumulative += histogram[i];
            if (cumulative >= lowTarget) { low = i; break; }
        }
        cumulative = 0;
        for (var i = 0; i < 256; i++)
        {
            cumulative += histogram[i];
            if (cumulative >= highTarget) { high = i; break; }
        }
        if (high - low < 24) return source;

        var scale = 255.0 / (high - low);
        for (var i = 0; i < pixels.Length; i += 4)
            for (var channel = 0; channel < 3; channel++)
                pixels[i + channel] = (byte)Math.Clamp((int)Math.Round((pixels[i + channel] - low) * scale), 0, 255);

        var result = BitmapSource.Create(width, height, converted.DpiX, converted.DpiY, PixelFormats.Bgra32, null, pixels, stride);
        result.Freeze();
        return result;
    }

    private static BitmapSource AdaptiveDocumentBlackWhite(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var width = converted.PixelWidth;
        var height = converted.PixelHeight;
        var stride = width * 4;
        var pixels = new byte[stride * height];
        converted.CopyPixels(pixels, stride, 0);

        var gray = new byte[width * height];
        var integral = new long[(width + 1) * (height + 1)];
        var integralWidth = width + 1;
        for (var y = 0; y < height; y++)
        {
            long rowSum = 0;
            for (var x = 0; x < width; x++)
            {
                var i = y * stride + x * 4;
                var value = (byte)Math.Clamp((int)Math.Round(pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114), 0, 255);
                gray[y * width + x] = value;
                rowSum += value;
                integral[(y + 1) * integralWidth + x + 1] = integral[y * integralWidth + x + 1] + rowSum;
            }
        }

        const int radius = 15;
        const double offset = 9;
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var x0 = Math.Max(0, x - radius);
            var y0 = Math.Max(0, y - radius);
            var x1 = Math.Min(width, x + radius + 1);
            var y1 = Math.Min(height, y + radius + 1);
            var sum = integral[y1 * integralWidth + x1] - integral[y0 * integralWidth + x1]
                    - integral[y1 * integralWidth + x0] + integral[y0 * integralWidth + x0];
            var count = (x1 - x0) * (y1 - y0);
            var threshold = sum / (double)count - offset;
            var value = gray[y * width + x] < threshold ? (byte)0 : (byte)255;
            var i = y * stride + x * 4;
            pixels[i] = value;
            pixels[i + 1] = value;
            pixels[i + 2] = value;
        }

        var result = BitmapSource.Create(width, height, converted.DpiX, converted.DpiY, PixelFormats.Bgra32, null, pixels, stride);
        result.Freeze();
        return result;
    }

    private static BitmapSource TrimUniformBorders(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var width = converted.PixelWidth;
        var height = converted.PixelHeight;
        var stride = width * 4;
        var pixels = new byte[stride * height];
        converted.CopyPixels(pixels, stride, 0);

        int RowCrop(int y)
        {
            double sum = 0, sum2 = 0;
            for (var x = 0; x < width; x++)
            {
                var i = y * stride + x * 4;
                var luminance = pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114;
                sum += luminance; sum2 += luminance * luminance;
            }
            var mean = sum / width;
            var variance = (sum2 / width) - (mean * mean);
            return (mean < 16 || mean > 248) && variance < 22 ? 1 : 0;
        }

        int ColCrop(int x)
        {
            double sum = 0, sum2 = 0;
            for (var y = 0; y < height; y++)
            {
                var i = y * stride + x * 4;
                var luminance = pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114;
                sum += luminance; sum2 += luminance * luminance;
            }
            var mean = sum / height;
            var variance = (sum2 / height) - (mean * mean);
            return (mean < 16 || mean > 248) && variance < 22 ? 1 : 0;
        }

        var top = 0;
        var bottom = height - 1;
        var left = 0;
        var right = width - 1;
        var maxY = (int)(height * 0.12);
        var maxX = (int)(width * 0.12);

        while (top < maxY && top < bottom && RowCrop(top) == 1) top++;
        while (height - 1 - bottom < maxY && bottom > top && RowCrop(bottom) == 1) bottom--;
        while (left < maxX && left < right && ColCrop(left) == 1) left++;
        while (width - 1 - right < maxX && right > left && ColCrop(right) == 1) right--;

        if (left == 0 && top == 0 && right == width - 1 && bottom == height - 1)
            return source;

        var cropWidth = right - left + 1;
        var cropHeight = bottom - top + 1;
        if (cropWidth < width * 0.6 || cropHeight < height * 0.6)
            return source;

        var cropped = new CroppedBitmap(source, new Int32Rect(left, top, cropWidth, cropHeight));
        cropped.Freeze();
        return cropped;
    }

    private int ImagesPerPage => LayoutCombo.SelectedIndex switch
    {
        1 => 2, 2 => 4, 3 => 6, 4 => 9, _ => 1
    };

    private int GetPageCount() => _images.Count == 0 ? 0 : (int)Math.Ceiling((double)_images.Count / ImagesPerPage);

    private (double Width, double Height) GetPaperSize()
    {
        var size = PaperCombo.SelectedIndex switch
        {
            1 => (Width: 559.0, Height: 794.0),
            2 => (Width: 816.0, Height: 1056.0),
            _ => (Width: 794.0, Height: 1123.0)
        };

        var orientation = OrientationCombo?.SelectedIndex ?? 0;
        var landscape = orientation == 2 ||
            (orientation == 0 && ImagesPerPage == 1 && _images.Count > 0 &&
             _images[0].Current.PixelWidth > _images[0].Current.PixelHeight);
        if (orientation == 1) landscape = false;
        return landscape ? (size.Height, size.Width) : size;
    }

    private Stretch GetImageStretch() =>
        ImageFitCombo?.SelectedIndex == 1 ? Stretch.Uniform : Stretch.UniformToFill;

    private void UpdateCounts()
    {
        ImageCountText.Text = $"{_images.Count} item(s)";
        for (var i = 0; i < _images.Count; i++)
            _images[i].SetOrderNumber(i + 1);
    }

    private void Duplex_Changed(object sender, SelectionChangedEventArgs e)
    {
        RenderPreview();
    }

    private void UpdateDuplexReview()
    {
        if (DuplexReviewPanel is null || DuplexCombo is null) return;
        var duplexEnabled = DuplexCombo.SelectedIndex is 2 or 3;
        DuplexReviewPanel.Visibility = duplexEnabled ? Visibility.Visible : Visibility.Collapsed;
        if (!duplexEnabled)
        {
            _duplexPreviewTimer?.Stop();
            _duplexSheets.Clear();
            DuplexSummaryText.Text = "One-sided printing";
            return;
        }

        // The main page remains immediate. Refresh the miniature front/back sheets
        // only after the user pauses editing, preventing repeated thumbnail rendering
        // while resizing, adjusting tone, or dragging print order.
        var pageCount = GetPageCount();
        DuplexSummaryText.Text = pageCount == 0
            ? "No pages"
            : string.Join("  ·  ", Enumerable.Range(0, (pageCount + 1) / 2)
                .Select(i => $"{i * 2 + 1}/{(i * 2 + 2 <= pageCount ? i * 2 + 2 : "—")}"));

        _duplexPreviewTimer ??= new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(220)
        };
        _duplexPreviewTimer.Stop();
        _duplexPreviewTimer.Tick -= DuplexPreviewTimer_Tick;
        _duplexPreviewTimer.Tick += DuplexPreviewTimer_Tick;
        _duplexPreviewTimer.Start();
    }

    private void DuplexPreviewTimer_Tick(object? sender, EventArgs e)
    {
        _duplexPreviewTimer?.Stop();
        if (DuplexCombo.SelectedIndex is not (2 or 3)) return;

        var pageCount = GetPageCount();
        _duplexSheets.Clear();
        for (var sheet = 0; sheet * 2 < pageCount; sheet++)
        {
            var front = sheet * 2;
            var back = front + 1;
            _duplexSheets.Add(new DuplexSheetPreview(
                sheet + 1,
                front + 1,
                back < pageCount ? back + 1 : null,
                RenderPageThumbnail(front),
                back < pageCount ? RenderPageThumbnail(back) : CreateBlankPageThumbnail()));
        }
    }

    private BitmapSource CreateBlankPageThumbnail()
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, new Pen(new SolidColorBrush(Color.FromRgb(215, 222, 230)), 1), new Rect(0, 0, 58, 78));
            dc.DrawText(new FormattedText("Blank", System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, new Typeface("Segoe UI"), 8, Brushes.Gray,
                VisualTreeHelper.GetDpi(this).PixelsPerDip), new Point(16, 33));
        }
        var bitmap = new RenderTargetBitmap(58, 78, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }

    private BitmapSource RenderPageThumbnail(int pageIndex)
    {
        const int thumbWidth = 58;
        const int thumbHeight = 78;
        var paper = GetPaperSize();
        var margin = 24.0;
        var gap = 14.0;
        var columns = ImagesPerPage switch { 1 => 1, 2 => 1, 6 => 2, 9 => 3, _ => 2 };
        var rows = (int)Math.Ceiling((double)ImagesPerPage / columns);
        var contentWidth = paper.Width - margin * 2;
        var contentHeight = paper.Height - margin * 2;
        var cellWidth = ImagesPerPage == 1 ? contentWidth : (contentWidth - gap * (columns - 1)) / columns;
        var cellHeight = ImagesPerPage == 1 ? contentHeight : (contentHeight - gap * (rows - 1)) / rows;
        var scaleX = thumbWidth / paper.Width;
        var scaleY = thumbHeight / paper.Height;
        var start = pageIndex * ImagesPerPage;

        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, new Pen(new SolidColorBrush(Color.FromRgb(215, 222, 230)), 0.7),
                new Rect(0, 0, thumbWidth, thumbHeight));

            for (var index = 0; index < ImagesPerPage && start + index < _images.Count; index++)
            {
                var item = _images[start + index];
                var row = index / columns;
                var column = index % columns;
                var baseLeft = ImagesPerPage == 1 ? margin : margin + column * (cellWidth + gap);
                var baseTop = ImagesPerPage == 1 ? margin : margin + row * (cellHeight + gap);
                var cell = new Rect(
                    (baseLeft + item.OffsetX) * scaleX,
                    (baseTop + item.OffsetY) * scaleY,
                    cellWidth * item.Scale * scaleX,
                    cellHeight * item.Scale * scaleY);
                dc.PushClip(new RectangleGeometry(cell));
                var bitmap = GetOutputBitmap(item);
                var imageScale = GetImageStretch() == Stretch.UniformToFill
                    ? Math.Max(cell.Width / bitmap.PixelWidth, cell.Height / bitmap.PixelHeight)
                    : Math.Min(cell.Width / bitmap.PixelWidth, cell.Height / bitmap.PixelHeight);
                var drawWidth = bitmap.PixelWidth * imageScale;
                var drawHeight = bitmap.PixelHeight * imageScale;
                var imageRect = new Rect(cell.Left + (cell.Width - drawWidth) / 2,
                    cell.Top + (cell.Height - drawHeight) / 2, drawWidth, drawHeight);
                dc.DrawImage(bitmap, imageRect);
                dc.Pop();
            }
        }

        var result = new RenderTargetBitmap(thumbWidth, thumbHeight, 96, 96, PixelFormats.Pbgra32);
        result.Render(visual);
        result.Freeze();
        return result;
    }

    private void ImagesList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _listDragStartPoint = e.GetPosition(ImagesList);
        var source = e.OriginalSource as DependencyObject;
        var container = source is null ? null : ItemsControl.ContainerFromElement(ImagesList, source) as ListBoxItem;
        _listDragItem = container?.DataContext as PrintImageItem;
    }

    private void ImagesList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed || _listDragItem is null) return;
        var current = e.GetPosition(ImagesList);
        var delta = current - _listDragStartPoint;
        if (Math.Abs(delta.Y) < SystemParameters.MinimumVerticalDragDistance &&
            Math.Abs(delta.X) < SystemParameters.MinimumHorizontalDragDistance) return;

        var dragged = _listDragItem;
        _listDragItem = null;
        DragDrop.DoDragDrop(ImagesList, dragged, DragDropEffects.Move);
    }

    private void ImagesList_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(typeof(PrintImageItem)) ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void ImagesList_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(PrintImageItem)) || e.Data.GetData(typeof(PrintImageItem)) is not PrintImageItem dragged)
            return;
        var targetContainer = ItemsControl.ContainerFromElement(ImagesList, e.OriginalSource as DependencyObject) as ListBoxItem;
        var target = targetContainer?.DataContext as PrintImageItem;
        var oldIndex = _images.IndexOf(dragged);
        var newIndex = target is null ? _images.Count - 1 : _images.IndexOf(target);
        if (oldIndex < 0 || newIndex < 0 || oldIndex == newIndex) return;

        _images.Move(oldIndex, newIndex);
        ImagesList.SelectedItem = dragged;
        UpdateCounts();
        _pageIndex = _images.IndexOf(dragged) / Math.Max(1, ImagesPerPage);
        RenderPreview();
        StatusText.Text = "Print order updated. Duplex sheets now pair pages 1/2, 3/4, and so on.";
    }

    private BitmapSource GetOutputBitmap(PrintImageItem item) =>
        item.GetAdjustedImage(grayscale: OutputCombo.SelectedIndex == 0);

    private List<PrintImageItem> GetSelectedImages()
    {
        var selected = ImagesList.SelectedItems.Cast<PrintImageItem>().ToList();
        if (selected.Count == 0 && ImagesList.SelectedItem is PrintImageItem current)
            selected.Add(current);
        return selected;
    }

    private void SyncImageControls()
    {
        var item = ImagesList.SelectedItem as PrintImageItem;
        if (item is null || ImageScaleSlider is null) return;
        _syncingImageControls = true;
        ImageScaleSlider.Value = item.Scale * 100;
        BrightnessSlider.Value = item.Brightness;
        ContrastSlider.Value = item.Contrast;
        ImageScaleValueText.Text = $"{item.Scale:P0}";
        BrightnessValueText.Text = item.Brightness.ToString("0");
        ContrastValueText.Text = $"{item.Contrast:0.00}×";
        _syncingImageControls = false;
    }

    private void ImageScaleSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _scaleEditTargets = GetSelectedImages();
        foreach (var item in _scaleEditTargets) item.BeginTransformChange();
        _scaleEditActive = true;
    }

    private void ImageScaleSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _scaleEditActive = false;
        _scaleEditTargets.Clear();
    }

    private void ImageScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_syncingImageControls || !IsLoaded) return;
        var targets = _scaleEditActive ? _scaleEditTargets : GetSelectedImages();
        foreach (var item in targets)
        {
            if (_scaleEditActive) item.SetScaleDuringTransform(ImageScaleSlider.Value / 100.0);
            else item.SetScale(ImageScaleSlider.Value / 100.0);
        }
        ImageScaleValueText.Text = $"{ImageScaleSlider.Value:0}%";
        RenderPreview();
    }

    private void ToneSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _toneEditTargets = GetSelectedImages();
        foreach (var item in _toneEditTargets) item.BeginToneChange();
        _toneEditActive = true;
    }

    private void ToneSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _toneEditActive = false;
        _toneEditTargets.Clear();
    }

    private void ToneSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_syncingImageControls || !IsLoaded) return;
        var toneTargets = _toneEditActive ? _toneEditTargets : GetSelectedImages();
        foreach (var item in toneTargets)
        {
            if (_toneEditActive) item.SetToneDuringTransform(BrightnessSlider.Value, ContrastSlider.Value);
            else item.SetTone(BrightnessSlider.Value, ContrastSlider.Value);
        }
        BrightnessValueText.Text = $"{BrightnessSlider.Value:0}";
        ContrastValueText.Text = $"{ContrastSlider.Value:0.00}×";
        _tonePreviewTimer ??= new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(140)
        };
        _tonePreviewTimer.Stop();
        _tonePreviewTimer.Tick -= TonePreviewTimer_Tick;
        _tonePreviewTimer.Tick += TonePreviewTimer_Tick;
        _tonePreviewTimer.Start();
    }

    private void TonePreviewTimer_Tick(object? sender, EventArgs e)
    {
        _tonePreviewTimer?.Stop();
        RenderPreview();
    }

    private void ResetImageControls_Click(object sender, RoutedEventArgs e)
    {
        foreach (var item in GetSelectedImages())
        {
            item.SetScale(1.0);
            item.SetTone(0, 1.0);
        }
        SyncImageControls();
        RenderPreview();
        StatusText.Text = "Selected image size, brightness and contrast reset.";
    }

    private void RenderPreview()
    {
        if (PageCanvas is null || PaperCombo is null || LayoutCombo is null) return;

        var size = GetPaperSize();
        PageFrame.Width = size.Width;
        PageFrame.Height = size.Height;
        PageCanvas.Width = size.Width;
        PageCanvas.Height = size.Height;
        PageCanvas.Children.Clear();

        var totalPages = GetPageCount();
        if (totalPages == 0)
        {
            PageInfoText.Text = "Page 0 of 0";
            UpdateCounts();
            UpdateDuplexReview();
            return;
        }

        _pageIndex = Math.Clamp(_pageIndex, 0, totalPages - 1);
        var margin = 24.0;
        var gap = 14.0;
        var columns = ImagesPerPage switch { 1 => 1, 2 => 1, 6 => 2, 9 => 3, _ => 2 };
        var rows = (int)Math.Ceiling((double)ImagesPerPage / columns);
        var contentWidth = size.Width - margin * 2;
        var contentHeight = size.Height - margin * 2;
        var cellWidth = ImagesPerPage == 1
            ? contentWidth
            : (contentWidth - gap * (columns - 1)) / columns;
        var cellHeight = ImagesPerPage == 1
            ? contentHeight
            : (contentHeight - gap * (rows - 1)) / rows;
        var start = _pageIndex * ImagesPerPage;

        for (var index = 0; index < ImagesPerPage && start + index < _images.Count; index++)
        {
            var row = index / columns;
            var column = index % columns;
            var item = _images[start + index];
            var baseLeft = ImagesPerPage == 1
                ? margin + (contentWidth - cellWidth) / 2
                : margin + column * (cellWidth + gap);
            var baseTop = ImagesPerPage == 1
                ? margin + (contentHeight - cellHeight) / 2
                : margin + row * (cellHeight + gap);

            var scaledCellWidth = cellWidth * item.Scale;
            var scaledCellHeight = cellHeight * item.Scale;
            var imageContent = new Grid();
            imageContent.Children.Add(new Image
            {
                Source = GetOutputBitmap(item),
                Stretch = GetImageStretch(),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            });
            var cell = new Border
            {
                Tag = item,
                Cursor = Cursors.SizeAll,
                Width = scaledCellWidth,
                Height = scaledCellHeight,
                BorderBrush = new SolidColorBrush(Color.FromRgb(232, 237, 241)),
                BorderThickness = new Thickness(0.4),
                Padding = new Thickness(0),
                ClipToBounds = true,
                Child = imageContent
            };

            // Only the active document shows on-canvas edit handles, keeping the canvas clean.
            if (ReferenceEquals(ImagesList.SelectedItem, item))
            {
                var rotateButton = new Button
                {
                    Content = "\uE7AD",
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    Width = 24,
                    Height = 24,
                    Padding = new Thickness(0),
                    FontSize = 15,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Background = Brushes.White,
                    Foreground = new SolidColorBrush(Color.FromRgb(23, 52, 81)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(190, 204, 216)),
                    ToolTip = "Rotate this document 90°"
                };
                rotateButton.Click += (_, _) =>
                {
                    item.Apply(Rotate(item.Current, 90));
                    RenderPreview();
                    StatusText.Text = "Document rotated on the page. Use Ctrl+Z to undo.";
                };
                imageContent.Children.Add(rotateButton);

                var resizeGrip = new Thumb
                {
                    Width = 16,
                    Height = 16,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Cursor = Cursors.SizeNWSE,
                    Background = new SolidColorBrush(Color.FromRgb(30, 112, 166)),
                    Opacity = 0.9,
                    ToolTip = "Drag to resize this document on the paper"
                };
                resizeGrip.DragStarted += (_, _) => item.BeginTransformChange();
                resizeGrip.DragDelta += (_, args) =>
                {
                    var horizontalRatio = args.HorizontalChange / Math.Max(1, cellWidth);
                    var verticalRatio = args.VerticalChange / Math.Max(1, cellHeight);
                    var delta = Math.Abs(horizontalRatio) >= Math.Abs(verticalRatio)
                        ? horizontalRatio : verticalRatio;
                    item.SetScaleDuringTransform(item.Scale + delta);
                    cell.Width = cellWidth * item.Scale;
                    cell.Height = cellHeight * item.Scale;
                    Canvas.SetLeft(cell, baseLeft + (cellWidth - cell.Width) / 2 + item.OffsetX);
                    Canvas.SetTop(cell, baseTop + (cellHeight - cell.Height) / 2 + item.OffsetY);
                };
                resizeGrip.DragCompleted += (_, _) =>
                {
                    SyncImageControls();
                    RenderPreview();
                    StatusText.Text = "Image resized on the page. Use Ctrl+Z to undo.";
                };
                imageContent.Children.Add(resizeGrip);
            }

            cell.PreviewMouseLeftButtonDown += ImageCell_MouseDown;
            cell.PreviewMouseMove += ImageCell_MouseMove;
            cell.PreviewMouseLeftButtonUp += ImageCell_MouseUp;
            Canvas.SetLeft(cell, baseLeft + (cellWidth - scaledCellWidth) / 2 + item.OffsetX);
            Canvas.SetTop(cell, baseTop + (cellHeight - scaledCellHeight) / 2 + item.OffsetY);
            PageCanvas.Children.Add(cell);
        }

        if (!string.IsNullOrWhiteSpace(_overlayText))
        {
            var overlay = new TextBlock
            {
                Text = _overlayText,
                Width = Math.Min(420, size.Width - margin * 2),
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = GetOverlayFontSize(),
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.Black,
                Background = new SolidColorBrush(Color.FromArgb(218, 255, 255, 255)),
                Padding = new Thickness(8),
                Cursor = Cursors.SizeAll
            };
            overlay.PreviewMouseLeftButtonDown += TextOverlay_MouseDown;
            overlay.PreviewMouseMove += TextOverlay_MouseMove;
            overlay.PreviewMouseLeftButtonUp += TextOverlay_MouseUp;
            Canvas.SetLeft(overlay, margin + _textOffsetX);
            Canvas.SetTop(overlay, margin + _textOffsetY);
            PageCanvas.Children.Add(overlay);
        }

        PageInfoText.Text = $"Page {_pageIndex + 1} of {totalPages}";
        UpdateCounts();
        UpdateDuplexReview();
    }

    private void ImageCell_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border cell || cell.Tag is not PrintImageItem item)
            return;

        // Let the on-canvas rotate button and resize Thumb receive their own pointer gestures.
        var source = e.OriginalSource as DependencyObject;
        while (source is not null && !ReferenceEquals(source, cell))
        {
            if (source is Button or Thumb) return;
            source = VisualTreeHelper.GetParent(source);
        }

        _dragElement = cell;
        _dragItem = item;
        _dragStart = e.GetPosition(PageCanvas);
        item.BeginPlacementChange();
        _dragOffsetX = item.OffsetX;
        _dragOffsetY = item.OffsetY;
        _dragOriginLeft = Canvas.GetLeft(cell) - item.OffsetX;
        _dragOriginTop = Canvas.GetTop(cell) - item.OffsetY;
        cell.CaptureMouse();
        e.Handled = true;
    }

    private void ImageCell_MouseMove(object sender, MouseEventArgs e)
    {
        if (_dragElement is null || _dragItem is null || !_dragElement.IsMouseCaptured)
            return;

        var current = e.GetPosition(PageCanvas);
        var deltaX = current.X - _dragStart.X;
        var deltaY = current.Y - _dragStart.Y;
        var minX = -_dragOriginLeft;
        var minY = -_dragOriginTop;
        var maxX = Math.Max(minX, PageCanvas.Width - _dragOriginLeft - _dragElement.Width);
        var maxY = Math.Max(minY, PageCanvas.Height - _dragOriginTop - _dragElement.Height);
        var offsetX = Math.Clamp(_dragOffsetX + deltaX, minX, maxX);
        var offsetY = Math.Clamp(_dragOffsetY + deltaY, minY, maxY);

        _dragItem.SetPlacementOffset(offsetX, offsetY);
        Canvas.SetLeft(_dragElement, _dragOriginLeft + offsetX);
        Canvas.SetTop(_dragElement, _dragOriginTop + offsetY);
        StatusText.Text = "Image position updated. The same layout will be used for printing and PDF.";
    }

    private void ImageCell_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_dragElement is not null)
        {
            _dragElement.ReleaseMouseCapture();
            _dragElement = null;
            _dragItem = null;
            RenderPreview();
            StatusText.Text = "Image placement saved for this print job.";
        }
    }

    private void Crop_Click(object sender, RoutedEventArgs e)
    {
        if (ImagesList.SelectedItem is not PrintImageItem item)
        {
            MessageBox.Show(this, "Select one image to crop.", "Crop image", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new CropImageWindow(item.Current) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.CroppedImage is not null)
        {
            item.Apply(dialog.CroppedImage);
            RenderPreview();
            StatusText.Text = $"Crop applied to {item.Name}. The original file is unchanged.";
        }
    }

    private async void RotateSelected_Click(object sender, RoutedEventArgs e)
    {
        var selected = ImagesList.SelectedItems.Cast<PrintImageItem>().ToList();
        if (selected.Count == 0 && ImagesList.SelectedItem is PrintImageItem current)
            selected.Add(current);
        if (selected.Count == 0)
        {
            MessageBox.Show(this, "Select one or more images first.", "Rotate images", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        foreach (var item in selected)
        {
            var rotated = await Task.Run(() => Rotate(item.Current, 90));
            item.Apply(rotated);
        }
        RenderPreview();
        StatusText.Text = $"Rotated {selected.Count} selected image(s) independently.";
    }

    private void ZoomIn_Click(object sender, RoutedEventArgs e) => SetPreviewZoom(_previewZoom + 0.15);
    private void ZoomOut_Click(object sender, RoutedEventArgs e) => SetPreviewZoom(_previewZoom - 0.15);
    private void ZoomFit_Click(object sender, RoutedEventArgs e) => SetPreviewZoom(1.0);

    private void SetPreviewZoom(double zoom)
    {
        _previewZoom = Math.Clamp(zoom, 0.5, 2.5);
        PageViewbox.MaxWidth = 520 * _previewZoom;
        PageViewbox.MaxHeight = 650 * _previewZoom;
        StatusText.Text = _previewZoom == 1.0 ? "Preview fitted to available space." : $"Preview zoom: {_previewZoom:P0}.";
    }

    private void Poster_Click(object sender, RoutedEventArgs e)
    {
        var item = ImagesList.SelectedItem as PrintImageItem ?? _images.FirstOrDefault();
        if (item is null)
        {
            MessageBox.Show(this, "Add or select an image first.", "Qaem Print Assistant",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var window = new PosterTilingWindow(item.Current) { Owner = this };
        window.ShowDialog();
    }

    private void PrintMode_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (_loadingPreferences) return;

        _userSettings.UseWindowsPrintDialog = PrintModeCombo.SelectedIndex == 1;
        if (_userSettings.TrySave(out var error))
        {
            StatusText.Text = _userSettings.UseWindowsPrintDialog
                ? "Windows print dialog enabled. This choice will be remembered."
                : "QPA quick print enabled. This choice will be remembered.";
        }
        else
        {
            StatusText.Text = $"Print mode changed for this session, but could not be saved: {error}";
        }
    }

    private void OpenWindowsDialog_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new PrintDialog();
            if ((PrinterCombo.SelectedItem as ComboBoxItem)?.Tag is PrintQueue queue)
                dialog.PrintQueue = queue;

            var pageSize = GetPaperSize();
            dialog.PrintTicket = new PrintTicket
            {
                PageMediaSize = new PageMediaSize(pageSize.Width, pageSize.Height),
                PageOrientation = pageSize.Width > pageSize.Height ? PageOrientation.Landscape : PageOrientation.Portrait
            };

            // This is intentionally a standalone, empty Windows dialog. It lets users
            // inspect driver capabilities without creating or sending a print job.
            dialog.ShowDialog();
            StatusText.Text = "Windows print dialog closed. No document was sent.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"The Windows print dialog could not be opened.\\n\\n{ex.Message}",
                "Print dialog", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseAfterPrint_Changed(object sender, RoutedEventArgs e)
    {
        _userSettings.CloseAfterPrint = CloseAfterPrintCheckBox.IsChecked == true;
        if (!_userSettings.TrySave(out var error))
            StatusText.Text = $"Close-after-print preference could not be saved: {error}";
    }

    private void Print_Click(object sender, RoutedEventArgs e) =>
        RunPrint(saveAsPdf: false, showDriverDialog: PrintModeCombo.SelectedIndex == 1);

    private void SavePdf_Click(object sender, RoutedEventArgs e) => RunPrint(saveAsPdf: true, showDriverDialog: true);

    private void RunPrint(bool saveAsPdf, bool showDriverDialog = false)
    {
        if (_images.Count == 0)
        {
            MessageBox.Show(this, "Add at least one image before printing.", "Qaem Print Assistant",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            var dialog = new PrintDialog();
            var selectedQueue = (PrinterCombo.SelectedItem as ComboBoxItem)?.Tag as PrintQueue;
            if (selectedQueue is not null)
                dialog.PrintQueue = selectedQueue;
            else if (!saveAsPdf && !showDriverDialog)
            {
                MessageBox.Show(this, "Choose an available printer first.", "Printer required",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (saveAsPdf)
            {
                var pdfQueue = new LocalPrintServer().GetPrintQueues()
                    .FirstOrDefault(q => q.Name.Contains("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase));
                if (pdfQueue is null)
                {
                    MessageBox.Show(this, "Microsoft Print to PDF is not available. Enable this Windows feature or choose it from the Print dialog.",
                        "PDF printer unavailable", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                dialog.PrintQueue = pdfQueue;
            }

            var pageSize = GetPaperSize();
            var copies = int.TryParse(CopiesBox.Text, out var requestedCopies) ? Math.Clamp(requestedCopies, 1, 99) : 1;
            var ticket = new PrintTicket
            {
                PageMediaSize = new PageMediaSize(pageSize.Width, pageSize.Height),
                PageOrientation = pageSize.Width > pageSize.Height ? PageOrientation.Landscape : PageOrientation.Portrait,
                CopyCount = copies
            };
            if (DuplexCombo.SelectedIndex > 0)
                ticket.Duplexing = DuplexCombo.SelectedIndex switch
                {
                    1 => Duplexing.OneSided,
                    2 => Duplexing.TwoSidedLongEdge,
                    3 => Duplexing.TwoSidedShortEdge,
                    _ => Duplexing.OneSided
                };
            dialog.PrintTicket = ticket;

            if ((saveAsPdf || showDriverDialog) && dialog.ShowDialog() != true) return;

            var customDriverPaper = false;
            if (!saveAsPdf && showDriverDialog)
            {
                // Carry the printer selected in the Windows dialog back into QPA.
                if (dialog.PrintQueue is { } chosenQueue)
                {
                    var matchingItem = PrinterCombo.Items.Cast<ComboBoxItem>()
                        .FirstOrDefault(item => string.Equals((item.Tag as PrintQueue)?.Name,
                            chosenQueue.Name, StringComparison.OrdinalIgnoreCase));
                    if (matchingItem is not null)
                        PrinterCombo.SelectedItem = matchingItem;
                }

                // Use the accepted driver media size for the actual job, not only the
                // pre-dialog QPA paper preset.
                var acceptedTicket = dialog.PrintTicket;
                pageSize = GetAcceptedPageSize(acceptedTicket, pageSize);
                customDriverPaper = !SyncPaperControlsFromDriver(pageSize);

                if (acceptedTicket?.CopyCount is int acceptedCopies && acceptedCopies > 0)
                    CopiesBox.Text = Math.Clamp(acceptedCopies, 1, 99).ToString();

                if (acceptedTicket?.Duplexing is Duplexing acceptedDuplex)
                {
                    DuplexCombo.SelectedIndex = acceptedDuplex switch
                    {
                        Duplexing.OneSided => 1,
                        Duplexing.TwoSidedLongEdge => 2,
                        Duplexing.TwoSidedShortEdge => 3,
                        _ => 0
                    };
                }
            }

            var document = BuildDocument(pageSize.Width, pageSize.Height);
            dialog.PrintDocument(document.DocumentPaginator, saveAsPdf ? "Qaem Print Assistant PDF" : "Qaem Print Assistant");
            StatusText.Text = saveAsPdf
                ? "PDF job sent. Follow the Microsoft Print to PDF save prompt."
                : showDriverDialog
                    ? customDriverPaper
                        ? "Print job sent. The Windows driver selected a custom paper size; the job uses that size."
                        : "Print job sent with the selected Windows printer and driver settings."
                    : "Sent directly to the selected printer.";
            if (!saveAsPdf && _userSettings.CloseAfterPrint)
                Dispatcher.BeginInvoke(new Action(Close));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"The print job could not be created.\n\n{ex.Message}",
                "Print error", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusText.Text = "Print failed. Check the selected printer and driver.";
        }
    }

    private static (double Width, double Height) GetAcceptedPageSize(
        PrintTicket? ticket, (double Width, double Height) fallback)
    {
        var mediaSize = ticket?.PageMediaSize;
        if (mediaSize is null || mediaSize.Width is not double width ||
            mediaSize.Height is not double height || width < 1 || height < 1)
            return fallback;

        if (ticket?.PageOrientation == PageOrientation.Landscape && width < height)
            return (height, width);
        if (ticket?.PageOrientation == PageOrientation.Portrait && width > height)
            return (height, width);
        return (width, height);
    }

    private bool SyncPaperControlsFromDriver((double Width, double Height) pageSize)
    {
        var width = Math.Min(pageSize.Width, pageSize.Height);
        var height = Math.Max(pageSize.Width, pageSize.Height);
        var paperIndex =
            Math.Abs(width - 794) < 8 && Math.Abs(height - 1123) < 8 ? 0 :
            Math.Abs(width - 559) < 8 && Math.Abs(height - 794) < 8 ? 1 :
            Math.Abs(width - 816) < 8 && Math.Abs(height - 1056) < 8 ? 2 : -1;

        if (paperIndex < 0)
        {
            OrientationCombo.SelectedIndex = pageSize.Width > pageSize.Height ? 2 : 1;
            return false;
        }

        PaperCombo.SelectedIndex = paperIndex;
        OrientationCombo.SelectedIndex = pageSize.Width > pageSize.Height ? 2 : 1;
        return true;
    }

    private FixedDocument BuildDocument(double pageWidth, double pageHeight)
    {
        var document = new FixedDocument();
        document.DocumentPaginator.PageSize = new Size(pageWidth, pageHeight);
        var margin = 24.0;
        var gap = 14.0;
        var columns = ImagesPerPage switch { 1 => 1, 2 => 1, 6 => 2, 9 => 3, _ => 2 };
        var rows = (int)Math.Ceiling((double)ImagesPerPage / columns);
        var contentWidth = pageWidth - margin * 2;
        var contentHeight = pageHeight - margin * 2;
        var cellWidth = ImagesPerPage == 1
            ? contentWidth
            : (contentWidth - gap * (columns - 1)) / columns;
        var cellHeight = ImagesPerPage == 1
            ? contentHeight
            : (contentHeight - gap * (rows - 1)) / rows;

        for (var pageIndex = 0; pageIndex < GetPageCount(); pageIndex++)
        {
            var page = new FixedPage { Width = pageWidth, Height = pageHeight, Background = Brushes.White };
            var start = pageIndex * ImagesPerPage;
            for (var index = 0; index < ImagesPerPage && start + index < _images.Count; index++)
            {
                var row = index / columns;
                var column = index % columns;
                var item = _images[start + index];
                var baseLeft = ImagesPerPage == 1
                    ? margin + (contentWidth - cellWidth) / 2
                    : margin + column * (cellWidth + gap);
                var baseTop = ImagesPerPage == 1
                    ? margin + (contentHeight - cellHeight) / 2
                    : margin + row * (cellHeight + gap);
                var scaledCellWidth = cellWidth * item.Scale;
                var scaledCellHeight = cellHeight * item.Scale;
                var image = new Image
                {
                    Source = GetOutputBitmap(item),
                    Stretch = GetImageStretch(),
                    Width = Math.Max(1, scaledCellWidth),
                    Height = Math.Max(1, scaledCellHeight)
                };
                FixedPage.SetLeft(image, baseLeft + (cellWidth - scaledCellWidth) / 2 + item.OffsetX);
                FixedPage.SetTop(image, baseTop + (cellHeight - scaledCellHeight) / 2 + item.OffsetY);
                page.Children.Add(image);
            }

            if (!string.IsNullOrWhiteSpace(_overlayText))
            {
                var overlay = new TextBlock
                {
                    Text = _overlayText,
                    Width = Math.Min(420, pageWidth - margin * 2),
                    TextWrapping = TextWrapping.Wrap,
                    FontFamily = new FontFamily("Segoe UI"),
                    FontSize = GetOverlayFontSize(),
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.Black,
                    Background = new SolidColorBrush(Color.FromArgb(218, 255, 255, 255)),
                    Padding = new Thickness(8)
                };
                FixedPage.SetLeft(overlay, margin + _textOffsetX);
                FixedPage.SetTop(overlay, margin + _textOffsetY);
                page.Children.Add(overlay);
            }

            var pageContent = new PageContent();
            ((IAddChild)pageContent).AddChild(page);
            document.Pages.Add(pageContent);
        }
        return document;
    }
}
