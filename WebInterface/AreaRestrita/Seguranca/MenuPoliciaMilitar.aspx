<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuPoliciaMilitar.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.MenuPoliciaMilitar" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuSeguranca.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkComando" runat="server" href="~/AreaRestrita/Seguranca/PolMilitar/Comando.aspx" class="AreaNaveg-botao">
                Comando
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkBatalhao" runat="server" href="~/AreaRestrita/Seguranca/PolMilitar/Batalhao.aspx" class="AreaNaveg-botao">
                Batalhão
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkCompanhia" runat="server" href="~/AreaRestrita/Seguranca/PolMilitar/Companhia.aspx" class="AreaNaveg-botao">
                Companhia
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link2Rodoviaria" runat="server" href="~/AreaRestrita/Seguranca/PolMilitar/Rodoviaria.aspx" class="AreaNaveg-botao">
                Rodoviária
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
