<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="TemaCamadaCategoriaVer.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.TemaCamadaCategoriaVer" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Metadados/TemaCamadaCategoriaListar.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Temas Camadas Categorias</h2>
            <h2 Class="Subtitulo" style="text-align:left;margin-left:0;"><br />Tema</h2>
            <div class="col-16" style="text-align:left;font-weight:bold;">Tema:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtNomTema" runat="server" CssClass="caixa_texto_menor" 
                    width="200px" Height="48px" Enabled="false"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Ativo:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtAtivo" runat="server" CssClass="caixa_texto_menor" 
                    width="200px" Height="48px" Enabled="false"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">ID:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtIDTema" runat="server" CssClass="caixa_texto_menor" 
                    width="200px" Height="48px" Enabled="false"></asp:TextBox>
            </div>

            <h2 Class="Subtitulo" style="text-align:left;margin-left:0;"><br />Camadas</h2>
            <asp:Label ID="lblCamadas" runat="server"></asp:Label>

            <h2 Class="Subtitulo" style="text-align:left;margin-left:0;"><br />Categorias</h2>
            <asp:Label ID="lblCategorias" runat="server"></asp:Label>
        </div>
    </div>
</form>
</asp:Content>
