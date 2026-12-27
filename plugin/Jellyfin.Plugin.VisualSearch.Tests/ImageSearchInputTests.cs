using System.IO;
using Jellyfin.Plugin.VisualSearch;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Xunit;

namespace Jellyfin.Plugin.VisualSearch.Tests;

public sealed class ImageSearchInputTests
{
    [Fact]
    public void AcceptsSupportedPngImage()
    {
        using var image = new Image<Rgba32>(16, 12);
        using var output = new MemoryStream();
        image.SaveAsPng(output);

        Assert.True(ImageSearchInput.TryValidate(output.ToArray(), out var error));
        Assert.Empty(error);
    }

    [Fact]
    public void RejectsUnsupportedOrMalformedImageBytes()
    {
        Assert.False(ImageSearchInput.TryValidate(new byte[] { 1, 2, 3 }, out var error));
        Assert.Contains("image", error);
    }

    [Fact]
    public void RejectsImagesLargerThanUploadLimitBeforeDecoding()
    {
        var bytes = new byte[ImageSearchInput.MaxBytes + 1];

        Assert.False(ImageSearchInput.TryValidate(bytes, out var error));
        Assert.Contains("10 MB", error);
    }

    [Fact]
    public void RejectsImagesThatExceedDimensionLimit()
    {
        using var image = new Image<Rgba32>(8193, 1);
        using var output = new MemoryStream();
        image.SaveAsPng(output);

        Assert.False(ImageSearchInput.TryValidate(output.ToArray(), out var error));
        Assert.Contains("dimensions", error);
    }
}
