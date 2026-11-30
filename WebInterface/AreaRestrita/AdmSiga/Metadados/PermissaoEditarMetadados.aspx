<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="PermissaoEditarMetadados.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.PermissaoEditarMetadados" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminPermissaoMetadados.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row" style="background-color:#f4f4f4;">
            <h2 Class="Titulo" style="text-align:center;"><br />Permissão de Edição de Metadados</h2>
            <div class="col-25" style="text-align:right;font-weight:bold;">Usuário:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="lstUsuario" runat="server" cssclass="ComboBox" datatextfield="NOM_USUARIO"
                datavaluefield="DSC_EMAIL" width="435px" autopostback="True"
                onselectedindexchanged="lstUsuario_SelectedIndexChanged">
                </asp:dropdownlist>
            </div>
            <div class="col-100" id="trGrid" runat="server">
                <asp:DataGrid ID="gdvDados" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
				    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
				    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" ItemStyle-HorizontalAlign="Left"
                    HeaderStyle-HorizontalAlign="Center">
				    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
				    </SelectedItemStyle>
				    <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
				    <HeaderStyle CssClass="DataGridHeader">
				    </HeaderStyle>
				    <Columns>
					    <asp:BoundColumn DataField="ID" HeaderText="ID" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Excluir.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para excluir&quot;&gt;"
						    CommandName="delete" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>
                        <asp:BoundColumn DataField="TEMA" HeaderText="Tema"></asp:BoundColumn>
                        <asp:BoundColumn DataField="CAMADA" HeaderText="Camada"></asp:BoundColumn>
                    </Columns>
				    <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
			    </asp:DataGrid>
            </div>
            <div class="col-100" id="trTema" runat="server">
	            <div class="col-25" style="text-align:right;font-weight:bold;">Tema:</div>
	            <div class="col-75" style="text-align:left;">
                    <asp:dropdownlist id="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlTema_SelectedIndexChanged">
                    </asp:dropdownlist>
                    <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
	            </div>
            </div>
            <div class="col-100" id="trCamada" runat="server">
	            <div class="col-25" style="text-align:right;font-weight:bold;">Camada:</div>
	            <div class="col-75" style="text-align:left;">
                    <asp:dropdownlist id="ddlCamada" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlCamada_SelectedIndexChanged">
                    </asp:dropdownlist>
                    <asp:button id="btnIncluir" runat="server" cssclass="botao" text="Incluir"
                onclick="btnIncluir_Click" tooltip="Incluir" />
	            </div>
            </div>
            <div class="col-100"  style="text-align:center;">
                <asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                causesvalidation="False" onclick="btnLimpar_Click" tooltip="Limpar" />
            </div>
        </div>
    </div>
</form>
</asp:Content>