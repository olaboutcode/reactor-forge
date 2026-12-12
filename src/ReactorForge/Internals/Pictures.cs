using SkiaSharp;
using Svg.Skia;

namespace ReactorForge.Internals;

/// <summary>
/// Turns a document picture string into an <see cref="ImageSource"/>.
/// A JPEG or PNG address stays a URI. An SVG address is drawn to a bitmap, because the platform decoder does not paint SVG.
/// </summary>
internal static class Pictures
{
    private const float LongestSide = 192;

    private static readonly HttpClient Http = new();

    private static readonly Dictionary<string, byte[]> Cache = [with(StringComparer.Ordinal)];

    private static readonly Lock Gate = new();

    internal static ImageSource Load(string source)
    {
        return IsSvg(source)
            ? ImageSource.FromStream(token => OpenSvgAsync(source, token))
            : source.Contains("://", StringComparison.Ordinal)
                ? ImageSource.FromUri(new Uri(source, UriKind.Absolute))
                : ImageSource.FromFile(source);
    }

    private static bool IsSvg(string source)
    {
        var path = source;
        if (Uri.TryCreate(source, UriKind.Absolute, out var uri))
        {
            path = uri.AbsolutePath;
        }

        return path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".svgz", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<Stream> OpenSvgAsync(string source, CancellationToken token)
    {
        var png = await PngAsync(source, token).ConfigureAwait(false);
        return new MemoryStream(png, writable: false);
    }

    private static async Task<byte[]> PngAsync(string source, CancellationToken token)
    {
        lock (Gate)
        {
            if (Cache.TryGetValue(source, out var cached))
            {
                return cached;
            }
        }

        var bytes = await ReadAsync(source, token).ConfigureAwait(false);
        var png = Draw(bytes);
        lock (Gate)
        {
            Cache[source] = png;
        }

        return png;
    }

    private static async Task<byte[]> ReadAsync(string source, CancellationToken token)
    {
        return source.Contains("://", StringComparison.Ordinal)
            ? await Http.GetByteArrayAsync(new Uri(source), token).ConfigureAwait(false)
            : await File.ReadAllBytesAsync(source, token).ConfigureAwait(false);
    }

    private static byte[] Draw(byte[] svg)
    {
        using var input = new MemoryStream(svg);
        using var document = new SKSvg();
        var picture = document.Load(input);
        if (picture is null)
        {
            throw new InvalidOperationException("The SVG picture is empty.");
        }

        var rect = picture.CullRect;
        if (rect.Width < 1 || rect.Height < 1)
        {
            throw new InvalidOperationException("The SVG picture is empty.");
        }

        var scale = Math.Clamp(LongestSide / Math.Max(rect.Width, rect.Height), 0.05f, 8f);
        var width = Math.Max(1, (int)Math.Ceiling(rect.Width * scale));
        var height = Math.Max(1, (int)Math.Ceiling(rect.Height * scale));
        var info = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var surface = SKSurface.Create(info) ?? throw new InvalidOperationException("The SVG picture could not be drawn.");
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.Scale(scale);
        canvas.Translate(-rect.Left, -rect.Top);
        canvas.DrawPicture(picture);
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100) ?? throw new InvalidOperationException("The SVG picture could not be drawn.");
        return data.ToArray();
    }
}
