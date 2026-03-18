using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Helper: DataProvider
    {
        public int GetTotalRecords(string tableName, string condition = "1=1")
        {
            string query = $"SELECT COUNT(*) FROM {tableName} WHERE {condition}";

            // Giả định DataProvider có hàm ExecuteScalar(string query) trả về giá trị đơn (COUNT)
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // ExecuteScalar trả về giá trị đầu tiên (COUNT(*))
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        // Hàm thực thi truy vấn chính có OFFSET/FETCH
        public DataTable GetPageData(string baseQuery, int pageNumber, int pageSize, string orderByColumn)
        {
            string finalQuery = $@"{baseQuery}
                                    ORDER BY {orderByColumn}
                                    OFFSET (@pageNumber - 1) * @pageSize ROWS
                                    FETCH NEXT @pageSize ROWS ONLY";

            using (SqlCommand cmd = new SqlCommand(finalQuery))
            {
                cmd.Parameters.AddWithValue("@pageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                // Thực thi truy vấn và trả về DataTable (Sử dụng hàm từ DataProvider)
                return ExecuteQuery(cmd);
            }
        }
    }
}
