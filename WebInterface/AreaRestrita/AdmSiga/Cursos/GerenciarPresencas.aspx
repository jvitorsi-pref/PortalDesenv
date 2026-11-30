<%@ Page Title="Gerenciar Presença" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarPresencas.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.GerenciarPresencas" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <script src='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/ValidacaoCursos.js") %>'></script>
    <style type="text/css">
        /* AreaNaveg, botao, ComboBox, caixa_texto_menor e DtaGrid vêm do Portal. */
        .presenca-curso .AreaNaveg { width: 100%; max-width: 100%; height: auto !important; min-height: 0 !important; margin: 0; padding: 18px; box-sizing: border-box; background: #f4f4f4; }
        .presenca-curso .campo { display: grid; grid-template-columns: 20% minmax(0,1fr); gap: 12px; align-items: center; margin: 12px 0; text-align: left; }
        .presenca-curso .campo .ComboBox, .presenca-curso .campo .caixa_texto_menor { width: 100%; max-width: 680px; box-sizing: border-box; }
        .presenca-curso .secao-edicao { width: 100%; box-sizing: border-box; background: #fff; padding: 16px 20px; margin-top: 24px; }
        .presenca-curso .AreaNaveg > p, .presenca-curso .AreaNaveg > .aviso,
        .presenca-curso .secao-edicao > p { margin: 10px 0; position: static; text-indent: 0; }
        .presenca-curso .campo > label { margin: 0; padding: 0; float: none; position: static; width: auto; text-indent: 0; }
        .presenca-curso .acoes { display: flex; flex-wrap: wrap; gap: 12px; align-items: center; margin: 14px 0; }
        .presenca-curso .acoes a.botao { display: inline-block; text-decoration: none; }
        .presenca-curso .aviso { display: block; padding: 10px; margin: 12px 0; background: #fff; border-left: 4px solid #48a638; }
        .presenca-curso .aviso.erro { border-color: #b43d2c; }
        .presenca-curso .icone-email { display: inline-flex; vertical-align: middle; align-items: center; justify-content: center; color: #2a732a; padding: 4px; }
        .presenca-curso .sobreposicao { position: fixed; inset: 0; z-index: 1200; overflow-y: auto; padding: 20px; background: rgba(0,0,0,.55); box-sizing: border-box; }
        .presenca-curso .janela { width: min(790px,100%); margin: 4vh auto; padding: 22px; background: #fff; box-sizing: border-box; box-shadow: 0 10px 28px rgba(0,0,0,.25); }
        .presenca-curso .janela h2 { margin-top: 0; }
        .presenca-curso .email-cabecalho { width: 100%; border: 0; }
        .presenca-curso .email-cabecalho img { max-width: 540px; width: 100%; height: auto; }
        .presenca-curso .email-brasao { display:block;max-width:217px;width:100%;height:auto;margin:18px 0; }
        .presenca-curso .email-mensagem { display:block; }
        .presenca-curso .email-mensagem label { display:block;margin-bottom:8px; }
        .presenca-curso .email-mensagem textarea.caixa_texto_menor { width:100%;max-width:none; }
        .presenca-curso .email-saudacao, .presenca-curso .email-assinatura { margin-left:0; padding-left:0;text-align:left; }
        .presenca-curso .email-assinatura { margin-top: 24px; }
        .presenca-curso .certificado-modelo { padding: 24px; border: 4px double #3b9835; text-align: center; margin: 18px 0; }
        .presenca-curso .certificado-modelo img { width: 170px; max-width: 100%; }
        .presenca-curso .certificado-modelo .assinaturas { display: flex; gap: 24px; margin-top: 42px; }
        .presenca-curso .certificado-modelo .assinaturas span { flex: 1; border-top: 1px solid #333; padding-top: 7px; }
        @media(max-width:600px) { .presenca-curso .certificado-modelo .assinaturas { display:block; } .presenca-curso .certificado-modelo .assinaturas span { display:block; margin-top:28px; } }
        @media(max-width:700px) { .presenca-curso .campo { grid-template-columns: 1fr; gap: 3px; } .presenca-curso .AreaNaveg, .presenca-curso .secao-edicao, .presenca-curso .janela { padding: 14px; } .presenca-curso .sobreposicao { padding: 8px; } }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align:left"><uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminInscricoes.aspx" Modo="redirect" /></div>
            <div class="col-50" style="text-align:right"><uc:BotaoSair ID="BotaoSair1" runat="server" /></div>
        </div>
        <div class="presenca-curso cursos-siga-page">
            <h1 class="Titulo" style="text-align:center">Gerenciar Presença</h1>
            <div class="AreaNaveg">
                <h2 class="Subtitulo">Selecione curso, turma e aula</h2>
                <p>O grid aparece depois da seleção da aula. A marcação é de lembrete antes da aula e de presença após seu encerramento.</p>
                <asp:Label ID="lblAviso" runat="server" CssClass="aviso" Visible="false" role="status" />
                <div class="campo"><label for="<%= ddlCurso.ClientID %>">Curso</label><asp:DropDownList ID="ddlCurso" runat="server" CssClass="ComboBox" AutoPostBack="true" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged" /></div>
                <div class="campo"><label for="<%= ddlTurma.ClientID %>">Turma</label><asp:DropDownList ID="ddlTurma" runat="server" CssClass="ComboBox" AutoPostBack="true" OnSelectedIndexChanged="ddlTurma_SelectedIndexChanged" /></div>
                <div class="campo"><label for="<%= ddlAula.ClientID %>">Aula</label><asp:DropDownList ID="ddlAula" runat="server" CssClass="ComboBox" AutoPostBack="true" OnSelectedIndexChanged="ddlAula_SelectedIndexChanged" /></div>
                <asp:Panel ID="pnlPresenca" runat="server" Visible="false" CssClass="secao-edicao">
                    <h2 class="Subtitulo">Alunos da aula selecionada</h2>
                    <p>Antes do início, marque pelo menos dois alunos para o lembrete em massa ou use o envelope para envio individual. Depois que a aula terminar, marque os presentes.</p>
                    <asp:HiddenField ID="hfMarcados" runat="server" />
                    <div class="scroll">
                        <table class="display DtaGrid DtaGridTable no-buttons" style="width:100%">
                            <thead><tr><th scope="col" class="no-sort" aria-label="Enviar lembrete individual"></th><th scope="col" class="no-sort"><asp:Label ID="lblModoCheckbox" runat="server" Text="Lembrete" /></th><th scope="col">Aluno</th></tr></thead>
                            <tbody><asp:Repeater ID="rptPresenca" runat="server" OnItemCommand="rptPresenca_ItemCommand"><ItemTemplate><tr data-inscricao='<%# Eval("ID") %>'>
                                <td><asp:LinkButton ID="btnEmailAluno" runat="server" CssClass="icone-email" CommandName="email"
                                    Visible='<%# MostrarEmail %>' 
                                    CommandArgument='<%# Eval("ID") %>' CausesValidation="false" ToolTip="Enviar lembrete individual" aria-label="Enviar lembrete individual">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="21" height="21" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><rect x="2" y="4" width="20" height="16" rx="2"/><path d="m3 6 9 7 9-7"/></svg>
                                </asp:LinkButton></td>
                                <td><asp:CheckBox ID="chkPresente" runat="server" Checked='<%# !MostrarCertificado && !MostrarEmail && System.Convert.ToString(Eval("IND_PRESENTE")) == "S" %>'
                                    Enabled='<%# !MostrarCertificado || System.Convert.ToString(Eval("DSC_STATUS")) == "FINALIZADO" %>' /></td>
                                <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_NOME"))) %><asp:Label ID="lblInscricao" runat="server" Visible="false" Text='<%# Eval("ID") %>' /></td>
                            </tr></ItemTemplate></asp:Repeater></tbody>
                        </table>
                    </div>
                    <div class="acoes">
                        <asp:HyperLink ID="lnkImprimir" runat="server" Text="Imprimir lista de presença" Target="_blank" CssClass="botao" style="display:flex; align-items:center; padding:0 5px;" />
                        <asp:Button ID="btnSalvarPresenca" runat="server" Text="Confirmar presença" CssClass="botao" OnClick="btnSalvarPresenca_Click" CausesValidation="false" />
                        <asp:Button ID="btnPrevia" runat="server" Text="Enviar lembrete em massa" CssClass="botao" OnClick="btnPrevia_Click" CausesValidation="false" />
                        <asp:Button ID="btnEditarPresenca" runat="server" Text="Editar presença" CssClass="botao" OnClick="btnEditarPresenca_Click" CausesValidation="false" Visible="false" />
                        <asp:Button ID="btnCertificados" runat="server" Text="Emitir Certificado" CssClass="botao" OnClick="btnCertificados_Click" CausesValidation="false" Visible="false" />
                        <asp:Button ID="btnBaixarCertificados" runat="server" Text="Baixar certificados selecionados (PDF)" CssClass="botao" OnClick="btnBaixarCertificados_Click" CausesValidation="false" Visible="false" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlPrevia" runat="server" Visible="false" CssClass="sobreposicao" role="dialog" aria-modal="true" aria-label="Prévia do lembrete">
                    <div class="janela">
                        <h2 class="Subtitulo">Prévia do e-mail de lembrete</h2>
                        <asp:Label ID="lblDestinatarios" runat="server" CssClass="aviso" />
                        <asp:Label ID="lblErroPrevia" runat="server" CssClass="aviso erro" Visible="false" role="alert" />
                        <div class="campo"><label id="lbltxtAssunto" for="<%= txtAssunto.ClientID %>">Assunto do e-mail (fora do corpo)</label><asp:TextBox ID="txtAssunto" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="200" /></div>
                        <table class="email-cabecalho"><tbody>
                            <tr><td><img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="SIGA — Sistema de Informações Geográficas Andreense" /></td></tr>
                            <tr><td style="text-align:right"><asp:Label ID="lblDataEmail" runat="server" /></td></tr>
                        </tbody></table>
                        <p class="email-saudacao">Sr(a). <asp:Label ID="lblNomeDestinatario" runat="server" /></p>
                        <div class="campo email-mensagem"><label id="lbltxtMensagem" for="<%= txtMensagem.ClientID %>">Mensagem (editável; mantenha o local)</label><asp:TextBox ID="txtMensagem" runat="server" CssClass="caixa_texto_menor" Width="100%" TextMode="MultiLine" Rows="7" /></div>
                        <div class="email-assinatura"><strong style="color:blue">Equipe Siga</strong><br />Gerência de Geoinformação<br />Secretaria de Inovação e Tecnologia<br />Prefeitura Municipal de Santo André</div>
                        <img class="email-brasao" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png" alt="Prefeitura Municipal de Santo André" />
                        <div class="email-assinatura">Atenciosamente,<br /><strong>SIGA</strong><br />Sistema de Informações Geográficas Andreense</div>
                        <p style="color:#b43d2c;text-align:center"><strong>*** Favor não responder esse e-mail. ***</strong></p>
                        <div class="acoes"><asp:Button ID="btnEnviar" runat="server" Text="Confirmar e enviar" CssClass="botao" OnClick="btnEnviar_Click" CausesValidation="false" />
                            <asp:Button ID="btnCancelarPrevia" runat="server" Text="Cancelar" CssClass="botao" OnClick="btnCancelarPrevia_Click" CausesValidation="false" /></div>
                        <p>O envio não altera a matrícula. Se houver falha parcial, revise os destinatários antes de preparar outro envio.</p>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCertificados" runat="server" Visible="false" CssClass="sobreposicao" role="dialog" aria-modal="true" aria-label="Prévia dos certificados">
                    <div class="janela">
                        <h2 class="Subtitulo">Confirmar emissão de certificados</h2>
                        <asp:Label ID="lblCertificados" runat="server" CssClass="aviso" />
                        <asp:Label ID="lblErroCertificados" runat="server" CssClass="aviso erro" role="alert" Visible="false" />
                        <p>Revise o assunto e a mensagem que acompanharão o PDF individual de cada concluinte. O anexo não muda.</p>
                        <div class="campo"><label id="lbltxtAssuntoCertificado" for="<%= txtAssuntoCertificado.ClientID %>">Assunto do e-mail (fora do corpo)</label>
                            <asp:TextBox ID="txtAssuntoCertificado" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="200" /></div>
                        <table class="email-cabecalho"><tbody>
                            <tr><td><img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="SIGA — Sistema de Informações Geográficas Andreense" /></td></tr>
                            <tr><td style="text-align:right"><asp:Label ID="lblDataCertEmail" runat="server" /></td></tr>
                        </tbody></table>
                        <p class="email-saudacao">Sr(a). <asp:Label ID="lblNomeCertEmail" runat="server" /></p>
                        <div class="campo email-mensagem"><label id="lbltxtMensagemCertificado" for="<%= txtMensagemCertificado.ClientID %>">Mensagem que acompanha o PDF (editável)</label>
                            <asp:TextBox ID="txtMensagemCertificado" runat="server" CssClass="caixa_texto_menor" Width="100%" TextMode="MultiLine" Rows="6" /></div>
                        <div class="email-assinatura"><strong style="color:blue">Equipe Siga</strong><br />Gerência de Geoinformação<br />Secretaria de Inovação e Tecnologia<br />Prefeitura Municipal de Santo André</div>
                        <img class="email-brasao" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png" alt="Prefeitura Municipal de Santo André" />
                        <div class="email-assinatura">Atenciosamente,<br /><strong>SIGA</strong><br />Sistema de Informações Geográficas Andreense</div>
                        <p style="color:#b43d2c;text-align:center"><strong>*** Favor não responder esse e-mail. ***</strong></p>
                        <h3>Modelo do PDF anexado</h3>
                        <div class="certificado-modelo">
                            <img src="data:image/png;base64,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" onerror="this.onerror=null;this.src='https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png'" alt="Prefeitura Municipal de Santo André" />
                            <h2>CERTIFICADO DE CONCLUSÃO</h2>
                            <p>Certificamos que <strong>[nome do aluno selecionado]</strong> concluiu o curso
                                <strong><asp:Label ID="lblCursoCertificado" runat="server" /></strong>.</p>
                            <p>Cada aluno receberá seu PDF individual com turma, aulas e carga horária.</p>
                            <div class="assinaturas"><span>Responsável pelo curso</span><span>Gerência de Geoinformação</span></div>
                        </div>
                        <p>As linhas de assinatura são campos do modelo, não assinaturas digitalizadas.
                            Confira o endereço de cada aluno antes de enviar.</p>
                        <div class="acoes">
                            <asp:Button ID="btnConfirmarCertificados" runat="server" Text="Confirmar e enviar" CssClass="botao" OnClick="btnConfirmarCertificados_Click" CausesValidation="false" />
                            <asp:Button ID="btnBaixarPreviaCertificados" runat="server" Text="Baixar PDF(s) sem enviar" CssClass="botao" OnClick="btnBaixarCertificados_Click" CausesValidation="false" />
                            <asp:Button ID="btnCancelarCertificados" runat="server" Text="Cancelar" CssClass="botao" OnClick="btnCancelarCertificados_Click" CausesValidation="false" />
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlErroAcao" runat="server" Visible="false" CssClass="sobreposicao" role="alertdialog" aria-modal="true" aria-label="Ação indisponível">
                    <div class="janela">
                        <div class="aviso-operacao-erro"><span class="icone-alerta" role="img" aria-label="Erro">⚠</span><strong>Ação indisponível.</strong><br /><asp:Label ID="lblErroAcao" runat="server" /></div>
                        <asp:Button ID="btnFecharErro" runat="server" CssClass="botao" Text="Entendi" OnClick="btnFecharErro_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>
            </div>
        </div>
        <script type="text/javascript">
        (function () {
            var campo = document.getElementById('<%= hfMarcados.ClientID %>');
            if (!campo) return;
            document.addEventListener('change', function (event) {
                var alvo = event.target || event.srcElement;
                if (!alvo || alvo.type !== 'checkbox') return;
                var linha = alvo;
                while (linha && (!linha.getAttribute || !linha.getAttribute('data-inscricao')))
                    linha = linha.parentNode;
                if (!linha) return;
                var id = linha.getAttribute('data-inscricao');
                if (!/^\d+$/.test(id)) return;
                var ids = campo.value ? campo.value.split(',').slice(1) : [];
                var indice = ids.indexOf(id);
                if (alvo.checked && indice < 0) ids.push(id);
                if (!alvo.checked && indice >= 0) ids.splice(indice, 1);
                campo.value = ',' + ids.join(',');
            });
        })();
        </script>
    </form>
</asp:Content>
