<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="VincularCanalGrupo.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.VincularCanalGrupo" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
        <h2 Class="Titulo" style="text-align:center;"><br />Víncular Grupo X Canal Páginas</h2>
            <div class="col-25" style="text-align:right;font-weight:bold;">Grupo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="LstGrupo" runat="server" cssclass="ComboBox" datatextfield="DSC"
                        datavaluefield="COD" width="435px" autopostback="True"
                        onselectedindexchanged="LstGrupo_SelectedIndexChanged">
                </asp:dropdownlist>
            </div>
            <div class="col-33" style="text-align:left;font-weight:bold;">
                Canais Disponíveis
                <br />
                <asp:listbox id="lstCanaisDisponivel" runat="server" width="100%" datatextfield="DSC"
                        datavaluefield="COD" rows="16" height="262px" cssclass="ComboBox"></asp:listbox>
            </div>
            <div class="col-33" style="text-align:center;font-weight:bold;">
                <asp:button id="btnIncluirCanal" runat="server" cssclass="botao" onclick="btnIncluirCanal_Click"
                text="  &gt;&gt;  " /><br />
                <br />
                <asp:button id="btnExcluirCanal" runat="server" cssclass="botao" onclick="btnExcluirCanal_Click"
                text="  &lt;&lt;  " />
            </div>
            <div class="col-33" style="text-align:left;font-weight:bold;">
                Canais Associados
                <br />
                <asp:listbox id="lstCanaisAssociado" runat="server" width="100%" datatextfield="DSC"
                        datavaluefield="COD" rows="16" height="262px" cssclass="ComboBox"></asp:listbox>
            </div>
            <div class="col-100"  style="text-align:center;">
                <asp:button id="btnGravar" runat="server" cssclass="botao" text="Gravar"
                onclick="btnGravar_Click" accesskey="G" tooltip="Gravar Registro (Alt + G)" />
                &nbsp;<asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                causesvalidation="False" onclick="btnLimpar_Click" accesskey="L" tooltip="Limpar Registro (Alt + L)" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
