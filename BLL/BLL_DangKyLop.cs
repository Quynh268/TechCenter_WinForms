using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BLL
{
    public class BLL_DangKyLop
    {
        private readonly DAL_DangKyLop dalDKL = new DAL_DangKyLop();
        private readonly DAL_HocVien dalHV = new DAL_HocVien();
        private readonly DAL_TaiKhoan dalTK = new DAL_TaiKhoan();
        private readonly DAL_UuDai dalUD = new DAL_UuDai();

        public PaginationResult<DTO_DangKy> GetDangKyByPage(int pageNumber, int pageSize)
        {
            return dalDKL.GetDangKyByPage(pageNumber, pageSize);
        }

        public List<DTO_DangKy> GetAllDangKy()
        {
            return dalDKL.GetAllDangKy();
        }

        public DTO_DangKy GetDKByIdDK(long idDK)
        {
            return dalDKL.GetDKByIdDK(idDK);
        }

        public int ThemDangKy(DTO_DangKy dto)
        {
            return dalDKL.ThemDangKy(dto);
        }

        public (int idUuDai, decimal soTienGiam) TinhUuDai(decimal hocPhi)
        {
            var uuDai = dalUD.GetUuDaiConHieuLuc();

            if (uuDai == null)
                return (0, 0);

            if (uuDai.PhanTramUuDai <= 0)
                return (0, 0);

            decimal soTienGiam = hocPhi * uuDai.PhanTramUuDai / 100m;

            // Không cho giảm quá học phí
            soTienGiam = Math.Min(soTienGiam, hocPhi);

            dalUD.CapNhatTrangThaiUuDai();
            var uD = dalUD.GetUuDaiConHieuLuc();

            return (uuDai.Id_UuDai, soTienGiam);
        }


        public bool CancelDangKy(long idDK)
        {
            return dalDKL.CancelDangKy(idDK);
        }

        public bool UpdateDangKy(DTO_DangKy dto)
        {
            return dalDKL.UpdateDangKy(dto);
        }



    }
}
