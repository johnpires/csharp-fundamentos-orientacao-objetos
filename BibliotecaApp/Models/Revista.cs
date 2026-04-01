namespace BibliotecaApp.Models;

/// <summary>
/// Representa uma revista no acervo da biblioteca.
/// Demonstra: herança e especialização de comportamento.
/// </summary>
public class Revista : ItemBiblioteca
{
    public string Editora { get; set; }
    public int NumeroEdicao { get; set; }
    public string? ISSN { get; set; }

    public Revista(string titulo, string editora, int anoPublicacao, int numeroEdicao, string? issn = null)
        : base(titulo, anoPublicacao)
    {
        if (string.IsNullOrWhiteSpace(editora))
            throw new ArgumentException("Editora não pode ser vazia.", nameof(editora));

        Editora = editora.Trim();
        NumeroEdicao = numeroEdicao;
        ISSN = issn?.Trim();
    }

    public override string GetTipo() => "Revista";

    public override string GetDetalhes() =>
        $"Editora: {Editora} | Edição: {NumeroEdicao}" +
        (ISSN != null ? $" | ISSN: {ISSN}" : "");
}
