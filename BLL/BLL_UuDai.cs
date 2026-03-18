using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_UuDai
    {
        DAL_UuDai dalUD = new DAL_UuDai();

        public PaginationResult<DTO_UuDai> GetUuDaiByPage(int pageNumber, int pageSize)
        {
            return dalUD.GetUuDaiByPage(pageNumber, pageSize);
        }

        public List<DTO_UuDai> GetAllUuDai()
        {
            return dalUD.GetAllUuDai();
        }

        public DTO_UuDai GetUDById(long idUD)
        {
            return dalUD.GetUDById(idUD);
        }

        public bool AddUuDai(DTO_UuDai ud)
        {
            ud.SoLuotHienTai = 0;
            ud.TrangThai_UD = GetTrangThai(ud.NgayBatDau_UD, ud.NgayKetThuc_UD);

            return dalUD.InsertUuDai(ud);
        }

        public bool UpdateUuDai(DTO_UuDai ud)
        {
            ud.TrangThai_UD = GetTrangThai(ud.NgayBatDau_UD, ud.NgayKetThuc_UD);

            return dalUD.UpdateUuDai(ud);
        }

        public bool DeleteUuDai(int idUD)
        {
            return dalUD.DeleteUuDai(idUD);
        }

        public string GetTrangThai(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            DateTime today = DateTime.Today;

            if (today < ngayBatDau)
                return "Sắp diễn ra";

            if (today > ngayKetThuc)
                return "Đã kết thúc";

            return "Đang diễn ra";
        }


        public bool ToggleTrangThaiUuDai(int idUuDai)
        {
            return dalUD.ToggleTrangThaiUuDai(idUuDai);
        }


    }
}
