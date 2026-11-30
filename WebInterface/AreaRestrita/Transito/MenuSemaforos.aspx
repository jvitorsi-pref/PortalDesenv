<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuSemaforos.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.MenuSemaforos" %>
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
                <a id="linkTabAux" runat="server" href="~/AreaRestrita/Transito/Semaforos/GerenciarTabelasAuxiliares.aspx" class="AreaNaveg-botao">
                Gerenciar Tabelas Auxiliares
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkGerSemaf" runat="server" href="~/AreaRestrita/Transito/Semaforos/GerenciarSemaforo.aspx" class="AreaNaveg-botao">
                Gerenciar Semafóros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkListSemaf" runat="server" href="~/AreaRestrita/Transito/Semaforos/ListarSemaforos.aspx" class="AreaNaveg-botao">
                Listar Semafóros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkManutSemaf" runat="server" href="~/AreaRestrita/Transito/Semaforos/ManutencaoSemaforo.aspx" class="AreaNaveg-botao">
                Manutenção de Semafóros
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkRelSemaf" runat="server" href="~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx" class="AreaNaveg-botao">
                Relatórios de Semafóros
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
