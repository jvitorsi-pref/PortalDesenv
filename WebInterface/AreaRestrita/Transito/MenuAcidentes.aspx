<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAcidentes.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.MenuAcidentes" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuTransito.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkMapearAcidentes" runat="server" href="~/AreaRestrita/Transito/Acidentes/MapearAcidentes.aspx" class="AreaNaveg-botao">
                Mapear Sinistros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelatoriosAcidentes" runat="server" href="~/AreaRestrita/Transito/Acidentes/MenuRelatoriosAcidentes.aspx" class="AreaNaveg-botao">
                Relatórios de Sinistros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkCarregarInfosiga" runat="server" href="~/AreaRestrita/Transito/Acidentes/CarregarInfosiga.aspx" class="AreaNaveg-botao">
                Carregar Dados do Infosiga
                </a>
            </div>

        </div>
    </div>

</form>
</asp:Content>
