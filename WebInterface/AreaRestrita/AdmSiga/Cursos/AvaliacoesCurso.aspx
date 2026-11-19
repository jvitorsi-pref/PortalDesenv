<%@ Page Title="Avaliações dos Cursos" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AvaliacoesCurso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.AvaliacoesCurso" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        .avaliacoes-curso .AreaNaveg { height:auto !important; min-height:0 !important; padding:18px; box-sizing:border-box; }
        .avaliacoes-curso .comentario { text-align:left; white-space:normal; overflow-wrap:anywhere; min-width:250px; }
        .avaliacoes-curso .aviso { display:block; border-left:4px solid #b43d2c; padding:12px; background:#fff5f3; }
        @media(max-width:700px) { .avaliacoes-curso .AreaNaveg { padding:12px; } }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" runat="server">
        <div class="row">
            <div class="col-50" style="text-align:left"><uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" /></div>
            <div class="col-50" style="text-align:right"><uc:BotaoSair ID="BotaoSair1" runat="server" /></div>
        </div>
        <div class="avaliacoes-curso cursos-siga-page">
            <h1 class="Titulo" style="text-align:center">Avaliações dos Cursos</h1>
            <div class="AreaNaveg">
                <p>Comentários enviados uma única vez por alunos que concluíram o curso. O CPF não aparece nesta tela.</p>
                <asp:Label ID="lblErro" runat="server" Visible="false" CssClass="aviso" role="alert" />
                <div class="scroll">
                    <table class="display DtaGrid DtaGridTable no-buttons" style="width:100%">
                        <thead><tr><th scope="col">Aluno</th><th scope="col">Curso</th><th scope="col">Turma</th><th scope="col">Nota</th><th scope="col">Avaliação</th><th scope="col">Enviada em</th></tr></thead>
                        <tbody>
                            <asp:Repeater ID="rptAvaliacoes" runat="server">
                                <ItemTemplate><tr>
                                    <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %></td>
                                    <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %></td>
                                    <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("ID_TURMA"))) %></td>
                                    <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NUM_NOTA"))) %> / 5</td>
                                    <td class="comentario"><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_AVALIACAO"))).Replace("\r\n", "<br />").Replace("\n", "<br />") %></td>
                                    <td><%# Eval("DTA_AVALIACAO", "{0:dd/MM/yyyy HH:mm}") %></td>
                                </tr></ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
