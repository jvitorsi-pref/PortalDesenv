<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarEadeco.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.EADECO.GerenciarEadeco" %>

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
            <div class="row" id="divPesquisa" runat="server">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Gerenciar Acervo Técnico</h2>

                <div class="col-25" style="text-align: left; font-weight: bold;">Categoria:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlCategoria1" runat="server"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Subcategoria:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlSubcategoria1" runat="server"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Material:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlMaterial" runat="server"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Título:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTitulo" runat="server" CssClass="caixa_texto_menor"
                        Width="400px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Descrição:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDescricao" runat="server" CssClass="caixa_texto_menor" Width="400px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Localização:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtLocalizacao" runat="server" CssClass="caixa_texto_menor" Width="400px"></asp:TextBox>
                </div>


                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Width="100px" OnClientClick="mostrarLoading()"
                        Text="Pesquisar" CausesValidation="False" OnClick="btnPesquisar_Click" />
                    &nbsp;<asp:Button ID="btnLimpar" runat="server" CssClass="botao" Width="100px"
                        Text="Limpar" CausesValidation="False" OnClick="btnLimpar_Click" />
                </div>

                <div class="col-100" style="text-align: center;" id="divGrid" runat="server">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" data-paging="false" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Ver/Selecionar -->
                                <th></th>
                                <!-- Editar -->
                                <th>Categoria</th>
                                <th>Título</th>
                                <th>Descrição</th>
                                <th>Localização</th>
                                <th>Setor</th>
                                <th>Quadra</th>
                                <th>Lote</th>
                                <th>Mês</th>
                                <th>Ano</th>
                                <th>Material</th>
                                <%--<th>Classe</th>--%>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("SEQ_ID") %>'>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="select" title="Ver" style="cursor: pointer;" /></td>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                        <td><%# Eval("TIPO") %></td>
                                        <td><%# Eval("TITULO") %></td>
                                        <td><%# Eval("DESCRICAO") %></td>
                                        <td><%# Eval("DSC_LOCALIZACAO") %></td>
                                        <td><%# Eval("COD_SETOR") %></td>
                                        <td><%# Eval("COD_QUADRA") %></td>
                                        <td><%# Eval("COD_LOTE") %></td>
                                        <td><%# Eval("MES_ARQUIVO") %></td>
                                        <td><%# Eval("ANO_ARQUIVO") %></td>
                                        <td><%# Eval("NOM_MATERIAL") %></td>
                                        <%--<td><%# Eval("NOM_CLASSE") %></td>--%>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                    <%-- Paginação server-side --%>
                    <div class="col-100" style="text-align: center; margin-top: 10px;">
                        <asp:Button ID="btnAnterior" runat="server" CssClass="botao" Text="&laquo; Anterior" OnClick="btnAnterior_Click" OnClientClick="mostrarLoading()" CausesValidation="False" Enabled="false" />
                        &nbsp;
                        <asp:Label ID="lblPaginacao" runat="server" Style="font-weight: bold; margin: 0 10px;"></asp:Label>
                        &nbsp;
                        <asp:Button ID="btnProximo" runat="server" CssClass="botao" Text="Próximo &raquo;" OnClick="btnProximo_Click" OnClientClick="mostrarLoading()" CausesValidation="False" Enabled="false" />
                    </div>
                </div>

            </div>

            <div class="row" id="divResultado" runat="server">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label ID="TituloPagina" runat="server"></asp:Label></h2>

                <div class="col-25" style="text-align: left; font-weight: bold;">Categorias:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlCategoria2" runat="server" BackColor="#f4f4f4" AutoPostBack="true" OnSelectedIndexChanged="ddlCategoria2_SelectedIndexChanged" onChange="mostrarLoading();"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="300px">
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
                    <asp:DropDownList ID="ddlSubcategoria2" runat="server" BackColor="#f4f4f4"
                        CssClass="ComboBox" DataTextField="DSC" DataValueField="COD" Width="400px">
                    </asp:DropDownList>
                    <asp:Button ID="btnIncluir" runat="server" CssClass="botao" Text="Incluir"
                        OnClick="btnIncluir_Click" ToolTip="Incluir" />
                    <asp:ImageButton ID="Msg1" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png"
                        OnClick="Msg1_Click" ToolTip="Ajuda" />
                </div>

                <div class="col-100" style="text-align: center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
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
                    <asp:TextBox ID="txtTituloEdit" runat="server" CssClass="caixa_texto_menor" BackColor="#f4f4f4"
                        Width="500px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Descrição:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDescricaoEdit" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Denominação Anterior:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDscLocalizacao" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Logradouro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtLogradouro" runat="server" Width="500px" OnTextChanged="txtLogradouro_TextChanged" BackColor="#f4f4f4"
                        AutoPostBack="true" CssClass="caixa_texto_menor" onChange="mostrarLoading();"></asp:TextBox>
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
                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" BackColor="#f4f4f4"
                        DataTextField="DSC" DataValueField="COD" Width="300px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Loteamento:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtLoteamento" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Setor.Quadra.Lote:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtSetor" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="2" BackColor="#f4f4f4"
                        Width="20px"></asp:TextBox>&nbsp;.
            <asp:TextBox ID="txtQuadra" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="3" BackColor="#f4f4f4"
                Width="55px"></asp:TextBox>&nbsp;.
            <asp:TextBox ID="txtLote" runat="server" CssClass="caixa_texto_menor" Enabled="true" MaxLength="3" BackColor="#f4f4f4"
                Width="55px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Mês/Ano Arquivo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtMesArquivo" runat="server" CssClass="caixa_texto_menor" MaxLength="2" BackColor="#f4f4f4"
                        Width="20px"></asp:TextBox>
                    &nbsp;/&nbsp;<asp:TextBox ID="txtAnoArquivo" runat="server" CssClass="caixa_texto_menor" MaxLength="4" BackColor="#f4f4f4"
                        Width="60px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Tubo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTubo" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Autor:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtAutor" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Desenhista:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDesenhista" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Material:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlMaterialEdit" runat="server" CssClass="ComboBox" BackColor="#f4f4f4"
                        DataTextField="DSC" DataValueField="COD" Width="500px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Classe:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtClasse" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Tipo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Folha/Data Revisão:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtFlhRev" runat="server" CssClass="caixa_texto_menor" MaxLength="2" BackColor="#f4f4f4"
                        Width="40px"></asp:TextBox>
                    /
                    <asp:TextBox ID="txtDtaRev" runat="server" CssClass="caixa_texto_menor" BackColor="#f4f4f4"
                        MaxLength="10" Width="100px" onKeyPress="formataData(event, this)"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Escala:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtEscala" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4"
                        Width="500px" Visible="true"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Código do Desenho:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtCodDesenho" runat="server" CssClass="caixa_texto_menor" MaxLength="4000" BackColor="#f4f4f4"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Observação:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtObservacao" runat="server" CssClass="caixa_texto_menor" MaxLength="4000" BackColor="#f4f4f4"
                        Width="500px" Visible="true" TextMode="MultiLine" Height="50px"></asp:TextBox>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Data Cadastro:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:TextBox ID="txtDtaCadastro" runat="server" CssClass="caixa_texto_menor" MaxLength="500" BackColor="#f4f4f4" ForeColor="DarkGray"
                        Width="100px" Visible="true"></asp:TextBox>
                </div>
                <%--Usuário/Data de Alteração:--%>
                <div class="col-25" style="text-align: left; font-weight: bold;">Nível de exibição:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:DropDownList ID="ddlExibe" runat="server" CssClass="ComboBox" BackColor="#f4f4f4"
                        DataTextField="DSC" DataValueField="COD" Width="200px">
                    </asp:DropDownList>
                </div>

                <div class="col-25" style="text-align: left; font-weight: bold;">Arquivo:</div>
                <div class="col-75" style="text-align: left;">
                    <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" />
                    &nbsp;<asp:Button ID="btnCarregar" runat="server" CausesValidation="False"
                        CssClass="botao" OnClick="btnCarregar_Click" Text="Carregar" />
                    &nbsp;<asp:ImageButton ID="btnDownload" runat="server"
                        ImageUrl="~/Includes/Icones/ico_Download.png" OnClick="btnDownload_Click" />
                    &nbsp;<asp:Label ID="lblCarregado" runat="server" Text="Arquivo não carregado"
                        ForeColor="Red" Width="500px"></asp:Label>
                    <br />
                    <br />
                    <asp:Button ID="btnVisualizar" runat="server" CausesValidation="False" ToolTip="Clique para baixar"
                        CssClass="botao" OnClick="btnVisualizar_Click" Text="Visualizar" />
                </div>

                <div class="col-100" style="text-align: center;">
                    <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="" CausesValidation="False"
                        OnClick="btnAcao_Click" Width="100px" />
                </div>

                <div class="col-100" style="text-align: center;" id="divVisualiza" runat="server">
                    <asp:Label ID="lblVisualiza" runat="server"></asp:Label>
                </div>
            </div>
        </div>
        <script type="text/javascript">
            // Garante que o DataTables da tabela de pesquisa não pagine — a paginação é feita server-side
            $(document).ready(function () {
                if ($.fn.DataTable.isDataTable('#TabelaDados1')) {
                    $('#TabelaDados1').DataTable().destroy();
                }
                $('#TabelaDados1').DataTable({
                    paging: false,
                    info: false,
                    searching: true,
                    ordering: true,
                    language: { search: "Buscar registros", zeroRecords: "Nenhum registro encontrado" }
                });
            });
        </script>
    </form>
</asp:Content>
