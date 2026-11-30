<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ConfirmacaoPresenca.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ConfirmacaoPresenca" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <h2 class="Titulo" style="text-align: center;">
                <br />
                Confirmação de Presença por Curso</h2>

            <div class="row">
                <div class="col-16" style="text-align: left; font-weight: bold;">Curso:</div>
                <div class="col-83" style="text-align: left;">
                    <asp:DropDownList ID="ddlCurso" runat="server" CssClass="ComboBox" DataTextField="DSC" AutoPostBack="true"
                        DataValueField="COD" Width="400px" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row" id="divModDta" runat="server">
                <div class="col-100 Subtitulo" style="text-align: left; margin-left: 0;">Curso</div>
                <div class="col-100" style="text-align: left;">
                    <asp:Label ID="lblCurso" runat="server" Text=""></asp:Label>
                </div>
                <div class="col-100" style="text-align: center;">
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
                                        <td>
                                            <asp:CheckBox ID="chkRowData" runat="server" /></td>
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
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Listar" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" />
                </div>
                <div class="col-100" style="text-align: right;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID_USUARIO -->
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID_DATAS -->
                                <th>Nome</th>
                                <th>Data Aula</th>
                                <th>E-mail</th>
                                <th>Área</th>
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- CONFIRMADO -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- CHECK -->
                                <th class="no-sort coluna-icone DataGridOcultaID"></th>
                                <!-- ID_INSCRITO -->
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados2" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID_USUARIO") %>'>
                                        <td class="DataGridOcultaID">
                                            <asp:Label ID="lblIdUsuario" runat="server" Text='<%# Eval("ID_USUARIO") %>'></asp:Label>
                                        </td>
                                        <td class="DataGridOcultaID">
                                            <asp:Label ID="lblIdDatas" runat="server" Text='<%# Eval("ID_DATAS") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDscNome" runat="server" Text='<%# Eval("DSC_NOME") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <%# Eval("DATA_AULA") %>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDscEmail" runat="server" Text='<%# Eval("DSC_EMAIL") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <%# Eval("AREA") %>
                                        </td>
                                        <td class="DataGridOcultaID">
                                            <asp:Label ID="lblConfirmado" runat="server" Text='<%# Eval("CONFIRMADO") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkRowDataConfirma" runat="server" />
                                        </td>
                                        <td class="DataGridOcultaID">
                                            <asp:Label ID="lblIdInscrito" runat="server" Text='<%# Eval("ID_INSCRITO") %>'></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao2" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                    <asp:Button ID="btnTabelaDados2" runat="server" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Confirmar presença" Width="200px"
                        CausesValidation="False" OnClick="btnConfirmar_Click" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                        CausesValidation="False" OnClick="btnLimpar_Click" />
                    <asp:Button ID="btnEmail" runat="server" CssClass="botao" Text="Ver Email" Width="120px"
                        CausesValidation="False" OnClick="btnEmail_Click" />
                </div>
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
                                Todos os alunos marcados receberão o seguinte texto no email. Valide e clique em enviar.
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100">
                                <asp:Label ID="lblEmail" runat="server"></asp:Label>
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

            <script type="text/javascript">
                function showPopup() {
                    document.getElementById('overlay').style.display = 'block';
                    document.getElementById('myPopup').style.display = 'block';
                }

                function closePopup() {
                    document.getElementById('overlay').style.display = 'none';
                    document.getElementById('myPopup').style.display = 'none';
                }
            </script>
        </div>
    </form>
</asp:Content>
