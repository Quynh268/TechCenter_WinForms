using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL
{    
    public class BLL_TaiKhoan
    {
        DAL_TaiKhoan tkDAL = new DAL_TaiKhoan();

        public DTO_TaiKhoan Login (string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                return null;

            DTO_TaiKhoan tk = tkDAL.GetAccountByLogin(tenDangNhap, matKhau);

            if (tk == null)
                return null;

            if (!tk.Is_Active)
                return null;

            if (tk.ID_VaiTro != 3)
                return null;

            return tk;
        }

        public PaginationResult<DTO_TaiKhoan> GetTaiKhoanByPage(int pageNumber, int pageSize)
        {
            return tkDAL.GetTaiKhoanByPage(pageNumber, pageSize);
        }

        public bool ToggleTrangThaiTaiKhoan(int idTaiKhoan)
        {
            return tkDAL.ToggleTrangThaiTaiKhoan(idTaiKhoan);
        }

        //public List<DTO_TaiKhoan> GetAllAccounts(DTO_TaiKhoan currentUser)
        //{
        //    if (currentUser == null || currentUser.ID_VaiTro != 3)
        //        throw new UnauthorizedAccessException("Bạn không có quyền xem danh sách tài khoản.");
        //    return tkDAL.GetAllAccounts();
        //}
        public List<DTO_TaiKhoan> GetAllAccounts()
        {
            return tkDAL.GetAllAccounts();
        }

        public List<DTO_TaiKhoan> GetAllAccountsIsActive()
        {
            return tkDAL.GetAllAccountsIsActive();
        }

        public List<DTO_TaiKhoan> GetAccountsByFilter(int? idVaiTro = null, bool? isActive = null)
        {
            return tkDAL.GetAccountsByFilter(idVaiTro, isActive);
        }

        public string GenerateUsername(string fullName, long idVaiTro, long idTaiKhoan)
        {
            return tkDAL.GenerateUsername(fullName, idVaiTro, idTaiKhoan);
        }

        public int CreateTaiKhoan(DTO_TaiKhoan tk)
        {
            try
            {
                return tkDAL.CreateTaiKhoan(tk);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("PHONE_EXISTS"))
                    throw new Exception("Số điện thoại này đã được liên kết với tài khoản khác!");

                throw new Exception("Lỗi khi tạo tài khoản: " + ex.Message);
            }
        }


    }
}
