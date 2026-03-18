using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_LoaiKyNang: DataProvider
    {
        public List<DTO_LoaiKyNang> GetAllLoaiKyNang()
        {
            List<DTO_LoaiKyNang> list = new List<DTO_LoaiKyNang>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = "SELECT ID_LOAIKYNANG, TENLOAIKYNANG FROM LOAIKYNANG";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new DTO_LoaiKyNang
                            {
                                Id_LoaiKyNang = reader.GetInt32(0),
                                TenLoaiKyNang = reader.GetString(1)
                            });
                        }
                    }
                }    
                    
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách loại kỹ năng: " + ex.Message);
            }
            return list;
        }

    }
}
