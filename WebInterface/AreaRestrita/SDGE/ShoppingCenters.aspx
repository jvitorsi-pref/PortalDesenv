<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ShoppingCenters.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.ShoppingCenters" %>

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
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">
                        <br />
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                    </h2>
                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar shopping center (Alt + A)" />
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
                                        <!-- Excluir -->
                                        <th>Nome do Shopping</th>
                                        <th>Nome da Administradora</th>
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
                                                <td><%# Eval("NOM_SHOPPING") %></td>
                                                <td><%# Eval("NOM_ADMINISTRADORA") %></td>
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

                    <div class="row" style="background-color: #f4f4f4;" id="divEditar" runat="server">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do shopping:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomShopping" runat="server" placeholder="Digite o nome do shopping" CssClass="caixa_texto_restrita" MaxLength="200" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome da administradora:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomAdministradora" runat="server" placeholder="Digite o nome da administradora" CssClass="caixa_texto_restrita" MaxLength="200" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Descrição de funcionamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscFuncionamento" runat="server" placeholder="Digite a descrição de funcionamento" CssClass="caixa_texto_restrita" MaxLength="200" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Ano de inauguração:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtAnoInauguracao" runat="server" Width="18%" placeholder="Somente Nº" CssClass="caixa_texto_restrita" MaxLength="4" onkeyup="formataInteiro(this,event)" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Número de vagas para veículos:</div>
                            <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                                <asp:TextBox ID="txtNumVagasVeic" runat="server" Width="100%" placeholder="Somente Nº" CssClass="caixa_texto_restrita" MaxLength="5" onkeyup="formataInteiro(this,event)" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Contêm acessibilidade?</div>
                            <div class="col-60" style="text-align: left; padding-right:0;">
                                <asp:DropDownList ID="ddlAcessibilidade" runat="server" CssClass="ComboBox" Width="100%" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="0">Sim</asp:ListItem>
                                    <asp:ListItem Value="1">Não</asp:ListItem>
                                    <asp:ListItem Value="2">N/A</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Contêm bicicletário?</div>
                            <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                                <asp:DropDownList ID="ddlBicicletario" runat="server" CssClass="ComboBox" Width="100%" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="0">Sim</asp:ListItem>
                                    <asp:ListItem Value="1">Não</asp:ListItem>
                                    <asp:ListItem Value="2">N/A</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Contêm ponto de recarga de veículo?</div>
                            <div class="col-60" style="text-align: left; padding-right:0;">
                                <asp:DropDownList ID="ddlPtoRecargaVeic" runat="server" CssClass="ComboBox" Width="100%" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="0">Sim</asp:ListItem>
                                    <asp:ListItem Value="1">Não</asp:ListItem>
                                    <asp:ListItem Value="2">N/A</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Números de telefone:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNumTelefones" runat="server" Height="100px" CssClass="caixa_texto_restrita" TextMode="MultiLine" onkeydown="formataTelefones(this, 128, event);" placeholder="Digite os números de telefone" TabIndex="9"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">URL do site oficial:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtUrlSiteOfc" runat="server" placeholder="Digite a URL do site oficial" CssClass="caixa_texto_restrita" MaxLength="200" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Email de contato:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscEmailContato" runat="server" Width="36%" placeholder="Digite o email de contato" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="11" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '100', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div class="col-50" style="padding: 0">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscEndereco" runat="server" CssClass="caixa_texto_restrita" Width="100%" OnTextChanged="txtDscEndereco_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscEndereco" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogradouro" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="14" Width="100%"
                                    DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtCodBairro" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="18" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                                OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {
                                            if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        </div>

                        <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">

                            <div class="col-100" style="text-align: center;">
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
                        style="border: none; width:  100%; min-height: 600px;"></iframe>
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

    </form>
</asp:Content>




