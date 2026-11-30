<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuRelatorios.aspx.cs" Inherits="WebInterface.AreaRestrita.Satrans.MenuRelatorios" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

     <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuSatrans.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
    <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkRelatoriosSatrans" runat="server" href="~/AreaRestrita/Satrans/Relatorios/RelatoriosOnibus.aspx" class="AreaNaveg-botao">
                    Relatórios Pontos de Ônibus
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelatorioRecarga" runat="server" href="~/AreaRestrita/Satrans/Relatorios/RelatorioRecarga.aspx" class="AreaNaveg-botao">
                    Relatórios Pontos de Recarga
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelatorioTaxi" runat="server" href="~/AreaRestrita/Satrans/Relatorios/RelatorioTaxi.aspx" class="AreaNaveg-botao">
                    Relatórios Pontos de Táxi
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelatorioTerminais" runat="server" href="~/AreaRestrita/Satrans/Relatorios/RelatorioTerminais.aspx" class="AreaNaveg-botao">
                    Relatórios Terminais de Ônibus
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelatorioTrolebus" runat="server" href="~/AreaRestrita/Satrans/Relatorios/RelatorioTrolebus.aspx" class="AreaNaveg-botao">
                    Relatórios Parada de Trolebus
                </a>
            </div>

        </div>
    </div>
    
</form>
</asp:Content>