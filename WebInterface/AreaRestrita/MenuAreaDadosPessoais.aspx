<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAreaDadosPessoais.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuAreaDadosPessoais" %>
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
            <a id="link1" runat="server" href="~/AreaRestrita/MinhaArea/DadosPessoais.aspx" class="AreaNaveg-botao">
                Meus Dados
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="link2" runat="server" href="~/AreaRestrita/MinhaArea/AlterarSenha.aspx" class="AreaNaveg-botao">
                Alterar Senha
            </a>
        </div>

    </div>

</div>
</form>
</asp:Content>