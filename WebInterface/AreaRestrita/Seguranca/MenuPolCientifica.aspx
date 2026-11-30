<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuPolCientifica.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.MenuPolCientifica" %>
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
                <a id="linkIML" runat="server" href="~/AreaRestrita/Seguranca/PolCientifica/IML.aspx" class="AreaNaveg-botao">
                    IML
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkInstituto" runat="server" href="~/AreaRestrita/Seguranca/PolCientifica/Instituto.aspx" class="AreaNaveg-botao">
                    Instituto de Criminalística
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkSuperintendencia" runat="server" href="~/AreaRestrita/Seguranca/PolCientifica/Superintendencia.aspx" class="AreaNaveg-botao">
                    Superintendência
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
