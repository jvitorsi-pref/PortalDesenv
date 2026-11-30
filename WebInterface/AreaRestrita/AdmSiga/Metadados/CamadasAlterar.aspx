<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasAlterar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.CamadasAlterar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Metadados/TemaCamadaCategoriaListar.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Alterar Tema da Camada</h2>
            <div class="col-16" style="text-align:left;font-weight:bold;">Camada:</div>
            <div class="col-83" style="text-align:left;">
                <asp:dropdownlist id="ddlCamada" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlCamada_SelectedIndexChanged">
                </asp:dropdownlist>
            </div>

            <div class="col-16" style="text-align:left;font-weight:bold;">Tema:</div>
            <div class="col-83" style="text-align:left;">
                <asp:dropdownlist id="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlTema_SelectedIndexChanged">
                </asp:dropdownlist>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAtualizar" runat="server" cssclass="botao" text="Atualizar" Width="100px"
                causesvalidation="False" onclick="btnAtualizar_Click" Enabled="false" />
            </div>
	    </div>
    </div>
</form>
</asp:Content>
