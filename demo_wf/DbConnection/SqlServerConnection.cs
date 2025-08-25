//using System;
//using System.Data.SqlClient;

//namespace demo_wf.DbConnection
//{
//    public class SqlServerConnection : DbConnection<SqlConnection>
//    {
//        private readonly string connectionString =
//            "Data Source=MSI;Initial Catalog=dotnet_demo;" +
//            "User ID=sa;Password=123456;TrustServerCertificate=True;";

//        public override SqlConnection GetConnection()
//        {
//            try
//            {
//                Console.WriteLine("Đang kết nối đến SQL Server...");
//                var connection = new SqlConnection(connectionString);
//                connection.Open();
//                Console.WriteLine("Kết nối thành công!");
//                return connection;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Lỗi kết nối: {ex.Message}");
//                return null;
//            }
//        }
//    }
//}
