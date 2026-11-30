<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="WebInterface.AreaRestrita.Principal" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="../Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="../Includes/SweetAlert/sweetalert2.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <!--Começa Botões voltar/sair-->
    <div class="row">
        <div class="col-100" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <!--Fim Botões voltar/sair-->
        
<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkMinhaArea" runat="server" href="~/AreaRestrita/MenuAreaDadosPessoais.aspx" class="AreaNaveg-botao">
                <i class="fas fa-user-circle"></i> Minha Área
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkMapaRestrito" runat="server" href="~/AreaRestrita/MapaSiga/Mapa.aspx" class="AreaNaveg-botao">
                <i class="fas fa-map"></i> Meu Mapa Restrito
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkMapaComparativo" runat="server" href="~/AreaRestrita/MapaSiga/MapaComparativo.aspx" class="AreaNaveg-botao">
                <i class="fas fa-layer-group"></i> Meu Mapa Comparativo
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkMapaSetorial" runat="server" href="~/AreaRestrita/MapaSiga/MapaSetorial.aspx" class="AreaNaveg-botao">
                <i class="fas fa-chart-area"></i> Meu Mapa Setorial
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSIGAStudio" runat="server" href="~/AreaRestrita/MapaSiga/SIGAStudio.aspx" class="AreaNaveg-botao">
                <i class="fas fa-cog"></i> SIGA Studio
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkMetadados" runat="server" href="~/AreaRestrita/MenuMetadados.aspx" class="AreaNaveg-botao">
                <i class="fas fa-database"></i> Metadados
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkConsultas" runat="server" href="~/AreaRestrita/MenuConsultas.aspx" class="AreaNaveg-botao">
                <i class="fas fa-search"></i> Consultas Gerais
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkProcedimentos" runat="server" href="~/AreaRestrita/Procedimentos/ConsultarProcedimentosPublico.aspx" class="AreaNaveg-botao">
                <i class="fas fa-file-alt"></i> Documentação Procedimentos
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCursos" runat="server" href="~/AreaRestrita/MenuCursos.aspx" class="AreaNaveg-botao">
                <i class="fas fa-chalkboard-teacher"></i> Cursos 
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkVideoaulas" runat="server" href="~/AreaRestrita/MenuVideoAulas.aspx" class="AreaNaveg-botao">
                <i class="fas fa-video"></i> Videoaulas
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkAssistSocial" runat="server" href="~/AreaRestrita/MenuAssistenciaSocial.aspx" class="AreaNaveg-botao">
                <i class="fas fa-hands-helping"></i> Assistência Social
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCadastroFiscal" runat="server" href="~/AreaRestrita/MenuCadastroFiscal.aspx" class="AreaNaveg-botao">
                <i class="fas fa-university"></i> Cadastro Fiscal
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkConselhos" runat="server" href="~/AreaRestrita/MenuConselhos.aspx" class="AreaNaveg-botao">
                <i class="fas fa-users"></i> Conselhos
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCultura" runat="server" href="~/AreaRestrita/MenuCultura.aspx" class="AreaNaveg-botao">
                <i class="fas fa-theater-masks"></i> Cultura
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkDefesaCivil" runat="server" href="~/AreaRestrita/MenuDefesaCivil.aspx" class="AreaNaveg-botao">
                <i class="fas fa-hard-hat"></i> Defesa Civil
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSDGE" runat="server" href="~/AreaRestrita/MenuDesenvGerEmprego.aspx" class="AreaNaveg-botao">
                <i class="fas fa-store"></i> Desenvolvimento Econômico
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEducacao" runat="server" href="~/AreaRestrita/MenuEducacao.aspx" class="AreaNaveg-botao">
                <i class="fas fa-graduation-cap"></i> Educação
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEsporte" runat="server" href="~/AreaRestrita/MenuEsporte.aspx" class="AreaNaveg-botao">
                <i class="fas fa-running"></i> Esporte
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkFundoSocial" runat="server" href="~/AreaRestrita/MenuFundoSocial.aspx" class="AreaNaveg-botao">
                <i class="fas fa-hand-holding-heart"></i> Fundo Social
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkFuneraria" runat="server" href="~/AreaRestrita/MenuFuneraria.aspx" class="AreaNaveg-botao">
                <i class="fas fa-church"></i> Funerária
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkHabitacao" runat="server" href="~/AreaRestrita/MenuHabitacao.aspx" class="AreaNaveg-botao">
                <i class="fas fa-home"></i> Habitação
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkDefis" runat="server" href="~/AreaRestrita/MenuDefis.aspx" class="AreaNaveg-botao">
                <i class="fas fa-wheelchair"></i> Pessoa com Deficiência
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkPlanejamento" runat="server" href="~/AreaRestrita/MenuPlanejamentoUrbano.aspx" class="AreaNaveg-botao">
                <i class="fas fa-city"></i> Planejamento Urbano
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSatrans" runat="server" href="~/AreaRestrita/MenuSatrans.aspx" class="AreaNaveg-botao">
                <i class="fas fa-traffic-light"></i> Satrans
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSaude" runat="server" href="~/AreaRestrita/MenuSaude.aspx" class="AreaNaveg-botao">
                <i class="fas fa-notes-medical"></i> Saúde
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSeguranca" runat="server" href="~/AreaRestrita/MenuSeguranca.aspx" class="AreaNaveg-botao">
                <i class="fas fa-user-shield"></i> Segurança Pública
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSemasa" runat="server" href="~/AreaRestrita/MenuSemasa.aspx" class="AreaNaveg-botao">
                <i class="fas fa-tint"></i> SEMASA
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkServicoCidadao" runat="server" href="~/AreaRestrita/MenuServicoCidadao.aspx" class="AreaNaveg-botao">
                <i class="fas fa-person-circle-check"></i> Serviço ao Cidadão
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkTecnologia" runat="server" href="~/AreaRestrita/MenuTecnologia.aspx" class="AreaNaveg-botao">
                <i class="fas fa-microchip"></i> Tecnologia
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkTransito" runat="server" href="~/AreaRestrita/MenuTransito.aspx" class="AreaNaveg-botao">
                <i class="fas fa-car-crash"></i> Trânsito
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkAreaAdmin" runat="server" href="~/AreaRestrita/AdmSiga/MenuAreaAdministrativa.aspx" class="AreaNaveg-botao">
                <i class="fas fa-cog"></i> Área Administrativa SIGA
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSigaApp" runat="server" href="~/AreaRestrita/MenuSigaApp.aspx" class="AreaNaveg-botao">
                <i class="fas fa-mobile-alt"></i> SIGA App
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkSiga3D" runat="server" href="~/AreaRestrita/MapaSiga/MapaSiga3D.aspx" class="AreaNaveg-botao">
                <i class="fas fa-globe-americas"></i> SIGA 3D
            </a>
        </div>
    </div>
    <!--Fim Botões de navegação-->
</div>
</form>
</asp:Content>