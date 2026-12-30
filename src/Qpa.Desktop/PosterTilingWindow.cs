using System.Globalization;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant;

public sealed class PosterTilingWindow : Window
{
    private readonly BitmapSource _source;
    private readonly TextBox _widthBox = new() { Text = "60", Width = 76 };
    private readonly TextBox _heightBox = new() { Width = 76 };
    private readonly TextBox _overlapBox = new() { Text = "10", Width = 64 };
    private readonly ComboBox _paperBox = new() { Width = 112 };
    private readonly ComboBox _orientationBox = new() { Width = 112 };
    private readonly TextBlock _summary = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _tileInfo = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly Image _posterPreview = new() { Stretch = Stretch.Uniform };
    private readonly Image _tilePreview = new() { Stretch = Stretch.Uniform };
    private readonly ComboBox _tileSelector = new() { Width = 150 };
    private int _columns;
    private int _rows;
    private double _posterWidth;
    private double _posterHeight;
    private double _overlap;
    private double _contentWidth;
    private double _contentHeight;
    private double _pageWidth;
    private double _pageHeight;

    public PosterTilingWindow(BitmapSource source)
    {
        _source = source;
        Title = "Poster / Tiling — Qaem Print Assistant";
        Width = 900;
        Height = 680;
        MinWidth = 760;
        MinHeight = 560;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(245, 247, 250));
        FontFamily = new FontFamily("Segoe UI");

        _heightBox.Text = (60.0 * source.PixelHeight / source.PixelWidth).ToString("0.0", CultureInfo.InvariantCulture);
        _paperBox.Items.Add("A4");
        _paperBox.Items.Add("A3");
        _paperBox.Items.Add("Letter");
        _paperBox.SelectedIndex = 0;
        _orientationBox.Items.Add("Auto");
        _orientationBox.Items.Add("Portrait");
        _orientationBox.Items.Add("Landscape");
        _orientationBox.SelectedIndex = 0;

