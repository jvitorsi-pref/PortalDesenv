<%@ Page Title="Gerenciar Cursos" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarCursos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.GerenciarCursos" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        /* Visual do Portal: AreaNaveg, row/col, botao, btnCampos, ComboBox,
           caixa_texto_menor e DtaGrid vêm do tema; só a estrutura é local. */
        
        .gc .AreaNaveg { height: auto !important; min-height: 0 !important; box-sizing: border-box; padding: 18px; }
        .gc .gc-header, .gc .gc-dialog-topo { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 12px; margin-bottom: 14px; }
        .gc .gc-header h1, .gc .gc-dialog-topo h2 { margin: 0; }
        .gc .gc-contexto { margin: 8px 0 16px; }
        .gc .gc-acoes { width: 70px; white-space: nowrap; }
        .gc .gc-icon { width: 20px; height: 20px; margin-right: 5px; vertical-align: middle; cursor: pointer; }
        .gc .gc-abas { display: flex; flex-wrap: wrap; gap: 4px; margin: 16px 0 0; }
        .gc .gc-secao { background: #f4f4f4; padding: 18px 20px; margin: 0 0 12px; height: auto !important; }
        .gc .gc-campo { display: grid; grid-template-columns: 20% minmax(0,1fr); gap: 12px; align-items: start; margin: 12px 0; text-align: left; }
        .gc .gc-campo label { font-weight: bold; padding-top: 16px; }
        .gc .gc-campo .caixa_texto_menor, .gc .gc-campo .ComboBox { max-width: 480px; width: 100%; box-sizing: border-box; }
        .gc .gc-campo textarea.caixa_texto_menor { max-width: 680px; width: 100%; }
        .gc .gc-previa-email-linha { margin-left:0; text-align:left; }
        .gc .gc-email-cabecalho { width:100%; border:0; }
        .gc .gc-email-cabecalho img { max-width:540px; width:100%; height:auto; }
        .gc .gc-email-brasao { display:block; width:217px; max-width:100%; height:auto; margin:18px 0; }
        .gc .gc-email-mensagem { display:block; }
        .gc .gc-email-mensagem label { display:block; margin-bottom:8px; }
        .gc .gc-email-mensagem textarea.caixa_texto_menor { width:100%; max-width:none; }
        .gc .gc-linha { display: block; }
        .gc .gc-aviso { display: block; margin: 12px 0; padding: 10px; border-left: 4px solid #48a638; background: #f4f4f4; }
        .gc .gc-aviso.erro { border-color: #b43d2c; }
        .gc .gc-modal-layer { position: fixed; z-index: 1000; inset: 0; overflow-y: auto; padding: 24px 12px; box-sizing: border-box; background: rgba(0,0,0,.55); }
        .gc .gc-modal-layer--inner { z-index: 1010; background: rgba(0,0,0,.65); }
        .gc .gc-dialog { width: 100%; max-width: none; margin: 0 auto; padding: 20px; background: #fff; box-sizing: border-box; box-shadow: 0 10px 28px rgba(0,0,0,.25); }
        .gc .gc-modal-layer--inner .gc-dialog { width: 100%; max-width: none; }
        .gc hr { border: 0; border-top: 1px solid #ddd; margin: 18px 0; }
        @media(max-width:700px) { .gc .gc-previa-email-linha { margin-left: 0; } .gc .gc-campo { grid-template-columns: 1fr; gap: 3px; } .gc .gc-campo label { padding-top: 0; } .gc .gc-secao, .gc .gc-dialog { padding: 14px; } .gc .gc-modal-layer { padding: 8px; } }
        /* btnCampos não é global: estas três regras reproduzem Horizontal.aspx. */
        .gc .btnCampos { font-size:16px; font-weight:bold; background-color:#48a638; padding:16px;
            border-radius:10px 10px 0 0; border:none; box-sizing:border-box; height:48px; }
        .gc .btnCampos-ativo { background-color:#f4f4f4; font-size:16px; font-weight:bold; padding:13px;
            border-radius:10px 10px 0 0; height:48px; border:none; box-shadow:0 -2px 6px rgba(0,0,0,.08); }
        .gc .btnCampos:hover { background:#034426; color:white; cursor:pointer; }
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
        <div class="gc cursos-siga-page">
            <div class="gc-header">
                <h1 class="Titulo">Gerenciar Cursos</h1>
                <asp:Button
                    ID="btnNovo"
                    runat="server"
                    Text="Novo curso"
                    CssClass="botao"
                    OnClick="btnNovo_Click"
                    CausesValidation="false" />
            </div>
            <asp:Label ID="lblAviso" runat="server" CssClass="gc-aviso" Visible="false" role="status" />
            <%-- O grid fica sempre à vista; os editores são modais acima dele. --%>
            <asp:Panel ID="pnlLista" runat="server" CssClass="AreaNaveg">
                <h2 class="Subtitulo">Cursos cadastrados</h2>
                <p class="gc-contexto">
                    Edite um curso para consultar suas turmas e a lista de espera.
                </p>
                <div class="scroll">
                    <table class="display DtaGrid DtaGridTable no-buttons">
                        <thead>
                            <tr>
                                <th scope="col">Ações</th>
                                <th scope="col">Curso</th>
                                <th scope="col">Descrição</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptCursos" runat="server" OnItemCommand="rptCursos_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td class="gc-acoes">
                                            <asp:ImageButton
                                                ID="btnEditar"
                                                runat="server"
                                                ImageUrl="~/Includes/Icones/ico_Editar.png"
                                                AlternateText="Editar curso"
                                                ToolTip="Editar curso"
                                                CssClass="action-icon gc-icon"
                                                CommandName="editar"
                                                CommandArgument='<%# Eval("ID") %>'
                                                CausesValidation="false" />
                                            <asp:ImageButton
                                                ID="btnExcluirCurso"
                                                runat="server"
                                                ImageUrl="~/Includes/Icones/ico_Excluir.png"
                                                AlternateText="Excluir curso"
                                                ToolTip="Excluir somente curso sem vínculos"
                                                CssClass="action-icon gc-icon"
                                                CommandName="excluir"
                                                CommandArgument='<%# Eval("ID") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Excluir o curso? Cursos com vínculos não podem ser excluídos.');" />
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %>
                                        </td>
                                        <td>
                                            <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_CURSO"))) %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </asp:Panel>
            <%-- Modal do curso: dados, turmas e lista de espera do curso selecionado. --%>
            <asp:Panel
                ID="pnlCurso"
                runat="server"
                CssClass="gc-modal-layer"
                Visible="false"
                role="dialog"
                aria-modal="true"
                aria-label="Editar curso">
                <div class="gc-dialog">
                    <div class="gc-dialog-topo">
                        <h2 class="Subtitulo">Cadastro do curso</h2>
                        <asp:Button
                            ID="btnFecharCurso"
                            runat="server"
                            Text="Fechar"
                            CssClass="botao"
                            OnClick="btnFecharCurso_Click"
                            CausesValidation="false" />
                    </div>
                    <asp:Label ID="lblAvisoDialog" runat="server" CssClass="gc-aviso" Visible="false" role="status" />
                    <div class="gc-abas">
                        <asp:Button
                            ID="btnAbaCurso"
                            runat="server"
                            Text="Curso"
                            CssClass="btnCampos-ativo"
                            OnClick="btnAbaCurso_Click"
                            CausesValidation="false" />
                        <asp:Button
                            ID="btnAbaTurmas"
                            runat="server"
                            Text="Turmas"
                            CssClass="btnCampos"
                            OnClick="btnAbaTurmas_Click"
                            CausesValidation="false" />
                        <asp:Button
                            ID="btnAbaEspera"
                            runat="server"
                            Text="Lista de espera"
                            CssClass="btnCampos"
                            OnClick="btnAbaEspera_Click"
                            CausesValidation="false" />
                    </div>
                    <asp:Panel ID="pnlDadosCurso" runat="server" CssClass="gc-secao">
                        <h3 class="Subtitulo">Dados do curso</h3>
                        <p class="gc-contexto">
                            Ao salvar, o curso de lista de espera é criado automaticamente, sem turmas nem aulas.
                        </p>
                        <div class="gc-linha">
                            <div class="gc-campo">
                                <label for="<%= txtNome.ClientID %>">
                                    Nome *
                                </label>
                                <asp:TextBox ID="txtNome" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" />
                            </div>
                            <div class="gc-campo">
                                <label for="<%= ddlPre.ClientID %>">
                                    Pré-requisito
                                </label>
                                <asp:DropDownList ID="ddlPre" runat="server" CssClass="ComboBox" Width="100%" />
                            </div>
                        </div>
                        <div class="gc-campo">
                            <label for="<%= txtDescricao.ClientID %>">
                                Descrição
                            </label>
                            <asp:TextBox
                                ID="txtDescricao"
                                runat="server"
                                CssClass="caixa_texto_menor"
                                Width="100%"
                                TextMode="MultiLine"
                                Rows="3" />
                        </div>
                        <asp:Button
                            ID="btnSalvarCurso"
                            runat="server"
                            Text="Salvar curso"
                            CssClass="botao"
                            OnClick="btnSalvarCurso_Click"
                            CausesValidation="false" />
                    </asp:Panel>
                    <asp:Panel ID="pnlTurmas" runat="server" CssClass="gc-secao" Visible="false">
                        <h3 class="Subtitulo">Turmas deste curso</h3>
                        <p class="gc-contexto">
                            Cada turma possui cadastro, aulas e matrículas. Uma turma sem aulas é rascunho e não recebe inscrições; após o fim da última aula, passa automaticamente a Finalizada. O curso continua aberto para outras turmas e lista de espera.
                        </p>
                        <asp:Button
                            ID="btnNovaTurma"
                            runat="server"
                            Text="Nova turma"
                            CssClass="botao"
                            OnClick="btnNovaTurma_Click"
                            CausesValidation="false" />
                        <div class="scroll">
                            <table class="display DtaGrid DtaGridTable no-buttons">
                                <thead>
                                    <tr>
                                        <th scope="col">Ações</th>
                                        <th scope="col">Turma</th>
                                        <th scope="col">Capacidade</th>
                                        <th scope="col">Formato</th>
                                        <th scope="col">Situação</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTurmas" runat="server" OnItemCommand="rptTurmas_ItemCommand">
                                        <ItemTemplate>
                                            <tr>
                                                <td class="gc-acoes">
                                                    <asp:ImageButton
                                                        ID="btnEditarTurma"
                                                        runat="server"
                                                        ImageUrl='<%# System.Convert.ToString(Eval("IND_CANCELADA")) == "S" ? "~/Includes/Icones/ico_Visivel.png" : "~/Includes/Icones/ico_Editar.png" %>'
                                                        AlternateText='<%# System.Convert.ToString(Eval("IND_CANCELADA")) == "S" ? "Visualizar turma" : "Editar turma" %>'
                                                        ToolTip='<%# System.Convert.ToString(Eval("IND_CANCELADA")) == "S" ? "Visualizar turma e aulas (somente leitura)" : "Editar turma e aulas" %>'
                                                        CssClass="action-icon gc-icon"
                                                        CommandName='<%# System.Convert.ToString(Eval("IND_CANCELADA")) == "S" ? "visualizar" : "editar" %>'
                                                        CommandArgument='<%# Eval("ID") %>'
                                                        CausesValidation="false" />
                                                    <asp:ImageButton
                                                        ID="btnExcluirTurma"
                                                        runat="server"
                                                        ImageUrl="~/Includes/Icones/ico_Excluir.png"
                                                        AlternateText="Excluir turma"
                                                        ToolTip='<%# System.Convert.ToString(Eval("TEM_VINCULOS")) == "S" ? "Cancelar turma vinculada preservando o histórico" : "Excluir turma sem vínculos" %>' 
                                                        CssClass="action-icon gc-icon"
                                                        CommandName="excluir"
                                                        CommandArgument='<%# Eval("ID") %>'
                                                        CausesValidation="false"
                                                        Visible='<%# System.Convert.ToString(Eval("IND_CANCELADA")) == "N" %>'
                                                        OnClientClick='<%# ConfirmacaoLixeira(Eval("TEM_VINCULOS")) %>' />
                                                </td>
                                                <td>
                                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("ID"))) %>
                                                </td>
                                                <td>
                                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NUM_CAPACIDADE"))) %>
                                                </td>
                                                <td>
                                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_FORMATO"))) %>
                                                </td>
                                                <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_SITUACAO"))) %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlEspera" runat="server" CssClass="gc-secao" Visible="false">
                        <h3 class="Subtitulo">Lista de espera deste curso</h3>
                        <asp:Label ID="lblCursoEspera" runat="server" />
                        <p class="gc-contexto">
                            O aviso é manual: enviar e-mail não reserva vaga nem retira o aluno da lista.
                        </p>
                        <div class="scroll">
                            <table class="display DtaGrid DtaGridTable no-buttons">
                                <thead>
                                    <tr>
                                        <th scope="col">Aluno</th>
                                        <th scope="col">E-mail</th>
                                        <th scope="col">Entrada</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptEspera" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %>
                                                </td>
                                                <td>
                                                    <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_EMAIL"))) %>
                                                </td>
                                                <td>
                                                    <%# Eval("DTA_INSCRICAO", "{0:dd/MM/yyyy HH:mm}") %>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                        <asp:Button ID="btnPrepararAviso" runat="server" Text="Preparar aviso por e-mail"
                            CssClass="botao" OnClick="btnPrepararAviso_Click" CausesValidation="false" />
                        <asp:Panel ID="pnlPreviaAviso" runat="server" Visible="false"
                            CssClass="gc-modal-layer gc-modal-layer--inner" role="dialog" aria-modal="true" aria-label="Prévia do aviso da lista de espera">
                            <div class="gc-dialog" style="max-width:790px">
                                <h3 class="Subtitulo">Prévia do aviso da lista de espera</h3>
                                <asp:Label ID="lblDestinatariosAviso" runat="server" CssClass="gc-aviso" />
                                <asp:Label ID="lblErroAviso" runat="server" CssClass="gc-aviso erro" Visible="false" role="alert" />
                                <p>O nome será individualizado para cada aluno; o aviso não reserva vaga.</p>
                                <div class="gc-campo"><label for="<%= txtAssunto.ClientID %>">Assunto do e-mail (fora do corpo)</label>
                                    <asp:TextBox ID="txtAssunto" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="200" /></div>
                                <table class="gc-email-cabecalho"><tbody>
                                    <tr><td><img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="SIGA — Sistema de Informações Geográficas Andreense" /></td></tr>
                                    <tr><td style="text-align:right"><asp:Label ID="lblDataAviso" runat="server" /></td></tr>
                                </tbody></table>
                                <p class="gc-previa-email-linha">Sr(a). [nome de cada aluno]</p>
                                <div class="gc-campo gc-email-mensagem"><label for="<%= txtMensagem.ClientID %>">Mensagem (editável)</label>
                                    <asp:TextBox ID="txtMensagem" runat="server" CssClass="caixa_texto_menor" TextMode="MultiLine" Rows="7" Width="100%" /></div>
                                <p class="gc-previa-email-linha"><strong style="color:blue">Equipe Siga</strong><br />Gerência de Geoinformação<br />Secretaria de Inovação e Tecnologia<br />Prefeitura Municipal de Santo André</p>
                                <img class="gc-email-brasao" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png" alt="Prefeitura Municipal de Santo André" />
                                <p class="gc-previa-email-linha">Atenciosamente,<br /><strong>SIGA</strong><br />Sistema de Informações Geográficas Andreense</p>
                                <p style="color:#b43d2c;text-align:center"><strong>*** Favor não responder esse e-mail. ***</strong></p>
                                <div class="gc-campo">
                                    <asp:Button ID="btnEnviar" runat="server" Text="Confirmar envio" CssClass="botao"
                                        OnClick="btnEnviar_Click" CausesValidation="false" />
                                    <asp:Button ID="btnCancelarAviso" runat="server" Text="Cancelar" CssClass="botao"
                                        OnClick="btnCancelarAviso_Click" CausesValidation="false" />
                                </div>
                            </div>
                        </asp:Panel>
                    </asp:Panel>
                    <%-- Modal da turma, aberto sobre o editor do curso. --%>
                    <asp:Panel
                        ID="pnlTurmaForm"
                        runat="server"
                        CssClass="gc-modal-layer gc-modal-layer--inner"
                        Visible="false"
                        role="dialog"
                        aria-modal="true"
                        aria-label="Turma e aulas">
                        <div class="gc-dialog">
                            <div class="gc-dialog-topo">
                                <h2 class="Subtitulo">Turma / Aulas</h2>
                                <asp:Label ID="lblConsultaTurma" runat="server" Text="Turma cancelada — somente visualização" Visible="false" />
                                <asp:Label ID="lblSituacaoTurma" runat="server" CssClass="gc-contexto" Visible="false" />
                                <asp:Button
                                    ID="btnFecharTurma"
                                    runat="server"
                                    Text="Voltar às turmas"
                                    CssClass="botao"
                                    OnClick="btnFecharTurma_Click"
                                    CausesValidation="false" />
                            </div>
                            <asp:Label ID="lblAvisoTurma" runat="server" CssClass="gc-aviso" Visible="false" role="status" />
                            <div class="gc-abas">
                                <asp:Button
                                    ID="btnAbaTurmaDados"
                                    runat="server"
                                    Text="Turma"
                                    CssClass="btnCampos-ativo"
                                    OnClick="btnAbaTurmaDados_Click"
                                    CausesValidation="false" />
                                <asp:Button
                                    ID="btnAbaAulas"
                                    runat="server"
                                    Text="Aulas"
                                    CssClass="btnCampos"
                                    OnClick="btnAbaAulas_Click"
                                    CausesValidation="false" />
                            </div>
                            <asp:Panel ID="pnlTurmaDados" runat="server" CssClass="gc-secao">
                                <h3 class="Subtitulo">Dados da turma</h3>
                                <div class="gc-linha">
                                    <div class="gc-campo">
                                        <label for="<%= txtCap.ClientID %>">
                                            Capacidade *
                                        </label>
                                        <asp:TextBox ID="txtCap" runat="server" CssClass="caixa_texto_menor" Width="150px" />
                                    </div>
                                    <div class="gc-campo">
                                        <label for="<%= ddlFormato.ClientID %>">
                                            Formato *
                                        </label>
                                        <asp:DropDownList ID="ddlFormato" runat="server" CssClass="ComboBox">
                                            <asp:ListItem Value="PRESENCIAL" Text="Presencial" />
                                            <asp:ListItem Value="ONLINE" Text="Online" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <asp:Button
                                    ID="btnSalvarTurma"
                                    runat="server"
                                    Text="Salvar turma"
                                    CssClass="botao"
                                    OnClick="btnSalvarTurma_Click"
                                    CausesValidation="false" />
                                <asp:Panel ID="pnlInscritos" runat="server" Visible="false">
                                    <hr />
                                    <h3 class="Subtitulo">Matrículas nesta turma</h3>
                                    <div class="scroll">
                                        <table class="display DtaGrid DtaGridTable no-buttons">
                                            <thead>
                                                <tr>
                                                    <th scope="col">Ação</th>
                                                    <th scope="col">Aluno</th>
                                                    <th scope="col">Status</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptInscritos" runat="server" OnItemCommand="rptInscritos_ItemCommand">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td class="gc-acoes">
                                                                <asp:ImageButton
                                                                    ID="btnCancelar"
                                                                    runat="server"
                                                                    ImageUrl="~/Includes/Icones/ico_Excluir.png"
                                                                    AlternateText="Cancelar matrícula"
                                                                    ToolTip="Cancelar sem apagar o histórico"
                                                                    CssClass="action-icon gc-icon"
                                                                    CommandName="cancelar"
                                                                    CommandArgument='<%# Eval("ID") %>'
                                                                    Visible='<%# !SomenteLeitura && System.Convert.ToString(Eval("DSC_STATUS")) != "CANCELADO" %>'
                                                                    OnClientClick="return confirm('Cancelar esta matrícula mantendo o histórico?');"
                                                                    CausesValidation="false" />
                                                            </td>
                                                            <td>
                                                                <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %>
                                                            </td>
                                                            <td>
                                                                <%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_STATUS")).Replace("NAO_FINALIZADO", "Não Finalizado")) %>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </tbody>
                                        </table>
                                    </div>
                                </asp:Panel>
                            </asp:Panel>
                            <asp:Panel ID="pnlAulas" runat="server" CssClass="gc-secao" Visible="false">
                                <h3 class="Subtitulo">Aulas desta turma</h3>
                                <asp:Button
                                    ID="btnNovaAula"
                                    runat="server"
                                    Text="Nova aula"
                                    CssClass="botao"
                                    OnClick="btnNovaAula_Click"
                                    CausesValidation="false" />
                                <div class="scroll">
                                    <table class="display DtaGrid DtaGridTable no-buttons">
                                        <thead>
                                            <tr>
                                                <th scope="col">Ações</th>
                                                <th scope="col">Início</th>
                                                <th scope="col">Fim</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Repeater ID="rptAulas" runat="server" OnItemCommand="rptAulas_ItemCommand">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td class="gc-acoes">
                                                            <asp:ImageButton
                                                                ID="btnEditarAula"
                                                                Visible='<%# !SomenteLeitura %>'
                                                                runat="server"
                                                                ImageUrl="~/Includes/Icones/ico_Editar.png"
                                                                AlternateText="Editar aula"
                                                                ToolTip="Editar aula"
                                                                CssClass="action-icon gc-icon"
                                                                CommandName="editar"
                                                                CommandArgument='<%# Eval("ID") %>'
                                                                CausesValidation="false" />
                                                            <asp:ImageButton
                                                                ID="btnExcluirAula"
                                                                Visible='<%# !SomenteLeitura %>'
                                                                runat="server"
                                                                ImageUrl="~/Includes/Icones/ico_Excluir.png"
                                                                AlternateText="Excluir aula"
                                                                ToolTip="Excluir somente se a turma não tiver presença"
                                                                CssClass="action-icon gc-icon"
                                                                CommandName="excluir"
                                                                CommandArgument='<%# Eval("ID") %>'
                                                                CausesValidation="false"
                                                                OnClientClick="return confirm('Excluir esta aula? Turmas com presença não permitem excluir aulas.');" />
                                                        </td>
                                                        <td>
                                                            <%# Eval("HORA_INICIO", "{0:dd/MM/yyyy HH:mm}") %>
                                                        </td>
                                                        <td>
                                                            <%# Eval("HORA_FIM", "{0:dd/MM/yyyy HH:mm}") %>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>
                                </div>
                                <asp:Panel ID="pnlAulaForm" runat="server" Visible="false">
                                    <hr />
                                    <h3 class="Subtitulo">Editar aula na turma</h3>
                                    <div class="gc-linha">
                                        <div class="gc-campo">
                                            <label for="<%= txtInicio.ClientID %>">
                                                Início dd/MM/aaaa HH:mm
                                            </label>
                                            <asp:TextBox ID="txtInicio" runat="server" CssClass="caixa_texto_menor" Width="220px" />
                                        </div>
                                        <div class="gc-campo">
                                            <label for="<%= txtFim.ClientID %>">
                                                Fim dd/MM/aaaa HH:mm
                                            </label>
                                            <asp:TextBox ID="txtFim" runat="server" CssClass="caixa_texto_menor" Width="220px" />
                                        </div>
                                    </div>
                                    <asp:Button
                                        ID="btnSalvarAula"
                                        runat="server"
                                        Text="Salvar aula"
                                        CssClass="botao"
                                        OnClick="btnSalvarAula_Click"
                                        CausesValidation="false" />
                                </asp:Panel>

                            </asp:Panel>
                        </div>
                    </asp:Panel>
                </div>
            </asp:Panel>
        </div>
    </form>
</asp:Content>
