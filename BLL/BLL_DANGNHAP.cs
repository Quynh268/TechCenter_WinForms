using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_DANGNHAP
    {
        private readonly DAL_DANGNHAP dalDN = new DAL_DANGNHAP();

        public bool Login(string username, string password)
        {
            return dalDN.KiemTraLogin(username, password);
        }

        public DataRow GetThongTinTaiKhoan(string username)
        {
            return dalDN.GetThongTinTaiKhoan(username);
        }
    }
}
