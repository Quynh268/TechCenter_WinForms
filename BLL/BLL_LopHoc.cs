using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL
{
    public class BLL_LopHoc
    {
        private readonly DAL_LopHoc dalLH = new DAL_LopHoc();
        private readonly DAL_KhoaHoc dalKH = new DAL_KhoaHoc();
        private readonly DAL_LichHoc dalLich = new DAL_LichHoc();
        private readonly DAL_PhanCong dalPC = new DAL_PhanCong();


        public PaginationResult<DTO_LopHoc> GetLopHocByPage(int pageNumber, int pageSize)
        {
            return dalLH.GetLopHocByPage(pageNumber, pageSize);
        }

        public List<DTO_LopHoc> GetAllLopHoc()
        {
            return dalLH.GetAllLopHoc();
        }

        public List<DTO_LopHoc> GetLopHocTheoKhoaHoc(int idKhoaHoc)
        {
            return dalLH.GetLopHocTheoKhoaHoc(idKhoaHoc);
        }

        public DTO_LopHoc GetLHByIdLH(long idLH)
        {
            return dalLH.GetLHByIdLH(idLH);
        }

        private int ConvertDayToInt(DayOfWeek day)
        {
            if (day == DayOfWeek.Sunday) return 8; // Chủ nhật là 8
            return (int)day + 1;                   // Thứ 2 (1) -> 2, Thứ 3 (2) -> 3...
        }

        public bool AddLopHocFull(DTO_LopHoc lh, int idGiaoVien, List<DayOfWeek> listDays, TimeSpan timeStart, TimeSpan timeEnd)
        {
            // Gọi hàm GetConnection() (Sau khi đã sửa thành public)
            using (SqlConnection con = dalLH.GetConnection())
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction(); // Bắt đầu Transaction

                try
                {
                    // INSERT LỚP HỌC -> Lấy ID vừa tạo
                    int idLopHoc = dalLH.InsertLopHoc(con, tran, lh);

                    // INSERT PHÂN CÔNG (Gán giáo viên)
                    dalPC.InsertPhanCong(con, tran, idGiaoVien, idLopHoc);

                    // XỬ LÝ LỊCH HỌC (Lặp qua từng thứ được chọn)
                    // Tạo ngày giả định để lưu Giờ vào DB (Vì DB lưu DateTime cho giờ)
                    DateTime baseDate = DateTime.Today;
                    DateTime dtStart = baseDate.Add(timeStart);
                    DateTime dtEnd = baseDate.Add(timeEnd);

                    foreach (DayOfWeek day in listDays)
                    {
                        // Tìm ngày học ĐẦU TIÊN của cái THỨ này: Ngày bắt đầu là 16/12 (Thứ 3)
                        // - Nếu vòng lặp chạy đến Thứ 3 -> firstDate = 16/12
                        // - Nếu vòng lặp chạy đến Thứ 5 -> firstDate = 18/12

                        DateTime firstDateOfThisDay = lh.NgayBatDau;
                        while (firstDateOfThisDay.DayOfWeek != day)
                        {
                            firstDateOfThisDay = firstDateOfThisDay.AddDays(1);
                        }

                        // Lấy ngày vừa tìm được + Giờ học
                        DateTime dtStartDB = firstDateOfThisDay.Date.Add(timeStart);
                        DateTime dtEndDB = firstDateOfThisDay.Date.Add(timeEnd);

                        int thuDB = ConvertDayToInt(day); // Chuyển đổi sang 2,3,4...8

                        // Insert khung LICHHOC với ngày của thứ đó
                        int idLichHoc = dalLich.InsertLichHoc(con, tran, idLopHoc, thuDB, dtStartDB, dtEndDB);

                        // Generate từ ngày đầu tiên đó trở đi
                        DateTime currentDate = firstDateOfThisDay;

                        while (currentDate <= lh.NgayKetThuc)
                        {
                            string tieuDe = $"Buổi học ngày {currentDate:dd/MM/yyyy}";
                            dalLich.InsertLichHocChiTiet(con, tran, idLichHoc, currentDate, tieuDe);

                            currentDate = currentDate.AddDays(7); // Nhảy cóc 1 tuần
                        }
                    }

                    // Nếu chạy mượt từ đầu đến cuối -> Lưu xuống DB
                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    // Có lỗi bất kỳ -> Hủy toàn bộ thao tác nãy giờ
                    tran.Rollback();
                    throw new Exception("Lỗi hệ thống (Rollback): " + ex.Message);
                }
            }
        }

        public bool UpdateLopHoc(DTO_LopHoc lh, int idGiaoVien)
        {
            return dalLH.UpdateLopHoc(lh, idGiaoVien);
        }

        public bool DeleteLopHoc(int idLH)
        {
            if (idLH <= 0)
                throw new Exception("ID lớp học không hợp lệ.");

            return dalLH.DeleteLopHoc(idLH);
        }

        public int TangSiSo(int idLop)
        {
            return dalLH.TangSiSo(idLop);
        }
    }
}
