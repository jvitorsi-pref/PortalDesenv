<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarTabelasAuxiliares.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Sinalizacao.Horizontal.GerenciarTabelasAuxiliares" %>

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
            <div class="row" id="divGerenciar" runat="server">
                <div style="display: flex; flex-direction: row; justify-content: space-between; margin-bottom: 10px; padding-bottom: 15px; border-bottom: 1px dotted lightgray; align-items: center;">
                    <%-- Título --%>
                    <h2 class="Titulo" style="text-align: center; margin-left: 40px;">Gerenciar tabelas auxiliares</h2>

                    <%-- Botões --%>
                    <div>
                        <asp:Button ID="btnOS" runat="server" CssClass="botao" Text="Ordens de Serviço"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="O" ToolTip="Consultar ordens de serviço" />
                        <asp:Button ID="btnRelatorios" runat="server" CssClass="botao" Text="Relatórios"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="Redirecionar_Click" AccessKey="R" ToolTip="Consultar relatórios" />
                    </div>
                </div>

                <div class="col-20" style="text-align: right; font-weight: bold; padding-top: 30px">Situação:</div>
                <div class="col-80" style="text-align: left;">
                    <asp:DropDownList ID="ddlTabelas" runat="server" CssClass="ComboBox"
                        Width="36%" AutoPostBack="True" OnSelectedIndexChanged="ddlTabelas_SelectedIndexChanged">
                        <asp:ListItem Value="-1" Selected="True">SELECIONE</asp:ListItem>
                        <asp:ListItem Value="0">Opções para Descrição de Serviço</asp:ListItem>
                        <asp:ListItem Value="1">Responsável OS</asp:ListItem>
                        <asp:ListItem Value="2">Responsável Geral</asp:ListItem>
                        <asp:ListItem Value="3">Procedência</asp:ListItem>
                        <asp:ListItem Value="4">EXEC-MOP-CTDA</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                </div>

            </div>

            <div class="row" id="divListar" runat="server">
                <br />
                <h2 class="Titulo" id="TitListar" runat="server" style="text-align: center;">
                    <br />
                    Listar tabelas auxiliares</h2>
                Clique para adicionar um novo registro:
                <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Adicionar" Width="100px"
                    CausesValidation="False" OnClick="btnAdicionar_Click" ToolTip="Adicionar Registro" />
                <br />
                <br />
                <%-- Datatable iniciar --%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th>
                            <th class="no-sort coluna-icone"></th>
                            <th class="DataGridOcultaID">ID</th>
                            <th>Nome</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td>
                                        <img src="../../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                    </td>
                                    <td>
                                        <img src="../../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                    </td>
                                    <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                    <td><%# Eval("DSC_NOME") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                <%-- Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final --%>
                <br />
            </div>

            <div class="row" id="divEditar" runat="server">
                <br />
                <h2 class="Titulo" id="TitEditar" runat="server" style="text-align: center;"></h2>

                <div class="col-16" style="text-align: right; font-weight: bold;">Nome:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:TextBox ID="txtNome" runat="server" Width="600px" CssClass="caixa_texto_menor"
                        placeholder="Descrição"></asp:TextBox>
                    <asp:Button ID="btnSalvar" runat="server" CausesValidation="False"
                        CssClass="botao" OnClick="btnSalvar_Click" Text="Salvar" />
                    <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                </div>
            </div>

        </div>
    </form>
</asp:Content>

