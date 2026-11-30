<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuSaude.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuSaude" %>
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
				<a id="link1" runat="server" href="~/AreaRestrita/Saude/EquipamentosSaude.aspx" class="AreaNaveg-botao">
					Equipamento
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link6" runat="server" href="~/AreaRestrita/Saude/SaudeEquipamentos.aspx" class="AreaNaveg-botao">
					Equipamento NOVO
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link2" runat="server" href="~/AreaRestrita/Saude/Leito.aspx" class="AreaNaveg-botao">
					Leito
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/Saude/HospEstadualPartic.aspx" class="AreaNaveg-botao">
				Hospital Particular  Estadual
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/Saude/TpoEquipamento.aspx" class="AreaNaveg-botao">
				Tipo de Equipamento
				</a>
			</div>
            <div class="AreaNaveg-card">
				<a id="link5" runat="server" href="~/AreaRestrita/Saude/BaseSAMU.aspx" class="AreaNaveg-botao">
				Base SAMU
				</a>
			</div>

		</div>
	</div>
</form>
</asp:Content>
