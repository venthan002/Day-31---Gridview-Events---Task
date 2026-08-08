using System.Data.SqlClient;

namespace StudentWebFormsCRUD
{
    public class DBConnection
    {
        private static string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              Initial Catalog=StudentDB;
              Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
