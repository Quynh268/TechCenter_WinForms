using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_LoaiKyNang
    {
        DAL_LoaiKyNang dalLoaiKyNang = new DAL_LoaiKyNang();

        public List<DTO_LoaiKyNang> GetAllLoaiKyNang()
        {
            return dalLoaiKyNang.GetAllLoaiKyNang();
        }
    }
}
