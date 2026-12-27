using System;
using SixLabors.ImageSharp;

namespace Jellyfin.Plugin.VisualSearch;

internal static class ImageSearchInput
{
    public const int MaxBytes = 10 * 1024 * 1024;
    private const int MaxDimension = 8192;
    private const long MaxPixels = 32_000_000;

    public static bool TryValidate(byte[] bytes, out string error)
    {
        if (bytes.Length == 0)
        {
            error = "An image is required.";
            return false;
        }

        if (bytes.Length > MaxBytes)
        {
            error = "Image must be 10 MB or smaller.";
            return false;
        }

        try
        {
            var info = Image.Identify(bytes);
            if (info is null)
            {
                error = "The uploaded file is not a supported image.";
                return false;
            }

            var format = info.Metadata.DecodedImageFormat?.Name;
            if (!string.Equals(format, "JPEG", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(format, "PNG", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(format, "WEBP", StringComparison.OrdinalIgnoreCase))
            {
                error = "Only JPEG, PNG, and WebP images are supported.";
                return false;
            }

            if (info.Width <= 0 || info.Height <= 0
                || info.Width > MaxDimension || info.Height > MaxDimension
                || (long)info.Width * info.Height > MaxPixels)
            {
                error = $"Image dimensions must be at most {MaxDimension} pixels per side and {MaxPixels:N0} pixels total.";
                return false;
            }
        }
        catch (ImageFormatException)
        {
            error = "The uploaded file is not a valid supported image.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
