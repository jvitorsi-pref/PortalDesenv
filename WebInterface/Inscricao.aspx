<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inscricao.aspx.cs" Inherits="WebInterface.Inscricao" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../Includes/JavaScripts/mascara.js"></script>
    <script type="text/javascript" src="../../../Includes/JavaScripts/jquery_183.min.js"></script>
    <link rel="stylesheet" href="../../../Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="../../../Includes/SweetAlert/sweetalert2.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row" style="background-color:#fff;">
        <div class="col-100">
            <p class="Titulo" style="text-align:center;">Inscrição para Cursos</p>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">E-mail:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtEmail" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu e-mail completo"></asp:TextBox>
                <asp:Label ID="lblIDUsuario" runat="server" Visible="false"></asp:Label>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Nome Completo:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNome" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Informe seu nome completo"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Secretaria:</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlSecretaria" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Descritivo Área:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtArea" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    placeholder="Departamento/Gerência/Área (etc.)"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Telefone:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTelefone" runat="server" Width="150px" placeholder="(11) 1234-5678" onkeyup="formataTelefone(this,event);"
                CssClass="caixa_texto_menor" MaxLength="14"></asp:TextBox>
            </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Qual seu nível de conhecimento de geoprocessamento?</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlNivelGeo" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Qual seu nível de conhecimento do software QGIS?</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlNivelQgis" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="false">
                </asp:dropdownlist>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Curso disponível desejado:</div>
	        <div class="col-75" style="text-align:left;"> 
                <asp:dropdownlist id="ddlCurso" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="500px" autopostback="true" OnSelectedIndexChanged="ddlCurso_SelectedIndexChanged">
                </asp:dropdownlist>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;" id="trCurso" runat="server">
	        <div class="col-100" style="text-align:left;">
	            <asp:Label ID="lblCurso" runat="server" Text="teste"></asp:Label>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-25" style="text-align:left;font-weight:bold;">Outros Asssuntos ou informações:</div>
	        <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtAssuntos" runat="server" Width="500px" CssClass="caixa_texto_menor" 
                    placeholder="Quais conteúdos ou assuntos você gostaria que fossem abordados nos cursos? Deseja nos fornecer alguma outra informação." 
                    Height="120px" TextMode="MultiLine"></asp:TextBox>
	        </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;">
	        <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Enviar" Width="100px"
                causesvalidation="False" OnClick="btnAcao_Click" />
	        </div>
        </div>
    
    </div>

</asp:Content>
