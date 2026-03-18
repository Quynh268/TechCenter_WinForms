using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using DTO;
using System.Reflection.PortableExecutable;

namespace DAL
{
    public class DAL_KhoaHoc: DataProvider
    {
        List<DTO_KhoaHoc> dtoKH = new List<DTO_KhoaHoc>();
        DAL_CapDoKhoaHoc dalTag = new DAL_CapDoKhoaHoc();
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_KhoaHoc> GetKhoaHocByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT kh.*, tg.TenCapDo, tg.MauSac, kn.TENLOAIKYNANG
                             FROM KHOAHOC kh
                             LEFT JOIN CAPDOKHOAHOC tg ON kh.IDCAPDOKHOAHOC = tg.ID
                             LEFT JOIN LOAIKYNANG kn ON kh.ID_LOAIKYNANG = kn.ID_LOAIKYNANG";

            string tableName = "KHOAHOC";
            string orderByColumn = "kh.ID_KHOAHOC";

            try
            {
                // Lấy Tổng số bản ghi (Hàm GetTotalRecords từ DAL_Helper)
                int totalRecords = _helper.GetTotalRecords(tableName);

                // Lấy Dữ liệu trang hiện tại (Dùng hàm phân trang chung)
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);

                // Ánh xạ DataTable sang List<DTO_KhoaHoc>
                List<DTO_KhoaHoc> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_KhoaHoc>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách khóa học phân trang: " + ex.Message);
            }
        }

        // [HÀM BẮT BUỘC]: Hàm ánh xạ từ DataTable sang List<DTO>
        private List<DTO_KhoaHoc> MapDataTableToList(DataTable dt)
        {
            List<DTO_KhoaHoc> list = new List<DTO_KhoaHoc>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_KhoaHoc
                {
                    // Ánh xạ các trường từ DataRow sang DTO_KhoaHoc
                    Id_KhoaHoc = Convert.ToInt32(row["ID_KHOAHOC"]),
                    TenKhoaHoc = row["TENKHOAHOC"]?.ToString() ?? string.Empty,
                    HocPhi = Convert.ToDecimal(row["HOCPHI"]),
                    AnhDaiDien = row["ANHDAIDIEN"]?.ToString(),
                    MoTaKH = row["MOTAKH"]?.ToString(),
                    DiemDanhGia = Convert.ToDecimal(row["DIEMDANHGIA"]),
                    IdCapDoKhoaHoc = Convert.ToInt32(row["IDCAPDOKHOAHOC"]),
                    Id_LoaiKyNang = Convert.ToInt32(row["ID_LOAIKYNANG"]),

                    // Các trường từ bảng JOIN
                    TenCapDo = row["TenCapDo"]?.ToString() ?? "N/A",
                    MauSacCapDo = row["MauSac"]?.ToString() ?? "black",
                    TenLoaiKyNang = row["TENLOAIKYNANG"]?.ToString() ?? "N/A"
                });
            }
            return list;
        }

        public List<DTO_KhoaHoc> GetAllKhoaHoc()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT kh.*, tg.TenCapDo, tg.MauSac, kn.TENLOAIKYNANG
                                 FROM KHOAHOC kh
                                 LEFT JOIN CAPDOKHOAHOC tg ON kh.IDCAPDOKHOAHOC = tg.ID
                                 LEFT JOIN LOAIKYNANG kn ON kh.ID_LOAIKYNANG = kn.ID_LOAIKYNANG";

                    using (SqlCommand cmd = new SqlCommand(query, con))

                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        while (read.Read())
                        {
                            string mauSac = read["MauSac"] == DBNull.Value ? "Không xác định" : read["MauSac"].ToString();

                            string tenTag = read["TenCapDo"] == DBNull.Value ? "Không xác định" : read["TenCapDo"].ToString();

                            string tenLoaiKyNang = read["TENLOAIKYNANG"] == DBNull.Value ? "Không xác định" : read["TENLOAIKYNANG"].ToString();

                            DTO_KhoaHoc kh = new DTO_KhoaHoc()
                            {
                                Id_KhoaHoc = read["ID_KHOAHOC"] != DBNull.Value ? Convert.ToInt32(read["ID_KHOAHOC"]) : 0,
                                TenKhoaHoc = read["TENKHOAHOC"]?.ToString() ?? string.Empty,
                                HocPhi = read["HOCPHI"] != DBNull.Value ? Convert.ToDecimal(read["HOCPHI"]) : 0,
                                AnhDaiDien = read["ANHDAIDIEN"]?.ToString() ?? string.Empty,
                                IdCapDoKhoaHoc = read["IDCAPDOKHOAHOC"] != DBNull.Value ? Convert.ToInt32(read["IDCAPDOKHOAHOC"]) : 0,
                                Id_LoaiKyNang = read["ID_LOAIKYNANG"] != DBNull.Value ? Convert.ToInt32(read["ID_LOAIKYNANG"]) : 0,
                                MoTaKH = read["MOTAKH"]?.ToString() ?? string.Empty,
                                KetQuaDatDuoc = read["KETQUADATDUOC"]?.ToString() ?? string.Empty,
                                NoiDungKhoaHoc = read["NOIDUNGKHOAHOC"]?.ToString() ?? string.Empty,
                                DiemDanhGia = read["DIEMDANHGIA"] != DBNull.Value ? Convert.ToDecimal(read["DIEMDANHGIA"]) : 0,
                                TenCapDo = read["TenCapDo"]?.ToString() ?? "Không xác định",
                                MauSacCapDo = read["MauSac"]?.ToString() ?? "Không xác định",
                                TenLoaiKyNang = read["TenLoaiKyNang"]?.ToString() ?? "Không xác định"
                            };

                            dtoKH.Add(kh);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách khóa học: " + ex.Message);
            }

            return dtoKH;
        }

        public bool AddKhoaHoc(DTO_KhoaHoc kh)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO KHOAHOC (TENKHOAHOC, HOCPHI, ANHDAIDIEN, IDCAPDOKHOAHOC,
                                        ID_LOAIKYNANG, MOTAKH, KETQUADATDUOC, NOIDUNGKHOAHOC, DIEMDANHGIA)
                                     VALUES (@TENKHOAHOC, @HOCPHI, @ANHDAIDIEN, @IDCAPDOKHOAHOC,
                                        @ID_LOAIKYNANG, @MOTAKH, @KETQUADATDUOC, @NOIDUNGKHOAHOC, @DIEMDANHGIA);";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@TENKHOAHOC", kh.TenKhoaHoc);
                        cmd.Parameters.AddWithValue("@HOCPHI", kh.HocPhi);
                        cmd.Parameters.AddWithValue("@ANHDAIDIEN", string.IsNullOrWhiteSpace(kh.AnhDaiDien) ? (object)DBNull.Value : kh.AnhDaiDien);
                        cmd.Parameters.AddWithValue("@MOTAKH", string.IsNullOrWhiteSpace(kh.MoTaKH) ? (object)DBNull.Value : kh.MoTaKH);
                        cmd.Parameters.AddWithValue("@KETQUADATDUOC", string.IsNullOrWhiteSpace(kh.KetQuaDatDuoc) ? (object)DBNull.Value : kh.KetQuaDatDuoc);
                        cmd.Parameters.AddWithValue("@NOIDUNGKHOAHOC", string.IsNullOrWhiteSpace(kh.NoiDungKhoaHoc) ? (object)DBNull.Value : kh.NoiDungKhoaHoc);
                        cmd.Parameters.AddWithValue("@DIEMDANHGIA", 0); // Mặc định 0 sao

                        // Bắt buộc có Id_Tag và Id_LoaiKyNang
                        if (kh.IdCapDoKhoaHoc <= 0)
                            throw new Exception("Chưa chọn cấp độ khóa học.");
                        if (kh.Id_LoaiKyNang <= 0)
                            throw new Exception("Chưa chọn loại kỹ năng.");

                        cmd.Parameters.AddWithValue("@IDCAPDOKHOAHOC", kh.IdCapDoKhoaHoc);
                        cmd.Parameters.AddWithValue("@ID_LOAIKYNANG", kh.Id_LoaiKyNang);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }    
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm khóa học: " + ex.Message);
            }
        }

        public DTO_KhoaHoc GetKhoaHocById(long id)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string sql = @"SELECT kh.*, l.TENLOAIKYNANG, t.TenCapDo
                                   FROM KHOAHOC kh
                                   LEFT JOIN LOAIKYNANG l ON kh.ID_LOAIKYNANG = l.ID_LOAIKYNANG
                                   LEFT JOIN CAPDOKHOAHOC t ON kh.IDCAPDOKHOAHOC = t.ID
                                   WHERE kh.ID_KHOAHOC = @ID_KHOAHOC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_KHOAHOC", id);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                return new DTO_KhoaHoc
                                {
                                    Id_KhoaHoc = Convert.ToInt32(rd["ID_KHOAHOC"]),
                                    TenKhoaHoc = rd["TENKHOAHOC"].ToString(),
                                    HocPhi = Convert.ToDecimal(rd["HOCPHI"]),
                                    AnhDaiDien = rd["ANHDAIDIEN"].ToString(),
                                    //Is_Active = Convert.ToBoolean(rd["IS_ACTIVE"]),
                                    IdCapDoKhoaHoc = Convert.ToInt32(rd["IDCAPDOKHOAHOC"]),
                                    Id_LoaiKyNang = Convert.ToInt32(rd["ID_LOAIKYNANG"]),
                                    MoTaKH = rd["MOTAKH"].ToString(),
                                    KetQuaDatDuoc = rd["KETQUADATDUOC"].ToString(),
                                    NoiDungKhoaHoc = rd["NOIDUNGKHOAHOC"].ToString(),
                                    DiemDanhGia = Convert.ToDecimal(rd["DIEMDANHGIA"]),
                                    TenCapDo = rd["TenCapDo"].ToString(),
                                    TenLoaiKyNang = rd["TENLOAIKYNANG"].ToString()
                                };
                            }
                        }
                    }
                }    
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy khóa học theo ID: " + ex.Message);
            }
            return null;
        }

        public bool UpdateKhoaHoc(DTO_KhoaHoc kh)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"UPDATE KHOAHOC SET TENKHOAHOC = @TENKHOAHOC, HOCPHI = @HOCPHI, ANHDAIDIEN = @ANHDAIDIEN,
                                     IDCAPDOKHOAHOC = @IDCAPDOKHOAHOC, ID_LOAIKYNANG = @ID_LOAIKYNANG,
                                     MOTAKH = @MOTAKH, KETQUADATDUOC = @KETQUADATDUOC, NOIDUNGKHOAHOC = @NOIDUNGKHOAHOC
                                     WHERE ID_KHOAHOC = @ID_KHOAHOC;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_KHOAHOC", kh.Id_KhoaHoc);
                        cmd.Parameters.AddWithValue("@TENKHOAHOC", kh.TenKhoaHoc);
                        cmd.Parameters.AddWithValue("@HOCPHI", kh.HocPhi);
                        cmd.Parameters.AddWithValue("@ANHDAIDIEN", string.IsNullOrWhiteSpace(kh.AnhDaiDien) ? (object)DBNull.Value : kh.AnhDaiDien);
                        //cmd.Parameters.AddWithValue("@IS_ACTIVE", kh.Is_Active);
                        cmd.Parameters.AddWithValue("@IDCAPDOKHOAHOC", kh.IdCapDoKhoaHoc);
                        cmd.Parameters.AddWithValue("@ID_LOAIKYNANG", kh.Id_LoaiKyNang);
                        cmd.Parameters.AddWithValue("@MOTAKH", string.IsNullOrWhiteSpace(kh.MoTaKH) ? (object)DBNull.Value : kh.MoTaKH);
                        cmd.Parameters.AddWithValue("@KETQUADATDUOC", string.IsNullOrWhiteSpace(kh.KetQuaDatDuoc) ? (object)DBNull.Value : kh.KetQuaDatDuoc);
                        cmd.Parameters.AddWithValue("@NOIDUNGKHOAHOC", string.IsNullOrWhiteSpace(kh.NoiDungKhoaHoc) ? (object)DBNull.Value : kh.NoiDungKhoaHoc);

                        cmd.ExecuteNonQuery();
                    }
                }    
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật khóa học: " + ex.Message);
            }
        }

        public bool DeleteKhoaHoc(long idKhoaHoc)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string checkDangKy = @"SELECT COUNT(*) FROM DANGKYLOP dk
                                          INNER JOIN LOPHOC lh ON dk.ID_LOPHOC = lh.ID_LOPHOC
                                          WHERE lh.ID_KHOAHOC = @ID_KHOAHOC;";

                    using (SqlCommand cmd = new SqlCommand(checkDangKy, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_KHOAHOC", idKhoaHoc);

                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                            return false; // Có học viên đăng ký rồi thì không thể xóa
                    }

                    // Xóa các lớp học thuộc khóa học
                    string deleteLopHoc = @"DELETE FROM LOPHOC WHERE ID_KHOAHOC = @ID_KHOAHOC";
                    using (SqlCommand cmd = new SqlCommand(deleteLopHoc, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_KHOAHOC", idKhoaHoc);
                        cmd.ExecuteNonQuery();
                    }

                    // Xóa khóa học
                    string deleteKhoaHoc = @"DELETE FROM KHOAHOC WHERE ID_KHOAHOC = @ID_KHOAHOC";
                    using (SqlCommand cmd = new SqlCommand(deleteKhoaHoc, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_KHOAHOC", idKhoaHoc);
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }    
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa khóa học: " + ex.Message);
            }
        }


    }
}
