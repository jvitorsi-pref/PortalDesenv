<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="WifiLivre.aspx.cs" Inherits="WebInterface.AreaRestrita.Tecnologia.WifiLivre" %>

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
                                    <th>Status</th>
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
                                            <td><%# Eval("DSC_STATUS") %></td>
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

                    <div class="row" id="divEditar" runat="server">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                            <label for="txtTpoLocal" id="lbltxtTpoLocal">Tipo do local:</label></div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtTpoLocal" runat="server" Width="100%" placeholder="Digite o tipo do Local" CssClass="caixa_texto_restrita" MaxLength="4000" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                            <label for="txtNomLocal" id="lbltxtNomLocal">Local:</label> 
                            </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomLocal" runat="server" Width="100%" placeholder="Digite o Local" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <%-- 1 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                <label for="txtDscStatus" id="lbltxtDscStatus">Status:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscStatus" runat="server" Width="100%" placeholder="Digite o status" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Quantidade NRO:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNroQuantidade" runat="server" Width="100%" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" CssClass="caixa_texto_restrita" MaxLength="5" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%-- 2 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Apelido NOC:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscApelidoNocWcs" runat="server" Width="100%" placeholder="Digite o apelido NOC" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                <label for="txtDtaOperacao" id="lbltxtDtaOperacao">Data operação:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDtaOperacao" runat="server" Width="100%" CssClass="caixa_texto_restrita" placeholder="Exemplo: 15/02/2023" onkeyup="formataData(this,event)" MaxLength="5" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaOperacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                            </div>
                        </div>
                        
                        <%-- 3 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Quadro elétrico:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscQuadroEletrico" runat="server" Width="100%" placeholder="Digite o quadro elétrico" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Wifi CH:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscWifiCh" runat="server" Width="100%" placeholder="Digite o wifi CH" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%-- 4 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Poste:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscPoste" runat="server" Width="100%" placeholder="Digite o poste" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Número de pontos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumPontos" runat="server" Width="100%" placeholder="Somente Nº" CssClass="caixa_texto_restrita" MaxLength="13" onkeyup="formataInteiro(this,event)" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%-- 5 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Número atual de totens:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumTotensAtual" runat="server" Width="100%" placeholder="Somente Nº" CssClass="caixa_texto_restrita" MaxLength="14" onkeyup="formataInteiro(this,event)" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                            
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Número de totens novos:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumTotensNovo" runat="server" Width="100%" placeholder="Somente Nº" CssClass="caixa_texto_restrita" MaxLength="15" onkeyup="formataInteiro(this,event)" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%-- 6 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">Totem Instalado:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscTotensInstalado" runat="server" Width="100%" placeholder="Digite sobre os totens instalados" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="13" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtNumRaio" id="lbltxtNumRaio">Raio de alcance (metros):</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumRaio" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="14" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%-- 7 --%>
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Mbps:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumMbps" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite os mbps" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataDecimal(this,event)"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Subdistrito:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumSubdistrito" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite o subdistrito" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                            </div>
                        </div>


                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Informações Complementares:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtDscInfoComplem" runat="server" Width="100%" Height="100px" placeholder="Digite informações complementares" CssClass="caixa_texto_restrita" MaxLength="4000" Textmode="MultiLine" TabIndex="17" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                        
                        <div class="col-20" style="text-align: left; font-weight: bold;">
                            <label for="ddlIndOnline" id="lblddlIndOnline">Online?</label></div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlIndOnline" runat="server" CssClass="ComboBox" Width="36%" TabIndex="18" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="S">Sim</asp:ListItem>
                                <asp:ListItem Value="N">Não</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        
                        <div class="col-50" style="padding: 0;">

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscEndereco" id="lbltxtDscEndereco">Nome do Logradouro:</label></div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscEndereco" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtDscEndereco_TextChanged" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="19" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtDscEndereco" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtNumLogradouro" id="lbltxtNumLogradouro">Número do Logradouro:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLogradouro" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="5" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="20" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">
                                <label for="ddlBairro" id="lblddlBairro">Bairro:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="21"
                                    DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                                <asp:TextBox ID="txtCodBairro" runat="server" Visible="false"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscLatitude" id="lbltxtDscLatitude">Latitude:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" onkeyup="formataCoordenadas(this,event)" TabIndex="22" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscLongitude" id="lbltxtDscLongitude">Longitude:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" onkeyup="formataCoordenadas(this,event)" TabIndex="23" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCordenadas(this,event)"></asp:TextBox>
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

                //Função para limitar a quantidade de caracteres em um campo MultiLine (em SingleLine pode ser utiliado o "MaxLength")
                function limitTextLength(textBox, maxLength) {
                    if (textBox.value.length > maxLength) {
                        textBox.value = textBox.value.substring(0, maxLength);
                        alert("Limite máximo de caracteres é " + maxLength);
                    }
                }

                function formataDecimal(element, event) {
                    let valor = element.value;
                    valor = valor.replace(/[^0-9,]/g, '');

                    const partes = valor.split(',');
                    if (partes.length > 2) {
                    valor = partes[0] + ',' + partes.slice(1).join('');
                    }
                    
                    element.value = valor;
                }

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
