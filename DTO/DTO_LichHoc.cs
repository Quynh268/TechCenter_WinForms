using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_LichHoc
    {
        public int Id_LichHoc { get; set; }
        public int Id_LopHoc { get; set; }
        public int Thu { get; set; }
        public DateTime GioBatDau { get; set; }
        public DateTime GioKetThuc { get; set; }

        // Tự tạo để hiển thị Giờ học
        public string GioHoc => $"{GioBatDau:HH:mm} - {GioKetThuc:HH:mm}";

        // Từ table LOPHOC
        public string HoTenGV { get; set; }

        // Từ table TAIKHOAN
        public string Email { get; set; }

        // Từ table LICHHOC_CHITIET
        public DateTime NgayHoc { get; set; }
        public string? TieuDeBuoiHoc { get; set; }
    }
}
