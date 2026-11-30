<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="PalavraChaveEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.PalavraChaveEditar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Metadados/PalavraChaveListar.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
            <div class="col-25" style="text-align:left;font-weight:bold;">Palavra Chave:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtPalavraChave" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Identificação:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlIdentificacao" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" AutoPostBack="True"></asp:dropdownlist>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Tipo Palavra:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlTipoPalavra" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" AutoPostBack="True"></asp:dropdownlist>
			</div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>
	    </div>
    </div>
</form>
</asp:Content>
