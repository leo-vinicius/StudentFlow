using Application.Contracts;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Queries;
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
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest,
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
    /// Lista as atividades do usuário com filtros e ordenação opcionais.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AtividadeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] StatusAtividade? status,
        [FromQuery] PrioridadeAtividade? prioridade,
        [FromQuery] DateOnly? dataInicio,
        [FromQuery] DateOnly? dataFim,
        [FromQuery] OrdenacaoAtividade ordenacao = OrdenacaoAtividade.PrazoAscendente,
        CancellationToken cancellationToken = default)
    {
        var filtro = new FiltroAtividadeQuery(status, dataInicio, dataFim, prioridade, ordenacao);
        var atividades = await _service.ListarAsync(UsuarioId, filtro, cancellationToken);
        return Ok(atividades);
    }

    /// <summary>
    /// Altera o status de uma atividade (Pendente, EmAndamento, Concluida).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(AtividadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarStatus(
        Guid id,
        [FromBody] AlterarStatusAtividadeCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.AlterarStatusAsync(id, UsuarioId, command, cancellationToken);
            return Ok(response);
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
    /// Retorna as atividades organizadas por dia em uma semana ISO (RF11).
    /// </summary>
    [HttpGet("semanal")]
    [ProducesResponseType(typeof(VisaoSemanalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Semanal(
        [FromQuery] int ano,
        [FromQuery] int semana,
        CancellationToken cancellationToken)
    {
        if (semana < 1 || semana > 53)
            return Problem(detail: "Semana deve estar entre 1 e 53.",
                statusCode: StatusCodes.Status400BadRequest, title: "Parâmetro inválido");

        try
        {
            var response = await _service.ListarSemanalAsync(UsuarioId, ano, semana, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentOutOfRangeException)
        {
            return Problem(detail: $"A semana {semana} não existe no ano {ano}.",
                statusCode: StatusCodes.Status400BadRequest, title: "Parâmetro inválido");
        }
    }

    /// <summary>
    /// Retorna as atividades organizadas por dia em um mês (RF11).
    /// </summary>
    [HttpGet("mensal")]
    [ProducesResponseType(typeof(VisaoMensalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Mensal(
        [FromQuery] int ano,
        [FromQuery] int mes,
        CancellationToken cancellationToken)
    {
        if (mes < 1 || mes > 12)
            return Problem(detail: "Mês deve estar entre 1 e 12.",
                statusCode: StatusCodes.Status400BadRequest, title: "Parâmetro inválido");

        var response = await _service.ListarMensalAsync(UsuarioId, ano, mes, cancellationToken);
        return Ok(response);
    }
}
