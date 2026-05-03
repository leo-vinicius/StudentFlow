using Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Domain.Entities;

public class Usuario
{
    public const int NomeMaxLength = 100;
    public const int EmailMaxLength = 254;

    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }

    private Usuario() { }

    private Usuario(Guid id, string nome, string email, string senhaHash)
    {
        Id = id;
        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        DataCriacao = DateTime.UtcNow;
    }

    public static Usuario Criar(string nome, string email, string senhaHash)
    {
        ValidarNome(nome);
        ValidarEmail(email);

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("O hash da senha não pode ser vazio.");

        return new Usuario(Guid.NewGuid(), nome.Trim(), email.Trim().ToLowerInvariant(), senhaHash);
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome é obrigatório.");

        if (nome.Length > NomeMaxLength)
            throw new DomainException($"O nome não pode ter mais de {NomeMaxLength} caracteres.");
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("O e-mail é obrigatório.");

        if (email.Length > EmailMaxLength)
            throw new DomainException($"O e-mail não pode ter mais de {EmailMaxLength} caracteres.");

        if (!EmailRegex.IsMatch(email))
            throw new DomainException("O e-mail informado não é válido.");
    }
}
