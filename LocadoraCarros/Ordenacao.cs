namespace LocadoraCarros;

// Algoritmos de ordenacao vistos em sala, adaptados de int[] para Veiculo[].
// O criterio escolhido na tela pode ser "Diária", "Ano" ou "Modelo".
//
// Foram escolhidos 3 algoritmos que combinam com uma locadora:
// - Insertion Sort: bom para frotas pequenas ou quase ordenadas (ex.: entrou um carro novo)
// - Merge Sort: bom para frotas grandes, sempre O(n log n) e mantem a ordem dos empates
// - Quick Sort: o mais rapido na media para frotas grandes
public class Ordenacao
{
    // conta quantas comparacoes o algoritmo fez (aparece na tela)
    public static int Comparacoes;

    // retorna um numero maior que 0 se o primeiro for maior que o segundo,
    // 0 se forem iguais e um numero menor que 0 se o primeiro for menor
    public static int Comparar(Veiculo primeiro, Veiculo segundo, string criterio)
    {
        Comparacoes++;

        if (criterio == "Ano")
        {
            return primeiro.Ano - segundo.Ano;
        }
        if (criterio == "Modelo")
        {
            return string.Compare(primeiro.Modelo, segundo.Modelo, StringComparison.OrdinalIgnoreCase);
        }
        return primeiro.ValorDiaria - segundo.ValorDiaria;
    }

    // ---------------- INSERTION SORT ----------------
    public static void InsertionSort(Veiculo[] vetor, string criterio)
    {
        int n = vetor.Length;

        for (int i = 1; i < n; i++)
        {
            Veiculo chave = vetor[i];
            int j = i - 1;

            while (j >= 0 && Comparar(vetor[j], chave, criterio) > 0)
            {
                vetor[j + 1] = vetor[j];
                j = j - 1;
            }
            vetor[j + 1] = chave;
        }
    }

    // ---------------- MERGE SORT ----------------
    public static void MergeSort(Veiculo[] vetor, int esquerda, int direita, string criterio)
    {
        if (esquerda < direita)
        {
            int meio = esquerda + (direita - esquerda) / 2;
            MergeSort(vetor, esquerda, meio, criterio); //recursividade
            MergeSort(vetor, meio + 1, direita, criterio);

            Mesclar(vetor, esquerda, meio, direita, criterio);
        }
    }

    public static void Mesclar(Veiculo[] vetor, int esquerda, int meio, int direita, string criterio)
    {
        int tamanhoEsquerda = meio - esquerda + 1;
        int tamanhoDireita = direita - meio;

        Veiculo[] vetorEsquerda = new Veiculo[tamanhoEsquerda];
        Veiculo[] vetorDireita = new Veiculo[tamanhoDireita];

        Array.Copy(vetor, esquerda, vetorEsquerda, 0, tamanhoEsquerda);
        Array.Copy(vetor, meio + 1, vetorDireita, 0, tamanhoDireita);

        int i = 0, j = 0;
        int k = esquerda;

        while (i < tamanhoEsquerda && j < tamanhoDireita)
        {
            if (Comparar(vetorEsquerda[i], vetorDireita[j], criterio) <= 0)
            {
                vetor[k] = vetorEsquerda[i];
                i++;
            }
            else
            {
                vetor[k] = vetorDireita[j];
                j++;
            }
            k++;
        }
        while (i < tamanhoEsquerda)
        {
            vetor[k] = vetorEsquerda[i];
            i++;
            k++;
        }
        while (j < tamanhoDireita)
        {
            vetor[k] = vetorDireita[j];
            j++;
            k++;
        }
    }

    // ---------------- QUICK SORT ----------------
    public static void QuickSort(Veiculo[] vetor, int inicio, int fim, string criterio)
    {
        if (inicio < fim)
        {
            int indicePivo = Particionar(vetor, inicio, fim, criterio);

            QuickSort(vetor, inicio, indicePivo - 1, criterio);
            QuickSort(vetor, indicePivo + 1, fim, criterio);
        }
    }

    public static int Particionar(Veiculo[] vetor, int inicio, int fim, string criterio)
    {
        Veiculo pivo = vetor[fim];

        int i = inicio - 1;
        for (int j = inicio; j < fim; j++)
        {
            if (Comparar(vetor[j], pivo, criterio) <= 0)
            {
                i++;
                Trocar(vetor, i, j);
            }
        }
        Trocar(vetor, i + 1, fim);
        return i + 1;
    }

    public static void Trocar(Veiculo[] vetor, int i, int j)
    {
        Veiculo temporario = vetor[i];
        vetor[i] = vetor[j];
        vetor[j] = temporario;
    }
}
