<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarAlunosCurso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListarAlunosCurso" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Lista de Presença por Curso</h2>
            <div class="col-100">
                <div class="row">
                    <div class="col-16" style="text-align:left;font-weight:bold;">Curso:</div>
                    <div class="col-83" style="text-align:left;">
                        <asp:dropdownlist id="ddlCurso" runat="server" cssclass="ComboBox" datatextfield="DSC" AutoPostBack="true"
                        datavaluefield="COD" width="400px" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged"></asp:dropdownlist>
	                </div>
                </div>
                <div class="row" id="divModDta" runat="server">
                    <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Curso</div>
                    <div class="col-100" style="text-align:left;">
                        <asp:Label ID="lblCurso" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-100" style="text-align:center;">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone DataGridOcultaID"></th> <!-- ID -->
                                    <th class="no-sort coluna-icone DataGridOcultaID"></th> <!-- ID_CURSO -->
                                    <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                    <th>Nome Módulo</th>
                                    <th>Data Aula</th>
                                    <th>Horário</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td class="DataGridOcultaID">
                                                <asp:Label ID="lblIdCurso" runat="server" Text='<%# Eval("ID_CURSO") %>'></asp:Label>
                                            </td>
                                            <td><asp:CheckBox ID="chkRowData" runat="server" /></td>
                                            <td><%# Eval("NOM_MODULO") %></td>
                                            <td>
                                                <asp:Label ID="lblDataAula" runat="server" Text='<%# Eval("DTA_MODULO") %>'></asp:Label>
                                            </td>
                                            <td><%# Eval("HORARIO") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:HiddenField ID="hfAcao1" runat="server" />
                        <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                        <asp:Button ID="btnTabelaDados1" runat="server" Style="display: none;" />
                        <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    </div>
                    <div class="col-100" style="text-align:center;">
                        <asp:button id="btnAcao" runat="server" cssclass="botao" text="Listar" Width="100px"
                        causesvalidation="False" OnClick="btnAcao_Click" />
	                </div>
                    <div class="col-100">
                        <div id="trImprimir" runat="server">
                            <div class="row" id="trLogo" runat="server">
                                <div class="col-100" style="text-align:center;">
                                    <img src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png" />
                                    <br /><br />
                                </div>
                            </div>
                            <div class="row">
                                <asp:Label ID="lblGrid" runat="server"></asp:Label>
                            </div>
                            <div class="row">
                                <div class="col-100" style="text-align:center;">
                                    <asp:button id="btnPDF" runat="server" cssclass="botao" text="Baixar PDF" Width="100px"
                                    causesvalidation="False" OnClick="btnPDF_Click" />
	                            </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
	    </div>
    </div>
</form>
</asp:Content>
