using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL
{
    public class BLL_GiaoVien
    {
        private readonly DAL_GiaoVien dalGV = new DAL_GiaoVien();
        private readonly DAL_TaiKhoan dalTK = new DAL_TaiKhoan();

        public PaginationResult<DTO_GiaoVien> GetGiaoVienByPage(int pageNumber, int pageSize)
        {
            return dalGV.GetGiaoVienByPage(pageNumber, pageSize);
        }

        public List<DTO_GiaoVien> GetAllGiaoVien()
        {
            return dalGV.GetAllGiaoVien();
        }

        public DTO_GiaoVien GetGVByIdGV(long idGV)
        {
            return dalGV.GetGVByIdGV(idGV);
        }

        public bool CreateGiaoVien(DTO_GiaoVien gv, DTO_TaiKhoan tk)
        {
            try
            {
                int idTK = dalTK.CreateTaiKhoan(tk);
                return dalGV.AddGiaoVien(gv, idTK);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message); // chuyển tiếp lên UI
            }
        }

        // UPDATE giáo viên + tài khoản
        public bool UpdateGiaoVien(DTO_GiaoVien gv, DTO_TaiKhoan tk)
        {
            return dalGV.UpdateGiaoVien(gv, tk);
        }

        // DELETE giáo viên + tài khoản
        public bool DeleteGiaoVien(int idGiaoVien, int idTaiKhoan)
        {
            if (idGiaoVien <= 0)
                throw new Exception("ID giáo viên không hợp lệ.");

            if (idTaiKhoan <= 0)
                throw new Exception("ID tài khoản không hợp lệ.");

            return dalGV.DeleteGiaoVien(idGiaoVien, idTaiKhoan);
        }

        //public bool ToggleTrangThai(int idGV)
        //{
        //    return dalGV.ToggleTrangThaiGiaoVien(idGV);
        //}


    }
}
