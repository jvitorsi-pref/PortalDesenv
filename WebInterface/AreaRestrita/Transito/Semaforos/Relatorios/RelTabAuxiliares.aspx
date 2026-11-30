<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelTabAuxiliares.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelTabAuxiliares" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <h2 class="Titulo" style="text-align: center;">RELATÓRIO DE TABELAS AUXILIARES</h2>

            <div class="row" id="divPesquisar" runat="server" clientidmode="Static">
                <div class="col-100">
                    <b>Selecione a tabela para inserir dados:</b>
                    <asp:DropDownList ID="ddlTabelas" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlTabelas_SelectedIndexChanged" TabIndex="2">
                        <asp:ListItem Value="-1" Selected="True">SELECIONE</asp:ListItem>
                        <asp:ListItem Value="1">ASSUNTO</asp:ListItem>
                        <asp:ListItem Value="2">CONDIÇÕES DO SEMÁFORO</asp:ListItem>
                        <asp:ListItem Value="19">EQUIPE</asp:ListItem>
                        <asp:ListItem Value="5">EQUIPE DE EXECUÇÃO HORIZONTAL</asp:ListItem>
                        <asp:ListItem Value="6">FUNCIONÁRIOS</asp:ListItem>
                        <asp:ListItem Value="7">LÂMPADAS</asp:ListItem>
                        <asp:ListItem Value="17">REDE</asp:ListItem>
                        <asp:ListItem Value="4">RELAÇÃO ENTRE LOGRADOUROS</asp:ListItem>
                        <asp:ListItem Value="16">ROTA</asp:ListItem>
                        <asp:ListItem Value="9">SERVIÇO PROVENIENTE DE</asp:ListItem>
                        <asp:ListItem Value="18">SINCRONISMO</asp:ListItem>
                        <asp:ListItem Value="13">SITUAÇÃO</asp:ListItem>
                        <asp:ListItem Value="3">TIPO DE CONTROLADOR</asp:ListItem>
                        <asp:ListItem Value="11">TIPO DE DOCUMENTO</asp:ListItem>
                        <asp:ListItem Value="8">TIPO DE SINALIZAÇÃO VERTICAL</asp:ListItem>
                        <asp:ListItem Value="10">TIPO DE SOLICITANTE</asp:ListItem>
                        <asp:ListItem Value="12">VOLTAGEM</asp:ListItem>
                    </asp:DropDownList>
                    <asp:TextBox ID="txt_Tpo_Tabela" runat="server" CssClass="campo_oculto" Width="50px"
                        MaxLength="500" Style="text-transform: none" Enabled="False" TabIndex="1"
                        Visible="False"></asp:TextBox>

                </div>
            </div>

            <div class="row" id="divVisualizar" runat="server" clientidmode="Static">
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Código</th>
                            <th>Nome</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("CODIGO") %></td>
                                    <td><%# Eval("NOME") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
            </div>

            <div class="row" id="divBotao" runat="server" clientidmode="Static">
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                        CausesValidation="False" OnClick="btnLimpar_Click" />
                </div>
            </div>

        </div>
    </form>
</asp:Content>
