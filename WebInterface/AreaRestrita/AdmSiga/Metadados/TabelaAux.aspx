<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="TabelaAux.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.TabelaAux" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:botaovoltar id="BotaoVoltar" runat="server" modo="visibilidade" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:botaosair runat="server" id="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="row" style="text-align: center;">
                <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>

                <div class="col-100" id="divGerenciar" runat="server">

                    <div class="col-20" style="text-align: right; font-weight: bold; padding-top: 30px">Tabelas:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlTabelas" runat="server" CssClass="ComboBox"
                            Width="36%" AutoPostBack="True" OnSelectedIndexChanged="ddlTabelas_SelectedIndexChanged">
                            <asp:ListItem Value="-1" Selected="True">Selecione</asp:ListItem>
                            <asp:ListItem Value="0">Categorias Temáticas</asp:ListItem>
                            <asp:ListItem Value="1">Codificação Caracteres</asp:ListItem>
                            <asp:ListItem Value="2">Frequência Manutenção</asp:ListItem>
                            <asp:ListItem Value="3">Função Responsável</asp:ListItem>
                            <asp:ListItem Value="4">Idioma Metadado</asp:ListItem>
                            <asp:ListItem Value="5">Representação Espacial</asp:ListItem>
                            <asp:ListItem Value="9">Situação Metadado</asp:ListItem>
                            <asp:ListItem Value="6">Status Metadado</asp:ListItem>
                            <asp:ListItem Value="7">Tipo Data</asp:ListItem>
                            <asp:ListItem Value="8">Tipo Palavra Chave</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="row" id="divListar" runat="server">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                            onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3"
                            OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar Registro (Alt + A)" />
                    </div>
                    <%-- Datatable iniciar --%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <th class="no-sort coluna-icone"></th>
                                <th><asp:Label ID="lblCol1" runat="server"></asp:Label></th>
                                <th><asp:Label ID="lblCol2" runat="server"></asp:Label></th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td>
                                            <img src="../../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td>
                                           <img src="../../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("DSC_CAMPO") %></td>
                                        <td><%# Eval("DSC_SEGUNDO_CAMPO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                    <%-- Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final --%>
                </div>

                <div class="row" id="divEditar" runat="server">

                    <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top:30px;"><asp:Label ID="lblCampo" runat="server"></asp:Label></div>
                    <div class="col-80" style="text-align: left;">
                        <asp:TextBox ID="txtCampo" runat="server" CssClass="caixa_texto_restrita" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>

                    <div id="divSegundo" runat="server">
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;"><asp:Label ID="lblSegCampo" runat="server"></asp:Label></div>
                        <div class="col-80 " style="text-align: left;">
                            <asp:TextBox ID="txtSegCampo" runat="server" CssClass="caixa_texto_restrita" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Acao"
                            CausesValidation="False" OnClick="btnAcao_Click" />
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" CausesValidation="False" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                            CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                        if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                        else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; " />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>

                </div>
            </div>
        </div>
    </form>
</asp:Content>
