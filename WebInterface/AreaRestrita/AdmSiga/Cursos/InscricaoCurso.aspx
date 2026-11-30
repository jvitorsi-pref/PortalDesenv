<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="InscricaoCurso.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Cursos.InscricaoCurso" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align: left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <div class="col-100">
                <p class="Titulo" style="text-align:center;">Inscrição para Cursos</p>
                <%--<p class="Subtitulo" style="text-align:center;">Sua inscrição ficará em nossa lista de espera caso não tenhamos curso com data aberta</p>--%>
            </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtEmail" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu e-mail completo"></asp:TextBox>
                <asp:Label ID="lblIDUsuario" runat="server" Visible="false"></asp:Label>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNome" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu nome completo"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Secretaria:</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlSecretaria" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Descritivo Área:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtArea" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Departamento/Gerência/Área (etc.)"></asp:TextBox>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTelefone" runat="server" Width="150px" placeholder="(11) 1234-5678" onkeyup="formataTelefone(this,event);"
                CssClass="caixa_texto_menor" MaxLength="14"></asp:TextBox>
            </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Qual seu nível de conhecimento de geoprocessamento?</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlNivelGeo" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Qual seu nível de conhecimento do software QGIS?</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlNivelQgis" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Curso disponível desejado:</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlCurso" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="true" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged">
                </asp:dropdownlist>
                <br />
                <p style="text-align:left;color:red; font-size:12px;">Caso não tenha o curso com a data disponível, se inscreva em nossa lista de espera</p>
	        </div>
	        
            <div class="col-100" style="text-align:left;" id="trCurso" runat="server">
	            <asp:Label ID="lblCurso" runat="server" Text="teste"></asp:Label>
	        </div>
	        <div class="col-25" style="text-align:left;font-weight:bold;">Outros Asssuntos ou informações:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtAssuntos" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                    placeholder="Quais conteúdos ou assuntos você gostaria que fossem abordados nos cursos? Deseja nos fornecer alguma outra informação." 
                    Height="120px" TextMode="MultiLine"></asp:TextBox>
	        </div>
	        <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Enviar" Width="100px"
                causesvalidation="False" OnClick="btnAcao_Click" />
	        </div>
        </div>
    </div>
</form>
</asp:Content>
