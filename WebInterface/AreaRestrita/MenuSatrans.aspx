<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuSatrans.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuSatrans" %>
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
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkPontosTrolebus" runat="server" href="~/AreaRestrita/Satrans/ParadaTrolebus.aspx" class="AreaNaveg-botao">
                Paradas de Trólebus
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPontosOnibus" runat="server" href="~/AreaRestrita/Satrans/PontosOnibus.aspx" class="AreaNaveg-botao">
                Pontos de Ônibus
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPontosRecarga" runat="server" href="~/AreaRestrita/Satrans/PontosRecarga.aspx" class="AreaNaveg-botao">
                Pontos de Recarga
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPontosTaxi" runat="server" href="~/AreaRestrita/Satrans/PontosTaxi.aspx" class="AreaNaveg-botao">
                Pontos de Taxi
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkTerminais" runat="server" href="~/AreaRestrita/Satrans/TerminaisOnibus.aspx" class="AreaNaveg-botao">
                Terminais de Ônibus
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkRelatoriosSatrans" runat="server" href="~/AreaRestrita/Satrans/MenuRelatorios.aspx" class="AreaNaveg-botao">
                Relatórios
            </a>
        </div>
    </div>

</div>    
</form>
</asp:Content>
