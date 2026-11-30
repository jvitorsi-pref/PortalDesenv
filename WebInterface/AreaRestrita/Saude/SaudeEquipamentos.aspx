<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="SaudeEquipamentos.aspx.cs" Inherits="WebInterface.AreaRestrita.Saude.SaudeEquipamentos" %>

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
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>

                    <div class="row" id="divListar" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Novo Agrupamento (Alt + A)" />
                        </div>

                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Nome do Equipamento</th>
                                    <th>Funcionamento</th>
                                    <th>Tipo do Equipamento</th>
                                    <th>Endereço</th>
                                    <th class="no-sort coluna-icone">Ativo?</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td style="width: 16px;">
                                                <img src="../../../Includes/Icones/ico_Desativar.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                            <td><%# Eval("FUNCIONAMENTO") %></td>
                                            <td><%# Eval("DSC_TIPO") %></td>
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

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" Width="100%" runat="server" CssClass="caixa_texto_restrita" MaxLength="256" placeholder="Digite o nome do Equipamento" TabIndex="1"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" Style="display: none;"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo do equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlTpoEquipamento" runat="server" CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="36%" TabIndex="2"
                                OnSelectedIndexChanged="ddlTpoEquipamento_SelectedIndexChanged" OnChange="mostrarLoading();" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>

                        <div id="divAtendimento" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Atendimento:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtendimento" runat="server" CssClass="ComboBox" TabIndex="12" Width="36%" OnSelectedIndexChanged="ddlAtendimento_SelectedIndexChanged"
                                    AutoPostBack="true" onchange="mostrarLoading();">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="SUS Estadual">SUS Estadual</asp:ListItem>
                                    <asp:ListItem Value="Particular">Particular</asp:ListItem>
                                    <asp:ListItem Value="Hospital da Mulher">Hospital da Mulher</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div id="divCategSite" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-50" style="padding: 0;">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Categoria:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="ComboBox" TabIndex="9" Width="100%">
                                        <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                        <asp:ListItem Value="Pronto Socorro Geral">Pronto Socorro Geral</asp:ListItem>
                                        <asp:ListItem Value="Hospital Geral">Hospital Geral</asp:ListItem>
                                        <asp:ListItem Value="Hospital Dia">Hospital Dia</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-50" style="padding: 0;">
                                <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Site:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtDscSite" Width="100%" runat="server" CssClass="caixa_texto_restrita" MaxLength="256" placeholder="Digite o nome do Equipamento" TabIndex="3"
                                        onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefones:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscTelefones" runat="server" CssClass="caixa_texto_restrita" MaxLength="256" Width="100%" placeholder="Digite os telefones" TabIndex="4" onkeydown="formataTelefones(this, 256, event)" TextMode="MultiLine" Height="100px"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Ramais:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscRamal" runat="server" CssClass="caixa_texto_restrita" MaxLength="256" Width="100%" placeholder="Digite os ramais" TabIndex="5" TextMode="MultiLine" Height="100px"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div id="divTotalLeitosInter" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Total de leitos de internação:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscTotalLeitosInter" runat="server" CssClass="caixa_texto_restrita" Width="36%" MaxLength="256" onkeyup="formataInteiro(this,event)" placeholder="Somente números" TabIndex="6"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div id="divTotalLeitosUti" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Total de leitos de UTI:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscTotalLeitosUti" runat="server" CssClass="caixa_texto_restrita" Width="36%" MaxLength="256" onkeyup="formataInteiro(this,event)" placeholder="Somente números" TabIndex="7"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div id="divObsLeitosUti" runat="server" class="col-100" style="padding: 0">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Observação sobre os leitos de UTI:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtDscObsLeitosUti" runat="server" CssClass="caixa_texto_restrita" MaxLength="256" placeholder="Digite a observação" TabIndex="8"
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div id="divGestaoFuncFlux" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Gestão:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:DropDownList ID="ddlGestao" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="36%" TabIndex="2">
                                </asp:DropDownList>
                            </div>

                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Funcionamento:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:DropDownList ID="ddlFuncionamento" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="36%" TabIndex="10">
                                </asp:DropDownList>
                            </div>

                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Fluxo clientela:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:DropDownList ID="ddlFluxoClientela" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="36%" TabIndex="11">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div id="divAtivoInativo" runat="server" class="col-100" style="padding: 0;">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Ativo?</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtivo" runat="server" CssClass="ComboBox" TabIndex="12" Width="36%">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Ativo</asp:ListItem>
                                    <asp:ListItem Value="N">Inativo</asp:ListItem>
                                </asp:DropDownList>
                                <asp:ImageButton ID="MsgInformativa" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="MsgInformativa_Click" ToolTip="Ajuda" TabIndex="13"/>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" onchange="mostrarLoading();" AutoPostBack="true" Width="100%"
                                    MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server" ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement" CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="20" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)"
                                    TabIndex="14" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                                    DataTextField="DSC" DataValueField="COD" Width="100%" TabIndex="15">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="16"
                                    onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="17"
                                    onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>


                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="18" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                                if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                                else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />

                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading();" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>
                    </div>

                    <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Desativar" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalDesativacao().then(function(result) { 
                                if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnDesativar').click(); }
                                else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnDesativar').click(); } }); return false; " />

                            <asp:Button ID="btnDesativar" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnDesativar_Click" />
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

        <%-- Função para clique no mapa --%>
        <script>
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

