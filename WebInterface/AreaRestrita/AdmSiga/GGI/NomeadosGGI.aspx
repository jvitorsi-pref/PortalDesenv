<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="NomeadosGGI.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.GGI.NomeadosGGI" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
            <h2 Class="Titulo" style="text-align:center;">Nomeação do GGI</h2>
            <div class="col-100" style="text-align:right;">
                <asp:TextBox ID="txtID" runat="server" style="visibility:hidden"></asp:TextBox>
                <asp:TextBox ID="txtTipo" runat="server" style="visibility:hidden"></asp:TextBox>
                Clique para adicionar um novo registro: <asp:Button id="btnAdicionar" runat="server" cssclass="botao" text="Adicionar" Width="100px"
                causesvalidation="False" onclick="btnAdicionar_Click" />
			</div>
            <div class="col-100" style="text-align:right;">
			    <img src="../../../Includes/Icones/ico_Editar.png" style="border:none;font-size:10px;">&nbsp;Editar&nbsp;
			    <img src="../../../Includes/Icones/ico_Desativar.png" style="border:none;">&nbsp;Revogar&nbsp;
                <br />
                <asp:CheckBox ID="chkAtual" runat="server" Checked="true" Text="Marque para listar apenas nomeações ativas" 
                    OnCheckedChanged="chkAtual_CheckedChanged" AutoPostBack="true" />
                <br /><br />
				<%--Datatable iniciar--%>
                <table id="nomeacoes" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao.ClientID %>" data-hf-id="<%= hfIdRegistro.ClientID %>" data-botao="<%= btnCarregar.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th class="no-sort coluna-icone"></th> <!-- Editar -->
                            <th>Secretaria</th>
                            <th>Nomeado</th>
                            <th>Telefone</th>
                            <th>Tipo</th>
                            <th>Data Nomeação</th>
                            <th></th> <!-- Excluir -->
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptNomeacoes" runat="server">
                            <ItemTemplate>
                                <tr data-id='<%# Eval("ID") %>'>
                                    <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                    <td><%# Eval("NOM_SECRETARIA") %></td>
                                    <td><%# Eval("NOM_NOMEADO") %></td>
                                    <td><%# Eval("DSC_TELEFONE") %></td>
                                    <td><%# Eval("TPO_REPRESENTANTE") %></td>
                                    <td><%# Eval("DTA_NOMEACAO", "{0:dd/MM/yyyy}") %></td>
                                    <td><img id="imgRevogar" runat="server" src="../../../Includes/Icones/ico_Desativar.png" class="action-icon" data-action="revogar" title="Revogar" style="cursor:pointer;" /></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao" runat="server" />
                <asp:HiddenField ID="hfIdRegistro" runat="server" />
                <asp:Button ID="btnCarregar" runat="server" OnClick="btnCarregar_Click" style="display:none;" />
				<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
            </div>
        </div>
        <div class="row" id="divEditar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>

            <div class="col-25" style="text-align:left;font-weight:bold;">Secretaria:</div>
            <div class="col-75" style="text-align:left;">
                <asp:dropdownlist id="ddlSecretaria" runat="server" cssclass="ComboBox" datatextfield="DSC"
                datavaluefield="COD" width="400px" AutoPostBack="True"></asp:dropdownlist>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Nome do Secretario(a):</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNomSecretario" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Nome do Nomeado(a):</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtNomNomeado" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">E-mail do Nomeado(a):</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtEmailNomeado" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Telefone do Nomeado(a):</div>
            <div class="col-75" style="text-align:left;">
                <asp:TextBox ID="txtTelefone" runat="server" Width="500px" CssClass="caixa_texto_menor"></asp:TextBox>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Tipo de Representação:</div>
            <div class="col-75" style="text-align:left;">
                <asp:DropDownList ID="ddlTpoRepresentante"  runat="server" cssclass="ComboBox" 
                    width="200px" AutoPostBack="True">
                        <asp:ListItem Value="">Selecione</asp:ListItem>
                        <asp:ListItem Value="Titular">Titular</asp:ListItem>
                        <asp:ListItem Value="Suplente">Suplente</asp:ListItem>
                </asp:DropDownList>
			</div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Data de Nomeação:</div>
            <div class="col-75" style="text-align:left;font-weight:bold;">
                <asp:TextBox ID="txtDataNomeacao" runat="server" Width="110px" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txtDataNomeacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
            </div>
            <div class="col-25" style="text-align:left;font-weight:bold;">Data de Revogação:</div>
            <div class="col-75" style="text-align:left;font-weight:bold;">
                <asp:TextBox ID="txtDataRevogacao" runat="server" Width="110px" onkeyup="formataData(this,event)" MaxLength="10"
                    CssClass="caixa_texto_menor"></asp:TextBox>
                <cc1:CalendarExtender id="CalendarExtender2" runat="server" TargetControlID="txtDataRevogacao" Format="dd/MM/yyyy"></cc1:CalendarExtender>
            </div>
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnAcao" runat="server" cssclass="botao" text="Acao" Width="100px"
                causesvalidation="False" onclick="btnAcao_Click" />
            </div>

        </div>
    </div>

    <script type="text/javascript">
    var hfAcaoId = '<%= hfAcao.ClientID %>';
    var hfIdRegistroId = '<%= hfIdRegistro.ClientID %>';
    var btnAcaoId = '<%= btnCarregar.ClientID %>';
    </script>
</form>
</asp:Content>
