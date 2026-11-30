<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DadosLotePublico2026.aspx.cs" Inherits="WebInterface.DadosLotePublico2026" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1"/>
    <title>SIGA</title>
    <link rel="shortcut icon" href="Includes/Imagens/EnderecoDigital/brasaoPSA.ico" />
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/Loading.js") %>'></script>
    <script>
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault(); // Impede a abertura do menu de contexto
        });

        function imprimirPagina() {
            window.focus(); // Garante o foco no frame/modal antes de abrir o diálogo
            window.print();
        }
    </script>
    <style>
        .linha-clara {
            background-color: #fff;
        }
        .linha-escura {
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

        /* Estilização do Botão de Impressão */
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

        /* Tabela dedicada para o Cabeçalho */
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
            display: none; /* Não aparece na tela */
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

            /* Repete thead e tfoot em todas as páginas */
            .print-layout-table > thead {
                display: table-header-group !important;
            }
            .print-layout-table > tfoot {
                display: table-footer-group !important;
            }

            /* Mostra o texto centralizado abaixo dos logos na folha impressa */
            .header-info-print {
                display: block !important;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- Div de Loading utilizada pelo Loading.js -->
        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <!-- TABELA MESTRA DE IMPRESSÃO -->
        <table class="print-layout-table">
            
            <!-- CABEÇALHO MESTRE (Repete no topo de todas as páginas impressas) -->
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
                            <!-- 2ª Linha: Texto centralizado abaixo dos logos (Somente Impressão) -->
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

            <!-- CORPO: Todo o conteúdo da página fica dentro do <tbody> -->
            <tbody>
                <tr>
                    <td>
                        <div>
                            <div class="row" style="background-color:#f4f4f4;">
                                <p class="Titulo" style="text-align:center;"><br />Dados do Lote:&nbsp;
                                <asp:Label CssClass="SubSubtituloPreto" style="font-size: large;" ID="lblSQL" runat="server" Text="00.000.000" 
                                        visible="true"></asp:Label></p>
                                <asp:TextBox runat="server" Id="txtSetor" Visible="false"/>
                                <asp:TextBox runat="server" Id="txtQuadra" Visible="false"/>
                                <asp:TextBox runat="server" Id="txtLote" Visible="false"/>
                                
                                <div class="row">
                                    <!-- Container preenchido dinamicamente via JS -->
                                    <div id="containerDadosLote"></div>
                                </div>
                            </div>
                            
                            <div class="row">
                                <div class="col-100 Texto10Vermelho" style="font-size:11px;">
									<b>Notas Legais:</b> 
                                    <b>(1)</b> Lei 10.191/2019 - Anexo II | 
                                    <b>(2)</b> Lei 9.924/2016 Art.43 Parágrafo 7 | 
                                    <b>(3)</b> Lei 9.924/2016 Art.81 Parágrafo 1
                                </div>
                            </div>

                            <div class="row" style="background-color:#f4f4f4;">
                                <p class="Titulo" style="text-align:center;"><br />Interferências e Restrições do Plano Diretor 10.996/2026<br /></p>

                                <!-- Container preenchido dinamicamente via JS -->
                                <div id="containerRestricoes"></div>
                            </div>
							
                            <div class="row">
                                <div class="col-100" style="font-size:11px;color:black;">
                                    <b>Legenda: </b> 
									<b>AIPU: </b>Área de Interesse de Projeto Urbano | 
									<b>DUP: </b>Declaração de Utilidade Pública | 
									<b>FMP: </b>Fator Monetário Padrão | 
									<b>HIS: </b>Habitação de Interesse Social | 
									<b>MZPA: </b>Macrozona de Proteção Ambiental | 
									<b>OODC: </b>Outorga Onerosa do Direito de Construir | 
									<b>PASV: </b>Plano de Ampliação do Sistema Viário | 
									<b>ZEBT: </b>Zona Especial de Base Tecnológica | 
									<b>ZEIA: </b>Zona Especial de Interesse Ambiental | 
									<b>ZEIE: </b>Zona Especial de Interesse Econômico | 
									<b>ZEIP: </b>Zona Especial de Interesse do Patrimônio Cultural | 
									<b>ZEIS: </b>Zona Especial de Interesse Social | 
									<b>ZREEU: </b>Zona de Reestruturação Urbana
                                </div>
                            </div>

                            <!-- Botão de impressão (somente tela) -->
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
                            <b>Aviso:</b> As informações disponibilizadas no Portal SIGA não substituem certidões ou pareceres 
							exigidos por quaisquer órgãos públicos. A Base Cadastral Municipal tem fins exclusivamente fiscais e 
							tributários e, por esse motivo, não substitui o levantamento topográfico. Informações de infraestrutura: 
							As informações das redes de infraestrutura (água, esgoto, gás e energia) devem ser solicitadas diretamente 
							ao órgão ou concessionária responsável pelo serviço. Não escave ou construa antes de solicitar o 
							cadastro completo das redes que existem no local.
                        </div>
                    </td>
                </tr>
            </tfoot>

        </table>

        <!-- Script assíncrono que carrega dados e configura o cabeçalho de impressão -->
        <script type="text/javascript">
            document.addEventListener('DOMContentLoaded', function () {
                // 1. Obtém e formata os dados para o texto de impressão
                var params = new URLSearchParams(window.location.search);
                var setor = parseInt(params.get('pCOD_SETOR') || '0', 10);
                var quadra = parseInt(params.get('pCOD_QUADRA') || '0', 10);
                var lote = parseInt(params.get('pCOD_LOTE') || '0', 10);

                var sFormatado = String(setor).padStart(2, '0');
                var qFormatado = String(quadra).padStart(3, '0');
                var lFormatado = String(lote).padStart(3, '0');
                var sqlFormatado = sFormatado + '.' + qFormatado + '.' + lFormatado;

                // Preenche a Classificação Fiscal centralizada
                document.getElementById('lblClassificacaoFiscalPrint').innerText = sqlFormatado;

                // Preenche a data corrente por extenso
                var dataAtual = new Date();
                var opcoesData = { day: 'numeric', month: 'long', year: 'numeric' };
                var dataFormatada = dataAtual.toLocaleDateString('pt-BR', opcoesData);
                document.getElementById('lblDataEmissaoPrint').innerText = 'Santo André, ' + dataFormatada;

                // 2. Mostra o loading imediatamente na abertura
                if (typeof mostrarLoading === 'function') {
                    mostrarLoading();
                }

                // 3. Requisita os dados ao WebMethod no C#
                fetch('DadosLotePublico2026.aspx/ObterDadosLote', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json; charset=utf-8'
                    },
                    body: JSON.stringify({ codSetor: setor, codQuadra: quadra, codLote: lote })
                })
                .then(function (response) {
                    if (!response.ok) {
                        throw new Error('Falha na resposta do servidor: ' + response.statusText);
                    }
                    return response.json();
                })
                .then(function (res) {
                    var data = res.d;

                    // Renderiza Lista de Dados do Lote em tabela
                    var container1 = document.getElementById('containerDadosLote');
                    if (data && data.ListaDados) {
                        var html1 = '<table class="tabela-dados">';
                        data.ListaDados.forEach(function (item, index) {
                            var corLinha = (index % 2 === 0) ? 'linha-clara' : 'linha-escura';
                            html1 += '<tr class="' + corLinha + '">' +
                                     '  <td class="td-titulo SubSubtituloPretoBold">' + item.TITULO + ':</td>' +
                                     '  <td class="td-valor SubSubtituloPreto">' + item.VALOR + '</td>' +
                                     '</tr>';
                        });
                        html1 += '</table>';
                        container1.innerHTML = html1;
                    }

                    // Renderiza Lista de Restrições em tabela
                    var container2 = document.getElementById('containerRestricoes');
                    if (data && data.ListaRestricoes) {
                        var html2 = '<table class="tabela-dados">';
                        data.ListaRestricoes.forEach(function (item, index) {
                            var corLinha = (index % 2 === 0) ? 'linha-clara' : 'linha-escura';
                            html2 += '<tr class="' + corLinha + '">' +
                                     '  <td class="td-titulo SubSubtituloPretoBold">' + item.TITULO + ':</td>' +
                                     '  <td class="td-valor SubSubtituloPreto">' + item.VALOR + '</td>' +
                                     '</tr>';
                        });
                        html2 += '</table>';
                        container2.innerHTML = html2;
                    }
                })
                .catch(function (error) {
                    console.error('Erro ao carregar dados do lote:', error);
                })
                .finally(function () {
                    if (typeof esconderLoading === 'function') {
                        esconderLoading();
                    } else {
                        var divLoading = document.getElementById('loading');
                        if (divLoading) divLoading.style.display = 'none';
                    }
                });
            });
        </script>
    </form>
</body>
</html>