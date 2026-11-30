<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Equipamentos.aspx.cs" Inherits="WebInterface.AreaRestrita.AssistenciaSocial.Equipamentos" ResponseEncoding="UTF-8" ContentType="text/html; charset=utf-8" %>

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
                                        <th class="no-sort"></th>
                                        <!-- Editar -->
                                        <th class="no-sort"></th>
                                        <!-- Desativar / Reativar -->
                                        <th>Nome do Equipamento</th>
                                        <th>Endereço</th>
                                        <th>Telefone</th>
                                        <th class="no-sort">Disponível no Portal?</th>
                                        <!-- Ativo -->
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <td>
                                                    <%# Eval("IND_ATIVO").ToString() == "1" || Eval("IND_ATIVO").ToString() == "S" ? "<img src='../../Includes/Icones/ico_Desativar.png' class='action-icon' data-action='excluir' title='Desativar' style='cursor: pointer;' />" : "<img src='../../Includes/Icones/ico_Aprovado.png' class='action-icon' data-action='excluir' title='Reativar' style='cursor: pointer;' />" %>
                                                </td>
                                                <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                                <td><%# Eval("ENDERECO") %></td>
                                                <td><%# Eval("TELEFONE") %></td>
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
                            <%--Datatable Final--%>
                        </div>
                    </div>

                    <%-- BOTÕES DE AÇÃO DIRETA DA LISTAGEM (Fora do divEditar para renderizarem no DOM do navegador sempre) --%>
                    <asp:Button ID="btnDesativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnDesativar_Click" />
                    <asp:Button ID="btnReativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnReativar_Click" />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Style="display: none"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" runat="server" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o Nome do Equipamento" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo do Equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ComboBox" Width="80%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="2">
                            </asp:DropDownList>
                            <asp:Button ID="btnIncluirTipo" runat="server" Style="margin-left: 10px;" CssClass="botao" Text="Incluir"
                                OnClick="btnIncluirTipo_Click" ToolTip="Incluir" TabIndex="3" />
                            <asp:ImageButton ID="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"
                                OnClick="Msg1_Click" ToolTip="Ajuda" />
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort"></th>
                                        <!-- Excluir -->
                                        <th class="DataGridOcultaID">id</th>
                                        <th>Tipo de Equipamento</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados2" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                                <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                                <td><%# Eval("DSC_TIPO") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao2" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                            <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                            <asp:TextBox ID="txtTipoEquip" runat="server" Style="display: none"></asp:TextBox>
                            <%--Datatable Final--%>
                        </div>


                        <div class="col-50" style="display: flex; align-items: center; padding-right: 6px; gap: 15px;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding: 0;">Horário de Funcionamento:</div>
                            <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                                <asp:TextBox ID="txtFuncionamento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o Horário" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="display: flex; align-items: center;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding: 0;">Disponível no Portal:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlDispPortal" runat="server" CssClass="ComboBox" Width="100%" TabIndex="5">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="1">Sim</asp:ListItem>
                                    <asp:ListItem Value="0">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairros:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairroAbrange" runat="server" CssClass="ComboBox" Width="36%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                            <asp:Button ID="btnIncluirBairro" runat="server" Style="margin-left: 10px;" CssClass="botao" Text="Incluir"
                                OnClick="btnIncluirBairro_Click" ToolTip="Incluir Bairro" TabIndex="7" OnClientClick="mostrarLoading()" />
                            <asp:ImageButton ID="Msg2" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"
                                OnClick="Msg2_Click" ToolTip="Ajuda" />
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairros que Abrange:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtBairrosAbrange" runat="server" placeholder="Bairros que são abrangidos" TextMode="MultiLine" Height="105px" CssClass="caixa_texto_restrita" MaxLength="254" Rows="5" onkeydown="return PermitirExclusao(event);" />
                        </div>

                        <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">E-mail(s) Para Contato:</div>
                            <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                                <asp:TextBox ID="txtEmail" runat="server" Height="100px" Width="100%" CssClass="caixa_texto_restrita" MaxLength="254" TextMode="MultiLine" placeholder="Digite o(s) E-mail(s)" TabIndex="6" onkeydown="return handleKeyDownEmail(this, 'MultiLine', '254', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'MultiLine', null);"> </asp:TextBox>
                                <div id="emailSuggestions" class="email-suggestions" style="width:26%; display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                            </div>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Telefone(s) Para Contato:</div>
                            <div class="col-60" style="text-align: left; padding-right:0;">
                                <asp:TextBox ID="txtTelefone" runat="server" Height="100px" Width="100%" CssClass="caixa_texto_restrita" TextMode="MultiLine" placeholder="(00) 00000-0000" TabIndex="7" oninput="formataTelefoneEquip(this)" onkeydown="telefoneBackspaceEquip(this,event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Arquivo da Imagem:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:FileUpload ID="FileUploadImg" CssClass="caixa_texto_restrita" runat="server" TabIndex="8" BackColor="White" Width="36%"></asp:FileUpload>
                            &nbsp;<asp:Button ID="btnCarregar" runat="server" CssClass="botao" Style="margin-left: 5px" Text="Carregar" CausesValidation="False" TabIndex="9" OnClick="btnCarregar_Click" />
                            <div class="col-100" style="padding: 10px 10px 0px 5px">
                                <asp:Label ID="lblUrlImg" runat="server" Style="color: red">Nenhum arquivo carregado.</asp:Label>
                                <asp:HiddenField ID="hdnUrlImg" runat="server" />
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" CssClass="caixa_texto_restrita" Width="100%" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="10" AutoPostBack="true" onchange="mostrarLoading()"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="50%" CssClass="caixa_texto_restrita" OnTextChanged="txtNumLog_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Somente Nº"
                                    onkeyup="formataInteiro(this,event)" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro do Equipamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" Width="100%"
                                    DataTextField="DSC" DataValueField="COD" TabIndex="12">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação Fiscal:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="2"
                                    Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="13" oninput="formataCoordenadas(this,event);" Text="-23,"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="14" oninput="formataCoordenadas(this,event);" Text="-46,"></asp:TextBox>
                            </div>

                            <%-- CEP DIGITAL --%>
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

                        <div class="col-50" style="padding: 0;">
                            <div class="row" id="divMapa" runat="server" clientidmode="Static">

                                <div style="text-align: center; font-weight: bold;">
                                    <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                        style="border: none; width: 100%; min-height: 400px;"></iframe>
                                </div>
                                <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                            </div>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                    CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="8" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="return executarSwalMapa();" />

                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>
                    </div>


                    <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Ação" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Desativar" Width="100px"
                            CausesValidation="False" OnClientClick="return executarSwalDesativacao();" />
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
                window.addEventListener("message", function (event) {
                    if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);

                function PermitirExclusao(event) {
                    var campoBairros = document.getElementById('<%= txtBairrosAbrange.ClientID %>');
                    var texto = campoBairros.value.trim();

                    if (event.key === "Enter") {
                        event.preventDefault();
                        return false;
                    }
                    if (event.key === "Backspace" || event.key === "Delete") {
                        if (texto.length > 0) {
                            var bairros = texto.split('; ');
                            if (bairros.length > 1) {
                                bairros.pop();
                                campoBairros.value = bairros.join('; ');
                            } else {
                                campoBairros.value = '';
                            }
                        }
                        event.preventDefault();
                        return false;
                    }
                    return false;
                }

                function executarSwalMapa() {
                    event.preventDefault();
                    var tipoAtual = document.getElementById('ContentPlaceHolder1_txtTipo').value;
                    swalMapa(tipoAtual).then(function(result) {
                        if (result.value === 'CliqueMapa') {
                            document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';
                            document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                            mostrarLoading();
                        } else {
                            document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;
                            document.getElementById('ContentPlaceHolder1_btnAcao').click();
                        }
                    });
                    return false;
                }

                function executarSwalDesativacao() {
                    event.preventDefault();
                    swalDesativacao().then(function(result) {
                        if (result.isConfirmed) {
                            document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim';
                            document.getElementById('ContentPlaceHolder1_btnDesativar').click();
                        } else {
                            document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao';
                            document.getElementById('ContentPlaceHolder1_btnDesativar').click();
                        }
                    });
                    return false;
                }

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

            <script>
                // Máscara de telefone(s): DDD + 8 dígitos (fixo) ou 9 dígitos (celular), vários separados por " / ", ramal com "R".
                //   fixo : (11) 4455-5577     celular : (11) 94455-5577     ramal : (11) 4455-5577 R123
                // Regras: número que começa com 9 aceita até 9 dígitos; os demais fecham com 8 e o próximo telefone começa sozinho.
                // Um número de 8 dígitos começando com 9 é aceito: basta digitar "/" para iniciar o próximo.
                function fmtUmTelefoneEquip(t) {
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

                function formataTelefoneEquip(campo) {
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
                    campo.value = fones.map(fmtUmTelefoneEquip).join(' / ').substring(0, 254);
                }

                // Backspace no fim do campo: apaga o último dígito/R (ou o separador " / "), senão a máscara recoloca o "-" e o campo "trava"
                function telefoneBackspaceEquip(campo, e) {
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
                    formataTelefoneEquip(campo);
                }

                // Formata o valor já gravado ao abrir o registro para edição
                var campoTelEquip = document.getElementById('<%= txtTelefone.ClientID %>');
                if (campoTelEquip) formataTelefoneEquip(campoTelEquip);
            </script>

        </div>
    </form>
</asp:Content>
