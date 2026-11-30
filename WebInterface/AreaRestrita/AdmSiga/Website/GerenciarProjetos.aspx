<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarProjetos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Website.GerenciarProjetos" %>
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
        <div class="row" id="divListar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Estudos/Parcerias</h2>
            <div class="col-100" style="text-align:center;">
                <asp:DropDownList ID="ddlProjetos"  runat="server" cssclass="ComboBox" 
                        width="300px" AutoPostBack="True" OnTextChanged="ddlProjetos_TextChanged">
                        <asp:ListItem Value="">Selecione</asp:ListItem>
                        <asp:ListItem Value="Academicos.html">Acadêmicos</asp:ListItem>
                        <asp:ListItem Value="DicionarioRuas.html">Dicionário de Ruas</asp:ListItem>
                        <asp:ListItem Value="EstudoFotov.html">Estudo Fotovoltaico</asp:ListItem>
                        <asp:ListItem Value="GeoBim.html">GeoBim</asp:ListItem>
                        <asp:ListItem Value="INDE.html">INDE</asp:ListItem>
                        <asp:ListItem Value="UC_ParquePedroso.html">Mapeamento de UC</asp:ListItem>
                        <asp:ListItem Value="MonitDemogr.html">Monitor Demográfico</asp:ListItem>
                        <asp:ListItem Value="Observatorio.html">Observatório</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="row" id="divEditar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Editar Estudos/Parcerias</h2>
            <div class="col-100" style="text-align:right;">
                <asp:Label runat="server" CssClass="Texto10Vermelho">Utilize fonte Verdana com tamanho 16 para ficar padronizado</asp:Label>
            </div>
            <div class="col-100" style="text-align:left;">
                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server" width="99%" height="400px" ></CKEditor:CKEditorControl>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnSalvar" runat="server" cssclass="botao" OnClientClick="mostrarLoading()" 
                    text="Salvar" onclick="btnSalvar_Click" tooltip="Salvar" />
                <asp:button id="btnGravar" runat="server" cssclass="botao" OnClientClick="mostrarLoading()" 
                    text="Salvar e Voltar" onclick="btnGravar_Click" tooltip="Gravar e Voltar" />
                <asp:button id="btnVisualizar" runat="server" cssclass="botao" 
                    text="Visualizar" onclick="btnVisualizar_Click" tooltip="Visualizar" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
