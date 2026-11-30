<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuSeguranca.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuSeguranca" %>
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
                <a id="linkBombeiro" runat="server" href="~/AreaRestrita/Seguranca/MenuBombeiro.aspx" class="AreaNaveg-botao">
                    Bombeiro
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkCamerasMonit" runat="server" href="~/AreaRestrita/Seguranca/CameraMonit.aspx" class="AreaNaveg-botao">
                    Câmeras de Monitoramento
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkDepartamentos" runat="server" href="~/AreaRestrita/Seguranca/Departamentos.aspx" class="AreaNaveg-botao">
                    Departamentos
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkGcm" runat="server" href="~/AreaRestrita/Seguranca/MenuGCM.aspx" class="AreaNaveg-botao">
                    GCM
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkPolCientifica" runat="server" href="~/AreaRestrita/Seguranca/MenuPolCientifica.aspx" class="AreaNaveg-botao">
                    Polícia Científica
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkPolCivil" runat="server" href="~/AreaRestrita/Seguranca/MenuPoliciaCivil.aspx" class="AreaNaveg-botao">
                    Polícia Civil
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkPolFederal" runat="server" href="~/AreaRestrita/Seguranca/MenuPoliciaFederal.aspx" class="AreaNaveg-botao">
                    Polícia Federal
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkPolMilitar" runat="server" href="~/AreaRestrita/Seguranca/MenuPoliciaMilitar.aspx" class="AreaNaveg-botao">
                    Polícia Militar
                </a>
            </div>
            
        </div>
    
    </div>
</form>
</asp:Content>