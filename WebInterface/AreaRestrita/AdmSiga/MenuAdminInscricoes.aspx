<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuAdminInscricoes.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.MenuAdminInscricoes" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .menu-cursos-area { height: auto !important; min-height: 0 !important; box-sizing: border-box; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align:left;">
                <uc:BotaoVoltar
                    ID="BotaoVoltar1"
                    runat="server"
                    Destino="~/AreaRestrita/AdmSiga/MenuAreaAdministrativa.aspx"
                    Modo="redirect" />
            </div>
            <div class="col-50" style="text-align:right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg menu-cursos-area">
            <h1 class="Titulo" style="text-align:center">Administra&ccedil;&atilde;o de Cursos</h1>
            <p style="text-align:center; margin:0 0 24px">
                Escolha a &aacute;rea que deseja gerenciar.
            </p>
            <div class="AreaNaveg-grid">
                <div class="AreaNaveg-card">
                    <a
                        id="linkCursos"
                        runat="server"
                        href="~/AreaRestrita/AdmSiga/Cursos/GerenciarCursos.aspx"
                        class="AreaNaveg-botao">
                        Gerenciar Cursos
                    </a>
                </div>
                <div class="AreaNaveg-card">
                    <a
                        id="linkMateriais"
                        runat="server"
                        href="~/AreaRestrita/AdmSiga/Cursos/GerenciarMateriais.aspx"
                        class="AreaNaveg-botao">
                        Gerenciar Materiais
                    </a>
                </div>
                <div class="AreaNaveg-card">
                    <a
                        id="linkAlunos"
                        runat="server"
                        href="~/AreaRestrita/AdmSiga/Cursos/GerenciarAlunos.aspx"
                        class="AreaNaveg-botao">
                        Gerenciar Alunos
                    </a>
                </div>
                <div class="AreaNaveg-card">
                    <a id="linkPresencas" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/GerenciarPresencas.aspx" class="AreaNaveg-botao">Gerenciar Presença e Lembretes</a>
                </div>
                <div class="AreaNaveg-card">
                    <a id="linkAvaliacoes" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/AvaliacoesCurso.aspx" class="AreaNaveg-botao">Avaliações dos Cursos</a>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
