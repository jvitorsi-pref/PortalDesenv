<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarInscritos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListarInscritos" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Gerenciar Alunos Inscritos</h2>

                <div class="col-100">
                    <b>Curso:</b>
                    <asp:DropDownList ID="ddlCurso" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged">
                    </asp:DropDownList>

                    <b>Situação:</b>
                    <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                        DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlSituacao_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-100" style="text-align: center;" id="divImg" runat="server">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID -->
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID_CURSO -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Nome</th>
                                <th>Telefone</th>
                                <th>Situação</th>
                                <th>Curso</th>
                                <th>Data Inscrição</th>
                                <th>Data Curso</th>
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID_INSCRITO -->
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                        <td class="DataGridOcultaID"><%# Eval("ID_CURSO") %></td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_PessoaSelect.png" class="action-icon" data-action="usuario" title="Usuário" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_certificate.png" class="action-icon" data-action="certificado" title="Certificado" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_calendar.png" class="action-icon" data-action="calendario" title="Calendário" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Mail.png" class="action-icon" data-action="email" title="E-mail" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_switch.png" class="action-icon" data-action="ver" title="Situação" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("DSC_NOME") %></td>
                                        <td><%# Eval("DSC_TELEFONE") %></td>
                                        <td><%# Eval("DSC_SITUACAO") %></td>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("DTA_INSCRITO") %></td>
                                        <td><%# Eval("DTA_CURSO") %></td>
                                        <td class="DataGridOcultaID"><%# Eval("ID_INSCRITO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align: right;">
                    <asp:Label ID="lblTotal" runat="server" Font-Bold="true"></asp:Label>
                </div>

                <!-- Sobreposição -->
                <div id="overlay" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.5); z-index: 999;">
                </div>
                <!-- Popup -->
                <div id="myPopup" style="display: none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); width: 900px; height: 600px; background-color: white; border: 1px solid black; padding: 10px; z-index: 1000;"
                    class="divPopUp">
                    <div class="row">
                        <div class="col-100">
                            <div class="row">
                                <div class="col-100 Subtitulo" style="text-align: center; margin: 0; padding: 0;">
                                    Aluno receberá o email da SITUAÇÃO da inscrição.
                                <br />
                                    Valide e clique em enviar.
                                <br />
                                    <br />
                                    Situação:
                                    <asp:Label ID="lblSituacao" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-100">
                                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                    <asp:Label ID="lblDscEmail" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblNomCurso" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblNomNome" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnEnviarEmail" runat="server" CssClass="botao" OnClientClick="mostrarLoading()" Text="Enviar Email" Width="120px"
                                        CausesValidation="False" OnClick="btnEnviarEmail_Click" />
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="row">
                                <div class="col-100" style="text-align: center;">
                                    <button class="botao" type="button" onclick="closePopup()">Fechar</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Sobreposição -->
                <div id="overlay2" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0,0,0,0.5); z-index: 999;">
                </div>
                <!-- Popup -->
                <div id="myPopup2" style="display: none; position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%); width: 900px; height: 600px; background-color: white; border: 1px solid black; padding: 10px; z-index: 1000;"
                    class="divPopUp">
                    <div class="row">
                        <div class="col-100">
                            <div class="row">
                                <div class="col-100 Subtitulo" style="text-align: center; margin: 0; padding: 0;">
                                    Alterar a situação do aluno
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-100">
                                    <b>Situação Atual:</b>
                                    <asp:Label ID="lblSituacaoAtual" runat="server"></asp:Label>
                                    <br />
                                    <b>Situação Nova:</b>
                                    <asp:DropDownList ID="ddlNovaSituacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                                        DataValueField="COD" Width="200px" AutoPostBack="false">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblID_Aluno" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblID_Curso" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblID_Inscrito" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnAlterarSituacao" runat="server" CssClass="botao" OnClientClick="mostrarLoading()" Text="Alterar Situação" Width="160px"
                                        CausesValidation="False" OnClick="btnAlterarSituacao_Click" />
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="row">
                                <div class="col-100" style="text-align: center;">
                                    <button class="botao" type="button" onclick="closePopup2()">Fechar</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <script type="text/javascript">
                function showPopup() {
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('myPopup').style.display = 'block';
                }

                function closePopup() {
                    document.getElementById('overlay').style.display = 'none';
                    document.getElementById('myPopup').style.display = 'none';
                }
                function showPopup2() {
                    document.getElementById('overlay2').style.display = 'block';
                    document.getElementById('myPopup2').style.display = 'block';
                }

                function closePopup2() {
                    document.getElementById('overlay2').style.display = 'none';
                    document.getElementById('myPopup2').style.display = 'none';
                }
            </script>
        </div>
    </form>
</asp:Content>
