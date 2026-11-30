<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ConsultarProcedimentos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Procedimentos.ConsultarProcedimentos" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../ckeditor/ckeditor.js"></script>
    <script type="text/javascript">
        function openWin()
        {
            var pagina = parent.open('<%=sUrl %>', '', 'scrollbars=yes,resizable=yes,width=1000,height=750');
            pagina.focus();
            pagina.print();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminProcedimentos.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Consultar Procedimentos, Manuais e Documentações</h2>
                <div class="col-100" style="text-align:center;font-weight:bold;">Pesquise por palavras:
                    <asp:textbox id="txtTermo" runat="server" cssclass="caixa_texto_menor" maxlength="500" 
                        style="text-transform:none" width="500px" ></asp:textbox>
                    &nbsp;Somente sobre QGIS <asp:CheckBox ID="chkQGIS" runat="server" />
                    <br /><br />
                    <asp:button id="btnPesquisar" runat="server" causesvalidation="False" cssclass="botao" 
                        onclick="btnPesquisar_Click" text="Pesquisar" accesskey="P" tooltip="Pesquisar (Alt + P)" />
                    <asp:button id="btnLimpar" runat="server" causesvalidation="False" cssclass="botao" 
                        onclick="btnLimpar_Click" text="Limpar" accesskey="L" tooltip="Limpar (Alt + L)" />
                    <asp:Label ID="lblTermo" runat="server" Text="lblTermo" Visible="false"></asp:Label>
                    <asp:Label ID="lblUrl" runat="server" Text="lblTermo" Visible="false"></asp:Label>
                    <asp:Label ID="lblNomArq" runat="server" Text="lblNomArq" Visible="false"></asp:Label>
                </div>
                <div class="col-33" style="text-align:left;">
                    <b>Ordenação:</b>
                        <asp:DropDownList ID="lstTipo" runat="server" Width="200px" AutoPostBack="true" 
                            OnSelectedIndexChanged="lstTipo_SelectedIndexChanged" CssClass="ComboBox" >
                            <asp:ListItem Text="Selecione" Value="" Selected="True" ></asp:ListItem>                                            
                            <asp:ListItem Text="Título A-Z" Value="TC" ></asp:ListItem>
                            <asp:ListItem Text="Título Z-A" Value="TD" ></asp:ListItem>
                            <asp:ListItem Text="Data Crescente" Value="DC" ></asp:ListItem>
                            <asp:ListItem Text="Data Decrescente" Value="DD" ></asp:ListItem>
                        </asp:DropDownList>
                    <br /><br />
                    <asp:DataGrid ID="gdvListar" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
					    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
					    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" HeaderStyle-HorizontalAlign="Center" 
                        ItemStyle-HorizontalAlign="Left" AllowPaging="true" PageSize="20" 
                        OnPageIndexChanged="gdvListar_PageIndexChanged">
					    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
					    </SelectedItemStyle>
					    <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
					    <HeaderStyle CssClass="DataGridHeader">
					    </HeaderStyle>
					    <Columns>
                            <asp:BoundColumn DataField="DSC_TITULO" HeaderText="Título"></asp:BoundColumn>
                            <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Listar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para ver&quot;&gt;"
							    CommandName="ver" HeaderText="Ver" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						    </asp:ButtonColumn>
		                    <asp:BoundColumn DataField="NOM_ARQUIVO" HeaderText="NOM_ARQUIVO" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
		                    <asp:BoundColumn DataField="TPO_EMAIL" HeaderText="TPO_EMAIL" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ANEXO" HeaderText="ANEXO" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
					    </Columns>
					    <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				    </asp:DataGrid>
                </div>
                <div class="col-66" style="text-align:left;">
                    <iframe id="iframeId" name="iframeId" src="<%=sUrl %>" style="width:99%;height:800px;
                        vertical-align:top;border-color:#d2d2d2;border-radius:20px;border-width:1px;" class="frmFrame" ></iframe>
                    <br /><br />
                    <asp:DataGrid ID="gvdArquivos" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
					    SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
					    BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" HeaderStyle-HorizontalAlign="Center" 
                        ItemStyle-HorizontalAlign="Left" >
					    <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
					    </SelectedItemStyle>
					    <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
					    <HeaderStyle CssClass="DataGridHeader">
					    </HeaderStyle>
					    <Columns>
                            <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Anexo_16x16.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para baixar o anexo&quot;&gt;"
							    CommandName="anexo" HeaderText="Anexo" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						    </asp:ButtonColumn>
                            <asp:BoundColumn DataField="NOME" HeaderText="Nome"></asp:BoundColumn>
					    </Columns>
					    <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				    </asp:DataGrid>
                </div>
                <div class="col-33"></div>
                <div class="col-66" style="text-align:center;">
                    <input type="button" value="Imprimir" class="botao" onclick="openWin()" />
                </div>
        </div>
    </div>
</form>
</asp:Content>
