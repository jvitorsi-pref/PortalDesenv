<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="MapearAcidentes.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.MapearAcidentes" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    
    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>  
    </div>

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Transito/MenuAcidentes.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
            <div class="PainelDados-container">
                <h2 Class="Titulo" style="text-align:center;">Painel de Mapeamento de Sinistros do EAT</h2>
                <div class="PainelDados-cards">
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>TOTALIZAÇÃO DE BOLETINS</h4>
                        <br />
                        <p class="card-text"><asp:Label ID="lblTotalEat" runat="server" style="margin-left:50px;"></asp:Label></p>
                        <p class="card-text"><asp:Label ID="lblTotalMapeado" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p class="card-text"><asp:Label ID="lblTotalNovos" runat="server" style="margin-left:100px;color:black;"></asp:Label><br /></p>
                    </div>
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>TOTALIZAÇÃO DE MAPEAMENTO</h4>
                        <br />
                        <p><asp:Label ID="lblTotalMap" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lblTotalNaoMap" runat="server" style="margin-left:50px;"></asp:Label></p>
                    </div>
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>MAPEADOO</h4>
                        <br />
                        <p><asp:Label ID="lblMapVia" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lblMapCru" runat="server" style="margin-left:50px;"></asp:Label></p>
                    </div>
                </div>
                <div class="PainelDados-cards">
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>MAPEAMENTO A PARTIR DE 2010</h4>
                        <br />
                        <p><asp:Label ID="lbltotal2010" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lbltotal2010Map" runat="server" style="margin-left:100px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lbltotal2010NoMap" runat="server" style="margin-left:100px;"></asp:Label></p>
                    </div>
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>MAPEAMENTO ATÉ 2009</h4>
                        <br />
                        <p><asp:Label ID="lblTotal2009" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lbltotal2009Map" runat="server" style="margin-left:100px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lbltotal2009NoMap" runat="server" style="margin-left:100px;"></asp:Label></p>
                    </div>
                    <div class="PainelDados-card" style="background-color:darkgray;">
                        <h4>NÃO MAPEADOO</h4>
                        <br />
                        <p><asp:Label ID="lblNoMapVia" runat="server" style="margin-left:50px;"></asp:Label><br /></p>
                        <p><asp:Label ID="lblNoMapCru" runat="server" style="margin-left:50px;"></asp:Label></p>
                    </div>
                </div>
                <div class="PainelDados-cards">

                </div>
            </div>
        </div>

        <div class="row" id="divEditar" runat="server">
            <h2 Class="Titulo" style="text-align:center;">Mapeamento de Sinistros do EAT</h2>
                <div class="flexCardsCenter">
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnMapearVia" runat="server" CssClass="AreaNaveg-botao"
                            Text="Novos na via <br /> (1ª tentativa)" ToolTip="Novos na via"
                            OnClick="btnMapearVia_Click" OnClientClick="mostrarLoading()" />
                    </div>
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnMapearCruzamento" runat="server" CssClass="AreaNaveg-botao"
                        Text="Novos no cruzamento <br /> (1ª tentativa)" ToolTip="Novos no cruzamento"
                        OnClick="btnMapearCruzamento_Click" OnClientClick="mostrarLoading()" />
                    </div>
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnReMapeadoVia" runat="server" CssClass="AreaNaveg-botao"
                            Text="Remapear na via <br /> (nova tentativa)" ToolTip="Remapear na via"
                            OnClick="btnReMapeadoVia_Click" OnClientClick="mostrarLoading()" />   
                    </div>
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnReMapeadoCruzamento" runat="server" CssClass="AreaNaveg-botao"
                            Text="Remapear no cruzamento <br /> (nova tentativa)" ToolTip="Remapear no cruzamento"
                            OnClick="btnReMapeadoCruzamento_Click" OnClientClick="mostrarLoading()" />   
                    </div>
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnVitimaVeiculo" runat="server" CssClass="AreaNaveg-botao"
                            Text="Mapear Vítimas e Veículos" ToolTip="Mapear Vítimas e Veículos"
                            OnClick="btnVitimaVeiculo_Click" OnClientClick="mostrarLoading()" />
                    </div>
                    <div class="AreaNaveg-card">
                        <asp:LinkButton ID="btnRemapearCodLog" runat="server" CssClass="AreaNaveg-botao"
                            Text="Remapear CodLog Alterado no EAT" ToolTip="Remapear CodLog Alterado no EAT"
                            OnClick="btnRemapearCodLog_Click" OnClientClick="mostrarLoading()" />
                    </div>
                </div>
        </div>

    </div>
</form>
</asp:Content>
