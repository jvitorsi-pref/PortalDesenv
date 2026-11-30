<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Conselhos.aspx.cs" Inherits="WebInterface.AreaRestrita.Conselhos.Conselhos" ResponseEncoding="UTF-8" ContentType="text/html; charset=utf-8" %>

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
                <div class="col-100" style="text-align: center;">
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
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
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Excluir -->
                                        <th>Nome do Conselho</th>
                                        <th>Hor&#225;rio de Funcionamento</th>
                                        <th>Endere&#231;o</th>
                                        <th>N&#250;mero de Telefone</th>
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
                                                <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                                <td><%# Eval("DSC_FUNCIONAMENTO") %></td>
                                                <td><%# Eval("DSC_ENDERECO") %></td>
                                                <td><%# Eval("NUM_TELEFONE") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao1" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                            <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                            <%--Datatable Final - N&#227;o incluir nenhum componente entre Datatable iniciar e final--%>
                            <br />
                            <asp:Label ID="lblTotal" runat="server" Font-Bold="true"></asp:Label>
                            <asp:TextBox ID="txtPaginacao" runat="server" Visible="false"></asp:TextBox>
                        </div>

                    </div>
                    <div class="row" id="divEditar" runat="server">

                            <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID" ></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold;">Nome da unidade:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" runat="server" placeholder="Digite o nome da unidade" Width="300px" CssClass="caixa_texto_menor" MaxLength="100" TabIndex="1"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" Style="display: none"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold;">Descri&#231;&#227;o do Atendimento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscAtendimento" runat="server" Width="300px" MaxLength="100" TabIndex="2"
                                CssClass="caixa_texto_menor" Height="150px" TextMode="MultiLine"
                                placeholder="Breve descri&#231;&#227;o dos servi&#231;os oferecidos pelo local."></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold;">Dispon&#237;vel no Portal:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:DropDownList ID="ddlInternet" runat="server" CssClass="ComboBox" Width="150px" TabIndex="3">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="1">SIM</asp:ListItem>
                                <asp:ListItem Value="0">N&#195;O</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairros:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairroAbrange" runat="server" CssClass="ComboBox"
                                DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                            <asp:Button ID="btnIncluirBairro" runat="server" CssClass="botao" Text="Incluir"
                                OnClick="btnIncluirBairro_Click" ToolTip="Incluir Bairro" Style="margin-left: 10px;" TabIndex="5" OnClientClick="mostrarLoading()" />
                            <asp:ImageButton id="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"  
                                OnClick="Msg1_Click" ToolTip="Ajuda" />
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairros que Abrange:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtBairrosAbrange" runat="server" TextMode="MultiLine" Rows="5" Width="300px" Height="100px" placeholder="Bairros que s&#227;o abrangidos"
                                onkeydown="return PermitirExclusao(event);" CssClass="caixa_texto_menor" TabIndex="6" />
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; margin-top: 15px;">Hor&#225;rio de funcionamento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscFuncionamento" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="100" TabIndex="7" placeholder="Digite o hor&#225;rio"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefone(s) da unidade:</div>
                        <div class="col-75" style="text-align: left;">
                            <%-- MAXLEN-TELEFONE: 254 = CON_TUTELAR.NUM_TELEFONE VARCHAR2(254). Obs.: a coluna usa sem&#226;ntica de BYTES;
                                 para digitar 254 caracteres com acentos, altere para VARCHAR2(254 CHAR). --%>
                            <asp:TextBox ID="txtNumTelefone" runat="server" Width="300px" Height="105px" CssClass="caixa_texto_menor" TextMode="MultiLine" MaxLength="254" placeholder="Ex.: (11) 4455-5577 / 93342-3327" TabIndex="8" oninput="escondeAvisoTelefoneConselho()" onblur="confereTelefoneConselho(this)"></asp:TextBox>
                            <div id="avisoTelefoneConselho" style="font-size: 12px; color: #b26a00; font-weight: bold; line-height: 1.35; margin-top: 4px; max-width: 300px; display: none;"></div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; margin-top: 15px;">Email da unidade:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDscEmail" runat="server" Width="300px" CssClass="caixa_texto_menor" placeholder="Digite o(s) E-mail(s)" TabIndex="9" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '254', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Arquivo da Imagem:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:FileUpload ID="FileUploadImg" CssClass="caixa_texto_menor" Width="300px" runat="server" TabIndex="10" BackColor="White"></asp:FileUpload>
                            &nbsp;<asp:Button ID="btnCarregar" runat="server" CssClass="botao" Text="Carregar" CausesValidation="False" TabIndex="11" OnClick="btnCarregar_Click" />
                            <div class="col-100" style="padding: 10px 10px 0px 5px">
                                <asp:Label ID="lblUrlImg" runat="server" Style="color: red">Nenhum arquivo carregado.</asp:Label>
                                <asp:HiddenField ID="hdnUrlImg" runat="server" />
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMA&#199;&#195;O" TabIndex="12" onchange="mostrarLoading()" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">N&#250;mero do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogradouro" runat="server" Width="150px" CssClass="caixa_texto_menor" OnTextChanged="txtNumLogradouro_TextChanged" MaxLength="500" placeholder="Somente N&#186;" onchange="mostrarLoading()" onkeyup="formataInteiro(this,event)" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; margin-top: 15px;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="14"
                                    DataTextField="DSC" DataValueField="COD" Width="300px">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classifica&#231;&#227;o Fiscal:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtCodSetor" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="2"
                                    Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                        <asp:TextBox ID="txtCodQuadra" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="3"
                            Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                        <asp:TextBox ID="txtCodLote" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="3"
                            Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <%-- CEP DIGITAL (Plus Code do Google): converte o c&#243;digo em latitude/longitude, no navegador, e segue o
                                 mesmo caminho do "Clique no mapa" (preenche o endere&#231;o pelo ponto e abre o preview).
                                 Sem runat="server" de prop&#243;sito: n&#227;o &#233; postado nem exige altera&#231;&#227;o no designer. --%>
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
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" Text="Adicionar" Width="100px"
                                onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            
                            <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />

                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="17" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>

                        <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Fechar Mapa" Width="120px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Atualizar" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClick="btnExcluir_Click" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />
                            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                        </div>
                    </div>


                </div>



                <div id="modalMapa" class="modal">
                    <div class="modal-content">
                        <span class="modal-close" onclick="closeModal()">&#215;</span>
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

        <%-- CEP DIGITAL (Plus Code): biblioteca oficial do Google + convers&#227;o para lat/long --%>
        <script src="<%= ResolveUrl("~/Includes/Plus_Code/openlocationcode.js") %>"></script>
        <script src="<%= ResolveUrl("~/Includes/Plus_Code/plus_code_form.js") %>"></script>
        <script>
            PlusCodeForm.configurar({
                modo: 'B',   // preenche lat/long, marca hdfSelecao=LatLong e segue o caminho do "Clique no mapa"
                latId: '<%= txtDscLatitude.ClientID %>',
                lngId: '<%= txtDscLongitude.ClientID %>',
                hdfSelecaoId: '<%= hdfSelecao.ClientID %>',
                btnOkId: '<%= btnOkCliqueMapa.ClientID %>',
                // Sem o botao "Ver Mapa" (exclusao ou preview ja aberto) o formulario esta so leitura: esconde o campo.
                esconderSe: function () { return !document.getElementById('<%= btnAlertRadio.ClientID %>'); }
            });
        </script>

        <script>
            // Telefone(s) da unidade: campo de informa\u00e7\u00f5es de contato. Aceita v\u00e1rios telefones (com ou sem DDD)
            // separados por " / " e texto livre junto (ex.: "Plant\u00e3o das 17h \u00e0s 8h: 93342-3327").
            // Nada \u00e9 reformatado nem apagado \u2014 a m\u00e1scara antiga descartava texto e dava a n\u00fameros sem DDD
            // uma interpreta\u00e7\u00e3o errada (4990-4358 virava (49) 9043-58). Agora s\u00f3 h\u00e1 um aviso discreto.
            // Regra leve (a mesma do servidor): cada parte separada por "/" precisa conter um n\u00famero com
            // 8 ou mais d\u00edgitos; espa\u00e7os, pontos, h\u00edfens e par\u00eanteses dentro do n\u00famero n\u00e3o contam como separa\u00e7\u00e3o.
            function parteTemTelefoneConselho(parte) {
                return /\d{8,}/.test(parte.replace(/[\s\.\-\(\)]/g, ''));
            }

            function confereTelefoneConselho(campo) {
                var aviso = document.getElementById('avisoTelefoneConselho');
                if (!aviso) return;
                var partes = campo.value.split('/');
                var ruim = null;
                for (var i = 0; i < partes.length; i++) {
                    if (partes[i].trim() === '') continue;
                    if (!parteTemTelefoneConselho(partes[i])) { ruim = partes[i].trim().replace(/\s+/g, ' '); break; }
                }
                if (ruim === null) { aviso.style.display = 'none'; aviso.innerHTML = ''; return; }
                if (ruim.length > 40) ruim = ruim.substring(0, 40) + '...';
                aviso.innerHTML = 'Aten\u00e7\u00e3o: o trecho "' + ruim.replace(/&/g, '&amp;').replace(/</g, '&lt;') + '" n\u00e3o tem telefone com 8 ou mais d\u00edgitos. Confira antes de gravar.';
                aviso.style.display = 'block';
            }

            // Ao digitar, s\u00f3 esconde um aviso antigo (sem atrapalhar quem est\u00e1 informando plant\u00e3o/observa\u00e7\u00e3o)
            function escondeAvisoTelefoneConselho() {
                var aviso = document.getElementById('avisoTelefoneConselho');
                if (aviso) { aviso.style.display = 'none'; aviso.innerHTML = ''; }
            }
        </script>

        <script>
            // Ouvinte de mensagens (adicionado apenas uma vez)
            window.addEventListener("message", function (event) {
                // CORRE\u00c7\u00c3O BUG 11: s\u00f3 aceita mensagens vindas do SIGA Mapa (antes aceitava de qualquer origem)
                if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                // Verifica se os dados enviados cont\u00eam lat e lon
                if (event.data && event.data.lat && event.data.lon) {
                    var latField = document.getElementById('<%= txtDscLatitude.ClientID %>');
                    var lonField = document.getElementById('<%= txtDscLongitude.ClientID %>');
                    var selField = document.getElementById('<%= hdfSelecao.ClientID %>');
                    if (latField) latField.value = event.data.lat;
                    if (lonField) lonField.value = event.data.lon;
                    if (selField) selField.value = 'LatLong';
                }
            }, false);

            // Fun\u00e7\u00e3o para excluir o \u00faltimo bairro
            function PermitirExclusao(event) {
                var campoBairros = document.getElementById('<%= txtBairrosAbrange.ClientID %>');
                var texto = campoBairros.value.trim();

                // Troca de campo ao pressionar Enter
                if (event.key === "Enter") {
                    event.preventDefault();
                    var proximoElemento = document.getElementById('idDoProximoCampo'); // Trocar aqui o ID
                    if (proximoElemento) {
                        proximoElemento.focus();
                    }
                    return false; // Evita o comportamento padr\u00e3o
                }

                // Quando pressionar Delete ou Backspace
                if (event.key === "Backspace" || event.key === "Delete") {
                    if (texto.length > 0) {
                        var bairros = texto.split('; '); // Agora separa pelo "; " corretamente
                        if (bairros.length > 1) {
                            bairros.pop(); // Remove apenas o \u00faltimo bairro
                            campoBairros.value = bairros.join('; ');
                        } else {
                            campoBairros.value = ''; // Se tiver s\u00f3 um, limpa tudo
                        }
                    }
                    event.preventDefault(); // Evita apagar letra por letra
                    return false;
                }

                return true; // Permite outros caracteres normalmente
            }

        </script>

        </div>
    </form>
</asp:Content>
