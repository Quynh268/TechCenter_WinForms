using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class EsgooResponse
    {
        public int error { get; set; }
        public string error_text { get; set; }
        public List<EsgooData> data { get; set; }
    }

    public class EsgooData
    {
        public string id { get; set; }
        public string full_name { get; set; }
    }

    //// Dùng cho API https://provinces.open-api.vn/api/v2/?depth=1
    //public class Province
    //{
    //    public int code { get; set; }
    //    public string name { get; set; }
    //    public string division_type { get; set; }
    //    public string codename { get; set; }
    //    public int phone_code { get; set; }
    //}

    //// Dùng cho API https://provinces.open-api.vn/api/v2/p/{code}?depth=2
    //public class ProvinceDistrict
    //{
    //    public int code { get; set; }
    //    public string name { get; set; }
    //    public string division_type { get; set; }
    //    public string codename { get; set; }
    //    public int phone_code { get; set; }
    //    public List<District> districts { get; set; }
    //    public List<Ward> wards { get; set; }
    //}

    //public class District
    //{
    //    public int code { get; set; }
    //    public string name { get; set; }
    //    public string division_type { get; set; }
    //    public string codename { get; set; }
    //    public int province_code { get; set; }
    //    public List<Ward> wards { get; set; }
    //}

    //public class Ward
    //{
    //    public int code { get; set; }
    //    public string name { get; set; }
    //    public string division_type { get; set; }
    //    public string codename { get; set; }
    //    public int district_code { get; set; }
    //}


}
