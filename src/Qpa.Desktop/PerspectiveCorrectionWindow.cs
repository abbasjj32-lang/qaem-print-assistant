using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Qaem.PrintAssistant;

/// <summary>Four-point, on-image perspective adjustment for a photographed page.</summary>
public sealed class PerspectiveCorrectionWindow : Window
{
    private readonly BitmapSource _source;
    private readonly Canvas _surface = new() { Width = 760, Height = 510, Background = new SolidColorBrush(Color.FromRgb(238, 242, 246)) };
    private readonly Image _image = new() { Stretch = Stretch.Fill };
    private readonly Polyline _outline = new()
    {
        Stroke = new SolidColorBrush(Color.FromRgb(0, 120, 215)),
        StrokeThickness = 3,
        Fill = new SolidColorBrush(Color.FromArgb(32, 0, 120, 215)),
        IsHitTestVisible = false
    };
    private readonly Thumb[] _handles = new Thumb[4];
    private readonly Point[] _canvasCorners = new Point[4];
    private readonly Rect _imageBounds;
    private readonly string[] _labels = ["A  TL", "B  TR", "C  BR", "D  BL"];

    public BitmapSource? CorrectedImage { get; private set; }

    public PerspectiveCorrectionWindow(BitmapSource source, IReadOnlyList<Point> initialCorners, bool detectedAutomatically = true)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        if (initialCorners is null || initialCorners.Count != 4)
            throw new ArgumentException("Four starting points are required.", nameof(initialCorners));

        Title = "Adjust document corners — Qaem Print Assistant";
        Width = 900;
        Height = 680;
        MinWidth = 780;
        MinHeight = 600;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brushes.White;

        var scale = Math.Min(700.0 / source.PixelWidth, 455.0 / source.PixelHeight);
        var imageWidth = source.PixelWidth * scale;
        var imageHeight = source.PixelHeight * scale;
        var imageLeft = (760 - imageWidth) / 2;
        var imageTop = (510 - imageHeight) / 2;
        _imageBounds = new Rect(imageLeft, imageTop, imageWidth, imageHeight);

        _image.Source = source;
        _image.Width = imageWidth;
        _image.Height = imageHeight;
        Canvas.SetLeft(_image, imageLeft);
        Canvas.SetTop(_image, imageTop);
        _surface.Children.Add(_image);

        for (var i = 0; i < 4; i++)
        {
            _canvasCorners[i] = ToCanvasPoint(initialCorners[i]);
            var index = i;
            var handle = new Thumb
            {
                Width = 28,
                Height = 28,
                Cursor = Cursors.SizeAll,
                Background = new SolidColorBrush(Color.FromRgb(0, 103, 184)),
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(2),
                ToolTip = $"Drag corner {labelsFor(i)} to the document edge",
                Template = CreateHandleTemplate(labelsFor(i))
            };
            handle.DragDelta += (_, args) => MoveHandle(index, args.HorizontalChange, args.VerticalChange);
            _handles[i] = handle;
            _surface.Children.Add(handle);
        }

        _surface.Children.Add(_outline);
        foreach (var handle in _handles) _surface.Children.Remove(handle);
        foreach (var handle in _handles) _surface.Children.Add(handle);
        UpdateOverlay();

        var root = new Grid { Margin = new Thickness(16) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var heading = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        heading.Children.Add(new TextBlock
        {
            Text = "Place the four points on the four edges of the paper",
            FontSize = 15,
            FontWeight = FontWeights.SemiBold
        });
        heading.Children.Add(new TextBlock
        {
            Text = detectedAutomatically
                ? "The page boundary was detected automatically. Fine-tune each corner before applying the perspective correction."
                : "Automatic edge detection was uncertain. Move these points manually to the four corners of the page.",
            FontSize = 11,
            Foreground = new SolidColorBrush(Color.FromRgb(98, 114, 128)),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 3, 0, 0)
        });
        root.Children.Add(heading);

        var frame = new Border
        {
            BorderBrush = new SolidColorBrush(Color.FromRgb(215, 222, 230)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Child = _surface,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetRow(frame, 1);
        root.Children.Add(frame);

        var footer = new DockPanel { Margin = new Thickness(0, 12, 0, 0) };
        var cancel = new Button { Content = "Cancel", Tag = "\\uE711", MinWidth = 90, Padding = new Thickness(14, 7, 14, 7), Margin = new Thickness(0, 0, 8, 0) };
        cancel.Click += (_, _) => { DialogResult = false; Close(); };
        DockPanel.SetDock(cancel, Dock.Right);
        footer.Children.Add(cancel);
        var apply = new Button
        {
            Content = "Correct perspective",
            Tag = "\\uE8A9",
            MinWidth = 160,
            Padding = new Thickness(16, 7, 16, 7),
            Background = new SolidColorBrush(Color.FromRgb(0, 103, 184)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            FontWeight = FontWeights.SemiBold
        };
        apply.Click += Apply_Click;
        DockPanel.SetDock(apply, Dock.Right);
        footer.Children.Add(apply);
        Grid.SetRow(footer, 2);
        root.Children.Add(footer);
        Content = root;
    }

    private static string labelsFor(int index) => index switch { 0 => "A · top-left", 1 => "B · top-right", 2 => "C · bottom-right", _ => "D · bottom-left" };

    private static ControlTemplate CreateHandleTemplate(string label)
    {
        var template = new ControlTemplate(typeof(Thumb));
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(14));
        border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Thumb.BackgroundProperty));
        border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Thumb.BorderBrushProperty));
        border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Thumb.BorderThicknessProperty));
        var text = new FrameworkElementFactory(typeof(TextBlock));
        text.SetValue(TextBlock.TextProperty, label[..1]);
        text.SetValue(TextBlock.ForegroundProperty, Brushes.White);
        text.SetValue(TextBlock.FontSizeProperty, 12.0);
        text.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        text.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        text.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
        border.AppendChild(text);
        template.VisualTree = border;
        return template;
    }

    private Point ToCanvasPoint(Point pixel) => new(
        _imageBounds.Left + Math.Clamp(pixel.X / _source.PixelWidth, 0, 1) * _imageBounds.Width,
        _imageBounds.Top + Math.Clamp(pixel.Y / _source.PixelHeight, 0, 1) * _imageBounds.Height);

    private void MoveHandle(int index, double dx, double dy)
    {
        var next = new Point(
            Math.Clamp(_canvasCorners[index].X + dx, _imageBounds.Left, _imageBounds.Right),
            Math.Clamp(_canvasCorners[index].Y + dy, _imageBounds.Top, _imageBounds.Bottom));
        _canvasCorners[index] = next;
        UpdateOverlay();
    }

    private void UpdateOverlay()
    {
        _outline.Points = new PointCollection(_canvasCorners);
        for (var i = 0; i < 4; i++)
        {
            Canvas.SetLeft(_handles[i], _canvasCorners[i].X - _handles[i].Width / 2);
            Canvas.SetTop(_handles[i], _canvasCorners[i].Y - _handles[i].Height / 2);
        }
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var corners = _canvasCorners.Select(p => new Point(
                Math.Clamp((p.X - _imageBounds.Left) / _imageBounds.Width * _source.PixelWidth, 0, _source.PixelWidth - 1),
                Math.Clamp((p.Y - _imageBounds.Top) / _imageBounds.Height * _source.PixelHeight, 0, _source.PixelHeight - 1))).ToArray();
            CorrectedImage = DocumentCorrection.Rectify(_source, corners);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Perspective correction", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
