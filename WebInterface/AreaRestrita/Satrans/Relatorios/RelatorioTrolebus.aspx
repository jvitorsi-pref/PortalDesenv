<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatorioTrolebus.aspx.cs" Inherits="WebInterface.AreaRestrita.Satrans.Relatorios.RelatorioTrolebus" %>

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
                    <h2 class="Titulo" style="text-align: center;">Relatório Trólebus</h2>
                    <br />
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-25">
                            <div id="divSentido" runat="server" clientidmode="Static">
                                <b>Sentido</b>
                                <div>
                                    <asp:DropDownList ID="ddlSentido" runat="server" CssClass="ComboBox" DataTextField="DSC"
                                        DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlSentido_SelectedIndexChanged" TabIndex="1">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row" id="divVisualizar" runat="server">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>Nome da Parada</th>
                                    <th>Número de Linhas</th>
                                    <th>Descrição das Linhas</th>
                                    <th>Descrição do Sentido</th>
                                    <th>Nome Logradouro</th>
                                    <th>Número Logradouro</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><%# Eval("NOM_PARADA") %></td>
                                            <td><%# Eval("NUM_LINHAS") %></td>
                                            <td><%# Eval("DSC_LINHAS") %></td>
                                            <td><%# Eval("DSC_SENTIDO") %></td>
                                            <td><%# Eval("NOM_LOGRADOURO") %></td>
                                            <td><%# Eval("NUM_LOGRADOURO") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    </div>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
