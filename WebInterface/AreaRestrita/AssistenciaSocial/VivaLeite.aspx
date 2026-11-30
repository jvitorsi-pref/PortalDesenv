<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="VivaLeite.aspx.cs" Inherits="WebInterface.AreaRestrita.AssistenciaSocial.VivaLeite" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .EnderecoAproximado {
            display: block;
            margin-top: 8px;
            padding: 8px 12px;
            background: #f0f7ee;
            border-left: 3px solid #4a7c2f;
            border-radius: 3px;
            text-align: left;
            color: #333;
            font-size: 0.9em;
        }
    </style>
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
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>

                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3"
                                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Equipamento (Alt + A)" />
                        </div>
                        <div class="col-100" style="text-align: right;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Excluir -->
                                        <th>Entidade</th>
                                        <th>Endereço</th>
                                        <th>COMSEA</th>
                                        <th>Telefone</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                                <td><%# Eval("NOM_ENTIDADE") %></td>
                                                <td><%# Eval("ENDERECO") %></td>
                                                <td><%# FormataComsea(Eval("COMSEA")) %></td>
                                                <td><%# Eval("NUM_TELEFONE") %></td>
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

                    <%-- BOTÃO DE EXCLUSÃO DIRETA DA LISTAGEM --%>
                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                            <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome da Entidade:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomEntidade" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254" placeholder="Digite o Nome da Entidade" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Responsável:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomResponsavel" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254" placeholder="Digite o Nome do Responsável" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20"  style="text-align: left;font-weight: bold;padding-top: 30px;">Telefone(s):</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtTelefone" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" TextMode="MultiLine" placeholder="(00) 00000-0000" TabIndex="3" MaxLength="50" oninput="formataTelefoneVivaLeite(this)" onkeydown="telefoneBackspaceVivaLeite(this,event)"></asp:TextBox>
                            <div style="font-size: 12px; color: #555; line-height: 1.35; margin-top: 4px; max-width: 300px;">Digite DDD e número: (11) 4455-5577 (fixo) ou (11) 94455-5577 (celular). O próximo telefone começa sozinho. Digite 'R' para ramal e '/' para separar telefones.</div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">COMSEA?</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:DropDownList ID="ddlComsea" runat="server" CssClass="ComboBox" Width="300px" TabIndex="4">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Total Beneficiário:</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:TextBox ID="txtTotalBeneficiario" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Somente Nº"
                                    onkeyup="formataInteiro(this,event)" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="6" AutoPostBack="true" onchange="mostrarLoading()"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Somente Nº"
                                    onkeyup="formataInteiro(this,event)" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro do Equipamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="8">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="9" oninput="formataCoordenadas(this,event);" Text="-23,"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="10" oninput="formataCoordenadas(this,event);" Text="-46,"></asp:TextBox>
                            </div>

                            <%-- CEP DIGITAL --%>
                            <div id="divPlusCode">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cep Digital:</div>
                                <div class="col-60" style="text-align: left;">
                                    <input type="text" id="txtPlusCode" class="caixa_texto_menor" style="width: 200px;" maxlength="60"
                                        placeholder="Ex.: 588M8FW7+Q4 ou 8FW7+Q4" autocomplete="off"
                                        onkeypress="if (event.key === 'Enter') { converterPlusCode(); return false; }" />
                                    <input type="button" class="botao" value="Converter" onclick="converterPlusCode();" style="margin-left: 6px;" />
                                    <div id="lblPlusCode" style="font-size: 0.9em; margin-top: 4px; min-height: 1.2em;"></div>
                                </div>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                            <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                    CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>
                    </div>

                    <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Fechar Mapa" Width="120px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Ação" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    </div>

                    <div id="modalMapa" class="modal">
                        <div class="modal-content">
                            <span class="modal-close" onclick="closeModal()">×</span>
                            <div class="modal-header" id="modalMapaHeader">
                                <label id="tituloModalMapa" style="font-size: 14px;">Clique no local desejado</label>
                            </div>
                            <div class="col-100" style="text-align: center; font-weight: bold;">
                                <iframe id="mapaClique" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Clica_Lat_Long.aspx"
                                    style="border: none; width: 100%; min-height: 600px;"></iframe>
                                <br />
                                <br />
                                <asp:Button ID="btnOkCliqueMapa" runat="server" CssClass="botao" Text="Ok" Width="100px"
                                    CausesValidation="False" onkeypress="javascript:return handleEnter(this, event);" OnClick="btnOkMapa_Click" />
                                <asp:Button ID="btnVerCliqueMapa" runat="server" Text="" Style="display: none;" CausesValidation="False" OnClick="btnCliqueMapa_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        <script src="<%= ResolveUrl("~/Includes/Plus_Code/openlocationcode.js") %>"></script>
        <script src="<%= ResolveUrl("~/Includes/Plus_Code/plus_code_form.js") %>"></script>
        <script>
            PlusCodeForm.configurar({
                modo: 'B',   
                latId: '<%= txtLatitude.ClientID %>',
                lngId: '<%= txtLongitude.ClientID %>',
                hdfSelecaoId: '<%= hdfSelecao.ClientID %>',
                btnOkId: '<%= btnOkCliqueMapa.ClientID %>',
                esconderSe: function () { return !document.getElementById('<%= btnAlertRadio.ClientID %>'); }
            });
        </script>
        
        <script>
            // Ouvinte de mensagens (adicionado apenas uma vez)
            (function () {
                var _mapaListenerAdded = false;
                if (!_mapaListenerAdded) {
                    _mapaListenerAdded = true;
                    window.addEventListener("message", function (event) {
                        if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                        // Verifica se os dados enviados contêm lat e lon
                        if (event.data && event.data.lat && event.data.lon) {
                            var latField = document.getElementById('<%= txtLatitude.ClientID %>');
                            var lonField = document.getElementById('<%= txtLongitude.ClientID %>');
                            var selField = document.getElementById('<%= hdfSelecao.ClientID %>');
                            if (latField) latField.value = event.data.lat;
                            if (lonField) lonField.value = event.data.lon;
                            // Força tipo de geometria para LatLong quando vem do clique no mapa
                            if (selField) selField.value = 'LatLong';
                        }
                    }, false);
                }
            })();
        </script>

            <script>
                // Máscara de telefone(s): DDD + 8 dígitos (fixo) ou 9 dígitos (celular), vários separados por " / ", ramal com "R".
                //   fixo : (11) 4455-5577     celular : (11) 94455-5577     ramal : (11) 4455-5577 R123
                // Regras: número que começa com 9 aceita até 9 dígitos; os demais fecham com 8 e o próximo telefone começa sozinho.
                // Um número de 8 dígitos começando com 9 é aceito: basta digitar "/" para iniciar o próximo.
                function fmtUmTelefoneVivaLeite(t) {
                    var d = t.digitos;
                    var r = '';
                    if (d.length > 0) {
                        r = '(' + d.substring(0, 2);
                        if (d.length >= 3) r += ') ' + d.substring(2);
                        if (d.length > 6) {
                            var num = d.substring(2);
                            var corte = (num.length === 9) ? 5 : 4; // hífen após o 5º dígito se tiver 9, senão após o 4º
                            r = '(' + d.substring(0, 2) + ') ' + num.substring(0, corte) + '-' + num.substring(corte);
                        }
                    }
                    if (t.ramal !== null) r += ' R' + t.ramal;
                    return r;
                }

                function formataTelefoneVivaLeite(campo) {
                    var fones = [{ digitos: '', ramal: null }];
                    var txt = campo.value;
                    for (var i = 0; i < txt.length; i++) {
                        var c = txt.charAt(i), atual = fones[fones.length - 1];
                        if (c >= '0' && c <= '9') {
                            if (atual.ramal !== null) {                       // digitando o ramal (até 6 dígitos)
                                if (atual.ramal.length < 6) atual.ramal += c;
                            } else {
                                var max = (atual.digitos.length >= 3 && atual.digitos.charAt(2) === '9') ? 11 : 10;
                                if (atual.digitos.length < max) atual.digitos += c;
                                else fones.push({ digitos: c, ramal: null });   // telefone completo: o próximo começa sozinho
                            }
                        } else if (c === 'r' || c === 'R') {
                            if (atual.digitos.length >= 10 && atual.ramal === null) atual.ramal = '';
                        } else if (c === '/') {
                            if (atual.digitos.length > 0) fones.push({ digitos: '', ramal: null });
                        }
                        // demais caracteres (espaço, parênteses, hífen, Enter) são descartados e recolocados pela máscara
                    }
                    campo.value = fones.map(fmtUmTelefoneVivaLeite).join(' / ').substring(0, 50);
                }

                // Backspace no fim do campo: apaga o último dígito/R (ou o separador " / "), senão a máscara recoloca o "-" e o campo "trava"
                function telefoneBackspaceVivaLeite(campo, e) {
                    if (e.key !== 'Backspace') return;
                    if (campo.selectionStart !== campo.selectionEnd || campo.selectionStart !== campo.value.length) return;
                    e.preventDefault();
                    var v = campo.value;
                    if (/ \/ $/.test(v)) v = v.slice(0, -3);
                    else {
                        v = v.replace(/[^0-9Rr]+$/, '');
                        v = v.substring(0, v.length - 1);
                    }
                    campo.value = v;
                    formataTelefoneVivaLeite(campo);
                }

                // Formata o valor já gravado ao abrir o registro para edição
                var campoTelVivaLeite = document.getElementById('<%= txtTelefone.ClientID %>');
                if (campoTelVivaLeite) formataTelefoneVivaLeite(campoTelVivaLeite);
            </script>

        </div>
    </form>
</asp:Content>