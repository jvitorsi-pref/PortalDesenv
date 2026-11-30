////////////////////// Funções de swal ////////////////////
// Funções personalizadas //

///// Usar para mensagens padrão /////
/*Exemplo de uso:
ClientScript.RegisterClientScriptBlock(GetType(), "alert",
    "swalPadrao('Atenção!', 'Não existem usuários com permissão nesta camada.', 'warning')", true);*/
function swalPadrao(titulo, texto, tipo = 'info', botao = 'OK') {
    return Swal.fire({
        title: titulo,
        text: texto,
        icon: tipo,
        confirmButtonText: botao,
        confirmButtonColor: '#48a638'
    });
}

//As funções abaixo servem para dar formas diferentes para o usuário abrir o mapa na tela.
// A função recebe 1 parâmetro: valorTipo, que Verifica o tipo de ação (Deletar, atualizar)
// E ela retorna a escolha do usuário
/* Exemplo de uso:
OnClientClick = "event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); }
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});"  /> */
function swalMapa(valorTipo) {
    var inputOptions = (valorTipo == "Deletar" || valorTipo == "excluir" || valorTipo == "Cancelar")
        ? {
            'option1': 'Latitude e Longitude',
            'option2': 'Endereço Completo'
        }
        : {
            'option1': 'Latitude e Longitude',
            'option2': 'Endereço Completo',
            'option3': 'Clique no Mapa'
        };

    return Swal.fire({
        title: 'Selecione',
        text: 'Selecione para mostrar a localização no mapa!',
        input: 'radio',
        inputOptions: inputOptions,
        inputValidator: (value) => {
            if (!value) {
                return 'Selecione Uma Opção';
            }
        },
        confirmButtonText: 'Selecionar',
        confirmButtonColor: '#48a638',
        showLoaderOnConfirm: true,
        // O 'resolve' funciona como um return, onde o seu valor pode ser capturado e utilizado na tela.
        preConfirm: (selectedValue) => {
            return new Promise((resolve) => {
                if (selectedValue === 'option1') {
                    resolve("LatLong");
                } else if (selectedValue === 'option2') {
                    resolve("LogNum");
                } else if (selectedValue === 'option3') {
                    resolve("CliqueMapa");
                }
            });
        }
    });
}

//////////////////// Fim da função de abrir o mapa na tela/////////////////////////////////////
// Função de confirmar exclusão
/*Exemplo de uso:
OnClientClick = "event.preventDefault(); ConfirmacaoExcluir().then(function(result) { 
if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " */
function swalExclusao() {
    return Swal.fire({
        title: 'Tem Certeza?',
        text: 'Após clicar em Excluir, não será possível recuperar os dados.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#48a638',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sim, deletar!',
        cancelButtonText: 'Cancelar'
    });
}

//////////////////// Fim da função de confirmar exclusão/////////////////////////////////////
// Função de selecionar mapa setorial
function swalSetorial(linksJson, iframeId) {
    // Converte a string JSON em um objeto JavaScript real
    const links = JSON.parse(linksJson);

    // Pega os nomes das permissões (as chaves do objeto) para usar no dropdown
    const permissoesArray = Object.keys(links);

    Swal.fire({
        title: 'Escolha uma opção',
        text: 'Selecione o mapa desejado',
        icon: 'info',
        input: 'select',
        inputOptions: permissoesArray.reduce((acc, curr) => {
            // Usa o nome da permissão tanto como valor quanto como texto
            acc[curr] = curr;
            return acc;
        }, {}),
        inputPlaceholder: 'Selecione',
        showCancelButton: true,
        confirmButtonText: 'OK',
        cancelButtonText: 'Cancelar',
        confirmButtonColor: '#48a638',   // verde
        cancelButtonColor: '#d33'        // vermelho (tom padrão do SweetAlert para erros)
    }).then((result) => {
        if (result.isConfirmed) {
            // Busca o link no objeto 'links' usando a opção selecionada
            const link = links[result.value];
            if (link) {
                document.getElementById(iframeId).src = link;
            } else {
                //Swal.fire('Link não encontrado para esta opção');
                swalPadrao('Atenção', 'Link não encontrado para esta opção', 'warning');
            }
        }
    });
}

// Swal para a confirmação da desativação de algum item
// Aplica a mesma lógica do swalExclusao mas com os textos referentes a desativar e não a excluir um item.
function swalDesativacao() {
    return Swal.fire({
        title: 'Tem Certeza?',
        text: 'Ao desativar, seus dados continuarão salvos, mas não serão exibidos no mapa.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#48a638',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sim, desativar!',
        cancelButtonText: 'Cancelar'
    });
}

// Swal para a confirmação de algum item, passar os textos via parâmetros
// Aplica a mesma lógica do swalExclusao mas com os textos genéricos.
function swalConfirmarGenerico(pTexto, pBtnConfirmar, pBtnCancelar) {
    return Swal.fire({
        title: 'Tem Certeza?',
        text: pTexto,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#48a638',
        cancelButtonColor: '#d33',
        confirmButtonText: pBtnConfirmar,
        cancelButtonText: pBtnCancelar
    });
}