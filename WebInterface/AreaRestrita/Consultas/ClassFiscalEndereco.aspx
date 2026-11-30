<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ClassFiscalEndereco.aspx.cs" Inherits="WebInterface.AreaRestrita.Consultas.ClassFiscalEndereco" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="true"></asp:ScriptManager>

        <div class="row">
            <div class="col-50" style="text-align:left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuConsultas.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align:right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
<div class="AreaNaveg">
        <div class="row"">
            <h2 Class="Titulo" style="text-align:center;"><br />Consulta Classificação Fiscal pelo Endereço</h2>

            <div class="row">
                <div class="col-100" style="text-align:center;" style="position: relative; display: inline-block;">
                    <asp:TextBox ID="ListaEndereco" runat="server" Width="500px" CssClass="caixa_texto_menor"
                        OnTextChanged="ListaEndereco_TextChanged" AutoPostBack="true"
                        placeholder="Escreva o nome do logradouro e começará a aparecer as opções disponíveis"></asp:TextBox>
                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="ListaEndereco" runat="server"
                        ServiceMethod="GetCompletionList" UseContextKey="True" CompletionSetCount="20"
                        CompletionListCssClass="autocomplete_completionListElement_maior"
                        CompletionListItemCssClass="autocomplete_listItem"
                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                    <asp:button id="btnNovaPesquisa" runat="server" cssclass="botao" causesvalidation="False"
                                Text="Nova Pesquisa" width="150px" Visible="false" OnClick="btnNovaPesquisa_Click" />
                    <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
			    </div>
            </div>

            <div class="row" id="divResultado" runat="server">
                <div class="col-100" style="text-align:center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Numeração - Complemento</th>
                                <th>Classificação Fiscal</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DESCRICAO") %></td>
                                        <td><%# Eval("CODIGO") %></td>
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

	    </div>
</div>
    </form>
</asp:Content>



