<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Gateway.aspx.cs" Inherits="WebInterface.AreaRestrita.Tecnologia.Gateway" %>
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
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server" Text=""></asp:Label></h2>

                <div class="row" id="divListar" runat="server" clientidmode="Static">

                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                        onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Equipamento (Alt + A)" />
                    </div>

                    <br />
                    <br />
                    <br />
                    <br />

                     <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                    <th></th> <!-- Excluir -->
                                    <th>Código do Gateway</th>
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
                                            <td>
                                                <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td><%# Eval("COD_GATEWAY") %></td>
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

                <div class="row" style="background-color: #f4f4f4;" id="divEditar" runat="server">

                    <div style="display: none;">
                        <asp:TextBox ID="txtID" runat="server" MaxLength="500"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Style="display: none;"></asp:TextBox>
                    </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">
                            <label for="txtNumGateway" id="lbltxtNumGateway">Código do Gateway:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNumGateway" runat="server" Width="36%" placeholder="Digite o Código do gateway" CssClass="caixa_texto_restrita" onkeyup="formataInteiro(this,event)" MaxLength="9" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold;">
                            <label for="dllGeometria" id="lbldllGeometria">Via Ou Cruzamento:</label>
                        </div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="dllGeometria" runat="server" CssClass="ComboBox" Width="36%" AutoPostBack="true" OnSelectedIndexChanged="dllGeometria_SelectedIndexChanged" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="Via">Via</asp:ListItem>
                                <asp:ListItem Value="Cruzamento">Cruzamento</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40" style="text-align: left; font-weight: bold;">
                            <label for="txtNomLog1" id="lbltxtNomLog1">Nome do Logradouro:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog1" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog1_TextChanged" MaxLength="500" TabIndex="3" AutoPostBack="true" placeholder="Digite o Logradouro" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading();"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog1" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog1" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="row" id="divVia" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold;">
                                <label for="txtNumLog1" id="lbltxtNumLog1">Número do Logradouro:</label> 
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNumLog1" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="9" TabIndex="4" placeholder="Nº" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row" id="divCruzamento" runat="server">
                            <div class="col-40" style="text-align: left; font-weight: bold;">
                                <label for="txtNomLog2" id="lbltxtNomLog2">Segundo Logradouro:</label>
                            </div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog2" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog2_TextChanged" MaxLength="500" TabIndex="5" AutoPostBack="true" placeholder="Digite o 2º Logradouro" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtNomLog2" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                <asp:TextBox ID="txtCodLog2" runat="server" Visible="false"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-40" style="text-align: left; font-weight: bold;">
                            <label for="ddlBairro" id="lblddlBairro">Bairro:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="6"
                                DataTextField="DSC" DataValueField="COD" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="txtDscLatitude" id="lbltxtDscLatitude">Latitude:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLatitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Latitude" onkeyup="formataCoordenadas(this,event)" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="restrictInput(this, '-23,')"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">
                            <label for="txtDscLongitude" id="lbltxtDscLongitude">Longitude:</label>
                        </div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtDscLongitude" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="50" placeholder="Digite a Longitude" onkeyup="formataCoordenadas(this,event)" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="restrictInput(this, '-46,')"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding:0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                        <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                            TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False"
                            OnClientClick="event.preventDefault(); swalMapa(document.getElementById('ContentPlaceHolder1_txtTipo').value).then(result => {if (result.value == 'CliqueMapa'){document.getElementById('ContentPlaceHolder1_hdfSelecao').value = 
                            'LatLong';document.getElementById('ContentPlaceHolder1_btnVerCliqueMapa').click();
                            }else{document.getElementById('ContentPlaceHolder1_hdfSelecao').value = result.value;document.getElementById('ContentPlaceHolder1_btnAcao').click();}});" />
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

                <div id="modal" class="modal">
                    <div class="modal-content">
                        <span class="modal-close" onclick="closeModal()">×</span>
                        <div class="modal-header" id="modalHeader">
                            <label id="titulomodal" style="font-size: 14px;">Clique no local desejado</label>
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
