using Npgsql;

namespace Infrastructure.DataContext;

public class DataContext
{
    const string connectionString = "Host = localhost; Database = postgres; UserName = postgres; Password = sherowv77";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}
