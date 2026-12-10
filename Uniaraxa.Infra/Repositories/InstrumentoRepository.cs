using System.Globalization;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class InstrumentoRepository : IInstrumentoRepository
{
    private readonly DbContext _context;

    private const string Colunas = "Id, Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel";

    public InstrumentoRepository(DbContext context)
    {
        _context = context;
    }

    private SqliteConnection Abrir()
    {
        var conn = (SqliteConnection)_context.CreateConnection();
        conn.Open();
        return conn;
    }

    public IEnumerable<Instrumento> ListarTodos()
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Colunas} FROM Instrumento ORDER BY Id";
        return Ler(cmd);
    }

    public Instrumento? ObterPorId(int id)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Colunas} FROM Instrumento WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Ler(cmd).FirstOrDefault();
    }

    public Instrumento? ObterPorCodigo(string codigo)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Colunas} FROM Instrumento WHERE Codigo = @codigo";
        cmd.Parameters.AddWithValue("@codigo", codigo);
        return Ler(cmd).FirstOrDefault();
    }

    public IEnumerable<Instrumento> ObterPorCategoria(string categoria)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {Colunas} FROM Instrumento WHERE Categoria = @categoria COLLATE NOCASE ORDER BY Id";
        cmd.Parameters.AddWithValue("@categoria", categoria);
        return Ler(cmd);
    }

    public Instrumento Adicionar(Instrumento i)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Instrumento (Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel)
            VALUES (@codigo, @categoria, @nome, @ano, @valor, @disponivel);
            SELECT last_insert_rowid();";
        Preencher(cmd, i);
        i.Id = Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
        return i;
    }

    public bool Atualizar(Instrumento i)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Instrumento
               SET Codigo = @codigo, Categoria = @categoria, Nome = @nome,
                   AnoFabricacao = @ano, Valor = @valor, Disponivel = @disponivel
             WHERE Id = @id";
        Preencher(cmd, i);
        cmd.Parameters.AddWithValue("@id", i.Id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Excluir(int id)
    {
        using var conn = Abrir();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Instrumento WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    private static void Preencher(SqliteCommand cmd, Instrumento i)
    {
        cmd.Parameters.AddWithValue("@codigo", i.Codigo);
        cmd.Parameters.AddWithValue("@categoria", i.Categoria);
        cmd.Parameters.AddWithValue("@nome", i.Nome);
        cmd.Parameters.AddWithValue("@ano", i.AnoFabricacao);
        cmd.Parameters.AddWithValue("@valor", i.Valor);
        cmd.Parameters.AddWithValue("@disponivel", i.Disponivel ? 1 : 0);
    }

    private static List<Instrumento> Ler(SqliteCommand cmd)
    {
        var lista = new List<Instrumento>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Instrumento
            {
                Id = reader.GetInt32(0),
                Codigo = reader.GetString(1),
                Categoria = reader.GetString(2),
                Nome = reader.GetString(3),
                AnoFabricacao = reader.GetInt32(4),
                Valor = Convert.ToDecimal(reader.GetValue(5), CultureInfo.InvariantCulture),
                Disponivel = reader.GetInt32(6) == 1
            });
        }
        return lista;
    }
}