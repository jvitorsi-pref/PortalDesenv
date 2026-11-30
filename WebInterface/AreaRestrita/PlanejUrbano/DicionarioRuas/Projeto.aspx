<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Projeto.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas.Projeto" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../ckeditor/ckeditor.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>  
    </div>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <div class="row">
    <h2 class="Titulo" style="text-align: center;"><br />Gerenciar Projeto</h2>
        <div class="col-100" style="text-align:center;">
            <CKEditor:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server" Width="100%" Height="400px"></CKEditor:CKEditorControl>
            <br />
            <asp:Button ID="btnAtualizar" runat="server" CssClass="botao" Text="Atualizar"
                TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" 
                OnClientClick="mostrarLoading()"
                AccessKey="A" CausesValidation="False" OnClick="btnAtualizar_Click1" />
        </div>
    </div>
</div>
</form>
</asp:Content>