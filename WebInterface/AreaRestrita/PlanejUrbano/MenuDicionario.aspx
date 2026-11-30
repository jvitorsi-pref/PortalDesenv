<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuDicionario.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.MenuDicionario" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="../Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="../Includes/SweetAlert/sweetalert2.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuPlanejamentoUrbano.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkSobre" runat="server" href="~/AreaRestrita/PlanejUrbano/DicionarioRuas/Sobre.aspx" class="AreaNaveg-botao">
                Gerenciar Sobre
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkProjeto" runat="server" href="~/AreaRestrita/PlanejUrbano/DicionarioRuas/Projeto.aspx" class="AreaNaveg-botao">
                Gerenciar Projeto
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCarrossel" runat="server" href="~/AreaRestrita/PlanejUrbano/DicionarioRuas/Carrossel.aspx" class="AreaNaveg-botao">
                Gerenciar Carrossel
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkLogradouro" runat="server" href="~/AreaRestrita/PlanejUrbano/DicionarioRuas/DadosLogradouro.aspx" class="AreaNaveg-botao">
                Gerenciar Logradouros
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkBairros" runat="server" href="~/AreaRestrita/PlanejUrbano/DicionarioRuas/DadosBairros.aspx" class="AreaNaveg-botao">
                Gerenciar Bairros
            </a>
        </div>

    </div>
</div>
</form>
</asp:Content>