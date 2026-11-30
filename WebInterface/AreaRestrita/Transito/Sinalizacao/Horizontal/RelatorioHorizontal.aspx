<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatorioHorizontal.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal.RelatorioHorizontal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- Tabela material --%>
    <style>
        .dataHeader {
            font-weight: bold;
            background-color: #4f81bd;
            color: #000;
            text-transform: uppercase;
        }

        .tabela {
            font-size: 13px;
            color: #000;
            background-color: #fff;
            border: #000;
            border-style: double;
            border-top-width: 1px;
            border-right-width: 1px;
            border-bottom-width: 1px;
            border-left-width: 1px;
            vertical-align: middle;
        }
    </style>

    <%-- Tabela 1 geral --%>
    <style>
        .divSubtitulostabela {
            border-bottom: 1px solid;
            padding: 4px;
            background-color: #BFBFBF;
        }

        .camposOS {
            background-color: white;
            padding: 0;
        }

        .SubTitulosTabela {
            font-weight: bold;
            font-size: 10px;
        }

        .divLabelstabela {
            font-weight: bold;
            font-size: 10px;
            padding: 2px;
            margin: 2px;
            margin-left: 16px;
            margin-right: 16px;
            padding: 2px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" EnableScriptGlobalization="true"></asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row">
                <div class="col-100">

                    <div style="display: flex; flex-direction: row; justify-content: space-between; margin-bottom: 10px; padding-bottom: 15px; border-bottom: 1px dotted lightgray;">
                        <%-- Título --%>
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server" Style="margin-left: 40px;"></asp:Label>
                        <%-- Botões --%>
                        <div>
                            <asp:Button ID="btnOS" runat="server" CssClass="botao" Text="Ordens de Serviço"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="O" ToolTip="Consultar ordens de serviço" />
                            <asp:Button ID="btnTabelasAuxiliares" runat="server" CssClass="botao" Text="Tabelas Auxiliares"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="T" ToolTip="Gerenciar tabelas auxiliares" />
                        </div>
                    </div>

                    <%-- Seletor de tipo de relatório --%>
                    <div id="divSeletorTpoRelat" runat="server">
                        <div class="col-20 tituloCampo" style="text-align: right; font-weight: bold; font-size: 14px; padding-top: 30px;">Tipo do relatório:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlTpoRelatorio" runat="server" CssClass="ComboBox" Width="36%" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" OnSelectedIndexChanged="ddlTpoRelatorio_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="0">Geral</asp:ListItem>
                                <asp:ListItem Value="1">Via</asp:ListItem>
                                <asp:ListItem Value="2">Data</asp:ListItem>
                                <asp:ListItem Value="3">Procedência</asp:ListItem>
                                <asp:ListItem Value="4">Tipo de sinalização</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <%-- 
                        Relatório por ordem de serviço 
                        <div id="divRelatorioOS" runat="server" visible="false">
                            <div id="divSeletorOS" class="row" runat="server" clientidmode="Static" visible="false">
                                <div class="col-50" style="text-align: left; padding-bottom: 5px;" visible="false"></div>

                            </div>
                        </div>
                    --%>

                    <%-- Relatório por via --%>
                    <div id="divRelatorioVia" runat="server" visible="false">
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome da via:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="260px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500"
                                placeholder="Digite apenas o nome do logradouro." TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading();" AutoPostBack="true"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>
                    </div>

                    <%-- Relatório por data --%>
                    <div id="divRelatorioData" runat="server" visible="false">
                        <div class="col-50" style="text-align: right; font-weight: bold;">
                            Período de:
                            <asp:TextBox ID="txtDataInicial" runat="server" Width="120px" CssClass="caixa_texto_menor"
                                MaxLength="10" placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="1"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDataInicial" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                        <div class="col-50" style="text-align: left; font-weight: bold;">
                            Até:
                            <asp:TextBox ID="txtDataFinal" runat="server" Width="120px" CssClass="caixa_texto_menor"
                                MaxLength="10" placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="2"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDataFinal" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>

                    <div id="divRelatorioTpoSinaliz" runat="server" visible="false">
                        <%-- Datatable iniciar --%>
                        <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <th class="DataGridOcultaID">ID</th>
                                    <th>Nome</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados2" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("DSC_NOME") %>'>
                                            <td>
                                                <img src="../../../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td><%# Eval("DSC_NOME") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:HiddenField ID="hfAcao2" runat="server" />
                        <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                        <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                        <%-- Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final --%>
                    </div>

                    <%-- Relatório por procedencia --%>
                    <div id="divRelatorioProced" runat="server" visible="false">
                        <div id="divSeletorProced" runat="server" visible="false">
                            <div class="col-20 tituloCampo">Procedencia:</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:DropDownList ID="ddlProcedencia" runat="server" CssClass="ComboBox" Width="200px" TabIndex="12" OnSelectedIndexChanged="ddlProcedencia_SelectedIndexChanged"
                                    onkeypress="javascript:return handleEnter(this, event);" DataValueField="ID" DataTextField="DSC_NOME">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div id="divTabelaProced" runat="server" visible="false">
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px; margin-top: 50px;'>
                                <tr style='background-color: #bfbfbf; font-weight: bold;'>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='16'>Soma-Marcações-Legendas e Pictogramas - m²</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total Marcações - Tinta</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold;' colspan='3'>Apagamento - Pto</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold;' colspan='3'>Ciclo - Faixa - Vm</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold;' colspan='3'>Fresa - Remoção</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold; border-bottom: none;' colspan='3' rowspan='3'></td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Legendas-Pictogramas-Tinta</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>Qtde</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>ML</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>M²</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>Qtde</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>ML</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>M²</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>Qtde</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>ML</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>M²</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Outros Serviços-Tinta</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Soma Total Marcações - Legendas - Pictogramas - Tintas</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold;' colspan='3'>Laminado</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold; border-top: none;' colspan='10' rowspan='3'></td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Metacrílicas</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>Qtde</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>ML</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>M²</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Marcações-Hot Spray</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;'>0</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Marcações-Extrudado</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #bfbfbf; font-weight: bold;' colspan='12'>Baldes de Tinta (18l) - Cores - Total (Média)</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Legendas-Extrudado</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Am-M²</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Az-M²</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Bco-M²</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='3'>Pto-M²</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='3'>Vm²</th>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Marcações-Laminado</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='3'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='3'>0</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Total-Legendas-Pictogramas-Laminado</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='8'>Soma Total - Baldes de Tinta</th>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='4'>0</td>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #e6e6e6' colspan='3'>Soma Total Marcações - Legendas - Pictogramas (MOP-CLD)</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='12'></td>
                                </tr>
                                <tr style='background-color: #bfbfbf; font-weight: bold;'>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='16'>Marcações - DET - GST</td>
                                </tr>
                                <tr style='background-color: #e6e6e6;'>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='2'>Tinta</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>R-Acrílica</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Hot-Spray</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Extrudado</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Ext-Leg</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Marc-Lam.</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Leg-Pic-Lam</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>T-Marc-Leg e Pict</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Remoção</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Tachas</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Tachão</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='2'>Baliz</th>
                                </tr>
                                <tr style='background-color: #e6e6e6;'>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>M-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>B-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>M-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>B-Direc</th>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                </tr>
                                <tr style='background-color: #bfbfbf; font-weight: bold;'>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='16'>Marcações - CTDA - CLD - Comparativo</td>
                                </tr>
                                <tr style='background-color: #e6e6e6;'>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='2'>Tinta</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>R-Acrílica</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Hot-Spray</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Extrudado</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Ext-Leg</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Marc-Lam.</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Leg-Pic-Lam</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>T-Marc-Leg e Pict</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='1'>Remoção</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Tachas</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' colspan='2'>Tachão</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;' rowspan='2' colspan='2'>Baliz</th>
                                </tr>
                                <tr style='background-color: #e6e6e6;'>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>M-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>B-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>M-Direc</th>
                                    <th style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif; background-color: #ccc;'>B-Direc</th>
                                </tr>
                                <tr>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='2'>0</td>
                                    <td style='border: 1px solid #000; text-align: center; padding: 5px; font-size: 10px; font-family: Verdana, sans-serif;' colspan='1'>0</td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div id="divPesquisar" runat="server" class="col-100" style="display: flex; justify-content: center;">

                        <div class="col-40">
                            <div class="col-25 tituloCampo" style="text-align: left; font-weight: bold; font-size: 14px; padding-top: 30px;">Conteúdo:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlTpoPdf" runat="server" CssClass="ComboBox" Width="300px" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="0">Ordens de Serviço</asp:ListItem>
                                    <asp:ListItem Value="1">Ordens de Serviço + Complementares</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-20" style="height: 110px; display: flex; justify-content: center; align-items: center;">
                            <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                                TabIndex="4" onkeypress="javascript:return handleEnter(this, event);" AccessKey="P"
                                CausesValidation="False" OnClientClick="mostrarLoading()" OnClick="btnPesquisar_Click" />
                        </div>
                    </div>

                    <div id="divTabela" runat="server">
                        <div id="divTabelaOS" class="col-100" style="text-align: center;">

                            <div class="col-100">
                                <asp:Label CssClass="Subtitulo" ID="lblTituloOSPorTpo" runat="server" Text="Ordens de serviço" Style="margin-left: 0;"></asp:Label>
                            </div>
                            <div>
                                <%-- Datatable iniciar --%>
                                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;" data-child-label="Materiais">
                                    <thead>
                                        <tr>
                                            <th class="no-sort details-control coluna-icone"></th>
                                            <%--  ícone [+] --%>
                                            <th>Ordem de Serviço</th>
                                            <th class="no-sort" style="display: none;"></th>
                                            <%-- Cabeçalho da filha --%>
                                            <th>Tipo de Serviço</th>
                                            <th>Endereço</th>
                                            <th>Procedência</th>
                                            <th>Ano da O.S.</th>
                                            <th class="no-sort coluna-icone"></th>
                                            <%--Botão de relatório--%>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                                            <ItemTemplate>
                                                <tr data-id='<%# Eval("ID") %>' style="text-align: left;">
                                                    <td class="details-control" title="Materiais"></td>

                                                    <td><%# Eval("NUM_OS") %></td>

                                                    <td class="child-row-data" style="display: none;">
                                                        <br />
                                                        Quantidade de serviços: <%# Eval("QTDE_SERVICO") %>
                                                        <br />
                                                        Metros Lineares: <%# Eval("ML") %>
                                                        <br />
                                                        M² Preto: <%# Eval("PRETO") %>
                                                        <br />
                                                        M² Branco: <%# Eval("BRANCO") %>
                                                        <br />
                                                        M² Azul: <%# Eval("AZUL") %>
                                                        <br />
                                                        M² Amarelo: <%# Eval("AMARELO") %>
                                                        <br />
                                                        M² Vermelho: <%# Eval("VERMELHO") %>
                                                        <br />
                                                        Total de M²: <%# Eval("TOTAL") %>
                                                        <br />
                                                        ----------------------------------------------------------------
                                                        <br />
                                                        <strong><%# Eval("NUM_OS_COMPLEMENTAR") %></strong>
                                                    </td>

                                                    <td><%# Eval("DSC_TPO_SERVICO") %></td>
                                                    <td><%# Eval("ENDERECO") %></td>
                                                    <td><%# Eval("IND_PROCEDENCIA") %></td>
                                                    <td><%# Eval("DSC_ANO") %></td>
                                                    <td>
                                                        <img src="../../../../Includes/Icones/ico_Listar.png" class="action-icon" data-action="ver" title="Ver" style="cursor: pointer;" />
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
                                <asp:HiddenField ID="hfAcao1" runat="server" />
                                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                                <%-- Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final --%>
                            </div>

                            <%-- Botão para baixar pdf do relatorio --%>
                            <div id="divBtnPdf" runat="server" class="col-100" style="text-align: center;" visible="false">
                                <asp:ImageButton ID="btnGerarPdf" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                                    OnClick="btnGerarPDF_Click" />
                            </div>
                        </div>

                        <div id="divCamposOS" runat="server" visible="false">
                            <%-- linha 1 --%>
                            <asp:Label ID="lblPeriodo" runat="server" />
                            <asp:Label ID="lblDocumento" runat="server" />
                            <asp:Label ID="lblGerRespo" runat="server" />

                            <%-- 2 --%>

                            <asp:Label ID="lblOS" runat="server" />
                            <asp:Label ID="lblDataEmissao" runat="server" />
                            <asp:Label ID="lblExecMopCTDA" runat="server" />


                            <asp:Label ID="lblExecutor" runat="server" />
                            <asp:Label ID="lblLocal" runat="server" />
                            <asp:Label ID="lblZIT_Setores" runat="server" />
                        </div>

                    </div>
                </div>

                <asp:HiddenField ID="hdnID" runat="server" />

            </div>
        </div>
    </form>
</asp:Content>
