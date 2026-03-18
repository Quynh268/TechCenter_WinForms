using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

public class ReceiptDocument : IDocument
{
    public string MaHoaDon { get; set; }
    public string TenHocVien { get; set; }
    public string Email { get; set; }
    public string NgaySinh { get; set; }
    public string TenKhoaHoc { get; set; }
    public string LopHoc { get; set; }
    public decimal HocPhiGoc { get; set; }
    public decimal SoTienGiam { get; set; }
    public decimal TongTienThanhToan { get; set; }
    public string PhuongThuc { get; set; }
    public byte[] QRCodeBytes { get; set; }
    public string GhiChuQR { get; set; }
    public DateTime HanThanhToan { get; set; }

    public DocumentMetadata GetMetadata() => new();

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(260, PageSizes.A5.Height);
            page.Margin(15);
            page.DefaultTextStyle(t => t.FontSize(11).LineHeight(1.4f));

            page.Content().Column(col =>
            {
                // ===== HEADER =====
                col.Item()
                    .AlignCenter()
                    .Text("TRUNG TÂM TIN HỌC TECHCENTER")
                    .FontSize(14)
                    .Bold();

                col.Item()
                    .Padding(8)
                    .AlignCenter()
                    .Text("PHIẾU TẠM TÍNH")
                    .FontSize(13)
                    .Bold();

                col.Item()
                    .BorderBottom(1)
                    .BorderColor("#dddddd");

                // ===== THÔNG TIN HÓA ĐƠN =====
                col.Item().PaddingTop(5).Text(text =>
                {
                    text.Span($"Số HĐ: {MaHoaDon}\n");
                    text.Span($"Ngày: {DateTime.Now:dd/MM/yyyy}\n");
                    text.Span("Thu ngân: Quản trị hệ thống\n");
                });

                col.Item().PaddingBottom(5).BorderBottom(1).BorderColor("#dddddd");

                // ===== THÔNG TIN HỌC VIÊN =====
                col.Item().PaddingTop(5).Text(text =>
                {
                    text.Span("Họ tên học viên: ").Bold();
                    text.Span($"{TenHocVien}\n");

                    text.Span("Ngày sinh: ").Bold();
                    text.Span($"{NgaySinh}\n");

                    text.Span("Email: ").Bold();
                    text.Span($"{Email}\n");

                    text.Span("Khóa học: ").Bold();
                    text.Span($"{TenKhoaHoc}\n");

                    text.Span("Lớp học: ").Bold();
                    text.Span($"{LopHoc}\n");
                });

                col.Item().PaddingBottom(5).BorderBottom(1).BorderColor("#dddddd");

                // ===== THANH TOÁN =====
                col.Item().PaddingTop(5).Text(text =>
                {
                    text.Span("Học phí: ").Bold();
                    text.Span($"{HocPhiGoc:N0} VND\n");

                    text.Span("Miễn giảm: ").Bold();
                    text.Span($"{SoTienGiam:N0} VND\n");

                    text.Span("Tổng tiền: ").Bold();
                    text.Span($"{TongTienThanhToan:N0} VND\n");

                    text.Span("Phương thức thanh toán: ").Bold();
                    text.Span($"{PhuongThuc}\n");
                });

                col.Item()
                    .PaddingTop(5)
                    .Text("Vui lòng kiểm tra kỹ nội dung trước khi thanh toán!")
                    .Italic()
                    .FontSize(10);

                // ===== QR CODE =====
                if (QRCodeBytes != null && QRCodeBytes.Length > 0)
                {
                    col.Item().AlignCenter().Width(160).Height(160).Image(QRCodeBytes, ImageScaling.FitWidth);
                }
                else
                {
                    col.Item()
                       .AlignCenter()
                       .Text("Không có mã QR")
                       .Italic();
                }

                // ===== NOTE =====
                col.Item().PaddingTop(5).BorderTop(1).BorderColor("#dddddd");

                col.Item().PaddingTop(5).DefaultTextStyle(x => x.FontSize(9).Italic()).Text(text =>
                {
                    text.Span("Lưu ý: ").Bold();
                    text.Span($"Chỉ chấp nhận thanh toán trước {HanThanhToan:HH:mm:ss}. " +
                                "Sau thời gian này, vui lòng liên hệ trung tâm để đăng ký lại."
                    );
                });

                // ===== FOOTER =====
                col.Item().PaddingTop(10).AlignCenter()
                    .Text("Cảm ơn bạn đã lựa chọn TechCenter\ntrong vô vàn trung tâm ngoài kia!").FontSize(9).Italic();
            });
        });
    }


}
