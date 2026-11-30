<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuEsporte.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuEsporte" %>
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
            <a id="linkFormaEsport" runat="server" href="~/AreaRestrita/Esporte/AtvFormacaoEsportiva.aspx" class="AreaNaveg-botao">
                Formação Esportiva
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPromoSaude" runat="server" href="~/AreaRestrita/Esporte/AtvPromocaoSaude.aspx" class="AreaNaveg-botao">
                Promoção de Saúde
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEquipeRendimento" runat="server" href="~/AreaRestrita/Esporte/AtvEquipeRendimento.aspx" class="AreaNaveg-botao">
                Equipe de Rendimento
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCamposDistritais" runat="server" href="~/AreaRestrita/Esporte/CamposDistritais.aspx" class="AreaNaveg-botao">
                Campos Distritais
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEquipamentosEsporte" runat="server" href="~/AreaRestrita/Esporte/EquipamentoEsporte.aspx" class="AreaNaveg-botao">
                Equipamentos Esporte
            </a>
        </div>
    </div>
</div>
</form>
</asp:Content>
