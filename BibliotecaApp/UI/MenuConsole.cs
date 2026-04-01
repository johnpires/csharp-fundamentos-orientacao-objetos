using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp.UI;

/// <summary>
/// Interface de usuário via console para o sistema de biblioteca.
/// Demonstra: tratamento de exceções, loops, switch expressions e menus interativos.
/// </summary>
public class MenuConsole
{
    private readonly Catalogo _catalogo;
    private readonly GestaoEmprestimos _gestao;
    private readonly List<Usuario> _usuarios;

    public MenuConsole()
    {
        _catalogo = new Catalogo();
        _gestao = new GestaoEmprestimos(_catalogo);
        _usuarios = new List<Usuario>();
        InicializarDados();
    }

    private void InicializarDados()
    {
        // Acervo inicial
        _catalogo.AdicionarItem(new Livro("Clean Code", "Robert C. Martin", 2008, "978-0132350884", 431, "Prentice Hall"));
        _catalogo.AdicionarItem(new Livro("C# in Depth", "Jon Skeet", 2019, "978-1617294532", 528, "Manning"));
        _catalogo.AdicionarItem(new Livro("Design Patterns", "Gang of Four", 1994, "978-0201633610", 395, "Addison-Wesley"));
        _catalogo.AdicionarItem(new Livro("The Pragmatic Programmer", "Hunt & Thomas", 2019, "978-0135957059", 352, "Addison-Wesley"));
        _catalogo.AdicionarItem(new Livro("Domain-Driven Design", "Eric Evans", 2003, "978-0321125217", 560, "Addison-Wesley"));
        _catalogo.AdicionarItem(new Revista("dotNET Magazine", "Devmedia", 2023, 120));
        _catalogo.AdicionarItem(new Revista("MSDN Magazine", "Microsoft", 2022, 85));

        // Usuários iniciais
        _usuarios.Add(new Usuario("Alice Silva", "alice@email.com"));
        _usuarios.Add(new Usuario("Bruno Costa", "bruno@email.com"));
        _usuarios.Add(new Usuario("Carol Oliveira", "carol@email.com"));
    }

    public void Iniciar()
    {
        ExibirBemVindo();

        bool continuar = true;
        while (continuar)
        {
            ExibirMenuPrincipal();
            string? opcao = Console.ReadLine()?.Trim();

            try
            {
                continuar = ProcessarOpcao(opcao ?? "");
            }
            catch (InvalidOperationException ex)
            {
                Erro(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Erro($"Dados inválidos: {ex.Message}");
            }
            catch (FormatException)
            {
                Erro("Formato inválido. Por favor, digite um número.");
            }
            catch (IndexOutOfRangeException)
            {
                Erro("Opção fora do intervalo.");
            }

            if (continuar)
            {
                Console.WriteLine("\n  Pressione qualquer tecla para continuar...");
                Console.ReadKey(true);
            }
        }
    }

    private bool ProcessarOpcao(string opcao)
    {
        Console.Clear();
        return opcao switch
        {
            "1" => MenuAcervo(),
            "2" => MenuBuscar(),
            "3" => MenuEmprestar(),
            "4" => MenuDevolver(),
            "5" => MenuEmprestimos(),
            "6" => MenuUsuarios(),
            "7" => MenuEstatisticas(),
            "0" => Sair(),
            _ => OpcaoInvalida()
        };
    }

    private bool MenuAcervo()
    {
        Titulo("📚 ACERVO COMPLETO");
        var itens = _catalogo.ListarTodos().ToList();

        if (!itens.Any())
        {
            Console.WriteLine("  Acervo vazio.");
            return true;
        }

        foreach (var item in itens)
        {
            Console.WriteLine($"\n  {item}");
            Console.WriteLine($"  └─ {item.GetDetalhes()}");
        }
        return true;
    }

    private bool MenuBuscar()
    {
        Titulo("🔍 BUSCAR ITEM");
        Console.Write("  Digite o termo de busca: ");
        string termo = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrEmpty(termo))
        {
            Erro("Termo de busca não pode ser vazio.");
            return true;
        }

        var resultados = _catalogo.BuscarPorTitulo(termo).ToList();
        Console.WriteLine($"\n  {resultados.Count} resultado(s) para '{termo}':\n");

        if (!resultados.Any())
            Console.WriteLine("  Nenhum item encontrado.");
        else
            foreach (var item in resultados)
            {
                Console.WriteLine($"  {item}");
                Console.WriteLine($"  └─ {item.GetDetalhes()}");
            }

        return true;
    }

