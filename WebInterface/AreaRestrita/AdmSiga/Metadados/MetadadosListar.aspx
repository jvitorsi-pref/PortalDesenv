<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MetadadosListar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.MetadadosListar" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">
            <div class="row" id="divListar" runat="server">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    Metadados</h2>
                <div class="col-33">
                    <div><b>Tema</b></div>
                    <div>
                        <asp:DropDownList ID="ddlTema" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="200px" AutoPostBack="True" OnTextChanged="Combos_TextChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-33">
                    <div><b>Camada</b></div>
                    <div>
                        <asp:DropDownList ID="ddlCamada" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="200px" AutoPostBack="True" OnTextChanged="Combos_TextChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-33">
                    <div><b>Responsável</b></div>
                    <div>
                        <asp:DropDownList ID="ddlResponsavel" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="200px" AutoPostBack="True" OnTextChanged="Combos_TextChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <%--Combo Inde Sim/Não--%>
                <div class="col-33">
                    <div><b>Palavra Chave</b></div>
                    <div>
                        <asp:TextBox ID="txtPalavraChave" runat="server" CssClass="caixa_texto_menor"
                            Width="200px" Height="48px"></asp:TextBox>
                    </div>
                </div>
                <div class="col-33">
                    <div><b>Situação</b></div>
                    <div>
                        <asp:DropDownList ID="ddlSituacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="200px" AutoPostBack="True" OnTextChanged="Combos_TextChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-33">
                    <div><b>Inde</b></div>
                    <div>
                        <asp:DropDownList ID="ddlInde" runat="server" CssClass="ComboBox"
                            Width="200px" AutoPostBack="true" OnTextChanged="Combos_TextChanged">
                            <asp:ListItem Value="">Selecione</asp:ListItem>
                            <asp:ListItem Value="S">SIM</asp:ListItem>
                            <asp:ListItem Value="N">NÃO</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-33">
                    <div>
                        <asp:Button ID="btnNovoMetadado" runat="server" CssClass="botao" OnClick="btnNovoMetadado_Click" Text="Novo Metadado" /></div>
                </div>
                <div class="col-33">
                </div>
                <div class="col-33">
                    <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" OnClick="btnPesquisar_Click" Text="Pesquisar" />
                    <asp:Button ID="btnLimpar" runat="server" CssClass="botao" OnClick="btnLimpar_Click" Text="Limpar" />
                </div>
                <div class="col-100" style="text-align: center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>ID</th>
                                <th class="no-sort coluna-icone">Ver</th><!-- ver -->
                                <th class="no-sort coluna-icone"></th><!-- Editar -->
                                <th class="no-sort coluna-icone"></th><!-- Excluir -->
                                <th class="no-sort coluna-icone">PDF</th><!-- pdf -->
                                <th class="no-sort coluna-icone">Map</th><!-- pagvalida -->
                                <th>Tema</th>
                                <th>Camada</th>
                                <th>Responsável</th>
                                <th>Data</th>
                                <th>Tipo</th>
                                <th>Status</th>
                                <th>Situação</th>
                                <th>INDE</th>
                                <th class="no-sort coluna-icone">SHP</th><!-- SHP -->
                                <th class="no-sort coluna-icone">CSV</th><!-- CSV -->
                                <th class="no-sort coluna-icone">KML</th><!-- KML -->
                                <th class="no-sort coluna-icone">JSON</th><!-- GEOSJON -->
                                <th class="no-sort coluna-icone">TIFF</th><!-- TIFF -->
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td><%# Eval("ID") %></td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="ver" title="Ver" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Pdf.png" class="action-icon" data-action="pdf" title="PDF" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_map.png" class="action-icon" data-action="pagvalida" title="Mapa" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("TEMA") %></td>
                                        <td><%# Eval("CAMADA") %></td>
                                        <td><%# Eval("RESPONSAVEL") %></td>
                                        <td><%# Eval("DATA") %></td>
                                        <td><%# Eval("TIPO") %></td>
                                        <td><%# Eval("STATUS") %></td>
                                        <td><%# Eval("SITUACAO") %></td>
                                        <td><%# Eval("IND_DISP_INDE") %></td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/filetype-ico/shp-icon-72x72.png" class="action-icon" data-action="DownloadShp" title="SHP" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/filetype-ico/csv-icon-72x72.png" class="action-icon" data-action="DownloadCsv" title="CSV" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/filetype-ico/kml-icon-72x72.png" class="action-icon" data-action="DownloadKml" title="KML" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/filetype-ico/geojson-icon-72x72.png" class="action-icon" data-action="DownloadJson" title="JSON" style="cursor: pointer;" />
                                        </td>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/filetype-ico/tiff-icon-72x72.png" class="action-icon" data-action="DownloadTiff" title="TIFF" style="cursor: pointer;" />
                                        </td>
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
            <div class="row" id="divMapa" runat="server">
                <div id="iframeContainer" class="row" style="position: relative;">
                    <button type="button" id="toggleMaximizeBtn" title="Maximizar/Minimizar Tela" onclick="toggleMaximize()">
                        <i class="fa fa-arrows-alt"></i>
                    </button>
                    <div class="col-100">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/index_Pagina_Validacao.aspx?id=<%= txtNomPagina.Text %>"
                            style="border: none; width: 100%; min-height: 700px; display: block;"></iframe>
                    </div>
                    <asp:TextBox ID="txtNomPagina" runat="server" Visible="false"></asp:TextBox>
                </div>
            </div>
        </div>

        <script type="text/javascript">
            // Definimos a função em um escopo global para que o 'onclick' a encontre
            function toggleMaximize() {
                console.log("Função toggleMaximize() foi chamada!"); // Teste

                // Pega os elementos pelo ID
                const iframeContainer = document.getElementById('iframeContainer');
                const toggleBtn = document.getElementById('toggleMaximizeBtn');
                const icon = toggleBtn.querySelector('i');

                // Verifica se o container foi encontrado
                if (iframeContainer) {
                    // Adiciona ou remove a classe
                    iframeContainer.classList.toggle('maximized');

                    // --- Lógica opcional para trocar o ícone ---
                    if (iframeContainer.classList.contains('maximized')) {
                        icon.classList.remove('fa-arrows-alt');
                        icon.classList.add('fa-compress');
                        toggleBtn.title = "Minimizar Tela";
                    } else {
                        icon.classList.remove('fa-compress');
                        icon.classList.add('fa-arrows-alt');
                        toggleBtn.title = "Maximizar Tela";
                    }
                    // --- Fim da lógica opcional ---

                } else {
                    console.error("ERRO: Container do iframe não foi encontrado!");
                }
            }
        </script>
    </form>
</asp:Content>

