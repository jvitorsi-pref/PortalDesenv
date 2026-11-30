<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Cemiterio.aspx.cs" Inherits="WebInterface.AreaRestrita.Funeraria.Cemiterio" %>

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
                        <div class="col-100" style="text-align: right; padding-top: 5px;">
                            <asp:Button ID="Button1" runat="server" CssClass="botao" Text="Novo registro"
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
                                        <th>Nome do Cemitério</th>
                                        <th>Nome Popular</th>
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
                                                <td><%# Eval("NOM_CEMITERIO") %></td>
                                                <td><%# Eval("NOM_POPULAR") %></td>
                                                <td><%# Eval("DSC_ENDERECO") %></td>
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

                <div class="row" id="divEditar" runat="server" clientidmode="Static">

                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" Style="display: none"></asp:TextBox>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Cemitério:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomCemiterio" runat="server" CssClass="caixa_texto_restrita"
                            MaxLength="254" placeholder="Digite o nome do cemitério" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome Popular:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomPopular" runat="server" CssClass="caixa_texto_restrita" MaxLength="254"
                            placeholder="Digite o nome popular" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                        <div class="col-40" style="background-color: #f4f4f4; text-align: left; font-weight: bold; padding:0;">Tipo de Cemitério:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:DropDownList ID="ddlTipCemiterio" runat="server" CssClass="ComboBox" Width="100%" TabIndex="3">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="Municipal">Municipal</asp:ListItem>
                                <asp:ListItem Value="Particular">Particular</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Horário de Atendimento:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtHorario" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o horário"
                                TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center; padding-right:6px; gap:15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Telefone:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtTelefone" runat="server" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o Telefone" Width="100%"
                                TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" onkeydown="formataTelefone(this, event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="display:flex; align-items:center;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Email:</div>
                        <div class="col-60" style="text-align: left; padding-right:0;">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o Email" Width="100%"
                                TabIndex="7" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '254', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" onchange="mostrarLoading()"
                                MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" AutoPostBack="true" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número Logradouro :</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog" runat="server" Width="50%" CssClass="caixa_texto_restrita" onkeyup="formataInteiro(this,event)" MaxLength="254"
                                placeholder="Somente Nº" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" Width="100%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="10">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude :</div>
                        <div class="col-60" style="text-align: left">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder=""
                                TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder=""
                                TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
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
                            onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnMapa_Click" />
                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                        <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    </div>
                </div>


                <div id="divBotao" runat="server" class="col-100" style="text-align: center;">
                    <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                        CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                        CausesValidation="False" OnClick="btnExcluir_Click" />
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                        CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />
                    <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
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

        </div>
    </form>
</asp:Content>
