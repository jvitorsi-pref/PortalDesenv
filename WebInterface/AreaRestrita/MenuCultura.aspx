<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuCultura.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuCultura" %>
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
            <a id="linkListarMetadados" runat="server" href="~/AreaRestrita/Cultura/Equipamentos.aspx" class="AreaNaveg-botao">
                Equipamentos
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkBustos" runat="server" href="~/AreaRestrita/Cultura/BustoEstatuaOutros.aspx" class="AreaNaveg-botao">
                Bustos, Estátuas e Outros
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkRelatorios" runat="server" href="~/AreaRestrita/Cultura/Relatorios/MenuRelatoriosCultura.aspx" class="AreaNaveg-botao">
                Relatórios
            </a>
        </div>

    </div>
</div>
</form>
</asp:Content>