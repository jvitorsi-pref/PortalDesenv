<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AlunoEditar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.AlunoEditar" %>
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
        <div class="row">
            <div class="col-100">
                <p class="Titulo" style="text-align:center;">Dados do Aluno</p>
            </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNome" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu nome completo"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtEmail" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu e-mail completo"></asp:TextBox>
	            <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtSituacao" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtCurso" runat="server" Visible="false"></asp:TextBox>
            </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Secretaria:</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlSecretaria" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Descritivo Área:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtArea" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                    placeholder="Departamento/Gerência/Área (etc.)"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTelefone" runat="server" Width="150px" placeholder="(11) 1234-5678" onkeyup="formataTelefone(this,event);"
                CssClass="caixa_texto_menor" MaxLength="14"></asp:TextBox>
            </div>
	        <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Atualizar" Width="100px"
                causesvalidation="False" OnClick="btnAcao_Click" />
	        </div>
        </div>
    </div>
</form>
</asp:Content>
