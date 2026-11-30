<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="InserirEadeco.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.EADECO.InserirEadeco" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row" id="divCadastrar" runat="server">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Inserir Acervo Técnico</h2>

                <div class="col-25" style="text-align: left; font-weight: bold;">Categorias:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlCategoria" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCategoria_SelectedIndexChanged" onChange="mostrarLoading();"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="1">
                    </asp:DropDownList>
                    <asp:TextBox ID="txtSeqId" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtNomArq" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtUrlArq" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtTipoAcao" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtTpoArq" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtPalavras" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-25" style="text-align: left; font-weight: bold;">Subcategoria:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlSubcategoria" runat="server"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="400px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="2">
                    </asp:DropDownList>
                    <asp:Button ID="btnIncluir" runat="server" CssClass="botao" Text="Incluir"
                        OnClick="btnIncluir_Click" ToolTip="Incluir" onkeypress="javascript:return handleEnter(this, event);" TabIndex="3" />
                    <asp:ImageButton ID="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"
                        OnClick="Msg1_Click" ToolTip="Ajuda" />
                </div>

                <div class="col-100" style="text-align: center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th class="DataGridOcultaID">id</th>
                                <th>SUBCATEGORIA</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados2" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                        <td class="DataGridOcultaID"><%# Eval("ID") %></td>
                                        <td><%# Eval("SUBCATEGORIA") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao2" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                    <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" Style="display: none;" />
                    <asp:TextBox ID="txtTipoEquip" runat="server" Style="display: none"></asp:TextBox>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Título:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTituloEdit" runat="server" CssClass="caixa_texto_menor"
                        Width="500px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="4"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Descrição:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDescricaoEdit" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="5"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Denominação Anterior:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscLocalizacao" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="6"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Logradouro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtLogradouro" runat="server" Width="500px" OnTextChanged="txtLogradouro_TextChanged" onchange="mostrarLoading();"
                        AutoPostBack="true" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);" TabIndex="7"></asp:TextBox>
                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtLogradouro" runat="server"
                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                        CompletionListCssClass="autocomplete_completionListElement_maior"
                        CompletionListItemCssClass="autocomplete_listItem"
                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                    <asp:TextBox ID="txtCodLogradouro" runat="server" MaxLength="100" BorderColor="Blue"
                        BorderStyle="Dashed" Visible="false" Width="100px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Bairro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox"
                        DataTextField="DSC" DataValueField="COD" Width="300px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="8">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Loteamento:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtLoteamento" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="9"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Setor.Quadra.Lote:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="2"
                        Width="20px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="10"></asp:TextBox>&nbsp;.
            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="3"
                Width="55px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="11"></asp:TextBox>&nbsp;.
            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="3"
                Width="55px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="12"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Mês/Ano Arquivo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtMesArquivo" runat="server" CssClass="caixa_texto_menor" MaxLength="2"
                        Width="20px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="13"></asp:TextBox>
                    &nbsp;/&nbsp;<asp:TextBox ID="txtAnoArquivo" runat="server" CssClass="caixa_texto_menor" MaxLength="4"
                        Width="60px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="14"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Tubo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTubo" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="15"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Autor:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtAutor" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="16"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Desenhista:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDesenhista" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="17"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Material:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlMaterial" runat="server" CssClass="ComboBox"
                        DataTextField="DSC" DataValueField="COD" Width="500px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="18">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Classe:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtClasse" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="19"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Tipo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="20"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Folha/Data Revisão:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtFlhRev" runat="server" CssClass="caixa_texto_menor" MaxLength="2"
                        Width="40px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="21"></asp:TextBox>
                    /
                    <asp:TextBox ID="txtDtaRev" runat="server" CssClass="caixa_texto_menor"
                        MaxLength="10" Width="100px" onkeyUp="formataData(event, this)" onkeypress="javascript:return handleEnter(this, event);" TabIndex="22"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Escala:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtEscala" runat="server" CssClass="caixa_texto_menor" MaxLength="500"
                        Width="500px" Visible="true" onkeypress="javascript:return handleEnter(this, event);" TabIndex="23"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Código do Desenho:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtCodDesenho" runat="server" CssClass="caixa_texto_menor" MaxLength="4000"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="24"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Observação:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtObservacao" runat="server" CssClass="caixa_texto_menor" MaxLength="4000"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="25"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Data Cadastro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDtaCadastro" runat="server" CssClass="caixa_texto_menor" MaxLength="500" ForeColor="DarkGray"
                        Width="100px" Visible="true" Enabled="false"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Usuário Cadastro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtUsrCadastro" runat="server" CssClass="caixa_texto_menor" MaxLength="500" ForeColor="DarkGray"
                        Width="100px" Visible="true" Enabled="false"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Nível de exibição:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlExibe" runat="server" CssClass="ComboBox"
                        DataTextField="DSC" DataValueField="COD" Width="200px" Enabled="false">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Arquivo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" onkeypress="javascript:return handleEnter(this, event);" TabIndex="26" />
                    &nbsp;<asp:Button ID="btnCarregar" runat="server" CausesValidation="False"
                        CssClass="botao" OnClick="btnCarregar_Click" Text="Carregar" onkeypress="javascript:return handleEnter(this, event);" TabIndex="27" />
                    &nbsp;<asp:Label ID="lblCarregado" runat="server" Text="Arquivo não carregado"
                        ForeColor="Red" Width="500px"></asp:Label>
                </div>

                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Incluir" CausesValidation="False"
                        OnClick="btnAcao_Click" Width="100px" onkeypress="javascript:return handleEnter(this, event);" TabIndex="28" />
                </div>
            </div>
        </div>
    </form>
</asp:Content>
