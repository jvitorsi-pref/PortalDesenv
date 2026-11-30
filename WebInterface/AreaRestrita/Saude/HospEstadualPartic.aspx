<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="HospEstadualPartic.aspx.cs" Inherits="WebInterface.AreaRestrita.Saude.HospEstadualPartic" %>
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
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                        </div>

                        <div class="col-100" style="text-align: right;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <!--Editar-->
                                        <th class="no-sort coluna-icone"></th>
                                        <!--Excluir-->
                                        <th class="no-sort coluna-icone"></th>
                                        <th>Nome do Equipamento</th>
                                        <th>Tipo</th>
                                        <th>Endereço</th>
                                        <th>Telefone</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                </td>
                                                <td><%# Eval("NOM_HOSPITAL") %></td>
                                                <td><%# Eval("ID_TIPO_ATENDIMENTO") %></td>
                                                <td><%# Eval("DSC_ENDERECO") %></td>
                                                <td><%# Eval("NUM_TELEFONE") %></td>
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

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                        <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" style="display: none;"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Nome do Equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNomeHosp" runat="server" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o nome do hospital" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; padding-top: 30px; font-weight: bold;">Telefone(s):</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtTelefone" runat="server" placeholder="Digite o(s) Telefone(s)" Width="36%" Height="100px" CssClass="caixa_texto_restrita" TextMode="MultiLine" MaxLength="128" TabIndex="2" onkeydown="formataTelefones(this, 128, event);" onFocus="mostrarTooltip(this,`Digite ';' para outro número. Digite 'R' para ramal`, event)"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Categoria:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="ComboBox" Width="36%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="3">
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Site:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtSite" runat="server" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o site" TabIndex="4" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo de Atendimento:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlAtendimento" runat="server" CssClass="ComboBox" Width="36%"
                                DataTextField="DSC" DataValueField="COD"  TabIndex="5">
                            </asp:DropDownList>
                        </div>

                       <div class="col-50" style="padding:0;">
                        <div class="col-40" style="text-align: left;font-weight: bold;padding-top: 30px;">Nome do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNomLog" runat="server" Width="100%" CssClass="caixa_texto_restrita" OnTextChanged="txtNomLog_TextChanged" MaxLength="500" placeholder="Exemplo: ACLIMAÇÃO" TabIndex="6" AutoPostBack="true" onchange="mostrarLoading()"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                            ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                            CompletionListCssClass="autocomplete_completionListElement"
                            CompletionListItemCssClass="autocomplete_listItem"
                            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                        </div>
                        <div class="col-40" style="text-align: left;font-weight: bold;padding-top: 30px;">Número do Logradouro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtNumLog" runat="server" Width="50%" CssClass="caixa_texto_restrita" OnTextChanged="txtNumLog_TextChanged" onchange="mostrarLoading()"  MaxLength="500" placeholder="Somente Nº"
                                onkeyup="formataInteiro(this,event)" TabIndex="7" onkeypress="javascript:return handleEnter(this, event);" AutoPostBack="true"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left; font-weight: bold; padding-top: 30px;">Complemento:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtComplemento" runat="server" Width="100%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Digite o complemento" TabIndex="8" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>

                        <div class="col-40" style="text-align: left;font-weight: bold;padding-top: 30px;">Bairro:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" Width="100%"
                                DataTextField="DSC" DataValueField="COD" TabIndex="9">
                            </asp:DropDownList>
                        </div>

                        <div class="col-40" style="text-align: left;font-weight: bold;padding-top: 30px;">Classificação Fiscal:</div>
                        <div class="col-60" style="text-align: left;">
                            <asp:TextBox ID="txtSetor" runat="server" cssclass="caixa_texto_restrita" Enabled="false" maxlength="2"  
                                width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtQuadra" runat="server" cssclass="caixa_texto_restrita" Enabled="false" maxlength="3"  
                                width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>&nbsp;.
                            <asp:TextBox ID="txtLote" runat="server" cssclass="caixa_texto_restrita" Enabled="false" maxlength="3"  
                                width="18%" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>

                          <div class="col-50" style="padding:0;" id="divMapa" runat="server" clientidmode="Static">
                                <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Localiza_Lat_Long.aspx?lat=<%= latitude %>&long=<%= longitude %>"
                                    style="border: none; width: 100%; min-height: 400px;"></iframe>
                          </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="botao" CausesValidation="False" OnClick="btnMapa_Click" Text="Ver mapa" Width="100px" OnClientClick="mostrarLoading()"/>
                            <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                        </div>

                        <div  id="divBotoes"  runat="server" class="col-100" style="text-align: center;">
                        <asp:Button ID="btnMapa" runat="server" CssClass="botao" Text="Alterar" Width="100px"
                            CausesValidation="False" OnClick="btnMapa_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
                        <asp:Button ID="btnAcaoMapa" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            CausesValidation="False" OnClick="btnAcao_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClientClick = "event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; "  />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</asp:Content>
