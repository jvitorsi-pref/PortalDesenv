<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasObserv.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Camadas.CamadasObserv" %>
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
        <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
        <div class="row">
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAntes" runat="server" cssclass="botao" onclick="btnAntes_Click"
                    text="  &lt;&lt;  " />
                &nbsp;<asp:button id="btnDepois" runat="server" cssclass="botao" onclick="btnDepois_Click"
                    text="  &gt;&gt;  " />
                <asp:TextBox ID="txtIds" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtIDNovaCamada" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtIndex" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtSituacao" runat="server" Visible="false"></asp:TextBox>
            </div>

            <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;">Situação: 
                <asp:Label ID="lblSituacao" runat="server" ForeColor="Red"></asp:Label>
            <br />Detalhes:
                <asp:ImageButton id="MsgDetalhe" runat='server' ImageUrl="~/Includes/Icones/ico_Info.png" OnClick="MsgDetalhe_Click" ToolTip="Detalhe" />
            <br />Observações:
            <br />
                <asp:TextBox ID="txtObservacao" runat="server" CssClass="caixa_texto_menor" placeholder="Descreva a observação" 
                width="700px" Height="150px" TextMode="MultiLine" MaxLength="1000"></asp:TextBox>
                <asp:TextBox ID="txtIdObs" runat="server" Visible="false"></asp:TextBox>
                <asp:button id="btnIncluir" runat="server" cssclass="botao" text="Incluir" Width="100px"
                causesvalidation="False" OnClick="btnIncluir_Click" />
            </div>
        
            <div class="col-100" style="text-align:right;" id="trGrid" runat="server" >
				<img src="../../../Includes/Icones/ico_Editar.png" style="border:none;">&nbsp;Editar&nbsp;

                <asp:DataGrid ID="gdvPesquisar" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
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
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Editar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para editar&quot;&gt;"
						    CommandName="edit" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
					    </asp:ButtonColumn>
                        <asp:BoundColumn DataField="DTA_INCLUSAO" HeaderText="Data"></asp:BoundColumn>
                        <asp:BoundColumn DataField="DSC_OBSERVACAO" HeaderText="Observação"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				</asp:DataGrid>
            </div>
    
        </div>
    </div>
</form>
</asp:Content>
