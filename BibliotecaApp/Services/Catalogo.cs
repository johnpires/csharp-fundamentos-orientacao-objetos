using BibliotecaApp.Models;

namespace BibliotecaApp.Services;

/// <summary>
/// Gerencia o acervo completo da biblioteca.
/// Demonstra: Dictionary, LINQ, generics e métodos com IEnumerable.
/// </summary>
public class Catalogo
{
    private readonly Dictionary<string, ItemBiblioteca> _acervo = new();

    public int TotalItens => _acervo.Count;
    public int TotalDisponiveis => _acervo.Values.Count(i => i.Disponivel);
    public int TotalEmprestados => TotalItens - TotalDisponiveis;

    /// <summary>Adiciona um novo item ao acervo.</summary>
    public void AdicionarItem(ItemBiblioteca item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_acervo.ContainsKey(item.Id))
            throw new InvalidOperationException($"Item com ID '{item.Id}' já existe no acervo.");

        _acervo[item.Id] = item;
    }

    /// <summary>Busca um item por ID. Retorna null se não encontrado.</summary>
    public ItemBiblioteca? BuscarPorId(string id) =>
        _acervo.TryGetValue(id, out var item) ? item : null;

    /// <summary>Busca itens pelo título (case-insensitive, correspondência parcial).</summary>
    public IEnumerable<ItemBiblioteca> BuscarPorTitulo(string termo) =>
        _acervo.Values
            .Where(i => i.Titulo.Contains(termo, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.Titulo);

    /// <summary>Lista todos os livros ordenados por título.</summary>
    public IEnumerable<Livro> ListarLivros() =>
        _acervo.Values.OfType<Livro>().OrderBy(l => l.Titulo);

    /// <summary>Lista todas as revistas ordenadas por título.</summary>
    public IEnumerable<Revista> ListarRevistas() =>
        _acervo.Values.OfType<Revista>().OrderBy(r => r.Titulo);

    /// <summary>Lista apenas os itens disponíveis para empréstimo.</summary>
    public IEnumerable<ItemBiblioteca> ListarDisponiveis() =>
        _acervo.Values.Where(i => i.Disponivel).OrderBy(i => i.Titulo);

    /// <summary>Lista todos os itens do acervo ordenados por título.</summary>
    public IEnumerable<ItemBiblioteca> ListarTodos() =>
        _acervo.Values.OrderBy(i => i.GetTipo()).ThenBy(i => i.Titulo);

    /// <summary>Exibe estatísticas do acervo no console.</summary>
    public void ExibirEstatisticas()
    {
        int livros = _acervo.Values.OfType<Livro>().Count();
        int revistas = _acervo.Values.OfType<Revista>().Count();

        Console.WriteLine("\n╔══════════════════════════════════╗");
        Console.WriteLine("║       📊 Estatísticas            ║");
        Console.WriteLine("╠══════════════════════════════════╣");
        Console.WriteLine($"║  Total de itens:     {TotalItens,-12}║");
        Console.WriteLine($"║  Disponíveis:        {TotalDisponiveis,-12}║");
        Console.WriteLine($"║  Emprestados:        {TotalEmprestados,-12}║");
        Console.WriteLine($"║  Livros:             {livros,-12}║");
        Console.WriteLine($"║  Revistas:           {revistas,-12}║");
        Console.WriteLine("╚══════════════════════════════════╝");
    }
}
