<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Monitoramento.aspx.cs" Inherits="WebInterface.AreaRestrita.Tecnologia.Monitoramento" %>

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
                        <div class="col-50" style="text-align: left; padding: 0; padding-bottom: 5px;">
                            <asp:Button ID="btnOpenModal" runat="server" CssClass="botao" onkeypress="javascript:return handleEnter(this, event);" OnClick="btnOpenModal_Click" TabIndex="1" Text="Adicionar Tipo" OnClientClick="mostrarLoading();" />
                        </div>
                        <div class="col-50" style="text-align: right; padding: 0; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="2" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Câmera (Alt + A)" />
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
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Tipo de câmera</th>
                                    <th>Cód. Câmera</th>
                                    <th>Status</th>
                                    <th>Endereço</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("TIPO_CAMERA") %></td>
                                            <td><%# Eval("COD_CAMERA") %></td>
                                            <td><%# Eval("STATUS_CAMERA") %></td>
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

                    <div class="row" id="divEditar" runat="server">
                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtID_Tipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="txtCodCamera" id="lbltxtCodCamera">Código da Câmera:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtCodCamera" runat="server" Width="36%" CssClass="caixa_texto_restrita" MaxLength="1000" TabIndex="1" placeholder="Digite o código da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="txtUrlCamera" id="lbltxtUrlCamera">Url da Câmera:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtUrlCamera" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="4000" TabIndex="2" placeholder="Digite o link da câmera" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="ddlTipoCamera" id="lblddlTipoCamera">Tipo da Câmera:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlTipoCamera" runat="server" CssClass="ComboBox" Width="100%" TabIndex="3"
                                    DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding-top: 30px;">Status:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ComboBox" Width="100%" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="">Selecione</asp:ListItem>
                                    <asp:ListItem Value="S">Online</asp:ListItem>
                                    <asp:ListItem Value="N">Offline</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="dllGeometria" id="lbldllGeometria">Via Ou Cruzamento:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="dllGeometria" runat="server" CssClass="ComboBox" AutoPostBack="true" OnSelectedIndexChanged="dllGeometria_SelectedIndexChanged" TabIndex="6"
                                onkeypress="javascript:return handleEnter(this, event);" Width="36%">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="Via">Via</asp:ListItem>
                                <asp:ListItem Value="Cruzamento">Cruzamento</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="txtNomLog1" id="lbltxtNomLog1">Nome do Logradouro:</label></div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog1" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog1_TextChanged" onchange="mostrarLoading()" MaxLength="500" TabIndex="7" AutoPostBack="true" placeholder="Digite o Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog1" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog1" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="row" id="divCruzamento" runat="server">
                            <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtNomLog2" id="lbltxtNomLog2">Segundo Logradouro:</label>
                            </div>
                            <div class="col-80" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog2" runat="server" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog2_TextChanged" AutoPostBack="true" MaxLength="500" TabIndex="8" placeholder="Digite o 2º Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0;">
                            <div class="row" id="divVia" runat="server">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                    <label for="txtNumLog1" id="lbltxtNumLog1">Número do Logradouro:</label>
                                </div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNumLog1" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="8" placeholder="Nº" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; display: none; padding-top: 30px;">
                                <label for="txtDscEndereco" id="lbltxtDscEndereco"></label>Descrição Endereco:
                            </div>
                            <div class="col-60" style="text-align: left; display: none;">
                                <asp:TextBox ID="txtDscEndereco" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="4000" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Bairro:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="9"
                                    DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                                </asp:DropDownList>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtDscCamera" id="lbltxtDscCamera">Ponto de Referência:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtDscCamera" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="1000" placeholder="Digite um ponto de referência"
                                    onkeypress="javascript:return handleEnter(this, event);" TabIndex="10"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtLatitude" id="lbltxtLatitude">Latitude:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="11" placeholder="Digite a Latitude"
                                    onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>

                            <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                                <label for="txtLongitude" id="lbltxtLongitude"></label>Longitude:
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Longitude" TabIndex="12"
                                    onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this, event)"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="13" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => { 
                            if (result.value == 'CliqueMapa') { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 'LatLong'; document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click(); } 
                            else { document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value; document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>
                    </div>

                    <div class="row" id="divBotoesMapa" runat="server" clientidmode="Static">
                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Voltar" Width="100px"
                                CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                            <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                                CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                        </div>
                    </div>

                    <div id="modal" runat="server" class="modal">
                        <div class="modal-content">
                            <div style="color: #28a745; border-bottom: 1px solid #eee; margin-bottom: 20px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                                <asp:LinkButton ID="btnVoltarGerenciar" runat="server" CssClass="botaoVoltar" CausesValidation="False" OnCommand="btnVoltarGerenciar_Command" Style="font-size: 12px;" OnClientClick="mostrarLoading();">
                            <i class="fa-solid fa-rotate-left"></i> Voltar
                                </asp:LinkButton>
                                <asp:Label ID="lblTituloModalTipo" runat="server">Gerenciar Tipos</asp:Label>
                                <div style="text-align: center; width: 100px;">
                                    <asp:Button ID="btnFecharModalTipo" runat="server" class="modal-close" OnClick="btnFecharModalTipo_Click" OnClientClick="mostrarLoading();" Text="X" Style="border: none; background-color: transparent;" />
                                </div>
                            </div>

                            <div id="divGridTipo" runat="server">
                                <%--Datatable iniciar--%>
                                <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                                    <thead>
                                        <tr>
                                            <th class="no-sort coluna-icone"></th>
                                            <!-- Editar -->
                                            <th class="no-sort coluna-icone"></th>
                                            <!-- Excluir -->
                                            <th class="no-sort DataGridOcultaID">ID</th>
                                            <th class="no-sort DataGridOcultaID">ID</th>
                                            <th>Tipo de câmera</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="rptTabelaDados2" runat="server">
                                            <ItemTemplate>
                                                <tr data-id='<%# Eval("ID") %>,<%# Eval("TIPO_CAMERA") %>'>
                                                    <td style="width: 16px;">
                                                        <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                    </td>
                                                    <td style="width: 16px;">
                                                        <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                    </td>
                                                    <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                                    <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                                    <td><%# Eval("TIPO_CAMERA") %></td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
                                <asp:HiddenField ID="hfAcao2" runat="server" />
                                <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                                <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                                <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                                <div class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnAdicionarTipo" runat="server" CssClass="botao" OnClick="btnAdicionarTipo_Click" Text="Adicionar" OnClientClick="mostrarLoading();"></asp:Button>
                                </div>
                            </div>

                            <div id="divAdicionarTipo" runat="server">

                                <div class="col-20" style="text-align: left; font-weight: bold; display: block;">Tipo da Câmera:</div>
                                <div class="col-75" style="text-align: left; display: block;">
                                    <asp:TextBox ID="txtDscTipoCamera" runat="server" Width="260px" CssClass="caixa_texto_restrita" MaxLength="100" TabIndex="1"></asp:TextBox>
                                </div>

                                <div class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnAddTipo" runat="server" CssClass="botao" Text="Incluir" Width="100px"
                                        TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnAddTipo_Click" OnClientClick="mostrarLoading();" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />

                    <div id="modalMapa" class="modal">
                        <div class="modal-content">
                            <span class="modal-close" onclick="closeModalMapa()">×</span>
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

                <%--abrir e fechar Modal o mapa--%>
                <script>
                    function openModalMapa() {
                        document.getElementById('modalMapa').style.display = 'flex';
                    }

                    function closeModalMapa() {
                        document.getElementById('.modalMapa').style.display = 'none';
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
