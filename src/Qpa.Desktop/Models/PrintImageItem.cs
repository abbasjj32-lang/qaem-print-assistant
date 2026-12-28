using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant.Models;

public sealed class PrintImageItem : INotifyPropertyChanged
{
    private BitmapSource _current;
    private BitmapSource _thumbnail;
    private BitmapSource? _grayscaleCurrent;
    private BitmapSource? _toneAdjusted;
    private double _scale = 1.0;
    private double _brightness;
    private double _contrast = 1.0;
    private double _offsetX;
    private double _offsetY;
    private readonly Stack<BitmapSource> _undo = new();

    public PrintImageItem(string path, BitmapSource source)
    {
        Path = path;
        Name = System.IO.Path.GetFileName(path);
        Original = source;
        _current = source;
        _thumbnail = MakeThumbnail(source);
    }

    public string Path { get; }
    public string Name { get; }
    public BitmapSource Original { get; }

    public BitmapSource Current
    {
        get => _current;
        private set
        {
            _current = value;
            _grayscaleCurrent = null;
            _toneAdjusted = null;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Dimensions));
        }
    }

    public BitmapSource Thumbnail
    {
        get => _thumbnail;
        private set { _thumbnail = value; OnPropertyChanged(); }
    }

    public string Dimensions => $"{Current.PixelWidth} × {Current.PixelHeight}";

    public BitmapSource GetGrayscale() => GetAdjustedImage(grayscale: true);

    public BitmapSource GetAdjustedImage(bool grayscale = false)
    {
        if (_toneAdjusted is null)
        {
            if (Math.Abs(_brightness) < 0.001 && Math.Abs(_contrast - 1.0) < 0.001)
                _toneAdjusted = Current;
            else
            {
                var converted = new FormatConvertedBitmap(Current, System.Windows.Media.PixelFormats.Bgra32, null, 0);
                var stride = converted.PixelWidth * 4;
                var pixels = new byte[stride * converted.PixelHeight];
                converted.CopyPixels(pixels, stride, 0);
                var offset = _brightness * 1.5;
                for (var i = 0; i < pixels.Length; i += 4)
                {
                    for (var channel = 0; channel < 3; channel++)
                    {
                        var adjusted = ((pixels[i + channel] - 128.0) * _contrast) + 128.0 + offset;
                        pixels[i + channel] = (byte)Math.Clamp((int)Math.Round(adjusted), 0, 255);
                    }
                }
                var adjustedBitmap = BitmapSource.Create(converted.PixelWidth, converted.PixelHeight,
                    converted.DpiX, converted.DpiY, System.Windows.Media.PixelFormats.Bgra32, null, pixels, stride);
                adjustedBitmap.Freeze();
                _toneAdjusted = adjustedBitmap;
            }
        }

        if (!grayscale) return _toneAdjusted;
        if (_grayscaleCurrent is null)
        {
            var converted = new FormatConvertedBitmap(_toneAdjusted, System.Windows.Media.PixelFormats.Gray8, null, 0);
            converted.Freeze();
            _grayscaleCurrent = converted;
        }
        return _grayscaleCurrent;
    }

    public double Scale => _scale;
    public double Brightness => _brightness;
    public double Contrast => _contrast;

    public void SetScale(double value)
    {
        _scale = Math.Clamp(value, 0.25, 2.0);
        OnPropertyChanged(nameof(Scale));
    }

    public void SetTone(double brightness, double contrast)
    {
        _brightness = Math.Clamp(brightness, -100, 100);
        _contrast = Math.Clamp(contrast, 0.5, 2.0);
        _toneAdjusted = null;
        _grayscaleCurrent = null;
        OnPropertyChanged(nameof(Brightness));
        OnPropertyChanged(nameof(Contrast));
    }

    public double OffsetX => _offsetX;
    public double OffsetY => _offsetY;

    public void SetPlacementOffset(double x, double y)
    {
        _offsetX = x;
        _offsetY = y;
        OnPropertyChanged(nameof(OffsetX));
        OnPropertyChanged(nameof(OffsetY));
    }

    public void Apply(BitmapSource image)
    {
        _undo.Push(Current);
        Current = image;
        Thumbnail = MakeThumbnail(image);
    }

    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        Current = _undo.Pop();
        Thumbnail = MakeThumbnail(Current);
        return true;
    }

    private static BitmapSource MakeThumbnail(BitmapSource source)
    {
        var scale = Math.Min(1.0, 112.0 / Math.Max(source.PixelWidth, source.PixelHeight));
        var transformed = new TransformedBitmap(source, new System.Windows.Media.ScaleTransform(scale, scale));
        transformed.Freeze();
        return transformed;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
