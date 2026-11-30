<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Batalhao.aspx.cs" Inherits="WebInterface.AreaRestrita.Seguranca.PolMilitar.Batalhao" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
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
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Batalhão (Alt + A)" />
                        </div>
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Nome do Batalhão</th>
                                    <th>Funcionamento</th>
                                    <th>Endereço</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td>
                                                <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                            <td>
                                                <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                            <td><%# Eval("NOM_POSTO") %></td>
                                            <td><%# Eval("DSC_FUNCIONAMENTO") %></td>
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
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Nome do Batalhão:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomEquipamento" runat="server" CssClass="caixa_texto_restrita" MaxLength="80" placeholder="Digite o Nome do Batalhão" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Nome do Comandante:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtComandante" runat="server" CssClass="caixa_texto_restrita" MaxLength="80" placeholder="Digite o Nome do Comandante" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Comando:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlComando" runat="server" width="36%" CssClass="ComboBox" TabIndex="3" DataTextField="DSC" DataValueField="COD"></asp:DropDownList>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Funcionamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtFuncionamento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="80" placeholder="Exemplo: 24 horas" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top:30px;">Número de Telefone:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTelefone" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o Telefone" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" onkeydown="formataTelefone(this, event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Site:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtSite" runat="server" CssClass="caixa_texto_restrita" MaxLength="200" placeholder="Digite o Site" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Nome do Logradouro:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" AutoPostBack="true" onchange="mostrarLoading();" TabIndex="7" MaxLength="500" 
                                placeholder="Exemplo: ACLIMAÇÃO" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server" ServiceMethod="GetCompletionLogradouro"
                                UseContextKey="True" CompletionSetCount="20" CompletionListCssClass="autocomplete_completionListElement_maior"
                                CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" TabIndex="8" OnTextChanged="txtNumLog_TextChanged" onchange="mostrarLoading();" AutoPostBack="true" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="9"
                                    DataTextField="DSC" DataValueField="COD" Width="100%">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação Fiscal:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="2"
                                    Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_restrita" Enabled="false" MaxLength="3"
                                Width="55px" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" TabIndex="10" MaxLength="50" placeholder="Digite a Latitude" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" TabIndex="11" MaxLength="50" placeholder="Digite a Longitude" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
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
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />

                            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                        </div>

                    </div>
                </div>
            </div>

            <%-- Modal para clique no mapa --%>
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
