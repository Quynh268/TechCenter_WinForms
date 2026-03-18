using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_TaiKhoan
    {
        public int ID_TaiKhoan { get; set; }
        public int ID_VaiTro { get; set; }
        public string TenDangNhap { get; set; } = null!;
        public string MatKhauHash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime? NgayTao { get; set; }
        public bool Is_Active { get; set; }
    }
}
