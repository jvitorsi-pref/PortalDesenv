<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AreaRestrita/Portal.Master" CodeBehind="RelatoriosEducacao.aspx.cs" Inherits="WebInterface.AreaRestrita.Educacao.Relatorios.RelatoriosEducacao" %>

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
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade"/>
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row">
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;">Relatório Equipamentos</h2>
            <br />
            <div class="row" id="divListar" runat="server" clientidmode="Static">
                <div class="col-40" style="text-align:left">
                    <div id="divTipo" runat="server" clientidmode="Static">
                        <b style="margin-right:10px;">Tipo:</b>
                        <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="350px" AutoPostBack="True" OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged" TabIndex="1">
                        </asp:DropDownList>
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
                    <br /><br />
					<%--Datatable iniciar--%>
				    <table id="TabelaDados" class="display DtaGrid DtaGridTable" data-hf-acao="hfAcao" data-hf-id="hfIdRegistro" data-botao="btnTabelaDados" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Nome do Equipamento</th>
                                <th>E-mail Contato</th>
                                <th>Número de Telefone</th>
                                <th>Endereço</th>
                                <th>Situação</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                        <td><%# Eval("EMAIL") %></td>
                                        <td><%# Eval("TELEFONE") %></td>
                                        <td><%# Eval("ENDERECO") %></td>
                                        <td><%# Eval("SITUACAO") %></td>
                                    </tr> 
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
					<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
            </div>
                
                <br />
                <div class="col-100" runat="server" id="divBotoes" visible="false">
                    <asp:Panel ID="panelButtons" runat="server" Style="text-align: center;">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/Includes/filetype-ico/csv-icon-72x72.png"
                            OnClick="btnExcel_Click" ToolTip="Exportar para CSV" />
                        <asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                            OnClick="btnGerarPDF_Click" ToolTip="Exportar para PDF" />
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>