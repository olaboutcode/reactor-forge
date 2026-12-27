using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;

namespace ReactorForge.MauiPlayground;

/// <summary>
/// Takes a photo and reads a QR code from it.
/// </summary>
internal static class PlaygroundScan
{
    internal static async Task<Result> ReadAsync()
    {
        if (!MediaPicker.IsCaptureSupported)
        {
            return Result.Fail("This device has no camera.");
        }

        FileResult? photo;
        try
        {
            photo = await MediaPicker.CapturePhotoAsync().ConfigureAwait(false);
        }
        catch (Exception error)
        {
            return Result.Fail(error.Message);
        }

        if (photo is null)
        {
            return new Result(Text: null, Error: null);
        }

        var stream = await photo.OpenReadAsync().ConfigureAwait(false);
        SKBitmap? bitmap;
        try
        {
            bitmap = SKBitmap.Decode(stream);
        }
        finally
        {
            await stream.DisposeAsync().ConfigureAwait(false);
        }

        using (bitmap)
        {
            if (bitmap is null)
            {
                return Result.Fail("The photo could not be read.");
            }

            var reader = new BarcodeReader
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    PossibleFormats = [BarcodeFormat.QR_CODE],
                    TryHarder = true,
                },
            };
            var text = reader.Decode(bitmap)?.Text;
            return text is null
                ? Result.Fail("The photo has no QR code.")
                : new Result(text, Error: null);
        }
    }

    /// <summary>
    /// The text from a QR code, or the reason the scan failed.
    /// A cancelled capture has neither.
    /// </summary>
    internal readonly record struct Result(string? Text, string? Error)
    {
        internal static Result Fail(string error) => new(Text: null, error);
    }
}
