using Npgsql;

public class DbConnection
{
    private string _connString;


    public DbConnection(string connectionString)
    {
        _connString = connectionString;
    }

    public NpgsqlConnection GetConnection()

    {
        return new NpgsqlConnection(_connString);
    }
}