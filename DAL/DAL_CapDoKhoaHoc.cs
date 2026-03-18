using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_CapDoKhoaHoc: DataProvider
    {
        public List<DTO_CapDoKhoaHoc> GetAllCapDo()
        {
            List<DTO_CapDoKhoaHoc> list = new List<DTO_CapDoKhoaHoc>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT ID, TenCapDo, MoTa, NgayTao, TrangThai, MauSac
                                     FROM CAPDOKHOAHOC
                                     WHERE TrangThai = 1";

                    using (SqlCommand cmd = new SqlCommand(query, con))

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_CapDoKhoaHoc
                            {
                                Id = Convert.ToInt32(rd["ID"]),
                                TenCapDo = rd["TenCapDo"].ToString() ?? "",
                                MoTa = rd["MoTa"] as string,
                                NgayTao = Convert.ToDateTime(rd["NgayTao"]),
                                TrangThai = Convert.ToBoolean(rd["TrangThai"]),
                                MauSac = rd["MauSac"]?.ToString()
                            });
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách cấp độ khóa học: " + ex.Message);
            }

            return list;
        }

        public DataTable GetTenCapDoById(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TenCapDo FROM CAPDOKHOAHOC WHERE ID = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                    return dt;
                }
            }
        }


    }
}
