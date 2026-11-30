<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true"
    CodeBehind="Entidades.aspx.cs"
    Inherits="WebInterface.AreaRestrita.FundoSocial.Entidades" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <form id="frmMasterPortal" method="post" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server"
            EnablePageMethods="true">
        </asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <!-- BOTÕES SUPERIORES -->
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

                    <asp:Label
                        CssClass="Titulo"
                        ID="lblTitulo"
                        runat="server">
                    </asp:Label>


                    <!-- =============================== -->
                    <!-- LISTAGEM -->
                    <!-- =============================== -->

                    <div class="row" id="divListar" runat="server">

                        <div class="col-100"
                            style="text-align: right; padding-bottom: 5px;">

                            <asp:Button
                                ID="btnAdicionar"
                                runat="server"
                                CssClass="botao"
                                Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);"
                                TabIndex="1"
                                CausesValidation="False"
                                OnClick="btnAdicionar_Click"
                                AccessKey="A"
                                ToolTip="Adicionar (Alt + A)" />

                        </div>


                        <div class="col-100" style="text-align: right;">

                            <table
                                id="TabelaDados1"
                                class="display DtaGrid DtaGridTable"
                                data-hf-acao="<%= hfAcao1.ClientID %>"
                                data-hf-id="<%= hfIdRegistro1.ClientID %>"
                                data-botao="<%= btnTabelaDados1.ClientID %>"
                                style="width: 100%;">

                                <thead>
                                    <tr>

                                        <th class="no-sort coluna-icone">
                                        </th>

                                        <!-- AJUSTE: coluna do icone Excluir (mesmo esquema do Banco de Alimentos) -->
                                        <th class="no-sort"></th>

                                        <th>Nome Entidade</th>

                                        <th>Endereço</th>

                                        <!-- AJUSTE: coluna de visibilidade (IND_PUBLICO) -->
                                        <th class="no-sort" style="text-align: center;">Público?</th>

                                    </tr>
                                </thead>

                                <tbody>

                                    <asp:Repeater
                                        ID="rptTabelaDados1"
                                        runat="server"
                                        OnItemDataBound="rptTabelaDados1_ItemDataBound">

                                        <ItemTemplate>

                                            <tr data-id='<%# Eval("ID") %>'>

                                                <td style="width:16px;">

                                                    <img
                                                        src="../../Includes/Icones/ico_Editar.png"
                                                        class="action-icon"
                                                        data-action="editar"
                                                        title="Editar"
                                                        style="cursor: pointer;" />

                                                </td>

                                                <!-- AJUSTE: icone Excluir -->
                                                <td style="width:16px;">

                                                    <img
                                                        src="../../Includes/Icones/ico_Desativar.png"
                                                        class="action-icon"
                                                        data-action="excluir"
                                                        title="Excluir"
                                                        style="cursor: pointer;" />

                                                </td>

                                                <td>
                                                    <%# Eval("NOM_ENTIDADE") %>
                                                </td>

                                                <td>
                                                    <%# Eval("ENDERECO") %>
                                                </td>
                                                
                                                <!-- AJUSTE: status de visibilidade (ico_Visivel / ico_Oculto) -->
                                                <td style="text-align: center;">

                                                    <asp:Image
                                                        ID="imgStatus"
                                                        runat="server" />

                                                </td>

                                            </tr>

                                        </ItemTemplate>

                                    </asp:Repeater>

                                </tbody>

                            </table>


                            <asp:HiddenField
                                ID="hfAcao1"
                                runat="server" />

                            <asp:HiddenField
                                ID="hfIdRegistro1"
                                runat="server" />

                            <asp:Button
                                ID="btnTabelaDados1"
                                runat="server"
                                OnClick="btnTabelaDados1_Click"
                                Style="display: none;" />

                        </div>

                    </div>


                    <!-- =============================== -->
                    <!-- CADASTRO / EDIÇÃO -->
                    <!-- =============================== -->

                    <div class="row" id="divEditar" runat="server">

                        <asp:TextBox
                            ID="txtID"
                            runat="server"
                            CssClass="DataGridOcultaID">
                        </asp:TextBox>

                        <asp:TextBox 
                            ID="txtTipo" 
                            runat="server" 
                            CssClass="DataGridOcultaID">
                        </asp:TextBox>


                        <!-- NOME ENTIDADE -->

                        <div class="col-20"
                            style="text-align: left; padding-top: 30px; font-weight: bold;">
                            <label
                                id="lbltxtNomEntidade"
                                for="txtNomEntidade">
                                Nome:
                            </label>
                        </div>

                        <div class="col-75"
                            style="text-align: left;">
                            <asp:TextBox
                                ID="txtNomEntidade"
                                runat="server"
                                Width="300px"
                                placeholder="Digite o nome da entidade"
                                CssClass="caixa_texto_menor"
                                MaxLength="256"
                                TabIndex="1"
                                onkeypress="javascript:return handleEnter(this, event);">
                            </asp:TextBox>
                        </div>


                        <!-- CATEGORIA -->

                        <div class="col-20"
                            style="text-align: left; padding-top: 30px; font-weight: bold;">
                            <label
                                id="lblddlCategoria"
                                for="ddlCategoria">
                                Categoria:
                            </label>
                        </div>

                        <div class="col-75"
                            style="text-align: left;">
                            <asp:DropDownList
                                    ID="ddlCategoria"
                                    runat="server"
                                    CssClass="ComboBox"
                                    TabIndex="5"
                                    DataTextField="DSC_CATEGORIA"
                                    DataValueField="ID"
                                    Width="300px"
                                    onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                        </div>


                        <!-- =============================== -->
                        <!-- ENDEREÇO -->
                        <!-- =============================== -->

                        <div class="col-50" style="padding:0;">
                            <!-- LOGRADOURO -->
                            <div class="col-40"
                                style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label
                                    id="lbltxtNomLog"
                                    for="txtNomLog">
                                    Logradouro:
                                </label>
                            </div>

                            <div class="col-60"
                                style="text-align: left;">
                                <asp:TextBox
                                    ID="txtNomLog"
                                    runat="server"
                                    Width="300px"
                                    CssClass="caixa_texto_menor"
                                    OnTextChanged="txtNomLog_TextChanged"
                                    MaxLength="500"
                                    placeholder="Exemplo: ACLIMAÇÃO"
                                    TabIndex="3"
                                    onkeypress="javascript:return handleEnter(this, event);"
                                    onchange="mostrarLoading();"
                                    AutoPostBack="true">
                                </asp:TextBox>

                                <cc1:AutoCompleteExtender
                                    ID="AutoCompleteExtender1"
                                    TargetControlID="txtNomLog"
                                    runat="server"
                                    ServiceMethod="GetCompletionLogradouro"
                                    UseContextKey="True"
                                    CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />

                                <asp:TextBox
                                    ID="txtCodLog"
                                    runat="server"
                                    Visible="false">
                                </asp:TextBox>

                            </div>


                            <!-- NÚMERO -->

                            <div class="col-40"
                                style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label
                                    id="lbltxtNumLogradouro"
                                    for="txtNumLogradouro">
                                    Número:
                                </label>
                            </div>

                            <div class="col-60"
                                style="text-align: left;">
                                <asp:TextBox
                                    ID="txtNumLogradouro"
                                    runat="server"
                                    Width="150px"
                                    CssClass="caixa_texto_menor"
                                    MaxLength="10"
                                    placeholder="Somente Nº"
                                    onkeyup="formataInteiro(this,event)"
                                    TabIndex="4"
                                    onkeypress="javascript:return handleEnter(this, event);">
                                </asp:TextBox>
                            </div>


                            <!-- BAIRRO -->

                            <div class="col-40"
                                style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label
                                    id="lblddlBairro"
                                    for="ddlBairro">
                                    Bairro:
                                </label>
                            </div>

                            <div class="col-60"
                                style="text-align: left;">
                                <asp:DropDownList
                                    ID="ddlBairro"
                                    runat="server"
                                    CssClass="ComboBox"
                                    TabIndex="5"
                                    Width="300px"
                                    DataTextField="DSC"
                                    DataValueField="COD"
                                    onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                            </div>


                            <!-- AJUSTE: visibilidade ao publico (IND_PUBLICO = 1 visivel / 0 oculto) -->
                            <div id="divPublico" runat="server">
                                <div class="col-40"
                                    style="text-align: left; font-weight: bold; padding-top: 30px;">
                                    <label
                                        id="lblddlPublico"
                                        for="ddlPublico">
                                        Visível ao Público:
                                    </label>
                                </div>

                                <div class="col-60"
                                    style="text-align: left;">                                    
                                    <asp:DropDownList
                                        ID="ddlPublico"
                                        runat="server"
                                        CssClass="ComboBox"
                                        Width="300px"
                                        TabIndex="8"
                                        autopostback="true"
                                        onkeypress="javascript:return handleEnter(this, event);">
                                        <asp:ListItem Value="">Selecione</asp:ListItem>
                                        <asp:ListItem Value="1">Sim</asp:ListItem>
                                        <asp:ListItem Value="0">Não</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                            </div>


                            <!-- LATITUDE -->
                            <div class="col-40"
                                style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <!-- AJUSTE: label no padrão "lbl + id do campo" para a validação destacar em vermelho -->
                                <label
                                    id="lbltxtDscLatitude"
                                    for="txtDscLatitude">
                                    Latitude:
                                </label>
                            </div>

                            <div class="col-60"
                                style="text-align: left;">
                                <asp:TextBox
                                    ID="txtDscLatitude"
                                    runat="server"
                                    Width="150px"
                                    CssClass="caixa_texto_menor"
                                    MaxLength="50"
                                    placeholder="Digite a Latitude"
                                    TabIndex="6"
                                    Text="-23,"
                                    oninput="formataCoordenadas(this, event)">
                                </asp:TextBox>
                            </div>


                            <!-- LONGITUDE -->

                            <div class="col-40"
                                style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <!-- AJUSTE: label no padrão "lbl + id do campo" para a validação destacar em vermelho -->
                                <label
                                    id="lbltxtDscLongitude"
                                    for="txtDscLongitude">
                                    Longitude:
                                </label>
                            </div>

                            <div class="col-60"
                                style="text-align: left;">
                                <asp:TextBox
                                    ID="txtDscLongitude"
                                    runat="server"
                                    Width="150px"
                                    CssClass="caixa_texto_menor"
                                    MaxLength="50"
                                    placeholder="Digite a Longitude"
                                    TabIndex="7"
                                    Text="-46,"
                                    oninput="formataCoordenadas(this, event)">
                                </asp:TextBox>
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


                        <!-- MAPA -->

                        <div class="col-50" style="padding:0;">
                            <div
                                class="row"
                                id="divMapa"
                                runat="server"
                                clientidmode="Static">
                                <div
                                    class="col-100"
                                    style="text-align: center; font-weight: bold;">
                                    <%-- AJUSTE: o iframe tem runat="server" e o ASP.NET NÃO avalia
                                         expressões inline (code render blocks) dentro de atributos de
                                         controles de servidor — o src era enviado literalmente ao sigamapa
                                         e o mapa abria sempre na posição padrão. O endereço agora é
                                         montado no code-behind (Entidades_PreRender / MontarUrlMapa). --%>
                                    <iframe
                                        id="ifrmMapa"
                                        runat="server"
                                        src="about:blank"
                                        style="border: none; width: 100%; min-height: 400px;">
                                    </iframe>

                                    <asp:Label ID="lblEnderecoAproximado" runat="server" Visible="false"
                                            style="display: block; margin-top: 8px; padding: 8px 12px; background: #f0f7ee; border-left: 3px solid #4a7c2f; color: #333; font-size: 0.9em;"></asp:Label>

                                </div>
                            </div>
                        </div>


                        <!-- BOTÃO MAPA -->

                        <div class="col-100"
                            style="text-align: center;">

                            <asp:Button
                                ID="btnAcao"
                                runat="server"
                                CssClass="DataGridOcultaID"
                                CausesValidation="False"
                                OnClick="btnMapa_Click"
                                OnClientClick="mostrarLoading()" />

                            <asp:Button
                                ID="btnAlertRadio"
                                runat="server"
                                CssClass="botao"
                                Text="Ver Mapa"
                                Width="100px"
                                TabIndex="8"
                                onkeypress="javascript:return handleEnter(this, event);"
                                AccessKey="M"
                                CausesValidation="False"
                                OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtID').value).then(result => { if (!result || !result.value) { return; } if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfCliqueMapa').value = ''; document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'CliqueMapa'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click(); } });" />

                            <asp:HiddenField
                                ID="hdfSelecao"
                                runat="server" />

                            <!-- AJUSTE: marcado com "1" pelo postMessage do iframe quando o usuário clica no mapa do modal -->
                            <asp:HiddenField
                                ID="hdfCliqueMapa"
                                runat="server" />

                        </div>


                        <!-- BOTÕES -->

                        <div
                            id="divBotoesMapa"
                            runat="server"
                            class="col-100"
                            style="text-align: center;">

                            <asp:Button
                                ID="btnMapa"
                                runat="server"
                                CssClass="botao"
                                Text="Alterar"
                                Width="100px"
                                CausesValidation="False"
                                OnClick="btnMapa_Click"
                                onkeypress="javascript:return handleEnter(this, event);"
                                OnClientClick="mostrarLoading()" />

                            <asp:Button
                                ID="btnAcaoMapa"
                                runat="server"
                                CssClass="botao"
                                Text="Acao"
                                Width="100px"
                                CausesValidation="False"
                                OnClick="btnAcao_Click"
                                onkeypress="javascript:return handleEnter(this, event);"
                                OnClientClick="mostrarLoading()" />

                        </div>

                    </div>

                </div>

            </div>

        </div>


        <!-- AJUSTE (novo fluxo de exclusão): acionador oculto disparado pelo
             popup de confirmação exibido sobre a própria tabela -->
        <asp:Button ID="btnConfirmarExclusao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnConfirmarExclusao_Click" Style="display: none;" />

        <!-- =============================== -->
        <!-- MODAL MAPA -->
        <!-- =============================== -->

        <div id="modalMapa" class="modal">

            <div class="modal-content">

                <span
                    class="modal-close"
                    onclick="closeModal()">×</span>

                <div
                    class="modal-header"
                    id="modalMapaHeader">

                    <label
                        id="tituloModalMapa"
                        style="font-size: 14px;">

                        Clique no local desejado

                    </label>

                </div>

                <div
                    class="col-100"
                    style="text-align: center; font-weight: bold;">

                    <iframe
                        id="mapaClique"
                        src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Clica_Lat_Long.php"
                        style="border: none; width: 100%; min-height: 600px;">
                    </iframe>

                    <br />
                    <br />

                    <asp:Button
                        ID="btnOkCliqueMapa"
                        runat="server"
                        CssClass="botao"
                        Text="Ok"
                        Width="100px"
                        CausesValidation="False"
                        onkeypress="javascript:return handleEnter(this, event);"
                        OnClick="btnOkMapa_Click" />

                    <asp:Button
                        ID="btnVerCliqueMapa"
                        runat="server"
                        Text=""
                        Style="display: none;"
                        CausesValidation="False"
                        OnClick="btnCliqueMapa_Click" />

                </div>

            </div>

        </div>


        <!-- AJUSTE: abre o modal do mapa de clique (o .cs chama abrirModalMapaClique()) -->
        <script type="text/javascript">

            function abrirModalMapaClique() {

                if (typeof openModal === 'function') { openModal(); return; }

                var modal = document.getElementById('modalMapa');

                if (modal) { modal.style.display = 'block'; }

            }

        </script>


        <!-- MENSAGEM DO MAPA -->

        <script>

            window.addEventListener("message", function (event) {

                if (event.data && event.data.lat && event.data.lon) {

                    document.getElementById('<%= txtDscLatitude.ClientID %>').value = event.data.lat;

                    document.getElementById('<%= txtDscLongitude.ClientID %>').value = event.data.lon;

                    // AJUSTE: confirma que o usuário clicou no mapa (exigido pelo Ok do modal)
                    document.getElementById('<%= hdfCliqueMapa.ClientID %>').value = '1';

                }

            }, false);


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

    </form>

</asp:Content>