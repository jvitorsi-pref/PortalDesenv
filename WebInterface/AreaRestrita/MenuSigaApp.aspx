<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuSigaApp.aspx.cs" MasterPageFile="~/AreaRestrita/Portal.Master" Inherits="WebInterface.AreaRestrita.SigaApp.MenuSigaApp" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair" />
        </div>
    </div>

<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkSigaRotas" runat="server" href="~/AreaRestrita/SigaApp/SigaRotas/SigaRotas.aspx" class="AreaNaveg-botao">
                <i class="fas fa-route"></i> SIGA Rotas
            </a>
        </div>
<a id="lnkDownloadSigaRotas" runat="server" href="?baixar=apk" class="AreaNaveg-botao">
    <i class="fas fa-route">
        <span class="fas fa-download" style="display: inline-block; margin: 0 0 0 6px; font-size: 0.85em; vertical-align: baseline;"></span>
    </i>
    Baixar SIGA Rotas
</a>

    </div>
</div>
</form>
</asp:Content>
