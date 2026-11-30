<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarMaterialCurso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.GerenciarMaterialCurso" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row">
                <div class="col-100" style="text-align: center;">
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>

                    <div class="row" id="divListar" runat="server">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False"
                                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                        </div>

                        <div class="col-100" style="text-align: right;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>Curso</th>
                                        <th>Título</th>
                                        <th>Descrição</th>
                                        <th class="no-sort coluna-icone"></th>
                                        <th class="no-sort coluna-icone"></th>
                                        <th class="no-sort coluna-icone"></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>

                                                <td><%# Eval("NOM_CURSO") %></td>
                                                <td><%# Eval("DSC_TITULO") %></td>
                                                <td><%# Eval("DSC_DESCRICAO") %></td>

                                                <td><img src="../../../Includes/Icones/ico_Download.png" class="action-icon" data-action="download" title="Download" style="cursor: pointer;" /></td>
                                                <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                                <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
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
                    </div>

                    <div class="row" id="divEditar" runat="server" visible="false">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID" ></asp:TextBox>

                        <div class="col-25" style="text-align: left; font-weight: bold;">Curso:</div>
                        <div class="col-75">
                            <asp:TextBox ID="txtNomeCurso" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" Style="display: none"></asp:TextBox>
                        </div>

                        <div class="col-25" style="text-align: left; font-weight: bold;">Título:</div>
                        <div class="col-75">
                            <asp:TextBox ID="txtTitulo" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
                        </div>

                        <div class="col-25" style="text-align: left; font-weight: bold;">Descrição:</div>
                        <div class="col-75">
                            <asp:TextBox ID="txtDescricao" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
                        </div>

                        <div class="col-25" style="text-align: left; font-weight: bold;">Arquivo PDF:</div>
                        <div class="col-75">
                            <asp:FileUpload ID="fuMaterial" runat="server" /><asp:Button ID="btnIncluirAnexo" runat="server" Text="Incluir Anexo"
                                CssClass="botao" OnClick="btnIncluirAnexo_Click" />
                            <br />
                            <asp:Label ID="lblNomeArquivo" runat="server" CssClass="Texto10Verde" />
                        </div>
                        <br />
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnSalvar" runat="server" Text="Salvar"
                                CssClass="botao"
                                OnClick="btnSalvar_Click"
                                OnClientClick="if (this.disabled) return false; var btn = this; btn.value='Salvando...'; setTimeout(function () { btn.disabled = true; }, 0); return true;" />

                            <asp:Button ID="btnLimpar" runat="server" Text="Limpar"
                                CssClass="botao" OnClick="btnLimpar_Click" />

                            <asp:HiddenField ID="hfArquivo" runat="server" />
                        </div>

                    </div>

                </div>
            </div>
        </div>
    </form>

</asp:Content>

