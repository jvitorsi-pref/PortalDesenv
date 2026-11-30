<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AlterarSenhaUsuario.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.AlterarSenhaUsuario" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="CadastroUsuario.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

	<div class="AreaNaveg">
        <div class="row" id="divPesquisa" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Pesquisar Usuário</h2>
            <div class="col-100" style="text-align:center;">
				<%--Datatable iniciar--%>
				<table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Ver/Selecionar -->
                            <th class="no-sort coluna-icone">Situação</th>
                            <th>Nome</th>
                            <th>Email</th>
                            <th>Banco</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("EMAIL") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Selecionar.png" class="action-icon" data-action="select" title="Ver" style="cursor:pointer;" /></td>
                                    <td style="text-align: center;">
                                        <asp:Image ID="imgStatus" runat="server" />
                                    </td>
                                    <td><%# Eval("NOME") %></td>
                                    <td><%# Eval("EMAIL") %></td>
                                    <td><%# Eval("BANCO") %></td>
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

        <div class="row" id="divUsuario" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Cadastrar Usuário</h2>
            <div class="col-100" style="text-align:right;">
                <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:textbox id="txtNomeUsuario" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="2"
                    maxlength="100" style="text-transform: none" placeholder="Nome Completo" Enabled="false"></asp:textbox>
                </div>

                <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:textbox id="txtEmail" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="3"
                    maxlength="100" style="text-transform: none" placeholder="E-mail" Enabled="false"></asp:textbox>
                </div>

                <div class="col-25" style="text-align:left;font-weight:bold;">Usuário de conexão QGIS:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:textbox id="txtUsrBanco" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="3"
                    maxlength="100" style="text-transform: none" placeholder="Deixar em branco a menos que tenha criado usuário no Oracle" Enabled="false"></asp:textbox>
                </div>

                <div class="col-25" style="text-align:left;font-weight:bold;">Usuário Ativo:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:DropDownList ID="ddlAtivo" runat="server" AutoPostBack="True" cssclass="ComboBox" width="200px" Enabled="false">
                        <asp:ListItem Value="">SELECIONE</asp:ListItem>
                        <asp:ListItem Value="S">Sim</asp:ListItem>
                        <asp:ListItem Value="N">Não</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-100"  style="text-align:center;">
                    <asp:button id="btnAlterarSenha" runat="server" cssclass="botao" text="Alterar Senha"
                    onclick="btnAlterarSenha_Click" accesskey="S" tooltip="Alterar Senha (Alt + S)" />
                </div>
            </div>
        </div>

    </div>
</form>
</asp:Content>
