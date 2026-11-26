using Microsoft.AspNetCore.Mvc;

namespace LocadoraCarros;

public class VeiculosController : Controller
{
    // Tela principal: mostra a frota e aplica ordenacao, selecao e busca conforme o que o usuario escolheu
    public IActionResult Index(string algoritmo, string criterio, string categoria, bool apenasDisponiveis, string modeloBuscado, int idBuscado)
    {
        if (criterio == null || criterio == "")
        {
            criterio = "Diária";
        }

        // 1) ORDENACAO
        List<Veiculo> lista;
        if (algoritmo == null || algoritmo == "")
        {
            lista = Locadora.ListarFrota();
        }
        else
        {
            lista = Locadora.Ordenar(algoritmo, criterio);
            ViewBag.ResultadoOrdenacao = $"Ordenado por {criterio} com {algoritmo}: {Ordenacao.Comparacoes} comparações.";
        }

        // 2) SELECAO (filtros)
        lista = Locadora.Selecionar(lista, categoria, apenasDisponiveis);

        // 3) BUSCA LINEAR por modelo (na lista que esta na tela)
        ViewBag.IdDestaque = 0;
        if (modeloBuscado != null && modeloBuscado != "")
        {
            int posicao = Busca.BuscaLinear(lista, modeloBuscado);
            if (posicao == -1)
            {
                ViewBag.ResultadoLinear = $"[Linear] Modelo {modeloBuscado} não encontrado ({Busca.Passos} passos).";
            }
            else
            {
                Veiculo encontrado = lista[posicao];
                ViewBag.ResultadoLinear = $"[Linear] {encontrado.Marca} {encontrado.Modelo} encontrado na posição {posicao + 1} em {Busca.Passos} passos.";
                ViewBag.IdDestaque = encontrado.Id;
            }
        }

        // 4) BUSCA BINARIA por Id (na lista da frota, que esta ordenada por Id)
        if (idBuscado > 0)
        {
            Veiculo veiculo = Locadora.BuscarPorId(idBuscado);
            if (veiculo == null)
            {
                ViewBag.ResultadoBinaria = $"[Binária] Veículo com Id {idBuscado} não encontrado ({Busca.Passos} passos).";
            }
            else
            {
                ViewBag.ResultadoBinaria = $"[Binária] {veiculo.Marca} {veiculo.Modelo} (Id {veiculo.Id}) encontrado em {Busca.Passos} passos.";
                ViewBag.IdDestaque = veiculo.Id;
            }
        }

        // guarda as opcoes escolhidas para a tela lembrar delas
        ViewBag.Algoritmo = algoritmo;
        ViewBag.Criterio = criterio;
        ViewBag.Categoria = categoria;
        ViewBag.ApenasDisponiveis = apenasDisponiveis;
        ViewBag.ModeloBuscado = modeloBuscado;

        // mensagens da ultima operacao (cadastro, aluguel, etc.) - aparecem uma vez so
        ViewBag.MensagemSucesso = Locadora.MensagemSucesso;
        ViewBag.MensagemErro = Locadora.MensagemErro;
        Locadora.MensagemSucesso = "";
        Locadora.MensagemErro = "";

        return View("~/Views/Index.cshtml", lista);
    }

    [HttpPost]
    public IActionResult Cadastrar(string placa, string marca, string modelo, int ano, string categoria, int valorDiaria)
    {
        Locadora.Cadastrar(placa, marca, modelo, ano, categoria, valorDiaria);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remover(int id)
    {
        Locadora.Remover(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Alugar(int id, string cliente, int dias)
    {
        Locadora.Alugar(id, cliente, dias);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Devolver(int id)
    {
        Locadora.Devolver(id);
        return RedirectToAction("Index");
    }
}
