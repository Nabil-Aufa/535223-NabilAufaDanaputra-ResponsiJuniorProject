using Npgsql;

namespace ResponsiJunpro.Data
{
    public static class Database
    {
       
        private const string ConnectionString =
            "Host=localhost;Port=5434;Username=postgres;Password=;Database=responsi_junpro";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}