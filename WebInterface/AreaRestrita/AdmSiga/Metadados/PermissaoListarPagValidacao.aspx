<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="PermissaoListarPagValidacao.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.PermissaoListarPagValidacao" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminPermissaoMetadados.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Listar Permissão de Página Validação</h2>
            <div class="col-100" style="text-align:right;">
                <div class="row" id="trTema" runat="server">
	                <div class="col-25" style="text-align:right;font-weight:bold;">Tema:</div>
	                <div class="col-75" style="text-align:left;">
                        <asp:dropdownlist id="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                        datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlTema_SelectedIndexChanged">
                        </asp:dropdownlist>
                        <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
	                </div>
                </div>
                <div class="row" id="trCamada" runat="server">
	                <div class="col-25" style="text-align:right;font-weight:bold;">Camada:</div>
	                <div class="col-75" style="text-align:left;">
                        <asp:dropdownlist id="ddlCamada" runat="server" cssclass="ComboBox" datatextfield="DSC"
                        datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlCamada_SelectedIndexChanged">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-100" style="text-align:center;font-weight:bold;">
                        <asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                            causesvalidation="False" onclick="btnLimpar_Click" tooltip="Limpar" />
                    </div>
                </div>
            </div>

            <div class="row" style="text-align:center" id="trGrid" runat="server">
                <div class="col-100" style="text-align:center;">
						<%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                                    <th>Nome do Usuário</th>
                                    <th>Email do Usuário</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("DSC_EMAIL") %>'>
                                            <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
                                            <td><%# Eval("NOM_USUARIO") %></td>
                                            <td><%# Eval("DSC_EMAIL") %></td>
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
        </div>
    </div>
</form>
</asp:Content>