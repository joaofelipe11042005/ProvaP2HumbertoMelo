using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IInstrumentoService
{
    IEnumerable<Instrumento> ListarTodos();
    Instrumento? ObterPorId(int id);
    IEnumerable<Instrumento> ObterPorCategoria(string categoria);
    Instrumento Cadastrar(Instrumento instrumento);
    bool Atualizar(int id, Instrumento instrumento);
    bool Excluir(int id);
}