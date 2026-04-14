using System.Data.SqlClient;
//using Microsoft.Data.SqlClient;

namespace DAO.impl
{
    public class Connection
    {
        //public static string connectionString = ConfigurationManager.ConnectionStrings["khang"].ConnectionString;

        //private static string connectionString = "Data Source=KHANG\\SQLEXPRESS02;Initial Catalog=QuanLyThuPhiCapNuocSach;Integrated Security = True; TrustServerCertificate=True";
        public static string connectionString = @"Data Source=WinLong; Initial Catalog=QuanLyThuPhiCapNuocSach; Integrated Security=True";
        public static SqlConnection GetSqlConnection() => new SqlConnection(connectionString);
    }
}
