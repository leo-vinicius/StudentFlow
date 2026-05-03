using Domain.Exceptions;

namespace Domain.Entities;

public class SubAtividade
{
    public const int TituloMaxLength = 200;
    public const int DescricaoMaxLength = 1000;

    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public StatusSubAtividade Status { get; private set; }
    public int Ordem { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataConclusao { get; private set; }

    private SubAtividade() { }

    private SubAtividade(Guid id, string titulo, string? descricao, int ordem)
    {
        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        Status = StatusSubAtividade.Pendente;
        Ordem = ordem;
        DataCriacao = DateTime.UtcNow;
    }

    internal static SubAtividade Criar(string titulo, string? descricao, int ordem)
    {
        ValidarTitulo(titulo);
        ValidarDescricao(descricao);

        return new SubAtividade(Guid.NewGuid(), titulo.Trim(), descricao?.Trim(), ordem);
    }

    internal void Atualizar(string titulo, string? descricao, StatusSubAtividade novoStatus)
    {
        ValidarTitulo(titulo);
        ValidarDescricao(descricao);

        if (!Enum.IsDefined(novoStatus))
            throw new DomainException("Status inválido.");

        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();

        if (novoStatus == StatusSubAtividade.Concluida && Status != StatusSubAtividade.Concluida)
            DataConclusao = DateTime.UtcNow;
        else if (novoStatus != StatusSubAtividade.Concluida)
            DataConclusao = null;

        Status = novoStatus;
    }

    internal void ReordenarPara(int novaOrdem)
    {
        if (novaOrdem < 1)
            throw new DomainException("A ordem deve ser maior que zero.");

        Ordem = novaOrdem;
    }

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("O título da etapa é obrigatório.");

        if (titulo.Length > TituloMaxLength)
            throw new DomainException($"O título da etapa não pode ter mais de {TituloMaxLength} caracteres.");
    }

    private static void ValidarDescricao(string? descricao)
    {
        if (descricao is not null && descricao.Length > DescricaoMaxLength)
            throw new DomainException($"A descrição da etapa não pode ter mais de {DescricaoMaxLength} caracteres.");
    }
}
