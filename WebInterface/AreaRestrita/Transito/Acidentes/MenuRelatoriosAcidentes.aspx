<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuRelatoriosAcidentes.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.MenuRelatoriosAcidentes" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Transito/MenuAcidentes.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkBoletinsNaoMapeados" runat="server" href="~/AreaRestrita/Transito/Acidentes/Relatorios/BoletinsNaoMapeados.aspx" class="AreaNaveg-botao">
                Boletins não mapeados
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkDivergenciaLogradourosNaoMapeados" runat="server" href="~/AreaRestrita/Transito/Acidentes/Relatorios/DivergenciaLogradourosNaoMapeados.aspx" class="AreaNaveg-botao">
                Divergência Logradouros não mapeados
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkBoletinsNovosNaoMapeados" runat="server" href="~/AreaRestrita/Transito/Acidentes/Relatorios/BoletinsNovosNaoMapeados.aspx" class="AreaNaveg-botao">
                Boletins novos não mapeados
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkInfosiga" runat="server" href="~/AreaRestrita/Transito/Acidentes/Relatorios/Infosiga.aspx" class="AreaNaveg-botao">
                Infosiga
                </a>
            </div>

        </div>
    </div>

</form>
</asp:Content>
