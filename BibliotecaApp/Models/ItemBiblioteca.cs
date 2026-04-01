namespace BibliotecaApp.Models;

/// <summary>
/// Classe base abstrata para todos os itens do acervo da biblioteca.
/// Demonstra: classes abstratas, encapsulamento e métodos abstratos.
/// </summary>
public abstract class ItemBiblioteca
{
    public string Id { get; }
    public string Titulo { get; set; }
    public int AnoPublicacao { get; set; }
    public bool Disponivel { get; private set; }

    protected ItemBiblioteca(string titulo, int anoPublicacao)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("Título não pode ser vazio.", nameof(titulo));

        if (anoPublicacao < 1000 || anoPublicacao > DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(nameof(anoPublicacao), "Ano de publicação inválido.");

        Id = Guid.NewGuid().ToString()[..8].ToUpper();
        Titulo = titulo.Trim();
        AnoPublicacao = anoPublicacao;
        Disponivel = true;
    }

    /// <summary>Marca o item como emprestado.</summary>
    public void MarcarComoEmprestado()
    {
        if (!Disponivel)
            throw new InvalidOperationException($"'{Titulo}' já está emprestado.");
        Disponivel = false;
    }

    /// <summary>Marca o item como devolvido e disponível.</summary>
    public void MarcarComoDevolvido()
    {
        if (Disponivel)
            throw new InvalidOperationException($"'{Titulo}' não está emprestado.");
        Disponivel = true;
    }

    /// <summary>Retorna o tipo do item (Livro, Revista, etc.).</summary>
    public abstract string GetTipo();

    /// <summary>Retorna detalhes específicos do tipo de item.</summary>
    public abstract string GetDetalhes();

    public override string ToString()
    {
        string status = Disponivel ? "✅ Disponível" : "❌ Emprestado";
        return $"[{Id}] {GetTipo()}: {Titulo} ({AnoPublicacao}) — {status}";
    }
}
