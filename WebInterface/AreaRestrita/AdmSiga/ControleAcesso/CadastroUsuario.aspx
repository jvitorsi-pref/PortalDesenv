<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CadastroUsuario.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.CadastroUsuario" %>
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
        <div class="row" id="divCadastro" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Cadastrar Usuário</h2>
            <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtNomeUsuario" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" style="text-transform: none" placeholder="Nome Completo"></asp:textbox>
                <asp:Label ID="lblEditar" runat="server" Visible="false"></asp:Label>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtEmail" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="3" oninput="this.value = this.value.toLowerCase();"
                maxlength="100" style="text-transform: none" placeholder="E-mail" onkeypress="javascript:return handleEnter(this, event);"></asp:textbox>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Usuário de conexão QGIS:</div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtUsrBanco" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" style="text-transform: none" placeholder="Deixar em branco, EXCETO se criou usuário no Oracle"></asp:textbox>
                <asp:ImageButton id="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  
                    OnClick="Msg1_Click" ToolTip="Ajuda" />
                <asp:Label ID="lblSenha" runat="server"></asp:Label>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Usuário Ativo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:DropDownList ID="ddlAtivo" runat="server" AutoPostBack="True" cssclass="ComboBox" width="200px">
                    <asp:ListItem Value="">SELECIONE</asp:ListItem>
                    <asp:ListItem Value="S">Sim</asp:ListItem>
                    <asp:ListItem Value="N">Não</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-100"  style="text-align:center;">Usuário será criado e a nova senha será: <b>prefeitura</b></div>
            <div class="col-100"  style="text-align:center;">
                <asp:button id="btnGravar" runat="server" cssclass="botao" text="Gravar"
                onclick="btnGravar_Click" accesskey="G" tooltip="Gravar Registro (Alt + G)" />
                &nbsp;<asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                causesvalidation="False" onclick="btnLimpar_Click" accesskey="L" tooltip="Limpar Registro (Alt + L)" />
                &nbsp;<asp:button id="btnPesquisar" runat="server" cssclass="botao" text="Pesquisar"
                causesvalidation="False" onclick="btnPesquisar_Click" accesskey="P" tooltip="Pesquisar Registro (Alt + P)" />
            </div>
        </div>
    
        <div class="row" id="divPesquisa" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Pesquisar Usuário</h2>
				<%--Datatable iniciar--%>
				<table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Ver/Selecionar -->
                            <th class="no-sort coluna-icone">Situação</th>
                            <th>Nome</th>
                            <th>Email</th>
                            <th>Conexão QGIS</th>
                            <th>Último acesso</th>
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
                                    <td data-order='<%# Eval("DTA_ULT_LOGIN", "{0:yyyy-MM-ddTHH:mm:ss}") %>'>
										<%# Eval("DTA_ULT_LOGIN", "{0:dd/MM/yyyy HH:mm:ss}") %>
									</td>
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
</form>
</asp:Content>
