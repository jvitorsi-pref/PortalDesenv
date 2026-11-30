<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.CamadasEditar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
            <div class="col-16" style="text-align:left;font-weight:bold;">Camada:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtNomCamada" runat="server" CssClass="caixa_texto_menor" 
                width="400px" Height="48px"></asp:TextBox>
                <asp:TextBox ID="txtIDTema" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtIDTemaDescricao" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Ativo:</div>
            <div class="col-83" style="text-align:left;">
                <asp:CheckBox ID="chkAtivo" runat="server" />
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Gravar" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>
	    </div>
    </div>
</form>
</asp:Content>
