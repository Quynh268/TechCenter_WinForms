using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_CapDoKhoaHoc: DataProvider
    {
        DAL_CapDoKhoaHoc dalTag = new DAL_CapDoKhoaHoc();
        public List<DTO_CapDoKhoaHoc> GetAllCapDo()
        {
            return dalTag.GetAllCapDo();
        }

        public DataTable GetTenCapDoById(int idTag)
        {
            return dalTag.GetTenCapDoById(idTag);
        }
    }
}
