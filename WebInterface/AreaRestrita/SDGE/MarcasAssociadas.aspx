<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MarcasAssociadas.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.MarcasAssociadas" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Estilo para o Modal  */
        .modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            justify-content: center;
            align-items: center;
            z-index: 998;
        }

        .modal-content {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            text-align: left;
            width: 75%;
        }

        .modal-header {
            font-weight: bold;
            margin-bottom: 10px;
        }

        .modal-close {
            float: right;
            cursor: pointer;
            color: red;
            font-size: 18px;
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
                <div class="col-100">
                    <h2 class="Titulo" style="text-align: center;">
                        <br />
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                    <div class="row" id="divListar" runat="server">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro" Width="140px"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Marca (Alt + A)" />
                        </div>

                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th>
                                    <!-- Excluir -->
                                    <th>Nome da Marca</th>
                                    <th>Tipo da Unidade</th>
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
                                            <td><%# Eval("NOM_MARCA") %></td>
                                            <td><%# Eval("TPO_UNIDADE") %></td>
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

                    <div class="row" id="divEditar" runat="server">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Nome da Marca:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomMarca" runat="server" CssClass="caixa_texto_restrita" MaxLength="300" TabIndex="1" placeholder="Digite o Nome da Marca" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-50" style="display:flex; padding-right:6px; gap:15px; align-items:center;">
                            <div class="col-40" style="text-align: left; font-weight: bold; padding:0;">Tipo:</div>
                            <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                                <asp:DropDownList ID="ddlTipo" runat="server" CssClass="ComboBox" Width="100%" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="1">Franquiada</asp:ListItem>
                                    <asp:ListItem Value="2">Própria</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="display:flex; align-items:center;">
                            <div class="col-40" style="text-align: center; font-weight: bold; padding:0;">Situação:</div>
                            <div class="col-60" style="text-align: left; padding-right:0;">
                                <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="ComboBox" TabIndex="3" Width="100%" onkeypress="javascript:return handleEnter(this, event);">
                                    <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                    <asp:ListItem Value="1">Ativo</asp:ListItem>
                                    <asp:ListItem Value="2">Inativo</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-50" style="padding: 0">
                            <div class="col-40" style="text-align: left; padding-top: 30px; font-weight: bold;">CPF / CNPJ:</div>
                            <div class="col-60" style="text-align: left;">
                                <asp:TextBox ID="txtCPFCNPJ" runat="server" CssClass="caixa_texto_restrita" Width="100%" MaxLength="200" TabIndex="4" onkeydown="formataCPFCNPJ(this, event)" placeholder="Digite o CPF/CNPJ" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            </div>
                            <div id="divCEP" runat="server">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">CEP</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtCEP" runat="server" Width="50%" CssClass="caixa_texto_restrita" onkeyup="formataCEP(this, event)" MaxLength="10" placeholder="Somente Nº" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" onchange="mostrarLoading()" AutoPostBack="true" OnTextChanged="txtCEP_TextChanged"></asp:TextBox>
                                    <asp:LinkButton ID="lnkNaoSeiCEP" runat="server" OnClick="lnkNaoSeiCEP_Click" OnClientClick="mostrarLoading();">Não sei o CEP</asp:LinkButton>
                                </div>
                            </div>
                            <div id="divLogradouro" runat="server" style="display: none">
                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNomLog" runat="server" CssClass="caixa_texto_restrita" Width="100%" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true" onchange="mostrarLoading();"></asp:TextBox>
                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                        CompletionListCssClass="autocomplete_completionListElement"
                                        CompletionListItemCssClass="autocomplete_listItem"
                                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                                    <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNumLogradouro" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="10" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold;">Bairro:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="8" Width="100%"
                                        DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtLatitude" runat="server" Style="display: none"></asp:TextBox>
                                    <asp:TextBox ID="txtLongitude" runat="server" Style="display: none"></asp:TextBox>
                                </div>

                                <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">CEP:</div>
                                <div class="col-60" style="text-align: left;">
                                    <asp:TextBox ID="txtNumCEP" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="9" Enabled="false"></asp:TextBox>
                                </div>

                            </div>
                        </div>

                        <div class="col-50" id="divMapa" runat="server" clientidmode="Static" style="padding: 0;">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                style="border: none; width: 100%; min-height: 400px;"></iframe>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnMapa_Click" OnClientClick="mostrarLoading()" />

                            <asp:Button ID="btnAlertRadio" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                TabIndex="10" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClientClick="return LatLongMapa();" />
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
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px" CausesValidation="False" OnClientClick="return ConfirmacaoExcluir();" />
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
                function closeModal() {
                    document.getElementById('modalMapa').style.display = 'none';
                }

                // Ouvinte de mensagens (adicionado apenas uma vez)
                window.addEventListener("message", function (event) {
                    // Verifica se os dados enviados contêm lat e lon
                    if (event.data && event.data.lat && event.data.lon) {
                        document.getElementById('<%= txtLatitude.ClientID %>').value = event.data.lat;
                    document.getElementById('<%= txtLongitude.ClientID %>').value = event.data.lon;
                    }
                }, false);

                function mostrarMapa() {
                    const botao = document.getElementById('<%= btnAcao.ClientID %>');
                    botao.click();
                }

                function LatLongMapa() {
                    const Selecao = document.getElementById("<%= hdfSelecao.ClientID %>");
                const botao = document.getElementById('<%= btnAcao.ClientID %>');
                const botaoCliqueMapa = document.getElementById('<%= btnVerCliqueMapa.ClientID %>');

                if (Selecao.value !== "" && Selecao.value !== null) {
                    Selecao.value = ""; // Limpar o valor atual
                }

                // Remove a opção desejada se o campo txtTipo tiver o valor "Deletar"
                var inputOptions = (document.getElementById('<%= txtTipo.ClientID %>').value === "Deletar")
                        ? {
                            'option1': 'Endereço Completo'
                        }
                        : {
                            'option1': 'Endereço Completo',
                            'option2': 'Clique no Mapa'
                        };

                    Swal.fire({
                        title: 'Selecione',
                        text: 'Selecione para mostrar a localização no mapa!',
                        input: 'radio',
                        inputOptions: inputOptions,
                        inputValidator: (value) => {
                            if (!value) {
                                return 'Selecione Uma Opção';
                            }
                        },
                        confirmButtonText: 'Selecione',
                        showLoaderOnConfirm: true,
                        preConfirm: (selectedValue) => {
                            if (selectedValue === 'option1') {
                                Selecao.value = "LogNum";
                                __doPostBack('btnAlertRadio', '');
                                botao.click();
                            } else if (selectedValue === 'option2') {
                                Selecao.value = "LatLong";
                                botaoCliqueMapa.click();
                            }
                        }
                    });

                    return false;
                }


                function ConfirmacaoExcluir() {
                    const TxtConfirmacao = document.getElementById("<%= txtConfirmacao.ClientID %>");
                const botao = document.getElementById('<%= btnExcluir.ClientID %>');
                    if (TxtConfirmacao) {
                        Swal.fire({
                            title: 'Tem Certeza?',
                            text: 'Após clicar em Excluir, não será possível recuperar os dados.',
                            icon: 'warning',
                            showCancelButton: true,
                            confirmButtonColor: '#3085d6',
                            cancelButtonColor: '#d33',
                            confirmButtonText: 'Sim, deletar!',
                            cancelButtonText: 'Cancelar'
                        }).then((result) => {
                            if (result.isConfirmed) {
                                TxtConfirmacao.value = "Sim";
                                __doPostBack('btnConfirmar', ''); // Substitua 'btnExcluir' pelo ID do botão ASP.NET
                                botao.click();
                            } else if (result.dismiss) {
                                TxtConfirmacao.value = "Nao";
                                __doPostBack('btnConfirmar', ''); // Substitua 'btnExcluir' pelo ID do botão ASP.NET
                                botao.click();
                            }
                        });
                    } else {
                        alert("Elemento não encontrado.");
                    }
                    return false; // Isso previne o postback automático do botão ASP.NET
                }
                function restrictInput(element, initialValue) {
                    const currentValue = element.value;
                    const numericValue = currentValue.replace(/[^\d,-]/g, ''); // Remove caracteres não numéricos exceto vírgula e sinal de menos
                    const decimalPart = numericValue.split(',')[1];

                    if (currentValue !== numericValue) {
                        // Se houver diferença entre o valor atual e o valor numérico filtrado
                        if (decimalPart) {
                            // Se houver parte decimal, mantém apenas a parte decimal
                            element.value = numericValue;
                        } else {
                            // Se não houver parte decimal, volta ao valor inicial completo
                            element.value = initialValue;
                        }
                    }
                }
            </script>

        </div>
    </form>
</asp:Content>
