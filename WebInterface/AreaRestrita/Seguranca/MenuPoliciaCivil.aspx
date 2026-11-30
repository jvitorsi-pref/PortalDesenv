<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuPoliciaCivil.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.MenuPoliciaCivil" %>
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
                <a id="linkCentroDetencoes" runat="server" href="~/AreaRestrita/Seguranca/PolCivil/CentroDetencoes.aspx" class="AreaNaveg-botao">
                    Centro de Detenção
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkDelegacias" runat="server" href="~/AreaRestrita/Seguranca/PolCivil/Delegacias.aspx" class="AreaNaveg-botao">
                    Delegacias
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
