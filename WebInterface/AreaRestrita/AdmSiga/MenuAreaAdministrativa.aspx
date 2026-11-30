<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAreaAdministrativa.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAreaAdministrativa" %>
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
				<a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx" class="AreaNaveg-botao">
					Controle de Acesso
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx" class="AreaNaveg-botao">
					Gerenciar Site SIGA
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminMetadados.aspx" class="AreaNaveg-botao">
				Gerenciar Metadados
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminCamadas.aspx" class="AreaNaveg-botao">
				Gestão das Camadas
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link5" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" class="AreaNaveg-botao">
				Gerenciar Cursos e Inscrições
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link6" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminCursos.aspx" class="AreaNaveg-botao">
				Gerenciar Videoaulas
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link7" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminProcedimentos.aspx" class="AreaNaveg-botao">
					Gerenciar Procedimentos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link8" runat="server" href="~/AreaRestrita/AdmSiga/MenuFuncionalidades.aspx" class="AreaNaveg-botao">
				Funcionalidade
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link9" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminGGI.aspx" class="AreaNaveg-botao">
				Gerenciar GGI
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link10" runat="server" href="~/AreaRestrita/AdmSiga/MenuEquipe.aspx" class="AreaNaveg-botao">
				Gerenciar Equipe
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link11" runat="server" href="~/AreaRestrita/AdmSiga/IndicadoresRestrito.aspx" class="AreaNaveg-botao">
				Indicadores
				</a>
			</div>

		</div>
	</div>
</form>
</asp:Content>