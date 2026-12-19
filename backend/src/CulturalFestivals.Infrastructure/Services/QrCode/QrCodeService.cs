using CulturalFestivals.Application.Common.Interfaces;
using QRCoder;

namespace CulturalFestivals.Infrastructure.Services.QrCode;

public sealed class QrCodeService : IQrCodeService
{
    public string GenerateBase64Png(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        var bytes = png.GetGraphic(10);
        return Convert.ToBase64String(bytes);
    }
}
