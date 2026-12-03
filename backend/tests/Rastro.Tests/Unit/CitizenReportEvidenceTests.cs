using Rastro.API.Modules.Citizens.Services;

namespace Rastro.Tests.Unit;

public sealed class CitizenReportEvidenceTests
{
    [Fact]
    public void DetectImageMimeTypeRejectsPlainText()
    {
        var header = "hello"u8.ToArray();
        Assert.Null(LocalReportEvidenceStorage.DetectImageMimeType(header));
    }

    [Fact]
    public void DetectImageMimeTypeDetectsJpeg()
    {
        var header = new byte[] { 0xFF, 0xD8, 0xFF, 0x00 };
        Assert.Equal("image/jpeg", LocalReportEvidenceStorage.DetectImageMimeType(header));
    }

    [Fact]
    public void DetectImageMimeTypeDetectsPng()
    {
        var header = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        Assert.Equal("image/png", LocalReportEvidenceStorage.DetectImageMimeType(header));
    }

    [Fact]
    public void DetectImageMimeTypeDetectsWebp()
    {
        var header = new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F', 0, 0, 0, 0, (byte)'W', (byte)'E', (byte)'B', (byte)'P' };
        Assert.Equal("image/webp", LocalReportEvidenceStorage.DetectImageMimeType(header));
    }

    [Fact]
    public void CitizenReportMaxEvidenceLimitIsFour()
    {
        Assert.Equal(4, CitizenReportsService.MaxEvidencesPerReport);
    }
}
