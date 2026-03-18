using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_DANGNHAP
    {
        private readonly DataProvider _provider = new DataProvider();

        public bool KiemTraLogin(string username, string password)
        {
            string sql = @"SELECT COUNT(*) FROM TAIKHOAN
                           WHERE TENDANGNHAP = @username AND MATKHAUHASH = @password
                           AND ID_VAITRO = 3 AND IS_ACTIVE = 1";

            var paramaters = new[]
            {
                new SqlParameter("@username", username),
                new SqlParameter("@password", password)
            };

            object rs = _provider.ExecuteScalar(sql, paramaters);

            int count = (rs != null) ? Convert.ToInt32(rs) : 0;

            return count > 0;
        }

        // ===== Login thành công -> Lấy infor acc ===== //
        public DataRow GetThongTinTaiKhoan(string username)
        {
            string sql = @"SELECT TOP 1 FROM TAIKHOAN WHERE TENDANGNHAP = @username
                           AND ID_VAITRO = 3 AND ID_ACTIVE = 1";

            var parameters = new[]
            {
                new SqlParameter("@username", username)
            };

            DataTable dt = _provider.ExecuteQuery(sql, parameters);
            return (dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }
    }
}