using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_PhanCong
    {
        public void InsertPhanCong(SqlConnection con, SqlTransaction tran, int idGiaoVien, int idLopHoc)
        {
            string sql = @"INSERT INTO PHANCONG (ID_GIAOVIEN, ID_LOPHOC, NGAYPHANCONG)
                            VALUES (@ID_GV, @ID_LOP, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@ID_GV", idGiaoVien);
                cmd.Parameters.AddWithValue("@ID_LOP", idLopHoc);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
