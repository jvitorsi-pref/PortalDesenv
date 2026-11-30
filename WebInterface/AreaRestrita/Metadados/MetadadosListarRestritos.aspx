<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MetadadosListarRestritos.aspx.cs" Inherits="WebInterface.AreaRestrita.Metadados.MetadadosListarRestritos" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row" id="divPesquisar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Consulta Metadados - Público e Restrito</h2>
            <h2 Class="Subtitulo" style="text-align:center;"><br />Metadados disponíveis no Catálogo do SIGA (público)
                <br />Metadados das camadas <u>não disponíveis</u> ao público (restrito)</h2>
            <h2 Class="SubSubtitulo" style="text-align:center;font-weight:normal;font-size:12px;">Camadas restritas podem ser encontradas no "Meu Mapa" 
                ou na conexão no QGIS/Geomedia, se possuir permissão</h2>
            <div class="row">
                <div class="col-16" style="width:17%">
                    <div><b>Tema</b></div>
                    <div><asp:DropDownList ID="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="200px" autopostback="True" OnTextChanged="Combos_TextChanged"></asp:DropDownList></div>
                </div>
                <div class="col-16" style="width:17%">
                    <div><b>Camada</b></div>
                    <div><asp:DropDownList ID="ddlCamada" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="200px" autopostback="True" OnTextChanged="Combos_TextChanged"></asp:DropDownList></div>
                </div>
                <div class="col-16" style="width:17%">
                    <div><b>Responsável</b></div>
                    <div><asp:DropDownList ID="ddlResponsavel" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="200px" autopostback="True" OnTextChanged="Combos_TextChanged"></asp:DropDownList></div>
                </div>
                <div class="col-16" style="width:17%">
                    <div><b>Palavra Chave</b></div>
                    <div><asp:TextBox ID="txtPalavraChave" runat="server" CssClass="caixa_texto_menor" 
                        width="200px" Height="48px"></asp:TextBox></div>
                </div>
                <div class="col-20">
                    <div>&nbsp;</div>
                    <div>
                        <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" OnClick="btnPesquisar_Click" Text="Pesquisar" />
                        <asp:Button ID="btnLimpar" runat="server" CssClass="botao" OnClick="btnLimpar_Click" Text="Limpar" />
                    </div>
                </div>
            </div>

            <div class="row" id="divListar" runat="server">
                <div class="col-100" style="text-align:center;">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th> <!-- Ver -->
                                <th class="no-sort coluna-icone"></th> <!-- Mapa -->
                                <th>Tema</th>
                                <th>Camada</th>
                                <th>Responsável</th>
                                <th>Data</th>
                                <th>Acesso</th>
                                <th>Nome conexão</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td><img src="../../Includes/Icones/ico_Ver.png" class="action-icon" data-action="ver" title="Ver" style="cursor:pointer;" /></td>
                                        <td><img src="../../Includes/Icones/ico_map.png" class="action-icon" data-action="pagvalida" title="Mapa" style="cursor:pointer;" /></td>
                                        <td><%# Eval("TEMA") %></td>
                                        <td><%# Eval("CAMADA") %></td>
                                        <td><%# Eval("RESPONSAVEL") %></td>
                                        <td><%# Eval("DATA", "{0:dd/MM/yyyy}") %></td>
                                        <td><%# Eval("TPO_ACESSO") %></td>
                                        <td><%# Eval("NOME_CONEXAO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
				    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                </div>
            </div>
	    </div>
        
        <div class="row" id="divMapa" runat="server">
             <div id="iframeContainer" class="row" style="position: relative;">
                <button type="button" id="toggleMaximizeBtn" title="Maximizar/Minimizar Tela" onclick="toggleMaximize()">
                    <i class="fa fa-arrows-alt"></i>
                </button>
                <div class="col-100">
                    <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/index_Pagina_Validacao.aspx?id=<%= txtNomPagina.Text %>" 
                    style="border:none;width:100%; min-height:700px; display: block;"></iframe>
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