namespace BibliotecaApp.Models;

/// <summary>
/// Representa um usuário cadastrado na biblioteca.
/// Demonstra: encapsulamento, propriedades calculadas e coleções.
/// </summary>
public class Usuario
{
    public const int LimiteEmprestimos = 3;

    public string Id { get; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public DateTime DataCadastro { get; }

    private readonly List<string> _emprestimosAtivos = new();
    public IReadOnlyList<string> EmprestimosAtivos => _emprestimosAtivos.AsReadOnly();

    /// <summary>Indica se o usuário pode realizar mais empréstimos.</summary>
    public bool PodeEmprestar => _emprestimosAtivos.Count < LimiteEmprestimos;

    public int TotalEmprestimosAtivos => _emprestimosAtivos.Count;

    public Usuario(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio.", nameof(nome));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email inválido.", nameof(email));

        Id = Guid.NewGuid().ToString()[..8].ToUpper();
        Nome = nome.Trim();
        Email = email.Trim().ToLower();
        DataCadastro = DateTime.Now;
    }

    internal void AdicionarEmprestimo(string itemId) => _emprestimosAtivos.Add(itemId);
    internal void RemoverEmprestimo(string itemId) => _emprestimosAtivos.Remove(itemId);

    public override string ToString() =>
        $"[{Id}] {Nome} ({Email}) — {TotalEmprestimosAtivos}/{LimiteEmprestimos} empréstimo(s)";
}
