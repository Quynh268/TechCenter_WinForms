using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_LopHoc
    {
        public int Id_LopHoc { get; set; }
        public int Id_KhoaHoc { get; set; }
        public int SiSoToiDa { get; set; }
        public int SiSoHienTai { get; set; }
        public DateTime NgayKhaiGiang { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        //public int Id_GiaoVien_Chinh { get; set; }

        // Ko có trong table LOPHOC
        public string TenKhoaHoc { get; set; }
        public string TenHienThi => $"{NgayBatDau:dd/MM/yyyy} - {NgayKetThuc:dd/MM/yyyy}";

        public string HoTenGiaoVienChinh { get; set; } = string.Empty;
        public string EmailGiaoVienChinh { get; set; } = string.Empty;
    }
}
