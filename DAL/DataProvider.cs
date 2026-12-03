using System.Data;
using Microsoft.Data.SqlClient;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class DataProvider
    {
        // Thay đổi Data Source cho khớp SQL Server trên máy của bạn:
        // - Mặc định: Data Source=.
        // - SQL Express: Data Source=.\SQLEXPRESS
        // - LocalDB: Data Source=(localdb)\MSSQLLocalDB
        public static string ConnectionString { get; set; } =
            @"Data Source=.;Initial Catalog=QLCuaHangSuaVinamilk;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object? ExecuteScalar(string query, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
