<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ConsultaLogradouro.aspx.cs" Inherits="WebInterface.AreaRestrita.Consultas.ConsultaLogradouro" %>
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
            <h2 Class="Titulo" style="text-align:center;"><br />Consultar Dados do Logradouro</h2>
            <div class="row">
                <div class="col-100" style="text-align:center;" style="position: relative; display: inline-block;">
                    <asp:TextBox ID="ListaEndereco" runat="server" Width="500px" CssClass="caixa_texto_menor"
                        OnTextChanged="ListaEndereco_TextChanged" AutoPostBack="true"
                        placeholder="Escreva o nome do logradouro e começará a aparecer as opções disponíveis" onchange="mostrarLoading()"></asp:TextBox>
                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="ListaEndereco" runat="server"
                        ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                        CompletionListCssClass="autocomplete_completionListElement_maior"
                        CompletionListItemCssClass="autocomplete_listItem"
                        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                    <asp:button id="btnLimpar" runat="server" cssclass="botao" causesvalidation="False"
                        Text="Limpar" width="150px" Visible="false" OnClick="btnLimpar_Click" />
                    <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
			    </div>
            </div>

            <div class="row Detalhes" id="divResultado" runat="server">
                <div class="col-50">
                    <div class="PainelDados-container">
                        <div class="PainelDados-cards">
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>NOMES ANTERIORES</b>
                                <br /><br />
                                <asp:Label ID="lblNomeAnterior" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>BAIRROS</b>
                                <br /><br />
                                <asp:Label ID="lblBairros" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>OFICIALIZAÇÃO</b>
                                <br /><br />
                                <asp:Label ID="lblOficializacao" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>CEPS</b>
                                <br /><br />
                                <asp:Label ID="lblCeps" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>INÍCIO</b>
                                <br /><br />
                                <asp:Label ID="lblInicio" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>FIM</b>
                                <br /><br />
                                <asp:Label ID="lblFim" runat="server"></asp:Label>
                            </div>
                            <div class="PainelDados-card" style="background-color:white;color:black;">
                                <b>CODLOG</b>
                                <br /><br />
                                <asp:Label ID="lblCodLog" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-50" style="border:none;">
                    <iframe src="https://sigamapa.santoandre.sp.gov.br/index_Logradouro.aspx?cod_log=<%= lblCodLog.Text %>"
                        class="iframeMapSemBorda" style="height: 320px; width: 650px;" ></iframe>
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>
