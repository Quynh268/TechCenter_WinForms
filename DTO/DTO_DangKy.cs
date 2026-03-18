using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_DangKy
    {
        public int Id_DangKy { get; set; }
        public int Id_LopHoc { get; set; }
        public int Id_HocVien { get; set; }
        public int Id_UuDai { get; set; }
        public DateTime NgayDangKy { get; set; }
        public decimal SoTienGiam { get; set; }
        public decimal TongTien { get; set; }
        // DANGKYLOP.TONGTIEN = Học phí gốc
        // HOADON.TONGTIEN    = Số tiền học viên phải thanh toán (đã trừ ưu đãi)

        public string TenKhoaHoc { get; set; }
        public string HoTenHV { get; set; }
        public string Email { get; set; }
        public DateTime? NgaySinhHV { get; set; }
        public string TenLopHocHienThi { get; set; }
    }
}
