<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Equipamentos.aspx.cs" Inherits="WebInterface.AreaRestrita.Cultura.Equipamentos" %>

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
                                        <!-- Desativar -->
                                        <th>Nome do Equipamento</th>
                                        <th>Complemento do Nome</th>
                                        <th>Endereço</th>
                                        <th>Ativo?</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Desativar.png" class="action-icon" data-action="excluir" title="Desativar" style="cursor: pointer;" /></td>
                                                <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                                <td><%# Eval("NOM_NOME_COMPLETO") %></td>
                                                <td><%# Eval("ENDERECO") %></td>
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

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Equipamento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254" placeholder="Digite o Nome do Equipamento" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" Style="display: none"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Complemento do Nome:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtComplemento" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="254" placeholder="Digite o complemento(se houver)" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo do Equipamento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:DropDownList ID="ddlTipoEquipamento" runat="server" CssClass="ComboBox"
                                DataTextField="DSC" DataValueField="COD" Width="150px" TabIndex="3">
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Horario de Funcionamento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtFuncionamento" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="254" placeholder="Digite o Horário" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">E-mail(s) para Contato:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtEmail" runat="server" Width="300px" CssClass="caixa_texto_menor" placeholder="Digite o(s) E-mail(s)" TabIndex="5" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '150', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'MultiLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefone(s) para Contato:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtTelefone" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="30" placeholder="Digite o(s) Telefone(s)" TabIndex="6" onkeydown="return formataTelefone(this, event);" onfocus="mostrarTooltip(this, `Digite 'R' para ramal`, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 50px;">Descrição do Equipamento:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtDescricao" runat="server" Width="300px" MaxLength="1000"
                                CssClass="caixa_texto_menor" Height="100px" TextMode="MultiLine"
                                placeholder="Descreva brevemente o equipamento mencionado acima." TabIndex="7" ></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 50px;">Observações:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtObservacao" runat="server" Width="300px" MaxLength="1000"
                                CssClass="caixa_texto_menor" Height="100px" TextMode="MultiLine"
                                placeholder="Descreva se houver alguma observação sobre o equipamento mencionado acima." TabIndex="8"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Site 1:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtSite1" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="150" placeholder="Digite o site" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Site 2:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtSite2" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="150" placeholder="Digite outro site(se houver)" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>


                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do logradouro:</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="11" AutoPostBack="true" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading()"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do logradouro:</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Somente Nº" TabIndex="12" onkeyup="formataInteiro(this,event)" AutoPostBack="true" onkeypress="javascript:return handleEnter(this, event);" OnTextChanged="txtNumLog_TextChanged" onchange="mostrarLoading()"></asp:TextBox>
                            </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro do equipamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="13">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação fiscal:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="2"
                                    Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="3"
                        Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_menor" Enabled="false" MaxLength="3"
                        Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="14" onkeypress="javascript:return handleEnter(this, event);" Text="-23," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);" Text="-46," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>
                        <div id="divAtiva" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Equipamento ativo?</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtiva" runat="server" CssClass="ComboBox" Width="150px" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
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
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" Text="Acao" Width="100px"
                                TabIndex="17" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="18" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        </div>

                        <div id="divBotao" runat="server" class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Desativar" Width="100px"
                                CausesValidation="False" OnClick="btnExcluir_Click" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Desativar" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalDesativacao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />
                            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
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
                </div>
            </div>

            <%-- Ouvinte para "clique no mapa" --%>
            <script type="text/javascript">
                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                        document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);
            </script>

        </div>
    </form>
</asp:Content>
