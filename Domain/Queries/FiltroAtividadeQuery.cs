using Domain.Entities;

namespace Domain.Queries;

public enum OrdenacaoAtividade
{
    PrazoAscendente = 1,
    PrazoDescendente = 2,
    PrioridadeDesc = 3,
    DataCriacaoDesc = 4
}

public record FiltroAtividadeQuery(
    StatusAtividade? Status = null,
    DateOnly? DataInicio = null,
    DateOnly? DataFim = null,
    PrioridadeAtividade? Prioridade = null,
    OrdenacaoAtividade Ordenacao = OrdenacaoAtividade.PrazoAscendente
);
