namespace BibliotecaApp.Models;

/// <summary>
/// Representa um livro no acervo da biblioteca.
/// Demonstra: herança de classe abstrata e override de métodos.
/// </summary>
public class Livro : ItemBiblioteca
{
    public string Autor { get; set; }
    public string ISBN { get; set; }
    public int NumeroPaginas { get; set; }
    public string? Editora { get; set; }

    public Livro(string titulo, string autor, int anoPublicacao, string isbn, int numeroPaginas, string? editora = null)
        : base(titulo, anoPublicacao)
    {
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("Autor não pode ser vazio.", nameof(autor));

        Autor = autor.Trim();
        ISBN = isbn.Trim();
        NumeroPaginas = numeroPaginas;
        Editora = editora?.Trim();
    }

    public override string GetTipo() => "Livro";

    public override string GetDetalhes() =>
        $"Autor: {Autor} | ISBN: {ISBN} | {NumeroPaginas} páginas" +
        (Editora != null ? $" | Editora: {Editora}" : "");
}
