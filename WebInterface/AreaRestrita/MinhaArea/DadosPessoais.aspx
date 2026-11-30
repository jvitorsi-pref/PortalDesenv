<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DadosPessoais.aspx.cs" Inherits="WebInterface.AreaRestrita.MinhaArea.DadosPessoais" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuAreaDadosPessoais.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="row" style="background-color:#f4f4f4;">
        <h2 Class="Titulo" style="text-align:center;"><br />Dados Pessoais</h2>

        <div class="row">
            <div class="col-16" style="text-align:left;font-weight:bold;">E-mail:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtEmail" runat="server" CssClass="label" width="430px" Enabled="false" ></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Nome:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtNome" runat="server" CssClass="label" Width="430px" Enabled="false" ></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Telefone:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtTelefone" runat="server" Width="150px" placeholder="(11)1234-5678" onkeyup="formataTelefone(this,event);"
                 onkeypress="javascript:return handleEnter(this, event);" CssClass="caixa_texto_menor" MaxLength="15" TabIndex="1"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Celular:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtCelular" runat="server" Width="150px" placeholder="(11)9876-5432" onkeyup="formataCelular(this,event);"
                onkeypress="javascript:return handleEnter(this, event);" CssClass="caixa_texto_menor" MaxLength="15" TabIndex="2"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Ident. Funcional (PMSA):</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtIf" runat="server"  onkeyup="formataIF(this,event);" placeholder="000.000-0"
                onkeypress="javascript:return handleEnter(this, event);" Width="90px" CssClass="caixa_texto_menor" MaxLength="9" TabIndex="3"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Cargo:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtCargo" runat="server" Width="430px" TabIndex="4" CssClass="caixa_texto_menor" 
                onkeypress="javascript:return handleEnter(this, event);" MaxLength="100"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Departamento:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtDepto" runat="server" Width="430px" placeholder="Secretaria/Departamento/Gerência/Encarregatura"
                onkeypress="javascript:return handleEnter(this, event);" CssClass="caixa_texto_menor" MaxLength="100" TabIndex="5"></asp:TextBox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Local de Trabalho:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtLocal" runat="server" Width="430px"  TabIndex="6" placeholder="Prédio - Andar - Sala"
                onkeypress="javascript:return handleEnter(this, event);" CssClass="caixa_texto_menor" MaxLength="100"></asp:TextBox>
            </div>
        </div>
        <div class="col-100" style="text-align:center;">
            <asp:button id="btnGravar" runat="server" cssclass="botao" text="Salvar" Width="100px"
            causesvalidation="False" onclick="btnGravar_Click" />
        </div>
    </div>
</form>
</asp:Content>