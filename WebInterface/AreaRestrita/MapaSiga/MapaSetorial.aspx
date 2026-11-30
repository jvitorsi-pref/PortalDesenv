<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MapaSetorial.aspx.cs" Inherits="WebInterface.AreaRestrita.MapaSiga.MapaSetorial" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" 
                Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    
    <div id="iframeContainer" class="row" style="position: relative;">
        <div class="col-100">
            <button type="button" id="toggleMaximizeBtn" title="Maximizar/Minimizar Tela" onclick="toggleMaximize()">
                <i class="fa fa-arrows-alt"></i>
            </button>
            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito.aspx?user=<%= txtUser.Text %>" 
                id="iframeMapa" runat="server" 
                style="border:none;width:100%; min-height:700px; display: block;">
            </iframe>
        </div>
        <asp:TextBox ID="txtUser" runat="server" Visible="false"></asp:TextBox>
        <div class="col-100" style="display: flex; justify-content: center; font-size: 13px; color: #333; padding-top: 10px;">
            <div style="text-align: left;">
                <b style="color: #005a36;"> <i class="fa fa-lightbulb-o" aria-hidden="true"></i> Dicas úteis:</b>
                <ul style="list-style-type: disc; padding-left: 20px; margin-top: 5px; margin-bottom: 0;">
                    <%--<li>Caso não esteja visualizando as últimas atualizações, pressione <b>CTRL + F5</b> para garantir o carregamento da versão mais recente do mapa.</li>--%>
                    <li>Para maximizar o mapa na tela inteira, clique no ícone <i class="fa fa-arrows-alt" aria-hidden="true"></i> que está no canto superior direito do mapa.</li>
                </ul>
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