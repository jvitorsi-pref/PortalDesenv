<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="EditarProcedimentos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Procedimentos.EditarProcedimentos" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../ckeditor/ckeditor.js"></script>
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
            <h2 Class="Titulo" style="text-align:center;"><br />Editar Procedimentos, Manuais e Documentações</h2>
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
                <asp:Label ID="lblCodProc" runat="server" Text="lblCodProc" Visible="false"></asp:Label>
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
                    DataKeyNames="NOM_ARQUIVO,DSC_TERMO,COD_PROC,TPO_EMAIL,ANEXO" 
                    OnPageIndexChanged="gdvListar_PageIndexChanged">
					<SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
					</SelectedItemStyle>
					<AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
					<HeaderStyle CssClass="DataGridHeader">
					</HeaderStyle>
					<Columns>
                        <asp:BoundColumn DataField="DSC_TITULO" HeaderText="Título"></asp:BoundColumn>
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Listar.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para ver&quot;&gt;"
							CommandName="ver" HeaderText="Listar" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						</asp:ButtonColumn>
		                <asp:BoundColumn DataField="NOM_ARQUIVO" HeaderText="NOM_ARQUIVO" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
		                <asp:BoundColumn DataField="TPO_EMAIL" HeaderText="TPO_EMAIL" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                        <asp:BoundColumn DataField="ANEXO" HeaderText="ANEXO" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                        <asp:BoundColumn DataField="DSC_TERMO" HeaderText="DSC_TERMO" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                        <asp:BoundColumn DataField="COD_PROC" HeaderText="COD_PROC" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				</asp:DataGrid>
            </div>
            <div class="col-66" style="text-align:left;">
                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server" width="99%" height="800px" ></CKEditor:CKEditorControl>
            </div>
            <div class="col-33"></div>
            <div class="col-66" style="text-align:center;">
                <div class="row">
                    <div class="col-33" style="text-align:right;font-weight:bold;">Termos de pesquisa:</div>
                    <div class="col-66" style="text-align:left">
                        <asp:textbox id="txtTermosNovos" runat="server" cssclass="caixa_texto_menor" maxlength="500"
                                    style="text-transform:none" width="500px" Height="80px" TextMode="MultiLine"></asp:textbox>
                    </div>
                    <div class="col-33" style="text-align:right;font-weight:bold;">Proveniente de Email:</div>
                    <div class="col-66" style="text-align:left">
                        <asp:CheckBox ID="TpoEmail" runat="server" Text="Sim" Width="50px"></asp:CheckBox>
                    </div>
                    <div class="col-33" style="text-align:right;font-weight:bold;">Cadastro de ERRO:</div>
                    <div class="col-66" style="text-align:left">
                        <asp:CheckBox ID="TpoErro" runat="server" Text="Sim" Width="50px"></asp:CheckBox>
                    </div>
                    <div class="col-33" style="text-align:right;font-weight:bold;">Arquivos:</div>
                    <div class="col-66" style="text-align:left">
                        <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server"></asp:FileUpload>
                        &nbsp;<asp:button id="btnCarregar" runat="server" cssclass="botao" text="Carregar"
                                    causesvalidation="False" onclick="btnCarregar_Click" />
                    </div>
                </div>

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
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Excluir.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para excluir&quot;&gt;"
							CommandName="excluir" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						</asp:ButtonColumn>
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Download.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para baixar o arquivo&quot;&gt;"
							CommandName="ver" HeaderText="Ver" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						</asp:ButtonColumn>
                        <asp:BoundColumn DataField="NOME" HeaderText="Nome"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				</asp:DataGrid>
            </div>
            <div class="col-33"></div>
            <div class="col-66" style="text-align:center;">
                <asp:button id="btnGravar" runat="server" cssclass="botao" 
                    text="Gravar" onclick="btnGravar_Click" tooltip="Gravar" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
