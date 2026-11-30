<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarCursos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListarCursos" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Cursos</h2>
                <div class="col-100" style="text-align: right;">
                    <div>
                        <asp:Button ID="btnNovo" runat="server" CssClass="botao" OnClick="btnNovo_Click" Text="Novo Curso" />
                    </div>
                </div>
                <div class="col-100" style="text-align: center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Listar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Nome do Curso</th>
                                <th>Disponível</th>
                                <th>Curso Dependente</th>
                                <th>Lista de Espera</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Listar.png" class="action-icon" data-action="ver" title="Listar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width:16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("DSC_DISPONIVEL") %></td>
                                        <td><%# Eval("CURSO_DEPEND") %></td>
                                        <td>
                                            <%# Eval("IND_LISTA_ESPERA").ToString().Trim().ToUpper() == "S" 
                                            ? "<span style='color: orange; font-weight: bold;'>Sim</span>" 
                                            : "<span style='color: green;'>Não</span>" %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
            </div>
        </div>
    </form>
</asp:Content>

