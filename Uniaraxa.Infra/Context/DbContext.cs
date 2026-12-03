using System.Data;
using Microsoft.Data.Sqlite;

namespace Uniaraxa.Infra.Context;

public sealed class DbContext(string connectionString)
{
    public IDbConnection CreateConnection() => new SqliteConnection(connectionString);
}
