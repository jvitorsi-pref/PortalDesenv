<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="EscolaOuro.aspx.cs" Inherits="WebInterface.AreaRestrita.FundoSocial.EscolaOuro" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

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
                <uc:BotaoSair ID="BotaoSair1" runat="server" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row">
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                    </h2>

                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3"
                                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Equipamento (Alt + A)" />
                        </div>
                        <div class="col-100" style="text-align: right;">
                            <%---Datatable iniciar---%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Desativar / Reativar -->
                                        <th>Local</th>
                                        <th>Endereço</th>
                                        <th>Telefone</th>
                                        <th class="no-sort">Ativo?</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <%-- O data-action e SEMPRE 'excluir' (o JS global do SIGA usa esse valor para
                                                     acionar o btnTabelaDados1). O que muda e o icone/titulo: Desativar quando o
                                                     registro esta ativo e Reativar quando esta inativo. --%>
                                                <td>
                                                    <%# Convert.ToString(Eval("IND_ATIVO")).Trim() == "S" || Convert.ToString(Eval("IND_ATIVO")).Trim() == "1"
                                                        ? "<img src='../../Includes/Icones/ico_Desativar.png' class='action-icon' data-action='excluir' title='Desativar' style='cursor: pointer;' />"
                                                        : "<img src='../../Includes/Icones/ico_Aprovado.png' class='action-icon' data-action='excluir' title='Reativar' style='cursor: pointer;' />" %>
                                                </td>
                                                <td><%# Eval("DSC_LOCAL") %></td>
                                                <td><%# Eval("ENDERECO") %></td>
                                                <td><%# Eval("NUM_TELEFONE") %></td>
                                                <td style="text-align: center;">
                                                    <asp:Image ID="imgStatus" runat="server" />
                                                </td>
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

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <!-- AJUSTE: label no padrão "lbl + id do campo" para a validação destacar em vermelho -->
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtDscLocal" for="txtDscLocal">Descrição do Local:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscLocal" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" MaxLength="1000" TextMode="MultiLine" placeholder="Digite a descrição do local" TabIndex="1"></asp:TextBox>
                        </div>
                        
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtDscInformacoes" for="txtDscInformacoes">Informações:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscInformacoes" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" MaxLength="1000" TextMode="MultiLine" placeholder="Digite as informações" TabIndex="2"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtNumTelefone" for="txtNumTelefone">Número de Telefone:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNumTelefone" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" TextMode="MultiLine" placeholder="Digite o(s) número(s) de telefone(s)" TabIndex="3" onkeydown="return formataTelefones(this, 998, event);" onfocus="mostrarTooltip(this, `Digite ';' para outro número. Digite 'R' para ramal`, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtDscEmail" for="txtDscEmail">E-mail(s) Para Contato:</label></div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscEmail" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" MaxLength="150" TextMode="MultiLine" placeholder="Digite o(s) e-mail(s)" TabIndex="4" onkeydown="return handleKeyDownEmail(this, 'MultiLine', '150', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'MultiLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtNomLog" for="txtNomLog">Nome do Logradouro:</label></div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="6" AutoPostBack="true" onchange="mostrarLoading()"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtNumLog" for="txtNumLog">Número do Logradouro:</label></div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Somente Nº"
                                onkeyup="formataInteiro(this,event)" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lblddlBairro" for="ddlBairro">Bairro do Equipamento:</label></div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                                DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="8">
                            </asp:DropDownList>
                        </div>

                        <%-- ATIVO: visivel apenas na edicao (no "Novo registro" fica oculto e grava "S") --%>
                        <div id="divAtivo" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lblddlAtivo" for="ddlAtivo">Ativo?</label></div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtivo" runat="server" CssClass="ComboBox" Width="300px" TabIndex="12"
                                    OnSelectedIndexChanged="ddlAtivo_SelectedIndexChanged" AutoPostBack="true"
                                    onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtLatitude" for="txtLatitude">Latitude:</label></div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="9" oninput="formataCoordenadas(this,event);" Text="-23,"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;"><label id="lbltxtLongitude" for="txtLongitude">Longitude:</label></div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="10" oninput="formataCoordenadas(this,event);" Text="-46,"></asp:TextBox>
                        </div>
                    
                        <div id="divPlusCode">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cep Digital:</div>
                            <div class="col-60" style="text-align: left;">
                                <input type="text" id="txtPlusCode" class="caixa_texto_restrita" style="width: 200px;" maxlength="60"
                                    placeholder="Ex.: 588M8FW7+Q4 ou 8FW7+Q4" autocomplete="off"
                                    onkeypress="if (event.key === 'Enter') { converterPlusCode(); return false; }" />
                                <input type="button" class="botao" value="Converter" onclick="converterPlusCode();" style="margin-left: 6px;" />
                                <div id="lblPlusCode" style="font-size: 0.9em; margin-top: 4px; min-height: 1.2em;"></div>
                            </div>
                        </div>
