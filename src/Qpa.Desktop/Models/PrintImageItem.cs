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
    private int _orderNumber;
    private sealed record EditState(BitmapSource Image, double Scale, double Brightness, double Contrast, double OffsetX, double OffsetY);
    private readonly Stack<EditState> _undo = new();
    private readonly Stack<EditState> _redo = new();

    private EditState Capture() => new(Current, _scale, _brightness, _contrast, _offsetX, _offsetY);

    private void Restore(EditState state)
    {
        Current = state.Image;
        _scale = state.Scale;
        _brightness = state.Brightness;
        _contrast = state.Contrast;
        _offsetX = state.OffsetX;
        _offsetY = state.OffsetY;
        Thumbnail = MakeThumbnail(Current);
        OnPropertyChanged(nameof(Scale));
        OnPropertyChanged(nameof(Brightness));
        OnPropertyChanged(nameof(Contrast));
        OnPropertyChanged(nameof(OffsetX));
        OnPropertyChanged(nameof(OffsetY));
    }

    private void SaveUndo()
    {
        _undo.Push(Capture());
        _redo.Clear();
    }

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
    public int OrderNumber => _orderNumber;

    public void SetOrderNumber(int value)
    {
        if (_orderNumber == value) return;
        _orderNumber = value;
        OnPropertyChanged(nameof(OrderNumber));
    }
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
        value = Math.Clamp(value, 0.10, 4.0);
        if (Math.Abs(_scale - value) < 0.0001) return;
        SaveUndo();
        _scale = value;
        OnPropertyChanged(nameof(Scale));
    }

    public void BeginToneChange() => SaveUndo();

    public void SetToneDuringTransform(double brightness, double contrast)
    {
        _brightness = Math.Clamp(brightness, -100, 100);
        _contrast = Math.Clamp(contrast, 0.5, 2.0);
        _toneAdjusted = null;
        _grayscaleCurrent = null;
        OnPropertyChanged(nameof(Brightness));
        OnPropertyChanged(nameof(Contrast));
    }

    public void SetTone(double brightness, double contrast)
    {
        brightness = Math.Clamp(brightness, -100, 100);
        contrast = Math.Clamp(contrast, 0.5, 2.0);
        if (Math.Abs(_brightness - brightness) < 0.0001 && Math.Abs(_contrast - contrast) < 0.0001) return;
        SaveUndo();
        _brightness = brightness;
        _contrast = contrast;
        _toneAdjusted = null;
        _grayscaleCurrent = null;
        OnPropertyChanged(nameof(Brightness));
        OnPropertyChanged(nameof(Contrast));
    }

    public double OffsetX => _offsetX;
    public double OffsetY => _offsetY;

    public void BeginPlacementChange() => SaveUndo();

    public void BeginTransformChange() => SaveUndo();

    public void SetScaleDuringTransform(double value)
    {
        _scale = Math.Clamp(value, 0.10, 4.0);
        OnPropertyChanged(nameof(Scale));
    }

    public void SetPlacementOffset(double x, double y)
    {
        _offsetX = x;
        _offsetY = y;
        OnPropertyChanged(nameof(OffsetX));
        OnPropertyChanged(nameof(OffsetY));
    }

    public void Apply(BitmapSource image)
    {
        SaveUndo();
        Current = image;
        Thumbnail = MakeThumbnail(image);
    }

    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        _redo.Push(Capture());
        Restore(_undo.Pop());
        return true;
    }

    public bool Redo()
    {
        if (_redo.Count == 0) return false;
        _undo.Push(Capture());
        Restore(_redo.Pop());
        return true;
    }

    public void ResetAll()
    {
        SaveUndo();
        Restore(new EditState(Original, 1.0, 0, 1.0, 0, 0));
    }

    private static BitmapSource MakeThumbnail(BitmapSource source)
    {
        var scale = Math.Min(1.0, 180.0 / Math.Max(source.PixelWidth, source.PixelHeight));
        var transformed = new TransformedBitmap(source, new System.Windows.Media.ScaleTransform(scale, scale));
        transformed.Freeze();
        return transformed;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
