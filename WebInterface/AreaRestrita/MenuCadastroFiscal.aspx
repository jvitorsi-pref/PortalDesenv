<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuCadastroFiscal.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuCadastroFiscal" %>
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
            <a id="linkConsultaCondominio" runat="server" href="~/AreaRestrita/CadastroFiscal/ListaNaoDesenhado.aspx" class="AreaNaveg-botao">
                Consulta Condomínio
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkDesenharCondominio" runat="server" href="~/AreaRestrita/CadastroFiscal/LoteCondominio.aspx" class="AreaNaveg-botao">
                Desenhar Condomínio
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkTopoCondominio" runat="server" href="~/AreaRestrita/CadastroFiscal/TopoCondominio.aspx" class="AreaNaveg-botao">
                Topo dos Condomínios
            </a>
        </div>

    </div>
</div>
</form>
</asp:Content>