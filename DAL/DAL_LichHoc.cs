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
    public class DAL_LichHoc : DataProvider
    {
        DTO_GiaoVien dtoGV = new DTO_GiaoVien();

        public List<DTO_LichHoc> GetLichHocTheoLop(int idLopHoc)
        {
            string query = @"SELECT lh.*, gv.HOTENGV, tk.Email, ct.NGAYHOC, ct.TIEUDEBUOIHOC
                            FROM LICHHOC lh
                            JOIN LOPHOC lp ON lh.ID_LOPHOC = lp.ID_LOPHOC
                            LEFT JOIN PHANCONG pc ON pc.ID_LOPHOC = lh.ID_LOPHOC
                            LEFT JOIN GIAOVIEN gv ON gv.ID_GIAOVIEN = pc.ID_GIAOVIEN
                            LEFT JOIN TAIKHOAN tk ON gv.ID_TAIKHOAN = tk.ID_TAIKHOAN
                            LEFT JOIN LICHHOC_CHITIET ct ON lh.ID_LICHHOC = ct.ID_LICHHOC
                            WHERE lh.ID_LOPHOC = @idLopHoc
                            ORDER BY ct.NGAYHOC ASC";

            var list = new List<DTO_LichHoc>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idLopHoc", idLopHoc);
                    cmd.CommandTimeout = 60; // tránh timeout

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_LichHoc
                            {
                                Id_LichHoc = Convert.ToInt32(rd["ID_LICHHOC"]),
                                Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                Thu = Convert.ToInt32(rd["THU"]),
                                GioBatDau = Convert.ToDateTime(rd["GIOBATDAU"]),
                                GioKetThuc = Convert.ToDateTime(rd["GIOKETTHUC"]),

                                HoTenGV = rd["HOTENGV"] == DBNull.Value ? "" : rd["HOTENGV"].ToString(),
                                Email = rd["EMAIL"] == DBNull.Value ? "" : rd["EMAIL"].ToString(),
                                
                                NgayHoc = rd["NGAYHOC"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(rd["NGAYHOC"]),
                                TieuDeBuoiHoc = rd["TIEUDEBUOIHOC"] == DBNull.Value ? "" : rd["TIEUDEBUOIHOC"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<DTO_GiaoVien> GetAvailableGiaoVien(DateTime startDate, DateTime endDate, TimeSpan startTime, TimeSpan endTime, List<int> weekdays)
        {
            List<DTO_GiaoVien> result = new List<DTO_GiaoVien>();

            if (weekdays.Count == 0)
                return result;

            // List int thành chuỗi "2,3,4" để nhét dô câu SQL IN (...)
            string weekdayList = string.Join(",", weekdays);

            using (SqlConnection con = GetConnection())
            {
                con.Open();

                // Check khoảng ngày học của lớp khác có trùng tới khoảng vừa chọn (LOPHOC)
                // Check trong khoảng đó thì THU (LICHHOC) có trùng ko
                // Check giờ (LICHHOC) có trùng ko

                string busyQuery = $@"SELECT DISTINCT pc.ID_GIAOVIEN
                                        FROM PHANCONG pc
                                        JOIN LOPHOC lh ON pc.ID_LOPHOC = lh.ID_LOPHOC
                                        JOIN LICHHOC lich ON lh.ID_LOPHOC = lich.ID_LOPHOC
                                        WHERE 
                                            (lh.NGAYBATDAU <= @end AND lh.NGAYKETTHUC >= @start)
                                
                                            AND lich.THU IN ({weekdayList})
                                
                                            AND CAST(lich.GIOBATDAU AS TIME) < @endTime
                                            AND CAST(lich.GIOKETTHUC AS TIME) > @startTime";

                HashSet<int> busyTeachers = new HashSet<int>();

                using (SqlCommand cmd = new SqlCommand(busyQuery, con))
                {
                    cmd.Parameters.AddWithValue("@start", startDate);
                    cmd.Parameters.AddWithValue("@end", endDate);

                    cmd.Parameters.Add("@startTime", SqlDbType.Time).Value = startTime;
                    cmd.Parameters.Add("@endTime", SqlDbType.Time).Value = endTime;

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            busyTeachers.Add(Convert.ToInt32(rd["ID_GIAOVIEN"]));
                        }
                    }
                }

                string teacherQuery = @"SELECT ID_GIAOVIEN, HOTENGV FROM GIAOVIEN";

                using (SqlCommand cmd = new SqlCommand(teacherQuery, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        int idGV = Convert.ToInt32(rd["ID_GIAOVIEN"]);

                        if (!busyTeachers.Contains(idGV))
                        {
                            result.Add(new DTO_GiaoVien
                            {
                                ID_GiaoVien = idGV,
                                HoTenGV = rd["HOTENGV"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }

        // Add lịch (Thứ 2, 19h00 - 20h30 ...)
        public int InsertLichHoc(SqlConnection con, SqlTransaction tran, int idLopHoc, int thu, DateTime gioBatDau, DateTime gioKetThuc)
        {
            string sql = @"INSERT INTO LICHHOC (ID_LOPHOC, THU, GIOBATDAU, GIOKETTHUC)
                   VALUES (@ID_LOP, @THU, @START, @END);
                   SELECT SCOPE_IDENTITY();";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@ID_LOP", idLopHoc);
                cmd.Parameters.AddWithValue("@THU", thu);
                cmd.Parameters.AddWithValue("@START", gioBatDau);
                cmd.Parameters.AddWithValue("@END", gioKetThuc);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Add chi tiết từng ngày
        public void InsertLichHocChiTiet(SqlConnection con, SqlTransaction tran, int idLichHoc, DateTime ngayHoc, string tieuDe)
        {
            string sql = @"INSERT INTO LICHHOC_CHITIET (ID_LICHHOC, NGAYHOC, TIEUDEBUOIHOC)
                   VALUES (@ID_LICH, @NGAY, @TIEUDE)";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@ID_LICH", idLichHoc);
                cmd.Parameters.AddWithValue("@NGAY", ngayHoc);
                cmd.Parameters.AddWithValue("@TIEUDE", tieuDe);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertPhanCong(SqlConnection con, SqlTransaction tran, List<int> lhctIds, int idGiaoVien)
        {
            string sql = @"INSERT INTO PHANCONG (ID_LHCT, ID_GIAOVIEN)
                            VALUES (@ID_LHCT, @ID_GIAOVIEN)";

            foreach (int id in lhctIds)
            {
                using (SqlCommand cmd = new SqlCommand(sql, con, tran))
                {
                    cmd.Parameters.AddWithValue("@ID_LHCT", id);
                    cmd.Parameters.AddWithValue("@ID_GIAOVIEN", idGiaoVien);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Hàm này chỉ lấy khung lịch (Distinct), không JOIN với LICHHOC_CHITIET
        public List<DTO_LichHoc> GetKhungLichHoc(int idLopHoc)
        {
            string query = @"SELECT lh.ID_LICHHOC, lh.ID_LOPHOC, lh.THU, lh.GIOBATDAU, lh.GIOKETTHUC
                    FROM LICHHOC lh
                    WHERE lh.ID_LOPHOC = @idLopHoc";

            var list = new List<DTO_LichHoc>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idLopHoc", idLopHoc);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_LichHoc
                            {
                                Id_LichHoc = Convert.ToInt32(rd["ID_LICHHOC"]),
                                Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                Thu = Convert.ToInt32(rd["THU"]),
                                GioBatDau = Convert.ToDateTime(rd["GIOBATDAU"]),
                                GioKetThuc = Convert.ToDateTime(rd["GIOKETTHUC"])
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}
