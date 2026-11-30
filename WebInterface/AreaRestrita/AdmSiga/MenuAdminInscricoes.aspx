<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAdminInscricoes.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAdminInscricoes" %>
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
                <a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/ListarCursos.aspx" class="AreaNaveg-botao">
                Gerenciar Curso, Módulo e Data
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/ListarInscritos.aspx?pSituacao=" class="AreaNaveg-botao">
                Gerenciar Alunos Inscritos
                </a>
            </div>
			<div class="AreaNaveg-card">
				<a id="link3" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/InscricaoManual.aspx" class="AreaNaveg-botao">
				Inscrever Aluno Manualmente
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link4" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/ListarAlunosCurso.aspx?pSituacao=" class="AreaNaveg-botao">
				Imprimir Lista de Presença
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link5" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/ConfirmacaoPresenca.aspx" class="AreaNaveg-botao">
				Confirmação de Presença
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link6" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/ListarAvaliacoesCursos.aspx" class="AreaNaveg-botao">
				Avaliações de cursos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link8" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/GerenciarMaterialCurso.aspx" class="AreaNaveg-botao">
				Gerenciar Material de Cursos
				</a>
			</div>
			<div class="AreaNaveg-card">
				<a id="link7" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/MenuRelatorios.aspx" class="AreaNaveg-botao">
				Relatórios
				</a>
			</div>
        </div>
    </div>
</form>
</asp:Content>