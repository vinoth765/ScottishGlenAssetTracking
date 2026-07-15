using System.Data.SqlClient;

namespace ScottishGlenAssetTracking
{
    public static class DatabaseConnection
    {
        public static string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=ScottishGlenAssetTracking;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}