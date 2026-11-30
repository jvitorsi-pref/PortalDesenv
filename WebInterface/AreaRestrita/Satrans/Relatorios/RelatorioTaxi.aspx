<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatorioTaxi.aspx.cs" Inherits="WebInterface.AreaRestrita.Satrans.Relatorios.RelatorioTaxi" %>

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
                    <h2 class="Titulo" style="text-align: center;">Relatório Táxi</h2>
                    <br />
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-25">
                            <div id="divBairros" runat="server" clientidmode="Static" style="display:flex; flex-direction:row; align-items: center; gap: 10px;">
                                <b>Bairro:</b>
                                <div>
                                    <asp:DropDownList ID="ddlBairros" runat="server" CssClass="ComboBox" DataTextField="DSC"
                                        DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlBairros_SelectedIndexChanged" TabIndex="1">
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
                                    <th>Número Ponto</th>
                                    <th>Nome Ponto</th>
                                    <th>Descrição Endereço</th>
                                    <th>Número de Telefone</th>
                                    <th>Nome do Bairro</th>
                                    <th>Nome Logradouro</th>
                                    <th>Número Logradouro</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td><%# Eval("NUM_PONTO") %></td>
                                            <td><%# Eval("NOM_PONTO") %></td>
                                            <td><%# Eval("DSC_ENDERECO") %></td>
                                            <td><%# Eval("NUM_TELEFONE") %></td>
                                            <td><%# Eval("NOM_BAIRRO") %></td>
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
