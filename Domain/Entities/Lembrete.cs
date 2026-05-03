using Domain.Exceptions;

namespace Domain.Entities;

public class Lembrete
{
    public const int DiasAntesMinimo = 1;
    public const int DiasAntesMaximo = 365;

    public Guid Id { get; private set; }
    public int DiasAntes { get; private set; }
    public DateTime DataCriacao { get; private set; }

    private Lembrete() { }

    private Lembrete(Guid id, int diasAntes)
    {
        Id = id;
        DiasAntes = diasAntes;
        DataCriacao = DateTime.UtcNow;
    }

    internal static Lembrete Criar(int diasAntes)
    {
        if (diasAntes < DiasAntesMinimo || diasAntes > DiasAntesMaximo)
            throw new DomainException($"O lembrete deve ser configurado entre {DiasAntesMinimo} e {DiasAntesMaximo} dias antes.");

        return new Lembrete(Guid.NewGuid(), diasAntes);
    }
}
