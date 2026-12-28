using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant.Models;

public sealed class PrintImageItem : INotifyPropertyChanged
{
    private BitmapSource _current;
    private BitmapSource _thumbnail;
    private BitmapSource? _grayscaleCurrent;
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

    public BitmapSource GetGrayscale()
    {
        if (_grayscaleCurrent is null)
        {
            var converted = new FormatConvertedBitmap(Current, System.Windows.Media.PixelFormats.Gray8, null, 0);
            converted.Freeze();
            _grayscaleCurrent = converted;
        }

        return _grayscaleCurrent;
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
