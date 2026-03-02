using System.Data;
using Npgsql;

namespace Infrastructure.Datacontext;

public class DataContext
{
    private readonly string stringconnection =
        @$"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=adonethome7;
    Password=12345";

    public IDbConnection GetConnection()
    {
        var connection = new NpgsqlConnection(stringconnection);
        connection.Open();
        return connection;
    }
}
