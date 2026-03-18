using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class DAL_HoaDon : DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        //DTO_HoaDon dtoHD = new DTO_HoaDon();

        public int ThemHoaDon(string maHoaDon, int idHocVien, int idLopHoc, decimal tongTien, string trangThai, string ghiChu)
        {
            string query = @"INSERT INTO HOADON (MAHOADON, ID_HOCVIEN, ID_LOPHOC, TONGTIEN, TRANGTHAI, GHICHU)
                         OUTPUT INSERTED.IDHOADON
                         VALUES (@MaHD, @Id_HocVien, @Id_LopHoc, @TongTien, @TrangThai, @GhiChu)";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                cmd.Parameters.AddWithValue("@Id_HocVien", idHocVien);
                cmd.Parameters.AddWithValue("@Id_LopHoc", idLopHoc);
                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai ?? "Chưa thanh toán");
                cmd.Parameters.AddWithValue("@GhiChu", ghiChu ?? "");

                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public int CapNhatTrangThai(int idHoaDon, string trangThai)
        {
            string query = @"UPDATE HOADON SET TRANGTHAI = @tt WHERE IDHOADON = @id";

            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                cmd.Parameters.AddWithValue("@tt", trangThai);
                cmd.Parameters.AddWithValue("@id", idHoaDon);

                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable LayDanhSachHoaDon()
        {
            string query = @"SELECT hd.IDHOADON, hd.MAHOADON, hv.HOTENHV, 
                                   hd.TONGTIEN, hd.TRANGTHAI, hd.GHICHU, hd.NGAYTAO
                            FROM HOADON hd
                            JOIN HOCVIEN hv ON hd.ID_HOCVIEN = hv.IDHOCVIEN
                            JOIN LOPHOC lh ON hd.ID_LOPHOC = lh.IDLOPHOC
                            ORDER BY hd.NGAYTAO DESC";

            return ExecuteQuery(query);
        }

        public PaginationResult<DTO_HoaDon> GetBienLaiByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT hd.*, hv.HOTENHV, tk.EMAIL, kh.TENKHOAHOC, dkl.ID_UUDAI, dkl.SOTIENGIAM
                                    FROM HOADON hd
                                    LEFT JOIN HOCVIEN hv ON hv.ID_HOCVIEN = hd.ID_HOCVIEN
                                    LEFT JOIN TAIKHOAN tk ON tk.ID_TAIKHOAN = hv.ID_TAIKHOAN

                                    LEFT JOIN LOPHOC lh ON lh.ID_LOPHOC = hd.ID_LOPHOC
                                    LEFT JOIN KHOAHOC kh ON kh.ID_KHOAHOC = lh.ID_KHOAHOC

                                    LEFT JOIN DANGKYLOP dkl ON dkl.ID_HV = hd.ID_HOCVIEN 
                                                            AND dkl.ID_LOPHOC = hd.ID_LOPHOC";

            string tableName = "HOADON";
            string orderByColumn = "NGAYTAO DESC";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);
                List<DTO_HoaDon> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_HoaDon>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách biên lai phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable -> DTO
        private List<DTO_HoaDon> MapDataTableToList(DataTable dt)
        {
            List<DTO_HoaDon> list = new List<DTO_HoaDon>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_HoaDon
                {
                    IdHoaDon = Convert.ToInt32(row["IDHOADON"]),
                    MaHoaDon = row["MAHOADON"]?.ToString(),

                    IdHocVien = Convert.ToInt32(row["ID_HOCVIEN"]),
                    Id_LopHoc = Convert.ToInt32(row["ID_LOPHOC"]),

                    NgayTao = row["NGAYTAO"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["NGAYTAO"]),

                    TongTien = row["TONGTIEN"] == DBNull.Value ? 0 : Convert.ToDecimal(row["TONGTIEN"]),

                    TrangThai = row["TRANGTHAI"]?.ToString() ?? "",
                    GhiChu = row["GHICHU"]?.ToString() ?? "",

                    // JOIN DATA
                    TenHocVien = row.Table.Columns.Contains("HOTENHV") ? row["HOTENHV"].ToString() : "",
                    TenKhoaHoc = row.Table.Columns.Contains("TENKHOAHOC") ? row["TENKHOAHOC"].ToString() : "",

                    IdUuDai = row["ID_UUDAI"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["ID_UUDAI"]),
                    SoTienGiam = row["SOTIENGIAM"] == DBNull.Value ? 0 : Convert.ToDecimal(row["SOTIENGIAM"]),

                    TaiKhoan = new DTO_TaiKhoan
                    {
                        Email = row["EMAIL"].ToString()
                    }
                });
            }

            return list;
        }

        public List<DTO_HoaDon> GetAllBienLai()
        {
            List<DTO_HoaDon> list = new List<DTO_HoaDon>();

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    string query = @"SELECT hd.*, hv.HOTENHV, dkl.ID_UUDAI, kh.TENKHOAHOC, tk.EMAIL, dkl.SOTIENGIAM
                                    FROM HOADON hd
                                    LEFT JOIN HOCVIEN hv ON hv.ID_HOCVIEN = hd.ID_HOCVIEN
                                    LEFT JOIN DANGKYLOP dkl ON dkl.ID_HV = hd.ID_HOCVIEN
                                    LEFT JOIN LOPHOC lh ON lh.ID_LOPHOC = hd.ID_LOPHOC
                                    LEFT JOIN KHOAHOC kh ON kh.ID_KHOAHOC = lh.ID_KHOAHOC
                                    LEFT JOIN TAIKHOAN tk ON tk.ID_TAIKHOAN = hv.ID_TAIKHOAN";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(new DTO_HoaDon
                            {
                                IdHoaDon = Convert.ToInt32(rd["IDHOADON"]),
                                MaHoaDon = rd["MAHOADON"] != DBNull.Value ? rd["MAHOADON"].ToString() : null,
                                IdHocVien = Convert.ToInt32(rd["ID_HOCVIEN"]),
                                Id_LopHoc = Convert.ToInt32(rd["ID_LOPHOC"]),
                                NgayTao = rd["NGAYTAO"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NGAYTAO"]),
                                TongTien = Convert.ToInt32(rd["TONGTIEN"]),
                                TrangThai = rd["TRANGTHAI"] == DBNull.Value ? null : rd["TRANGTHAI"].ToString(),
                                GhiChu = rd["GHICHU"] == DBNull.Value ? null : rd["GHICHU"].ToString(),

                                TenHocVien = rd["HOTENHV"] == DBNull.Value ? null : rd["HOTENHV"].ToString(),
                                TenKhoaHoc = rd["TENKHOAHOC"] == DBNull.Value ? null : rd["TENKHOAHOC"].ToString(),
                                IdUuDai = rd["ID_UUDAI"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["ID_UUDAI"]),
                                SoTienGiam = rd["SOTIENGIAM"] == DBNull.Value ? 0 : Convert.ToDecimal(rd["SOTIENGIAM"]),
                                TaiKhoan = new DTO_TaiKhoan
                                {
                                    Email = rd["EMAIL"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách hóa đơn: " + ex.Message);
            }

            return list;
        }

        public string GetTrangThai(int idHoaDon)
        {
            string q = "SELECT TRANGTHAI FROM HOADON WHERE IDHOADON = @id";

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@id", idHoaDon);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }
    }
}