        Content = BuildLayout();
        _widthBox.TextChanged += (_, _) => Recalculate();
        _heightBox.TextChanged += (_, _) => Recalculate();
        _overlapBox.TextChanged += (_, _) => Recalculate();
        _paperBox.SelectionChanged += (_, _) => Recalculate();
        _orientationBox.SelectionChanged += (_, _) => Recalculate();
        _tileSelector.SelectionChanged += (_, _) => ShowSelectedTile();
        Recalculate();
    }

    private UIElement BuildLayout()
    {
        var root = new Grid { Margin = new Thickness(18) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var heading = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
        heading.Children.Add(new TextBlock { Text = "Print one image as a large poster", FontSize = 21, FontWeight = FontWeights.SemiBold });
        heading.Children.Add(new TextBlock { Text = "Split the image across sheets, then join the printed tiles.", Foreground = Brushes.Gray, Margin = new Thickness(0, 4, 0, 0) });
        root.Children.Add(heading);

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(body, 1);
        root.Children.Add(body);

        var settings = new StackPanel { Background = Brushes.White, Margin = new Thickness(0, 0, 12, 0) };
        settings.Children.Add(SectionTitle("Poster size"));
        settings.Children.Add(Labeled("Width (cm)", _widthBox));
        settings.Children.Add(Labeled("Height (cm)", _heightBox));
        settings.Children.Add(SectionTitle("Paper"));
        settings.Children.Add(Labeled("Sheet size", _paperBox));
        settings.Children.Add(Labeled("Orientation", _orientationBox));
        settings.Children.Add(SectionTitle("Joining"));
        settings.Children.Add(Labeled("Overlap (mm)", _overlapBox));
        settings.Children.Add(new TextBlock
        {
            Text = "Overlap is printed on adjacent sheets to make trimming and alignment easier. Keep it large enough for your tape or adhesive.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brushes.Gray,
            FontSize = 11,
            Margin = new Thickness(12, 4, 12, 12)
        });
        settings.Children.Add(new Border { Height = 1, Background = new SolidColorBrush(Color.FromRgb(230, 234, 239)), Margin = new Thickness(12, 4, 12, 10) });
        _summary.Margin = new Thickness(12, 4, 12, 8);
        _summary.TextWrapping = TextWrapping.Wrap;
        settings.Children.Add(_summary);
        settings.Children.Add(new TextBlock { Text = "Sheet preview", FontWeight = FontWeights.SemiBold, Margin = new Thickness(12, 12, 12, 5) });
        _tileSelector.Margin = new Thickness(12, 0, 12, 8);
        settings.Children.Add(_tileSelector);
        _tileInfo.Margin = new Thickness(12, 0, 12, 12);
        _tileInfo.TextWrapping = TextWrapping.Wrap;
        settings.Children.Add(_tileInfo);
        body.Children.Add(settings);

        var previews = new Grid { Margin = new Thickness(0, 0, 0, 0) };
        previews.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        previews.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var wholeCard = PreviewCard("Complete poster", _posterPreview);
        previews.Children.Add(wholeCard);
        var tileCard = PreviewCard("Selected printed sheet", _tilePreview);
        Grid.SetRow(tileCard, 1);
        previews.Children.Add(tileCard);
        Grid.SetColumn(previews, 1);
        body.Children.Add(previews);

        var footer = new DockPanel { Margin = new Thickness(0, 14, 0, 0), LastChildFill = true };
        var close = new Button { Content = "Close", Tag = "\\uE711", Padding = new Thickness(18, 8, 18, 8), MinWidth = 90, Margin = new Thickness(0, 0, 8, 0) };
        close.Click += (_, _) => Close();
        DockPanel.SetDock(close, Dock.Right);
        footer.Children.Add(close);
        var print = new Button { Content = "Print poster…", Tag = "\\uE749", Padding = new Thickness(22, 8, 22, 8), MinWidth = 130, Background = new SolidColorBrush(Color.FromRgb(0, 103, 184)), Foreground = Brushes.White, BorderThickness = new Thickness(0), FontWeight = FontWeights.SemiBold };
        print.Click += (_, _) => PrintPoster();
        DockPanel.SetDock(print, Dock.Right);
        footer.Children.Add(print);
        Grid.SetRow(footer, 2);
        root.Children.Add(footer);
        return root;
    }

    private static UIElement SectionTitle(string text) => new TextBlock
    {
        Text = text,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(12, 14, 12, 5)
    };

    private static UIElement Labeled(string label, Control control)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12, 4, 12, 4), VerticalAlignment = VerticalAlignment.Center };
        panel.Children.Add(new TextBlock { Text = label, Width = 104, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 });
        control.Padding = new Thickness(5, 4, 5, 4);
        panel.Children.Add(control);
        return panel;
    }

    private static UIElement PreviewCard(string title, Image image)
    {
        var panel = new Grid { Margin = new Thickness(0, 0, 0, 8), Background = Brushes.White };
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        panel.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Margin = new Thickness(10, 8, 10, 4) });
        var frame = new Border { Margin = new Thickness(10), Background = new SolidColorBrush(Color.FromRgb(239, 242, 245)), Padding = new Thickness(10), Child = image };
        Grid.SetRow(frame, 1);
        panel.Children.Add(frame);
        return panel;
    }

    private void Recalculate()
    {
        if (!double.TryParse(_widthBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var widthCm) ||
            !double.TryParse(_heightBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var heightCm) ||
            !double.TryParse(_overlapBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var overlapMm) ||
            widthCm <= 0 || heightCm <= 0 || overlapMm < 0 || overlapMm > 100)
        {
            _summary.Text = "Enter valid positive poster dimensions and an overlap between 0 and 100 mm.";
            return;
        }

        _posterWidth = widthCm * 96.0 / 2.54;
        _posterHeight = heightCm * 96.0 / 2.54;
        _overlap = overlapMm * 96.0 / 25.4;
        var paper = _paperBox.SelectedIndex switch
        {
            1 => (W: 1123.0, H: 1587.0),
            2 => (W: 816.0, H: 1056.0),
            _ => (W: 794.0, H: 1123.0)
        };
        var landscape = _orientationBox.SelectedIndex == 2 ||
            (_orientationBox.SelectedIndex == 0 && _posterWidth > _posterHeight);
        _pageWidth = landscape ? paper.H : paper.W;
        _pageHeight = landscape ? paper.W : paper.H;

        const double pageMargin = 48.0;
        _contentWidth = _pageWidth - pageMargin * 2;
        _contentHeight = _pageHeight - pageMargin * 2;
        var stepX = Math.Max(1, _contentWidth - _overlap);
        var stepY = Math.Max(1, _contentHeight - _overlap);
        _columns = Math.Max(1, (int)Math.Ceiling(Math.Max(0, _posterWidth - _overlap) / stepX));
        _rows = Math.Max(1, (int)Math.Ceiling(Math.Max(0, _posterHeight - _overlap) / stepY));
        var count = _columns * _rows;
        if (count > 400)
        {
            _summary.Text = "This poster would require more than 400 sheets. Reduce the poster size or choose larger paper.";
            return;
        }

        _summary.Text = $"{_columns} columns × {_rows} rows\n{count} sheets total\nPrintable area per sheet: {(_contentWidth * 2.54 / 96):0.0} × {(_contentHeight * 2.54 / 96):0.0} cm";
        var old = _tileSelector.SelectedIndex;
        _tileSelector.Items.Clear();
        for (var i = 0; i < count; i++)
            _tileSelector.Items.Add($"Sheet {i + 1} — row {i / _columns + 1}, col {i % _columns + 1}");
        _tileSelector.SelectedIndex = Math.Clamp(old, 0, count - 1);
        DrawPosterOverview();
        ShowSelectedTile();
    }

    private void DrawPosterOverview()
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            const double maxW = 340, maxH = 260;
            var scale = Math.Min(maxW / _posterWidth, maxH / _posterHeight);
            var w = _posterWidth * scale;
            var h = _posterHeight * scale;
            var x = (maxW - w) / 2;
            var y = (maxH - h) / 2;
            dc.DrawRectangle(Brushes.White, new Pen(Brushes.LightGray, 1), new Rect(x, y, w, h));
            dc.DrawImage(_source, new Rect(x, y, w, h));
            var stepX = _contentWidth - _overlap;
            var stepY = _contentHeight - _overlap;
            for (var col = 1; col < _columns; col++)
            {
                var px = x + col * stepX * scale;
                dc.DrawLine(new Pen(Brushes.DodgerBlue, 1), new Point(px, y), new Point(px, y + h));
            }
            for (var row = 1; row < _rows; row++)
            {
                var py = y + row * stepY * scale;
                dc.DrawLine(new Pen(Brushes.DodgerBlue, 1), new Point(x, py), new Point(x + w, py));
            }
        }
        var bitmap = new RenderTargetBitmap(340, 260, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        _posterPreview.Source = bitmap;
    }

    private void ShowSelectedTile()
    {
        if (_tileSelector.SelectedIndex < 0 || _columns == 0 || _rows == 0) return;
        var index = _tileSelector.SelectedIndex;
        var row = index / _columns;
        var col = index % _columns;
        var stepX = _contentWidth - _overlap;
        var stepY = _contentHeight - _overlap;
        var x = col * stepX;
        var y = row * stepY;
        var w = Math.Min(_contentWidth, _posterWidth - x);
        var h = Math.Min(_contentHeight, _posterHeight - y);
        var rect = SourceRect(x, y, w, h);
        var crop = new CroppedBitmap(_source, rect);
        crop.Freeze();
        _tilePreview.Source = crop;
        _tileInfo.Text = $"Tile {col + 1}, {row + 1}\nPrinted area: {w * 2.54 / 96:0.0} × {h * 2.54 / 96:0.0} cm";
    }

    private Int32Rect SourceRect(double x, double y, double w, double h)
    {
        var left = Math.Clamp((int)Math.Floor(x / _posterWidth * _source.PixelWidth), 0, _source.PixelWidth - 1);
        var top = Math.Clamp((int)Math.Floor(y / _posterHeight * _source.PixelHeight), 0, _source.PixelHeight - 1);
        var right = Math.Clamp((int)Math.Ceiling((x + w) / _posterWidth * _source.PixelWidth), left + 1, _source.PixelWidth);
        var bottom = Math.Clamp((int)Math.Ceiling((y + h) / _posterHeight * _source.PixelHeight), top + 1, _source.PixelHeight);
        return new Int32Rect(left, top, right - left, bottom - top);
    }

    private void PrintPoster()
    {
        if (_columns == 0 || _rows == 0) return;
        try
        {
            var dialog = new PrintDialog();
            dialog.PrintTicket = new PrintTicket
            {
                PageMediaSize = new PageMediaSize(_pageWidth, _pageHeight),
                PageOrientation = _pageWidth > _pageHeight ? PageOrientation.Landscape : PageOrientation.Portrait,
                CopyCount = 1,
                Collation = Collation.Collated
            };
            if (dialog.ShowDialog() != true) return;
            var document = BuildPosterDocument();
            dialog.PrintDocument(document.DocumentPaginator, "Qaem Print Assistant — Poster");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Poster print failed.\n\n{ex.Message}", "QPA", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private FixedDocument BuildPosterDocument()
    {
        var document = new FixedDocument();
        document.DocumentPaginator.PageSize = new Size(_pageWidth, _pageHeight);
        const double margin = 48.0;
        var stepX = _contentWidth - _overlap;
        var stepY = _contentHeight - _overlap;

        for (var row = 0; row < _rows; row++)
        for (var col = 0; col < _columns; col++)
        {
            var x = col * stepX;
            var y = row * stepY;
            var w = Math.Min(_contentWidth, _posterWidth - x);
            var h = Math.Min(_contentHeight, _posterHeight - y);
            var crop = new CroppedBitmap(_source, SourceRect(x, y, w, h));
            crop.Freeze();

            var page = new FixedPage { Width = _pageWidth, Height = _pageHeight, Background = Brushes.White };
            var image = new Image { Source = crop, Width = w, Height = h, Stretch = Stretch.Fill };
            FixedPage.SetLeft(image, margin);
            FixedPage.SetTop(image, margin);
            page.Children.Add(image);

            var label = new TextBlock
            {
                Text = $"QPA POSTER  •  SHEET {row * _columns + col + 1}/{_rows * _columns}  •  ROW {row + 1}, COLUMN {col + 1}",
                FontSize = 8,
                Foreground = Brushes.Black
            };
            FixedPage.SetLeft(label, margin);
            FixedPage.SetTop(label, _pageHeight - 30);
            page.Children.Add(label);

            AddRegistrationMarks(page, margin, _pageWidth - margin, _pageHeight - margin);
            var pageContent = new PageContent();
            ((System.Windows.Markup.IAddChild)pageContent).AddChild(page);
            document.Pages.Add(pageContent);
        }
        return document;
    }

    private static void AddRegistrationMarks(FixedPage page, double left, double right, double bottom)
    {
        const double length = 9;
        var pen = new Pen(Brushes.Black, 0.6);
        foreach (var x in new[] { left, right })
        foreach (var y in new[] { 48.0, bottom })
        {
            page.Children.Add(new System.Windows.Shapes.Line { X1 = x - length, X2 = x + length, Y1 = y, Y2 = y, Stroke = Brushes.Black, StrokeThickness = 0.6 });
            page.Children.Add(new System.Windows.Shapes.Line { X1 = x, X2 = x, Y1 = y - length, Y2 = y + length, Stroke = Brushes.Black, StrokeThickness = 0.6 });
        }
    }
}
