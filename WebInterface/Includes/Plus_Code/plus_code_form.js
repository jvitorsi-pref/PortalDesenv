// plus_code_form.js - logica compartilhada do campo "Cep Digital" (Plus Code do Google) dos formularios do Portal SIGA.
// Depende de openlocationcode.js (biblioteca oficial do Google), que deve ser carregado ANTES deste arquivo.
//
// Uso, em cada formulario (.aspx), depois dos dois <script src>:
//   PlusCodeForm.configurar({
//       modo: 'A',                                   // 'A' = so preenche lat/long | 'B' = preenche, marca hdfSelecao e clica no OK do mapa
//       latId: '<%= txtLatitude.ClientID %>',
//       lngId: '<%= txtLongitude.ClientID %>',
//       // so modo 'B':
//       hdfSelecaoId: '<%= hdfSelecao.ClientID %>',
//       btnOkId: '<%= btnOkCliqueMapa.ClientID %>',
//       // opcional: devolve true quando o campo deve ficar escondido (ex.: tela de exclusao)
//       esconderSe: function () { ... },
//       textoGravar: '(clique em Adicionar/Salvar Ponto para gravar)',  // so modo 'A'
//       limparIds: ['...txtDscEndereco', '...txtNumLogradouro'],         // opcional: campos descartados (com confirmacao) ao converter
//       avisoLimpar: 'texto do confirm'                                  // opcional
//   });
// O HTML do campo (divPlusCode, txtPlusCode, lblPlusCode e o botao Converter chamando converterPlusCode()) fica no .aspx.
(function (window, document) {
    'use strict';

    // Referencia para completar codigos curtos (ex.: 8FW7+Q4), como o Google faz com a cidade digitada ao lado do codigo.
    // Um codigo curto cobre ~110 km, entao qualquer ponto de Santo Andre serve: aqui, aproximadamente o Paco Municipal.
    var REF = { lat: -23.6639, lng: -46.5381 };
    var LIMITE_LONGE = 0.25;   // graus (~28 km) a partir da referencia
    var cfg = null;

    function el(id) { return id ? document.getElementById(id) : null; }
    // Virgula decimal, como o resto dos formularios ("-23,xxxx"); 7 casas = precisao da celula de 10 digitos.
    function fmt(n) { return n.toFixed(7).replace('.', ','); }

    function configurar(opcoes) {
        cfg = opcoes || {};
        function esconderSeNecessario() {
            var bloco = el('divPlusCode');
            if (bloco && typeof cfg.esconderSe === 'function' && cfg.esconderSe()) { bloco.style.display = 'none'; }
        }
        if (document.readyState === 'loading') { document.addEventListener('DOMContentLoaded', esconderSeNecessario); }
        else { esconderSeNecessario(); }
    }

    function converter() {
        var campo = el('txtPlusCode');
        var msg = el('lblPlusCode');
        function aviso(texto, ok) { msg.style.color = ok ? '#2e7d32' : '#b00'; msg.textContent = texto; }

        if (!cfg) { aviso('Cep Digital não configurado nesta tela (PlusCodeForm.configurar).', false); return; }
        var txtLat = el(cfg.latId), txtLng = el(cfg.lngId);
        if (!txtLat || !txtLng) { aviso('Campos de latitude/longitude não encontrados nesta tela.', false); return; }
        if (!window.OpenLocationCodeLib) { aviso('Biblioteca do Cep Digital não carregada (Includes/Plus_Code/openlocationcode.js).', false); return; }

        var modoB = cfg.modo === 'B';
        var hdfSelecao = null, btnOk = null;
        if (modoB) {
            hdfSelecao = el(cfg.hdfSelecaoId); btnOk = el(cfg.btnOkId);
            if (!hdfSelecao || !btnOk) { aviso('Esta tela não está pronta para receber o ponto. Clique em Adicionar/Alterar primeiro.', false); return; }
        }

        var olc = new window.OpenLocationCodeLib.OpenLocationCode();

        // O Google costuma colar "8FW7+Q4 Santo André": só o primeiro trecho é o código.
        var codigo = (campo.value || '').trim().split(/\s+/)[0].toUpperCase();
        if (!codigo) { aviso('Digite o Cep Digital.', false); return; }
        if (!olc.isValid(codigo)) { aviso('Cep Digital inválido. Exemplo: 588M8FW7+Q4 ou 8FW7+Q4.', false); return; }

        if (olc.isShort(codigo)) { codigo = olc.recoverNearest(codigo, REF.lat, REF.lng); }
        var area = olc.decode(codigo);

        var longe = Math.abs(area.latitudeCenter - REF.lat) > LIMITE_LONGE || Math.abs(area.longitudeCenter - REF.lng) > LIMITE_LONGE;
        // No modo B a acao dispara postback e substitui o endereco: pede confirmacao antes.
        if (modoB && longe && !window.confirm('O Cep Digital ' + codigo + ' fica longe de Santo André. Usar mesmo assim?')) {
            aviso('Conversão cancelada: confira o código.', false);
            return;
        }

        // Opcional (so formularios em que um endereco digitado tem prioridade sobre a coordenada, ex.: Resolucoes CMPU):
        // o Cep Digital define o ponto, entao o endereco digitado e descartado - com confirmacao se houver algo digitado.
        if (cfg.limparIds && cfg.limparIds.length) {
            var preenchidos = cfg.limparIds.map(el).filter(function (c) { return c && (c.value || '').trim() !== ''; });
            if (preenchidos.length) {
                if (!window.confirm(cfg.avisoLimpar || 'O endereço digitado será descartado e o ponto passará a ser o do Cep Digital. Continuar?')) {
                    aviso('Conversão cancelada: o endereço digitado foi mantido.', false);
                    return;
                }
                preenchidos.forEach(function (c) { c.value = ''; });
            }
        }

        [txtLat, txtLng].forEach(function (c) {
            c.disabled = false;                       // campo bloqueado (Enabled=false) nao e enviado ao servidor
            c.classList.remove('aspNetDisabled');
        });
        txtLat.value = fmt(area.latitudeCenter);
        txtLng.value = fmt(area.longitudeCenter);
        var resumo = 'Código ' + codigo + ' → ' + txtLat.value + ' / ' + txtLng.value;

        if (modoB) {
            hdfSelecao.value = 'LatLong';
            aviso(resumo + ' ... buscando o endereço do ponto', true);
            // Mesmo caminho do "Clique no mapa" (btnOkMapa_Click): preenche o endereco pelo ponto e abre o preview.
            if (typeof window.mostrarLoading === 'function') { window.mostrarLoading(); }
            btnOk.click();
        } else {
            aviso(resumo + (longe ? '  (atenção: o ponto fica longe de Santo André, confira o código)'
                                  : '  ' + (cfg.textoGravar || '(clique em Adicionar/Salvar Ponto para gravar)')), !longe);
        }
    }

    window.PlusCodeForm = { configurar: configurar, converter: converter };
    window.converterPlusCode = converter;   // usado pelo onclick do botao Converter
})(window, document);
