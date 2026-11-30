<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuWebsiteGerenciar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuWebsiteGerenciar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAreaAdministrativa.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

	<div class="AreaNaveg">
		<!--Começa Botões de navegação-->
		<div class="AreaNaveg-grid">
			<div class="AreaNaveg-card">
				<a id="A3" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarContato.aspx" class="AreaNaveg-botao">
				Gerenciar Contato
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarBiblioteca.aspx" class="AreaNaveg-botao">
					Gerenciar Biblioteca
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarGlossario.aspx" class="AreaNaveg-botao">
					Gerenciar Glossário
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarNoticias.aspx" class="AreaNaveg-botao">
				Gerenciar Notícias
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarPerguntas.aspx" class="AreaNaveg-botao">
				Gerenciar Perguntas
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A2" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarProjetos.aspx" class="AreaNaveg-botao">
				Gerenciar Projetos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A1" runat="server" href="~/AreaRestrita/AdmSiga/Website/GerenciarTutorial.aspx" class="AreaNaveg-botao">
					Gerenciar Tutoriais
				</a>
			</div>

		</div>
	</div>
</form>
</asp:Content>
