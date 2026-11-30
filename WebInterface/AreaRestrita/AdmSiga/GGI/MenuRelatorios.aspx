<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuRelatorios.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.GGI.MenuRelatorios" ResponseEncoding="UTF-8" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminGGI.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/GGI/Relatorios/NomeadosPorSecretaria.aspx" class="AreaNaveg-botao">
                    Nomeados por Secretaria/Autarquia
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/GGI/Relatorios/ListaPresencaGGI.aspx" class="AreaNaveg-botao">
                    Lista de Presen&#231;a
                </a>
            </div>
        </div>
    </div>
</form>
</asp:Content>
