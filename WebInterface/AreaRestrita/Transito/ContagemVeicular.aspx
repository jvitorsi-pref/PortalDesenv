<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ContagemVeicular.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.ContagemVeicular" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        

/*================================ Alinhamento de inputs/labels ==========================================*/
.input-container{
    display: flex;
    flex-direction: row;
}

.input-container div{
    margin:0; padding:10px;
    font-weight:bold;
    display:flex;
    align-items:center;
}
    </style>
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
                <div class="row" id="divListar" runat="server" clientidmode="Static">
                <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                    onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Contegem Veicular (Alt + A)" />
                </div>
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Editar -->
                            <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                            <th>Posto de Contagem</th>
                            <th>Total de Veículos</th>
                            <th>Periodo de Contagem</th>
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
                                    <td><%# Eval("DSC_POSTOS") %></td>
                                    <td><%# Eval("NUM_TOTAL") %></td>
                                    <td><%# Eval("DSC_PERIODO") %></td>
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
                <asp:TextBox ID="txtID" runat="server" style="display: none;"></asp:TextBox>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtPostoCont" id="lbltxtPostoCont">Posto de Contagem:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtPostoCont" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="50" placeholder="Digite o Posto de Contagem" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" style="display:none;"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20">
                        <label for="txtLocalPosto" id="lbltxtLocalPosto">Local do Posto:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtLocalPosto" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="120" placeholder="Digite o local" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">Complemento do Local/Posto:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtComplemento" runat="server" Width="300px" CssClass="caixa_texto_menor" MaxLength="100" placeholder="Digite o Complemento" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtCarros" id="lbltxtCarros">Total de Automóveis:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtCarros" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="12" TabIndex="4" oninput="calcularSoma(); formataInteiro(this,event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtMoto" id="lbltxtMoto">Total de Motocicletas:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtMoto" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="12" onkeyup="formataInteiro(this,event)" TabIndex="5" oninput="calcularSoma(); formataInteiro(this,event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtCaminhao" id="lbltxtCaminhao">Total de Caminhões:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtCaminhao" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="12" onkeyup="formataInteiro(this,event)" TabIndex="6" oninput="calcularSoma(); formataInteiro(this,event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtOnibus" id="lbltxtOnibus">Total de Ônibus:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtOnibus" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="12" onkeyup="formataInteiro(this,event)" TabIndex="7" oninput="calcularSoma(); formataInteiro(this,event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtBicicleta" id="lbltxtBicicleta">Total de Bicicletas:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtBicicleta" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="12" onkeyup="formataInteiro(this,event)" TabIndex="8" oninput="calcularSoma(); formataInteiro(this,event);"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">Total da Contagem:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtTotal" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="20" TabIndex="9" Enabled="false" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align: left; font-weight: bold;">
                        <label for="txtPerido" id="lbltxtPerido">Período:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtPerido" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="20" TabIndex="10" Placeholder="Ex.: 24h"></asp:TextBox>
                    </div>
                </div>

                <div class="input-container">
                    <div class="col-20" style="text-align:left;font-weight:bold;">
                        <label for="FileUploadPlanilha" id="lblFileUploadPlanilha">Arquivo Planilha:</label>
                    </div>
                    <div class="col-75" style="text-align:left;">
                        <asp:FileUpload ID="FileUploadPlanilha" CssClass="caixa_texto_menor" runat="server" onkeypress="javascript:return handleEnter(this, event);" TabIndex="11"/>
                        &nbsp;<asp:Button ID="btnCarregarPlanilha" runat="server" causesvalidation="False"
                            cssclass="botao" OnClick="btnCarregarPlanilha_Click" text="Carregar" onkeypress="javascript:return handleEnter(this, event);" TabIndex="12"/>
                        &nbsp;<asp:Label ID="lblCarregadoPlanilha" runat="server" Text="Arquivo não carregado"
                            ForeColor="Red" Width="500px"></asp:Label>
                        <asp:TextBox ID="txtLinkPLa" runat="server" Visible="false"></asp:TextBox>
                    </div>
                </div>

                <div style="display:flex; align-items:center; padding:0; margin:0;">
                    <div class="col-20" style="text-align: left; font-weight:bold; margin-left:-5px;">
                        <label for="txtDtaAtual" id="lbltxtDtaAtual">Data da Contagem:</label>
                    </div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDtaAtual" runat="server" Width="150px" CssClass="caixa_texto_menor" placeholder="Exemplo:01/01/2001" MaxLength="30" TabIndex="13"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDtaAtual" Format="MM/yyyy"></cc1:CalendarExtender>
                    </div>
                </div>

                <div class="col-50" style="padding: 0">
                    <div class="input-container">
                        <div class="col-40" style="text-align:left;font-weight:bold;">
                            <label for="dllGeometria" id="lbldllGeometria">Via Ou Cruzamento:</label>
                        </div>
                        <div class="col-60" style="text-align:left;">
                            <asp:DropDownList ID="dllGeometria" runat="server" cssclass="ComboBox" width="150px" AutoPostBack="true" OnSelectedIndexChanged="dllGeometria_SelectedIndexChanged" TabIndex="14">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="0">Via</asp:ListItem>
                                <asp:ListItem Value="1">Cruzamento</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="input-container">
                        <div class="col-40" style="text-align: left; font-weight: bold;">
                            <label for="txtNomLog" id="lbltxtNomLog">Nome do Logradouro:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" onchange="mostrarLoading()" AutoPostBack="true" placeholder="Digite apenas o nome do logradouro. Exemplo:ACLIMAÇÂO" TabIndex="15" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row" id="divVia" runat="server">
                        <div class="input-container">
                            <div class="col-40" style="text-align: left; font-weight: bold;">
                                <label for="txtNumLog" id="lbltxtNumLog">Número do Logradouro:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite o número do logradouro(Somente números)" onkeyup="formataInteiro(this,event)" TabIndex="16" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="row" id="divCruzamento" runat="server">
                        <div class="input-container">
                            <div class="col-40" style="text-align: left; font-weight: bold;">
                                <label for="txtNomLog2" id="lbltxtNomLog2">Segundo Logradouro:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog2" runat="server" Width="300px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog2_TextChanged" MaxLength="500" AutoPostBack="true" onchange="mostrarLoading()" placeholder="Digite apenas o nome do Segundo logradouro. Exemplo:ACLIMAÇÂO" TabIndex="17" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="input-container">
                        <div class="col-40" style="text-align: left; font-weight: bold;">
                            <label for="txtLatitude" id="lbltxtLatitude">Latitude:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite a Latitude" TabIndex="18" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>
                    </div>

                    <div class="input-container">
                        <div class="col-40" style="text-align: left; font-weight: bold;">
                            <label for="txtLongitude" id="lbltxtLongitude">Longitude:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="500" placeholder="Digite a Longitude" TabIndex="19" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-50" id="divMapa" runat="server" clientidmode="Static">
                    <iframe id="iframeMapa" src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                        style="border: none; width: 100%; min-height: 400px;"></iframe>
                </div>

                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()"/>

                    <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                        TabIndex="20" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                        if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                        else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});"/>
                    <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                </div>
            </div>


            <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                        CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
                    <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                        CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>

                </div>
            </div>            

         </div>
        
        <asp:Button style="display:none;" ID="btnExcluir" OnClick="btnExcluir_Click" runat="server"></asp:Button>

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

        <script>
            // Ouvinte de mensagens (adicionado apenas uma vez)
            window.addEventListener("message", function (event) {
                // Verifica se os dados enviados contêm lat e lon
                if (event.data && event.data.lat && event.data.lon) {
                    document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                    document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                }
            }, false);

            function calcularSoma() {
                const carros = parseInt(document.getElementById('<%= txtCarros.ClientID %>').value) || 0;
                const motos = parseInt(document.getElementById('<%= txtMoto.ClientID %>').value) || 0;
                const caminhoes = parseInt(document.getElementById('<%= txtCaminhao.ClientID %>').value) || 0;
                const onibus = parseInt(document.getElementById('<%= txtOnibus.ClientID %>').value) || 0;
                const bicicletas = parseInt(document.getElementById('<%= txtBicicleta.ClientID %>').value) || 0;

                const soma = carros + motos + caminhoes + onibus + bicicletas;

                document.getElementById('<%= txtTotal.ClientID %>').value = soma;

                console.log(document.getElementById('<%= txtTotal.ClientID %>').value)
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

            document.getElementById('<%= txtLatitude.ClientID %>').addEventListener("change", function() {
                var lat = document.getElementById('<%= txtLatitude.ClientID %>').value;
                var lng = document.getElementById('<%= txtLongitude.ClientID %>').value;
                if (lat && lng) atualizarMapa(lat, lng);
            });

            document.getElementById('<%= txtLongitude.ClientID %>').addEventListener("change", function() {
                var lat = document.getElementById('<%= txtLatitude.ClientID %>').value;
                var lng = document.getElementById('<%= txtLongitude.ClientID %>').value;
                if (lat && lng) atualizarMapa(lat, lng);
            });

            function atualizarMapa(latitude, longitude) {

                if (!latitude || !longitude) return;

                var iframe = document.getElementById('iframeMapa');
                var url = 'https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=' + latitude + '&long=' + longitude;
                console.log(url)
                iframe.src = url;
            }
        </script>
    </div>
</form>
</asp:Content>
