using BibliotecaApp.Models;

namespace BibliotecaApp.Services;

/// <summary>
/// Registro imutável que representa um empréstimo.
/// Demonstra: Records do C# 9+.
/// </summary>
public record Emprestimo(
    string Id,
    Usuario Usuario,
    ItemBiblioteca Item,
    DateTime DataEmprestimo,
    DateTime DataPrevistaDevolucao
)
{
    public bool EstaAtrasado => DateTime.Now > DataPrevistaDevolucao;
    public int DiasAtraso => EstaAtrasado ? (int)(DateTime.Now - DataPrevistaDevolucao).TotalDays : 0;
}

/// <summary>
/// Gerencia os empréstimos e devoluções da biblioteca.
/// Demonstra: injeção de dependência simples, List, Records e validações.
/// </summary>
public class GestaoEmprestimos
{
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly Catalogo _catalogo;

    public int TotalEmprestimosAtivos => _emprestimos.Count;

    public GestaoEmprestimos(Catalogo catalogo)
    {
        _catalogo = catalogo ?? throw new ArgumentNullException(nameof(catalogo));
    }

    /// <summary>Realiza o empréstimo de um item para um usuário.</summary>
    public Emprestimo Emprestar(Usuario usuario, string itemId, int diasEmprestimo = 14)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        if (diasEmprestimo < 1 || diasEmprestimo > 60)
            throw new ArgumentOutOfRangeException(nameof(diasEmprestimo), "Prazo deve ser entre 1 e 60 dias.");

        var item = _catalogo.BuscarPorId(itemId)
            ?? throw new InvalidOperationException($"Item com ID '{itemId}' não encontrado no acervo.");

        if (!item.Disponivel)
            throw new InvalidOperationException($"'{item.Titulo}' não está disponível para empréstimo.");

        if (!usuario.PodeEmprestar)
            throw new InvalidOperationException(
                $"{usuario.Nome} atingiu o limite de {Usuario.LimiteEmprestimos} empréstimos simultâneos.");

        item.MarcarComoEmprestado();
        usuario.AdicionarEmprestimo(item.Id);

        var emprestimo = new Emprestimo(
            Id: Guid.NewGuid().ToString()[..8].ToUpper(),
            Usuario: usuario,
            Item: item,
            DataEmprestimo: DateTime.Now,
            DataPrevistaDevolucao: DateTime.Now.AddDays(diasEmprestimo)
        );

        _emprestimos.Add(emprestimo);
        return emprestimo;
    }

    /// <summary>Registra a devolução de um item emprestado.</summary>
    public Emprestimo Devolver(string emprestimoId)
    {
        var emprestimo = _emprestimos.FirstOrDefault(e => e.Id == emprestimoId)
            ?? throw new InvalidOperationException($"Empréstimo com ID '{emprestimoId}' não encontrado.");

        emprestimo.Item.MarcarComoDevolvido();
        emprestimo.Usuario.RemoverEmprestimo(emprestimo.Item.Id);
        _emprestimos.Remove(emprestimo);

        return emprestimo;
    }

    /// <summary>Lista todos os empréstimos ativos.</summary>
    public IEnumerable<Emprestimo> ListarEmprestimosAtivos() =>
        _emprestimos.OrderBy(e => e.DataPrevistaDevolucao).AsEnumerable();

    /// <summary>Lista empréstimos com data de devolução vencida.</summary>
    public IEnumerable<Emprestimo> ListarEmprestimosAtrasados() =>
        _emprestimos
            .Where(e => e.EstaAtrasado)
            .OrderBy(e => e.DataPrevistaDevolucao);

    /// <summary>Lista os empréstimos ativos de um usuário específico.</summary>
    public IEnumerable<Emprestimo> ListarEmprestimosPorUsuario(string usuarioId) =>
        _emprestimos.Where(e => e.Usuario.Id == usuarioId);
}
