using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_VaiTro: DataProvider
    {
        public List<DTO_VaiTro> GetAllVaiTro()
        {
            List<DTO_VaiTro> list = new List<DTO_VaiTro>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM VAITRO";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new DTO_VaiTro
                        {
                            ID_VaiTro = Convert.ToInt32(rd["ID_VAITRO"]),
                            TenVaiTro = rd["TENVAITRO"].ToString()
                        });
                    }
                }
            }

            return list;
        }

    }
}
