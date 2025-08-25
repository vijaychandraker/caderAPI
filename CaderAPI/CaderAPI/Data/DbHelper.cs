using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration; // ✅ Needed for IConfiguration

namespace CaderAPI.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private SqlConnection GetConnection() => new SqlConnection(_connectionString);

        // INSERT / UPDATE / DELETE
        public int ExecuteNonQuery(string query, List<SqlParameter>? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        // SELECT → DataTable
        public DataTable ExecuteQuery(string query, List<SqlParameter>? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

            using var adapter = new SqlDataAdapter(cmd);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }

        // SELECT → Scalar (e.g. identity)
        public object? ExecuteScalar(string query, List<SqlParameter>? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null) cmd.Parameters.AddRange(parameters.ToArray());

            conn.Open();
            return cmd.ExecuteScalar();
        }
    }
}
