<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAdminMetadadosAux.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAdminMetadadosAux" %>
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
				<a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/TabelaAux.aspx" class="AreaNaveg-botao">
					Gerenciar Tabelas Auxiliares
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/TemaCamadaCategoriaListar.aspx" class="AreaNaveg-botao">
					Temas Camadas Categorias
				</a>
			</div>
			<%--<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/CategoriasTematicasListar.aspx" class="AreaNaveg-botao">
					Categorias Temáticas
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/CodificacaoCaracteresListar.aspx" class="AreaNaveg-botao">
				Codificação Caracteres
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/FrequenciaManutencaoListar.aspx" class="AreaNaveg-botao">
				Frequência Manutenção
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link5" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/FuncaoResponsavelListar.aspx" class="AreaNaveg-botao">
					Função Responsável
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link6" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/IdiomaMetadadoListar.aspx" class="AreaNaveg-botao">
					Idioma Metadado
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link7" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/RepresentacaoEspacialListar.aspx" class="AreaNaveg-botao">
				Representação Espacial
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link8" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/StatusMetadadoListar.aspx" class="AreaNaveg-botao">
				Status Metadado
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link9" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/TipoDataListar.aspx" class="AreaNaveg-botao">
					Tipo Data
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link10" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/TipoPalavraChaveListar.aspx" class="AreaNaveg-botao">
					Tipo Palavra Chave
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link11" runat="server" href="~/AreaRestrita/AdmSiga/Metadados/SituacaoMetadadoListar.aspx" class="AreaNaveg-botao">
				Situação Metadado
				</a>
			</div>--%>

		</div>
	</div>
</form>
</asp:Content>

