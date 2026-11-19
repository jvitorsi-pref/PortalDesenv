<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuCursos.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuCursos" %>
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
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg menu-cursos-area">
            <h1 class="Titulo" style="text-align:center">Cursos</h1>
            <p style="text-align:center; margin:0 0 24px">
                Consulte seus cursos e acesse os materiais disponíveis.
            </p>
            <div class="AreaNaveg-grid">
                <div class="AreaNaveg-card">
                    <a id="linkMinhaArea" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/MinhaArea.aspx" class="AreaNaveg-botao">
                        Minha &Aacute;rea
                    </a>
                </div>
                <div class="AreaNaveg-card">
                    <a id="linkMateriais" runat="server" href="~/AreaRestrita/AdmSiga/Cursos/MateriaisAluno.aspx" class="AreaNaveg-botao">
                        Materiais
                    </a>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
