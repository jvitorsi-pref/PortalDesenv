<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AntenasTelefonia.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.AntenasTelefonia" %>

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
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>
                </h2>

                <div class="row" id="divListar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Nova Antena (Alt + A)" />
                    </div>

                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Nome Entidade Antena</th>
                                <th>Nome da Antena</th>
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
                                        <td><%# Eval("NOM_ENTIDADE") %></td>
                                        <td><%# Eval("NOM_ANTENA") %></td>
                                        <td><%# Eval("DSC_LOGRADOURO") %></td>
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

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Entidade:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlEntidades" runat="server" CssClass="ComboBox" Width="36%"
                            DataTextField="DSC" DataValueField="COD" TabIndex="1">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Nome da Antena:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomAntena" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite o nome da Antena" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Descrição da Estação:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtEstacao" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite o código da estação" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Data de Cadastro:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtCadastro" runat="server" Width="18%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Data de cadastro" onkeyup="formataData(this,event)" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender" runat="server" TargetControlID="txtCadastro" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Data da Primeira Licença:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtPrimLicenca" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Data da 1ª licença" onkeyup="formataData(this,event)" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtPrimLicenca" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Data da Última Licença:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtUltLicenca" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Última licença" onkeyup="formataData(this,event)" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtUltLicenca" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" AutoPostBack="true" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" Width="100%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="9">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Latitude" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataCoordenadas(this,event)" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top:30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Longitude" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataCoordenadas(this,event)" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                            style="border: none; width: 100%; min-height: 400px;"></iframe>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>
                </div>

                <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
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

    </form>
</asp:Content>
