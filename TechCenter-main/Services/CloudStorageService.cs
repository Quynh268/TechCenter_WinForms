using System;
using System.Drawing;
using System.IO;
using System.Net;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace TechCenter_main.Services
{
    public class CloudStorageService
    {
        private readonly Cloudinary _cloudinary;

        public CloudStorageService()
        {
            var account = new Account(
                "dgcu6cwee",                        // Cloud name
                "262373783378321",                  // API key
                "lMjmf1JuwNjB2MLOX-aydgY7M3A");     // API secret

            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }

        // Upload ảnh từ đường dẫn LOCAL
        public async Task<string> UploadLocalImageAsync(string localFilePath, string fileName = null)
        {
            if (!File.Exists(localFilePath))
                throw new FileNotFoundException("Không tìm thấy file ảnh.", localFilePath);

            string safeFileName = Path.GetFileNameWithoutExtension(localFilePath)
                .Replace(" ", "_")
                .Replace(".", "_");

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(localFilePath),
                PublicId = fileName ?? safeFileName,
                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
                throw new Exception($"Cloudinary Error: {uploadResult.Error.Message}");

            return uploadResult?.SecureUrl?.ToString();
        }

        // Upload ảnh từ đường dẫn URL
        public async Task<string> UploadFromUrlAsync(string imageUrl, string fileName = null)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(new Uri(imageUrl).AbsoluteUri),
                PublicId = fileName,
                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            return uploadResult?.SecureUrl?.ToString();
        }

        // Load ảnh từ URL để hiển thị (WinForm dùng)
        public static Image LoadImageFromUrl(string imageUrl)
        {
            try
            {
                using (var wc = new System.Net.WebClient())
                {
                    byte[] data = wc.DownloadData(imageUrl);
                    using (var ms = new MemoryStream(data))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
