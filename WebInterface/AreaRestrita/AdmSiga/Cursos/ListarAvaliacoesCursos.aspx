<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListarAvaliacoesCursos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.ListarAvaliacoesCursos" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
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
                    Listar Avaliações de Cursos</h2>
                <div class="col-100" style="text-align: center; font-weight: bold;">
                    Ano:
                &nbsp;<asp:DropDownList ID="ddlAno" runat="server" CssClass="ComboBox" DataTextField="DSC" AutoPostBack="true"
                    DataValueField="COD" Width="400px" OnSelectedIndexChanged="ddlAno_SelectedIndexChanged">
                </asp:DropDownList>
                </div>
                <div class="col-100" style="text-align: center;" id="DivLimpar" runat="server">
                    <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                        CausesValidation="False" OnClick="btnLimpar_Click" />
                </div>
                <div class="col-100" style="text-align: center;" id="DivLista" runat="server">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>CURSO</th>
                                <th>MÊS/ANO</th>
                                <th>NOME</th>
                                <th>INSTRUTOR</th>
                                <th>CONHECIMENTO
                                    <br />
                                    Inicial (1 A 5)</th>
                                <th>CONHECIMENTO
                                    <br />
                                    Final (1 A 5)</th>
                                <th>OBJETIVOS
                                    <br />
                                    CLAROS?</th>
                                <th>Conteúdo
                                    <br />
                                    ORGANIZADO?</th>
                                <th>Carga
                                    <br />
                                    APROPRIADA?</th>
                                <th>Expectativa
                                    <br />
                                    ATENDIDA?</th>
                                <th class="no-sort coluna-icone"></th> <%--Listar--%>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td><%# Eval("NOM_CURSO") %></td>
                                        <td><%# Eval("MES_ANO") %></td>
                                        <td><%# Eval("NOM_NOME") %></td>
                                        <td><%# Eval("NOM_INSTRUTOR") %></td>
                                        <td><%# Eval("IND_CONHEC_INI") %></td>
                                        <td><%# Eval("IND_CONHEC_FIM") %></td>
                                        <td><%# Eval("IND_OBJ_CLAROS") %></td>
                                        <td><%# Eval("IND_CONTEUDO_ORG") %></td>
                                        <td><%# Eval("IND_CARGA_CURSO") %></td>
                                        <td><%# Eval("IND_EXPEC_ATEND") %></td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Listar.png" class="action-icon" data-action="ver" title="Ver" style="cursor: pointer;" />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" OnClick="btnTabelaDados1_Click" runat="server" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    <br />
                    <asp:ImageButton ID="btnDownload" runat="server"
                        ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" OnClick="btnDownload_Click" />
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
                                Detalhes
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Nome:</div>
                            <div class="col-66">
                                <asp:Label ID="lblNome" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Email:</div>
                            <div class="col-66">
                                <asp:Label ID="lblEmail" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Hierarquia:</div>
                            <div class="col-66">
                                <asp:Label ID="lblHieraquia" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Comentário sobre conteúdo:</div>
                            <div class="col-66">
                                <asp:Label ID="lblComentario" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Aspectos mais úteis:</div>
                            <div class="col-66">
                                <asp:Label ID="lblAspectos" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Como melhorar:</div>
                            <div class="col-66">
                                <asp:Label ID="lblMelhorar" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-33" style="font-weight: bold;">Sugestão:</div>
                            <div class="col-66">
                                <asp:Label ID="lblSugestao" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100" style="text-align: center;">
                                <button class="botao" type="button" onclick="closePopup()">Fechar</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>

        <script>
            function showPopup() {
                document.getElementById('overlay').style.display = 'block';
                document.getElementById('myPopup').style.display = 'block';
            }
            function closePopup() {
                document.getElementById('overlay').style.display = 'none';
                document.getElementById('myPopup').style.display = 'none';
            }
        </script>
    </form>
</asp:Content>
