<%@ Page Title="Gerenciar Alunos" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarAlunos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.GerenciarAlunos" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        /* Padrão dos exemplos EduEquipamentos/Entidades: lista branca e edição cinza. */
        
        .ga .abas { display: flex; flex-wrap: wrap; gap: 4px; margin: 14px 0 0; }
        .ga .AreaNaveg { height: auto !important; min-height: 0 !important; box-sizing: border-box; padding: 18px; margin-bottom: 18px; }
        .ga .secao-edicao { background: #f4f4f4; }
        .ga .campos { display: block; }
        .ga .campo { display: grid; grid-template-columns: 20% minmax(0,1fr); gap: 12px; align-items: start; text-align: left; margin: 12px 0; }
        .ga .campo label { font-weight: bold; padding-top: 16px; }
        .ga .campo .caixa_texto_menor, .ga .campo .ComboBox { max-width: 480px; width: 100%; box-sizing: border-box; }
        .ga .campo textarea.caixa_texto_menor { max-width: 680px; width: 100%; }
        .ga .acoes-icone { width: 45px; white-space: nowrap; }
        .ga .icone-grid { width: 20px; height: 20px; vertical-align: middle; cursor: pointer; }
        .ga .aviso { display: block; margin: 10px 0; padding: 10px; border-left: 4px solid #48a638; background: #f4f4f4; }
        .ga .erro { border-color: #b43d2c; }
        @media(max-width:700px) { .ga .campo { grid-template-columns:1fr; gap:3px; } .ga .campo label { padding-top:0; } .ga .AreaNaveg { padding:14px; } }
        /* btnCampos não é global: estas três regras reproduzem Horizontal.aspx. */
        .ga .btnCampos { font-size:16px; font-weight:bold; background-color:#48a638; padding:16px;
            border-radius:10px 10px 0 0; border:none; box-sizing:border-box; height:48px; }
        .ga .btnCampos-ativo { background-color:#f4f4f4; font-size:16px; font-weight:bold; padding:13px;
            border-radius:10px 10px 0 0; height:48px; border:none; box-shadow:0 -2px 6px rgba(0,0,0,.08); }
        .ga .btnCampos:hover { background:#034426; color:white; cursor:pointer; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" runat="server">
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
        <div class="ga cursos-siga-page">
            <h1 class="Titulo" style="text-align:center">Gerenciar Alunos</h1>
            <asp:Label ID="lblAviso" runat="server" CssClass="aviso" Visible="false" />
            <div class="abas">
                <asp:Button
                    ID="btnLista"
                    runat="server"
                    Text="Alunos"
                    CssClass="btnCampos-ativo"
                    OnClick="btnLista_Click"
                    CausesValidation="false" />
                <asp:Button
                    ID="btnNovo"
                    runat="server"
                    Text="Cadastrar ou editar"
                    CssClass="btnCampos"
                    OnClick="btnNovo_Click"
                    CausesValidation="false" />
            </div>
            <asp:Panel ID="pnlLista" runat="server" CssClass="AreaNaveg">
                <h2 class="Subtitulo">Alunos cadastrados</h2>
                <p>
                    Use o cadastro manual para solicita&ccedil;&otilde;es recebidas por e-mail ou telefone.
                </p>
                <div class="scroll">
                    <table class="display DtaGrid DtaGridTable no-buttons">
                        <thead>
                            <tr>
                                <th scope="col">Ação</th>
                                <th scope="col">Nome</th>
                                <th scope="col">E-mail</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptAlunos" runat="server" OnItemCommand="rptAlunos_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td class="acoes-icone">
                                            <asp:ImageButton
                                                ID="btnEditar"
                                                runat="server"
                                                ImageUrl="~/Includes/Icones/ico_Editar.png"
                                                AlternateText="Editar aluno"
                                                ToolTip="Editar aluno e ver histórico"
                                                CssClass="action-icon icone-grid"
                                                CommandName="editar"
                                                CommandArgument='<%# Eval("ID") %>'
                                                CausesValidation="false" />
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %>
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_EMAIL"))) %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlEditor" runat="server" CssClass="AreaNaveg secao-edicao" Visible="false">
                <h2 class="Subtitulo">Cadastro do aluno</h2>
                <div class="campos">
                    <div class="campo">
                        <label for="<%= txtNome.ClientID %>">
                            Nome completo *
                        </label>
                        <asp:TextBox ID="txtNome" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" />
                    </div>
                    <div class="campo">
                        <label for="<%= txtCpf.ClientID %>">
                            CPF *
                        </label>
                        <asp:TextBox ID="txtCpf" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="14" />
                    </div>
                    <div class="campo">
                        <label for="<%= txtEmail.ClientID %>">
                            E-mail *
                        </label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" />
                    </div>
                    <div class="campo">
                        <label for="<%= txtTelefone.ClientID %>">
                            Telefone *
                        </label>
                        <asp:TextBox ID="txtTelefone" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="20" />
                    </div>
                    <div class="campo">
                        <label for="<%= ddlSecretaria.ClientID %>">
                            Secretaria *
                        </label>
                        <asp:DropDownList ID="ddlSecretaria" runat="server" CssClass="ComboBox" Width="100%" />
                    </div>
                    <div class="campo">
                        <label for="<%= txtArea.ClientID %>">
                            &Aacute;rea *
                        </label>
                        <asp:TextBox ID="txtArea" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="100" />
                    </div>
                    <div class="campo">
                        <label for="<%= ddlGeo.ClientID %>">
                            N&iacute;vel Geo *
                        </label>
                        <asp:DropDownList ID="ddlGeo" runat="server" CssClass="ComboBox" Width="100%" />
                    </div>
                    <div class="campo">
                        <label for="<%= ddlQgis.ClientID %>">
                            N&iacute;vel QGIS *
                        </label>
                        <asp:DropDownList ID="ddlQgis" runat="server" CssClass="ComboBox" Width="100%" />
                    </div>
                    <div class="campo">
                        <label for="<%= txtObs.ClientID %>">
                            Observa&ccedil;&otilde;es
                        </label>
                        <asp:TextBox ID="txtObs" runat="server" CssClass="caixa_texto_menor" Width="100%" TextMode="MultiLine" Rows="3" />
                    </div>
                </div>
                <p>
                    <asp:Button
                        ID="btnSalvar"
                        runat="server"
                        Text="Salvar aluno"
                        CssClass="botao"
                        OnClick="btnSalvar_Click"
                        CausesValidation="false" />
                </p>
                <asp:Panel ID="pnlHistorico" runat="server" Visible="false">
                    <hr />
                    <h2>Hist&oacute;rico de cursos</h2>
                    <p>
                        Certificado dispon&iacute;vel apenas para FINALIZADO.
                    </p>
                    <div class="scroll">
                        <table class="display DtaGrid DtaGridTable no-buttons">
                            <thead>
                                <tr>
                                    <th>Certificado</th>
                                    <th>Curso</th>
                                    <th>Status</th>
                                    <th>Data da inscrição</th>
                                    <th>Data final do curso</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptHistorico" runat="server" OnItemCommand="rptHistorico_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <asp:Button
                                                    ID="btnCertificado"
                                                    runat="server"
                                                    Text="Emitir PDF"
                                                    CssClass="botao"
                                                    CommandName="certificado"
                                                    CommandArgument='<%# Eval("ID") %>'
                                                    Visible='<%# Convert.ToString(Eval("DSC_STATUS"))=="FINALIZADO" %>'
                                                    CausesValidation="false" />
                                            </td>
                                            <td>
                                                <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %>
                                            </td>
                                            <td>
                                                <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_STATUS")).Replace("NAO_FINALIZADO", "Não Finalizado")) %>
                                            </td>
                                            <td>
                                                <%# Eval("DTA_INSCRICAO", "{0:dd/MM/yyyy HH:mm}") %>
                                            </td>
                                            <td>
                                                <%# Eval("ULTIMA_AULA", "{0:dd/MM/yyyy HH:mm}") %>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </asp:Panel>
            </asp:Panel>
        </div>
    </form>
</asp:Content>
