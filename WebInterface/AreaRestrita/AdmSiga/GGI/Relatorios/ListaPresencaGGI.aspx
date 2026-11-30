<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListaPresencaGGI.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.GGI.Relatorios.ListaPresencaGGI" ResponseEncoding="UTF-8" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- Título exibido na aba, no cabeçalho de impressão e no nome padrão ao salvar como PDF --%>
    <title>ListaGGI</title>

    <style type="text/css">

        /* =========================================================
           TELA — layout geral da área de impressão
           ========================================================= */
        #divImpressao {
            font-family: Arial, sans-serif !important;
            font-size: 10pt !important;
            padding: 10px !important;
            display: block !important;
            width: 100% !important;
            box-sizing: border-box !important;
        }
        #divImpressao .cabecalho-lista {
            text-align: center;
            margin-bottom: 8px;
        }
        #divImpressao .cabecalho-lista h3 {
            margin: 2px 0;
            font-size: 12pt;
        }
        #divImpressao .info-lista {
            margin-bottom: 10px;
            font-size: 10pt;
        }

        /* ---------------------------------------------------------
           RESET COMPLETO — neutraliza qualquer herança do MasterPage
           --------------------------------------------------------- */
        #divImpressao table.lista-presenca,
        #divImpressao table.lista-presenca thead,
        #divImpressao table.lista-presenca tbody,
        #divImpressao table.lista-presenca tr,
        #divImpressao table.lista-presenca th,
        #divImpressao table.lista-presenca td {
            box-sizing: border-box !important;
            margin: 0 !important;
            float: none !important;
            position: static !important;
            writing-mode: horizontal-tb !important;
            text-orientation: mixed !important;
            transform: none !important;
        }

        /* tabela */
        #divImpressao table.lista-presenca {
            width: 100% !important;
            border-collapse: collapse !important;
            table-layout: fixed !important;
            display: table !important;
        }
        #divImpressao table.lista-presenca thead {
            display: table-header-group !important;
        }
        #divImpressao table.lista-presenca tbody {
            display: table-row-group !important;
        }
        #divImpressao table.lista-presenca tr {
            display: table-row !important;
            height: auto !important;
            min-height: 0 !important;
        }
        #divImpressao table.lista-presenca th,
        #divImpressao table.lista-presenca td {
            display: table-cell !important;
            border: 1px solid #444 !important;
            padding: 5px 6px !important;
            font-size: 9.5pt !important;
            vertical-align: middle !important;
            word-break: break-word !important;
            overflow-wrap: anywhere !important;
            text-align: left !important;
            height: auto !important;
            min-height: 0 !important;
            line-height: 1.3 !important;
        }
        #divImpressao table.lista-presenca th {
            background-color: #d9d9d9 !important;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
            font-weight: bold !important;
            text-align: center !important;
            white-space: nowrap !important;
        }
        #divImpressao table.lista-presenca tr:nth-child(even) td {
            background-color: #f5f5f5 !important;
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }

        /* colunas numéricas e de tipo */
        #divImpressao table.lista-presenca th.col-num,
        #divImpressao table.lista-presenca td.col-num,
        #divImpressao table.lista-presenca th.col-tipo,
        #divImpressao table.lista-presenca td.col-tipo {
            text-align: center !important;
        }

        /* coluna assinatura */
        #divImpressao table.lista-presenca th.col-assinatura {
            text-align: center !important;
            white-space: nowrap !important;
        }
        #divImpressao table.lista-presenca td.col-assinatura {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 4px 8px !important;
        }
        /* traço de assinatura */
        #divImpressao table.lista-presenca td.col-assinatura .linha-assinatura {
            display: block !important;
            border: none !important;
            border-bottom: 1px solid #555 !important;
            width: 88% !important;
            margin: 8px auto !important;
            height: 28px !important;
            background: transparent !important;
        }

        #divImpressao .rodape-lista {
            margin-top: 16px;
            font-size: 9pt;
            text-align: right;
            color: #555;
        }

        /* =========================================================
           TELA — oculta o divImpressao até ser gerado pelo servidor
           ========================================================= */
        .no-print-screen { display: none; }
        /* larguras fixas via atributo style nos <th> — não há classes avulsas */
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">

    <!-- -- Navega&#231;&#227;o (oculta na impress&#227;o) -- -->
    <div class="row no-print">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server"
                Destino="~/AreaRestrita/AdmSiga/GGI/MenuRelatorios.aspx"
                Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <h2 class="Titulo no-print" style="text-align:center;">
            Lista de Presen&#231;a &mdash; GGI
        </h2>


        <!-- -- Filtro: exibir ativos ou todos -- -->
        <div class="row no-print" style="text-align:center; margin-bottom:10px;">
            <asp:CheckBox ID="chkSomenteAtivos" runat="server"
                Checked="true"
                Text="Listar apenas nomea&#231;&#245;es ativas" />
            &nbsp;&nbsp;
            <asp:Button ID="btnGerar" runat="server" CssClass="botao"
                Text="Gerar Lista" Width="130px"
                CausesValidation="False" OnClick="btnGerar_Click"
                OnClientClick="mostrarLoading()" />
            &nbsp;
            <asp:Button ID="btnLimpar" runat="server" CssClass="botao"
                Text="Limpar" Width="100px"
                CausesValidation="False" OnClick="btnLimpar_Click"
                Visible="false" />
        </div>

        <!-- ======================================================
             &#193;REA DE IMPRESS&#195;O
             ====================================================== -->
        <div id="divImpressao" runat="server" visible="false" ClientIDMode="Static">

            <!-- Cabe&#231;alho do documento -->
            <div class="cabecalho-lista">
                <h3>PREFEITURA DE SANTO ANDR&#201;</h3>
                <h3>GGI - LISTA DE PRESEN&#199;A</h3>
            </div>

            <!-- Informa&#231;&#245;es geradas pelo code-behind -->
            <div class="info-lista">
                <asp:Label ID="lblInfoImpressao" runat="server" Text=""></asp:Label>
            </div>

            <!-- Tabela de nomeados com coluna de assinatura -->
            <table class="lista-presenca">
                <colgroup>
                    <col style="width:4%;" />
                    <col style="width:19%;" />
                    <col style="width:25%;" />
                    <col style="width:7%;" />
                    <col style="width:11%;" />
                    <col style="width:20%;" />
                    <col style="width:14%;" />
                </colgroup>
                <thead>
                    <tr>
                        <th class="col-num"      style="width:4%;">&nbsp;</th>
                        <th                       style="width:19%;">Nome do Representante</th>
                        <th                       style="width:25%;">Secretaria / &#211;rg&#227;o</th>
                        <th class="col-tipo"      style="width:7%;">Tipo</th>
                        <th                       style="width:11%;">Telefone</th>
                        <th                       style="width:20%;">E-mail</th>
                        <th class="col-assinatura" style="width:14%;">Assinatura</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptListaImpressao" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="col-num"><%# Container.ItemIndex + 1 %></td>
                                <td><%# Eval("NOM_NOMEADO") %></td>
                                <td><%# Eval("NOM_SECRETARIA") %></td>
                                <td class="col-tipo"><%# Eval("TPO_REPRESENTANTE") %></td>
                                <td><%# Eval("DSC_TELEFONE") %></td>
                                <td><%# Eval("DSC_EMAIL_NOMEADO") %></td>
                                <td class="col-assinatura"><span class="linha-assinatura"></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <div class="rodape-lista">
                <asp:Label ID="lblRodape" runat="server" Text=""></asp:Label>
            </div>

            <!-- Bot&#227;o Imprimir (oculto no print real) -->
            <div class="no-print" style="text-align:center; margin-top:20px;">
                <button type="button" class="botao" onclick="imprimirLista()">
                    &#128424; Imprimir / Salvar como PDF
                </button>
            </div>
            <script type="text/javascript">
                function imprimirLista() {
                    // Captura o HTML interno do divImpressao (sem botão de impressão)
                    var conteudo = document.getElementById('divImpressao').innerHTML;

                    // CSS auto-contido para a janela de impressão
                    var estilos = '\
                        * { box-sizing: border-box; margin: 0; padding: 0; }\
                        body { font-family: Arial, sans-serif; font-size: 10pt; padding: 12px; }\
                        .cabecalho-lista { text-align: center; margin-bottom: 8px; }\
                        .cabecalho-lista h3 { margin: 2px 0; font-size: 12pt; }\
                        .info-lista { margin-bottom: 10px; font-size: 10pt; }\
                        table.lista-presenca { width: 100%; border-collapse: collapse; table-layout: fixed; }\
                        table.lista-presenca th,\
                        table.lista-presenca td {\
                            border: 1px solid #444;\
                            padding: 5px 6px;\
                            font-size: 9pt;\
                            vertical-align: middle;\
                            word-break: break-word;\
                            overflow-wrap: anywhere;\
                            writing-mode: horizontal-tb;\
                            text-align: left;\
                        }\
                        table.lista-presenca th {\
                            background-color: #d9d9d9;\
                            font-weight: bold;\
                            text-align: center;\
                            white-space: nowrap;\
                            -webkit-print-color-adjust: exact;\
                            print-color-adjust: exact;\
                        }\
                        table.lista-presenca colgroup col:nth-child(1) { width: 4%; }\
                        table.lista-presenca colgroup col:nth-child(2) { width: 19%; }\
                        table.lista-presenca colgroup col:nth-child(3) { width: 25%; }\
                        table.lista-presenca colgroup col:nth-child(4) { width: 7%; }\
                        table.lista-presenca colgroup col:nth-child(5) { width: 9%; }\
                        table.lista-presenca colgroup col:nth-child(6) { width: 22%; }\
                        table.lista-presenca colgroup col:nth-child(7) { width: 14%; }\
                        table.lista-presenca th.col-num,\
                        table.lista-presenca td.col-num,\
                        table.lista-presenca th.col-tipo,\
                        table.lista-presenca td.col-tipo { text-align: center; }\
                        table.lista-presenca tr:nth-child(even) td {\
                            background-color: #f5f5f5;\
                            -webkit-print-color-adjust: exact;\
                            print-color-adjust: exact;\
                        }\
                        table.lista-presenca td.col-assinatura {\
                            text-align: center;\
                            height: 48px;\
                            vertical-align: middle;\
                            padding: 4px 8px;\
                        }\
                        table.lista-presenca td.col-assinatura .linha-assinatura {\
                            display: block;\
                            border: none;\
                            border-bottom: 1px solid #555;\
                            width: 85%;\
                            margin: 0 auto;\
                            height: 30px;\
                            background: transparent;\
                        }\
                        .rodape-lista { margin-top: 16px; font-size: 9pt; text-align: right; color: #555; }\
                        .no-print { display: none !important; }\
                        thead { display: table-header-group; }\
                        tr { page-break-inside: avoid; }\
                        @page {\
                            margin: 1cm 1.2cm;\
                            @top-center { content: ""; }\
                            @bottom-center { content: ""; }\
                            @top-left { content: ""; }\
                            @top-right { content: ""; }\
                            @bottom-left { content: ""; }\
                            @bottom-right { content: ""; }\
                        }\
                    ';

                    // Abre janela limpa, sem MasterPage
                    var janela = window.open('', 'ListaGGI',
                        'width=1000,height=700,scrollbars=yes,resizable=yes');
                    janela.document.write(
                        '<!DOCTYPE html>' +
                        '<html lang="pt-BR"><head>' +
                        '<meta charset="UTF-8">' +
                        '<title>ListaGGI</title>' +
                        '<style>' + estilos + '</style>' +
                        '</head><body>' +
                        conteudo +
                        '<script>' +
                            'window.onload = function() {' +
                                'window.focus();' +
                                'window.print();' +
                                'window.onafterprint = function(){ window.close(); };' +
                            '};' +
                        '<\/script>' +
                        '</body></html>'
                    );
                    janela.document.close();
                }
            </script>

        </div>
        <!-- fim divImpressao -->

    </div>
</form>
</asp:Content>
