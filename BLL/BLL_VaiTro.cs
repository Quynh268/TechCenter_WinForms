using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_VaiTro
    {
        DAL_VaiTro dalVT = new DAL_VaiTro();

        public List<DTO_VaiTro> GetAllVaiTro()
        {
            return dalVT.GetAllVaiTro();
        }
    }
}
