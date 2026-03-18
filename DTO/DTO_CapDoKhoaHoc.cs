using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_CapDoKhoaHoc
    {
        public int Id { get; set; }
        public string TenCapDo { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; }
        public bool TrangThai { get; set; }
        public string? MauSac { get; set; }
    }
}
