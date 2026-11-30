<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="NomeadosPorSecretaria.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.GGI.Relatorios.NomeadosPorSecretaria" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
			<%--Datatable iniciar--%>
            <asp:Repeater ID="rpTabelas" runat="server" OnItemDataBound="rpTabelas_ItemDataBound">
                <ItemTemplate>
                    <div class="col-100" style="text-align:center;">
                        <h2 class="Titulo" style="text-align:center;"><%# Eval("DSC") %></h2>
                        <table id="nomeacoes" class="display DtaGrid DtaGridTable" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>Nome do Nomeado</th>
                                    <th>Telefone</th>
                                    <th>E-mail</th>
                                    <th>Tipo</th>
                                    <th>Data Nomeação</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptNomeacoes" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><%# Eval("NOM_NOMEADO") %></td>
                                            <td><%# Eval("DSC_TELEFONE") %></td>
                                            <td><%# Eval("DSC_EMAIL_NOMEADO") %></td>
                                            <td><%# Eval("TPO_REPRESENTANTE") %></td>
                                            <td><%# Eval("DTA_NOMEACAO", "{0:dd/MM/yyyy}") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
		    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
        </div>
    </div>
</form>
</asp:Content>
