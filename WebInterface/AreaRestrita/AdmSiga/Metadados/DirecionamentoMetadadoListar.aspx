<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DirecionamentoMetadadoListar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.DirecionamentoMetadadoListar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminMetadados.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Direcionamento Metadados</h2>
            <div class="col-100" style="text-align:right;">
                <asp:button id="btnAdicionar" runat="server" cssclass="botao" text="Adicionar" Width="100px"
                causesvalidation="False" onclick="btnAdicionar_Click" accesskey="L" tooltip="Adicionar Registro (Alt + A)" />
			</div>
            <div class="col-100" style="text-align:right;">
			    <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Editar -->
                            <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                            <th>Tema</th>
                            <th>Camada</th>
                            <th>Camada Direcionada</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                    <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
                                    <td><%# Eval("NOME_TEMA") %></td>
                                    <td><%# Eval("NOME_CAMADA") %></td>
                                    <td><%# Eval("NOME_CAMADA_ORIGINAL") %></td>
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
</form>
</asp:Content>