<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="BancoAlimentos.aspx.cs" Inherits="WebInterface.AreaRestrita.FundoSocial.BancoAlimentos" %>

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
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                </h2>

                <div class="row" id="divListar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar banco de alimentos (Alt + A)" />
                    </div>

                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <th  class="no-sort"></th>
                                <th>Nome do Equipamento</th>
                                <th>Endereço</th>
                                <th>Funcionamento do Equipamento</th>
                                <th class="no-sort">Ativo?</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td>
                                            <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                        <td>
                                            <%# Eval("IND_ATIVO").ToString() == "S" || Eval("IND_ATIVO").ToString() == "1" ? "<img src='../../Includes/Icones/ico_Desativar.png' class='action-icon' data-action='excluir' title='Desativar' style='cursor: pointer;' />" : "<img src='../../Includes/Icones/ico_Aprovado.png' class='action-icon' data-action='excluir' title='Reativar' style='cursor: pointer;' />" %>
                                        </td>
                                        <td><%# Eval("NOM_BANCO") %></td>
                                        <td><%# Eval("ENDERECO") %></td>
                                        <td><%# Eval("DSC_FUNCIONAMENTO") %></td>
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
                </div>

                <%-- BOTÕES DE AÇÃO DIRETA DA LISTAGEM (Fora do divEditar para renderizarem no DOM do navegador sempre) --%>
                <asp:Button ID="btnDesativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnDesativar_Click" />
                <asp:Button ID="btnReativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnReativar_Click" />
                <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>

                <div class="row" style="background-color: #f4f4f4;" id="divEditar" runat="server">
                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do banco de alimentos:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomBanco" runat="server" placeholder="Digite o nome do banco de alimentos" CssClass="caixa_texto_restrita" MaxLength="200" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Descrição do banco de alimentos:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDscBanco" runat="server" Height="100px" CssClass="caixa_texto_restrita" TextMode="MultiLine" placeholder="Digite a descrição do banco de alimentos" TabIndex="2"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Descrição de funcionamento:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDscFuncionamento" runat="server" Width="36%" placeholder="Digite a descrição de funcionamento" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    
                    <div class="col-50" style="padding: 0">
                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Número de telefone:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumTelefone" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="33" placeholder="(00) 00000-0000" TabIndex="4" oninput="formataTelefoneBanco(this)" onkeydown="telefoneBackspaceBanco(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" onchange="mostrarLoading();" MaxLength="500" 
                                placeholder="Exemplo:ACLIMAÇÃO" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLogradouro" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onchange="mostrarLoading()" onkeyup="formataInteiro(this,event);" 
                                TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" OnTextChanged="txtNumLogradouro_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="7" Width="100%"
                                DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                            <asp:TextBox ID="txtCodBairro" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div id="divAtivo" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Ativo?</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtivo" runat="server" CssClass="ComboBox" Width="100%" TabIndex="8" OnSelectedIndexChanged="ddlAtivo_SelectedIndexChanged" autopostback="true" 
                                    onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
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
                                <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php?lat=<%= latitude %>&long=<%= longitude %>"
                                    style="border: none; width: 100%; min-height: 400px;"></iframe>
                            </div>
                            <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                        </div>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" Text="Adicionar" Width="100px"
                                onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                CausesValidation="False" OnClick="btnAcaoMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                    if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                    else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>

                    <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Ação" Width="100px"
                                CausesValidation="False" OnClick="btnAcaoMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Desativar" Width="100px" CausesValidation="False"
                                OnClientClick="event.preventDefault(); swalDesativacao().then(function(result) { 
                                if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnDesativar').click(); }
                                else {document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnDesativar').click(); } }); return false;" />
                        </div>
                    </div>

                </div>
            </div>
            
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

        <script src="<%= ResolveUrl("~/Includes/Plus_Code/openlocationcode.js") %>"></script>
        <script src="<%= ResolveUrl("~/Includes/Plus_Code/plus_code_form.js") %>"></script>
        <script>
            PlusCodeForm.configurar({
                modo: 'B',
                latId: '<%= txtDscLatitude.ClientID %>',
                lngId: '<%= txtDscLongitude.ClientID %>',
                hdfSelecaoId: '<%= hdfSelecao.ClientID %>',
                btnOkId: '<%= btnOkCliqueMapa.ClientID %>',
                esconderSe: function () { return !document.getElementById('<%= btnAlertRadio.ClientID %>'); }
            });
        </script>

        <script>
            window.addEventListener("message", function (event) {
                if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                if (event.data && event.data.lat && event.data.lon) {
                    document.getElementById('<%= txtDscLatitude.ClientID %>').value = event.data.lat;
                    document.getElementById('<%= txtDscLongitude.ClientID %>').value = event.data.lon;
                }
            }, false);
            
            // Script manual para Reativar registro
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
            // Máscara de telefone: DDD + 8 dígitos (fixo) ou 9 dígitos (celular); até 2 telefones separados por " / ".
            //   fixo : (11) 3333-4444     celular : (11) 99999-4444
            function fmtUmTelefone(d) {
                d = d.substring(0, 11); // no máximo DDD + 9 dígitos
                if (d.length === 0) return '';
                var r = '(' + d.substring(0, 2);
                if (d.length >= 3) r += ') ' + d.substring(2);
                if (d.length > 6) {
                    var num = d.substring(2);
                    var corte = (num.length === 9) ? 5 : 4; // hífen após o 5º dígito se tiver 9, senão após o 4º
                    r = '(' + d.substring(0, 2) + ') ' + num.substring(0, corte) + '-' + num.substring(corte);
                }
                return r;
            }

            function formataTelefoneBanco(campo) {
                var partes = campo.value.split('/').slice(0, 2).map(function (p) {
                    return fmtUmTelefone(p.replace(/\D/g, ''));
                });
                var r = partes[0];
                if (partes.length > 1 && partes[0] !== '') r += ' / ' + partes[1]; // digitar "/" inicia o 2º telefone
                campo.value = r;
            }

            // Backspace no fim do campo: apaga o último dígito (ou o separador " / "), senão a máscara recoloca o "-" e o campo "trava"
            function telefoneBackspaceBanco(campo, e) {
                if (e.key !== 'Backspace') return;
                if (campo.selectionStart !== campo.selectionEnd || campo.selectionStart !== campo.value.length) return;
                e.preventDefault();
                var v = campo.value;
                if (/ \/ $/.test(v)) { campo.value = v.slice(0, -3); return; }
                var i = v.lastIndexOf('/');
                var inicio = i >= 0 ? v.substring(0, i + 1) : '';
                var ultimo = v.substring(i + 1).replace(/\D/g, '');
                campo.value = inicio + ultimo.substring(0, ultimo.length - 1);
                formataTelefoneBanco(campo);
            }

            // Formata o valor já gravado ao abrir o registro para edição
            var campoTelBanco = document.getElementById('<%= txtNumTelefone.ClientID %>');
            if (campoTelBanco) formataTelefoneBanco(campoTelBanco);
        </script>
    </form>
</asp:Content>
