# Sistema de Gerenciamento de Biblioteca

Projeto final do curso **C# Fundamentos + Orientação a Objetos** da plataforma [DestinoDev](https://destinodev.com).

## 📚 Sobre o Projeto

Sistema de gerenciamento de biblioteca em C# que demonstra os quatro pilares da Programação Orientada a Objetos:

- **Encapsulamento** — Classes com propriedades e métodos controlados
- **Herança** — `Livro` e `Revista` herdam de `ItemBiblioteca`
- **Polimorfismo** — Comportamentos diferentes para o mesmo método base
- **Abstração** — Classes e métodos abstratos modelando o domínio

## 🛠️ Tecnologias

- **C# 12** (.NET 8)
- Console Application
- LINQ e Generics
- Records (C# 9+)
- Padrão de arquitetura em camadas (Models / Services / UI)

## 📋 Funcionalidades

- ✅ Cadastro de livros e revistas no acervo
- ✅ Busca por título (case-insensitive)
- ✅ Realização de empréstimos com controle de prazo
- ✅ Devolução com detecção de atraso
- ✅ Listagem de empréstimos ativos
- ✅ Estatísticas do acervo
- ✅ Controle de limite de 3 empréstimos por usuário
- ✅ Validação de disponibilidade antes de emprestar
- ✅ Interface de console interativa com menus

## 🚀 Como Executar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado

### Instalação

```bash
# Clonar o repositório
git clone <seu-repositorio>
cd csharp-fundamentos-orientacao-objetos

# Restaurar dependências
dotnet restore

# Compilar
dotnet build

# Executar
dotnet run --project BibliotecaApp
```

## 📁 Estrutura do Projeto

```
csharp-fundamentos-orientacao-objetos/
├── BibliotecaApp/
│   ├── BibliotecaApp.csproj
│   ├── Program.cs                    # Ponto de entrada
│   ├── Models/
│   │   ├── ItemBiblioteca.cs         # Classe abstrata base
│   │   ├── Livro.cs                  # Herda de ItemBiblioteca
│   │   ├── Revista.cs                # Herda de ItemBiblioteca
│   │   └── Usuario.cs                # Usuário da biblioteca
│   ├── Services/
│   │   ├── Catalogo.cs               # Gerencia o acervo
│   │   └── GestaoEmprestimos.cs      # Gerencia empréstimos
│   └── UI/
│       └── MenuConsole.cs            # Interface de console
├── .gitignore
└── README.md
```

## 🏗️ Arquitetura

### Diagrama de Classes (simplificado)

```
ItemBiblioteca (abstract)
├── + Id: string
├── + Titulo: string
├── + AnoPublicacao: int
├── + Disponivel: bool
├── + MarcarComoEmprestado()
├── + MarcarComoDevolvido()
├── # GetTipo(): string (abstract)
└── # GetDetalhes(): string (abstract)
    ├── Livro
    │   ├── + Autor: string
    │   ├── + ISBN: string
    │   └── + NumeroPaginas: int
    └── Revista
        ├── + Editora: string
        └── + NumeroEdicao: int

Usuario
├── + Id: string
├── + Nome: string
├── + Email: string
├── + EmprestimosAtivos: List<string>
└── + PodeEmprestar: bool (computed)

Catalogo
├── - _acervo: Dictionary<string, ItemBiblioteca>
├── + AdicionarItem(item)
├── + BuscarPorId(id): ItemBiblioteca?
├── + BuscarPorTitulo(termo): IEnumerable
├── + ListarDisponiveis(): IEnumerable
└── + ExibirEstatisticas()

GestaoEmprestimos
├── - _emprestimos: List<Emprestimo>
├── + Emprestar(usuario, itemId): Emprestimo
├── + Devolver(emprestimoId)
└── + ListarEmprestimosAtivos(): IEnumerable
```

## 📖 Conceitos de C# Utilizados

| Conceito | Onde é Usado |
|----------|-------------|
| Classes abstratas | `ItemBiblioteca` |
| Herança | `Livro : ItemBiblioteca`, `Revista : ItemBiblioteca` |
| Records | `Emprestimo` (imutável por natureza) |
| Generics | `List<T>`, `Dictionary<TKey, TValue>` |
| LINQ | Filtragem e ordenação do acervo |
| Properties | Encapsulamento em todas as classes |
| Exceptions | Validações de negócio |
| `IEnumerable<T>` | Retorno de coleções |
| `IReadOnlyList<T>` | Exposição segura de listas |
| Nullable types | `ItemBiblioteca?` em buscas |
| Pattern matching | `is` e `switch` expressions |

## 📝 Exemplos de Uso

```csharp
// Criar acervo
var catalogo = new Catalogo();
catalogo.AdicionarItem(new Livro("Clean Code", "Robert Martin", 2008, "978-0132350884", 431));
catalogo.AdicionarItem(new Revista("dotNET Magazine", "Devmedia", 2023, 120));

// Criar usuário
var usuario = new Usuario("Alice", "alice@email.com");

// Realizar empréstimo
var gestao = new GestaoEmprestimos(catalogo);
var livro = catalogo.BuscarPorTitulo("Clean Code").First();
gestao.Emprestar(usuario, livro.Id);

// Listar empréstimos com LINQ
var atrasados = gestao.ListarEmprestimosAtrasados()
    .OrderBy(e => e.DataPrevistaDevolucao)
    .ToList();
```

## 🎓 Próximos Passos

Após este projeto, recomendamos:

1. **Adicionar persistência** com arquivo JSON ou SQLite (`System.Text.Json` ou `EF Core`)
2. **Escrever testes** com xUnit e Moq
3. **Criar uma Web API** com ASP.NET Core para expor o sistema via HTTP
4. **Implementar autenticação** de usuários

---

Desenvolvido como projeto final do curso **C# Fundamentos + Orientação a Objetos** na [DestinoDev](https://destinodev.com) 🚀
