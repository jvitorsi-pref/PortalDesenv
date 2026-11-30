<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuTecnologia.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuTecnologia" %>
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
                <a id="linkMonitoramento" runat="server" href="~/AreaRestrita/Tecnologia/Monitoramento.aspx" class="AreaNaveg-botao">
                    Gerenciar Câmeras
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkEndDigital" runat="server" href="~/AreaRestrita/PlanejUrbano/MenuEndDigital.aspx" class="AreaNaveg-botao">
                    Endereço Digital
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkFluviometro" runat="server" href="~/AreaRestrita/Tecnologia/Fluviometro.aspx" class="AreaNaveg-botao">
                    Gerenciar Fluviômetro
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkGateway" runat="server" href="~/AreaRestrita/Tecnologia/Gateway.aspx" class="AreaNaveg-botao">
                    Gerenciar Gateway
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkWifiLivre" runat="server" href="~/AreaRestrita/Tecnologia/WifiLivre.aspx" class="AreaNaveg-botao">
                    Gerenciar Wifi Livre
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkWifiIndoor" runat="server" href="~/AreaRestrita/Tecnologia/WifiIndoor.aspx" class="AreaNaveg-botao">
                    Gerenciar Wifi Indoor
                </a>
            </div>

        </div>
    </div>
</form>
</asp:Content>