<%@ Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ConsultaBairro.aspx.cs" Inherits="WebInterface.AreaRestrita.Consultas.ConsultaBairro" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnableScriptGlobalization="true"></asp:ScriptManager>
      <div id="loading" class="loadingDiv">
          <div id="loadingMessage"></div>
      </div>
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuConsultas.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Consultar Dados do Bairro</h2>
            <div class="row">
                <div class="col-100" style="text-align:center; position: relative; display: inline-block;">
                    <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" TabIndex="5" DataTextField="DSC" DataValueField="COD" Width="500px" AutoPostBack="true"
                        onkeypress="javascript:return handleEnter(this, event);"  onchange="mostrarLoading();" OnSelectedIndexChanged="ddlBairro_SelectedIndexChanged"></asp:DropDownList>
                    <asp:button id="btnLimpar" runat="server" cssclass="botao" causesvalidation="False"
                        Text="Limpar" width="150px" Visible="false" OnClick="btnLimpar_Click" />
			    </div>
            </div>

            <div class="row Detalhes" id="divResultado" runat="server">
                <div class="col-50">
                    <div class="PainelDados-container">
                        <div class="PainelDados-cards">
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>CÓDIGO DO BAIRRO</b>
                                <br /><br />
                                <asp:Label ID="lblCodBairro" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>POPULAÇÃO</b>
                                <br /><br />
                                <asp:Label ID="lblNumPopulacao" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>ÁREA</b>
                                <br /><br />
                                <asp:Label ID="lblNumArea" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-50" style="border:none;">
                    <iframe src="https://sigamapa.santoandre.sp.gov.br/index_Bairro.aspx?cod_bairro=<%= lblCodBairro.Text %>"
                        class="iframeMapSemBorda" style="height: 320px; width: 650px;" ></iframe>
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>

