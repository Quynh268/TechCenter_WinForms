using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_LichHocChiTiet
    {
        public int Id_LHCT { get; set; }
        public int Id_LichHoc { get; set; }
        public DateTime NgayHoc { get; set; }
        public string? TieuDeBuoiHoc { get; set; }
        public string? UrlBuoiHoc { get; set; }
        public int? Id_GiaoVien_DayThay { get; set; }
    }
}
