<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuConsultas.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuConsultas" %>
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
            <a id="A2" runat="server" href="~/AreaRestrita/Consultas/ClassFiscalEndereco.aspx" class="AreaNaveg-botao">
                Consultar Classificação Fiscal pelo Endereço
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="A1" runat="server" href="~/AreaRestrita/Consultas/ConsultaBairro.aspx" class="AreaNaveg-botao">
                Consultar Dados do Bairro
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="A4" runat="server" href="~/AreaRestrita/Consultas/ConsultaLogradouro.aspx" class="AreaNaveg-botao">
                Consultar Dados do Logradouro
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="A3" runat="server" href="~/AreaRestrita/Consultas/EntornoClassFiscal.aspx" class="AreaNaveg-botao">
                Consultar Entorno da Classificação Fiscal
            </a>
        </div>

    </div>
</div>


</form>
</asp:Content>
