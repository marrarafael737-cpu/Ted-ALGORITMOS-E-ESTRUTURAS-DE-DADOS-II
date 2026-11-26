# Locadora de Carros

Projeto do TED de Estruturas de Dados: um sistema de locadora de carros que roda localmente, feito em **C# (ASP.NET Core MVC)** com interface em **HTML, CSS e JavaScript**.

## Integrantes

- Enzo Gabriel
- Rafael Marra
- João Guilherme Mendes
- Kayk Lima da Silva
- Arthur Pietro

## Resumo do projeto

O sistema controla a frota de uma locadora: é possível cadastrar, listar e remover veículos, alugar (com cálculo do valor total pelas diárias) e devolver. Todos os dados ficam guardados em uma `List<Veiculo>` na memória, que é a **estrutura de dados linear** do trabalho. Não há banco de dados nem API externa.

## Algoritmos aplicados (sobre a `List<Veiculo>`)

| Tipo | Algoritmo | Onde está | Uso na tela |
|------|-----------|-----------|-------------|
| Ordenação | Insertion, Merge e Quick Sort | `Ordenacao.cs` | Ordena a frota por diária, ano ou modelo e mostra o número de comparações |
| Busca | Busca linear (por modelo) | `Busca.cs` | Procura um modelo e mostra quantos passos foram necessários |
| Busca | Busca binária (por Id) | `Busca.cs` | Procura um veículo pelo Id (lista ordenada por Id) e mostra os passos |
| Seleção | Filtro por categoria e disponibilidade | `Locadora.cs` (`Selecionar`) | Mostra só os veículos que atendem aos filtros |

## Arquivos do projeto

```
LocadoraCarros/
├── Program.cs                 # inicia o sistema
├── Veiculo.cs                 # classe do veículo
├── Locadora.cs                # lista da frota, cadastro, aluguel, ordenar e selecionar
├── Ordenacao.cs               # algoritmos de ordenação
├── Busca.cs                   # busca linear e binária
├── VeiculosController.cs      # liga a tela aos algoritmos
├── Properties/launchSettings.json   # configuração para abrir o navegador ao executar
├── Views/Index.cshtml         # tela em HTML
└── wwwroot/
    ├── site.css               # estilo
    └── site.js                # comportamentos da página
```

## Como executar

1. Abrir o arquivo `LocadoraCarros.csproj` no **Visual Studio 2022** (ou superior).
2. Executar com **F5** (ou Ctrl + F5).
3. O navegador abre com a tela da locadora.

## Testes (prints da execução)

Os prints da tela de execução estão no PDF do trabalho.