</div>

                    <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                        <%-- AJUSTE: o iframe tem runat="server" e o ASP.NET NÃO avalia expressões inline
                             dentro de atributos de controles de servidor — o src era enviado literalmente
                             ao sigamapa e o mapa abria sempre na posição padrão. O endereço agora é
                             montado no code-behind (EscolaOuro_PreRender / MontarUrlMapa). --%>
                        <iframe id="ifrmMapa" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php?lat=<%= latitude %>&long=<%= longitude %>"
                                    style="border: none; width: 100%; min-height: 400px;"></iframe>

                        <asp:Label ID="lblEnderecoAproximado" runat="server" Visible="false"
                            style="display: block; margin-top: 8px; padding: 8px 12px; background: #f0f7ee; border-left: 3px solid #4a7c2f; color: #333; font-size: 0.9em;"></asp:Label>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (!result || !result.value) { return; }
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfCliqueMapa').value = ''; document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'CliqueMapa'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />

                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        <!-- AJUSTE: marcado com "1" pelo postMessage do iframe quando o usuário clica no mapa do modal -->
                        <asp:HiddenField ID="hdfCliqueMapa" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                    <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                        CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                </div>

                <%-- BOTOES DE ACAO DIRETA DA LISTAGEM (Desativar / Reativar).
                     Ficam fora do divEditar para renderizarem sempre no DOM do navegador. --%>
                <asp:Button ID="btnDesativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnDesativar_Click" />
                <asp:Button ID="btnReativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnReativar_Click" />
                <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                <div id="modalMapa" class="modal">
                    <div class="modal-content">
                        <span class="modal-close" onclick="closeModal()">×</span>
                        <div class="modal-header" id="modalMapaHeader">
                            <label id="tituloModalMapa" style="font-size: 14px;">Clique no local desejado</label>
                        </div>
                        <div class="col-100" style="text-align: center; font-weight: bold;">
                            <iframe id="mapaClique" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Clica_Lat_Long.php"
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
                
            <script>
                // AJUSTE: abre o modal do mapa de clique (o .cs chama abrirModalMapaClique())
                function abrirModalMapaClique() {

                    if (typeof openModal === 'function') { openModal(); return; }

                    var modal = document.getElementById('modalMapa');

                    if (modal) { modal.style.display = 'block'; }

                }
            </script>

            <script>
                // CORRIGIDO: Ouvinte de mensagens do iframe de clique no mapa.
                // Atualiza os campos de latitude e longitude com as coordenadas selecionadas
                // e garante que hdfSelecao esteja como 'LatLong' para o processamento no servidor.
                (function () {
                    var _mapaListenerAdded = false;
                    if (!_mapaListenerAdded) {
                        _mapaListenerAdded = true;
                        window.addEventListener("message", function (event) {
                            if (event.data && event.data.lat && event.data.lon) {
                                var latField = document.getElementById('<%= txtLatitude.ClientID %>');
                                var lonField = document.getElementById('<%= txtLongitude.ClientID %>');
                                var selField = document.getElementById('<%= hdfSelecao.ClientID %>');
                                if (latField) latField.value = event.data.lat;
                                if (lonField) lonField.value = event.data.lon;
                                // Força tipo de geometria para LatLong quando vem do clique no mapa
                                if (selField) selField.value = 'LatLong';
                                // AJUSTE: confirma que o usuário clicou no mapa (exigido pelo Ok do modal)
                                document.getElementById('<%= hdfCliqueMapa.ClientID %>').value = '1';
                            }
                        }, false);
                    }
                })();

                function dispararSwal(mensagens, campos) {
                    return Swal.fire({
                        title: 'Atenção!',
                        html: mensagens,
                        icon: 'warning',
                        didClose: () => {
                            destacarCampos(campos);
                        }
                    });
                }

                function destacarCampos(campos) {
                    if (campos == null) return;

                    if (typeof campos === "string") {
                        campos = campos.trim();

                        if (campos === "") return;

                        try {
                            campos = JSON.parse(campos);
                        } catch (e) {
                            console.warn("destacarCampos: JSON inválido", campos, e);
                            return;
                        }
                    }

                    if (!Array.isArray(campos) || campos.length === 0) return;

                    campos.forEach(function (id) {
                        const label = document.getElementById('lbl' + id);

                        if (label) {
                            label.style.color = "red";

                            if (!label.innerText.includes("*")) {
                                label.innerText += " *";
                            }
                        }
                    });
                }
            </script>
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
            // Script manual para Reativar registro (mesmo fluxo do Banco de Alimentos).
            // O swalDesativacao() e global do portal; o de reativacao e local.
            function swalReativacao() {
                return Swal.fire({
                    title: 'Atenção!',
                    text: 'Deseja reativar este equipamento para que volte a aparecer no mapa?',
                    icon: 'info',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Sim, reativar!',
                    cancelButtonText: 'Cancelar'
                });
            }
        </script>

    </form>
</asp:Content>