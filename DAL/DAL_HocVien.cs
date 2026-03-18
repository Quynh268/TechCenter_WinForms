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
    public class DAL_HocVien: DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_HocVien> GetHocVienByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT hv.*, tk.TENDANGNHAP
                                 FROM HOCVIEN hv
                                 LEFT JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN";

            string tableName = "HOCVIEN";
            string orderByColumn = "ID_HOCVIEN";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);
                List<DTO_HocVien> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_HocVien>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách học viên phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable -> DTO
        private List<DTO_HocVien> MapDataTableToList(DataTable dt)
        {
            List<DTO_HocVien> list = new List<DTO_HocVien>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_HocVien
                {
                    ID_HocVien = Convert.ToInt32(row["ID_HOCVIEN"]),
                    ID_TaiKhoan = Convert.ToInt32(row["ID_TAIKHOAN"]),
                    HoTenHV = row["HOTENHV"]?.ToString() ?? "",
                    GioiTinhHV = row["GIOITINHHV"]?.ToString() ?? "",
                    NgaySinhHV = row["NGAYSINHHV"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["NGAYSINHHV"]),
                    DiaChiHV = row["DIACHIHV"]?.ToString() ?? "",

                    // JOIN
                    TaiKhoan = new DTO_TaiKhoan
                    {
                        TenDangNhap = row["TENDANGNHAP"].ToString()
                    }
                });
            }

            return list;
        }

        public List<DTO_HocVien> GetAllHocVien()
        {
            List<DTO_HocVien> list = new List<DTO_HocVien>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = @"SELECT hv.*, tk.TENDANGNHAP
                                    FROM HOCVIEN hv
                                    LEFT JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_HocVien
                            {
                                ID_HocVien = Convert.ToInt32(rd["ID_HOCVIEN"]),
                                ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                HoTenHV = rd["HOTENHV"].ToString(),
                                GioiTinhHV = rd["GIOITINHHV"] != DBNull.Value ? rd["GIOITINHHV"].ToString() : null,
                                NgaySinhHV = rd["NGAYSINHHV"] == DBNull.Value ? (DateTime?)null
                                                                                : Convert.ToDateTime(rd["NGAYSINHHV"]),
                                DiaChiHV = rd["DIACHIHV"] == DBNull.Value ? null : rd["DIACHIHV"].ToString(),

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
                throw new Exception("Lỗi khi lấy danh sách học viên: " + ex.Message);
            }

            return list;
        }

        public DTO_HocVien GetHVByIdHV(long idHV)
        {
            DTO_HocVien hv = null;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT hv.*, tk.EMAIL, tk.TENDANGNHAP, tk.MATKHAUHASH
                                     FROM HOCVIEN hv
                                     JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN
                                     WHERE hv.ID_HOCVIEN = @ID_HOCVIEN";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_HOCVIEN", idHV);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                hv = new DTO_HocVien
                                {
                                    ID_HocVien = Convert.ToInt32(rd["ID_HOCVIEN"]),
                                    ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                    HoTenHV = rd["HOTENHV"].ToString(),
                                    GioiTinhHV = rd["GIOITINHHV"] != DBNull.Value ? rd["GIOITINHHV"].ToString() : null,
                                    NgaySinhHV = rd["NGAYSINHHV"] == DBNull.Value ? (DateTime?)null
                                                                                : Convert.ToDateTime(rd["NGAYSINHHV"]),
                                    DiaChiHV = rd["DIACHIHV"] == DBNull.Value ? null : rd["DIACHIHV"].ToString(),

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
                throw new Exception("Lỗi khi lấy thông tin học viên theo ID: " + ex.Message);
            }
            return hv;
        }

        public DTO_HocVien GetHocVienByEmail(string email)
        {
            DTO_HocVien hv = null;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT hv.ID_HOCVIEN, hv.ID_TAIKHOAN, hv.HOTENHV, hv.GIOITINHHV, hv.NGAYSINHHV,
                                           tk.ID_TAIKHOAN, tk.EMAIL, tk.TENDANGNHAP
                                    FROM HOCVIEN hv
                                    LEFT JOIN TAIKHOAN tk ON tk.ID_TAIKHOAN = hv.ID_TAIKHOAN
                                    WHERE tk.EMAIL = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                hv = new DTO_HocVien
                                {
                                    ID_HocVien = Convert.ToInt32(rd["ID_HOCVIEN"]),
                                    ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                    HoTenHV = rd["HOTENHV"].ToString(),
                                    GioiTinhHV = rd["GIOITINHHV"] == DBNull.Value ? null : rd["GIOITINHHV"].ToString(),
                                    NgaySinhHV = rd["NGAYSINHHV"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NGAYSINHHV"]),

                                    TaiKhoan = new DTO_TaiKhoan
                                    {
                                        ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                        Email = rd["EMAIL"].ToString(),
                                        TenDangNhap = rd["TENDANGNHAP"].ToString()
                                    }
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin học viên: " + ex.Message);
            }

            return hv;
        }

        // Thêm HV mới (PHẢI có ID_TAIKHOAN)
        public bool AddHocVien(DTO_HocVien hv, int idTaiKhoan)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO HOCVIEN (ID_TAIKHOAN, HOTENHV, GIOITINHHV, NGAYSINHHV, DIACHIHV)
                                     VALUES (@ID_TAIKHOAN, @HOTENHV, @GIOITINHHV, @NGAYSINHHV, @DIACHIHV);";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_TAIKHOAN", idTaiKhoan);
                        cmd.Parameters.AddWithValue("@HOTENHV", hv.HoTenHV);
                        cmd.Parameters.AddWithValue("@GIOITINHHV", hv.GioiTinhHV);
                        cmd.Parameters.AddWithValue("@NGAYSINHHV", hv.NgaySinhHV);

                        if (string.IsNullOrWhiteSpace(hv.DiaChiHV))
                            cmd.Parameters.AddWithValue("@DIACHIHV", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@DIACHIHV", hv.DiaChiHV);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm học viên: " + ex.Message);
            }
        }

        public bool UpdateHocVien(DTO_HocVien hv, DTO_TaiKhoan tk)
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
                        string sqlTK = @"UPDATE TAIKHOAN 
                                        SET TENDANGNHAP = @TENDANGNHAP, EMAIL = @EMAIL, IS_ACTIVE = @IS_ACTIVE
                                        WHERE ID_TAIKHOAN = @ID_TAIKHOAN";

                        using (SqlCommand cmd = new SqlCommand(sqlTK, con, tran))
                        {
                            cmd.Parameters.AddWithValue("@TENDANGNHAP", tk.TenDangNhap);
                            cmd.Parameters.AddWithValue("@EMAIL", tk.Email);

                            //if (string.IsNullOrWhiteSpace(tk.SoDienThoai))
                            //    cmd.Parameters.AddWithValue("@SODIENTHOAI", DBNull.Value);
                            //else
                            //    cmd.Parameters.AddWithValue("@SODIENTHOAI", tk.SoDienThoai);

                            cmd.Parameters.AddWithValue("@IS_ACTIVE", tk.Is_Active);
                            cmd.Parameters.AddWithValue("@ID_TAIKHOAN", tk.ID_TaiKhoan);

                            cmd.ExecuteNonQuery();
                        }

                        // UPDATE HOCVIEN
                        string sqlHV = @"UPDATE HOCVIEN
                                        SET HOTENHV = @HOTENHV,
                                            GIOITINHHV = @GIOITINHHV,
                                            NGAYSINHHV = @NGAYSINHHV,
                                            DIACHIHV = @DIACHIHV
                                        WHERE ID_HOCVIEN = @ID_HOCVIEN";

                        using (SqlCommand cmd = new SqlCommand(sqlHV, con, tran))
                        {
                            cmd.Parameters.AddWithValue("@HOTENHV", hv.HoTenHV);
                            cmd.Parameters.AddWithValue("@GIOITINHHV", hv.GioiTinhHV);
                            cmd.Parameters.AddWithValue("@NGAYSINHHV", hv.NgaySinhHV);

                            if (string.IsNullOrWhiteSpace(hv.DiaChiHV))
                                cmd.Parameters.AddWithValue("@DIACHIHV", DBNull.Value);
                            else
                                cmd.Parameters.AddWithValue("@DIACHIHV", hv.DiaChiHV);

                            cmd.Parameters.AddWithValue("@ID_HOCVIEN", hv.ID_HocVien);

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
                throw new Exception("Lỗi khi cập nhật thông tin học viên: " + ex.Message);
            }
        }

        // ===== Ktra có xóa được không
        public bool CanDeleteHocVien(int idHV)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"SELECT COUNT(*) 
                               FROM DANGKYLOP 
                               WHERE ID_HV = @idHV";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@idHV", idHV);
                    int count = (int)cmd.ExecuteScalar();
                    return count == 0;
                }
            }
        }

        public bool DeleteHocVien(int idHV, int idTK)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                // Nếu đang được dùng thì không xóa
                if (!CanDeleteHocVien(idHV))
                    return false;

                // Xóa Học viên -> Xóa Acc
                string sql1 = "DELETE FROM HOCVIEN WHERE ID_HOCVIEN = @idHV";
                string sql2 = "DELETE FROM TAIKHOAN WHERE ID_TAIKHOAN = @idTK";

                using (SqlCommand cmd = new SqlCommand(sql1, con))
                {
                    cmd.Parameters.AddWithValue("@idHV", idHV);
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


    }
}
