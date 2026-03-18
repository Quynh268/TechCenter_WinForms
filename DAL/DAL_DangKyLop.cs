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
    public class DAL_DangKyLop : DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_DangKy> GetDangKyByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT dk.*, kh.TENKHOAHOC, hv.HOTENHV, tk.Email
                                FROM DANGKYLOP dk
                                LEFT JOIN LOPHOC lh ON dk.ID_LOPHOC = lh.ID_LOPHOC
                                LEFT JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC
                                LEFT JOIN HOCVIEN hv ON dk.ID_HV = hv.ID_HOCVIEN
                                LEFT JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN";

            string tableName = "DANGKYLOP";
            string orderByColumn = "ID_DANGKY DESC";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);

                List<DTO_DangKy> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_DangKy>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đăng ký phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable → DTO
        private List<DTO_DangKy> MapDataTableToList(DataTable dt)
        {
            List<DTO_DangKy> list = new List<DTO_DangKy>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_DangKy
                {
                    Id_DangKy = Convert.ToInt32(row["ID_DANGKY"]),
                    Id_LopHoc = Convert.ToInt32(row["ID_LOPHOC"]),
                    Id_HocVien = Convert.ToInt32(row["ID_HV"]),
                    Id_UuDai = row["ID_UUDAI"] == DBNull.Value ? 0 : Convert.ToInt32(row["ID_UUDAI"]),
                    NgayDangKy = Convert.ToDateTime(row["NGAYDANGKY"]),
                    SoTienGiam = Convert.ToDecimal(row["SOTIENGIAM"]),
                    TongTien = Convert.ToDecimal(row["TONGTIEN"]),

                    TenKhoaHoc = row["TENKHOAHOC"].ToString(),
                    HoTenHV = row["HOTENHV"].ToString(),
                    Email = row["Email"].ToString()
                });
            }

            return list;
        }

        public List<DTO_DangKy> GetAllDangKy()
        {
            string query = @"SELECT dk.*, kh.TENKHOAHOC, hv.HOTENHV, tk.Email
                            FROM DANGKYLOP dk
                            LEFT JOIN LOPHOC lh ON dk.ID_LOPHOC = lh.ID_LOPHOC
                            LEFT JOIN KHOAHOC kh ON lh.ID_KHOAHOC = kh.ID_KHOAHOC
                            LEFT JOIN HOCVIEN hv ON dk.ID_HV = hv.ID_HOCVIEN
                            LEFT JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN
                            ORDER BY dk.ID_DANGKY DESC";

            try
            {
                DataTable dt = _helper.ExecuteQuery(query);
                return MapDataTableToList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy toàn bộ danh sách đăng ký: " + ex.Message);
            }
        }

        public DTO_DangKy GetDKByIdDK(long idDK)
        {
            string query = @"SELECT dk.*, hv.HOTENHV, tk.Email
                            FROM DANGKYLOP dk
                            LEFT JOIN HOCVIEN hv ON dk.ID_HV = hv.ID_HOCVIEN
                            LEFT JOIN TAIKHOAN tk ON hv.ID_TAIKHOAN = tk.ID_TAIKHOAN
                            WHERE dk.ID_DANGKY = @id";

            try
            {
                DataTable dt = _helper.ExecuteQuery(query, new System.Data.SqlClient.SqlParameter("@id", idDK));

                if (dt.Rows.Count == 0)
                    return null;

                return MapDataTableToList(dt).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy đăng ký theo ID_DANGKY: " + ex.Message);
            }
        }

        // DAL_DangKyLop.cs
        public int ThemDangKy(DTO_DangKy dto)
        {
            string query = @"INSERT INTO DANGKYLOP(ID_LOPHOC, ID_HV, ID_UUDAI, NGAYDANGKY, SOTIENGIAM, TONGTIEN)
                     OUTPUT INSERTED.ID_DANGKY
                     VALUES (@lop, @hv, @u, GETDATE(), @giam, @tong)";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@lop", dto.Id_LopHoc);
                cmd.Parameters.AddWithValue("@hv", dto.Id_HocVien);

                // Nếu Id_UuDai <= 0 thì truyền DBNull.Value
                if (dto.Id_UuDai <= 0)
                    cmd.Parameters.AddWithValue("@u", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@u", dto.Id_UuDai);

                cmd.Parameters.AddWithValue("@giam", dto.SoTienGiam);
                cmd.Parameters.AddWithValue("@tong", dto.TongTien);

                con.Open();
                return (int)cmd.ExecuteScalar();   // trả ID_DANGKY
            }
        }

        public int? GetUuDai(int idHocVien, int idLop)
        {
            string q = @"SELECT TOP 1 ID_UUDAI 
                        FROM DANGKYLOP
                        WHERE ID_HV = @hv AND ID_LOPHOC = @lop
                        ORDER BY ID_DANGKY DESC";

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(q, con);

            cmd.Parameters.AddWithValue("@hv", idHocVien);
            cmd.Parameters.AddWithValue("@lop", idLop);

            con.Open();
            object result = cmd.ExecuteScalar();

            return result == null || result == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(result);
        }

        public bool DaDangKy(int idHV, int idLop)
        {
            string q = @"SELECT COUNT(*) 
                 FROM DANGKYLOP 
                 WHERE ID_LOPHOC = @lop AND ID_HV = @hv";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(q, con))
            {
                cmd.Parameters.AddWithValue("@lop", idLop);
                cmd.Parameters.AddWithValue("@hv", idHV);

                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public int ThemDangKy_HoaDon(int idHV, int idLop, int? idUuDai, decimal soTienGiam, decimal tongTien)
        {
            string query = @"INSERT INTO DANGKYLOP (ID_LOPHOC, ID_HV, ID_UUDAI, NGAYDANGKY, SOTIENGIAM, TONGTIEN)
                             VALUES (@idLop, @idHV, @idUD, GETDATE(), @giam, @tong)";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@idLop", idLop);
                cmd.Parameters.AddWithValue("@idHV", idHV);
                cmd.Parameters.AddWithValue("@idUD", (object?)idUuDai ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@giam", soTienGiam);
                cmd.Parameters.AddWithValue("@tong", tongTien);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public bool CancelDangKy(long idDangKy)
        {
            string query = @"DELETE FROM DANGKYLOP WHERE ID_DANGKY = @id";

            try
            {
                int rows = _helper.ExecuteNonQuery(
                    query,
                    new System.Data.SqlClient.SqlParameter("@id", idDangKy)
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi hủy đăng ký: " + ex.Message);
            }
        }

        public bool UpdateDangKy(DTO_DangKy dto)
        {
            string query = @"UPDATE DANGKYLOP
                            SET ID_LOPHOC = @lop, ID_HOCVIEN = @hv, ID_UUDAI = @uudai,
                                NGAYDANGKY = @ngay, SOTIENGIAM = @giam, TONGTIEN = @tong
                            WHERE ID_DANGKY = @id";

            try
            {
                int rows = _helper.ExecuteNonQuery(
                    query,
                    new System.Data.SqlClient.SqlParameter("@lop", dto.Id_LopHoc),
                    new System.Data.SqlClient.SqlParameter("@hv", dto.Id_HocVien),
                    new System.Data.SqlClient.SqlParameter("@uudai", dto.Id_UuDai),
                    new System.Data.SqlClient.SqlParameter("@ngay", dto.NgayDangKy),
                    new System.Data.SqlClient.SqlParameter("@giam", dto.SoTienGiam),
                    new System.Data.SqlClient.SqlParameter("@tong", dto.TongTien),
                    new System.Data.SqlClient.SqlParameter("@id", dto.Id_DangKy)
                );

                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật đăng ký lớp: " + ex.Message);
            }
        }

    }
}
