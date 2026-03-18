using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HoaDon
    {
        public int IdHoaDon { get; set; }
        public string MaHoaDon { get; set; } = null!;
        public int IdHocVien { get; set; }
        public int Id_LopHoc { get; set; }
        public DateTime? NgayTao { get; set; }
        public decimal? TongTien { get; set; }
        public string? TrangThai { get; set; }
        public string? GhiChu { get; set; }

        // ===== Ko có trong table HOADON =====
        public string TenHocVien { get; set; } = null!;
        public string TenKhoaHoc { get; set; } = null!;
        public int? IdUuDai { get; set; }
        public decimal SoTienGiam { get; set; }
        // ===== Property chứa cả info Acc =====
        public DTO_TaiKhoan TaiKhoan { get; set; }
        public string Email => TaiKhoan?.Email ?? "";
    }
}
