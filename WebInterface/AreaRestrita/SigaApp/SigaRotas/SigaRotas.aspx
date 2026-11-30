<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AreaRestrita/Portal.Master" CodeBehind="SigaRotas.aspx.cs" Inherits="WebInterface.AreaRestrita.SigaApp.SigaRotas.SigaRotas" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuSigaApp.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div id="iframeContainer" class="row" style="position: relative;">
        <button type="button" id="toggleMaximizeBtn" title="Maximizar/Minimizar Tela" onclick="toggleMaximize()">
            <i class="fa fa-arrows-alt"></i>
        </button>
        <div class="col-100">
            <iframe src="../../SigaApp/SigaRotas/public/index.html?v=20261124b" 
                style="border:none;width:100%; min-height:700px; display: block;">
            </iframe>
        </div>
        <asp:TextBox ID="txtUser" runat="server" Visible="false"></asp:TextBox>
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