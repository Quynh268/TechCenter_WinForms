using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HocVien
    {
        public int ID_HocVien { get; set; }
        public int ID_TaiKhoan { get; set; }
        public string HoTenHV { get; set; }
        public string? GioiTinhHV { get; set; }
        public DateTime? NgaySinhHV { get; set; }
        public string? DiaChiHV { get; set; }

        // ===== Property chứa cả info Acc =====
        public DTO_TaiKhoan TaiKhoan { get; set; }
        public string TenDangNhap => TaiKhoan?.TenDangNhap ?? "";
    }
}
