using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataProvider
    {
        //public static string conn = "Data Source=SQL5113.site4now.net;Initial Catalog=db_ac08ce_sa2107;User Id=db_ac08ce_sa2107_admin; Password = sa21071009";

        //protected SqlConnection con = new SqlConnection(conn);
        private readonly string conn = "Data Source=HyunWeeh;Initial Catalog=DB_TechCenter;User Id=sa; Password = 123; TrustServerCertificate=True; Encrypt=False;";

        // Mở kết nối
        public SqlConnection GetConnection()
        {
            return new SqlConnection(this.conn);
        }

        // ===== SELECT trả về DataTable ===== //
        public DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // ===== SELECT trả về DataTable (Sử dụng SqlCommand đã có tham số) ===== //
        public DataTable ExecuteQuery(SqlCommand cmd)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = GetConnection())
            {
                // Gắn đối tượng SqlCommand (đã có query và parameters) với kết nối mới
                cmd.Connection = con;
                con.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // ===== Câu lệnh không trả data (INSERT, UPDATE, DELETE) ===== //
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (parameters !=null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }    
            }    
        }

        // ===== Lấy gtri đơn (COUNT, MAX, ...) ===== //
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteScalar();
                }    
            }    
        }
    }
}
