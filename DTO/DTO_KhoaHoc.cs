using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Drawing;

namespace DTO
{
    public class DTO_KhoaHoc
    {
        public int Id_KhoaHoc { get; set; }
        public string TenKhoaHoc { get; set; } = null!;
        public decimal HocPhi { get; set; }
        public string? AnhDaiDien { get; set; }
        public int IdCapDoKhoaHoc { get; set; }
        public int Id_LoaiKyNang { get; set; }
        public string? MoTaKH { get; set; }
        public string? KetQuaDatDuoc { get; set; }
        public string? NoiDungKhoaHoc { get; set; }
        public decimal DiemDanhGia { get; set; }

        // Không có trong table gốc, khai báo để gọi lại
        public string TenCapDo { get; set; } = null!;
        public string TenLoaiKyNang { get; set; } = null!;
        public string MauSacCapDo { get; set; } = null!;

        // Load ảnh lên DGV
        public Image LoadedImage { get; set; }
    }
}
