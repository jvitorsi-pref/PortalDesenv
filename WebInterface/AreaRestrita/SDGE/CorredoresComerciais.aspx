<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CorredoresComerciais.aspx.cs" Inherits="WebInterface.AreaRestrita.SDGE.CorredoresComerciais" %>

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
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                <div class="row" id="divListar" runat="server" clientidmode="Static">

                    <div class="col-50" style="text-align: left; padding:0; padding-bottom: 5px;">
                        <asp:Button id="btnOpenModal" runat="server" cssClass="botao" onkeypress="javascript:return handleEnter(this, event);" OnClick="btnOpenModal_Click" tabindex="1" Text="Adicionar Tipo" OnClientClick="mostrarLoading();" />
                    </div>

                    <div class="col-50" style="text-align: right; padding: 0; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo Registro"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Equipamento (Alt + A)" />
                    </div>

                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Corredor</th>
                                <th>Nome Comércio</th>
                                <th>Segmento</th>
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
                                        <td><%# Eval("NOM_CORREDOR") %></td>
                                        <td><%# Eval("NOM_COMERCIO") %></td>
                                        <td><%# Eval("DSC_SEGMENTO") %></td>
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

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Comércio:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtNomComercio" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite o Nome do Comércio" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;">Corredor Comercial:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlCorComercial" runat="server" CssClass="ComboBox" Width="36%" TabIndex="2"
                            DataTextField="DSC" DataValueField="COD" onkeypress="javascript:return handleEnter(this, event);">
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Atividade:</div>
                    <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlAtividade" runat="server" CssClass="ComboBox" Width="36%" TabIndex="3">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO">Comércio</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO/INDÚSTRIA">Comércio/Indústria</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO/SERVIÇO">Comércio/Serviço</asp:ListItem>
                                <asp:ListItem Value="INDÚSTRIA">Indústria</asp:ListItem>
                                <asp:ListItem Value="INDÚSTRIA/SERVIÇO">Indústria/Serviço</asp:ListItem>
                                <asp:ListItem Value="SERVIÇO">Serviço</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                    <div class="col-50" style="display: flex; align-items: center; padding-right: 6px; gap: 15px;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding: 0;">Segmento do Comércio:</div>
                        <div class="col-60" style="text-align: left; padding-left: 0; padding-right: 0;">
                            <asp:TextBox ID="txtSegmento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite o segmento" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-50" style="display: flex; align-items: center;">
                        <div class="col-40" style="text-align: center; font-weight: bold; padding: 0;">Segmento Geral:</div>
                        <div class="col-60" style="text-align: left; padding-right: 0;">
                            <asp:DropDownList ID="ddlSegGeral" runat="server" CssClass="ComboBox" Width="100%" TabIndex="5">
                                <asp:ListItem Value="-1">Selecione</asp:ListItem>
                                <asp:ListItem Value="ACADEMIAS E CENTROS DE FITNESS">Academias e Centros de Fitness</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO DE MÓVEIS E ACESSÓRIOS">Comércio de Móveis e Acessórios</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO DE UTILIDADES">Comércio de Utilidades</asp:ListItem>
                                <asp:ListItem Value="COMÉRCIO E SERVIÇOS AUTOMOTIVOS">Comércio e Serviços Automotivos</asp:ListItem>
                                <asp:ListItem Value="CUIDADOS E SAÚDE ANIMAL">Cuidados e Saúde Animal</asp:ListItem>
                                <asp:ListItem Value="DISTRIBUIDOR ALIMENTÍCIO">Distribuidor Alimentício</asp:ListItem>
                                <asp:ListItem Value="FARMÁCIAS, DROGARIAS E ARTIGOS DE SAÚDE">Farmácias, Drogarias e Artigos de Saúde</asp:ListItem>
                                <asp:ListItem Value="OUTROS">Outros</asp:ListItem>
                                <asp:ListItem Value="PRESTADOR DE SERVIÇOS">Prestador de Serviços</asp:ListItem>
                                <asp:ListItem Value="RESTAURANTES E BARES">Restaurantes e Bares</asp:ListItem>
                                <asp:ListItem Value="SERVIÇOS AUTONÔMOS">Serviços Autônomos</asp:ListItem>
                                <asp:ListItem Value="SERVIÇOS E COMÉRCIO DE BELEZA">Serviços e Comércio de Beleza</asp:ListItem>
                                <asp:ListItem Value="SERVIÇOS E MATERIAIS DE CONSTRUÇÃO">Serviços e Materiais de Construção</asp:ListItem>
                                <asp:ListItem Value="SERVIÇOS EDUCACIONAIS">Serviços Educacionais</asp:ListItem>
                                <asp:ListItem Value="VESTUÁRIOS E ACESSÓRIOS">Vestuários e Acessórios</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Descrição Da Edificação:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtEdificacao" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" placeholder="Digite a descrição da edificação"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Responsável pelo Comércio:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtResponsavel" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite o Responsável" TabIndex="6" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Número de Telefone:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtTelefone" runat="server" CssClass="caixa_texto_restrita" MaxLength="500" Width="36%" placeholder="Digite o Telefone" TabIndex="7" onkeydown="formataTelefone(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div class="col-50" style="padding: 0;">
                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">E-mail:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="caixa_texto_restrita" Width="100%" MaxLength="500" placeholder="Digite o Email" TabIndex="8" onkeydown="return handleKeyDownEmail(this, 'SingleLine', '254', event);" onblur="hideSuggestions();" onfocus="suggestEmails(this, 'SingleLine', null);"></asp:TextBox>
                            <div id="emailSuggestions" class="email-suggestions" style="display: none; background-color: #f9f9f9; border: 1px solid #ccc; max-height: 150px; overflow-y: auto; position: absolute;"></div>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" CssClass="caixa_texto_restrita" Width="100%" OnTextChanged="txtNomLog_TextChanged" AutoPostBack="true" onchange="mostrarLoading()" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="9" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                CompletionListCssClass="autocomplete_completionListElement"
                                CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Somente Nº" onkeyup="formataInteiro(this,event)" TabIndex="10" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Latitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLatitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Latitude" TabIndex="11" onkeypress="javascript:return handleEnter(this, event);" Text="-23," oninput="formataCoordenadas(this,event)"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Longitude:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtLongitude" runat="server" Width="50%" CssClass="caixa_texto_restrita" MaxLength="500" placeholder="Digite a Longitude" TabIndex="12" onkeypress="javascript:return handleEnter(this, event);" Text="-46," oninput="formataCoordenadas(this,event)"></asp:TextBox>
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

                <div id="modal" runat="server" class="modal">
                <div class="modal-content">
                    <div style="color: #28a745; border-bottom: 1px solid #eee; margin-bottom: 20px; font-size: 20px; font-weight: bold; display: flex; justify-content: space-between; align-items: center;">
                        <asp:LinkButton ID="btnVoltarGerenciar" runat="server" CssClass="botaoVoltar" CausesValidation="False" OnCommand="btnVoltarGerenciar_Command" Style="font-size: 12px;" OnClientClick="mostrarLoading();">
                            <i class="fa-solid fa-rotate-left"></i> Voltar
                        </asp:LinkButton>
                        <asp:Label ID="lblTituloModalTipo" runat="server">Gerenciar Tipos</asp:Label>
                        <div style="text-align: center; width: 100px;">
                            <asp:Button id="btnFecharModalTipo" runat="server" class="modal-close" onclick="btnFecharModalTipo_Click" OnClientClick="mostrarLoading();" Text="X" style="border: none; background-color: transparent;" />
                        </div>
                    </div>

                    <div id="divGridTipo" runat="server">
                        <%--Datatable iniciar--%>
                        <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                    <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                                    <th class="no-sort DataGridOcultaID">ID</th>
                                    <th class="no-sort DataGridOcultaID">ID</th>
                                    <th>Tipo de corredor</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados2" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("ID") %>,<%# Eval("NOM_CORREDOR") %>'>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                            </td>
                                            <td style="width: 16px;">
                                                <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                            </td>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                            <td><%# Eval("NOM_CORREDOR") %></td>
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
                            <asp:button id="btnAdicionarTipo" runat="server" cssClass="botao" onclick="btnAdicionarTipo_Click" Text="Adicionar" OnClientClick="mostrarLoading();"></asp:button>
                        </div>
                    </div>

                    <div id="divAdicionarTipo" runat="server">

                        <asp:TextBox ID="txtIDTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; display: block; padding-top:30px;">Tipo de Corredor:</div>
                        <div class="col-75" style="text-align: left; display: block;">
                            <asp:TextBox ID="txtDscTipoCorredor" runat="server" Width="55%" CssClass="caixa_texto_menor" MaxLength="100" TabIndex="1"></asp:TextBox>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAddTipo" runat="server" CssClass="botao" Text="Incluir" Width="100px"
                                TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnAddTipo_Click" OnClientClick="mostrarLoading();"/>
                        </div>
                    </div>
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
