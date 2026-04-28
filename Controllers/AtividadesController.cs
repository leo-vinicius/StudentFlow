using Application.Contracts;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace StudentFlowAPI.Controllers;

[Route("api/[controller]")]
[Produces("application/json")]
public class AtividadesController : ApiController
{
    private readonly IAtividadeService _service;

    public AtividadesController(IAtividadeService service)
    {
        _service = service;
    }

    /// <summary>
    /// Cadastra uma nova atividade acadêmica.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AtividadeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(
        [FromBody] CreateAtividadeCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.CriarAsync(command, UsuarioId, cancellationToken);
            return CreatedAtAction(nameof(ObterPorId), new { id = response.Id }, response);
        }
        catch (DomainException ex)
        {
            return Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Retorna uma atividade pelo seu identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AtividadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var response = await _service.ObterPorIdAsync(id, UsuarioId, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    /// <summary>
    /// Lista todas as atividades do usuário autenticado.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AtividadeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var atividades = await _service.ListarAsync(UsuarioId, cancellationToken);
        return Ok(atividades);
    }
}
