<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CameraMonit.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.CameraMonit" %>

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
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Câmera (Alt + A)" />
                        </div>
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th><!-- Editar -->
                                    <th class="no-sort coluna-icone"></th><!-- Excluir -->
                                    <th>Nome da câmera</th>
                                    <th>Endereço</th>
                                    <th>Responsável</th>
                                    <th>Disponível na Internet?</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td>
                                                <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("NOM_CAMERA") %></td>
                                            <td><%# Eval("DSC_ENDERECO") %></td>
                                            <td><%# Eval("DSC_RESPONSAVEL") %></td>
                                            <td><%# Eval("IND_INTERNET") %></td>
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

                <div class="row" id="divEditar" runat="server">
                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px">Nome da Câmera:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomCamera" runat="server" CssClass="caixa_texto_restrita" MaxLength="50" TabIndex="1" placeholder="Digite o nome da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px">Responsável:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtDscResponsavel" runat="server" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="2" placeholder="Digite o código da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Url da Câmera:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtUrlCamera" runat="server" CssClass="caixa_texto_restrita" MaxLength="4000" TabIndex="3" placeholder="Digite o link da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Status:</div>
                    <%--(Está funcionando?)--%>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ComboBox" Width="36%" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);">
                            <asp:ListItem Value="">Selecione</asp:ListItem>
                            <asp:ListItem Value="S">Online</asp:ListItem>
                            <asp:ListItem Value="N">Offline</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Via Ou Cruzamento:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="dllGeometria" runat="server" CssClass="ComboBox" Width="36%" AutoPostBack="true" OnSelectedIndexChanged="dllGeometria_SelectedIndexChanged" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);">
                            <asp:ListItem Value="">Selecione</asp:ListItem>
                            <asp:ListItem Value="Via">Via</asp:ListItem>
                            <asp:ListItem Value="Cruzamento">Cruzamento</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;">Nome do Logradouro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomLog1" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog1_TextChanged" MaxLength="500" TabIndex="6" AutoPostBack="true" onchange="mostrarLoading();"
                            placeholder="Digite o Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog1" runat="server" ServiceMethod="GetCompletionLogradouro"
                            UseContextKey="True" CompletionSetCount="20" CompletionListCssClass="autocomplete_completionListElement_maior"
                            CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                        <asp:TextBox ID="txtCodLog1" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="row" id="divVia" runat="server">
                        <div class="col-20" style="text-align: left; font-weight: bold;">Número do Logradouro:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog1" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="7" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)"
                                onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row" id="divCruzamento" runat="server">
                        <div class="col-20" style="text-align: left; font-weight: bold;">Segundo Logradouro:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog2" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog2_TextChanged" MaxLength="500" TabIndex="8" AutoPostBack="true" onchange="mostrarLoading();"
                                placeholder="Digite o 2º Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server" ServiceMethod="GetCompletionLogradouro"
                                UseContextKey="True" CompletionSetCount="20" CompletionListCssClass="autocomplete_completionListElement_maior"
                                CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40" style="text-align: left; font-weight: bold;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="9"
                                DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold;">Ponto de Referência:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscCamera" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="1000" placeholder="Digite um ponto de referência"
                                onkeypress="javascript:return handleEnter(this, event);" TabIndex="10"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" TabIndex="11"
                                onkeypress="javascript:return handleEnter(this, event);" Text="-23," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" TabIndex="12"
                                onkeypress="javascript:return handleEnter(this, event);" Text="-46," onkeydown="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold;">Disponível na Internet?</div>
                        <%--(Vai aparecer no mapa?)--%>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlInternet" runat="server" CssClass="ComboBox" Width="100%" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="SIM">Sim</asp:ListItem>
                                <asp:ListItem Value="NÃO">Não</asp:ListItem>
                            </asp:DropDownList>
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

                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Voltar" Width="100px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />

                         <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />

                            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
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
