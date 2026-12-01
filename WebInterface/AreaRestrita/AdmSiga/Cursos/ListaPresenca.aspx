<%@ Page Title="Lista de Presença" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListaPresenca.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListaPresenca" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" runat="server">
        <div class="lp">
            <div class="nao-imprimir">
                <button type="button" class="botao" onclick="window.print()">
                    Imprimir lista
                </button>
            </div>
            <h1>Lista de presen&ccedil;a para assinatura</h1>
            <p>
                <strong>Curso:</strong>
                <asp:Label ID="lblCurso" runat="server" />
                &nbsp;
                <strong>Turma:</strong>
                <asp:Label ID="lblTurma" runat="server" />
                &nbsp;
                <strong>Aula:</strong>
                <asp:Label ID="lblAula" runat="server" />
            </p>
            <table>
                <thead>
                    <tr>
                        <th>Nome completo</th>
                        <th>Assinatura</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptAlunos" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %>
                                </td>
                                <td class="assinatura">&nbsp;</td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <p>
                Respons&aacute;vel: _____________________________________________
            </p>
        </div>
    </form>
</asp:Content>
