<%@ Page Title="Materiais dos cursos" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MateriaisAluno.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.MateriaisAluno" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        .material-aluno .AreaNaveg { height: auto !important; min-height: 0 !important; box-sizing: border-box; padding: 18px; }
        .material-aluno .mensagem { display: block; margin: 12px 0; padding: 10px; border-left: 4px solid #48a638; background: #f4f4f4; }
        .material-aluno .erro { border-color: #b43d2c; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align:left"><uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuCursos.aspx" Modo="redirect" /></div>
            <div class="col-50" style="text-align:right"><uc:BotaoSair ID="BotaoSair1" runat="server" /></div>
        </div>
        <div class="material-aluno cursos-siga-page">
            <h1 class="Titulo" style="text-align:center">Materiais dos meus cursos</h1>
            <div class="AreaNaveg">
                <p>Materiais ativos disponibilizados para consulta no menu de cursos.</p>
                <asp:Label ID="lblAviso" runat="server" CssClass="mensagem" Visible="false" role="status" />
                <asp:Panel ID="pnlMateriais" runat="server">
                    <h2 class="Subtitulo">Arquivos disponíveis</h2>
                    <asp:Panel ID="pnlSemMateriais" runat="server" Visible="false" CssClass="mensagem">
                        Nenhum material ativo dispon&iacute;vel no momento.
                    </asp:Panel>
                    <div class="scroll">
                        <table class="display DtaGrid DtaGridTable no-buttons" style="width:100%">
                            <thead><tr><th scope="col">Curso</th><th scope="col">Título</th><th scope="col">Descrição</th><th scope="col">Arquivo</th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptMateriais" runat="server" OnItemCommand="rptMateriais_ItemCommand">
                                    <ItemTemplate><tr>
                                        <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %></td>
                                        <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_TITULO"))) %></td>
                                        <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_DESCRICAO"))) %></td>
                                        <td><asp:Button ID="btnDownload" runat="server" Text="Baixar material" CssClass="botao"
                                            CommandName="download" CommandArgument='<%# Eval("ID") %>' CausesValidation="false" /></td>
                                    </tr></ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </form>
</asp:Content>
