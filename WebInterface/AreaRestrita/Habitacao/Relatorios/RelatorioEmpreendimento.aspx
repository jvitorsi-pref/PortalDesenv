<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatorioEmpreendimento.aspx.cs" Inherits="WebInterface.AreaRestrita.Habitacao.Relatorios.RelatorioEmpreendimento" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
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
            <h2 class="Titulo" style="text-align: center;">Relatório Empreendimentos Habitacionais</h2>

            <div class="row" id="divListar" runat="server" clientidmode="Static">
                <div class="col-40" style="text-align:left">
                    <div id="divBairro" runat="server" clientidmode="Static">
                        <b>Bairro</b>
                        <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlBairro_SelectedIndexChanged" TabIndex="1"/>
                    </div>
                </div>
                <div class="col-50" style="text-align:left">
                    <div id="divPalavra" runat="server" clientidmode="Static">
                        <b style="margin-right:10px;">Palavra Chave:</b>
                            <asp:TextBox ID="txtPalavraChave" runat="server" CssClass="caixa_texto_menor"
                                Width="230px" ClientIDMode="Static" TabIndex="2" placeholder="Digite um Filtro para a Impressão"></asp:TextBox>
                            <asp:Button ID="btnPesquisar" runat="server" style="margin-left:10px;" CssClass="botao" OnClick="btnPesquisar_Click" Text="Pesquisar"  TabIndex="3"/>
                            <asp:ImageButton id="Msg1" runat='server' ImageUrl="../../../Includes/Icones/ico_Info.png" OnClick="Msg1_Click" ToolTip="Ajuda" />
                    </div>
                </div>
            </div>

                <div class="row" id="divVisualizar" runat="server">
                    <div class="col-100" style="text-align: right;">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>Nome do empreendimento</th>
                                    <th>Situação</th>
                                    <th>Total de unidades</th>
                                    <th>Endereço</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><%# Eval("NOM_EMPREEND") %></td>
                                            <td><%# Eval("DSC_SITUACAO") %></td>
                                            <td><%# Eval("NUM_TOTAL_UNID") %></td>
                                            <td><%# Eval("DSC_ENDERECO") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:HiddenField ID="hfAcao1" runat="server" />
                        <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                        <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
				        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    </div>
                </div>

                <div class="col-100" runat="server" id="divBotoes">
                    <asp:Panel ID="panelButtons" runat="server" Style="text-align: center;">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/Includes/filetype-ico/csv-icon-72x72.png"
                            OnClick="btnExcel_Click" ToolTip="CSV" />
                        <asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                            OnClick="btnGerarPDF_Click" />
                    </asp:Panel>
                </div>
            </div>
        </div>

        <script>
            function focusOnEnter(event, targetId) {
                if (event.key === "Enter") {
                    event.preventDefault(); // Impede o envio padrão do formulário
                    document.getElementById(targetId).focus(); // Foca no botão de pesquisa
                }
            }
        </script>
    </div>
</form>
</asp:Content>
