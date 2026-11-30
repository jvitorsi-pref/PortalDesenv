<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuCursos.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuCursos" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="AreaNaveg-grid">
                <div class="AreaNaveg-card">
                    <a id="link1" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/InscricaoCurso.aspx" class="AreaNaveg-botao">Inscrição para Cursos
                    </a>
                </div>
                <div class="AreaNaveg-card">
                    <a id="link2" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/MaterialCurso.aspx" class="AreaNaveg-botao">Material do Curso
                    </a>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
