<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master"
    AutoEventWireup="true" CodeBehind="AlunoCertificado.aspx.cs"
    Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.AlunoCertificado" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" runat="server">

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair ID="BotaoSair1" runat="server" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row">

                <h2 class="Titulo" style="text-align: center;">Controle de Certificado
                </h2>

                <!-- Dados do aluno -->
                <div class="col-100">
                    <b>Aluno:</b>
                    <asp:Label ID="lblAluno" runat="server" />
                    <br />

                    <b>Curso:</b>
                    <asp:Label ID="lblCurso" runat="server" />
                    <br />

                    <b>Situação Atual:</b>
                    <asp:Label ID="lblSituacaoAtual" runat="server" />
                </div>

                <!-- Tabela -->
                <div class="col-100">
                    <br />

                    <table class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Módulo</th>
                                <th>Descrição</th>
                                <th>Data</th>
                                <th>Horário</th>
                                <th>Presença</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptCertificado" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("NOM_MODULO") %></td>
                                        <td><%# Eval("DSC_MODULO") %></td>
                                        <td><%# Eval("DATA_CURSO") %></td>
                                        <td><%# Eval("HORARIO") %></td>
                                        <td style="text-align: center;">
                                            <%# Eval("PRESENCA") %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                <!-- Resumo -->
                <div class="col-100" style="margin-top: 20px;">
                    <b>Total de Encontros:</b>
                    <asp:Label ID="lblTotalEncontros" runat="server" />
                    <br />

                    <b>Presenças:</b>
                    <asp:Label ID="lblTotalPresencas" runat="server" />
                </div>

                <!-- Botão -->
                <div class="col-100" style="text-align: center; margin-top: 20px;">
                    <asp:Button ID="btnSalvar" runat="server"
                        CssClass="botao"
                        Text="Atualizar Situação"
                        OnClick="btnSalvar_Click" />

                    <asp:Button ID="btnEnviarCertificado" runat="server"
                        CssClass="botao"
                        Text="Enviar Certificado"
                        OnClick="btnEnviarCertificado_Click"
                        Visible="false" />

                    <asp:Button ID="btnBaixarPdf" runat="server"
                        CssClass="botao"
                        Text="Baixar PDF"
                        OnClick="btnBaixarPdf_Click"
                        Visible="false"
                        Style="margin-left: 10px;" />

                </div>

                <!-- IDs ocultos -->
                <div style="display: none;">
                    <asp:Label ID="lblIDAluno" runat="server" />
                    <asp:Label ID="lblIDCurso" runat="server" />
                    <asp:Label ID="lblIDInscricao" runat="server" />
                </div>

            </div>
        </div>

    </form>
</asp:Content>
