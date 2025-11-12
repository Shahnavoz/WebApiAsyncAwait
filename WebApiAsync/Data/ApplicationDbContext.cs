using System.Text.Json;
using Npgsql;

namespace WebApiAsync.Data;

public class ApplicationDbContext
{
    private readonly string _connectionString="Host=localhost;Port=5432;Database=mini_shop;Username=postgres;Password=shamina1234";

    public NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);
    public void LogResponse(Object response)
    {
        Console.WriteLine("Response: " + JsonSerializer.Serialize(response));
    }

}