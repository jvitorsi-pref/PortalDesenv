<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DadosLoteRestrito2004.aspx.cs" Inherits="WebInterface.AreaRestrita.Webservice.DadosLoteRestrito2004" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>SIGA</title>
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>
    <script type="text/javascript" src="../../Includes/SweetAlert/sweetalert2.min.js"></script>
    <script type="text/javascript" src="../../Includes/JavaScripts/Loading.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css"/>
    <script>
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault();
        });

        function imprimirPagina() {
            window.focus();
            window.print();
        }
    </script>
    <style>
        .linha-branca {
            background-color: #fff;
        }

        .linha-cinza {
            background-color: #f4f4f4;
        }

        /* Estrutura de tabela de dados */
        .tabela-dados {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 5px;
        }
        .tabela-dados td {
            padding: 5px 6px;
            vertical-align: top;
            box-sizing: border-box;
        }
        .td-titulo {
            width: 35%;
            font-weight: bold;
            white-space: nowrap;
        }
        .td-valor {
            width: 65%;
            word-break: break-word;
        }

        /* Botão Imprimir Ficha do Lote */
        .btn-imprimir {
            background-color: #045127;
            color: #ffffff;
            border: none;
            padding: 10px 24px;
            font-size: 14px;
            font-weight: bold;
            border-radius: 4px;
            cursor: pointer;
            transition: background-color 0.2s ease;
        }
        .btn-imprimir:hover {
            background-color: #48a638;
        }

        /* Tabela Mestra de Layout para Impressão */
        .print-layout-table {
            width: 100%;
            border-collapse: collapse;
            border: none;
        }
        .print-layout-table > thead > tr > th,
        .print-layout-table > tbody > tr > td,
        .print-layout-table > tfoot > tr > td {
            border: none;
            padding: 0;
            margin: 0;
            text-align: left;
        }

        /* Cabeçalho de Impressão: Fica OCULTO na tela para não duplicar com o da MasterPage */
        .print-layout-table > thead {
            display: none;
        }

        /* Tabela dedicada para o Cabeçalho na impressão */
        .tabela-cabecalho {
            width: 100%;
            border-collapse: collapse;
            border-bottom: 1px solid #dcdcdc;
            padding-bottom: 8px;
            margin-bottom: 12px;
        }
        .tabela-cabecalho td {
            border: none;
            padding: 0;
        }

        /* Imagens do cabeçalho */
        .logo-siga {
            max-height: 46px;
            width: auto;
            display: block;
        }
        .logo-psa {
            max-height: 46px;
            width: auto;
            display: block;
            margin-left: auto;
        }

        /* Texto Central de Impressão (abaixo dos logos) */
        .header-info-print {
            text-align: center;
            font-family: Arial, sans-serif;
            padding-top: 6px;
            padding-bottom: 4px;
        }
        .header-info-print .cf-titulo {
            font-size: 11.5px;
            font-weight: bold;
            color: #000;
        }
        .header-info-print .data-emissao {
            font-size: 10.5px;
            color: #333;
            margin-top: 1px;
        }

        /* Estilo do Rodapé */
        .rodape-informacoes {
            font-size: 9.5px;
            color: #444;
            line-height: 1.35;
            text-align: justify;
            border-top: 1px solid #aaa;
            padding-top: 6px;
            padding-bottom: 8px;
            margin-top: 12px;
            box-sizing: border-box;
        }

        /* Controles do Croqui */
        #controls {
            margin-top: 20px;
            text-align: center;
        }

        input[type="range"] {
            -webkit-appearance: none;
            appearance: none;
            width: 10%;
            height: 10px;
            background: #ddd;
            border-radius: 5px;
            margin-top: 10px;
            transition: background 0.2s ease-in-out;
        }

        input[type="range"]::-webkit-slider-thumb {
            -webkit-appearance: none;
            appearance: none;
            width: 20px;
            height: 20px;
            background: #267430;
            border-radius: 50%;
            cursor: pointer;
            margin-top: -5px;
        }

        input[type="range"]::-moz-range-thumb {
            width: 20px;
            height: 20px;
            background: #267430;
            border-radius: 50%;
            cursor: pointer;
        }

        input[type="range"]:hover {
            background: #003a14;
        }

        input[type="range"]:hover::-webkit-slider-thumb,
        input[type="range"]:hover::-moz-range-thumb {
            background: #003a14;
        }

        input[type="number"] {
            width: 60px;
            text-align: center;
        }

        .buttons {
            margin-top: 20px;
            padding: 10px 20px;
            background-color: #267430;
            color: #fff;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            font-size: 16px;
        }

        .buttons:hover {
            background-color: #003a14;
        }

        /* Regras exclusivas para a impressão */
        @media print {
            @page {
                size: A4 portrait;
                margin: 8mm 10mm 12mm 10mm;
            }
            .nao-imprimir {
                display: none !important;
            }
            body {
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
            }
            .tabela-dados tr {
                page-break-inside: avoid;
            }

            /* OCULTA O HEADER DA MASTERPAGE DURANTE A IMPRESSÃO */
            .header, #header, header, .headerleft, .headerright {
                display: none !important;
            }

            /* ATIVA O CABEÇALHO E RODAPÉ REPETIDOS DA TABELA MESTRA */
            .print-layout-table > thead {
                display: table-header-group !important;
            }
            .print-layout-table > tfoot {
                display: table-footer-group !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <!-- Div de Loading do Loading.js -->
        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>  
        </div>

        <!-- TABELA MESTRA DE IMPRESSÃO -->
        <table class="print-layout-table">
            
            <!-- CABEÇALHO MESTRE (Invisível na tela, ativo somente na impressão) -->
            <thead>
                <tr>
                    <th>
                        <table class="tabela-cabecalho">
                            <!-- 1ª Linha: Logos nas extremidades -->
                            <tr>
                                <td style="width: 50%; text-align: left; vertical-align: middle;">
                                    <img id="imgLogo" runat="server" class="logo-siga" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="SIGA" />
                                </td>
                                <td style="width: 50%; text-align: right; vertical-align: middle;">
                                    <img class="logo-psa" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPsa.png" alt="Prefeitura de Santo André" />
                                </td>
                            </tr>
                            <!-- 2ª Linha: Texto centralizado abaixo dos logos -->
                            <tr>
                                <td colspan="2">
                                    <div class="header-info-print">
                                        <div class="cf-titulo">
                                            Classificação Fiscal: <span id="lblClassificacaoFiscalPrint"></span>
                                        </div>
                                        <div class="data-emissao" id="lblDataEmissaoPrint"></div>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </th>
                </tr>
            </thead>

            <!-- CORPO: Ficha cadastral e interferências -->
            <tbody>
                <tr>
                    <td>
                        <div>
                            <div class="row" style="background-color:#f4f4f4;">
                                <p class="Titulo" style="text-align:center;"><br />Dados do Lote:&nbsp;
                                <asp:Label CssClass="SubSubtituloPreto" style="font-size: large;" ID="lblSQL" runat="server" Text="00.000.000" visible="true"></asp:Label></p>
                                <asp:TextBox runat="server" Id="txtSetor" Visible="false"/>
                                <asp:TextBox runat="server" Id="txtQuadra" Visible="false"/>
                                <asp:TextBox runat="server" Id="txtLote" Visible="false"/>
                                
                                <div class="row">
                                    <div id="containerDadosLotePrivado"></div>
                                </div>
                            </div>
                            <br />

                            <div class="row">
                                <div class="col-100 Texto10Vermelho" style="font-size:12px;">
                                    <b>(1)</b> Lei 10.191/19 - Anexo II<br />
                                    <b>(2)</b> Lei 9.924/16 Art.43 Parágrafo 7<br />
                                    <b>(3)</b> Lei 9.924/16 Art.81 Parágrafo 1<br />
                                    <b>(4)</b> Lei 9.924/16 – Anexo III e V
                                </div>
                            </div>

                            <div class="row" style="background-color:#f4f4f4;">
                                <p class="Titulo" style="text-align:center;"><br />Interferências e Restrições do Plano Diretor 8.696/2004<br /></p>
                                <div id="containerInterferencia"></div>
                            </div>

                            <!-- Botão de impressão da ficha do lote (somente tela) -->
                            <div class="row nao-imprimir" style="text-align:center; padding: 25px 0;">
                                <button type="button" class="btn-imprimir" onclick="imprimirPagina();">
                                    Imprimir Ficha do Lote
                                </button>
                            </div>
                        </div>
                    </td>
                </tr>
            </tbody>

            <!-- RODAPÉ MESTRE (Repete no final de todas as páginas impressas) -->
            <tfoot>
                <tr>
                    <td>
                        <div class="rodape-informacoes">
                            <b>Aviso:</b> As informações disponibilizadas no Portal SIGA não substituem certidões ou pareceres exigidos por quaisquer órgãos públicos. A Base Cadastral Municipal tem fins exclusivamente fiscais e tributários e, por esse motivo, não substitui o levantamento topográfico. Informações de infraestrutura: As informações das redes de infraestrutura (água, esgoto, gás e energia) devem ser solicitadas diretamente ao órgão ou concessionária responsável pelo serviço. Não escave ou construa antes de solicitar o cadastro completo das redes que existem no local.
                        </div>
                    </td>
                </tr>
            </tfoot>

        </table>

        <!-- Área do Croqui (somente tela) -->
        <div class="row nao-imprimir" style="background-color:#f4f4f4;">
            <div style="text-align:center;padding-top:10px;">
                <button type="button" id="btnVisualizar" class="botao" style="width: 150px; display: none;" onclick="exibirCroqui();">
                    Visualizar Croqui
                </button>
            </div>
            <div class="col-100">
                <div id="divCroqui" style="display: none;">
                    <p class="Titulo" style="text-align:center;"><b>Croqui</b></p>
                    <div id="viewer-container" style="width: 100%;height: 600px;border: 2px solid #045127;overflow: auto;position: relative;">
                        <div id="viewer" style="min-width: 800px;min-height: 600px;"></div>
                    </div>

                    <div id="controls">
                        <label for="size-slider">Tamanho da Imagem:</label>
                        <input type="range" id="size-slider" min="10" max="300" value="80">
                        <input type="number" id="size-input" value="80" min="10" max="300">
                        <span>%</span>
                    </div>

                    <div id="buttons" style="display: flex; justify-content: center; gap: 8px;">
                        <button type="button" id="btnReturn" class="buttons" style="width: 100px;" onclick="ocultarCroqui();">Voltar</button>
                        <button type="button" id="btnDownload" class="buttons" style="width: 142px;" onclick="baixarCroqui();">Baixar Arquivo</button>
                        <button type="button" class="buttons" style="width: 100px;" onclick="ImprimirCroqui();">Imprimir</button>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <br />

        <script type="text/javascript">
            const sizeSlider = document.getElementById('size-slider');
            const sizeInput = document.getElementById('size-input');

            function updateSliderBackground() {
                if (!sizeSlider) return;
                const value = sizeSlider.value;
                const percentage = (value - sizeSlider.min) / (sizeSlider.max - sizeSlider.min) * 100;
                sizeSlider.style.background = `linear-gradient(to right, #4caf50 ${percentage}%, #ddd ${percentage}%)`;
            }

            if (sizeInput && sizeSlider) {
                sizeInput.addEventListener('keydown', function (event) {
                    if (event.key === 'Enter') event.preventDefault();
                });

                updateSliderBackground();

                sizeSlider.addEventListener('input', function() {
                    sizeInput.value = sizeSlider.value;
                    updateSliderBackground();
                    ajustarEscalaSvg(sizeSlider.value);
                });

                sizeInput.addEventListener('input', function() {
                    const scale = sizeInput.value;
                    if (scale >= 10 && scale <= 300) {
                        sizeSlider.value = scale;
                        updateSliderBackground();
                        ajustarEscalaSvg(scale);
                    }
                });
            }

            function ajustarEscalaSvg(scale) {
                const svgElement = document.querySelector('#viewer svg');
                if (svgElement) {
                    svgElement.style.width = `${scale}%`;
                    svgElement.style.height = 'auto';
                }
            }

            function getUrlParameter(name) {
                const urlParams = new URLSearchParams(window.location.search);
                return urlParams.get(name);
            }

            const setor = getUrlParameter('pCOD_SETOR');
            const quadra = getUrlParameter('pCOD_QUADRA');
            const lote = getUrlParameter('pCOD_LOTE');

            document.addEventListener('DOMContentLoaded', function () {
                const s = parseInt(setor || '0', 10);
                const q = parseInt(quadra || '0', 10);
                const l = parseInt(lote || '0', 10);

                const sFormatado = String(s).padStart(2, '0');
                const qFormatado = String(q).padStart(3, '0');
                const lFormatado = String(l).padStart(3, '0');
                const sqlFormatado = sFormatado + '.' + qFormatado + '.' + lFormatado;

                document.getElementById('lblClassificacaoFiscalPrint').innerText = sqlFormatado;

                const dataAtual = new Date();
                const opcoesData = { day: 'numeric', month: 'long', year: 'numeric' };
                const dataFormatada = dataAtual.toLocaleDateString('pt-BR', opcoesData);
                document.getElementById('lblDataEmissaoPrint').innerText = 'Santo André, ' + dataFormatada;

                if (typeof mostrarLoading === 'function') {
                    mostrarLoading();
                }

                fetch('DadosLoteRestrito2004.aspx/ObterDadosLoteRestrito', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json; charset=utf-8' },
                    body: JSON.stringify({ codSetor: s, codQuadra: q, codLote: l })
                })
                .then(r => {
                    if (!r.ok) throw new Error(r.statusText);
                    return r.json();
                })
                .then(res => {
                    const data = res.d;

                    const container1 = document.getElementById('containerDadosLotePrivado');
                    if (data && data.ListaDados) {
                        let html1 = '<table class="tabela-dados">';
                        data.ListaDados.forEach((item, index) => {
                            const cor = (index % 2 === 0) ? 'linha-branca' : 'linha-cinza';
                            html1 += `<tr class="${cor}">
                                        <td class="td-titulo SubSubtituloPretoBold">${item.Título}:</td>
                                        <td class="td-valor SubSubtituloPreto">${item.Valor}</td>
                                      </tr>`;
                        });
                        html1 += '</table>';
                        container1.innerHTML = html1;
                    }

                    const container2 = document.getElementById('containerInterferencia');
                    if (data && data.ListaRestricoes) {
                        let html2 = '<table class="tabela-dados">';
                        data.ListaRestricoes.forEach((item, index) => {
                            const cor = (index % 2 === 0) ? 'linha-branca' : 'linha-cinza';
                            html2 += `<tr class="${cor}">
                                        <td class="td-titulo SubSubtituloPretoBold">${item.Título}:</td>
                                        <td class="td-valor SubSubtituloPreto">${item.Valor}</td>
                                      </tr>`;
                        });
                        html2 += '</table>';
                        container2.innerHTML = html2;
                    }

                    if (data && data.TemCroqui) {
                        const btnVis = document.getElementById('btnVisualizar');
                        if (btnVis) btnVis.style.display = 'inline-block';
                    }
                })
                .catch(err => console.error('Erro na carga dos dados:', err))
                .finally(() => {
                    if (typeof esconderLoading === 'function') {
                        esconderLoading();
                    } else {
                        const divLoading = document.getElementById('loading');
                        if (divLoading) divLoading.style.display = 'none';
                    }
                });
            });

            function exibirCroqui() {
                document.getElementById('btnVisualizar').style.display = 'none';
                document.getElementById('divCroqui').style.display = 'block';
                carregarSvgCroqui();
                window.scrollBy({ top: 1700, behavior: 'smooth' });
            }

            function ocultarCroqui() {
                document.getElementById('divCroqui').style.display = 'none';
                document.getElementById('btnVisualizar').style.display = 'inline-block';
            }

            function carregarSvgCroqui() {
                if (setor && quadra && lote) {
                    const fileName = `${setor}${quadra}${lote}.svg`;
                    const filePath = `https://siga.santoandre.sp.gov.br/CROQUI/Setor${setor}/${fileName}`;

                    fetch(filePath)
                        .then(resp => {
                            if (!resp.ok) throw new Error(resp.statusText);
                            return resp.text();
                        })
                        .then(svgContent => {
                            const viewer = document.getElementById('viewer');
                            viewer.innerHTML = svgContent;

                            const svgElement = viewer.querySelector('svg');
                            if (svgElement) {
                                svgElement.style.width = '80%';
                                svgElement.style.height = 'auto';
                                svgElement.style.display = 'block';
                                svgElement.style.margin = '0 auto';

                                const bbox = svgElement.getBBox();
                                svgElement.setAttribute('viewBox', `${bbox.x} ${bbox.y} ${bbox.width} ${bbox.height}`);
                                svgElement.style.transform = 'translate(-50%, -50%)';
                                svgElement.style.position = 'absolute';
                                svgElement.style.top = '50%';
                                svgElement.style.left = '50%';
                            }
                        })
                        .catch(err => console.error('Erro ao baixar SVG:', err));
                }
            }

            function baixarCroqui() {
                const filePath = `https://siga.santoandre.sp.gov.br/CROQUI/Setor${setor}/${setor}${quadra}${lote}.svg`;
                const fileName = `Croqui_${setor}${quadra}${lote}.svg`;
                const a = document.createElement('a');
                a.href = filePath;
                a.download = fileName;
                document.body.appendChild(a);
                a.click();
                document.body.removeChild(a);
            }

            function ImprimirCroqui() {
                const printWindow = window.open('', '', 'width=800,height=600');
                const svgContent = document.getElementById('viewer').innerHTML;

                printWindow.document.write('<html><head></head><body style="margin: 0; padding: 0; font-family: Arial, sans-serif;">');
                printWindow.document.write('<header style="width: 100%; text-align: center; padding: 10px 0;">');
                printWindow.document.write('<img src="../../Includes/Imagens/SIGA--logo-brasao-para-PDF.png" alt="" style="width: 100%; margin-bottom: 10px;">');
                printWindow.document.write('</header>');
                printWindow.document.write('<h2 style="text-align:center; margin-bottom: 20px;">CROQUI - Classificação Fiscal: ' + setor + '.' + quadra + '.' + lote + '</h2>');
                printWindow.document.write('<div id="print-svg-container" style="width: 100%; height: calc(100vh - 220px); overflow: hidden; display: flex; justify-content: center; align-items: center; box-sizing: border-box; padding: 10px;">');
                printWindow.document.write(svgContent);
                printWindow.document.write('</div>');
                printWindow.document.write('</body></html>');
                printWindow.document.close();

                printWindow.onload = function () {
                    const svgContainer = printWindow.document.getElementById('print-svg-container');
                    const svgElement = svgContainer.querySelector('svg');
                    if (svgElement) {
                        svgElement.style.width = '100%';
                        svgElement.style.height = '100%';
                        svgElement.style.objectFit = 'contain';
                        svgElement.style.overflow = 'hidden';
                        svgElement.style.position = 'relative';
                    }
                    printWindow.print();
                    printWindow.close();
                };
            }
        </script>
    </form>
</asp:Content>