namespace LocadoraCarros;

// Guarda a frota em uma List<Veiculo> (estrutura de dados linear).
// A lista sempre fica em ordem crescente de Id, por isso a busca binaria por Id funciona.
public class Locadora
{
    public static List<Veiculo> Frota = new List<Veiculo>();
    public static int ProximoId = 1;

    // mensagens que aparecem na tela depois de cada operacao
    public static string MensagemSucesso = "";
    public static string MensagemErro = "";

    public static void CarregarExemplos()
    {
        Cadastrar("ABC1D23", "Fiat", "Mobi", 2022, "Econômico", 110);
        Cadastrar("BCD2E34", "Chevrolet", "Onix", 2023, "Econômico", 130);
        Cadastrar("CDE3F45", "Hyundai", "HB20", 2021, "Econômico", 120);
        Cadastrar("DEF4G56", "Volkswagen", "Polo", 2023, "Econômico", 150);
        Cadastrar("EFG5H67", "Toyota", "Corolla", 2022, "Sedan", 220);
        Cadastrar("FGH6I78", "Honda", "Civic", 2021, "Sedan", 210);
        Cadastrar("GHI7J89", "Jeep", "Compass", 2023, "SUV", 320);
        Cadastrar("HIJ8K90", "Fiat", "Strada", 2022, "Utilitário", 180);
        Cadastrar("IJK9L01", "Toyota", "Hilux", 2023, "Utilitário", 380);
        Cadastrar("JKL0M12", "BMW", "320i", 2022, "Luxo", 520);

        MensagemSucesso = ""; // os exemplos nao precisam de mensagem na tela
    }

    // devolve uma copia da lista (assim a ordem original nunca e alterada pelas ordenacoes)
    public static List<Veiculo> ListarFrota()
    {
        List<Veiculo> copia = new List<Veiculo>();
        foreach (Veiculo veiculo in Frota)
        {
            copia.Add(veiculo);
        }
        return copia;
    }

    // ---------------- CADASTRO ----------------
    public static void Cadastrar(string placa, string marca, string modelo, int ano, string categoria, int valorDiaria)
    {
        if (placa == null || marca == null || modelo == null)
        {
            MensagemErro = "Preencha placa, marca e modelo.";
            return;
        }
        if (ano < 1990 || ano > 2027)
        {
            MensagemErro = "Informe um ano válido.";
            return;
        }
        if (valorDiaria <= 0)
        {
            MensagemErro = "O valor da diária deve ser maior que zero.";
            return;
        }

        // nao permite placa repetida
        for (int i = 0; i < Frota.Count; i++)
        {
            if (Frota[i].Placa == placa)
            {
                MensagemErro = "Já existe um veículo cadastrado com essa placa.";
                return;
            }
        }

        Veiculo novoVeiculo = new Veiculo(ProximoId, placa, marca, modelo, ano, categoria, valorDiaria);
        Frota.Add(novoVeiculo);
        ProximoId++;

        MensagemSucesso = $"{marca} {modelo} cadastrado na frota.";
    }

    // ---------------- BUSCA POR ID (busca binaria) ----------------
    public static Veiculo BuscarPorId(int id)
    {
        int posicao = Busca.BuscaBinaria(Frota, id);
        if (posicao == -1)
        {
            return null;
        }
        return Frota[posicao];
    }

    // ---------------- REMOVER ----------------
    public static void Remover(int id)
    {
        int posicao = Busca.BuscaBinaria(Frota, id);
        if (posicao == -1)
        {
            MensagemErro = "Veículo não encontrado.";
            return;
        }

        Veiculo veiculo = Frota[posicao];
        if (!veiculo.Disponivel)
        {
            MensagemErro = "Devolva o veículo antes de removê-lo da frota.";
            return;
        }

        Frota.RemoveAt(posicao);
        MensagemSucesso = $"{veiculo.Marca} {veiculo.Modelo} ({veiculo.Placa}) removido da frota.";
    }

    // ---------------- ALUGUEL ----------------
    public static void Alugar(int id, string cliente, int dias)
    {
        Veiculo veiculo = BuscarPorId(id);
        if (veiculo == null)
        {
            MensagemErro = "Veículo não encontrado.";
            return;
        }
        if (!veiculo.Disponivel)
        {
            MensagemErro = "Este veículo já está alugado.";
            return;
        }
        if (cliente == null)
        {
            MensagemErro = "Informe o nome do cliente.";
            return;
        }
        if (dias <= 0)
        {
            MensagemErro = "A quantidade de diárias deve ser maior que zero.";
            return;
        }

        veiculo.Disponivel = false;
        veiculo.Cliente = cliente;
        veiculo.DiasAlugados = dias;

        MensagemSucesso = $"{veiculo.Marca} {veiculo.Modelo} alugado para {cliente} por {dias} diária(s). Total: R$ {veiculo.TotalAluguel()}.";
    }

    public static void Devolver(int id)
    {
        Veiculo veiculo = BuscarPorId(id);
        if (veiculo == null)
        {
            MensagemErro = "Veículo não encontrado.";
            return;
        }
        if (veiculo.Disponivel)
        {
            MensagemErro = "Este veículo não está alugado.";
            return;
        }

        int totalCobrado = veiculo.TotalAluguel();
        string cliente = veiculo.Cliente;

        veiculo.Disponivel = true;
        veiculo.Cliente = null;
        veiculo.DiasAlugados = 0;

        MensagemSucesso = $"{veiculo.Marca} {veiculo.Modelo} devolvido por {cliente}. Valor cobrado: R$ {totalCobrado}.";
    }

    // ---------------- ORDENACAO ----------------
    public static List<Veiculo> Ordenar(string algoritmo, string criterio)
    {
        // copia a lista para um vetor, porque os algoritmos de sala ordenam vetores
        Veiculo[] vetor = new Veiculo[Frota.Count];
        for (int i = 0; i < Frota.Count; i++)
        {
            vetor[i] = Frota[i];
        }

        Ordenacao.Comparacoes = 0;

        if (algoritmo == "Insertion Sort")
        {
            Ordenacao.InsertionSort(vetor, criterio);
        }
        else if (algoritmo == "Merge Sort")
        {
            Ordenacao.MergeSort(vetor, 0, vetor.Length - 1, criterio);
        }
        else if (algoritmo == "Quick Sort")
        {
            Ordenacao.QuickSort(vetor, 0, vetor.Length - 1, criterio);
        }

        // devolve o vetor ordenado como lista
        List<Veiculo> ordenados = new List<Veiculo>();
        for (int i = 0; i < vetor.Length; i++)
        {
            ordenados.Add(vetor[i]);
        }
        return ordenados;
    }

    // ---------------- SELECAO ----------------
    // percorre a lista e separa apenas os veiculos que atendem aos filtros escolhidos
    public static List<Veiculo> Selecionar(List<Veiculo> lista, string categoria, bool apenasDisponiveis)
    {
        List<Veiculo> selecionados = new List<Veiculo>();

        foreach (Veiculo veiculo in lista)
        {
            bool categoriaServe = categoria == null || categoria == "" || veiculo.Categoria == categoria;
            bool disponibilidadeServe = !apenasDisponiveis || veiculo.Disponivel;

            if (categoriaServe && disponibilidadeServe)
            {
                selecionados.Add(veiculo);
            }
        }

        return selecionados;
    }
}
