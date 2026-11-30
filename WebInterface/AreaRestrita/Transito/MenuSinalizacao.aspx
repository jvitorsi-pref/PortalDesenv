<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuSinalizacao.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.MenuSinalizacao" %>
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
            <%--<div class="AreaNaveg-card">
                <a id="linkTravessiaElevada" runat="server" href="~/AreaRestrita/Transito/Sinalizacao/TravessiaElevada.aspx" class="AreaNaveg-botao">
                Travessia Eleveada
                </a>
            </div>--%>
            <div class="AreaNaveg-card">
                <a id="linkMenuHorizontal" runat="server" href="~/AreaRestrita/Transito/Sinalizacao/Horizontal/MenuHorizontal.aspx" class="AreaNaveg-botao">
                Sinalização Horizontal
                </a>
            </div>

        </div>
    </div>

</form>
</asp:Content>
