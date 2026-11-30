<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Radares.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Radares.Radares" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" EnableScriptGlobalization="true"></asp:ScriptManager>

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
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Radar (Alt + A)" />
                        </div>
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Local</th>
                                    <th>Especie</th>
                                    <th>Sentido</th>
                                    <th>Endereço</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("DSC_LOCAL") %></td>
                                            <td><%# Eval("DSC_ESPECIE") %></td>
                                            <td><%# Eval("DSC_SENTIDO") %></td>
                                            <td><%# Eval("ENDERECO") %></td>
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
                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="ddlEspecie" id="lblddlEspecie">Espécie:</label> 
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlEspecie" runat="server" CssClass="ComboBox" Width="100%" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"
                                OnSelectedIndexChanged="ddlEspecie_SelectedIndexChanged" AutoPostBack="true" onchange="mostrarLoading();">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="PROIBIÇÃO DE CAMINHÕES">Proibição de caminhões</asp:ListItem>
                                <asp:ListItem Value="SEMÁFORO VERMELHO - FAIXA PEDESTRE">Semáforo vermelho - Faixa pedestre</asp:ListItem>
                                <asp:ListItem Value="VELOCIDADE">Velocidade</asp:ListItem>
                                <asp:ListItem Value="VELOCIDADE LOMBADA ELETRÔNICA">Velocidade - Lombada eletrônica</asp:ListItem>
                                <asp:ListItem Value="VELOCIDADE - SEMÁFORO VERMELHO - PARADA FAIXA DE PEDESTRE">Velocidade - Semáforo vermelho - Parada faixa de pedestre</asp:ListItem>
                                <asp:ListItem Value="FISCALIZAÇÃO POR CÂMERAS DE VÍDEO MONITORAMENTO">Fiscalização por câmeras de vídeo monitoramento</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div id="divEspecieCamera" runat="server" visible="false">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscTpoCamera" id="lbltxtDscTpoCamera">Tipo de câmera:</label> 
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscTpoCamera" runat="server" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="2" placeholder="Digite o tipo da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscMarca" id="lbltxtDscMarca">Marca:</label> 
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscMarca" runat="server" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="3" placeholder="Digite a marca da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscModelo" id="lbltxtDscModelo">Modelo:</label>
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscModelo" runat="server" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="4" placeholder="Digite o modelo da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscTpoFiscalizacao" id="lbltxtDscTpoFiscalizacao">Tipo de fiscalização:</label>
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscTpoFiscalizacao" runat="server" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="5" placeholder="Digite o tipo de fiscalização" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscAbrangencia" id="lbltxtDscAbrangencia">Abrangência:</label>
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscAbrangencia" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="6" placeholder="Digite a abrangência da fiscalização" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div id="divEspecieVelocidade" runat="server" visible="false">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtMaxKMh" id="lbltxtMaxKMh">Máximo de KM/h:</label>
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtMaxKMh" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="7" placeholder="KM/h" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Local:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtLocalRadar" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" Width="100%" placeholder="Digite o Local do Radar" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" Style="display: none;"></asp:TextBox>
                        </div>
                        
                        <%-- 1 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Sentido:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtSentido" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="9" placeholder="Digite o Sentido" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">
                                <label for="txtTipoRadar" id="lbltxtTipoRadar">Tipo:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTipoRadar" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="100" placeholder="Tipo do Radar" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <%-- 2 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Registro INMETRO:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtRegInmetro" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="11" placeholder="Digite o Registro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Número de Série:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumSerieFab" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="12" placeholder="Digite o número" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <%-- 3 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="ddlSituacao" id="lblddlSituacao">Situação:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="ComboBox" Width="100%" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="">Selecione</asp:ListItem>
                                    <asp:ListItem Value="ATIVO">ATIVO</asp:ListItem>
                                    <asp:ListItem Value="INATIVO">DESATIVADO</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Data de Instalação:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDtaInstalacao" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Ex:01/02/2023" onkeyup="formataData(this,event)" MaxLength="10" TabIndex="14" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaInstalacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                            </div>
                        </div>

                        <%-- 4 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número Interno:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumInterno" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="15" onkeyup="formataInteiro(this,event)" placeholder="Somente Nº" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Número de Faixas:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtFaixas" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="16" onkeyup="formataInteiro(this,event)" placeholder="Somente Nº" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Site:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtSite" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="255" TabIndex="17" placeholder="Digite o Site" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Link Planilha:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtLinkPLa" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="18" placeholder="Digite o Link da Planilha" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-50" style="padding: 0">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="dllGeometria" id="lbldllGeometria">Via Ou Cruzamento:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="dllGeometria" runat="server" CssClass="ComboBox" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="dllGeometria_SelectedIndexChanged" TabIndex="19">
                                    <asp:ListItem Value="">Selecione</asp:ListItem>
                                    <asp:ListItem Value="Via">Via</asp:ListItem>
                                    <asp:ListItem Value="Cruzamento">Cruzamento</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtNomLog" id="lbltxtNomLog">Nome do Logradouro:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" onchange="mostrarLoading();"
                                    AutoPostBack="true" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="20" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="row" id="divVia" runat="server">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                    <label for="txtNumLog" id="lbltxtNumLog">Número do Logradouro:</label> 
                                </div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNumLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="21" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row" id="divCruzamento" runat="server">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                    <label for="txtNomLog2" id="lbltxtNomLog2">Segundo Logradouro:</label> 
                                </div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNomLog2" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog2_TextChanged" MaxLength="500" onchange="mostrarLoading();"
                                        AutoPostBack="true" placeholder="Digite apenas o nome do Segundo logradouro. Exemplo:ACLIMAÇÂO" TabIndex="22" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server"
                                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                        CompletionListCssClass="autocomplete_completionListElement"
                                        CompletionListItemCssClass="autocomplete_listItem"
                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                    <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="23" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="24" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe id="iframeMapa" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="25" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                                OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {
                                            if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        </div>
                    </div>


                    <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                           
                        </div>
                    </div>

                </div>
            </div>

            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />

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


            <script>
                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtDscLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtDscLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);
            </script>

            <script>
                function focusOnEnter(event, targetId) {
                    if (event.key === "Enter") {
                        event.preventDefault(); // Impede o envio padrão do formulário
                        document.getElementById(targetId).focus(); // Foca no botão de pesquisa
                    }
                };

                function restrictInput(element, initialValue) {
                    const currentValue = element.value;
                    const decimalPart = currentValue.split(',')[1];

                    if (currentValue.indexOf(initialValue) !== 0) {
                        // Se não começar com o valor inicial, mantém apenas a parte decimal
                        if (decimalPart) {
                            element.value = initialValue + decimalPart;
                        } else {
                            // Se não houver parte decimal, volta ao valor inicial completo
                            element.value = initialValue;
                        }
                    }
                };

                function calcularSoma() {
                    var textBox1 = parseInt(document.getElementById("txtCarros").value) || 0;
                    var textBox2 = parseInt(document.getElementById("txtMoto").value) || 0;
                    var textBox3 = parseInt(document.getElementById("txtCaminhao").value) || 0;
                    var textBox4 = parseInt(document.getElementById("txtOnibus").value) || 0;

                    var soma = textBox1 + textBox2 + textBox3 + textBox4;

                    document.getElementById("resultadoSoma").value = soma;
                };

                //funções JS de validação
                function dispararSwal(mensagens, campos) {  
                    return Swal.fire({
                        title: 'Atenção!',
                        html: mensagens,
                        icon: 'warning',
                        didClose: () => {
                            destacarCampos(campos)
                        }
                    })
                }

                function swalConfirm() {
                    Swal.fire({
                      title: "Tem certeza que deseja excluir o registro?",
                      showDenyButton: true,
                      confirmButtonText: 'Sim',
                      denyButtonText: 'Cancelar'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            var botao = document.getElementById('<%= btnExcluir.ClientID %>');
                                botao.click();
                        }
                    });
                }

                function destacarCampos(campos) {
                    console.log(campos)
                    if (typeof campos === "string") {
                        campos = JSON.parse(campos);
                    }
                    
                    if (!campos || campos.length === 0) return;

                    campos.forEach(id => {
                        const label = document.getElementById('lbl' + id);

                        if (label) {
                            label.style.color = "red";

                            if (!label.innerText.includes("*")) {
                                label.innerText += " *";
                            }
                        }
                    });
                }

                document.getElementById('<%= txtDscLatitude.ClientID %>').addEventListener("change", function() {
                    var lat = document.getElementById('<%= txtDscLatitude.ClientID %>').value;
                    var lng = document.getElementById('<%= txtDscLongitude.ClientID %>').value;
                    if (lat && lng) atualizarMapa(lat, lng);
                });

                document.getElementById('<%= txtDscLongitude.ClientID %>').addEventListener("change", function() {
                    var lat = document.getElementById('<%= txtDscLatitude.ClientID %>').value;
                    var lng = document.getElementById('<%= txtDscLongitude.ClientID %>').value;
                    if (lat && lng) atualizarMapa(lat, lng);
                });

                function atualizarMapa(latitude, longitude) {

                    if (!latitude || !longitude) return;

                    var iframe = document.getElementById('iframeMapa');
                    var url = 'https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=' + latitude + '&long=' + longitude;
                    console.log(url)
                    iframe.src = url;
                }
            </script>

        </div>
    </form>
</asp:Content>
