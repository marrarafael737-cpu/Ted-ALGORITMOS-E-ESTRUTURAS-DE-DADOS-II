namespace LocadoraCarros;

// Algoritmos de busca vistos em sala (linear e binaria), aplicados em List<Veiculo>.
public class Busca
{
    // quantas posicoes foram verificadas na ultima busca (aparece na tela)
    public static int Passos;

    // Busca linear por modelo - O(n)
    public static int BuscaLinear(List<Veiculo> lista, string modeloBuscado)
    {
        Passos = 0;
        for (int i = 0; i < lista.Count; i++)
        {
            Passos++;
            if (string.Equals(lista[i].Modelo, modeloBuscado, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }

    // Busca binaria por Id - O(log n). A lista precisa estar ordenada pelo Id.
    public static int BuscaBinaria(List<Veiculo> lista, int idAlvo)
    {
        int menor = 0;
        int maior = lista.Count - 1;
        Passos = 0;

        while (menor <= maior)
        {
            Passos++;
            int meio = menor + (maior - menor) / 2;
            if (lista[meio].Id == idAlvo)
            {
                return meio;
            }
            if (lista[meio].Id < idAlvo)
            {
                menor = meio + 1;
            }
            else
            {
                maior = meio - 1;
            }
        }
        return -1;
    }
}
