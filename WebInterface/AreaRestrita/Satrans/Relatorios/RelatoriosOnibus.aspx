<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatoriosOnibus.aspx.cs" Inherits="WebInterface.AreaRestrita.Satrans.Relatorios.RelatoriosOnibus1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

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
                    <h2 class="Titulo" style="text-align: center;">Relatório Ônibus</h2>
                    <br />
                    <div class="row" id="divListar" runat="server" clientidmode="Static" style="height:100px;">
                        <div class="col-25" style="display:flex; flex-direction:row; align-items: center; gap: 10px; height:100%">
                            <b>Linha:</b>
                            <div>
                                <asp:DropDownList ID="ddlLinhas" runat="server" CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="200px" TabIndex="1">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-25" style="display:flex; flex-direction:row; align-items: center; gap: 10px; height:100%">
                            <b>Modelo:</b>
                            <div>
                                <asp:DropDownList ID="ddlModelo" runat="server" CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="200px" ClientIDMode="Static" TabIndex="2">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-25" style="display:flex; height: 100%; align-items: center;">
                            <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" OnClick="btnPesquisar_Click" Text="Pesquisar" TabIndex="3" OnClientClick="mostrarLoading();" />
                        </div>
                    </div>

                    <div class="row" id="divVisualizar" runat="server" style="margin-top: 25px;">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th>Nome do Ponto</th>
                                    <th>Linhas Municipais</th>
                                    <th>Nome do Logradouro</th>
                                    <th>Número do Logradouro</th>
                                    <th>Número do Ponto</th>
                                    <th>Modelo do Abrigo</th>
                                    <th>Linhas Intermunicipais</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><%# Eval("NOM_PONTO") %></td>
                                            <td><%# Eval("NUM_LINHAS") %></td>
                                            <td><%# Eval("NOM_LOGRADOURO") %></td>
                                            <td><%# Eval("NUM_LOGRADOURO") %></td>
                                            <td><%# Eval("NUM_PONTO") %></td>
                                            <td><%# Eval("TPO_MODELO") %></td>
                                            <td><%# Eval("NUM_LINHAS_INTERMUNIC") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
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
