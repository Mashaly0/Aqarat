using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using QRCoder;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.FileStorage
{
    public class QrCodeStorageService
    {
        private readonly string _qrCodesFolder;
        private readonly string _baseUrl;

        public QrCodeStorageService(IConfiguration configuration, IWebHostEnvironment env)
        {
            string webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            _qrCodesFolder = Path.Combine(webRootPath, "uploads", "qrcodes");
            _baseUrl = configuration["ApiBaseUrl"] + "/api/files";

            if (!Directory.Exists(_qrCodesFolder))
            {
                Directory.CreateDirectory(_qrCodesFolder);
            }
        }

        public async Task<string?> SaveQrCodeAsync(string aqaratUniqueId)
        {
            try
            {
                var fileName = $"qr_{aqaratUniqueId}.png";
                var filePath = Path.Combine(_qrCodesFolder, fileName);

                // Generate QR code
                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(aqaratUniqueId, QRCodeGenerator.ECCLevel.Q);
                using var pngQrCode = new PngByteQRCode(qrCodeData);
                byte[] qrCodeBytes = pngQrCode.GetGraphic(pixelsPerModule: 20, drawQuietZones: true);

                // Save to disk
                await File.WriteAllBytesAsync(filePath, qrCodeBytes);

                Console.WriteLine($"✅ QR Code saved at: {filePath}");
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to save QR Code: {ex.Message}");
                return null;
            }
        }
    }
}