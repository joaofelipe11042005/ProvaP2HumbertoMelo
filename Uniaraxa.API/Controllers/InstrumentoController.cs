using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/instrumentos")]
public class InstrumentosController : ControllerBase
{
    private readonly IInstrumentoService _service;

    public InstrumentosController(IInstrumentoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ListarTodos() => Ok(_service.ListarTodos());

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var instrumento = _service.ObterPorId(id);
        return instrumento is null ? NotFound() : Ok(instrumento);
    }

    [HttpGet("categoria/{categoria}")]
    public IActionResult ObterPorCategoria(string categoria) =>
        Ok(_service.ObterPorCategoria(categoria));

    [HttpPost]
    public IActionResult Cadastrar([FromBody] Instrumento instrumento)
    {
        try
        {
            var criado = _service.Cadastrar(instrumento);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] Instrumento instrumento)
    {
        try
        {
            return _service.Atualizar(id, instrumento) ? NoContent() : NotFound();
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id) => _service.Excluir(id) ? NoContent() : NotFound();
}