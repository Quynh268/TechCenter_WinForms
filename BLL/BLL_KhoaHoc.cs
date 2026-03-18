using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_KhoaHoc
    {
        DAL_KhoaHoc dalKH = new DAL_KhoaHoc();

        public PaginationResult<DTO_KhoaHoc> GetKhoaHocByPage(int pageNumber, int pageSize)
        {
            return dalKH.GetKhoaHocByPage(pageNumber, pageSize);
        }

        public List<DTO_KhoaHoc> GetAllKhoaHoc()
        {
            return dalKH.GetAllKhoaHoc();
        }

        public bool AddKhoaHoc(DTO_KhoaHoc kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TenKhoaHoc))
                throw new Exception("Tên khóa học không được để trống.");

            if (kh.HocPhi < 0)
                throw new Exception("Học phí không hợp lệ.");

            if (kh.IdCapDoKhoaHoc <= 0)
                throw new Exception("Vui lòng chọn cấp độ.");

            if (kh.Id_LoaiKyNang <= 0)
                throw new Exception("Vui lòng chọn loại kỹ năng.");

            // Mặc định đánh giá = 0
            kh.DiemDanhGia = 0;

            return dalKH.AddKhoaHoc(kh);
        }

        public DTO_KhoaHoc GetKhoaHocById(long id)
        {
            return dalKH.GetKhoaHocById(id);
        }

        public bool UpdateKhoaHoc(DTO_KhoaHoc kh)
        {
            if (kh.Id_KhoaHoc <= 0)
                throw new Exception("Không xác định được khóa học cần sửa.");

            if (string.IsNullOrWhiteSpace(kh.TenKhoaHoc))
                throw new Exception("Tên khóa học không được để trống.");

            if (kh.HocPhi < 0)
                throw new Exception("Học phí không hợp lệ.");

            if (kh.IdCapDoKhoaHoc <= 0)
                throw new Exception("Vui lòng chọn cấp độ hợp lệ.");

            if (kh.Id_LoaiKyNang <= 0)
                throw new Exception("Vui lòng chọn loại kỹ năng hợp lệ.");

            return dalKH.UpdateKhoaHoc(kh);
        }

        public bool DeleteKhoaHoc(long idKhoaHoc)
        {
            if (idKhoaHoc <= 0)
                throw new Exception("ID khóa học không hợp lệ.");

            return dalKH.DeleteKhoaHoc(idKhoaHoc);
        }

    }
}
