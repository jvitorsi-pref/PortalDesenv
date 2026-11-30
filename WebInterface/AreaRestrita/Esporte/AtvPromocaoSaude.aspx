<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AtvPromocaoSaude.aspx.cs" Inherits="WebInterface.AreaRestrita.Esporte.AtvPromocaoSaude" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                    <div class="col-100">
                        <div class="row" id="divListar" runat="server">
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
                                            <th>Modalidade</th>
                                            <th>Local</th>
                                            <th>Endereço</th>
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
                                                    <td><%# Eval("MODALIDADE_DESCRICAO") %></td>
                                                    <td><%# Eval("DSC_LOCAL") %></td>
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
                        </div>
                    </div>
                </div>

                <div class="row" id="divEditar" runat="server">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Modalidade:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:DropDownList ID="ddlModalidade" runat="server" CssClass="ComboBox" TabIndex="1"
                            DataTextField="DSC_DESCRICAO" DataValueField="ID" Width="300px" onkeypress="javascript:return handleEnter(this, event); ">
                        </asp:DropDownList>
                        <asp:TextBox ID="txtTipo" runat="server" Style="display: none;"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Local da atividade:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscLocal" runat="server" placeholder="Digite o Local da atividade" onkeypress="javascript:return handleEnter(this, event); " Width="300px" CssClass="caixa_texto_menor" MaxLength="150" TabIndex="2"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Domínio:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:DropDownList ID="ddlDominio" runat="server" CssClass="ComboBox" TabIndex="3"
                            DataTextField="DSC_DESCRICAO" DataValueField="ID" Width="300px" onkeypress="javascript:return handleEnter(this, event); ">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefone:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtNumTelefone" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite o(s) Telefone(s)" TabIndex="4" onkeydown="return formataTelefone(this,event)" onfocus="mostrarTooltip(this, `Digite 'R' para ramal`, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Email:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscEmail" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="150" placeholder="Digite o(s) E-mail(s)" TabIndex="5" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '254', event);" onkeypress="javascript:return handleEnter(this, event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);"></asp:TextBox>
                        <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Informações:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDscInformacao" runat="server" Width="500px" Height="200px" TabIndex="6"
                            CssClass="caixa_texto_menor" TextMode="MultiLine" placeholder="Breve descrição."
                            onkeyup="limitTextLength(this, 1000)" onkeypress="javascript:return handleEnter(this, event); ">
                        </asp:TextBox>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscEndereco" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtDscEndereco_TextChanged" MaxLength="500" onchange="mostrarLoading();" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscEndereco" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLogradouro" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="9"
                                DataTextField="DSC" DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event); ">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="10" Text="-23," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="11" Text="-46," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="row" id="divMapa" runat="server" clientidmode="Static">
                            <div class="col-100" style="text-align: center; font-weight: bold;">
                                <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                    style="border: none; width: 100%; min-height: 400px;"></iframe>
                            </div>
                        </div>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                            OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {
                                            if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>



                    <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />

                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />

                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px" CausesValidation="False"
                            OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                                if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                                else {document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false;" />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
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
                // Limita os caracteres de um input multiline
                function limitTextLength(textBox, maxLength) {
                    if (textBox.value.length > maxLength) {
                        textBox.value = textBox.value.substring(0, maxLength);
                    }
                }

                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtDscLatitude.ClientID %>').value = event.data.lat;
                    document.getElementById('<%= txtDscLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);
            </script>

        </div>
    </form>
</asp:Content>

