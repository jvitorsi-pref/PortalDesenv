<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="TemaCamadaCategoriaListar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.TemaCamadaCategoriaListar" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminMetadadosAux.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Temas Camadas Categorias</h2>
            <div class="col-100" style="text-align:right;">
                Clique para adicionar um novo tema: <asp:button id="btnAdicionar" runat="server" cssclass="botao" text="Adicionar" Width="100px"
                causesvalidation="False" onclick="btnAdicionar_Click" accesskey="L" tooltip="Adicionar Registro (Alt + A)" />
			</div>

            <div class="col-100" style="text-align:right;">
                Clique para alterar o tema de uma camada: <asp:button id="btnAlterar" runat="server" 
                    cssclass="botao" text="Alterar Camada/Tema" Width="180px"
                causesvalidation="False" onclick="btnAlterar_Click"  />
			</div>

            <div class="col-100" style="text-align:right;">
				<img src="../../../Includes/Icones/ico_Ver.png" style="border:none;">&nbsp;Ver&nbsp;
				<img src="../../../Includes/Icones/ico_Editar.png" style="border:none;">&nbsp;Editar&nbsp;
				<img src="../../../Includes/Icones/ico_Listar.png" style="border:none;">&nbsp;Listar&nbsp;
				<img src="../../../Includes/Icones/ico_Aprovado.png" style="border:none;">&nbsp;Ativo&nbsp;
				<img src="../../../Includes/Icones/ico_Reprovado.png" style="border:none;">&nbsp;Inativo&nbsp;
                <asp:DataGrid ID="gdvGrid" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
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
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Ver.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para ver&quot;&gt;"
						    CommandName="ver" HeaderText="Ver" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Editar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para editar&quot;&gt;"
						    CommandName="editar" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>

                        <asp:BoundColumn DataField="NOME" HeaderText="Nome Tema"></asp:BoundColumn>
                        <asp:BoundColumn DataField="ATIVO" HeaderText="Ativo" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>

					    <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Listar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para camadas&quot;&gt;"
						    CommandName="camadas" HeaderText="Camadas" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>
					    <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Listar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para categorias&quot;&gt;"
						    CommandName="categorias" HeaderText="Categorias" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				</asp:DataGrid>
            </div>
        </div>
    </div>
</form>
</asp:Content>