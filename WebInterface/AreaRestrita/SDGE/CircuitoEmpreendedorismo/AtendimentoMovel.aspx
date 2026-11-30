<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AtendimentoMovel.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.CircuitoEmpreendedorismo.AtendimentoMovel" ResponseEncoding="UTF-8" ContentType="text/html; charset=utf-8" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .image-slot { height: 200px; width: 250px; background-color: white; border: 1px solid #d4d4d4; display: flex; flex-direction: column; align-items: center; justify-content: space-between; padding: 10px; border-radius: 10px; }
        .image-label { width: 100px; height: 100px; border: 2px solid black; text-align: center; font-size: 80px; color: red; line-height: 100px; }
        .image-fileupload { height: 23px; width: 117px; text-align: center; background: none; padding: 0px; }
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
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />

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
                        <br />
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server" />
                    </h2>
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Atendimento Móvel (Alt + A)" />
                        </div>
                        <div class="row">
                            <br />
                            <br />
                            <br />
                            <br />

                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Cancelar / Reativar -->
                                        <th>Local</th>
                                        <th>Endereço</th>
                                        <th>Data do Evento</th>
                                        <th class="no-sort coluna-icone">Ativo?</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <td>
                                                    <%# Convert.ToString(Eval("IND_CANCELADO")).Trim().ToUpper() == "S"
                                                        ? "<img src='../../../Includes/Icones/ico_Aprovado.png' class='action-icon' data-action='excluir' title='Reativar' style='cursor: pointer;' />"
                                                        : "<img src='../../../Includes/Icones/ico_Desativar.png' class='action-icon' data-action='excluir' title='Cancelar' style='cursor: pointer;' />" %></td>
                                                <td><%# Server.HtmlEncode(Convert.ToString(Eval("DSC_LOCAL"))) %></td>
                                                <td><%# FormatarEnderecoItem(Container.DataItem) %></td>
                                                <td><%# Eval("DATA_EVENTO") %></td>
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

                    <div class="row" style="background-color: #f4f4f4;" id="divEditar" runat="server">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Modo:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlModo" runat="server" CssClass="ComboBox" Width="36%" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="Presencial">Presencial</asp:ListItem>
                                <asp:ListItem Value="Online">Online</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Evento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscEvento" runat="server" Height="100px" placeholder="Digite o evento" CssClass="caixa_texto_restrita" TextMode="MultiLine" MaxLength="1000" onkeyup="limitTextLength(this, 1000)" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" />
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Local:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscLocal" runat="server" Height="100px" placeholder="Digite o local" CssClass="caixa_texto_restrita" TextMode="MultiLine" MaxLength="500" onkeyup="limitTextLength(this, 500)" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" />
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Data do evento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDataEvento" runat="server" Width="36%" placeholder="Ex: 01/01/2025" CssClass="caixa_texto_restrita" MaxLength="10" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataData(this,event)" />
                            <cc1:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtDataEvento" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Número de inscritos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumInscritos" runat="server" Width="100%" placeholder="Digite o número de inscritos" CssClass="caixa_texto_restrita" MaxLength="20" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this, event)" />
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; padding-top: 30px; font-weight: bold;">Número de participantes:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumParticipantes" runat="server" Width="100%" placeholder="Digite o número de participantes" CssClass="caixa_texto_restrita" MaxLength="20" onkeyup="formataInteiro(this,event)" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" />
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Link do portal:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtLinkPortal" Width="100%" runat="server" CssClass="caixa_texto_restrita" MaxLength="1000" placeholder="Digite o link do portal" TabIndex="7" text="https://www3.santoandre.sp.gov.br/portaldoempreendedor/index.php/capacite-se/circuito-andreense-de-empreendedorismo/"></asp:TextBox>
                        </div>

                        <div class="col-50" style="padding: 0">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLogradouro" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtDscLogradouro_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" />
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscLogradouro" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogradouro" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);" />
                            </div>

                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="10"
                                    DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtCodBairro" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div id="divPlusCode">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cep Digital:</div>
                                <div class="col-60" style="text-align: left; padding-top: 30px;">
                                    <input type="text" id="txtPlusCode" class="caixa_texto_restrita" style="width: 170px;" maxlength="60"
                                        placeholder="Ex.: 588M8FW7+Q4 ou 8FW7+Q4" autocomplete="off"
                                        onkeypress="if (event.key === 'Enter') { converterPlusCode(); return false; }" />
                                    <input type="button" class="botao" value="Converter" onclick="converterPlusCode();" style="margin-left: 6px;" />
                                    <div id="lblPlusCode" style="font-size: 0.9em; margin-top: 4px; min-height: 1.2em;"></div>
                                </div>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Cancelado?</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlCancelado" runat="server" CssClass="ComboBox" TabIndex="13" Width="100%">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                            <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Adicionar" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />

                            <asp:HiddenField ID="hdfSelecao" runat="server" />
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="14" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                                OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {
                                            if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        </div>

                        <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Fechar Mapa" Width="120px"
                                    CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                                <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Atualizar" Width="100px"
                                    CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />

                                <asp:Button ID="btnCancelar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnCancelar_Click" />

                                <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Cancelar" Width="100px" CausesValidation="False" Visible="false"
                                    OnClientClick="event.preventDefault(); swalConfirmarGenerico('Após clicar em cancelar, o registro não será mostrado no mapa.', 'Sim, cancelar!', 'Voltar').then(function(result) { 
                                if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnCancelar').click(); }
                                else {document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnCancelar').click(); } }); return false;" />

                                <asp:HiddenField ID="txtConfirmacao" runat="server" />
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Foto:</div>
                        <div class="col-80" style="text-align: left; padding-top: 30px;">
                            <div style="display: flex; align-items: center; gap: 20px;">
                                <asp:HiddenField ID="hdnAtualizarImagem" runat="server" Value="nao" />
                                <asp:HiddenField ID="hdnUrlImg" runat="server" />

                                <div class="image-slot">
                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>
                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black; object-fit: cover;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>
                                    <img id="imgPreviewLocal" alt="Pré-visualização" style="display: none; width: 100px; height: 100px; border: 2px solid black; object-fit: cover;" />
                                    <asp:FileUpload ID="fileUpload" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg" onchange="previewImagemLocal(this);" />
                                    <asp:Button ID="btnCarregarFoto" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Carregar" CausesValidation="False" OnClick="IncluirImagem_Click" />
                                    <div style="display: flex; gap: 8px; justify-content: center; align-items: center;">
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />
                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>

                                <asp:TextBox ID="txtLinkFoto" runat="server" Visible="false" />
                                <asp:ImageButton ID="MsgInformativa" runat="server" ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="MsgInformativa_Click" ToolTip="Ajuda" TabIndex="16" />
                            </div>
                        </div>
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

        <%-- Modal para visualização da imagem --%>
        <div id="modalMapaImagem" class="modal" style="overflow: auto; display: none;">
            <div class="modal-content" style="position: absolute; top: 30px;">
                <span class="modal-close" onclick="closeModalImagem()">×</span>
                <div class="modal-header" id="modalMapaHeaderImagem">
                    <label id="tituloModalImagem" style="font-size: 14px;">Imagem</label>
                </div>
                <div class="col-100" style="text-align: center; font-weight: bold;">
                    <img id="imgModal" src="" />
                </div>
            </div>
        </div>

        <script>
            // Pré-visualização imediata (antes de qualquer envio ao servidor)
            function previewImagemLocal(input) {
                var img = document.getElementById('imgPreviewLocal');
                var lbl = document.getElementById('<%= lblImagem.ClientID %>');
                var srv = document.getElementById('<%= btnImgPreview.ClientID %>');
                if (!input.files || !input.files[0] || !img) return;
                var f = input.files[0];
                if (!/^image\/(png|jpeg)$/.test(f.type)) { img.style.display = 'none'; return; }
                var reader = new FileReader();
                reader.onload = function (e) {
                    img.src = e.target.result;
                    img.style.display = 'block';
                    if (lbl) lbl.style.display = 'none';
                    if (srv) srv.style.display = 'none';
                };
                reader.readAsDataURL(f);
            }

            function verificarUploadImagem(botaoClicado, event) {
                event.preventDefault();
                var container = botaoClicado.closest('.image-slot');
                if (!container) return;
                var botaoUploadReal = container.querySelector('.upload-trigger');
                var hdnUrl = document.getElementById("<%= hdnUrlImg.ClientID %>");
                if (!botaoUploadReal) return;
                // só pede confirmação se já existe uma foto GRAVADA para este registro
                if (hdnUrl && hdnUrl.value !== "") { confirmarSubstituicao(botaoUploadReal); }
                else { botaoUploadReal.click(); }
            }

            async function confirmarSubstituicao(botaoElement) {
                var hdn = document.getElementById("<%= hdnAtualizarImagem.ClientID %>");
                if (!hdn) return;
                var result = await Swal.fire({
                    title: 'Deseja substituir a imagem atual?',
                    text: 'Após clicar em "Sim", não será possível recuperar a imagem anterior.',
                    icon: 'warning', showCancelButton: true,
                    confirmButtonColor: '#3085d6', cancelButtonColor: '#d33',
                    confirmButtonText: 'Sim', cancelButtonText: 'Não'
                });
                if (result.isConfirmed) { hdn.value = "sim"; botaoElement.click(); }
                else { hdn.value = "nao"; }
            }

            function abrirModalImagem(img) {
                document.getElementById('imgModal').src = img.src;
                document.body.style.overflow = 'hidden';

                // Pega o elemento principal do modal e o torna visível
                document.getElementById('modalMapaImagem').style.display = 'flex';
            };

            function closeModalImagem() {
                document.getElementById('modalMapaImagem').style.display = 'none';
                document.body.style.overflow = 'auto';
            };
        </script>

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
            // Recebe a coordenada clicada no mapa (iframe do SIGA Mapa). Só aceita mensagens da origem esperada.
            window.addEventListener("message", function (event) {
                if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                if (event.data && event.data.lat && event.data.lon) {
                    var latField = document.getElementById('<%= txtDscLatitude.ClientID %>');
                    var lonField = document.getElementById('<%= txtDscLongitude.ClientID %>');
                    var selField = document.getElementById('<%= hdfSelecao.ClientID %>');
                    if (latField) latField.value = event.data.lat;
                    if (lonField) lonField.value = event.data.lon;
                    if (selField) selField.value = 'LatLong';
                }
            }, false);
        </script>

    </form>
</asp:Content>
