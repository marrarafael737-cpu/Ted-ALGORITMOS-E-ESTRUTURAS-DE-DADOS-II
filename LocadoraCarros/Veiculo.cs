namespace LocadoraCarros;

public class Veiculo
{
    public int Id { get; set; }
    public string Placa { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Ano { get; set; }
    public string Categoria { get; set; }
    public int ValorDiaria { get; set; }

    // dados do aluguel
    public bool Disponivel { get; set; }
    public string Cliente { get; set; }
    public int DiasAlugados { get; set; }

    public Veiculo(int id, string placa, string marca, string modelo, int ano, string categoria, int valorDiaria)
    {
        Id = id;
        Placa = placa;
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
        Categoria = categoria;
        ValorDiaria = valorDiaria;
        Disponivel = true;
    }

    public int TotalAluguel()
    {
        return ValorDiaria * DiasAlugados;
    }
}
