<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarVideoAulas.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.EAD.GerenciarVideoAulas" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>      
        .truncate-text {
            max-width: 540px; /* Defina o valor desejado */
            overflow: hidden;
            white-space: nowrap;
            text-overflow: ellipsis;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>
    </div>
    <div class="row">
        <div class="col-50" style="text-align: left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
	<div class="AreaNaveg">
        <div class="row">
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;"><br /><asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label></h2>
                <div class="row" id="divListar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3"
                                OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Equipamento (Alt + A)" />
                        </div>
                    <div class="col-100" style="text-align: right;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Editar -->
                                        <th class="no-sort coluna-icone"></th>
                                        <!-- Excluir -->
                                        <th>Nome</th>
                                        <th>Descrição</th>
                                        <th>Tipo</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                                <td>
                                                    <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" /></td>
                                                <td><%# Eval("DSC_NOM_VIDEO") %></td>
                                                <td class="truncate-text"><%# Eval("DSC_DESCRICAO") %></td>
                                                <td><%# Eval("IND_TIPO") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="hfAcao1" runat="server" />
                            <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                            <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
                        </div>
                </div>

                <div class="row" id="divEditar" runat="server" clientidmode="Static">
                        <asp:TextBox ID="txtID" runat="server" Class="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; font-weight: bold;display:flex;align-items:center;height:80px;">Nome da videoaula:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtNomeVideo" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="100" placeholder="Digite o Nome do Video" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align: left; font-weight: bold;display:flex;align-items:center;height:155px;">Descrição da videoaula:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDescricao" runat="server" Width="500px" Height="125px" style="max-height:167px" CssClass="caixa_texto_menor" TextMode="MultiLine" MaxLength="512" onkeyup="formataAspas(this,event)" placeholder="Digite a descrição da videoaula" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" onkeydown="return handleShiftEnter(event);"></asp:TextBox>
                    </div>

                    <div class="col-20" style="text-align:left;font-weight:bold;">Tipo:</div>
                    <div class="col-75" style="text-align:left;">
                        <asp:DropDownList ID="ddlIndTipo"  runat="server" cssclass="ComboBox" width="200px" TabIndex="3">
                                <asp:ListItem Value="">Selecione</asp:ListItem>
                                <asp:ListItem Value="QGIS">QGIS</asp:ListItem>
                                <asp:ListItem Value="PORTAL">PORTAL</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-20" style="text-align: left;font-weight: bold;padding-top: 30px;">Arquivo da videoaula:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:FileUpload ID="FileUploadVideo" CssClass="caixa_texto_menor" Width="395px" runat="server" TabIndex="4" BackColor="White"></asp:FileUpload>
                        &nbsp;<asp:Button ID="btnCarregar" runat="server" CssClass="botao" Text="Carregar" CausesValidation="False" TabIndex="5" OnClick="btnCarregar_Click" /><br />
                        <asp:Label ID="lblLinkArq" runat="server" style="font-weight:bold"></asp:Label>
                        <asp:HiddenField ID="hdnArquivo" runat="server" />
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Acao" Width="100px"
                            TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnAcao_Click" OnClientClick="mostrarLoading()"/>
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClientClick = "event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; "  />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>
