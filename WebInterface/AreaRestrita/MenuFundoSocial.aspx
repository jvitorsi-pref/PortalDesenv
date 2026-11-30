<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuFundoSocial.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuFundoSocial" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkBancoAlimentos" runat="server" href="~/AreaRestrita/FundoSocial/BancoAlimentos.aspx" class="AreaNaveg-botao">
                Gerenciar <br /> Banco de Alimentos
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEscolaOuro" runat="server" href="~/AreaRestrita/FundoSocial/EscolaOuro.aspx" class="AreaNaveg-botao">
                Gerenciar<br /> Escola de Ouro
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkFundoSuperintendencia" runat="server" href="~/AreaRestrita/FundoSocial/FundoSuperintendencia.aspx" class="AreaNaveg-botao">
                Gerenciar<br /> Superintendencia
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkLojaSolidaria" runat="server" href="~/AreaRestrita/FundoSocial/LojaSolidaria.aspx" class="AreaNaveg-botao">
                Gerenciar<br /> Loja Solidária
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEntidades" runat="server" href="~/AreaRestrita/FundoSocial/Entidades.aspx" class="AreaNaveg-botao">
                Gerenciar<br /> Entidades
            </a>
        </div>
    </div>
</div>

</form>
</asp:Content>

