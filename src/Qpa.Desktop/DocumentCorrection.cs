using OpenCvSharp;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant;

/// <summary>
/// Local, deterministic document boundary detection and perspective correction.
/// The source is never modified. The caller receives a new bitmap or a clear error.
/// </summary>
internal static class DocumentCorrection
{
    public static BitmapSource DetectAndRectify(BitmapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.PixelWidth < 160 || source.PixelHeight < 160)
            throw new InvalidOperationException("The image is too small for reliable page detection.");

        var width = source.PixelWidth;
        var height = source.PixelHeight;
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var sourceStride = width * 4;
        var bgraPixels = new byte[sourceStride * height];
        converted.CopyPixels(bgraPixels, sourceStride, 0);

        using var sourceBgra = new Mat(height, width, MatType.CV_8UC4);
        Marshal.Copy(bgraPixels, 0, sourceBgra.Data, bgraPixels.Length);
        using var sourceBgr = new Mat();
        Cv2.CvtColor(sourceBgra, sourceBgr, ColorConversionCodes.BGRA2BGR);

        // Detection is done on a bounded preview for speed; the detected points
        // are scaled back and the final transform runs against the full-resolution image.
        var detectScale = Math.Min(1.0, 1500.0 / Math.Max(width, height));
        var detectWidth = Math.Max(1, (int)Math.Round(width * detectScale));
        var detectHeight = Math.Max(1, (int)Math.Round(height * detectScale));
        using var detection = new Mat();
        Cv2.Resize(sourceBgr, detection, new OpenCvSharp.Size(detectWidth, detectHeight),
            0, 0, InterpolationFlags.Area);

        using var gray = new Mat();
        using var blurred = new Mat();
        using var edges = new Mat();
        using var closed = new Mat();
        Cv2.CvtColor(detection, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(5, 5), 0);
        Cv2.Canny(blurred, edges, 45, 135);
        using (var kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5)))
            Cv2.MorphologyEx(edges, closed, MorphTypes.Close, kernel);

        Cv2.FindContours(closed, out OpenCvSharp.Point[][] contours, out _,
            RetrievalModes.List, ContourApproximationModes.ApproxSimple);

        OpenCvSharp.Point[]? best = null;
        var minArea = detectWidth * (double)detectHeight * 0.12;
        var bestArea = 0.0;
        foreach (var contour in contours)
        {
            var perimeter = Cv2.ArcLength(contour, true);
            if (perimeter < (detectWidth + detectHeight) * 0.35) continue;
            var approximation = Cv2.ApproxPolyDP(contour, 0.018 * perimeter, true);
            if (approximation.Length != 4 || !Cv2.IsContourConvex(approximation)) continue;
            var area = Math.Abs(Cv2.ContourArea(approximation));
            if (area < minArea || area <= bestArea) continue;
            best = approximation;
            bestArea = area;
        }

        if (best is null)
            throw new InvalidOperationException("A clear four-sided document boundary was not found. Use manual Crop or improve the contrast between the page and its background.");

        var ordered = OrderCorners(best);
        var inverseScaleX = width / (double)detectWidth;
        var inverseScaleY = height / (double)detectHeight;
        var full = ordered.Select(p => new OpenCvSharp.Point2f(
            (float)(p.X * inverseScaleX), (float)(p.Y * inverseScaleY))).ToArray();

        var outputWidth = (int)Math.Round(Math.Max(Distance(full[0], full[1]), Distance(full[3], full[2])));
        var outputHeight = (int)Math.Round(Math.Max(Distance(full[0], full[3]), Distance(full[1], full[2])));
        outputWidth = Math.Clamp(outputWidth, 160, width * 2);
        outputHeight = Math.Clamp(outputHeight, 160, height * 2);

        var destination = new[]
        {
            new OpenCvSharp.Point2f(0, 0),
            new OpenCvSharp.Point2f(outputWidth - 1, 0),
            new OpenCvSharp.Point2f(outputWidth - 1, outputHeight - 1),
            new OpenCvSharp.Point2f(0, outputHeight - 1)
        };

        using var transform = Cv2.GetPerspectiveTransform(full, destination);
        using var corrected = new Mat();
        Cv2.WarpPerspective(sourceBgr, corrected, transform,
            new OpenCvSharp.Size(outputWidth, outputHeight),
            InterpolationFlags.Cubic, BorderTypes.Constant, Scalar.White);
        using var resultBgra = new Mat();
        Cv2.CvtColor(corrected, resultBgra, ColorConversionCodes.BGR2BGRA);

        var output = new byte[outputWidth * outputHeight * 4];
        Marshal.Copy(resultBgra.Data, output, 0, output.Length);
        var bitmap = BitmapSource.Create(outputWidth, outputHeight, source.DpiX, source.DpiY,
            PixelFormats.Bgra32, null, output, outputWidth * 4);
        bitmap.Freeze();
        return bitmap;
    }

    public static BitmapSource EnhanceTextAndBackground(BitmapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var width = source.PixelWidth;
        var height = source.PixelHeight;
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var input = new byte[width * height * 4];
        converted.CopyPixels(input, width * 4, 0);

        using var bgra = new Mat(height, width, MatType.CV_8UC4);
        Marshal.Copy(input, 0, bgra.Data, input.Length);
        using var bgr = new Mat();
        Cv2.CvtColor(bgra, bgr, ColorConversionCodes.BGRA2BGR);
        using var lab = new Mat();
        Cv2.CvtColor(bgr, lab, ColorConversionCodes.BGR2Lab);
        var channels = Cv2.Split(lab);
        try
        {
            using var clahe = Cv2.CreateCLAHE(2.2, new OpenCvSharp.Size(8, 8));
            using var localContrast = new Mat();
            clahe.Apply(channels[0], localContrast);

            // Apply local contrast only to luminance, preserving page colours and highlights.
            using var enhancedLab = new Mat();
            Cv2.Merge(new[] { localContrast, channels[1], channels[2] }, enhancedLab);
            using var enhancedBgr = new Mat();
            Cv2.CvtColor(enhancedLab, enhancedBgr, ColorConversionCodes.Lab2BGR);
            using var resultBgra = new Mat();
            Cv2.CvtColor(enhancedBgr, resultBgra, ColorConversionCodes.BGR2BGRA);

            var output = new byte[width * height * 4];
            Marshal.Copy(resultBgra.Data, output, 0, output.Length);
            var result = BitmapSource.Create(width, height, source.DpiX, source.DpiY,
                PixelFormats.Bgra32, null, output, width * 4);
            result.Freeze();
            return result;
        }
        finally
        {
            foreach (var channel in channels) channel.Dispose();
        }
    }

    private static OpenCvSharp.Point2f[] OrderCorners(OpenCvSharp.Point[] points)
    {
        var converted = points.Select(p => new OpenCvSharp.Point2f(p.X, p.Y)).ToArray();
        var topLeft = converted.MinBy(p => p.X + p.Y);
        var bottomRight = converted.MaxBy(p => p.X + p.Y);
        var topRight = converted.MinBy(p => p.Y - p.X);
        var bottomLeft = converted.MaxBy(p => p.Y - p.X);
        return new[] { topLeft, topRight, bottomRight, bottomLeft };
    }

    private static double Distance(OpenCvSharp.Point2f a, OpenCvSharp.Point2f b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
