using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BLL
{
    public class BLL_HocVien
    {
        private readonly DAL_HocVien dalHV = new DAL_HocVien();
        private readonly DAL_TaiKhoan dalTK = new DAL_TaiKhoan();

        public PaginationResult<DTO_HocVien> GetHocVienByPage(int pageNumber, int pageSize)
        {
            return dalHV.GetHocVienByPage(pageNumber, pageSize);
        }

        public List<DTO_HocVien> GetAllHocVien()
        {
            return dalHV.GetAllHocVien();
        }

        public DTO_HocVien GetHVByIdHV(long idHV)
        {
            return dalHV.GetHVByIdHV(idHV);
        }

        public DTO_HocVien GetHocVienByEmail(string email)
        {
            return dalHV.GetHocVienByEmail(email);
        }

        public bool CreateHocVien(DTO_HocVien gv, DTO_TaiKhoan tk)
        {
            try
            {
                int idTK = dalTK.CreateTaiKhoan(tk);
                return dalHV.AddHocVien(gv, idTK);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message); // chuyển tiếp lên UI
            }
        }

        // UPDATE học viên + tài khoản
        public bool UpdateHocVien(DTO_HocVien hv, DTO_TaiKhoan tk)
        {
            return dalHV.UpdateHocVien(hv, tk);
        }

        // DELETE giáo viên + tài khoản
        public bool DeleteHocVien(int idHocVien, int idTaiKhoan)
        {
            if (idHocVien <= 0)
                throw new Exception("ID giáo viên không hợp lệ.");

            if (idTaiKhoan <= 0)
                throw new Exception("ID tài khoản không hợp lệ.");

            return dalHV.DeleteHocVien(idHocVien, idTaiKhoan);
        }
    }
}
