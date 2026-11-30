<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarNoticias.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Website.GerenciarNoticias" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../../../ckeditor/ckeditor.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="AreaNaveg">
        <div class="row" id="divListar" runat="server">
            <h2 Class="Titulo" style="text-align:center;">Notícias</h2>
            <div class="col-100" style="text-align:right;">
            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
            onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False" 
            OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
			</div>
            <div class="col-100" style="text-align:right;">

                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" 
                    data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Editar -->
                            <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                            <th>Título</th>
                            <th>Tema</th>
                            <th>Data da Notícia</th>
                            <th>Publicado</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" 
                                        data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                    <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" 
                                        data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
                                    <td><%# Eval("DSC_TITULO") %></td>
                                    <td><%# Eval("NOM_TEMA") %></td>
                                    <td><%# Eval("DTA_NOTICIAS", "{0:dd/MM/yyyy}") %></td>
                                    <td><%# Eval("IND_DESTAQUE") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
            </div>
        </div>

        <div class="row" style="background-color:#f4f4f4;" id="divEditar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
            <div class="col-25" style="text-align:left;font-weight:bold;">Título:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTitulo" runat="server" Width="400px" CssClass="caixa_texto_menor" MaxLength="1000"></asp:TextBox>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Tema:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlTema" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" AutoPostBack="True"></asp:dropdownlist>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Tags:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTags" runat="server" Width="400px" CssClass="caixa_texto_menor" 
                    MaxLength="1000" placeholder="Escreva palavras-chave separadas por 'ponto e virgula'."></asp:TextBox>

			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Disponível no Portal:</div>
            <div class="col-75" style="text-align:left;">
                <asp:DropDownList ID="ddlDisponivel"  runat="server" cssclass="ComboBox" width="120px" AutoPostBack="True">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="SIM">SIM</asp:ListItem>
                    <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                </asp:DropDownList>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Data da notícia:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtDataNoticia" runat="server" Width="100px" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txtDataNoticia" Format="dd/MM/yyyy"></cc1:CalendarExtender>
			</div>

            <div class="row" style="background-color:#f4f4f4;">
                <div class="col-25" style="text-align:left;font-weight:bold;">Imagem:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" />
                    &nbsp;<asp:Button ID="btnCarregar" runat="server" causesvalidation="False" 
                        cssclass="botao" OnClick="btnCarregar_Click" text="Carregar" />
                    <%-- NOVO CONTROLE PARA VISUALIZAÇÃO --%>
                    <div style="margin-top: 10px;">
                        <asp:Image ID="imgPreview" runat="server" Visible="false" 
                                   style="max-height: 150px; border: 1px solid #ccc; padding: 5px;" />
                    </div>
                    <asp:HiddenField ID="hfNomeArquivoImagem" runat="server" Value="" />
			    </div>
            </div>

            <div class="col-100" id="divDadosInclusao" runat="server">
                <div class="col-25" style="text-align:left;font-weight:bold;">Inclusão:</div>
                <div class="col-75" style="text-align:left;">
                    <asp:Label ID="lblUsrInclusao" runat="server" CssClass="label"></asp:Label>
                    <br />
                    <asp:Label ID="lblDtaInclusao" runat="server" CssClass="label"></asp:Label>
			    </div>
            </div>
            <div class="col-100" style="text-align:center;">
                <CKEditor:CKEditorControl ID="CKEditor1" BasePath="/ckeditor/" runat="server" Width="100%" Height="400px" >
                </CKEditor:CKEditorControl>
                <asp:Label ID="lblUrl" runat="server" Visible="false"></asp:Label>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>
        </div>
    </div>
</form>
</asp:Content>

