using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ThanhToan
    {
        public int Id_ThanhToan { get; set; }
        public int Id_DangKy { get; set; }
        public decimal SoTien { get; set; }
        public string PhuongThucTT { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayTT { get; set; }
        public string NoiDung { get; set; }
    }
}
