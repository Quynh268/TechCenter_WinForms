using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_LichHoc
    {
        DAL_LichHoc dalLich = new DAL_LichHoc();

        public List<DTO_LichHoc> GetLichHocTheoLop(int idLopHoc)
        {
            return dalLich.GetLichHocTheoLop(idLopHoc);
        }

        public List<DTO_GiaoVien> GetAvailableGiaoVien(DateTime startDate, DateTime endDate, TimeSpan startTime, TimeSpan endTime, List<int> weekdays)
        {
            return dalLich.GetAvailableGiaoVien(startDate, endDate, startTime, endTime, weekdays);
        }

        public List<DTO_LichHoc> GetKhungLichHoc(int idLopHoc)
        {
            return dalLich.GetKhungLichHoc(idLopHoc);
        }
    }
}
