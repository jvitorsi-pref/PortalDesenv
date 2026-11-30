<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuHabitacao.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuHabitacao" %>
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
                <a id="linkEquipamento" runat="server" href="~/AreaRestrita/Habitacao/EmpreendimentoHabitacional.aspx" class="AreaNaveg-botao">
                    Empreendimento Habitacional
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="A1" runat="server" href="~/AreaRestrita/Habitacao/MenuRelatorios.aspx" class="AreaNaveg-botao">
                    Relatórios
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>
