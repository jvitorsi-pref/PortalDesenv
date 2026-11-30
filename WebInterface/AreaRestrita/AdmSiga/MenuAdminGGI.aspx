<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAdminGGI.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAdminGGI" %>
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
				<a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/GGI/NomeadosGGI.aspx" class="AreaNaveg-botao">
					Gerenciar Nomeação do GGI
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/GGI/MenuRelatorios.aspx" class="AreaNaveg-botao">
					Relatórios
				</a>
			</div>
<%--			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminMetadados.aspx" class="AreaNaveg-botao">
				Gerenciar Metadados
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/AdmSiga/MenuAdminCamadas.aspx" class="AreaNaveg-botao">
				Gestão das Camadas
				</a>
			</div>--%>

		</div>
	</div>
</form>
</asp:Content>