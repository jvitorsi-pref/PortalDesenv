<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuMetadados.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuMetadados" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <!--Começa Botões voltar/sair-->
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <!--Fim Botões voltar/sair-->
        
<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkListarMetadados" runat="server" href="~/AreaRestrita/Metadados/MetadadosListarRestritos.aspx" class="AreaNaveg-botao">
                Consultar Metadados
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEditarMetadados" runat="server" href="~/AreaRestrita/Metadados/MeusMetadadosListar.aspx" class="AreaNaveg-botao">
                Validar e Preencher Metadados
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPagValidacao" runat="server" href="~/AreaRestrita/Metadados/PaginaValidacao.aspx" class="AreaNaveg-botao">
                Páginas de Validação
            </a>
        </div>
    </div>
</div>

</form>
</asp:Content>