<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuDefesaCivil.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuDefesaCivil" %>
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
            <a id="linkAbrigos" runat="server" href="~/AreaRestrita/DefesaCivil/Abrigos.aspx" class="AreaNaveg-botao">
                Abrigos
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkAtendEmerg" runat="server" href="~/AreaRestrita/DefesaCivil/AtendEmergencial.aspx" class="AreaNaveg-botao">
                Atendimento Emergencial
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEstacoes" runat="server" href="~/AreaRestrita/DefesaCivil/EstacoesMeteorologicas.aspx" class="AreaNaveg-botao">
                Estações Meteorológicas
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPluviometro" runat="server" href="~/AreaRestrita/DefesaCivil/Pluviometro.aspx" class="AreaNaveg-botao">
                Pluviômetro
            </a>
        </div>
    </div>
</div>

</form>
</asp:Content>

