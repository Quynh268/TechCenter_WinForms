using QRCoder;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace TechCenter_main.Services.QR
{
    public class VietQrService
    {
        private readonly HttpClient _http = new HttpClient();

        /// <summary>
        /// Tạo QR chuyển khoản THẬT theo chuẩn VietQR (NAPAS)
        /// </summary>
        public async Task<byte[]> CreateQrImage(
            string bankBin,        // VD: 970416 (Vietcombank)
            string accountNo,      // SỐ TÀI KHOẢN THẬT
            string accountName,    // TÊN CHỦ TK
            decimal amount,
            string description)
        {
            var payload = new
            {
                acqId = bankBin,
                accountNo = accountNo,
                accountName = accountName,
                amount = (int)amount,
                addInfo = description,
                template = "compact"
            };

            var res = await _http.PostAsJsonAsync(
                "https://api.vietqr.io/v2/generate",
                payload
            );

            res.EnsureSuccessStatusCode();

            var json = await res.Content.ReadFromJsonAsync<VietQrResponse>();

            if (json?.data?.qrDataURL == null)
                throw new Exception("VietQR không trả QR");

            // bỏ prefix data:image/png;base64,
            string base64 = json.data.qrDataURL
                .Replace("data:image/png;base64,", "");

            return Convert.FromBase64String(base64);
        }
    }

    public class VietQrResponse
    {
        public VietQrData data { get; set; }
    }

    public class VietQrData
    {
        public string qrDataURL { get; set; }
    }
}
