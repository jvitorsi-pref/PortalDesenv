<%@ Page Title="Gerenciar Materiais" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarMateriais.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.GerenciarMateriais" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        /* Controles visuais são do Portal; somente disposição local. */
        
        .gm .abas { display: flex; flex-wrap: wrap; gap: 4px; margin: 14px 0 0; }
        .gm .AreaNaveg { height: auto !important; min-height: 0 !important; box-sizing: border-box; padding: 18px; margin-bottom: 18px; }
        .gm .secao-edicao { background: #f4f4f4; }
        .gm .campo { display: grid; grid-template-columns: 20% minmax(0,1fr); gap: 12px; align-items: start; text-align: left; margin: 12px 0; }
        .gm .campo label { font-weight: bold; padding-top: 16px; }
        .gm .campo .caixa_texto_menor, .gm .campo .ComboBox, .gm .campo input[type=file] { max-width: 480px; width: 100%; box-sizing: border-box; }
        .gm .campo textarea.caixa_texto_menor { max-width: 680px; width: 100%; }
        .gm .acoes-icone { width: 70px; white-space: nowrap; }
        .gm .icone-grid { width: 20px; height: 20px; margin-right: 5px; vertical-align: middle; cursor: pointer; }
        .gm .aviso { display: block; margin: 10px 0; padding: 10px; border-left: 4px solid #48a638; background: #f4f4f4; }
        .gm .erro { border-color: #b43d2c; }
        @media(max-width:700px) { .gm .campo { grid-template-columns:1fr; gap:3px; } .gm .campo label { padding-top:0; } .gm .AreaNaveg { padding:14px; } }
        /* btnCampos não é global: estas três regras reproduzem Horizontal.aspx. */
        .gm .btnCampos { font-size:16px; font-weight:bold; background-color:#48a638; padding:16px;
            border-radius:10px 10px 0 0; border:none; box-sizing:border-box; height:48px; }
        .gm .btnCampos-ativo { background-color:#f4f4f4; font-size:16px; font-weight:bold; padding:13px;
            border-radius:10px 10px 0 0; height:48px; border:none; box-shadow:0 -2px 6px rgba(0,0,0,.08); }
        .gm .btnCampos:hover { background:#034426; color:white; cursor:pointer; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" runat="server" enctype="multipart/form-data">
        <div class="row">
            <div class="col-50" style="text-align:left">
                <uc:BotaoVoltar
                    ID="BotaoVoltar1"
                    runat="server"
                    Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx"
                    Modo="redirect" />
            </div>
            <div class="col-50" style="text-align:right">
                <uc:BotaoSair ID="BotaoSair1" runat="server" />
            </div>
        </div>
        <div class="gm cursos-siga-page">
            <h1 class="Titulo" style="text-align:center">Gerenciar Materiais</h1>
            <asp:Label ID="lblAviso" runat="server" CssClass="aviso" Visible="false" />
            <div class="abas">
                <asp:Button
                    ID="btnLista"
                    runat="server"
                    Text="Materiais"
                    CssClass="btnCampos-ativo"
                    OnClick="btnLista_Click"
                    CausesValidation="false" />
                <asp:Button
                    ID="btnNovo"
                    runat="server"
                    Text="Cadastrar material"
                    CssClass="btnCampos"
                    OnClick="btnNovo_Click"
                    CausesValidation="false" />
            </div>
            <asp:Panel ID="pnlLista" runat="server" CssClass="AreaNaveg">
                <div class="scroll">
                    <table class="display DtaGrid DtaGridTable no-buttons">
                        <thead>
                            <tr>
                                <th scope="col">Ações</th>
                                <th scope="col">Curso</th>
                                <th scope="col">Título</th>
                                <th scope="col">Ativo?</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptMateriais" runat="server" OnItemCommand="rptMateriais_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td class="acoes-icone">
                                            <asp:ImageButton
                                                ID="btnEditar"
                                                runat="server"
                                                ImageUrl="~/Includes/Icones/ico_Editar.png"
                                                AlternateText="Editar material"
                                                ToolTip="Editar material"
                                                CssClass="action-icon icone-grid"
                                                CommandName="editar"
                                                CommandArgument='<%# Eval("ID") %>'
                                                CausesValidation="false" />
                                            <asp:ImageButton
                                                ID="btnInativar"
                                                runat="server"
                                                ImageUrl="~/Includes/Icones/ico_Excluir.png"
                                                AlternateText="Inativar material"
                                                ToolTip="Inativar sem excluir o arquivo"
                                                CssClass="action-icon icone-grid"
                                                CommandName="inativar"
                                                CommandArgument='<%# Eval("ID") %>'
                                                Visible='<%# System.Convert.ToString(Eval("IND_DISPONIVEL")) == "S" %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Inativar material sem apagar seu histórico?');" />
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %>
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_TITULO"))) %>
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("IND_DISPONIVEL"))) %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlEditar" runat="server" CssClass="AreaNaveg secao-edicao" Visible="false">
                <h2 class="Subtitulo">Cadastro de material</h2>
                <div class="campo">
                    <label for="<%= ddlCurso.ClientID %>">
                        Curso *
                    </label>
                    <asp:DropDownList ID="ddlCurso" runat="server" CssClass="ComboBox" Width="450px" />
                </div>
                <div class="campo">
                    <label for="<%= txtTitulo.ClientID %>">
                        T&iacute;tulo *
                    </label>
                    <asp:TextBox ID="txtTitulo" runat="server" CssClass="caixa_texto_menor" Width="450px" MaxLength="200" />
                </div>
                <div class="campo">
                    <label for="<%= txtDescricao.ClientID %>">
                        Descri&ccedil;&atilde;o
                    </label>
                    <asp:TextBox
                        ID="txtDescricao"
                        runat="server"
                        CssClass="caixa_texto_menor"
                        Width="650px"
                        TextMode="MultiLine"
                        Rows="3" />
                </div>
                <div class="campo">
                    <label for="<%= uplArquivo.ClientID %>">
                        Arquivo (obrigat&oacute;rio no novo material)
                    </label>
                    <asp:FileUpload ID="uplArquivo" runat="server" />
                </div>
                <p>
                    PDF, DOCX, PPTX, XLSX ou ZIP; at&eacute; 10 MB.
                </p>
                <asp:CheckBox ID="chkDisponivel" runat="server" Text="Disponível para matriculados" Checked="true" />
                <br />
                <asp:Button
                    ID="btnSalvar"
                    runat="server"
                    Text="Salvar material"
                    CssClass="botao"
                    OnClick="btnSalvar_Click"
                    CausesValidation="false" />
            </asp:Panel>
        </div>
    </form>
</asp:Content>
