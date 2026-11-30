<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarUsuariosDeGrupo.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.ListarUsuariosDeGrupo" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="CadastroUsuario.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align: left;">
             <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row" id="divCadastro" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Listar Usuários por Grupo</h2>
            <div class="col-100" style="text-align:center;">
                <asp:dropdownlist id="ddlGrupo" runat="server" cssclass="ComboBox" datatextfield="DSC_GRUPO"
                    datavaluefield="COD_GRUPO" width="500px" autopostback="true" OnSelectedIndexChanged="ddlGrupo_SelectedIndexChanged">
                </asp:dropdownlist>
            </div>
            <div class="col-100">
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Nome do usuário</th>
                            <th>E-mail do usuário</th>
                            <th>Situação</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("NOM_USUARIO") %></td>
                                    <td><%# Eval("DSC_EMAIL") %></td>
                                    <td><%# Eval("IND_ATIVO") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" style="display:none;" />
				<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
            </div>
        </div>
    </div>
</form>
</asp:Content>
