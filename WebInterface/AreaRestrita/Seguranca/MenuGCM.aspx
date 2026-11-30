<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuGCM.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.MenuGCM" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align: left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuSeguranca.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkCorregedoria" runat="server" href="~/AreaRestrita/Seguranca/GCM/Corregedoria.aspx" class="AreaNaveg-botao">
                    Corregedoria
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkDestacamento" runat="server" href="~/AreaRestrita/Seguranca/GCM/Destacamento.aspx" class="AreaNaveg-botao">
                    Destacamento
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkInspetoria" runat="server" href="~/AreaRestrita/Seguranca/GCM/Inspetoria.aspx" class="AreaNaveg-botao">
                    Inspetoria
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkSegurancaPatrimonial" runat="server" href="~/AreaRestrita/Seguranca/GCM/Patrimonial.aspx" class="AreaNaveg-botao">
                    Segurança Patrimonial
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
