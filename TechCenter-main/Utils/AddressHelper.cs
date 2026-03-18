using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DTO;

namespace TechCenter_main.Utils
{
    public static class AddressHelper
    {
        //private static List<Province> _cacheProvinces;

        //public static void EnsureLoaded()
        //{
        //    if (_cacheProvinces != null) return;

        //    string filePath = "full_json_generated_data_vn_units.json";
        //    if (File.Exists(filePath))
        //    {
        //        string json = File.ReadAllText(filePath);
        //        _cacheProvinces = JsonConvert.DeserializeObject<List<Province>>(json);
        //    }
        //    else
        //    {
        //        _cacheProvinces = new List<Province>();
        //    }
        //}

        //public static List<Province> GetProvinces()
        //{
        //    EnsureLoaded();
        //    return _cacheProvinces;
        //}

        //public static List<Ward> GetWardsDirectly(string provinceCode)
        //{
        //    EnsureLoaded();
        //    var province = _cacheProvinces.FirstOrDefault(p => p.Code == provinceCode);
        //    return province?.Wards ?? new List<Ward>();
        //}
    }
}