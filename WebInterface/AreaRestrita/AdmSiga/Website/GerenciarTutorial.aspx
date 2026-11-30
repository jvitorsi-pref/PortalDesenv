<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarTutorial.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Website.GerenciarTutorial" %>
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
        <div class="row" id="divListar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Tutoriais</h2>
            <div class="col-100" style="text-align:right;">
                <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                onkeypress="javascript:return handleEnter(this, event);" TabIndex="1" CausesValidation="False" 
                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
			</div>
            <div class="col-100" style="text-align:right;">
				<%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Editar -->
                            <th class="no-sort coluna-icone"></th> <!-- Excluir -->
                            <th class="no-sort coluna-icone">Publicado</th> <!-- Situação -->
                            <th>Título</th>
                            <th>Url</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server" OnItemDataBound="rptTabelaDados1_ItemDataBound">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                    <td><img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor:pointer;" /></td>
									<td style="text-align: center;">
										<asp:Image ID="imgStatus" runat="server" />
									</td>
                                    <td><%# Eval("DSC_TITULO") %></td>
                                    <td><%# Eval("DSC_URL") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao1" runat="server" />
                <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" style="display:none;" />
				<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
            </div>
        </div>

        <div class="row" id="divEditar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
            <div class="col-25" style="text-align:left;font-weight:bold;">Título:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTitulo" runat="server" Width="400px" CssClass="caixa_texto_menor"></asp:TextBox>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Disponível no Portal:</div>
            <div class="col-75" style="text-align:left;">
                <asp:DropDownList ID="ddlDisponivel"  runat="server" cssclass="ComboBox" width="200px" AutoPostBack="True">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="SIM">SIM</asp:ListItem>
                    <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                </asp:DropDownList>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Arquivo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" ToolTip="Arquivos .MP4" />
                <asp:Label ID="lblUrl" runat="server" CssClass="Texto14VerdeClaro"></asp:Label>
                <br /><br /><asp:Label ID="aCaminho" runat="server"></asp:Label>
			</div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>
        </div>
    </div>
</form>
</asp:Content>

