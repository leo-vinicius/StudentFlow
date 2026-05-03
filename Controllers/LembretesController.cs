using Application.Contracts;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace StudentFlowAPI.Controllers;

[Route("api/atividades/{atividadeId:guid}/lembretes")]
[Produces("application/json")]
public class LembretesController : ApiController
{
    private readonly ILembreteService _service;

    public LembretesController(ILembreteService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todos os lembretes de uma atividade.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LembreteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listar(Guid atividadeId, CancellationToken cancellationToken)
    {
        try
        {
            var lembretes = await _service.ListarAsync(atividadeId, UsuarioId, cancellationToken);
            return Ok(lembretes);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Adiciona um lembrete a uma atividade (RF4).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LembreteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adicionar(
        Guid atividadeId,
        [FromBody] AdicionarLembreteCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var lembrete = await _service.AdicionarAsync(atividadeId, UsuarioId, command.DiasAntes, cancellationToken);
            return CreatedAtAction(nameof(Listar), new { atividadeId }, lembrete);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest,
                title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Remove um lembrete de uma atividade.
    /// </summary>
    [HttpDelete("{lembreteId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(
        Guid atividadeId,
        Guid lembreteId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _service.RemoverAsync(atividadeId, UsuarioId, lembreteId, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
