using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_HoaDon
    {
        DAL_HoaDon dalHD = new DAL_HoaDon();
        public int ThemHoaDon(string maHD, int idHv, int idLop, decimal tongTien, string trangThai, string ghiChu)
        {
            return dalHD.ThemHoaDon(maHD, idHv, idLop, tongTien, trangThai, ghiChu);
        }

        public bool CapNhatTrangThai(int idHoaDon, string trangThai)
        {
            return dalHD.CapNhatTrangThai(idHoaDon, trangThai) > 0;
        }

        public PaginationResult<DTO_HoaDon> GetBienLaiByPage(int pageNumber, int pageSize)
        {
            return dalHD.GetBienLaiByPage((int)pageNumber, pageSize);
        }

        public List<DTO_HoaDon> GetAllBienLai()
        {
            return dalHD.GetAllBienLai();
        }
    }
}
