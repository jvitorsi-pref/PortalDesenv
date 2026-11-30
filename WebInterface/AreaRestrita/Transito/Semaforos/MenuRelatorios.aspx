<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuRelatorios.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.MenuRelatorios" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Transito/MenuSemaforos.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="link1" runat="server" href="~/AreaRestrita/Transito/Semaforos/Relatorios/RelTabAuxiliares.aspx" class="AreaNaveg-botao">
                    Tabelas Auxliares
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link2" runat="server" href="~/AreaRestrita/Transito/Semaforos/Relatorios/RelSemaforoCruza.aspx" class="AreaNaveg-botao">
                    Quantitativo Cruzamentos Semafórizados
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link3" runat="server" href="~/AreaRestrita/Transito/Semaforos/Relatorios/RelManutSemaforo.aspx" class="AreaNaveg-botao">
                    Quantitativo Manutenção Período
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link4" runat="server" href="~/AreaRestrita/Transito/Semaforos/Relatorios/RelManutSemaforoCruza.aspx" class="AreaNaveg-botao">
                    Quantitativo Manutenção Cruzamento
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link5" runat="server" href="~/AreaRestrita/Transito/Semaforos/Relatorios/RelManutGeral.aspx" class="AreaNaveg-botao">
                    Tipo de Manutenção Semafóros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link6" runat="server" href="~\AreaRestrita\Transito\Semaforos\Relatorios\RelServicos.aspx" class="AreaNaveg-botao">
                    Quantitativo de Serviços por dia
                </a>
            </div>
        </div>
    </div>
</form>
</asp:Content>
