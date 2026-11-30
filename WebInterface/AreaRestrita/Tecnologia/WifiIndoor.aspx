<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="WifiIndoor.aspx.cs" Inherits="WebInterface.AreaRestrita.Tecnologia.WifiIndoor" %>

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
                                onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Equipamento (Alt + A)" />
                        </div>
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
                                    <th></th>
                                    <!-- Excluir -->
                                    <th>Nome do local</th>
                                    <th>Tipo de Local</th>
                                    <th>Endereço</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                            <td>
                                                <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                            <td><%# Eval("NOM_LOCAL") %></td>
                                            <td><%# Eval("TPO_LOCAL") %></td>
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

                    <div id="divEditar" runat="server">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-90" style="padding: 0;">
                            <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Tipo do local:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtTpoLocal" runat="server" Width="100%"  placeholder="Digite o tipo do Local" CssClass="caixa_texto_restrita" MaxLength="4000" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-90" style="padding: 0;">
                            <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome do local:</div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtNomLocal" runat="server" Width="100%"  placeholder="Digite o Local" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Tipo do Equipamento:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTpoEquipamento" runat="server" Width="100%"  placeholder="Digite o tipo do Equipamento" CssClass="caixa_texto_restrita" MaxLength="4000" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Quantidade Ativos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTotalAparelhosOn" runat="server" Width="100%" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Quantidade Inativos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTotalAparelhosOff" runat="server" Width="100%" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Total de Aparelhos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtTotalAparelhos" runat="server" Width="100%" onkeyup="formataInteiro(this,event)" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscEndereco" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtDscEndereco_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscEndereco" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogradouro" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="21"
                                    DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtCodBairro" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" onkeyup="formataCoordenadas(this,event)" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" onkeyup="formataCoordenadas(this,event)" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCordenadas(this,event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="24" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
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

                            
                        </div>
                    </div>

                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />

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

                //calcular soma dos ativos e inativos
                window.addEventListener('load', function () {
                    var totalOn = document.getElementById('<%= txtTotalAparelhosOn.ClientID %>');
                    var totalOff = document.getElementById('<%= txtTotalAparelhosOff.ClientID %>');
                    var total = document.getElementById('<%= txtTotalAparelhos.ClientID %>');

                    function calcularTotal() {
                        var on = parseInt(totalOn.value) || 0;
                        var off = parseInt(totalOff.value) || 0;

                        total.value = on + off;
                    }

                    totalOn.addEventListener('input', calcularTotal);
                    totalOff.addEventListener('input', calcularTotal);
                });

                //funções JS de validação
                    function dispararSwal(mensagens, campos) {  
                        return Swal.fire({
                            title: 'Atenção!',
                            html: mensagens,
                            icon: 'warning',
                            didClose: () => {
                                destacarCampos(campos)
                            }
                        })
                    }

                    function swalConfirm() {
                        Swal.fire({
                          title: "Tem certeza que deseja excluir o registro?",
                          showDenyButton: true,
                          confirmButtonText: 'Sim',
                          denyButtonText: 'Cancelar'
                        }).then((result) => {
                            if (result.isConfirmed) {
                                var botao = document.getElementById('<%= btnExcluir.ClientID %>');
                                    botao.click();
                            }
                        });
                    }

                    function destacarCampos(campos) {
                        console.log(campos)
                        if (typeof campos === "string") {
                            campos = JSON.parse(campos);
                        }
                    
                        if (!campos || campos.length === 0) return;

                        campos.forEach(id => {
                            const label = document.getElementById('lbl' + id);

                            if (label) {
                                label.style.color = "red";

                                if (!label.innerText.includes("*")) {
                                    label.innerText += " *";
                                }
                            }
                        });
                    }
            </script>
        </div>
    </form>
</asp:Content>
