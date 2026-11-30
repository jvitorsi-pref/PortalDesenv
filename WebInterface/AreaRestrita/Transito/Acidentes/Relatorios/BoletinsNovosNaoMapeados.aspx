<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="BoletinsNovosNaoMapeados.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.Relatorios.BoletinsNovosNaoMapeados" %>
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
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Transito/Acidentes/MenuRelatoriosAcidentes.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Sinistros para mapear</h2>

            <div class="col-100" style="text-align:left;">
                <asp:DataGrid ID="gdvParaMapear" runat="server" SelectedItemStyle-Font-Bold="true"
				    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
				    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" AutoGenerateColumns="False" PageSize="20" 
                    AllowPaging="True" OnPageIndexChanged="gdvParaMapear_PageIndexChanged" >
                    <PagerStyle Mode="NumericPages" HorizontalAlign="Right">
                    </PagerStyle>
				    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
				    </SelectedItemStyle>
				    <AlternatingItemStyle BackColor="LightGray"></AlternatingItemStyle>
				    <HeaderStyle cssclass="DataGridHeader" Font-Bold="True" >
				    </HeaderStyle>
				    <Columns>
					    <asp:BoundColumn HeaderText="ID BOLETIM" DataField="ID_BOLETIM"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="COD LOGRADOURO 1" DataField="COD LOGRADOURO1"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NOME LOGRADOURO 1" DataField="NOME LOGRADOURO1"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NRO 1" DataField="NRO1"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="COD LOGRADOURO 2" DataField="COD LOGRADOURO2"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NOME LOGRADOURO 2" DataField="NOME LOGRADOURO2"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NRO 2" DataField="NRO2"></asp:BoundColumn>
				    </Columns>
			    </asp:DataGrid>
            </div>
            <div class="col-100" style="text-align:right;">
                <asp:Label CssClass="Texto14VerdeEscuro" ID="lblTotal" runat="server" Text="Label" Font-Bold="true"></asp:Label>
            </div>
        </div>
    </div>
</form>
</asp:Content>
