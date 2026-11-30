<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuControleAcesso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuControleAcesso" %>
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
				<a id="A1" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/CadastroUsuario.aspx" class="AreaNaveg-botao">
					Cadastro de usuário
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A2" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/CadastroGrupo.aspx" class="AreaNaveg-botao">
					Cadastro de grupo
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A3" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/CadastroPagina.aspx" class="AreaNaveg-botao">
				Cadastro de página
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A4" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/VincularCanalGrupo.aspx" class="AreaNaveg-botao">
				Víncular canal e grupo
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A5" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/VincularUsuarioGrupo.aspx" class="AreaNaveg-botao">
					Vincular usuário e grupo
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A6" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/ListarUsuariosDeGrupo.aspx" class="AreaNaveg-botao">
				Listar usuários de grupo
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A7" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/AlterarSenhaUsuario.aspx" class="AreaNaveg-botao">
				Alterar Senha de Usuário
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A8" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/CadastroPaginaSetorial.aspx" class="AreaNaveg-botao">
				Cadastro de Url de Página Mapa Setorial
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="A9" runat="server" href="~/AreaRestrita/AdmSiga/ControleAcesso/PermissaoTabelaUsuario.aspx" class="AreaNaveg-botao">
				Permissão de 'SELECT' de Tabela/VIEW para Usuário
				</a>
			</div>

		</div>
	</div>
</form>
</asp:Content>

