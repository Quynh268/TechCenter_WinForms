using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_UuDai: DataProvider
    {
        private DAL_Helper _helper = new DAL_Helper();

        public PaginationResult<DTO_UuDai> GetUuDaiByPage(int pageNumber, int pageSize)
        {
            string baseQuery = @"SELECT *FROM CTUUDAI";

            string tableName = "CTUUDAI";
            string orderByColumn = "ID_UUDAI DESC";

            try
            {
                int totalRecords = _helper.GetTotalRecords(tableName);
                DataTable dt = _helper.GetPageData(baseQuery, pageNumber, pageSize, orderByColumn);

                List<DTO_UuDai> list = MapDataTableToList(dt);

                return new PaginationResult<DTO_UuDai>
                {
                    List = list,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách ưu đãi phân trang: " + ex.Message);
            }
        }

        // Ánh xạ DataTable → DTO
        private List<DTO_UuDai> MapDataTableToList(DataTable dt)
        {
            List<DTO_UuDai> list = new List<DTO_UuDai>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DTO_UuDai
                {
                    Id_UuDai = Convert.ToInt32(row["ID_UUDAI"]),
                    TenCTUD = row["TENCTUD"].ToString(),
                    PhanTramUuDai = Convert.ToInt32(row["PHANTRAMUUDAI"]),
                    NgayBatDau_UD = Convert.ToDateTime(row["NGAYBATDAU_UD"]),
                    NgayKetThuc_UD = Convert.ToDateTime(row["NGAYKETTHUC_UD"]),
                    SoLuotToiDa = row["SOLUOTTOIDA"] == DBNull.Value ? 0 : Convert.ToInt32(row["SOLUOTTOIDA"]),
                    SoLuotHienTai = row["SOLUOTHIENTAI"] == DBNull.Value ? 0 : Convert.ToInt32(row["SOLUOTHIENTAI"]),
                    TrangThai_UD = row["TRANGTHAI_UD"].ToString() ?? ""
                });
            }

            return list;
        }

        public List<DTO_UuDai> GetAllUuDai()
        {
            string query = @"SELECT *FROM CTUUDAI
                            ORDER BY CTUUDAI.ID_UUDAI DESC";

            try
            {
                DataTable dt = _helper.ExecuteQuery(query);
                return MapDataTableToList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy toàn bộ danh sách ưu đãi: " + ex.Message);
            }
        }

        public DTO_UuDai GetUDById(long idUD)
        {
            DTO_UuDai gv = null;

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    string query = @"SELECT * FROM CTUUDAI WHERE ID_UUDAI = @ID_UUDAI";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID_UUDAI", idUD);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                gv = new DTO_UuDai
                                {
                                    Id_UuDai = Convert.ToInt32(rd["ID_UUDAI"]),
                                    TenCTUD = rd["TENCTUD"].ToString(),
                                    PhanTramUuDai = Convert.ToInt32(rd["PHANTRAMUUDAI"]),
                                    SoLuotToiDa = Convert.ToInt32(rd["SOLUOTTOIDA"]),
                                    SoLuotHienTai = Convert.ToInt32(rd["SOLUOTHIENTAI"]),
                                    NgayBatDau_UD = Convert.ToDateTime(rd["NGAYBATDAU_UD"]
                                            == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["NGAYBATDAU_UD"])),
                                    NgayKetThuc_UD = Convert.ToDateTime(rd["NGAYKETTHUC_UD"]),
                                    TrangThai_UD = rd["TRANGTHAI_UD"] == DBNull.Value ? null : rd["TRANGTHAI_UD"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin ưu đãi theo ID: " + ex.Message);
            }
            return gv;
        }

        public DTO_UuDai? GetUuDaiConHieuLuc()
        {
            string sql = @"SELECT TOP 1 *
                            FROM CTUUDAI
                            WHERE TRIM(TRANGTHAI_UD) = N'Đang diễn ra'
                                AND CAST(GETDATE() AS DATE) BETWEEN NGAYBATDAU_UD AND NGAYKETTHUC_UD
                                AND SOLUOTHIENTAI < SOLUOTTOIDA
                            ORDER BY NGAYBATDAU_UD DESC";

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, con);

            con.Open();
            using SqlDataReader rd = cmd.ExecuteReader();

            if (!rd.Read()) return null;

            return new DTO_UuDai
            {
                Id_UuDai = Convert.ToInt32(rd["ID_UUDAI"]),
                TenCTUD = rd["TENCTUD"]?.ToString(),
                PhanTramUuDai = Convert.ToInt32(rd["PHANTRAMUUDAI"]),
                NgayBatDau_UD = Convert.ToDateTime(rd["NGAYBATDAU_UD"]),
                NgayKetThuc_UD = Convert.ToDateTime(rd["NGAYKETTHUC_UD"]),
                SoLuotToiDa = Convert.ToInt32(rd["SOLUOTTOIDA"]),
                SoLuotHienTai = Convert.ToInt32(rd["SOLUOTHIENTAI"]),
                TrangThai_UD = rd["TRANGTHAI_UD"]?.ToString()
            };
        }

        public void TangSoLuotSuDung(int idUuDai)
        {
            string sql = @"UPDATE CTUUDAI
                            SET SOLUOTHIENTAI = SOLUOTHIENTAI + 1
                            WHERE ID_UUDAI = @id";

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", idUuDai);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void CapNhatTrangThaiUuDai()
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_CapNhatTrangThaiUuDai", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public bool InsertUuDai(DTO_UuDai ud)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO CTUUDAI (TENCTUD, PHANTRAMUUDAI, NGAYBATDAU_UD, NGAYKETTHUC_UD, 
                                 SOLUOTTOIDA, SOLUOTHIENTAI, TRANGTHAI_UD)
                                VALUES (@Ten, @PhanTram, @NgayBD, @NgayKT, @ToiDa, @HienTai, @TrangThai)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Ten", ud.TenCTUD);
                    cmd.Parameters.AddWithValue("@PhanTram", ud.PhanTramUuDai);
                    cmd.Parameters.AddWithValue("@NgayBD", ud.NgayBatDau_UD);
                    cmd.Parameters.AddWithValue("@NgayKT", ud.NgayKetThuc_UD);
                    cmd.Parameters.AddWithValue("@ToiDa", ud.SoLuotToiDa);
                    cmd.Parameters.AddWithValue("@HienTai", 0);
                    cmd.Parameters.AddWithValue("@TrangThai", ud.TrangThai_UD);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateUuDai(DTO_UuDai ud)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string query = @"UPDATE CTUUDAI SET TENCTUD = @Ten, PHANTRAMUUDAI = @PhanTram, NGAYBATDAU_UD = @NgayBD,
                                            NGAYKETTHUC_UD = @NgayKT, SOLUOTTOIDA = @ToiDa, TRANGTHAI_UD = @TrangThai
                                WHERE ID_UUDAI = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", ud.Id_UuDai);
                    cmd.Parameters.AddWithValue("@Ten", ud.TenCTUD);
                    cmd.Parameters.AddWithValue("@PhanTram", ud.PhanTramUuDai);
                    cmd.Parameters.AddWithValue("@NgayBD", ud.NgayBatDau_UD);
                    cmd.Parameters.AddWithValue("@NgayKT", ud.NgayKetThuc_UD);
                    cmd.Parameters.AddWithValue("@ToiDa", ud.SoLuotToiDa);
                    cmd.Parameters.AddWithValue("@TrangThai", ud.TrangThai_UD);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteUuDai(int idUD)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
            }
            return true;
        }

        // ===== Kết thúc ưu đãi =====
        public bool ToggleTrangThaiUuDai(int idUuDai)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                string sql = @"UPDATE CTUUDAI
                               SET TRANGTHAI_UD = CASE WHEN TRANGTHAI_UD = '' THEN 0 ELSE 1 END
                               WHERE ID_UUDAI = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idUuDai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
