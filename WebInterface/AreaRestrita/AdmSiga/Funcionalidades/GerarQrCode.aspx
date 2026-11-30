<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerarQrCode.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Funcionalidades.GerarQrCode" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuFuncionalidades.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row" id="divCadastro" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Gerar QrCode</h2>
            <div class="col-25" style="text-align:left;font-weight:bold;">Url:</div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtUrl" runat="server" cssclass="caixa_texto_menor" width="100%" TabIndex="2"
                maxlength="1000" style="text-transform: none" placeholder="Url completa"></asp:textbox>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Nome Arquivo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtNomeArquivo" runat="server" cssclass="caixa_texto_menor" width="100%" TabIndex="3"
                maxlength="100" style="text-transform: none" placeholder="Digite um nome para o QrCode"></asp:textbox>
            </div>
            <div class="col-100"  style="text-align:center;">
                    <asp:button id="btnGerar" runat="server" cssclass="botao" text="Gerar"
                    onclick="btnGerar_Click" accesskey="G" tooltip="Gerar (Alt + G)" />
                    &nbsp;<asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                    causesvalidation="False" onclick="btnLimpar_Click" accesskey="L" tooltip="Limpar (Alt + L)" />
            </div>
            <div class="col-100"  style="text-align:center;" id="imgQrCode" runat="server">
                <img src="<%=txtCaminho.Text %>" width="25%" />
                <asp:TextBox ID="txtCaminho" runat="server" Visible="false"></asp:TextBox>
                <br />
                <asp:ImageButton ID="btnDownload" runat="server" ImageUrl="~/Includes/Icones/ico_Download.png" onclick="btnDownload_Click" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
