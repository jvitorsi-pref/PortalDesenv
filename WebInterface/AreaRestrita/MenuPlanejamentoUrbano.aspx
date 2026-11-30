<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuPlanejamentoUrbano.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuPlanejamentoUrbano" %>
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
            <a id="linkEadeco" runat="server" href="~/AreaRestrita/PlanejUrbano/MenuEadeco.aspx" class="AreaNaveg-botao">
                Acervo Técnico
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkDicionario" runat="server" href="~/AreaRestrita/PlanejUrbano/MenuDicionario.aspx" class="AreaNaveg-botao">
                Dicionário
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkMobUrbano" runat="server" href="~/AreaRestrita/PlanejUrbano/MobiliarioUrbano.aspx" class="AreaNaveg-botao">
                Mobiliário Urbano
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkLegislacao" runat="server" href="~/AreaRestrita/PlanejUrbano/MenuLegislacao.aspx" class="AreaNaveg-botao">
                Legislação
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkResolucoesCMPU" runat="server" href="~/AreaRestrita/PlanejUrbano/ResolucoesCMPU/ResolucoesCMPU.aspx" class="AreaNaveg-botao">
                Resoluções CMPU
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkProcessosVRE" runat="server" href="~/AreaRestrita/SDGE/ProcessosVRE.aspx" class="AreaNaveg-botao">
                Viabilidade de Processos VRE
            </a>
        </div>
    </div>
</div>
</form>
</asp:Content>