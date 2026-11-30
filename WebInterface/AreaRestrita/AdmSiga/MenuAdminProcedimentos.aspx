<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAdminProcedimentos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAdminProcedimentos" %>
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
				<a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/Procedimentos/ConsultarProcedimentos.aspx" class="AreaNaveg-botao">
					Consultar Procedimentos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Procedimentos/IncluirProcedimentos.aspx" class="AreaNaveg-botao">
					Incluir Procedimentos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/Procedimentos/EditarProcedimentos.aspx" class="AreaNaveg-botao">
				Editar Procedimentos
				</a>
			</div>

		</div>
	</div>
</form>
</asp:Content>

