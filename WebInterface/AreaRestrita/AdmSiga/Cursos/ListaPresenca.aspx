
<%@ Page Title="Lista de Presença" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListaPresenca.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListaPresenca" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .lp {
            max-width: 1000px;
            margin: 30px auto;
            padding: 35px;
            background: #fff;
            color: #222;
            font-family: Arial, sans-serif;
        }

        /* Cabeçalho */
        .lp-cabecalho {
            text-align: center;
            border: 1px solid #333;
            padding: 18px;
            margin-bottom: 20px;
        }

        .lp-cabecalho h1 {
            font-size: 22px;
            text-transform: uppercase;
            margin: 0 0 6px;
            letter-spacing: .5px;
        }

        .lp-cabecalho p {
            margin: 0;
            font-size: 12px;
            color: #555;
        }

        /* Dados do curso */
        .lp-dados {
            width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 20px;
        }

        .lp-dados td {
            border: 1px solid #333 !important;
            padding: 12px !important;
            font-size: 13px;
        }

        .lp-dados strong {
            display: block;
            font-size: 11px;
            text-transform: uppercase;
            color: #555;
            margin-bottom: 5px;
        }

        /* Título da relação */
        .lp-titulo-secao {
            font-size: 13px;
            font-weight: bold;
            text-transform: uppercase;
            margin: 20px 0 8px;
        }

        /* Tabela de participantes */
        .lp table.lp-lista {
            display: table !important;
            width: 100% !important;
            border-collapse: collapse !important;
            table-layout: fixed !important;
            margin: 0 !important;
        }

        .lp-lista thead {
            display: table-header-group !important;
        }

        .lp-lista tbody {
            display: table-row-group !important;
        }

        .lp-lista tr {
            display: table-row !important;
        }

        .lp-lista th,
        .lp-lista td {
            display: table-cell !important;
            border: 1px solid #333 !important;
            padding: 10px !important;
            font-size: 12px;
            vertical-align: middle !important;
            box-sizing: border-box;
        }

        .lp-lista th {
            background: #e9edf2 !important;
            text-align: center !important;
            text-transform: uppercase;
            font-weight: bold;
            white-space: nowrap !important;
        }

        .lp-lista th:nth-child(1),
        .lp-lista td:nth-child(1) {
            width: 45px !important;
            text-align: center !important;
        }

        .lp-lista th:nth-child(2),
        .lp-lista td:nth-child(2) {
            width: 40% !important;
        }

        .lp-lista th:nth-child(3),
        .lp-lista td:nth-child(3) {
            width: auto !important;
        }

        .lp-lista td {
            height: 38px !important;
        }

        /* Assinatura do responsável */
        .lp-responsavel {
            width: 100%;
            margin-top: 55px;
            text-align: center;
        }

        .lp-responsavel-linha {
            width: 55%;
            margin: 0 auto;
            border-top: 1px solid #333;
            padding-top: 8px;
            font-size: 12px;
        }

        /* Rodapé */
        .lp-rodape {
            text-align: right;
            font-size: 10px;
            color: #666;
            margin-top: 25px;
        }

        /* Botão de impressão */
        .nao-imprimir {
            text-align: right;
            margin-bottom: 20px;
        }

        /* Impressão */
        @media print {

            @page {
                size: A4 portrait;
                margin: 15mm;
            }

            body {
                background: #fff !important;
            }

            .lp {
                max-width: none;
                margin: 0;
                padding: 0;
            }

            .nao-imprimir {
                display: none !important;
            }

            .lp-lista th {
                background: #e9edf2 !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }

            .lp-lista tr {
                page-break-inside: avoid !important;
            }

            .lp-responsavel {
                page-break-inside: avoid;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <form id="frmMasterPortal" runat="server">

        <div class="lp">

            <div class="nao-imprimir">
                <button type="button" class="botao" onclick="window.print()">
                    Imprimir lista
                </button>
            </div>

            <!-- Cabeçalho -->
            <div class="lp-cabecalho">
                <h1>Lista de Presença</h1>
                <p>Registro de frequência dos participantes</p>
            </div>

            <!-- Informações do curso -->
            <table class="lp-dados">
                <tr>
                    <td colspan="2">
                        <strong>Curso</strong>
                        <asp:Label ID="lblCurso" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <strong>Turma</strong>
                        <asp:Label ID="lblTurma" runat="server" />
                    </td>

                    <td>
                        <strong>Aula</strong>
                        <asp:Label ID="lblAula" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td>
                        <strong>Data</strong>
                        ____/____/________
                    </td>

                    <td>
                        <strong>Local</strong>
                        __________________________________
                    </td>
                </tr>
            </table>

            <!-- Relação de participantes -->
            <div class="lp-titulo-secao">
                Relação de participantes
            </div>

            <table class="lp-lista">

                <thead>
                    <tr>
                        <th>Nº</th>
                        <th>Nome completo</th>
                        <th>Assinatura</th>
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="rptAlunos" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <%# Container.ItemIndex + 1 %>
                                </td>

                                <td>
                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %>
                                </td>

                                <td>&nbsp;</td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>

            </table>

            <!-- Assinatura do responsável -->
            <div class="lp-responsavel">
                <div class="lp-responsavel-linha">
                    Assinatura do responsável pela aula
                </div>
            </div>

            <!-- Rodapé -->
            <div class="lp-rodape">
                Documento para controle de frequência
            </div>

        </div>

    </form>

</asp:Content>
