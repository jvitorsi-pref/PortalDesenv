<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuRelatoriosEducacao.aspx.cs" Inherits="WebInterface.AreaRestrita.Educacao.Relatorios.MenuRelatoriosEducacao" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuEducacao.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <!--Começa Botões de navegação-->
    <div class="AreaNaveg-grid">
        <div class="AreaNaveg-card">
            <a id="linkRelatorioEdu" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatoriosEducacao.aspx" class="AreaNaveg-botao">
                Relatório Equipamentos
            </a>
        </div>
        <%--<div class="AreaNaveg-card">
            <a id="linkCESA" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioCesa.aspx" class="AreaNaveg-botao">
                Relatório CESA
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCPFP" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioCpfp.aspx" class="AreaNaveg-botao">
                Relatório CPFP
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkCreche" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioCreche.aspx" class="AreaNaveg-botao">
                Relatório Creche
            </a>
        </div>
                <div class="AreaNaveg-card">
            <a id="linkCrecheSubvencionada" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioCrecheSubvencionada.aspx" class="AreaNaveg-botao">
                Relatório Creche Subvencionada
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEmei" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioEmei.aspx" class="AreaNaveg-botao">
                Relatório EMEI
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEmeief" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioEmeief.aspx" class="AreaNaveg-botao">
                Relatório EMEIEF
            </a>
        </div>
                <div class="AreaNaveg-card">
            <a id="linkSuperior" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioSuperior.aspx" class="AreaNaveg-botao">
                Relatório Ensino Superior
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEscolaParque" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioEscolaParque.aspx" class="AreaNaveg-botao">
                Relatório Escola Parque
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkEstaduais" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioEstaduais.aspx" class="AreaNaveg-botao">
                Relatório Escolas Estaduais
            </a>
        </div>
                <div class="AreaNaveg-card">
            <a id="linkMunicipaisEJA" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioMunicipalEJA.aspx" class="AreaNaveg-botao">
                Relatório Escolas Municipais EJA
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkParticulares" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioParticulares.aspx" class="AreaNaveg-botao">
                Relatório Escolas Particulares
            </a>
        </div>
        <div class="AreaNaveg-card">
            <a id="linkProjeEspecial" runat="server" href="~/AreaRestrita/Educacao/Relatorios/RelatorioProjEspecial.aspx" class="AreaNaveg-botao">
                Relatório Projeto Especial
            </a>
        </div>--%>

    </div>
</div>
</form>
</asp:Content>