    private bool MenuEmprestar()
    {
        Titulo("📖 REALIZAR EMPRÉSTIMO");

        // Selecionar usuário
        var usuarios = _usuarios.Where(u => u.PodeEmprestar).ToList();
        if (!usuarios.Any()) { Erro("Nenhum usuário disponível para empréstimo."); return true; }

        Console.WriteLine("  Usuários disponíveis:");
        for (int i = 0; i < usuarios.Count; i++)
            Console.WriteLine($"  {i + 1}. {usuarios[i]}");

        Console.Write("\n  Selecione o usuário: ");
        int idxU = int.Parse(Console.ReadLine() ?? "0") - 1;
        if (idxU < 0 || idxU >= usuarios.Count) { Erro("Usuário inválido."); return true; }
        var usuario = usuarios[idxU];

        // Selecionar item
        var disponiveis = _catalogo.ListarDisponiveis().ToList();
        if (!disponiveis.Any()) { Erro("Nenhum item disponível para empréstimo."); return true; }

        Console.WriteLine("\n  Itens disponíveis:");
        for (int i = 0; i < disponiveis.Count; i++)
            Console.WriteLine($"  {i + 1}. {disponiveis[i].Titulo} ({disponiveis[i].GetTipo()})");

        Console.Write("\n  Selecione o item: ");
        int idxI = int.Parse(Console.ReadLine() ?? "0") - 1;
        if (idxI < 0 || idxI >= disponiveis.Count) { Erro("Item inválido."); return true; }
        var item = disponiveis[idxI];

        var emprestimo = _gestao.Emprestar(usuario, item.Id);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  ✅ Empréstimo realizado!");
        Console.WriteLine($"  📋 ID do Empréstimo: {emprestimo.Id}");
        Console.WriteLine($"  👤 Usuário: {emprestimo.Usuario.Nome}");
        Console.WriteLine($"  📚 Item: {emprestimo.Item.Titulo}");
        Console.WriteLine($"  📅 Devolução prevista: {emprestimo.DataPrevistaDevolucao:dd/MM/yyyy}");
        Console.ResetColor();
        return true;
    }

    private bool MenuDevolver()
    {
        Titulo("↩️  DEVOLVER ITEM");
        var ativos = _gestao.ListarEmprestimosAtivos().ToList();

        if (!ativos.Any()) { Console.WriteLine("  Nenhum empréstimo ativo."); return true; }

        Console.WriteLine("  Empréstimos ativos:");
        for (int i = 0; i < ativos.Count; i++)
        {
            var e = ativos[i];
            string status = e.EstaAtrasado ? $"⚠️ {e.DiasAtraso} dia(s) atrasado" : "✅ No prazo";
            Console.WriteLine($"  {i + 1}. [{e.Id}] {e.Usuario.Nome} — '{e.Item.Titulo}' | {status}");
            Console.WriteLine($"     Vence em: {e.DataPrevistaDevolucao:dd/MM/yyyy}");
        }

        Console.Write("\n  Selecione o empréstimo para devolver: ");
        int idx = int.Parse(Console.ReadLine() ?? "0") - 1;
        if (idx < 0 || idx >= ativos.Count) { Erro("Seleção inválida."); return true; }

        var emprestimoDevolucao = _gestao.Devolver(ativos[idx].Id);
        Console.ForegroundColor = emprestimoDevolucao.EstaAtrasado ? ConsoleColor.Yellow : ConsoleColor.Green;
        Console.WriteLine($"\n  ✅ '{emprestimoDevolucao.Item.Titulo}' devolvido com sucesso!");
        if (emprestimoDevolucao.EstaAtrasado)
            Console.WriteLine($"  ⚠️  Devolução com {emprestimoDevolucao.DiasAtraso} dia(s) de atraso.");
        Console.ResetColor();
        return true;
    }

