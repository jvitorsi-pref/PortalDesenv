<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuTransito.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuTransito" %>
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
                <a id="linkTransitoAcidentes" runat="server" href="~/AreaRestrita/Transito/MenuAcidentes.aspx" class="AreaNaveg-botao">
                Sinistros de Trânsito
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkTransitoSemaforos" runat="server" href="~/AreaRestrita/Transito/MenuSemaforos.aspx" class="AreaNaveg-botao">
                Semafóros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkTransitoSinalizacao" runat="server" href="~/AreaRestrita/Transito/MenuSinalizacao.aspx" class="AreaNaveg-botao">
                Sinalização
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkTransitoRadares" runat="server" href="~/AreaRestrita/Transito/MenuRadares.aspx" class="AreaNaveg-botao">
                Radares
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkHierarquizacao" runat="server" href="~/AreaRestrita/Transito/MenuHierarquizacao.aspx" class="AreaNaveg-botao">
                Hierarquização
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkContagemVeicular" runat="server" href="~/AreaRestrita/Transito/ContagemVeicular.aspx" class="AreaNaveg-botao">
                Contagem Veicular
                </a>
            </div>

        </div>
    </div>

</form>
</asp:Content>