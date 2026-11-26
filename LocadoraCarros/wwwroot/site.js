document.addEventListener("DOMContentLoaded", function () {

    // pede confirmacao antes de enviar os formularios marcados com data-confirmar (ex.: remover veiculo)
    var formulariosComConfirmacao = document.querySelectorAll("form[data-confirmar]");
    formulariosComConfirmacao.forEach(function (formulario) {
        formulario.addEventListener("submit", function (evento) {
            var pergunta = formulario.getAttribute("data-confirmar");
            if (!confirm(pergunta)) {
                evento.preventDefault();
            }
        });
    });

    // mostra e oculta o painel de cadastro
    var botaoCadastro = document.getElementById("botao-cadastro");
    var painelCadastro = document.getElementById("painel-cadastro");
    if (botaoCadastro && painelCadastro) {
        botaoCadastro.addEventListener("click", function () {
            painelCadastro.classList.toggle("aberto");
        });
    }

    // esconde as mensagens de sucesso depois de alguns segundos
    var mensagensDeSucesso = document.querySelectorAll(".alerta.sucesso");
    mensagensDeSucesso.forEach(function (mensagem) {
        setTimeout(function () {
            mensagem.style.display = "none";
        }, 7000);
    });

    // rola a pagina ate a linha encontrada pela busca
    var linhaEncontrada = document.querySelector("tr.destaque");
    if (linhaEncontrada) {
        linhaEncontrada.scrollIntoView({ behavior: "smooth", block: "center" });
    }
});
