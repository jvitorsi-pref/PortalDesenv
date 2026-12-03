// Contrato de Validacao.DisparaMensagemErro: a label tem o ID "lbl" + ID do campo.

function destacarCampos(campos) {
    if (typeof campos === 'string') {
        try { campos = JSON.parse(campos); } catch (e) { return; }
    }
    if (!Array.isArray(campos)) return;
    campos.forEach(function (id) {
        var label = document.getElementById('lbl' + id);
        if (!label) return;
        label.style.color = 'red';
        var campo = document.getElementById(label.htmlFor);
        if (campo) {
            campo.setAttribute('aria-invalid', 'true');
            var limpar = function () {
                label.style.color = '';
                campo.removeAttribute('aria-invalid');
                campo.removeEventListener('input', limpar);
                campo.removeEventListener('change', limpar);
            };
            campo.addEventListener('input', limpar);
            campo.addEventListener('change', limpar);
        }
    });
}
function dispararSwal(mensagens, campos) {
    if (typeof Swal === 'undefined' || !Swal.fire) { destacarCampos(campos); return; }
    return Swal.fire({
        title: 'Atenção!', html: mensagens, icon: 'warning',
        confirmButtonColor: '#48a638', didClose: function () { destacarCampos(campos); }
    });
}

// Reexecuta o clique original após a confirmação, preservando o postback do Web Forms.
function confirmarAcaoCurso(botao, mensagem) {
    if (botao._confirmacaoCursoAceita) return true;
    if (botao._confirmacaoCursoPendente) return false;
    if (typeof swalConfirmarGenerico !== 'function' || typeof Swal === 'undefined')
        return window.confirm(mensagem);
    botao._confirmacaoCursoPendente = true;
    swalConfirmarGenerico(mensagem, 'Confirmar', 'Cancelar').then(function (resultado) {
        botao._confirmacaoCursoPendente = false;
        if (!resultado.isConfirmed) return;
        botao._confirmacaoCursoAceita = true;
        try { botao.click(); } finally { botao._confirmacaoCursoAceita = false; }
    }, function () { botao._confirmacaoCursoPendente = false; });
    return false;
}