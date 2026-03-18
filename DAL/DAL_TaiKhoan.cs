using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_TaiKhoan: DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_TaiKhoan> GetTaiKhoanByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT *FROM TAIKHOAN";

            string tableName = "TAIKHOAN";
            string orderByColumn = "ID_TAIKHOAN DESC";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);

                List<DTO_TaiKhoan> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_TaiKhoan>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách tài khoản phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable → DTO
        private List<DTO_TaiKhoan> MapDataTableToList(DataTable dt)
        {
            List<DTO_TaiKhoan> list = new List<DTO_TaiKhoan>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_TaiKhoan
                {
                    ID_TaiKhoan = Convert.ToInt32(row["ID_TAIKHOAN"]),
                    ID_VaiTro = Convert.ToInt32(row["ID_VAITRO"]),
                    TenDangNhap = row["TENDANGNHAP"].ToString(),
                    MatKhauHash = row["MATKHAUHASH"].ToString(),
                    Email = row["EMAIL"].ToString(),
                    NgayTao = Convert.ToDateTime(row["NGAYTAO"]),
                    Is_Active = row["IS_ACTIVE"] != DBNull.Value && Convert.ToBoolean(row["IS_ACTIVE"])
                });
            }

            return list;
        }

        // ===== Tạm ngưng/hoạt động tài khoản =====
        public bool ToggleTrangThaiTaiKhoan(int idTaiKhoan)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"UPDATE TAIKHOAN
                               SET IS_ACTIVE = CASE WHEN IS_ACTIVE = 1 THEN 0 ELSE 1 END
                               WHERE ID_TAIKHOAN = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idTaiKhoan);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DTO_TaiKhoan GetAccountByLogin(string username, string password)
        {
            try
            {
                using (SqlConnection con = GetConnection()) // Lấy connection từ DataProvider
                {
                    con.Open();

                    string sql = @"SELECT TOP 1 * FROM TAIKHOAN
                           WHERE TENDANGNHAP = @username
                           AND MATKHAUHASH = @password";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                return new DTO_TaiKhoan
                                {
                                    ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                    ID_VaiTro = Convert.ToInt32(rd["ID_VAITRO"]),
                                    TenDangNhap = rd["TENDANGNHAP"].ToString(),
                                    MatKhauHash = rd["MATKHAUHASH"].ToString(),
                                    Email = rd["EMAIL"].ToString(),
                                    //SoDienThoai = rd["SODIENTHOAI"].ToString(),
                                    NgayTao = Convert.ToDateTime(rd["NGAYTAO"]),
                                    Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra đăng nhập: " + ex.Message);
            }

            return null;
        }

        public string GetRoleByID(int idVaiTro)
        {
            string role = "";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                string sql = "SELECT TENVAITRO FROM VAITRO WHERE ID_VAITRO = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idVaiTro);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                            role = rd["TENVAITRO"].ToString();
                    }
                }
            }

            return role;
        }

        public List<DTO_TaiKhoan> GetAllAccounts()
        {
            List<DTO_TaiKhoan> list = new List<DTO_TaiKhoan>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM TAIKHOAN";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new DTO_TaiKhoan
                        {
                            ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                            ID_VaiTro = Convert.ToInt32(rd["ID_VAITRO"]),
                            TenDangNhap = rd["TENDANGNHAP"].ToString(),
                            MatKhauHash = rd["MATKHAUHASH"].ToString(),
                            Email = rd["EMAIL"].ToString(),
                            //SoDienThoai = rd["SODIENTHOAI"].ToString(),
                            NgayTao = Convert.ToDateTime(rd["NGAYTAO"]),
                            Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"])
                        });
                    }
                }
            }

            return list;
        }

        public List<DTO_TaiKhoan> GetAllAccountsIsActive()
        {
            List<DTO_TaiKhoan> list = new List<DTO_TaiKhoan>();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                string sql = "SELECT * FROM TAIKHOAN WHERE Is_Active = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new DTO_TaiKhoan
                        {
                            ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                            ID_VaiTro = Convert.ToInt32(rd["ID_VAITRO"]),
                            TenDangNhap = rd["TENDANGNHAP"].ToString(),
                            MatKhauHash = rd["MATKHAUHASH"].ToString(),
                            Email = rd["EMAIL"].ToString(),
                            NgayTao = Convert.ToDateTime(rd["NGAYTAO"]),
                            Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"])
                        });
                    }
                }
            }

            return list;
        }

        public List<DTO_TaiKhoan> GetAccountsByFilter(int? idVaiTro = null, bool? isActive = null)
        {
            List<DTO_TaiKhoan> list = new List<DTO_TaiKhoan>();

            string sql = "SELECT * FROM TAIKHOAN WHERE 1=1";
            if (idVaiTro.HasValue)
                sql += " AND ID_VAITRO = @idVaiTro";
            if (isActive.HasValue)
                sql += " AND IS_ACTIVE = @isActive";

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (idVaiTro.HasValue)
                        cmd.Parameters.AddWithValue("@idVaiTro", idVaiTro.Value);
                    if (isActive.HasValue)
                        cmd.Parameters.AddWithValue("@isActive", isActive.Value);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_TaiKhoan
                            {
                                ID_TaiKhoan = Convert.ToInt32(rd["ID_TAIKHOAN"]),
                                ID_VaiTro = Convert.ToInt32(rd["ID_VAITRO"]),
                                TenDangNhap = rd["TENDANGNHAP"].ToString(),
                                MatKhauHash = rd["MATKHAUHASH"].ToString(),
                                Email = rd["EMAIL"].ToString(),
                                //SoDienThoai = rd["SODIENTHOAI"].ToString(),
                                NgayTao = Convert.ToDateTime(rd["NGAYTAO"]),
                                Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public string GenerateUsername(string fullName, long idVaiTro, long idTaiKhoan)
        {
            // Bỏ dấu tiếng Việt
            string normalized = fullName.ToLower()
                .Replace("đ", "d")
                .Normalize(System.Text.NormalizationForm.FormD);

            var sb = new StringBuilder();

            foreach (char c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    if (char.IsLetterOrDigit(c))
                        sb.Append(c);
                }
            }

            string slug = sb.ToString();

            return $"{slug}{idVaiTro}{idTaiKhoan}";
        }

        public void UpdateUsername(int idTaiKhoan, string username)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"UPDATE TAIKHOAN SET TENDANGNHAP = @u WHERE ID_TAIKHOAN = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@id", idTaiKhoan);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int CreateTaiKhoan(DTO_TaiKhoan tk)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    //if (!string.IsNullOrWhiteSpace(tk.SoDienThoai))
                    //{
                    //    if (PhoneExists(tk.SoDienThoai))
                    //        throw new Exception("Số điện thoại đã được sử dụng.");
                    //}
                    if (!string.IsNullOrWhiteSpace(tk.Email))
                    {
                        if (EmailExists(tk.Email))
                            throw new Exception("Email đã được sử dụng.");
                    }

                    // Gắn tạm username
                    string tempUsername = Guid.NewGuid().ToString("N").Substring(0, 12);

                    string sql = @"INSERT INTO TAIKHOAN (ID_VAITRO, TENDANGNHAP, MATKHAUHASH, EMAIL, NGAYTAO, IS_ACTIVE)
                                   VALUES (@ID_VAITRO, '', @MATKHAUHASH, @EMAIL, GETDATE(), 1);
                                   SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int idTK;

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_VAITRO", tk.ID_VaiTro);
                        cmd.Parameters.AddWithValue("@MATKHAUHASH", tk.MatKhauHash);
                        cmd.Parameters.AddWithValue("@EMAIL", tk.Email);

                        //if (string.IsNullOrWhiteSpace(tk.SoDienThoai))
                        //    cmd.Parameters.Add("@SODIENTHOAI", SqlDbType.VarChar).Value = DBNull.Value;
                        //else
                        //    cmd.Parameters.Add("@SODIENTHOAI", SqlDbType.VarChar).Value = tk.SoDienThoai;

                        idTK = (int)cmd.ExecuteScalar();
                    }

                    // Tạo username thật sau khi có ID_TAIKHOAN
                    string username = GenerateUsername(tk.TenDangNhap, tk.ID_VaiTro, idTK);

                    UpdateUsername(idTK, username);

                    return idTK;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo tài khoản: " + ex.Message);
            }
        }

        // Check trùng Email
        public bool EmailExists(string email)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM TAIKHOAN WHERE EMAIL = @email";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

    }
}
