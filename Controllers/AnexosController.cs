using Application.Contracts;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace StudentFlowAPI.Controllers;

[Route("api/atividades/{atividadeId:guid}/anexos")]
[Produces("application/json")]
public class AnexosController : ApiController
{
    private readonly IAnexoService _service;

    public AnexosController(IAnexoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Adiciona um link como anexo à atividade.
    /// </summary>
    [HttpPost("link")]
    [ProducesResponseType(typeof(AnexoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdicionarLink(
        Guid atividadeId,
        [FromBody] AdicionarLinkCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.AdicionarLinkAsync(atividadeId, UsuarioId, command, cancellationToken);
            return CreatedAtAction(nameof(Listar), new { atividadeId }, response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Faz upload de um arquivo como anexo à atividade.
    /// </summary>
    [HttpPost("arquivo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(AnexoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdicionarArquivo(
        Guid atividadeId,
        IFormFile arquivo,
        CancellationToken cancellationToken)
    {
        if (arquivo is null || arquivo.Length == 0)
            return Problem(detail: "Nenhum arquivo foi enviado.", statusCode: StatusCodes.Status400BadRequest, title: "Arquivo inválido");

        try
        {
            await using var stream = arquivo.OpenReadStream();
            var response = await _service.AdicionarArquivoAsync(
                atividadeId, UsuarioId, arquivo.FileName, arquivo.ContentType, arquivo.Length, stream, cancellationToken);

            return CreatedAtAction(nameof(Listar), new { atividadeId }, response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Erro de validação de domínio");
        }
    }

    /// <summary>
    /// Lista todos os anexos de uma atividade.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AnexoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listar(Guid atividadeId, CancellationToken cancellationToken)
    {
        try
        {
            var anexos = await _service.ListarAsync(atividadeId, UsuarioId, cancellationToken);
            return Ok(anexos);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Remove um anexo da atividade.
    /// </summary>
    [HttpDelete("{anexoId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(
        Guid atividadeId,
        Guid anexoId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _service.RemoverAsync(atividadeId, UsuarioId, anexoId, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Faz o download de um anexo do tipo arquivo.
    /// </summary>
    [HttpGet("{anexoId:guid}/download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Download(
        Guid atividadeId,
        Guid anexoId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.BaixarArquivoAsync(atividadeId, UsuarioId, anexoId, cancellationToken);
            return File(result.Conteudo, result.ContentType, result.NomeArquivo);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (DomainException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Operação inválida");
        }
    }
}
