<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Hierarquizacao.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Hierarquizacao.Hierarquizacao" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>
    </div>

    <div class="row">
        <div class="col-50" style="text-align: left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row">
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;">
                    <br />
                    <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server">Gerenciar Hierarquização Viária</asp:Label></h2>

                    <div class="row" id="divLogra" runat="server" clientidmode="Static">
                        <div class="col-50">
                            <div class="col-25" style="text-align: left; font-weight: bold;">Nome do Logradouro:</div>
                            <div class="col-75" style="text-align: left;">
                                <asp:TextBox ID="txtNomLog" runat="server" Width="400px" CssClass="caixa_texto_menor" OnTextChanged="txtNomLog_TextChanged" AutoPostBack="true" 
                                    MaxLength="500" placeholder="Digite apenas o nome do logradouro. Exemplo:ACLIMAÇÂO" TabIndex="1" 
                                    onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtNomLog" runat="server"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" />
                                <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                            </div>
                            <div class="col-100" style="text-align: center;">
                                <asp:Button ID="btnVerMapa" runat="server" CssClass="botao" Text="Ver Mapa" Width="100px"
                                    TabIndex="8" OnClick="btnVerMapa_Click" CausesValidation="False" />
                                <asp:HiddenField ID="hdfSelecao" runat="server"></asp:HiddenField>
                            </div>

                            <div class="row" id="divMapa" runat="server" clientidmode="Static" style="display: none;">
                                <div class="col-100" style="text-align: center; font-weight: bold;">
                                    <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Hierarquizacao.aspx?cod_log=<%= txtCodLog.Text %>"
                                        style="border: none; width:100%; height:350px;"></iframe>
                                </div>
                            </div>

                            <div class="row" id="divEditar" runat="server" clientidmode="Static" visible="false">

                                <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 30px;">ID:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:DropDownList ID="ddlID" runat="server" AutoPostBack="True" CssClass="ComboBox" OnSelectedIndexChanged="ddlID_SelectedIndexChanged"
                                        DataValueField="ID" Width="300px" TabIndex="3">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-25" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo de Hierarquização:</div>
                                <div class="col-75" style="text-align: left;">
                                    <asp:DropDownList ID="ddlHierarquizacao" runat="server" AutoPostBack="false" CssClass="ComboBox" 
                                        DataTextField="DSC" Width="300px" TabIndex="4">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-100" style="text-align: center;">
                                    <asp:Button ID="btnAtualizar" runat="server" CssClass="botao" Text="Atualizar" Width="100px"
                                        CausesValidation="False" OnClick="btnAtualizar_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                                    <asp:Button ID="btnNovaConsulta" runat="server" CssClass="botao" Text="Nova Consulta" Width="130px"
                                        CausesValidation="False" OnClick="btnNovaConsulta_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()" />
                                </div>
                            </div>
                        </div>

                        <div class="col-50">
                            <iframe src="https://sigamapa.santoandre.sp.gov.br/Restrito/indexRestrito_Hierarquizacao_Completa.aspx"
                                style="border: none; width:100%; height:700px;"></iframe>
                        </div>
                    </div>



            </div>
        </div>


        <script>
            function focusOnEnter(event, targetId) {
                if (event.key === "Enter") {
                    event.preventDefault();
                    document.getElementById(targetId).focus();
                }
            }
            function restrictInput(element, initialValue) {
                const currentValue = element.value;
                const decimalPart = currentValue.split(',')[1];

                if (currentValue.indexOf(initialValue) !== 0) {
                    if (decimalPart) {
                        element.value = initialValue + decimalPart;
                    } else {
                        element.value = initialValue;
                    }
                }
            }

        </script>

    </div>
</form>
</asp:Content>


