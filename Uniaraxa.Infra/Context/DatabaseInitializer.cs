using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Instrumento (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Codigo TEXT NOT NULL UNIQUE,
                Categoria TEXT NOT NULL,
                Nome TEXT NOT NULL,
                AnoFabricacao INTEGER NOT NULL,
                Valor NUMERIC NOT NULL,
                Disponivel INTEGER NOT NULL
            );
        ");
    }
}
