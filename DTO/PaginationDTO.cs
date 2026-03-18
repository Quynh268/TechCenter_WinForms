using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PaginationResult<T>
    {
        public List<T> List { get; set; }
        public int TotalRecords { get; set; }
    }
}