    private bool MenuEmprestimos()
    {
        Titulo("📋 EMPRÉSTIMOS ATIVOS");
        var ativos = _gestao.ListarEmprestimosAtivos().ToList();

        if (!ativos.Any()) { Console.WriteLine("  Nenhum empréstimo ativo."); return true; }

        Console.WriteLine($"  Total: {ativos.Count} empréstimo(s)\n");
        foreach (var e in ativos)
        {
            string status = e.EstaAtrasado ? $"⚠️ ATRASADO ({e.DiasAtraso}d)" : "✅ No prazo";
            Console.WriteLine($"  [{e.Id}] {e.Usuario.Nome}");
            Console.WriteLine($"  └─ '{e.Item.Titulo}' | Vence: {e.DataPrevistaDevolucao:dd/MM/yyyy} | {status}");
        }
        return true;
    }

    private bool MenuUsuarios()
    {
        Titulo("👥 USUÁRIOS CADASTRADOS");
        foreach (var u in _usuarios.OrderBy(u => u.Nome))
            Console.WriteLine($"  {u}");
        return true;
    }

    private bool MenuEstatisticas()
    {
        _catalogo.ExibirEstatisticas();
        Console.WriteLine($"\n  Empréstimos ativos: {_gestao.TotalEmprestimosAtivos}");
        Console.WriteLine($"  Atrasados: {_gestao.ListarEmprestimosAtrasados().Count()}");
        return true;
    }

    private static bool OpcaoInvalida()
    {
        Erro("Opção inválida. Digite um número entre 0 e 7.");
        return true;
    }

    private static bool Sair()
    {
        Console.WriteLine("\n  Até logo! 👋  Obrigado por usar o Sistema de Biblioteca.\n");
        return false;
    }

    private static void ExibirBemVindo()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  ╔══════════════════════════════════════╗");
        Console.WriteLine("  ║   📚 SISTEMA DE GERENCIAMENTO DE     ║");
        Console.WriteLine("  ║          BIBLIOTECA v1.0              ║");
        Console.WriteLine("  ║   Projeto Final - C# Fundamentos      ║");
        Console.WriteLine("  ╚══════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine("\n  Sistema inicializado com dados de exemplo.");
        Console.WriteLine("  Pressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }

    private static void ExibirMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("\n  ╔══════════════════════════════╗");
        Console.WriteLine("  ║        MENU PRINCIPAL        ║");
        Console.WriteLine("  ╠══════════════════════════════╣");
        Console.WriteLine("  ║  1. Ver acervo               ║");
        Console.WriteLine("  ║  2. Buscar item              ║");
        Console.WriteLine("  ║  3. Realizar empréstimo      ║");
        Console.WriteLine("  ║  4. Devolver item            ║");
        Console.WriteLine("  ║  5. Ver empréstimos ativos   ║");
        Console.WriteLine("  ║  6. Ver usuários             ║");
        Console.WriteLine("  ║  7. Estatísticas             ║");
        Console.WriteLine("  ║  0. Sair                     ║");
        Console.WriteLine("  ╚══════════════════════════════╝");
        Console.Write("\n  Opção: ");
    }

    private static void Titulo(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n  {texto}");
        Console.WriteLine($"  {new string('─', texto.Length + 2)}");
        Console.ResetColor();
    }

    private static void Erro(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n  ❌ {mensagem}");
        Console.ResetColor();
    }
}
