using Uniaraxa.Domain;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class InstrumentoService : IInstrumentoService
{
    private readonly IInstrumentoRepository _repository;

    public InstrumentoService(IInstrumentoRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Instrumento> ListarTodos() => _repository.ListarTodos();

    public Instrumento? ObterPorId(int id) => _repository.ObterPorId(id);

    public IEnumerable<Instrumento> ObterPorCategoria(string categoria) =>
        _repository.ObterPorCategoria(categoria);

    public Instrumento Cadastrar(Instrumento instrumento)
    {
        if (_repository.ObterPorCodigo(instrumento.Codigo) is not null)
            throw new RegraNegocioException($"Já existe um instrumento com o código '{instrumento.Codigo}'.");

        return _repository.Adicionar(instrumento);
    }

    public bool Atualizar(int id, Instrumento instrumento)
    {
        if (_repository.ObterPorId(id) is null)
            return false;

        var existente = _repository.ObterPorCodigo(instrumento.Codigo);
        if (existente is not null && existente.Id != id)
            throw new RegraNegocioException($"Já existe um instrumento com o código '{instrumento.Codigo}'.");

        instrumento.Id = id;
        return _repository.Atualizar(instrumento);
    }

    public bool Excluir(int id) => _repository.Excluir(id);
}