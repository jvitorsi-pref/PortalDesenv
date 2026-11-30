<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="BustoEstatuaOutros.aspx.cs" Inherits="WebInterface.AreaRestrita.Cultura.BustoEstatuaOutros" %>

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
                    <div class="row" id="divListar" runat="server">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False"
                                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                        </div>
                        <div class="row" style="background-color: #f4f4f4;">
                            <div class="col-100" style="text-align: right;">
                                <%--Datatable iniciar--%>
                                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                    <thead>
                                        <tr>
                                            <th class="no-sort coluna-icone"></th>
                                            <!-- Editar -->
                                            <th class="no-sort coluna-icone"></th>
                                            <!-- Excluir -->
                                            <th>Nome</th>
                                            <th>Tipo</th>
                                            <th>Tipo de Acesso</th>
                                            <th>Endereço</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                                            <ItemTemplate>
                                                <tr data-id='<%# Eval("ID") %>'>
                                                    <td style="width:16px;">
                                                        <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                    <td style="width:16px;">
                                                        <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                                    <td><%# Eval("DSC_DENOMINACAO") %></td>
                                                    <td><%# Eval("DSC_TIPO") %></td>
                                                    <td><%# Eval("DSC_ACESSO") %></td>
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

                    <div class="row" id="divEditar" runat="server">

                    <asp:TextBox ID="txtID" runat="server"  CssClass="DataGridOcultaID"></asp:TextBox>

                <div class="col-20" style="text-align: left; font-weight: bold;">Nome:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscDenominacao" runat="server" placeholder="Digite o nome" Width="300px" CssClass="caixa_texto_menor" MaxLength="250" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" style="display:none;"></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; font-weight: bold;">Tipo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscTipo" runat="server" placeholder="Digite o tipo" Width="300px" CssClass="caixa_texto_menor" MaxLength="250" TabIndex="2" ></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; font-weight: bold;">Acesso:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlAcesso" runat="server" CssClass="ComboBox" Width="150px" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);">
                        <asp:ListItem Value="">Selecione</asp:ListItem>
                        <asp:ListItem Value="0">Livre</asp:ListItem>
                        <asp:ListItem Value="1">Controlado</asp:ListItem>
                        <asp:ListItem Value="2">Restrito</asp:ListItem>
                    </asp:DropDownList>
                </div>
            
                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Autor:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscAutor" runat="server" Width="300px" MaxLength="250" TabIndex="4"
                        CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine"
                        placeholder="Digite uma breve descrição sobre o autor" onkeyup="limitTextLength(this, 250)" ></asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left;  padding-top: 30px; font-weight: bold;" >Informações:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscInformacao" runat="server" Width="300px" Height="200px" TabIndex="5"
                        CssClass="caixa_texto_menor" TextMode="MultiLine" placeholder="Digite uma breve descrição"
                        onkeyup="limitTextLength(this, 250)">
                    </asp:TextBox>
                </div>

                <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Link:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscLink" runat="server" placeholder="Digite o link" Width="300px" CssClass="caixa_texto_menor" MaxLength="200" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                </div>

                
                <div class="col-50" style="padding: 0;">
                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do logradouro:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:TextBox ID="txtDscLogradouro" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtDsLogradouro_TextChanged" MaxLength="230"

                        placeholder="Exemplo: ACLIMAÇÃO" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" onchange="mostrarLoading()">
                    </asp:TextBox>
                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscLogradouro" runat="server"
                            ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                            CompletionListCssClass="autocomplete_completionListElement"
                            CompletionListItemCssClass="autocomplete_listItem"
                            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                    <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                </div>

                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do logradouro:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:TextBox ID="txtNumLogradouro" runat="server" Width="150px" CssClass="caixa_texto_menor" OnTextChanged="txtNumLogradouro_TextChanged"
                        MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="8"
                        onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" onchange="mostrarLoading()">
                    </asp:TextBox>
                </div>

                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                        DataTextField="DSC" DataValueField="COD" Width="300px" TabIndex="13">
                    </asp:DropDownList>
                </div>

                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Classificação fiscal:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:TextBox ID="txtCodSetor" runat="server" CssClass="caixa_texto_menor" MaxLength="2" ReadOnly="true"
                        Width="55px" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtCodQuadra" runat="server" CssClass="caixa_texto_menor" MaxLength="3" ReadOnly="true"
                        Width="55px" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>&nbsp;.
                    <asp:TextBox ID="txtCodLote" runat="server" CssClass="caixa_texto_menor" MaxLength="3" ReadOnly="true"
                        Width="55px" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                </div>

                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:TextBox ID="txtDscLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Latitude" TabIndex="10"
                        onkeypress="javascript:return handleEnter(this, event);" Text="-23," onkeydown="formataCoordenadas(this, event)">
                    </asp:TextBox>
                </div>

                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                <div class="col-60" style="text-align: left;">
                    <asp:TextBox ID="txtDscLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite a Longitude" TabIndex="11"
                        onkeypress="javascript:return handleEnter(this, event);" Text="-46,"  onkeydown="formataCoordenadas(this, event)">
                    </asp:TextBox>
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
                    <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" Text="Adicionar" Width="100px" TabIndex="12"
                        onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />
                    <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                    <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                        TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick = "event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});"  />
                </div>

                <div id="divBotoes" runat="server" class="col-100" style="text-align: center;">
                    <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                        CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                        CausesValidation="False" OnClick="btnExcluir_Click" />
                    <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                        CausesValidation="False" OnClientClick = "event.preventDefault(); swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; "  />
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
                        <asp:Button ID="btnVerCliqueMapa" runat="server" Text="" style="display:none;" CausesValidation="False"  OnClick="btnCliqueMapa_Click" />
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

        </div>
    </form>
</asp:Content>
