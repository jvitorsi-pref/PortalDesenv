<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Rel_Secretaria.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.Relatorios.Rel_Secretaria" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/Cursos/MenuRelatorios.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Alunos por Secretaria</h2>
                <div class="col-100">
                    <b>Secretaria:</b>
                    <asp:DropDownList ID="ddlSecretarias" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="500px" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlSecretarias_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row" id="divPesquisa" runat="server">
                <div class="col-100" style="text-align: right;">
                    <h2 class="Subtitulo" style="text-align: left; margin: 0;">
                        <br />
                        Inscritos ou Matriculados</h2>
                    <br />
                    <asp:Label ID="lblTotal1" runat="server" Font-Bold="true"></asp:Label>
                    <br />
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Nome</th>
                                <th>Telefone</th>
                                <th>Situação</th>
                                <th>Curso</th>
                                <th>Data Inscrição</th>
                                <th>Data Curso</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DSC_NOME") %></td>
                                        <td><%# Eval("DSC_TELEFONE") %></td>
                                        <td><%# Eval("DSC_SITUACAO") %></td>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("DTA_INSCRITO") %></td>
                                        <td><%# Eval("DTA_CURSO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align: right;">
                    <h2 class="Subtitulo" style="text-align: left; margin: 0;">
                        <br />
                        Realizados</h2>
                    <br />
                    <asp:Label ID="lblTotal2" runat="server" Font-Bold="true"></asp:Label>
                    <br />
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Nome</th>
                                <th>Telefone</th>
                                <th>Situação</th>
                                <th>Curso</th>
                                <th>Data Inscrição</th>
                                <th>Data Curso</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados2" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DSC_NOME") %></td>
                                        <td><%# Eval("DSC_TELEFONE") %></td>
                                        <td><%# Eval("DSC_SITUACAO") %></td>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("DTA_INSCRITO") %></td>
                                        <td><%# Eval("DTA_CURSO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align: right;">
                    <h2 class="Subtitulo" style="text-align: left; margin: 0;">
                        <br />
                        Ausentes ou Cancelados</h2>
                    <br />
                    <asp:Label ID="lblTotal3" runat="server" Font-Bold="true"></asp:Label>
                    <br />
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados3" class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Nome</th>
                                <th>Telefone</th>
                                <th>Situação</th>
                                <th>Curso</th>
                                <th>Data Inscrição</th>
                                <th>Data Curso</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados3" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("DSC_NOME") %></td>
                                        <td><%# Eval("DSC_TELEFONE") %></td>
                                        <td><%# Eval("DSC_SITUACAO") %></td>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("DTA_INSCRITO") %></td>
                                        <td><%# Eval("DTA_CURSO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
