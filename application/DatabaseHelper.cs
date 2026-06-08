using MySql.Data.MySqlClient;

namespace YadgaarEvents
{
    public static class DatabaseHelper
    {
        private static string _connectionString =
            "Server=localhost;Database=yadgaareventsdb;Uid=root;Pwd=A3078719144sh";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
