using Application.Contracts;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace StudentFlowAPI.Controllers;

[Route("api/atividades/{atividadeId:guid}/subatividades")]
[Produces("application/json")]
public class SubAtividadesController : ApiController
{
    private readonly ISubAtividadeService _service;

    public SubAtividadesController(ISubAtividadeService service)
    {
        _service = service;
    }

    /// <summary>
    /// Adiciona uma nova etapa à atividade.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SubAtividadeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adicionar(
        Guid atividadeId,
        [FromBody] AdicionarSubAtividadeCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.AdicionarAsync(atividadeId, UsuarioId, command, cancellationToken);
            return CreatedAtAction(nameof(Listar), new { atividadeId }, response);
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Lista todas as etapas da atividade ordenadas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SubAtividadeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listar(Guid atividadeId, CancellationToken cancellationToken)
    {
        try
        {
            var subs = await _service.ListarAsync(atividadeId, UsuarioId, cancellationToken);
            return Ok(subs);
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
    }

    /// <summary>
    /// Atualiza título, descrição e status de uma etapa.
    /// </summary>
    [HttpPut("{subAtividadeId:guid}")]
    [ProducesResponseType(typeof(SubAtividadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(
        Guid atividadeId,
        Guid subAtividadeId,
        [FromBody] AtualizarSubAtividadeCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.AtualizarAsync(atividadeId, UsuarioId, subAtividadeId, command, cancellationToken);
            return Ok(response);
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Remove uma etapa da atividade (reordena as demais automaticamente).
    /// </summary>
    [HttpDelete("{subAtividadeId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(
        Guid atividadeId,
        Guid subAtividadeId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _service.RemoverAsync(atividadeId, UsuarioId, subAtividadeId, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
    }

    /// <summary>
    /// Reordena as etapas — envie a lista de IDs na nova ordem desejada (drag-and-drop).
    /// </summary>
    [HttpPatch("reordenar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reordenar(
        Guid atividadeId,
        [FromBody] ReordenarSubAtividadesCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            await _service.ReordenarAsync(atividadeId, UsuarioId, command, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(ex.Message); }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Erro de validação de domínio");
        }
    }
}
