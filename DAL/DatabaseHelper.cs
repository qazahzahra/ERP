using System.Data.SqlClient;

namespace WholesaleRetailERP.DAL
{
    internal static class DatabaseHelper
    {
        public static readonly string ConnectionString =
            @"Server=localhost;
              Database=WholesaleRetailERP;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
