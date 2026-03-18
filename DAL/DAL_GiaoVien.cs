using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_GiaoVien : DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_GiaoVien> GetGiaoVienByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT gv.*, tk.TENDANGNHAP
                                 FROM GIAOVIEN gv
                                 LEFT JOIN TAIKHOAN tk ON gv.ID_TAIKHOAN = tk.ID_TAIKHOAN";

            string tableName = "GIAOVIEN";
            string orderByColumn = "ID_GIAOVIEN";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);
                List<DTO_GiaoVien> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_GiaoVien>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách giáo viên phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable -> DTO
        private List<DTO_GiaoVien> MapDataTableToList(DataTable dt)
        {
            List<DTO_GiaoVien> list = new List<DTO_GiaoVien>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_GiaoVien
                {
                    ID_GiaoVien = Convert.ToInt32(row["ID_GIAOVIEN"]),
                    ID_TaiKhoan = Convert.ToInt32(row["ID_TAIKHOAN"]),
                    HoTenGV = row["HOTENGV"]?.ToString() ?? "",
                    GioiTinhGV = row["GIOITINHGV"]?.ToString() ?? "",
                    NgaySinhGV = row["NGAYSINHGV"] != DBNull.Value ? Convert.ToDateTime(row["NGAYSINHGV"]) : DateTime.MinValue,
                    DiaChiGV = row["DIACHIGV"]?.ToString() ?? "",
                    //Is_Active = Convert.ToBoolean(row["IS_ACTIVE"]),

                    // JOIN
                    TaiKhoan = new DTO_TaiKhoan
                    {
                        TenDangNhap = row["TENDANGNHAP"].ToString()
                    }
                });
            }

            return list;
        }

        public List<DTO_GiaoVien> GetAllGiaoVien()
        {
            List<DTO_GiaoVien> list = new List<DTO_GiaoVien>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = @"SELECT gv.*, tk.TENDANGNHAP
                                    FROM GIAOVIEN gv
                                    LEFT JOIN TAIKHOAN tk ON gv.ID_TAIKHOAN = tk.ID_TAIKHOAN";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_GiaoVien
                            {
                                ID_GiaoVien = Convert.ToInt32(rd["ID_GIAOVIEN"]),
                                ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                HoTenGV = rd["HOTENGV"].ToString(),
                                GioiTinhGV = rd["GIOITINHGV"] != DBNull.Value ? rd["GIOITINHGV"].ToString() : null,
                                NgaySinhGV = rd["NGAYSINHGV"] == DBNull.Value ? (DateTime?)null
                                                                                : Convert.ToDateTime(rd["NGAYSINHGV"]),
                                DiaChiGV = rd["DIACHIGV"] == DBNull.Value ? null : rd["DIACHIGV"].ToString(),
                                //Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"]),

                                TaiKhoan = new DTO_TaiKhoan
                                {
                                    TenDangNhap = rd["TENDANGNHAP"]?.ToString() ?? ""
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách giáo viên: " + ex.Message);
            }

            return list;
        }

        public DTO_GiaoVien GetGVByIdGV(long idGV)
        {
            DTO_GiaoVien gv = null;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT gv.*, tk.EMAIL, tk.TENDANGNHAP, tk.TENDANGNHAP, tk.MATKHAUHASH
                                     FROM GIAOVIEN gv
                                     JOIN TAIKHOAN tk ON gv.ID_TAIKHOAN = tk.ID_TAIKHOAN
                                     WHERE gv.ID_GIAOVIEN = @ID_GIAOVIEN";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_GIAOVIEN", idGV);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                gv = new DTO_GiaoVien
                                {
                                    ID_GiaoVien = Convert.ToInt32(rd["ID_GIAOVIEN"]),
                                    ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                    HoTenGV = rd["HOTENGV"].ToString(),
                                    GioiTinhGV = rd["GIOITINHGV"] != DBNull.Value ? rd["GIOITINHGV"].ToString() : null,
                                    NgaySinhGV = rd["NGAYSINHGV"] == DBNull.Value ? (DateTime?)null
                                                                                : Convert.ToDateTime(rd["NGAYSINHGV"]),
                                    DiaChiGV = rd["DIACHIGV"] == DBNull.Value ? null : rd["DIACHIGV"].ToString(),
                                    //Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"]),

                                    TaiKhoan = new DTO_TaiKhoan
                                    {
                                        ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                        Email = rd["EMAIL"].ToString(),
                                        //SoDienThoai = rd["SODIENTHOAI"].ToString(),
                                        TenDangNhap = rd["TENDANGNHAP"].ToString(),
                                        MatKhauHash = rd["MATKHAUHASH"].ToString()
                                    }
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin giáo viên theo ID: " + ex.Message);
            }
            return gv;
        }

        // Thêm GV mới (PHẢI có ID_TAIKHOAN)
        public bool AddGiaoVien(DTO_GiaoVien gv, int idTaiKhoan)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"
                        INSERT INTO GIAOVIEN
                        (ID_TAIKHOAN, HOTENGV, GIOITINHGV, NGAYSINHGV, DIACHIGV)
                        VALUES
                        (@ID_TAIKHOAN, @HOTENGV, @GIOITINHGV, @NGAYSINHGV, @DIACHIGV);";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_TAIKHOAN", idTaiKhoan);
                        cmd.Parameters.AddWithValue("@HOTENGV", gv.HoTenGV);
                        cmd.Parameters.AddWithValue("@GIOITINHGV", gv.GioiTinhGV);
                        cmd.Parameters.AddWithValue("@NGAYSINHGV", gv.NgaySinhGV);

                        if (string.IsNullOrWhiteSpace(gv.DiaChiGV))
                            cmd.Parameters.AddWithValue("@DIACHIGV", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@DIACHIGV", gv.DiaChiGV);

                        //cmd.Parameters.AddWithValue("@IS_ACTIVE", gv.Is_Active);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm giáo viên: " + ex.Message);
            }
        }

        public bool UpdateGiaoVien(DTO_GiaoVien gv, DTO_TaiKhoan tk)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    SqlTransaction tran = con.BeginTransaction(); // Bắt đầu transaction

                    try
                    {
                        // UPDATE TAIKHOAN
                        string sqlTK = @"
                                        UPDATE TAIKHOAN 
                                        SET TENDANGNHAP = @TENDANGNHAP,
                                            EMAIL = @EMAIL
                                        WHERE ID_TAIKHOAN = @ID_TAIKHOAN";

                        using (SqlCommand cmd = new SqlCommand(sqlTK, con, tran))
                        {
                            cmd.Parameters.AddWithValue("@TENDANGNHAP", tk.TenDangNhap);
                            cmd.Parameters.AddWithValue("@EMAIL", tk.Email);

                            //if (string.IsNullOrWhiteSpace(tk.SoDienThoai))
                            //    cmd.Parameters.AddWithValue("@SODIENTHOAI", DBNull.Value);
                            //else
                            //    cmd.Parameters.AddWithValue("@SODIENTHOAI", tk.SoDienThoai);

                            cmd.Parameters.AddWithValue("@ID_TAIKHOAN", tk.ID_TaiKhoan);

                            cmd.ExecuteNonQuery();
                        }

                        // UPDATE GIAOVIEN
                        string sqlGV = @"
                                        UPDATE GIAOVIEN
                                        SET HOTENGV = @HOTENGV,
                                            GIOITINHGV = @GIOITINHGV,
                                            NGAYSINHGV = @NGAYSINHGV,
                                            DIACHIGV = @DIACHIGV
                                        WHERE ID_GIAOVIEN = @ID_GIAOVIEN";

                        using (SqlCommand cmd = new SqlCommand(sqlGV, con, tran))
                        {
                            cmd.Parameters.AddWithValue("@HOTENGV", gv.HoTenGV);
                            cmd.Parameters.AddWithValue("@GIOITINHGV", gv.GioiTinhGV);
                            cmd.Parameters.AddWithValue("@NGAYSINHGV", gv.NgaySinhGV);

                            if (string.IsNullOrWhiteSpace(gv.DiaChiGV))
                                cmd.Parameters.AddWithValue("@DIACHIGV", DBNull.Value);
                            else
                                cmd.Parameters.AddWithValue("@DIACHIGV", gv.DiaChiGV);

                            cmd.Parameters.AddWithValue("@ID_GIAOVIEN", gv.ID_GiaoVien);

                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật giáo viên: " + ex.Message);
            }
        }

        // ===== Ktra có xóa được không
        public bool CanDeleteGiaoVien(int idGV)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"SELECT COUNT(*) 
                               FROM LOPHOC 
                               WHERE ID_GIAOVIEN = @idGV";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@idGV", idGV);
                    int count = (int)cmd.ExecuteScalar();
                    return count == 0;
                }
            }
        }

        public bool DeleteGiaoVien(int idGV, int idTK)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                // Nếu đang được dùng thì không xóa
                if (!CanDeleteGiaoVien(idGV))
                    return false;

                // Xóa Giáo viên -> Xóa Acc
                string sql1 = "DELETE FROM GIAOVIEN WHERE ID_GIAOVIEN = @idGV";
                string sql2 = "DELETE FROM TAIKHOAN WHERE ID_TAIKHOAN = @idTK";

                using (SqlCommand cmd = new SqlCommand(sql1, con))
                {
                    cmd.Parameters.AddWithValue("@idGV", idGV);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand(sql2, con))
                {
                    cmd.Parameters.AddWithValue("@idTK", idTK);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        // ===== Tạm ngưng/hoạt động giáo viên =====
        //public bool ToggleTrangThaiGiaoVien(int idGiaoVien)
        //{
        //    using (SqlConnection con = GetConnection())
        //    {
        //        con.Open();

        //        string sql = @"UPDATE GIAOVIEN
        //                       SET IS_ACTIVE = CASE WHEN IS_ACTIVE = 1 THEN 0 ELSE 1 END
        //                       WHERE ID_GIAOVIEN = @id";

        //        using (SqlCommand cmd = new SqlCommand(sql, con))
        //        {
        //            cmd.Parameters.AddWithValue("@id", idGiaoVien);
        //            return cmd.ExecuteNonQuery() > 0;
        //        }
        //    }
        //}


    }
}