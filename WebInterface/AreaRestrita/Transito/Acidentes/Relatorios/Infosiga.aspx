<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Infosiga.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.Relatorios.Infosiga" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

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
            <h2 Class="Titulo" style="text-align:center;"><br />INFOSIGA</h2>
            <h2 Class="Titulo" style="text-align:center; color:#48a638;"><br />Mapeados</h2>

            <div class="col-100" style="text-align:left;">
                <asp:DataGrid ID="gdvMapeado" runat="server" SelectedItemStyle-Font-Bold="true"
				    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
				    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" AutoGenerateColumns="False" PageSize="20" 
                    AllowPaging="True" OnPageIndexChanged="gdvMapeado_PageIndexChanged" >
                    <PagerStyle Mode="NumericPages" HorizontalAlign="Right">
                    </PagerStyle>
				    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
				    </SelectedItemStyle>
				    <AlternatingItemStyle BackColor="LightGray"></AlternatingItemStyle>
				    <HeaderStyle cssclass="DataGridHeader" Font-Bold="True" >
				    </HeaderStyle>
				    <Columns>
					    <asp:BoundColumn HeaderText="NUM_DELEGACIA" DataField="NUM_DELEGACIA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NUM_BO_RDO" DataField="NUM_BO_RDO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="ANO_BO_RDO" DataField="ANO_BO_RDO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DTA_OBITO" DataField="DTA_OBITO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DSC_LOGRADOURO" DataField="DSC_LOGRADOURO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_VEICULO_VITIMA" DataField="TPO_VEICULO_VITIMA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_VITIMA" DataField="TPO_VITIMA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_ACIDENTE" DataField="TPO_ACIDENTE"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DSC_SEXO" DataField="DSC_SEXO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="FAIXA_ETARIA" DataField="DSC_FAIXA_ETARIA"></asp:BoundColumn>
				    </Columns>
			    </asp:DataGrid>
            </div>
        
            <div class="col-100" style="text-align:right;">
                <asp:Label CssClass="Texto14VerdeEscuro" ID="lblTotalMap" runat="server" Text="Label" Font-Bold="true"></asp:Label>
                <br />
                <asp:ImageButton ID="btnDownload1" runat="server" 
                            ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload1_Click" />
            </div>
            
            <h2 Class="Titulo" style="text-align:center; color:#48a638;"><br />Não Mapeados</h2>

            <div class="col-100" style="text-align:left;">
                <asp:DataGrid ID="gdvNaoMapeado" runat="server" SelectedItemStyle-Font-Bold="true"
				    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
				    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" AutoGenerateColumns="False" PageSize="20" 
                    AllowPaging="True" OnPageIndexChanged="gdvNaoMapeado_PageIndexChanged">
                    <PagerStyle Mode="NumericPages" HorizontalAlign="Right">
                    </PagerStyle>
				    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
				    </SelectedItemStyle>
				    <AlternatingItemStyle BackColor="LightGray"></AlternatingItemStyle>
				    <HeaderStyle cssclass="DataGridHeader" Font-Bold="True" >
				    </HeaderStyle>
				    <Columns>
					    <asp:BoundColumn HeaderText="NUM_DELEGACIA" DataField="NUM_DELEGACIA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="NUM_BO_RDO" DataField="NUM_BO_RDO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="ANO_BO_RDO" DataField="ANO_BO_RDO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DTA_OBITO" DataField="DTA_OBITO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DSC_LOGRADOURO" DataField="DSC_LOGRADOURO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_VEICULO_VITIMA" DataField="TPO_VEICULO_VITIMA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_VITIMA" DataField="TPO_VITIMA"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="TPO_ACIDENTE" DataField="TPO_ACIDENTE"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="DSC_SEXO" DataField="DSC_SEXO"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText="FAIXA_ETARIA" DataField="DSC_FAIXA_ETARIA"></asp:BoundColumn>
				    </Columns>
			    </asp:DataGrid>
            </div>
            
            <div class="col-100" style="text-align:right;">
                <asp:Label CssClass="Texto14VerdeEscuro" ID="lblTotalNaoMap" runat="server" Text="Label" Font-Bold="true"></asp:Label>
                <br />
                <asp:ImageButton ID="btnDownload2" runat="server" 
                            ImageUrl="~/Includes/filetype-ico/excel-xls-icon-64x64.png" onclick="btnDownload2_Click" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
