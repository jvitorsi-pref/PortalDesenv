<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="IncluirProcedimentos.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Procedimentos.IncluirProcedimentos" %>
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
            <h2 Class="Titulo" style="text-align:center;"><br />Incluir Procedimentos, Manuais e Documentações</h2>
            <div class="col-33" style="text-align:right;font-weight:bold;">Tipo do Procedimento:</div>
            <div class="col-66" style="text-align:left">
                <asp:RadioButtonList ID="rbtTpoProc" runat="server" CssClass=""
                    RepeatDirection="Horizontal" Width="300px" BorderStyle="None" Height="20px">
                    <asp:ListItem Value='G'>Geral</asp:ListItem>
                    <asp:ListItem Selected="True" Value='E'>Específico</asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div class="col-33" style="text-align:right;font-weight:bold;">Proveniente de Email:</div>
            <div class="col-66" style="text-align:left">
                <asp:CheckBox ID="TpoEmail" runat="server" Text="Sim" Width="50px"></asp:CheckBox>
            </div>
            <div class="col-33" style="text-align:right;font-weight:bold;">Cadastro de um ERRO:</div>
            <div class="col-66" style="text-align:left">
                <asp:CheckBox ID="TpoErro" runat="server" Text="Sim" Width="50px"></asp:CheckBox>
            </div>
            <div class="col-33" style="text-align:right;font-weight:bold;">Título do procedimento:</div>
            <div class="col-66" style="text-align:left">
                <asp:textbox id="txtTitulo" runat="server" cssclass="caixa_texto_menor" width="500px"
                    onkeyup="formataTituloArquivo(this,event)" maxlength="500"></asp:textbox>
            </div>
            <div class="col-33" style="text-align:right;font-weight:bold;">Termos de pesquisa:</div>
            <div class="col-66" style="text-align:left">
                <asp:textbox id="txtTermos" runat="server" cssclass="caixa_texto_menor" width="500px"
                    maxlength="500" Height="80px" TextMode="MultiLine"></asp:textbox>
            </div>
            <asp:textbox id="txtCodigo" runat="server" Visible="false"></asp:textbox>
            <asp:Label ID="lblCodProc" runat="server" Visible="false"></asp:Label>
            <div class="col-100" style="text-align:left;">
                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server" width="99%" height="800px" ></CKEditor:CKEditorControl>
            </div>
            <div class="col-100" style="text-align:center;">
                Arquivos:&nbsp;<asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server"></asp:FileUpload>
                &nbsp;<asp:button id="btnCarregar" runat="server" cssclass="botao" text="Carregar"
                                    causesvalidation="False" onclick="btnCarregar_Click" />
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
                        <asp:ButtonColumn Text="&lt;img src=&quot;../../../Includes/Icones/ico_Excluir.png&quot; border=&quot;O&quot; alt=&quot;Clique aqui para excluir&quot;&gt;"
							CommandName="excluir" HeaderText="" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="32px">
						</asp:ButtonColumn>
                        <asp:BoundColumn DataField="NOME" HeaderText="Nome"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
				</asp:DataGrid>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnGravar" runat="server" cssclass="botao" text="Gravar" 
                    onclick="btnGravar_Click" tooltip="Gravar" />
                <asp:button id="btnLimpar" runat="server" causesvalidation="False" cssclass="botao" 
                    onclick="btnLimpar_Click" text="Limpar" tooltip="Limpar" />
            </div>
        </div>
    </div>
</form>
</asp:Content>

