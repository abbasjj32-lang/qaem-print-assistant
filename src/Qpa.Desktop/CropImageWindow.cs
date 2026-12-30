using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Qaem.PrintAssistant;

public sealed class CropImageWindow : Window
{
    private readonly BitmapSource _source;
    private readonly Canvas _surface = new() { Width = 720, Height = 500, Background = new SolidColorBrush(Color.FromRgb(238, 242, 246)) };
    private readonly Image _image = new() { Stretch = Stretch.Fill };
    private readonly Rectangle _selection = new() { Stroke = Brushes.DodgerBlue, StrokeThickness = 2, Fill = new SolidColorBrush(Color.FromArgb(45, 0, 120, 215)), Visibility = Visibility.Collapsed };
    private Point _start;
    private Point _end;
    private bool _dragging;
    private Rect _imageBounds;
    public BitmapSource? CroppedImage { get; private set; }

    public CropImageWindow(BitmapSource source)
    {
        _source = source;
        Title = "Crop image — Qaem Print Assistant";
        Width = 820;
        Height = 650;
        MinWidth = 680;
        MinHeight = 540;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Brushes.White;

        var root = new Grid { Margin = new Thickness(16) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.Children.Add(new TextBlock
        {
            Text = "Drag across the image to select the area to keep. The original file remains unchanged.",
            FontSize = 14,
            Margin = new Thickness(0, 0, 0, 12),
            TextWrapping = TextWrapping.Wrap
        });
        var frame = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(215, 222, 230)), BorderThickness = new Thickness(1), Child = _surface, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetRow(frame, 1);
        root.Children.Add(frame);

        var footer = new DockPanel { Margin = new Thickness(0, 14, 0, 0) };
        var cancel = new Button { Content = "Cancel", Tag = "\\uE711", MinWidth = 90, Padding = new Thickness(14, 7, 14, 7) };
        cancel.Click += (_, _) => { DialogResult = false; Close(); };
        DockPanel.SetDock(cancel, Dock.Right);
        footer.Children.Add(cancel);
        var apply = new Button { Content = "Apply crop", Tag = "\\uE7A8", MinWidth = 110, Padding = new Thickness(16, 7, 16, 7), Margin = new Thickness(0, 0, 8, 0), Background = new SolidColorBrush(Color.FromRgb(0, 103, 184)), Foreground = Brushes.White, BorderThickness = new Thickness(0) };
        apply.Click += ApplyCrop;
        DockPanel.SetDock(apply, Dock.Right);
        footer.Children.Add(apply);
        Grid.SetRow(footer, 2);
        root.Children.Add(footer);
        Content = root;

        var scale = Math.Min(720.0 / source.PixelWidth, 500.0 / source.PixelHeight);
        var width = source.PixelWidth * scale;
        var height = source.PixelHeight * scale;
        var left = (720 - width) / 2;
        var top = (500 - height) / 2;
        _image.Source = source;
        _image.Width = width;
        _image.Height = height;
        Canvas.SetLeft(_image, left);
        Canvas.SetTop(_image, top);
        _imageBounds = new Rect(left, top, width, height);
        _surface.Children.Add(_image);
        _surface.Children.Add(_selection);
        _surface.MouseLeftButtonDown += StartSelection;
        _surface.MouseMove += UpdateSelection;
        _surface.MouseLeftButtonUp += EndSelection;
    }

    private void StartSelection(object sender, MouseButtonEventArgs e)
    {
        var point = ClampToImage(e.GetPosition(_surface));
        _start = point;
        _end = point;
        _dragging = true;
        _surface.CaptureMouse();
        UpdateRectangle();
    }

    private void UpdateSelection(object sender, MouseEventArgs e)
    {
        if (!_dragging) return;
        _end = ClampToImage(e.GetPosition(_surface));
        UpdateRectangle();
    }

    private void EndSelection(object sender, MouseButtonEventArgs e)
    {
        if (!_dragging) return;
        _end = ClampToImage(e.GetPosition(_surface));
        _dragging = false;
        _surface.ReleaseMouseCapture();
        UpdateRectangle();
    }

    private Point ClampToImage(Point point) => new(
        Math.Clamp(point.X, _imageBounds.Left, _imageBounds.Right),
        Math.Clamp(point.Y, _imageBounds.Top, _imageBounds.Bottom));

    private void UpdateRectangle()
    {
        var left = Math.Min(_start.X, _end.X);
        var top = Math.Min(_start.Y, _end.Y);
        var width = Math.Abs(_end.X - _start.X);
        var height = Math.Abs(_end.Y - _start.Y);
        Canvas.SetLeft(_selection, left);
        Canvas.SetTop(_selection, top);
        _selection.Width = width;
        _selection.Height = height;
        _selection.Visibility = width > 1 && height > 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ApplyCrop(object sender, RoutedEventArgs e)
    {
        var left = Math.Min(_start.X, _end.X);
        var top = Math.Min(_start.Y, _end.Y);
        var width = Math.Abs(_end.X - _start.X);
        var height = Math.Abs(_end.Y - _start.Y);
        if (width < 8 || height < 8)
        {
            MessageBox.Show(this, "Select a larger rectangular area first.", "Crop image", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var x = Math.Clamp((int)Math.Floor((left - _imageBounds.Left) / _imageBounds.Width * _source.PixelWidth), 0, _source.PixelWidth - 1);
        var y = Math.Clamp((int)Math.Floor((top - _imageBounds.Top) / _imageBounds.Height * _source.PixelHeight), 0, _source.PixelHeight - 1);
        var right = Math.Clamp((int)Math.Ceiling((left + width - _imageBounds.Left) / _imageBounds.Width * _source.PixelWidth), x + 1, _source.PixelWidth);
        var bottom = Math.Clamp((int)Math.Ceiling((top + height - _imageBounds.Top) / _imageBounds.Height * _source.PixelHeight), y + 1, _source.PixelHeight);
        var crop = new CroppedBitmap(_source, new Int32Rect(x, y, right - x, bottom - y));
        crop.Freeze();
        CroppedImage = crop;
        DialogResult = true;
        Close();
    }
}
