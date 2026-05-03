using Domain.Exceptions;

namespace Domain.Entities;

public class Atividade
{
    public const int TituloMaxLength = 150;
    public const int DescricaoMaxLength = 1000;

    private readonly List<Anexo> _anexos = [];
    private readonly List<SubAtividade> _subAtividades = [];
    private readonly List<Lembrete> _lembretes = [];

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public DateOnly Data { get; private set; }
    public TimeOnly Hora { get; private set; }
    public PrioridadeAtividade Prioridade { get; private set; }
    public StatusAtividade Status { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataConclusao { get; private set; }

    public IReadOnlyList<Anexo> Anexos => _anexos.AsReadOnly();
    public IReadOnlyList<SubAtividade> SubAtividades => _subAtividades.AsReadOnly();
    public IReadOnlyList<Lembrete> Lembretes => _lembretes.AsReadOnly();

    public int TotalSubAtividades => _subAtividades.Count;
    public int SubAtividadesConcluidas => _subAtividades.Count(s => s.Status == StatusSubAtividade.Concluida);

    private Atividade() { }

    private Atividade(
        Guid id,
        Guid usuarioId,
        string titulo,
        string descricao,
        DateOnly data,
        TimeOnly hora,
        PrioridadeAtividade prioridade)
    {
        Id = id;
        UsuarioId = usuarioId;
        Titulo = titulo;
        Descricao = descricao;
        Data = data;
        Hora = hora;
        Prioridade = prioridade;
        Status = StatusAtividade.Pendente;
        DataCriacao = DateTime.UtcNow;
    }

    public static Atividade Criar(
        string titulo,
        string descricao,
        DateOnly data,
        TimeOnly hora,
        PrioridadeAtividade prioridade,
        Guid usuarioId)
    {
        ValidarTitulo(titulo);
        ValidarDescricao(descricao);

        if (!Enum.IsDefined(prioridade))
            throw new DomainException("Prioridade inválida.");

        if (usuarioId == Guid.Empty)
            throw new DomainException("O identificador do usuário é inválido.");

        return new Atividade(Guid.NewGuid(), usuarioId, titulo.Trim(), descricao.Trim(), data, hora, prioridade);
    }

    // ── Status (RF6) ──────────────────────────────────────────────────────

    public void IniciarProgresso()
    {
        if (Status == StatusAtividade.Concluida)
            throw new DomainException("Não é possível iniciar uma atividade já concluída.");

        if (Status == StatusAtividade.EmAndamento)
            throw new DomainException("A atividade já está em andamento.");

        Status = StatusAtividade.EmAndamento;
    }

    public void Concluir()
    {
        if (Status == StatusAtividade.Concluida)
            throw new DomainException("A atividade já está concluída.");

        Status = StatusAtividade.Concluida;
        DataConclusao = DateTime.UtcNow;
    }

    public void Reabrir()
    {
        if (Status == StatusAtividade.Pendente)
            throw new DomainException("A atividade já está pendente.");

        Status = StatusAtividade.Pendente;
        DataConclusao = null;
    }

    // ── Lembretes (RF4) ───────────────────────────────────────────────────

    public Lembrete AdicionarLembrete(int diasAntes)
    {
        if (_lembretes.Any(l => l.DiasAntes == diasAntes))
            throw new DomainException($"Já existe um lembrete configurado para {diasAntes} dia(s) antes do prazo.");

        var lembrete = Lembrete.Criar(diasAntes);
        _lembretes.Add(lembrete);
        return lembrete;
    }

    public void RemoverLembrete(Guid lembreteId)
    {
        var lembrete = _lembretes.FirstOrDefault(l => l.Id == lembreteId)
            ?? throw new NotFoundException($"Lembrete '{lembreteId}' não encontrado nesta atividade.");

        _lembretes.Remove(lembrete);
    }

    // ── Anexos ────────────────────────────────────────────────────────────

    public void AdicionarAnexo(Anexo anexo)
    {
        if (anexo is null)
            throw new DomainException("O anexo não pode ser nulo.");

        _anexos.Add(anexo);
    }

    public Anexo ObterAnexo(Guid anexoId) =>
        _anexos.FirstOrDefault(a => a.Id == anexoId)
            ?? throw new NotFoundException($"Anexo '{anexoId}' não encontrado nesta atividade.");

    public void RemoverAnexo(Guid anexoId)
    {
        var anexo = _anexos.FirstOrDefault(a => a.Id == anexoId)
            ?? throw new NotFoundException($"Anexo '{anexoId}' não encontrado nesta atividade.");

        _anexos.Remove(anexo);
    }

    // ── Sub-atividades ────────────────────────────────────────────────────

    public SubAtividade AdicionarSubAtividade(string titulo, string? descricao)
    {
        var proximaOrdem = _subAtividades.Count + 1;
        var sub = SubAtividade.Criar(titulo, descricao, proximaOrdem);
        _subAtividades.Add(sub);
        return sub;
    }

    public SubAtividade ObterSubAtividade(Guid subAtividadeId) =>
        _subAtividades.FirstOrDefault(s => s.Id == subAtividadeId)
            ?? throw new NotFoundException($"Etapa '{subAtividadeId}' não encontrada nesta atividade.");

    public void AtualizarSubAtividade(Guid subAtividadeId, string titulo, string? descricao, StatusSubAtividade status)
    {
        var sub = ObterSubAtividade(subAtividadeId);
        sub.Atualizar(titulo, descricao, status);
    }

    public void RemoverSubAtividade(Guid subAtividadeId)
    {
        var sub = _subAtividades.FirstOrDefault(s => s.Id == subAtividadeId)
            ?? throw new NotFoundException($"Etapa '{subAtividadeId}' não encontrada nesta atividade.");

        _subAtividades.Remove(sub);

        for (var i = 0; i < _subAtividades.Count; i++)
            _subAtividades[i].ReordenarPara(i + 1);
    }

    public void ReordenarSubAtividades(IEnumerable<Guid> idsNaOrdemDesejada)
    {
        var ids = idsNaOrdemDesejada.ToList();

        if (ids.Count != _subAtividades.Count)
            throw new DomainException("A lista de reordenação deve conter todas as etapas da atividade.");

        if (ids.Distinct().Count() != ids.Count)
            throw new DomainException("A lista de reordenação contém identificadores duplicados.");

        for (var i = 0; i < ids.Count; i++)
        {
            var sub = ObterSubAtividade(ids[i]);
            sub.ReordenarPara(i + 1);
        }
    }

    // ── Validações privadas ───────────────────────────────────────────────

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("O título da atividade é obrigatório.");

        if (titulo.Length > TituloMaxLength)
            throw new DomainException($"O título não pode ter mais de {TituloMaxLength} caracteres.");
    }

    private static void ValidarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new DomainException("A descrição da atividade é obrigatória.");

        if (descricao.Length > DescricaoMaxLength)
            throw new DomainException($"A descrição não pode ter mais de {DescricaoMaxLength} caracteres.");
    }
}
