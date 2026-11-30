<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="BaseSAMU.aspx.cs" Inherits="WebInterface.AreaRestrita.Saude.BaseSAMU" %>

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
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                <div class="row" id="divListar" runat="server">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Equipamento (Alt + A)" />
                    </div>

                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Desativar -->
                                <th>Nome do Equipamento</th>
                                <th>Gestão</th>
                                <th>Endereço</th>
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
                                            <img src="../../Includes/Icones/ico_Desativar.png" class="action-icon" data-action="excluir" title="Desativar" style="cursor: pointer;" /></td>
                                        <td><%# Eval("NOM_EQUIPAMENTO") %></td>
                                        <td><%# Eval("GESTAO") %></td>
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
                <div class="row" style="background-color: #f4f4f4;" id="divEditar" runat="server">
                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do equipamento:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomEquipamento" runat="server" placeholder="Digite o nome do equipamento" CssClass="caixa_texto_restrita" MaxLength="254" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do diretor clínico:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomDiretorClin" runat="server" placeholder="Digite o nome do diretor" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Telefone:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumTelefone" runat="server" CssClass="caixa_texto_restrita" Width="36%" MaxLength="15" placeholder="Digite o Telefone" TabIndex="3" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Tipo 1 de ambulância:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTpoAmbulancia1" runat="server" placeholder="Digite o tipo 1 de ambulância" CssClass="caixa_texto_restrita" MaxLength="254" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Tipo 2 de ambulância:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTpoAmbulancia2" runat="server" placeholder="Digite o tipo 2 de ambulância" CssClass="caixa_texto_restrita" MaxLength="254" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Fluxo de clientela:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlFluxoClientela" runat="server" CssClass="ComboBox" TabIndex="6" Width="36%"
                            DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Horário de funcionamento:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlHorarioFunc" runat="server" CssClass="ComboBox" TabIndex="7" Width="36%"
                            DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Gestão:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlGestao" runat="server" CssClass="ComboBox" TabIndex="8" Width="36%"
                            DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomLog" runat="server" Width="36%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="254" placeholder="Exemplo: ACLIMAÇÃO"
                            TabIndex="9" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" Onchange="mostrarLoading();"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                        <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNumLog" runat="server" Width="18%" CssClass="caixa_texto_restrita" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)"
                            TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" OnTextChanged="txtNumLog_TextChanged" AutoPostBack="true" Onchange="mostrarLoading();"></asp:TextBox>
                    </div>
                    
                    <div class="col-50" style="padding: 0">
                        <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="11" Width="100%"
                                DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação Fiscal:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="2"
                                Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div id="divAtivo" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Ativo?</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlAtivo" runat="server" CssClass="ComboBox" Width="50%" TabIndex="14" OnSelectedIndexChanged="ddlAtivo_SelectedIndexChanged" AutoPostBack="true" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Sim</asp:ListItem>
                                    <asp:ListItem Value="N">Não</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                            style="border: none; width: 100%; min-height: 400px;"></iframe>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="14" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />

                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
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
