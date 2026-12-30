using System.Windows;
using OpenCvSharp;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Qaem.PrintAssistant;

/// <summary>
/// Local, offline computer-vision tools for document photographs.
/// These operations are deterministic image processing, not generative AI.
/// </summary>
internal static class DocumentCorrection
{
    public static System.Windows.Point[] DetectCorners(BitmapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.PixelWidth < 160 || source.PixelHeight < 160)
            throw new InvalidOperationException("The image is too small for reliable page detection.");

        using var bgr = ToBgr(source);
        var width = source.PixelWidth;
        var height = source.PixelHeight;
        var detectScale = Math.Min(1.0, 1500.0 / Math.Max(width, height));
        var detectWidth = Math.Max(1, (int)Math.Round(width * detectScale));
        var detectHeight = Math.Max(1, (int)Math.Round(height * detectScale));
        using var detection = new Mat();
        Cv2.Resize(bgr, detection, new OpenCvSharp.Size(detectWidth, detectHeight), 0, 0, InterpolationFlags.Area);

        using var gray = new Mat();
        using var blurred = new Mat();
        using var edges = new Mat();
        using var closed = new Mat();
        Cv2.CvtColor(detection, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(5, 5), 0);
        Cv2.Canny(blurred, edges, 40, 130);
        using (var kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5)))
            Cv2.MorphologyEx(edges, closed, MorphTypes.Close, kernel);

        Cv2.FindContours(closed, out OpenCvSharp.Point[][] contours, out _,
            RetrievalModes.List, ContourApproximationModes.ApproxSimple);

        OpenCvSharp.Point[]? best = null;
        var minimumArea = detectWidth * (double)detectHeight * 0.10;
        var bestArea = 0.0;
        foreach (var contour in contours)
        {
            var perimeter = Cv2.ArcLength(contour, true);
            if (perimeter < (detectWidth + detectHeight) * 0.30) continue;
            var approximation = Cv2.ApproxPolyDP(contour, 0.018 * perimeter, true);
            if (approximation.Length != 4 || !Cv2.IsContourConvex(approximation)) continue;
            var area = Math.Abs(Cv2.ContourArea(approximation));
            if (area < minimumArea || area <= bestArea) continue;
            best = approximation;
            bestArea = area;
        }

        if (best is null)
            throw new InvalidOperationException("A clear page boundary could not be detected. Move the paper onto a contrasting surface or adjust the four corners manually.");

        var ordered = OrderCorners(best);
        var scaleX = width / (double)detectWidth;
        var scaleY = height / (double)detectHeight;
        return ordered.Select(p => new System.Windows.Point(p.X * scaleX, p.Y * scaleY)).ToArray();
    }

    public static BitmapSource DetectAndRectify(BitmapSource source) =>
        Rectify(source, DetectCorners(source));

    public static BitmapSource Rectify(BitmapSource source, IReadOnlyList<System.Windows.Point> corners)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (corners is null || corners.Count != 4)
            throw new ArgumentException("Exactly four corner points are required.", nameof(corners));

        var points = corners.Select(p => new OpenCvSharp.Point2f(
            (float)Math.Clamp(p.X, 0, source.PixelWidth - 1),
            (float)Math.Clamp(p.Y, 0, source.PixelHeight - 1))).ToArray();

        var quad = points.Select(p => new OpenCvSharp.Point(p.X, p.Y)).ToArray();
        var area = Math.Abs(Cv2.ContourArea(quad));
        if (!Cv2.IsContourConvex(quad) || area < source.PixelWidth * (double)source.PixelHeight * 0.04)
            throw new InvalidOperationException("The selected page quadrilateral is too small. Move its four points around the full page.");

        var width = (int)Math.Round(Math.Max(Distance(points[0], points[1]), Distance(points[3], points[2])));
        var height = (int)Math.Round(Math.Max(Distance(points[0], points[3]), Distance(points[1], points[2])));
        width = Math.Clamp(width, 160, source.PixelWidth * 2);
        height = Math.Clamp(height, 160, source.PixelHeight * 2);

        var destination = new[]
        {
            new OpenCvSharp.Point2f(0, 0),
            new OpenCvSharp.Point2f(width - 1, 0),
            new OpenCvSharp.Point2f(width - 1, height - 1),
            new OpenCvSharp.Point2f(0, height - 1)
        };

        using var bgr = ToBgr(source);
        using var transform = Cv2.GetPerspectiveTransform(points, destination);
        using var corrected = new Mat();
        Cv2.WarpPerspective(bgr, corrected, transform, new OpenCvSharp.Size(width, height),
            InterpolationFlags.Cubic, BorderTypes.Constant, Scalar.White);
        return ToBitmapSource(corrected, source.DpiX, source.DpiY);
    }

    /// <summary>Local luminance equalisation improves text clarity without stripping page colour.</summary>
    public static BitmapSource EnhanceTextAndBackground(BitmapSource source)
    {
        using var bgr = ToBgr(source);
        using var lab = new Mat();
        Cv2.CvtColor(bgr, lab, ColorConversionCodes.BGR2Lab);
        var channels = Cv2.Split(lab);
        try
        {
            using var clahe = Cv2.CreateCLAHE(2.0, new OpenCvSharp.Size(8, 8));
            using var localContrast = new Mat();
            clahe.Apply(channels[0], localContrast);
            using var enhancedLab = new Mat();
            Cv2.Merge(new[] { localContrast, channels[1], channels[2] }, enhancedLab);
            using var enhancedBgr = new Mat();
            Cv2.CvtColor(enhancedLab, enhancedBgr, ColorConversionCodes.Lab2BGR);
            return ToBitmapSource(enhancedBgr, source.DpiX, source.DpiY);
        }
        finally
        {
            foreach (var channel in channels) channel.Dispose();
        }
    }

    /// <summary>
    /// Estimates slow illumination changes and normalises luminance.
    /// It reduces shadows and fold shading; it cannot reconstruct missing paper texture or remove physical creases perfectly.
    /// </summary>
    public static BitmapSource ReduceShadowsAndFoldShading(BitmapSource source)
    {
        using var bgr = ToBgr(source);
        using var lab = new Mat();
        Cv2.CvtColor(bgr, lab, ColorConversionCodes.BGR2Lab);
        var channels = Cv2.Split(lab);
        try
        {
            using var background = new Mat();
            var sigma = Math.Clamp(Math.Min(source.PixelWidth, source.PixelHeight) / 22.0, 18.0, 90.0);
            Cv2.GaussianBlur(channels[0], background, new OpenCvSharp.Size(0, 0), sigma);
            using var safeBackground = new Mat();
            Cv2.Max(background, 32.0, safeBackground);
            using var flattened = new Mat();
            Cv2.Divide(channels[0], safeBackground, flattened, 232.0);
            using var smooth = new Mat();
            Cv2.BilateralFilter(flattened, smooth, 7, 24, 24);
            using var enhancedLab = new Mat();
            Cv2.Merge(new[] { smooth, channels[1], channels[2] }, enhancedLab);
            using var result = new Mat();
            Cv2.CvtColor(enhancedLab, result, ColorConversionCodes.Lab2BGR);
            return ToBitmapSource(result, source.DpiX, source.DpiY);
        }
        finally
        {
            foreach (var channel in channels) channel.Dispose();
        }
    }

    /// <summary>Suppresses colour noise and applies restrained edge sharpening.</summary>
    public static BitmapSource DenoiseAndSharpen(BitmapSource source)
    {
        using var bgr = ToBgr(source);
        using var denoised = new Mat();
        Cv2.FastNlMeansDenoisingColored(bgr, denoised, 3, 3, 7, 21);
        using var soft = new Mat();
        Cv2.GaussianBlur(denoised, soft, new OpenCvSharp.Size(0, 0), 1.0);
        using var sharpened = new Mat();
        Cv2.AddWeighted(denoised, 1.28, soft, -0.28, 0, sharpened);
        return ToBitmapSource(sharpened, source.DpiX, source.DpiY);
    }

    /// <summary>
    /// Reduces visible JPEG block noise and ringing with edge-preserving smoothing.
    /// This is a conservative cleanup pass; it cannot recreate detail lost to compression.
    /// </summary>
    public static BitmapSource ReduceJpegArtifacts(BitmapSource source)
    {
        using var bgr = ToBgr(source);
        using var bilateral = new Mat();
        Cv2.BilateralFilter(bgr, bilateral, 5, 26, 4);
        using var denoised = new Mat();
        Cv2.FastNlMeansDenoisingColored(bilateral, denoised, 2.5f, 2.5f, 7, 21);
        using var blended = new Mat();
        Cv2.AddWeighted(bgr, 0.28, denoised, 0.72, 0, blended);
        return ToBitmapSource(blended, source.DpiX, source.DpiY);
    }

    /// <summary>Trims only clearly blank outer rows/columns and leaves a safety border around content.</summary>
    public static BitmapSource TrimBlankMargins(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var width = source.PixelWidth;
        var height = source.PixelHeight;
        var stride = width * 4;
        var pixels = new byte[stride * height];
        converted.CopyPixels(pixels, stride, 0);

        bool RowHasContent(int y)
        {
            var count = 0;
            for (var x = 0; x < width; x++)
            {
                var i = y * stride + x * 4;
                var luma = pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114;
                if (luma < 242) count++;
            }
            return count >= Math.Max(3, width * 0.004);
        }

        bool ColumnHasContent(int x)
        {
            var count = 0;
            for (var y = 0; y < height; y++)
            {
                var i = y * stride + x * 4;
                var luma = pixels[i + 2] * 0.299 + pixels[i + 1] * 0.587 + pixels[i] * 0.114;
                if (luma < 242) count++;
            }
            return count >= Math.Max(3, height * 0.004);
        }

        var top = 0;
        var bottom = height - 1;
        var left = 0;
        var right = width - 1;
        while (top < height * 0.18 && top < bottom && !RowHasContent(top)) top++;
        while (height - 1 - bottom < height * 0.18 && bottom > top && !RowHasContent(bottom)) bottom--;
        while (left < width * 0.18 && left < right && !ColumnHasContent(left)) left++;
        while (width - 1 - right < width * 0.18 && right > left && !ColumnHasContent(right)) right--;

        if (left == 0 && top == 0 && right == width - 1 && bottom == height - 1)
            return source;
        var padX = Math.Max(4, (right - left + 1) / 100);
        var padY = Math.Max(4, (bottom - top + 1) / 100);
        left = Math.Max(0, left - padX);
        top = Math.Max(0, top - padY);
        right = Math.Min(width - 1, right + padX);
        bottom = Math.Min(height - 1, bottom + padY);

        var cropWidth = right - left + 1;
        var cropHeight = bottom - top + 1;
        if (cropWidth < width * 0.65 || cropHeight < height * 0.65)
            return source;
        var crop = new CroppedBitmap(source, new Int32Rect(left, top, cropWidth, cropHeight));
        crop.Freeze();
        return crop;
    }

    private static Mat ToBgr(BitmapSource source)
    {
        var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var stride = source.PixelWidth * 4;
        var bytes = new byte[stride * source.PixelHeight];
        converted.CopyPixels(bytes, stride, 0);
        var bgra = new Mat(source.PixelHeight, source.PixelWidth, MatType.CV_8UC4);
        Marshal.Copy(bytes, 0, bgra.Data, bytes.Length);
        var bgr = new Mat();
        Cv2.CvtColor(bgra, bgr, ColorConversionCodes.BGRA2BGR);
        bgra.Dispose();
        return bgr;
    }

    private static BitmapSource ToBitmapSource(Mat bgr, double dpiX, double dpiY)
    {
        using var bgra = new Mat();
        Cv2.CvtColor(bgr, bgra, ColorConversionCodes.BGR2BGRA);
        var bytes = new byte[bgra.Rows * bgra.Cols * 4];
        Marshal.Copy(bgra.Data, bytes, 0, bytes.Length);
        var result = BitmapSource.Create(bgra.Cols, bgra.Rows, dpiX, dpiY,
            PixelFormats.Bgra32, null, bytes, bgra.Cols * 4);
        result.Freeze();
        return result;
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
