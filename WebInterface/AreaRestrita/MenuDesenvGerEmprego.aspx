<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MenuDesenvGerEmprego.aspx.cs" Inherits="WebInterface.AreaRestrita.MenuDesenvGerEmprego" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <!--Começa Botões de navegação-->
        <div class="AreaNaveg-grid">
            <div class="AreaNaveg-card">
                <a id="linkAntenas" runat="server" href="~/AreaRestrita/SDGE/AntenasTelefonia.aspx" class="AreaNaveg-botao">
                    Antenas de Telefonia
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkCorredores" runat="server" href="~/AreaRestrita/SDGE/CorredoresComerciais.aspx" class="AreaNaveg-botao">
                    Corredores Comerciais
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkCircuitoEmpreend" runat="server" href="~/AreaRestrita/SDGE/CircuitoEmpreendedorismo/MenuCircuitoEmpreendedorismo.aspx" class="AreaNaveg-botao">
                    Circuito Empreendedorismo
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkMarcasAssociadas" runat="server" href="~/AreaRestrita/SDGE/MarcasAssociadas.aspx" class="AreaNaveg-botao">
                    Marcas Associadas
                </a>
            </div>
            <div class="AreaNaveg-card">
                <a id="linkShoppingCenters" runat="server" href="~/AreaRestrita/SDGE/ShoppingCenters.aspx" class="AreaNaveg-botao">
                    Shopping Centers
                </a>
            </div>
        </div>
    
    </div>
</form>
</asp:Content>
