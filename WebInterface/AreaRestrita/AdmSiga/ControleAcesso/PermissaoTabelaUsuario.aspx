<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="PermissaoTabelaUsuario.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.ControleAcesso.PermissaoTabelaUsuario" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>

        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuControleAcesso.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>
        <div class="AreaNaveg">

            <div class="col-100">
                <div style="text-align: center;">
                    <br />
                    <p class="Titulo">
                        Permissão de 'SELECT' de Tabela/VIEW para Usuário
                    <p>
                </div>

                <div class="col-100" style="padding: 0;">
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Usuário:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="ComboBox" DataTextField="NOM_USUARIO" DataValueField="COD" Width="36%" AutoPostBack="true" OnSelectedIndexChanged="ddlUsuario_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>

                <div class="col-100" style="text-align: center; font-weight: bold; padding:0;">
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" OnClick="btnAdicionar_Click" Text="Adicionar Permissões" Visible="false" OnClientClick="mostrarLoading();" />
                    <asp:Button ID="btnListar" runat="server" CssClass="botao" OnClick="btnListar_Click" Text="Listar Permissões" Visible="false" OnClientClick="mostrarLoading();" />
                </div>

                <div id="divTabelasUsuario" runat="server" visible="false">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable no-buttons" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Excluir -->
                                <th>Nome da tabela/VIEW</th>
                                <th>Permissões</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("TABLE_NAME") %>'>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("TABLE_NAME") %></td>
                                        <td><%# Eval("PRIVILEGIOS") %></td>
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

                <div id="divTipo" runat="server" visible="false">
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tipo:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:RadioButtonList ID="rblTipo" runat="server" Width="36%" rows="2" CssClass="ComboBox" SelectionMode="Single" OnSelectedIndexChanged="rblTipo_SelectedIndexChanged" AutoPostBack="true" RepeatDirection="Horizontal">
                            <asp:ListItem Value="Tabela">Tabela</asp:ListItem>
                            <asp:ListItem Value="View">View</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>

                <div id="divChkPermissao" runat="server" visible="false">
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Permissão:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:CheckBoxList ID="chkTipoPermissao" runat="server" Enabled="false" CssClass="ComboBox" RepeatColumns="4" Width="36%">
                            <asp:ListItem Value="SELECT" Selected="True">Select</asp:ListItem>
                            <asp:ListItem Value="INSERT">Insert</asp:ListItem>
                            <asp:ListItem Value="UPDATE">Update</asp:ListItem>
                            <asp:ListItem Value="DELETE">Delete</asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                </div>

                <div id="divTabela" runat="server" visible="false">
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Tabela:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlTabelas" runat="server" CssClass="ComboBox" DataTextField="TABLE_NAME" DataValueField="TABLE_NAME" Width="36%"
                            OnSelectedIndexChanged="TabelasOuViews_SelectedIndexChanged" AutoPostBack="true" onChange="mostrarLoading();">
                        </asp:DropDownList>
                    </div>
                </div>

                <div id="divView" runat="server" visible="false">
                    <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">View:</div>
                    <div class="col-80" style="text-align: left;">
                        <asp:DropDownList ID="ddlViews" runat="server" CssClass="ComboBox" DataTextField="NOM" DataValueField="COD" Width="36%"
                            OnSelectedIndexChanged="TabelasOuViews_SelectedIndexChanged" AutoPostBack="true" onChange="mostrarLoading();">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-100" style="text-align: center; font-weight: bold; padding:0;">
                    <asp:Button ID="btnLiberPermissao" runat="server" CssClass="botao" OnClick="btnLiberPermissao_Click" Text="Liberar" Visible="false" OnClientClick="mostrarLoading();" />
                    <asp:Button ID="btnLimpar" runat="server" CssClass="botao" OnClick="btnLimpar_Click" Text="Cancelar" Visible="false" OnClientClick="mostrarLoading();" />
                </div>
            </div>

            <asp:HiddenField ID="hdnTipoOperacao" runat="server" />
            <asp:HiddenField ID="hdnTpo" runat="server" />

        </div>
    </form>
</asp:Content>
