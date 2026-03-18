using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_UuDai
    {
        public int Id_UuDai { get; set; }
        public string? TenCTUD { get; set; }
        public int PhanTramUuDai { get; set; }
        public DateTime NgayBatDau_UD { get; set; }
        public DateTime NgayKetThuc_UD { get; set; }
        public int SoLuotToiDa { get; set; }
        public int SoLuotHienTai { get; set; }
        public string? TrangThai_UD { get; set; }
    }
}
