<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="OficinasSebrae.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.OficinasSebrae" ResponseEncoding="UTF-8" ContentType="text/html; charset=utf-8" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .image-slot {
            height: 200px;
            width: 250px;
            background-color: white;
            border: 1px solid #d4d4d4;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: space-between;
            padding: 10px;
            border-radius: 10px;
        }
        .image-label {
            width: 100px;
            height: 100px;
            border: 2px solid black;
            text-align: center;
            font-size: 80px;
            color: red;
            line-height: 100px;
        }
        .image-fileupload {
            height: 23px;
            width: 117px;
            text-align: center;
            background: none;
            padding: 0px;
        }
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
                                        <th>Descrição Local</th>
                                        <th>Data Evento</th>
                                        <th>Endereço</th>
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
                                                <td><%# Eval("DSC_LOCAL") %></td>
                                                <td><%# Eval("DATA_EVENTO") %></td>
                                                <td><%# FormatarEndereco(Eval("ENDERECO"), Eval("COD_LOGRADOURO"), Eval("DSC_CEP_DIGITAL"), Eval("DSC_LATITUDE"), Eval("DSC_LONGITUDE")) %></td>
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

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Descrição do Local:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscLocal" runat="server" CssClass="caixa_texto_restrita" MaxLength="4000" TextMode="MultiLine" Height="100px" placeholder="Digite a descrição do local" TabIndex="1"></asp:TextBox>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Modo:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlModo" runat="server" CssClass="ComboBox" Width="100%" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="Presencial">Presencial</asp:ListItem>
                                    <asp:ListItem Value="Online">Online</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Data do Evento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDtaEvento" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 01/02/2020" MaxLength="10" TabIndex="3" onkeyup="formataData(this, event)"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtDtaEvento" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número de Inscritos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumInscritos" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente número"
                                    onkeyup="formataInteiro(this,event)" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Número de Participantes:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumParticipantes" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente número"
                                    onkeyup="formataInteiro(this,event)" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Link do portal:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtLinkPortal" Width="100%" runat="server" CssClass="caixa_texto_restrita" MaxLength="1000" placeholder="Digite o link do portal" TabIndex="6" text="https://www3.santoandre.sp.gov.br/portaldoempreendedor/index.php/capacite-se/circuito-andreense-de-empreendedorismo/"></asp:TextBox>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="7" AutoPostBack="true" onchange="mostrarLoading();"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente número"
                                    onkeyup="formataInteiro(this,event)" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro do Equipamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="100%" TabIndex="9"></asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="10" oninput="formataCoordenadas(this,event);" Text="-23,"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="11" oninput="formataCoordenadas(this,event);" Text="-46,"></asp:TextBox>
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
                                <asp:DropDownList ID="ddlCancelado" runat="server" CssClass="ComboBox" TabIndex="12" Width="100%">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.php?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                            <asp:Label ID="lblEnderecoAproximado" runat="server" CssClass="EnderecoAproximado" Visible="false"></asp:Label>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoDireta" runat="server" CssClass="botao" Text="Adicionar" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>

                        <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Fechar Mapa" Width="120px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" Visible="false" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Atualizar" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Cancelar" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalConfirmarGenerico('Após clicar em cancelar, o registro não será mostrado no mapa.', 'Sim, cancelar!', 'Voltar').then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnCancelar').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnCancelar').click(); } }); return false; " />

                            <asp:Button ID="btnCancelar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnCancelar_Click" />
                            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Arquivo de Foto:</div>
                        <div class="col-80" style="text-align: left; padding-top: 30px;">
                            <div style="display: flex; align-items: center; gap: 20px;">
                                <asp:HiddenField ID="hdnAtualizarImagem" runat="server" Value="nao" />
                                <asp:HiddenField ID="hdnUrlImg" runat="server" />
                                
                                <div class="image-slot">
                                    <asp:Label runat="server" ID="lblImagem" Text="X" CssClass="image-label"></asp:Label>
                                    
                                    <asp:ImageButton runat="server" ID="btnImgPreview" Width="100px" Height="100px" Style="border: 2px solid black; object-fit: cover;" Visible="false" OnClientClick="abrirModalImagem(this); return false;"></asp:ImageButton>
                                    
                                    <%-- Pré-visualização local: aparece ao escolher o arquivo, antes de clicar em Incluir (não envia nada ao servidor) --%>
                                    <img id="imgPreviewNovo" alt="Pré-visualização" title="Pré-visualização - clique em Incluir para salvar" onclick="abrirModalImagem(this)" style="display: none; width: 100px; height: 100px; border: 2px solid black; object-fit: cover; cursor: pointer;" />
                                    <span id="lblPreviewNovo" style="display: none; font-size: 11px; color: #555; text-align: center;">Pré-visualização.<br />Clique em INCLUIR para salvar.</span>
                                    
                                    <asp:FileUpload ID="FileUploadImg" CssClass="caixa_texto_restrita image-fileupload" runat="server" accept="image/png, image/jpeg, image/jpg" />
                                    
                                    <asp:Button ID="btnCarregar" runat="server" CssClass="DataGridOcultaID upload-trigger" Text="Carregar" CausesValidation="False" OnClick="btnCarregar_Click" autopostback="true" />
                                    
                                    <div style="display: flex; gap: 8px; justify-content: center; align-items: center;">
                                        <asp:Button ID="btnIncluirVisivel" runat="server" CssClass="botao" Text="Incluir" Width="90px" CausesValidation="False" OnClientClick="verificarUploadImagem(this, event)" Style="min-width: 80px;" />
                                        <asp:ImageButton runat="server" ID="btnExcluirImg" Width="20px" src="../../../Includes/Icones/ico_Excluir.png" Height="20px" OnClick="btnExcluirImagem_Click" Visible="false" Style="vertical-align: middle;"></asp:ImageButton>
                                    </div>
                                </div>

                                <asp:ImageButton ID="Msg1" runat="server" ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="Msg1_Click" ToolTip="Ajuda" />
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
            </div>

            <%-- Modal para visualização da imagem --%>
            <div id="modalMapaImagem" class="modal" style="overflow: auto; display: none;">
                <div class="modal-content" style="position: absolute; top: 30px;">
                    <span class="modal-close" onclick="closeModalImagem()">×</span>
                    <div class="modal-header" id="modalMapaHeaderImagem">
                        <label id="tituloModalImagem" style="font-size: 14px;">Visualização da Imagem</label>
                    </div>
                    <div class="col-100" style="text-align: center; font-weight: bold; padding: 15px;">
                        <img id="imgModal" src="" style="max-width: 100%; height: auto;" />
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
                // Pré-visualização da foto assim que o arquivo é escolhido (somente no navegador).
                // O envio ao servidor continua sendo feito pelo botão Incluir.
                (function () {
                    var fileId = '<%= FileUploadImg.ClientID %>';
                    var urlAtual = null;

                    function guardarDisplay(el) {
                        if (el && el.dataset.dsp === undefined) el.dataset.dsp = el.style.display;
                    }
                    function restaurarDisplay(el) {
                        if (el && el.dataset.dsp !== undefined) el.style.display = el.dataset.dsp;
                    }

                    document.addEventListener('change', function (e) {
                        var input = e.target;
                        if (!input || input.id !== fileId) return;

                        var slot = input.closest('.image-slot');
                        var novo = document.getElementById('imgPreviewNovo');
                        var aviso = document.getElementById('lblPreviewNovo');
                        if (!slot || !novo) return;

                        var rotuloX = slot.querySelector('.image-label');
                        var fotoSalva = slot.querySelector('[id$="btnImgPreview"]');

                        if (urlAtual) { URL.revokeObjectURL(urlAtual); urlAtual = null; }

                        var arquivo = input.files && input.files[0];

                        // Sem arquivo (ou inválido): volta ao estado original (X ou foto salva)
                        function voltarAoOriginal() {
                            novo.style.display = 'none';
                            novo.removeAttribute('src');
                            if (aviso) aviso.style.display = 'none';
                            restaurarDisplay(rotuloX);
                            restaurarDisplay(fotoSalva);
                        }

                        if (!arquivo) { voltarAoOriginal(); return; }

                        var ext = arquivo.name.split('.').pop().toLowerCase();
                        if (['jpg', 'jpeg', 'png'].indexOf(ext) < 0) {
                            input.value = '';
                            voltarAoOriginal();
                            if (typeof swalPadrao === 'function') swalPadrao('Atenção!', 'Envie somente imagens JPG ou PNG.', 'warning');
                            else alert('Envie somente imagens JPG ou PNG.');
                            return;
                        }

                        guardarDisplay(rotuloX);
                        guardarDisplay(fotoSalva);
                        if (rotuloX) rotuloX.style.display = 'none';
                        if (fotoSalva) fotoSalva.style.display = 'none';

                        urlAtual = URL.createObjectURL(arquivo);
                        novo.src = urlAtual;
                        novo.style.display = '';
                        if (aviso) aviso.style.display = '';
                    });
                })();
            </script>

            <script>
                function verificarUploadImagem(botaoClicado, event) {
                    event.preventDefault();
                    const container = botaoClicado.closest('.image-slot');
                    if (!container) return;
                    const botaoUploadReal = container.querySelector('.upload-trigger');
                    if (!botaoUploadReal) return;

                    // btnImgPreview só é renderizado pelo servidor quando já existe foto salva
                    const temImagemSalva = !!container.querySelector('[id$="btnImgPreview"]');
                    if (temImagemSalva) {
                        confirmarSubstituicao(botaoUploadReal);
                    } else {
                        botaoUploadReal.click();
                    }
                }

                async function confirmarSubstituicao(botaoElement) {
                    const hdnAtualizarImagem = document.getElementById("<%= hdnAtualizarImagem.ClientID %>");
                    if (!hdnAtualizarImagem) return;

                    const result = await Swal.fire({
                        title: 'Deseja substituir a imagem atual?',
                        text: 'Após clicar em "Sim", não será possível recuperar a imagem anterior.',
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonColor: '#3085d6',
                        cancelButtonColor: '#d33',
                        confirmButtonText: 'Sim',
                        cancelButtonText: 'Não'
                    });

                    if (result.isConfirmed) {
                        hdnAtualizarImagem.value = "sim";
                        botaoElement.click();
                    } else {
                        hdnAtualizarImagem.value = "nao";
                    }
                }

                function abrirModalImagem(img) {
                    document.getElementById('imgModal').src = img.src;
                    document.body.style.overflow = 'hidden';
                    document.getElementById('modalMapaImagem').style.display = 'flex';
                }

                function closeModalImagem() {
                    document.getElementById('modalMapaImagem').style.display = 'none';
                    document.body.style.overflow = 'auto';
                }
            </script>

            <script>
                window.addEventListener("message", function (event) {
                    if (event.origin !== "https://sigamapa.santoandre.sp.gov.br") return;
                    if (event.data && event.data.lat && event.data.lon) {
                        var latField = document.getElementById('<%= txtLatitude.ClientID %>');
                        var lonField = document.getElementById('<%= txtLongitude.ClientID %>');
                        var selField = document.getElementById('<%= hdfSelecao.ClientID %>');
                        if (latField) latField.value = event.data.lat;
                        if (lonField) lonField.value = event.data.lon;
                        if (selField) selField.value = 'LatLong';
                    }
                }, false);
            </script>
        </div>
    </form>
</asp:Content>
