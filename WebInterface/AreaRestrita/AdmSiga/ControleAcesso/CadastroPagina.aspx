<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CadastroPagina.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.CadastroPagina" %>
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
        <div class="row" id="divCadastro" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Cadastrar Canal de Páginas</h2>
            <div class="col-25" style="text-align:left;"><b>Código:</b></div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtCodigo" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="1"
                maxlength="100" style="text-transform: none"></asp:textbox>
            </div>

            <div class="col-25" style="text-align:left;"><b>Descrição:</b></div>
            <div class="col-75" style="text-align:left;">
                <asp:textbox id="txtDescricao" runat="server" cssclass="caixa_texto_menor" width="430px" TabIndex="2"
                maxlength="100" style="text-transform: none"></asp:textbox>
            </div>

            <div class="col-100"  style="text-align:center;">
                <asp:button id="btnGravar" runat="server" cssclass="botao" text="Gravar"
                onclick="btnGravar_Click" accesskey="G" tooltip="Gravar Registro (Alt + G)" />
                &nbsp;<asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                causesvalidation="False" onclick="btnLimpar_Click" accesskey="L" tooltip="Limpar Registro (Alt + L)" />
                &nbsp;<asp:button id="btnPesquisar" runat="server" cssclass="botao" text="Pesquisar"
                causesvalidation="False" onclick="btnPesquisar_Click" accesskey="P" tooltip="Pesquisar Registro (Alt + P)" />
                &nbsp;<asp:button id="btnExcluir" runat="server" cssclass="botao" text="Excluir"
                causesvalidation="False" Visible="false" onclick="btnExcluir_Click" accesskey="E" tooltip="Excluir Registro (Alt + E)" />
            </div>
        </div>

        <div class="row" id="divPesquisa" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Pesquisar Canal de Páginas</h2>

            <div class="col-100" style="text-align:center;">
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Ver/Selecionar -->
                            <th style="text-align:left">Código do Canal</th>
                            <th style="text-align:left">Descrição do Canal</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("COD_CANAL") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Selecionar.png" class="action-icon" data-action="select" title="Ver" style="cursor:pointer;" /></td>
                                    <td style="text-align:left"><%# Eval("COD_CANAL") %></td>
                                    <td style="text-align:left"><%# Eval("DSC_CANAL") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
				<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
			</div>

        </div>
    </div>
</form>
</asp:Content>
