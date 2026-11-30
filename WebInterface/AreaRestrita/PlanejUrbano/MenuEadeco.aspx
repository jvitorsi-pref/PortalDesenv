<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuEadeco.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.MenuEadeco" %>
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
            <a id="linkGerenciarEadeco" runat="server" href="EADECO/GerenciarEadeco.aspx" class="AreaNaveg-botao">
                Gerenciar Acervo Técnico
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkInserirEadeco" runat="server" href="EADECO/InserirEadeco.aspx" class="AreaNaveg-botao">
                Inserir Acervo Técnico
            </a>
        </div>
    </div>
</div>
</form>
</asp:Content>