<%@ Page Title="Minha Area" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MinhaArea.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.MinhaArea" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <script type="text/javascript" src="../../../Includes/JavaScripts/mascara.js"></script>
    <%-- Reutiliza AreaNaveg, Titulo, Subtitulo, caixa_texto_menor, ComboBox e botao do portal.
         As abas usam o mesmo aspecto de Horizontal.aspx (btnCampos/btnCampos-ativo). --%>
    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/AreaRestrita/AdmSiga/Cursos/CursosSIGA.css") %>' />
    <style type="text/css">
        /* Layout semelhante às linhas col-20/col-75 de EduEquipamentos; classes do tema preservadas. */
        
        .minha-area .titulo-local, .minha-area .sub-local { text-align: center; }
        .minha-area .area-cpf { max-width: 700px; margin: 0 auto; }
        .minha-area .AreaNaveg { height: auto !important; min-height: 0 !important; box-sizing: border-box; padding: 18px; margin-bottom: 18px; }
        .minha-area .area-cpf, .minha-area .area-cadastro { background: #f4f4f4; }
        .minha-area .campos-grid { display: block; }
        .minha-area .campo { display: grid; grid-template-columns: 20% minmax(0,1fr); gap: 12px; align-items: start; margin: 12px 0; text-align: left; }
        .minha-area .campo label { font-weight: bold; padding-top: 16px; }
        .minha-area .campo .caixa_texto_menor, .minha-area .campo .ComboBox { max-width: 480px; width: 100%; box-sizing: border-box; }
        .minha-area .campo textarea.caixa_texto_menor { max-width: 680px; width: 100%; }
        .minha-area .campo input[readonly], .minha-area .campo textarea[readonly] { background: #eee; }
        .minha-area .area-unificada { padding: 0 18px 18px; }
        .minha-area .cabecalho-aluno { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 12px; padding: 18px 0 10px; }
        .minha-area .cabecalho-aluno h2 { margin: 0; }
        .minha-area .area-abas { display: flex; flex-wrap: wrap; gap: 4px; margin: 14px 0 0; }
        .minha-area .conteudo-aba { background: #f4f4f4; padding: 18px; height: auto !important; min-height: 0 !important; }
        .minha-area .lista-item { padding: 12px; margin: 12px 0; border: 1px solid #ddd; background: #fff; text-align: left; }
        .minha-area .lista-item h3 { margin: 0 0 8px; }
        .minha-area .lista-item p { margin: 5px 0; }
        .minha-area .acoes-grid { white-space: nowrap; }
        .minha-area .aviso-oferta-espera { display: block; margin-top: 6px; font-size: 13px;
            line-height: 1.3; color: #195b30; font-weight: bold; }
        .minha-area .acoes-grid .botao { margin: 2px; }
        .minha-area .mensagem { display: block; margin: 12px 0; padding: 10px; border-left: 4px solid #48a638; background: #f4f4f4; }
        .minha-area .erro { border-color: #b43d2c; }
        .minha-area .acoes { display: flex; flex-wrap: wrap; gap: 12px; margin: 16px 0; }
        .minha-area .ajuda { margin: 10px 0; }
        .minha-area .modal-fundo { position: fixed; inset: 0; z-index: 9999; background: rgba(0,0,0,.55);
            display: flex; justify-content: center; align-items: center; padding: 18px; box-sizing: border-box; }
        .minha-area .modal-conteudo { background: #fff; width: min(700px, 100%); max-height: 90vh;
            overflow-y: auto; padding: 22px; box-sizing: border-box; text-align: left; border-radius: 8px; }
        .minha-area .modal-conteudo h3 { margin-top: 0; }
        .minha-area .modal-conteudo li { margin: 6px 0; }
        @media(max-width:700px) { .minha-area .campo { grid-template-columns:1fr; gap:3px; } .minha-area .campo label { padding-top:0; } .minha-area .AreaNaveg, .minha-area .conteudo-aba { padding:14px; } }
        /* btnCampos não é global: estas três regras reproduzem Horizontal.aspx. */
        .minha-area .btnCampos { font-size:16px; font-weight:bold; background-color:#48a638; padding:16px;
            border-radius:10px 10px 0 0; border:none; box-sizing:border-box; height:48px; }
        .minha-area .btnCampos-ativo { background-color:#f4f4f4; font-size:16px; font-weight:bold; padding:13px;
            border-radius:10px 10px 0 0; height:48px; border:none; box-shadow:0 -2px 6px rgba(0,0,0,.08); }
        .minha-area .btnCampos:hover { background:#034426; color:white; cursor:pointer; }
    </style>
    <%-- Contrato de Validacao.DisparaMensagemErro: lbl + ID do campo em camposErro.
         Mesmo com ClientID prefixado pelo Web Forms, os IDs dos labels HTML são literais. --%>
    <script type="text/javascript">
        function destacarCampos(campos) {
            if (typeof campos === 'string') {
                try { campos = JSON.parse(campos); }
                catch (e) { return; }
            }
            if (!Array.isArray(campos)) return;
            campos.forEach(function (id) {
                var label = document.getElementById('lbl' + id);
                if (!label) return;
                label.style.color = 'red';
                if (label.textContent.indexOf('*') === -1) label.appendChild(document.createTextNode(' *'));
            });
        }

        function dispararSwal(mensagens, campos) {
            if (typeof Swal === 'undefined' || !Swal.fire) {
                destacarCampos(campos);
                return;
            }
            return Swal.fire({
                title: 'Atenção!', html: mensagens, icon: 'warning',
                didClose: function () { destacarCampos(campos); }
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align:left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuCursos.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align:right;">
                <uc:BotaoSair ID="BotaoSair1" runat="server" />
            </div>
        </div>
        <div class="minha-area cursos-siga-page">
            <h1 class="Titulo titulo-local">Minha &Aacute;rea</h1>
            <p class="Subtitulo sub-local">
                Seus dados e cursos em um s&oacute; lugar.
            </p>
            <asp:Panel ID="pnlIdentificacao" runat="server" CssClass="AreaNaveg area-cpf" DefaultButton="btnBuscar">
                <h2 class="Subtitulo">Vamos encontrar seu cadastro</h2>
                <p class="ajuda">
                    Informe seu CPF para continuar.
                </p>
                <div class="campo">
                    <label id="lbltxtCpf" for="<%= txtCpf.ClientID %>">
                        CPF
                    </label>
                    <asp:TextBox
                        ID="txtCpf"
                        runat="server"
                        CssClass="caixa_texto_menor"
                        Width="190px"
                        MaxLength="14"
                        onkeydown="formataCPF(this, event)"
                        placeholder="000.000.000-00"
                        autocomplete="off" />
                </div>
                <asp:Button
                    ID="btnBuscar"
                    runat="server"
                    Text="Continuar"
                    CssClass="botao"
                    OnClick="btnBuscar_Click"
                    CausesValidation="false" />
                <asp:Label ID="lblErro" runat="server" CssClass="mensagem erro" Visible="false" role="alert" />
            </asp:Panel>
            <asp:Panel ID="pnlCadastro" runat="server" CssClass="AreaNaveg area-cadastro" Visible="false">
                <h2 class="Subtitulo">Ainda n&atilde;o encontramos seu cadastro</h2>
                <p class="ajuda">
                    Preencha suas informa&ccedil;&otilde;es para criar um cadastro e escolher uma turma.
                </p>
                <div class="campos-grid">
                    <div class="campo">
                        <label id="lbltxtCpfNovo" for="<%= txtCpfNovo.ClientID %>">
                            CPF
                        </label>
                        <asp:TextBox ID="txtCpfNovo" runat="server" CssClass="caixa_texto_menor" Width="220px" onkeydown="formataCPF(this, event)" ReadOnly="true" />
                    </div>
                    <div class="campo">
                        <label id="lbltxtNomeNovo" for="<%= txtNomeNovo.ClientID %>">
                            Nome completo *
                        </label>
                        <asp:TextBox ID="txtNomeNovo" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" />
                    </div>
                    <div class="campo"  style="position:relative;">
                        <label id="lbltxtEmailNovo" for="<%= txtEmailNovo.ClientID %>">
                            E-mail *
                        </label>
                        <asp:TextBox ID="txtEmailNovo" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '150', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);" />
                        <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute; top:50px; left:220px;"></div>                    
                    </div>
                    <div class="campo">
                        <label id="lbltxtTelefoneNovo" for="<%= txtTelefoneNovo.ClientID %>">
                            Telefone
                        </label>
                        <asp:TextBox ID="txtTelefoneNovo" runat="server" CssClass="caixa_texto_menor" Width="100%" onkeydown="tratarExclusaoMascara(this, event)"
                     oninput="handleFormatarCel(this, event)" MaxLength="15" />
                    </div>
                    <div class="campo">
                        <label id="lblddlSecretaria" for="<%= ddlSecretaria.ClientID %>">
                            Secretaria
                        </label>
                        <asp:DropDownList
                            ID="ddlSecretaria"
                            runat="server"
                            CssClass="ComboBox"
                            Width="100%"
                            DataValueField="COD"
                            DataTextField="DSC" />
                    </div>
                    <div class="campo">
                        <label id="lbltxtAreaNovo" for="<%= txtAreaNovo.ClientID %>">
                            &Aacute;rea
                        </label>
                        <asp:TextBox ID="txtAreaNovo" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="100" />
                    </div>
                    <div class="campo">
                        <label id="lblddlNivelGeo" for="<%= ddlNivelGeo.ClientID %>">
                            N&iacute;vel de geoprocessamento
                        </label>
                        <asp:DropDownList
                            ID="ddlNivelGeo"
                            runat="server"
                            CssClass="ComboBox"
                            Width="100%"
                            DataValueField="COD"
                            DataTextField="DSC" />
                    </div>
                    <div class="campo">
                        <label id="lblddlNivelQgis" for="<%= ddlNivelQgis.ClientID %>">
                            N&iacute;vel de QGIS
                        </label>
                        <asp:DropDownList
                            ID="ddlNivelQgis"
                            runat="server"
                            CssClass="ComboBox"
                            Width="100%"
                            DataValueField="COD"
                            DataTextField="DSC" />
                    </div>
                </div>
                <asp:Label ID="lblCadastroErro" runat="server" CssClass="mensagem erro" Visible="false" role="alert" />
                <div class="acoes">
                    <asp:Button
                        ID="btnCadastrar"
                        runat="server"
                        Text="Criar cadastro"
                        CssClass="botao"
                        OnClick="btnCadastrar_Click"
                        CausesValidation="false" />
                    <asp:Button
                        ID="btnVoltarCpf"
                        runat="server"
                        Text="Trocar CPF"
                        CssClass="botao"
                        OnClick="btnTrocar_Click"
                        CausesValidation="false" />
                </div>
            </asp:Panel>
            <asp:Panel ID="pnlArea" runat="server" CssClass="AreaNaveg area-unificada" Visible="false">
                <div class="cabecalho-aluno">
                    <h2 class="Subtitulo">
                        Bem-vindo(a),
                        <asp:Label ID="lblBoasVindas" runat="server" />
                        !
                    </h2>
                    <asp:Button
                        ID="btnTrocar"
                        runat="server"
                        Text="Consultar outro CPF"
                        CssClass="botao"
                        OnClick="btnTrocar_Click"
                        CausesValidation="false" />
                </div>
                <asp:Label ID="lblAviso" runat="server" CssClass="mensagem" Visible="false" role="status" />
                <%-- Padrão visual das abas em Horizontal.aspx. Conteúdo ativo decidido no servidor. --%>
                <div class="area-abas" role="group" aria-label="Se&ccedil;&otilde;es da Minha &Aacute;rea">
                    <asp:Button
                        ID="btnDados"
                        runat="server"
                        Text="Meus dados"
                        CssClass="btnCampos"
                        OnClick="btnDados_Click"
                        CausesValidation="false" />
                    <asp:Button
                        ID="btnCursos"
                        runat="server"
                        Text="Cursos"
                        CssClass="btnCampos"
                        OnClick="btnCursos_Click"
                        CausesValidation="false" />
                </div>

                <asp:Panel ID="pnlDados" runat="server" CssClass="conteudo-aba">
                    <h2 class="Subtitulo">Minhas informa&ccedil;&otilde;es</h2>
                    <p class="ajuda">Confira seus dados. O CPF não pode ser alterado nesta tela.</p>
                    <asp:Label ID="lblRiscoEdicao" runat="server" CssClass="mensagem erro" Visible="false"
                        Text="Atenção: a consulta por CPF não confirma a identidade. Não edite dados de outra pessoa."
                        role="alert" />
                    <div class="campos-grid">
                        <div class="campo">
                            <label id="lbltxtNome" for="<%= txtNome.ClientID %>">
                                Nome
                            </label>
                            <asp:TextBox ID="txtNome" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" ReadOnly="true" />
                        </div>
                        <div class="campo">
                            <label id="lbltxtCpfCadastro" for="<%= txtCpfCadastro.ClientID %>">
                                CPF
                            </label>
                            <asp:TextBox ID="txtCpfCadastro" runat="server" CssClass="caixa_texto_menor" Width="100%" onkeydown="formataCPF(this, event)" ReadOnly="true" />
                        </div>
                        <div class="campo">
                            <label id="lbltxtEmail" for="<%= txtEmail.ClientID %>">
                                E-mail
                            </label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="150" oninput="handleKeyDownEmail(this, 'MultiLine', '150', event)" ReadOnly="true" />
                        </div>
                        <div class="campo">
                            <label id="lbltxtTelefone" for="<%= txtTelefone.ClientID %>">
                                Telefone
                            </label>
                            <asp:TextBox ID="txtTelefone" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="15" onkeydown="tratarExclusaoMascara(this, event)"
                             oninput="handleFormatarCel(this, event)" ReadOnly="true" />
                        </div>
                        <div class="campo">
                            <label id="lblddlSecretariaPerfil" for="<%= ddlSecretariaPerfil.Visible ? ddlSecretariaPerfil.ClientID : txtSecretaria.ClientID %>">
                                Secretaria
                            </label>
                            <asp:TextBox ID="txtSecretaria" runat="server" CssClass="caixa_texto_menor" Width="100%" ReadOnly="true" />
                            <asp:DropDownList ID="ddlSecretariaPerfil" runat="server" CssClass="ComboBox"
                                Width="100%" Visible="false" DataValueField="COD" DataTextField="DSC" />
                        </div>
                        <div class="campo">
                            <label id="lbltxtArea" for="<%= txtArea.ClientID %>">
                                &Aacute;rea
                            </label>
                            <asp:TextBox ID="txtArea" runat="server" CssClass="caixa_texto_menor" Width="100%" MaxLength="100" ReadOnly="true" />
                        </div>
                        <div class="campo">
                            <label id="lblddlNivelGeoPerfil" for="<%= ddlNivelGeoPerfil.Visible ? ddlNivelGeoPerfil.ClientID : txtNivelGeo.ClientID %>">
                                Geoprocessamento
                            </label>
                            <asp:TextBox ID="txtNivelGeo" runat="server" CssClass="caixa_texto_menor" Width="100%" ReadOnly="true" />
                            <asp:DropDownList ID="ddlNivelGeoPerfil" runat="server" CssClass="ComboBox"
                                Width="100%" Visible="false" DataValueField="COD" DataTextField="DSC" />
                        </div>
                        <div class="campo">
                            <label id="lblddlNivelQgisPerfil" for="<%= ddlNivelQgisPerfil.Visible ? ddlNivelQgisPerfil.ClientID : txtNivelQgis.ClientID %>">
                                QGIS
                            </label>
                            <asp:TextBox ID="txtNivelQgis" runat="server" CssClass="caixa_texto_menor" Width="100%" ReadOnly="true" />
                            <asp:DropDownList ID="ddlNivelQgisPerfil" runat="server" CssClass="ComboBox"
                                Width="100%" Visible="false" DataValueField="COD" DataTextField="DSC" />
                        </div>
                        <div class="campo largura-total">
                            <label id="lbltxtObservacoes" for="<%= txtObservacoes.ClientID %>">
                                Observa&ccedil;&otilde;es
                            </label>
                            <asp:TextBox
                                ID="txtObservacoes"
                                runat="server"
                                CssClass="caixa_texto_menor"
                                Width="100%"
                                ReadOnly="true"
                                TextMode="MultiLine"
                                Rows="3" />
                        </div>
                    </div>
                    <div class="acoes">
                        <asp:Button ID="btnEditarDados" runat="server" Text="Editar" CssClass="botao"
                            OnClick="btnEditarDados_Click" CausesValidation="false" />
                        <asp:Button ID="btnSalvarDados" runat="server" Text="Salvar" CssClass="botao"
                            OnClick="btnSalvarDados_Click" CausesValidation="false" Visible="false" />
                        <asp:Button ID="btnCancelarDados" runat="server" Text="Cancelar" CssClass="botao"
                            OnClick="btnCancelarDados_Click" CausesValidation="false" Visible="false"
                            OnClientClick="return confirm('Descartar as alterações não salvas?');" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlCursos" runat="server" CssClass="conteudo-aba" Visible="false">
                    <div class="scroll">
                        <table class="display DtaGrid DtaGridTable no-buttons" style="width:100%">
                            <thead><tr>
                                <th scope="col">Curso</th>
                                <th scope="col">Status</th>
                                <th scope="col">Turma / formato</th>
                                <th scope="col">Data da inscrição</th>
                                <th scope="col">Primeira aula</th>
                                <th scope="col">Data final do curso</th>
                                <th scope="col">Ações</th>
                            </tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptCursos" runat="server" OnItemCommand="rptCursos_ItemCommand">
                                    <ItemTemplate><tr>
                                        <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("NOM_CURSO"))) %></td>
                                        <td><%# System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("DSC_STATUS_PORTAL"))) %><%# System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Curso Iniciado" && System.Convert.ToString(Eval("ID_ESPERA")) == "" ? " (Inscreva-se na Lista de Espera)" : "" %></td>
                                        <td><%# System.Convert.ToString(Eval("ID_TURMA_EXIBICAO")) == ""
                                                    ? (System.Convert.ToString(Eval("ID_ESPERA")) != ""
                                                        ? (System.Convert.ToString(Eval("IND_OFERTA_NA_ESPERA")) == "S" &&
                                                           System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Lista de Espera"
                                                            ? "" : "Sem Turma (Você já está na Lista de Espera)")
                                                        : System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Turma Cancelada"
                                                            ? "Sem Turma (Turma anterior cancelada; entre na Lista de Espera)"
                                                            : "Sem Turma (Inscreva-se na Lista de Espera)")
                                                    : System.Web.HttpUtility.HtmlEncode(System.Convert.ToString(Eval("ID_TURMA_EXIBICAO")) + " / " + System.Convert.ToString(Eval("DSC_FORMATO")) +
                                                        " · " + System.Convert.ToString(Eval("DSC_SITUACAO_TURMA"))) %>
                                            <asp:Label ID="lblOfertaNaEspera" runat="server" CssClass="aviso-oferta-espera"
                                                Text="Há turma com vaga para este curso. Para conferir as datas e se inscrever, saia da lista de espera. Se as datas não forem convenientes, permaneça na lista. O aviso não reserva vaga."
                                                Visible='<%# System.Convert.ToString(Eval("IND_OFERTA_NA_ESPERA")) == "S" && System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Lista de Espera" %>' />
                                        </td>
                                        <td><%# Eval("DTA_INSCRICAO", "{0:dd/MM/yyyy HH:mm}") %></td>
                                        <td><%# Eval("PRIMEIRA_AULA", "{0:dd/MM/yyyy HH:mm}") %></td>
                                        <td><%# Eval("ULTIMA_AULA", "{0:dd/MM/yyyy HH:mm}") %></td>
                                        <td class="acoes-grid">
                                            <asp:Button ID="btnInscrever" runat="server" CssClass="botao" Text="Inscrever-se"
                                                CommandName="inscrever" CommandArgument='<%# Eval("ID_TURMA") %>'
                                                Visible='<%# System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Disponível" && System.Convert.ToString(Eval("ID_TURMA")) != "" && System.Convert.ToString(Eval("IND_MATRICULADO")) == "N" %>' CausesValidation="false" />
                                            <asp:Button ID="btnAcompanhar" runat="server" CssClass="botao" Text="Acompanhar"
                                                CommandName="acompanhar" CommandArgument='<%# Eval("ID_INSCRICAO_ATIVA") %>'
                                                Visible='<%# System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Inscrito" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Em andamento" %>' CausesValidation="false" />
                                            <asp:Button ID="btnCancelarInscricao" runat="server" CssClass="botao" Text="Cancelar inscrição"
                                                CommandName="cancelarInscricao" CommandArgument='<%# Eval("ID_INSCRICAO_ATIVA") %>'
                                                Visible='<%# System.Convert.ToString(Eval("ID_INSCRICAO_ATIVA")) != "" && (System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Inscrito" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Em andamento") %>'
                                                OnClientClick="return confirm('Cancelar sua inscrição? O histórico será preservado. Se a turma ainda não tiver começado e houver vaga, você poderá se inscrever novamente. Não entrará automaticamente na lista de espera.');" CausesValidation="false" />
                                            <asp:Button ID="btnCertificado" runat="server" CssClass="botao" Text="Certificado"
                                                CommandName="certificado" CommandArgument='<%# Eval("ID_CERTIFICADO") %>'
                                                Visible='<%# System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Finalizado" && System.Convert.ToString(Eval("IND_CERTIFICADO_DISPONIVEL")) == "S" %>' CausesValidation="false" />
                                            <asp:Button ID="btnAvaliarCurso" runat="server" CssClass="botao"
                                                Text='<%# System.Convert.ToString(Eval("IND_AVALIADO")) == "S" ? "Ver avaliação" : "Avaliar curso" %>'
                                                CommandName="avaliar" CommandArgument='<%# Eval("ID_CERTIFICADO") %>'
                                                Visible='<%# System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Finalizado" && System.Convert.ToString(Eval("IND_CERTIFICADO_DISPONIVEL")) == "S" %>' CausesValidation="false" />
                                            <asp:Button ID="btnEntrarEspera" runat="server" CssClass="botao" Text="Entrar na lista"
                                                CommandName="entrar" CommandArgument='<%# Eval("ID_CURSO") %>'
                                                Visible='<%# (System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Lista de Espera" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Curso Iniciado" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Cancelado" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Turma Cancelada" || System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) == "Disponível") && System.Convert.ToString(Eval("ID_ESPERA")) == "" && System.Convert.ToString(Eval("IND_MATRICULADO")) == "N" %>' CausesValidation="false" />
                                            <asp:Button ID="btnSairEspera" runat="server" CssClass="botao" Text="Sair da lista"
                                                CommandName="sair" CommandArgument='<%# Eval("ID_ESPERA") %>'
                                                Visible='<%# System.Convert.ToString(Eval("ID_ESPERA")) != "" && System.Convert.ToString(Eval("IND_MATRICULADO")) == "N" && System.Convert.ToString(Eval("DSC_STATUS_PORTAL")) != "Finalizado" %>'
                                                OnClientClick="return confirm('Sair desta lista?');" CausesValidation="false" />
                                        </td>
                                    </tr></ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                    <asp:Panel ID="pnlAcompanhar" runat="server" CssClass="modal-fundo" Visible="false"
                        role="dialog" aria-modal="true" aria-label="Detalhes da matrícula">
                        <div class="modal-conteudo">
                            <h3><asp:Label ID="lblAcompanharTitulo" runat="server" /></h3>
                            <p><strong>Situação: </strong><asp:Label ID="lblAcompanharStatus" runat="server" /></p>
                            <p><strong>Descrição: </strong><asp:Label ID="lblAcompanharDescricao" runat="server" /></p>
                            <p><strong><asp:Label ID="lblRotuloTurma" runat="server" Text="Sua turma" />: </strong><asp:Label ID="lblAcompanharTurma" runat="server" /></p>
                            <p><strong><asp:Label ID="lblRotuloData" runat="server" Text="Data da sua inscrição" />: </strong><asp:Label ID="lblAcompanharData" runat="server" /></p>
                            <h4>Aulas desta turma</h4>
                            <asp:Repeater ID="rptAulasMinhaTurma" runat="server">
                                <HeaderTemplate><ol></HeaderTemplate>
                                <ItemTemplate><li><%# Eval("HORA_INICIO", "{0:dd/MM/yyyy HH:mm}") %> a <%# Eval("HORA_FIM", "{0:dd/MM/yyyy HH:mm}") %></li></ItemTemplate>
                                <FooterTemplate></ol></FooterTemplate>
                            </asp:Repeater>
                            <asp:Label ID="lblAvisoPreInscricao" runat="server" Visible="false" CssClass="mensagem"
                                Text="Confira as informações antes de confirmar. A vaga será verificada novamente ao confirmar a inscrição." />
                            <div class="acoes">
                                <asp:Button ID="btnConfirmarInscricao" runat="server" CssClass="botao" Visible="false"
                                    Text="Confirmar inscrição" OnClick="btnConfirmarInscricao_Click" CausesValidation="false" />
                                <asp:Button ID="btnCancelarPreInscricao" runat="server" CssClass="botao" Visible="false"
                                    Text="Cancelar" OnClick="btnCancelarPreInscricao_Click" CausesValidation="false" />
                                <asp:Button ID="btnFecharAcompanhar" runat="server" CssClass="botao"
                                    Text="Fechar" OnClick="btnFecharAcompanhar_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAvaliacao" runat="server" CssClass="modal-fundo" Visible="false"
                        role="dialog" aria-modal="true" aria-label="Avaliação do curso">
                        <div class="modal-conteudo">
                            <h3>Avaliação do curso: <asp:Label ID="lblAvaliacaoCurso" runat="server" /></h3>
                            <p>Uma nota de 1 a 5 e um comentário. Após confirmar, não é possível editar a avaliação.</p>
                            <asp:Label ID="lblErroAvaliacao" runat="server" CssClass="mensagem erro" Visible="false" role="alert" />
                            <asp:Label ID="lblDataAvaliacao" runat="server" Visible="false" CssClass="mensagem" />
                            <div class="campo">
                                <label for="<%= ddlNotaAvaliacao.ClientID %>">Nota (de 1 a 5)</label>
                                <asp:DropDownList ID="ddlNotaAvaliacao" runat="server" CssClass="ComboBox">
                                    <asp:ListItem Text="Selecione" Value="" /><asp:ListItem Text="1 / 5" Value="1" />
                                    <asp:ListItem Text="2 / 5" Value="2" /><asp:ListItem Text="3 / 5" Value="3" />
                                    <asp:ListItem Text="4 / 5" Value="4" /><asp:ListItem Text="5 / 5" Value="5" />
                                </asp:DropDownList>
                            </div>
                            <div class="campo">
                                <label for="<%= txtAvaliacao.ClientID %>">Seu comentário</label>
                                <asp:TextBox ID="txtAvaliacao" runat="server" CssClass="caixa_texto_menor"
                                    TextMode="MultiLine" Rows="7" Width="100%" MaxLength="2000" />
                            </div>
                            <div class="acoes">
                                <asp:Button ID="btnEnviarAvaliacao" runat="server" Text="Confirmar avaliação" CssClass="botao"
                                    OnClick="btnEnviarAvaliacao_Click" CausesValidation="false" />
                                <asp:Button ID="btnFecharAvaliacao" runat="server" Text="Fechar" CssClass="botao"
                                    OnClick="btnFecharAvaliacao_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>

            </asp:Panel>
        </div>
    </form>
    <script>

        document.addEventListener("DOMContentLoaded", function (evt) {
            var tel = document.getElementById('<%= txtTelefone.ClientID %>');
            if (tel != null && tel != "") {                
                andleFormatarCel(tel, evt);
            }
        })

        function handleFormatarCel(campo, evt) {
            var tamanho = campo.value.replace(/\D/g, "").length;

            if (tamanho > 10) {
                console.log('cel');
                formataCelular(campo, evt);
            }
            else {
                console.log('tel');
                formataApenasTelefone(campo, evt);
            }
        }

        function tratarExclusaoMascara(campo, evt) {
            if (evt.key !== "Backspace" && evt.key !== "Delete")
                return;

            var inicio = campo.selectionStart;
            var fim = campo.selectionEnd;
            var valor = campo.value;

            // Backspace sobre caractere de máscara
            if (evt.key === "Backspace" && inicio === fim && inicio > 0) {
                if (/\D/.test(valor[inicio - 1])) {
                    evt.preventDefault();

                    var posicao = inicio - 1;

                    while (posicao > 0 && /\D/.test(valor[posicao - 1])) {
                        posicao--;
                    }

                    if (posicao > 0) {
                        campo.setRangeText("", posicao - 1, inicio, "start");
                    }

                    handleFormatarCel(campo, evt);
                }
            }
        }
    </script>
</asp:Content>
