using DTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_LopHoc : DataProvider
    {
        private readonly DAL_Helper _helper = new DAL_Helper();
        private readonly DAL_LichHoc dalLich = new DAL_LichHoc();

        public PaginationResult<DTO_LopHoc> GetLopHocByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT lh.*, kh.TENKHOAHOC
                                FROM LOPHOC lh
                                JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC";

            string orderByColumn = "ID_LOPHOC";

            try
            {
                int totalRecords = _helper.GetTotalRecords("LOPHOC");
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);

                return new PaginationResult<DTO_LopHoc>
                {
                    List = MapDataTableToList(dt),
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách lớp học phân trang: " + ex.Message);
            }
        }

        // Map DataTable -> DTO
        private List<DTO_LopHoc> MapDataTableToList(DataTable dt)
        {
            List<DTO_LopHoc> list = new List<DTO_LopHoc>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_LopHoc
                {
                    Id_LopHoc = Convert.ToInt32(row["ID_LOPHOC"]),
                    Id_KhoaHoc = Convert.ToInt32(row["ID_KHOAHOC"]),
                    SiSoToiDa = Convert.ToInt32(row["SISOTOIDA"]),
                    SiSoHienTai = Convert.ToInt32(row["SISOHIENTAI"]),
                    NgayKhaiGiang = Convert.ToDateTime(row["NGAYKHAIGIANG"]),
                    NgayBatDau = Convert.ToDateTime(row["NGAYBATDAU"]),
                    NgayKetThuc = Convert.ToDateTime(row["NGAYKETTHUC"]),

                    TenKhoaHoc = row["TENKHOAHOC"].ToString(),
                });
            }

            return list;
        }

        public List<DTO_LopHoc> GetAllLopHoc()
        {
            List<DTO_LopHoc> list = new List<DTO_LopHoc>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = @"SELECT lh.*, kh.TENKHOAHOC
                                    FROM LOPHOC lh
                                    JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_LopHoc
                            {
                                Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                Id_KhoaHoc = Convert.ToInt32(rd["ID_KHOAHOC"]),
                                SiSoToiDa = Convert.ToInt32(rd["SISOTOIDA"]),
                                SiSoHienTai = Convert.ToInt32(rd["SISOHIENTAI"]),
                                NgayKhaiGiang = Convert.ToDateTime(rd["NGAYKHAIGIANG"]),
                                NgayBatDau = Convert.ToDateTime(rd["NGAYBATDAU"]),
                                NgayKetThuc = Convert.ToDateTime(rd["NGAYKETTHUC"]),
                                TenKhoaHoc = rd["TENKHOAHOC"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách lớp học: " + ex.Message);
            }

            return list;
        }

        public List<DTO_LopHoc> GetLopHocTheoKhoaHoc(int idKhoaHoc)
        {
            string query = @"SELECT lh.*, kh.TENKHOAHOC, gv.HOTENGV, tk.EMAIL
                            FROM LOPHOC lh
                            INNER JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC
                            LEFT JOIN PHANCONG pc ON pc.ID_LOPHOC = lh.ID_LOPHOC
                            LEFT JOIN GIAOVIEN gv ON gv.ID_GIAOVIEN = pc.ID_GIAOVIEN
                            LEFT JOIN TAIKHOAN tk ON tk.ID_TAIKHOAN = gv.ID_TAIKHOAN
                            WHERE lh.ID_KHOAHOC = @idKhoaHoc
                                  AND lh.NGAYKHAIGIANG >= DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
                                  AND lh.SISOHIENTAI < lh.SISOTOIDA
                            ORDER BY lh.NGAYBATDAU ASC";

            var list = new List<DTO_LopHoc>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idKhoaHoc", idKhoaHoc);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_LopHoc
                            {
                                Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                Id_KhoaHoc = Convert.ToInt32(rd["ID_KHOAHOC"]),
                                SiSoToiDa = Convert.ToInt32(rd["SISOTOIDA"]),
                                SiSoHienTai = Convert.ToInt32(rd["SISOHIENTAI"]),
                                NgayKhaiGiang = Convert.ToDateTime(rd["NGAYKHAIGIANG"]),
                                NgayBatDau = Convert.ToDateTime(rd["NGAYBATDAU"]),
                                NgayKetThuc = Convert.ToDateTime(rd["NGAYKETTHUC"]),

                                HoTenGiaoVienChinh = rd["HOTENGV"]?.ToString(),
                                EmailGiaoVienChinh = rd["EMAIL"]?.ToString(),
                                TenKhoaHoc = rd["TENKHOAHOC"].ToString(),
                            });
                        }
                    }
                }
            }
            return list;
        }

        public DTO_LopHoc GetLHByIdLH(long idLH)
        {
            DTO_LopHoc lh = null;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT lh.*, kh.TENKHOAHOC
                                    FROM LOPHOC lh
                                    JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC
                                    WHERE lh.ID_LOPHOC = @ID_LOPHOC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_LOPHOC", idLH);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                lh = new DTO_LopHoc
                                {
                                    Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                    Id_KhoaHoc = Convert.ToInt32(rd["ID_KHOAHOC"]),
                                    SiSoToiDa = Convert.ToInt32(rd["SISOTOIDA"]),
                                    SiSoHienTai = Convert.ToInt32(rd["SISOHIENTAI"]),
                                    NgayKhaiGiang = Convert.ToDateTime(rd["NGAYKHAIGIANG"]),
                                    NgayBatDau = Convert.ToDateTime(rd["NGAYBATDAU"]),
                                    NgayKetThuc = Convert.ToDateTime(rd["NGAYKETTHUC"]),
                                    
                                    TenKhoaHoc = rd["TENKHOAHOC"].ToString(),
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin lớp học theo ID: " + ex.Message);
            }

            return lh;
        }

        public int InsertLopHoc(SqlConnection con, SqlTransaction tran, DTO_LopHoc lh)
        {
            string sql = @"INSERT INTO LOPHOC (ID_KHOAHOC, SISOTOIDA, SISOHIENTAI, NGAYKHAIGIANG, NGAYBATDAU, NGAYKETTHUC)
                   VALUES (@ID_KHOAHOC, @SISOTOIDA, @SISOHIENTAI, @NGAYKHAIGIANG, @NGAYBATDAU, @NGAYKETTHUC);
                   SELECT SCOPE_IDENTITY();";

            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddWithValue("@ID_KHOAHOC", lh.Id_KhoaHoc);
                cmd.Parameters.AddWithValue("@SISOTOIDA", lh.SiSoToiDa);
                cmd.Parameters.AddWithValue("@SISOHIENTAI", lh.SiSoHienTai);
                cmd.Parameters.AddWithValue("@NGAYKHAIGIANG", lh.NgayKhaiGiang);
                cmd.Parameters.AddWithValue("@NGAYBATDAU", lh.NgayBatDau);
                cmd.Parameters.AddWithValue("@NGAYKETTHUC", lh.NgayKetThuc);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool UpdateLopHoc(DTO_LopHoc lh, int idGiaoVienMoi)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // UPDATE Bảng LOPHOP
                    string sqlLop = @"UPDATE LOPHOC
                                      SET SISOTOIDA = @SISOTOIDA, NGAYKETTHUC = @NGAYKETTHUC
                                      WHERE ID_LOPHOC = @ID_LOPHOC";

                    using (SqlCommand cmd = new SqlCommand(sqlLop, con, tran))
                    {
                        cmd.Parameters.AddWithValue("@SISOTOIDA", lh.SiSoToiDa);
                        cmd.Parameters.AddWithValue("@NGAYKETTHUC", lh.NgayKetThuc);
                        cmd.Parameters.AddWithValue("@ID_LOPHOC", lh.Id_LopHoc);
                        cmd.ExecuteNonQuery();
                    }

                    // UPDATE Bảng PHANCONG (Đổi giáo viên chính)
                    string sqlPC = @"UPDATE PHANCONG 
                                     SET ID_GIAOVIEN = @ID_GV, NGAYPHANCONG = GETDATE()
                                     WHERE ID_LOPHOC = @ID_LOPHOC";

                    using (SqlCommand cmd = new SqlCommand(sqlPC, con, tran))
                    {
                        cmd.Parameters.AddWithValue("@ID_GV", idGiaoVienMoi);
                        cmd.Parameters.AddWithValue("@ID_LOPHOC", lh.Id_LopHoc);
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

        // ===== Ktra có xóa được không
        public bool CanDeleteLopHoc(int idLH)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"SELECT COUNT(*) 
                               FROM DANGKYLOP 
                               WHERE ID_LOPHOC = @idLH";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@idLH", idLH);
                    int count = (int)cmd.ExecuteScalar();
                    return count == 0;
                }
            }
        }

        public bool DeleteLopHoc(int idLH)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // Không cho xóa nếu có học viên đăng ký
                    if (!CanDeleteLopHoc(idLH))
                        return false;

                    // XÓA CHI TIẾT LỊCH HỌC
                    using (SqlCommand cmd = new SqlCommand(@"
                            DELETE LHCT
                            FROM LICHHOC_CHITIET LHCT
                            JOIN LICHHOC LH ON LHCT.ID_LICHHOC = LH.ID_LICHHOC
                            WHERE LH.ID_LOPHOC = @idLH", con, tran))
                    {
                        cmd.Parameters.AddWithValue("@idLH", idLH);
                        cmd.ExecuteNonQuery();
                    }

                    // XÓA LICHHOC
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM LICHHOC WHERE ID_LOPHOC = @idLH",
                        con, tran))
                    {
                        cmd.Parameters.AddWithValue("@idLH", idLH);
                        cmd.ExecuteNonQuery();
                    }

                    // XÓA PHANCONG
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM PHANCONG WHERE ID_LOPHOC = @idLH",
                        con, tran))
                    {
                        cmd.Parameters.AddWithValue("@idLH", idLH);
                        cmd.ExecuteNonQuery();
                    }

                    // XÓA LOPHOC
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM LOPHOC WHERE ID_LOPHOC = @idLH",
                        con, tran))
                    {
                        cmd.Parameters.AddWithValue("@idLH", idLH);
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

        public int TangSiSo(int idLop)
        {
            string q = "UPDATE LOPHOC SET SISOHIENTAI = SISOHIENTAI + 1 WHERE ID_LOPHOC = @id";
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@id", idLop);
            con.Open();
            return cmd.ExecuteNonQuery();
        }

    }
}
