<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="TopoCondominio.aspx.cs" Inherits="WebInterface.AreaRestrita.CadastroFiscal.TopoCondominio" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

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
        <h2 class="Titulo" style="text-align:center;color:red;">- - - Em desenvolvimento - - -</h2>
        <h2 Class="Titulo" style="text-align:center;"><br />Topo dos Condomínios</h2>
        <div class="col-20" style="text-align:left;font-weight:bold;">Setor:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtSetor" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="2" Width="30px" onkeyup="formataInteiro(this,event);" placeholder="00"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Quadra:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtQuadra" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="3" Width="60px" onkeyup="formataInteiro(this,event);" placeholder="000"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Lote inicial:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtLoteInicial" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="3" Width="60px" onkeyup="formataInteiro(this,event);" placeholder="000"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Lote final:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtLoteFinal" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="3" Width="60px" onkeyup="formataInteiro(this,event);" placeholder="000"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Texto da faixa dos lotes:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtTextoLote" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" Width="250px" placeholder="000 a 000 e 000 a 000"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Nome do condomínio:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtDscCondom" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" Width="250px" placeholder="Residencial Vila"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Área total do Terreno:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtAreaTotal" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" Width="100px" placeholder="00,00"></asp:textbox>
        </div>
        <div class="col-20" style="text-align:left;font-weight:bold;">Área da Unidade:</div>
        <div class="col-30" style="text-align:left;">
            <asp:textbox id="txtAreaUnidade" runat="server" CssClass="caixa_texto_menor" onkeypress="javascript:return handleEnter(this, event);"
                maxlength="100" Width="100px" placeholder="00,00"></asp:textbox>
        </div>
        <div class="col-100" style="text-align:center;">
            <asp:button id="btnGravar" runat="server" cssclass="botao" text="Salvar" Width="100px"
            causesvalidation="False" onclick="btnGravar_Click" />
        </div>
    </div>

</div>
</form>
</asp:Content>
