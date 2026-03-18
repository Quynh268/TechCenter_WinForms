using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_GiaoVien
    {
        public int ID_GiaoVien { get; set; }
        public int ID_TaiKhoan { get; set; }
        public string HoTenGV { get; set; }
        public string? GioiTinhGV { get; set; }
        public DateTime? NgaySinhGV { get; set; }
        public string? DiaChiGV { get; set; }
        public bool Is_Active { get; set; }

        // ===== Property chứa cả info Acc =====
        public DTO_TaiKhoan TaiKhoan { get; set; }
        public string TenDangNhap => TaiKhoan?.TenDangNhap ?? "";
    }
}
