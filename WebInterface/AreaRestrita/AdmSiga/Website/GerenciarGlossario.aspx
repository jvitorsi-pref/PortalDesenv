<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarGlossario.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Website.GerenciarGlossario" %>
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
            <h2 Class="Titulo" style="text-align:center;"><br />Glossário</h2>
            <div class="col-100" style="text-align:right;">
            Clique para adicionar um novo registro: <asp:button id="btnAdicionar" runat="server" cssclass="botao" text="Adicionar" Width="100px"
            causesvalidation="False" onclick="btnAdicionar_Click" accesskey="L" tooltip="Adicionar Registro (Alt + A)" />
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
                            <th>Descrição</th>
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
                                    <td><%# Eval("DSC_DESCRICAO") %></td>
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
            <div class="col-25" style="text-align:left;font-weight:bold;">Palavra/Termo:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTitulo" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500"></asp:TextBox>
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Descrição:</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtDescricao" runat="server" Width="500px" MaxLength="1000"  
                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" 
                    placeholder="Breve descrição da palavra ou termo acima informado."></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Disponível no Portal:</div>
            <div class="col-75" style="text-align:left;">
                <asp:DropDownList ID="ddlDisponivel"  runat="server" cssclass="ComboBox" width="200px" AutoPostBack="True">
                    <asp:ListItem Value="">Selecione</asp:ListItem>
                    <asp:ListItem Value="SIM">SIM</asp:ListItem>
                    <asp:ListItem Value="NÃO">NÃO</asp:ListItem>
                </asp:DropDownList>
			</div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>
        </div>
    </div>
</form>
</asp:Content>
