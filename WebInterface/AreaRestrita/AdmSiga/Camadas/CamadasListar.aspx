<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CamadasListar.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Camadas.CamadasListar" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <div class="row">
            <div class="col-50" style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/AdmSiga/MenuAdminCamadas.aspx" Modo="redirect" />
            </div>
            <div class="col-50" style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <h2 class="Titulo" style="text-align: center;">Camadas</h2>
            <div class="row">
                <div class="col-50" style="text-align: left;">
                    Clique para adicionar um novo registro:
                    <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Adicionar" Width="100px"
                        CausesValidation="False" OnClick="btnAdicionar_Click" AccessKey="L" ToolTip="Adicionar Registro (Alt + A)" />
                    <asp:TextBox ID="txtIDTema" runat="server" Visible="false"></asp:TextBox>
                    <asp:TextBox ID="txtIDTemaDescricao" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-50" style="text-align: right;">
                    Clique para navegar nos registros:
                    <asp:Button ID="btnNavegar" runat="server" CssClass="botao" Text="Navegar" Width="100px"
                        CausesValidation="False" OnClick="btnNavegar_Click" />
                    <asp:TextBox ID="txtIds" runat="server" Visible="false"></asp:TextBox>
                </div>
                <div class="col-100" style="display:flex; flex-direction: row; gap: 10px;">
                    <div>                        
                        <b>Situação:</b>
                        <asp:CheckBoxList ID="ddlSituacao" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" RepeatColumns="2">
                        </asp:CheckBoxList>                        
                    </div>
                    <br />
                    <div>
                        <b>Tema:</b><br />
                        <asp:DropDownList ID="ddlTema" runat="server" CssClass="ComboBox" DataTextField="DSC"
                            DataValueField="COD" Width="250px" >
                        </asp:DropDownList>
                    </div>   
                </div>                             
                <div class="col-100" style="display:flex; flex-direction: row; gap: 5px;">
                    <div>
                        <asp:Button ID="btnAplicarFiltro" runat="server" CssClass="botao" Text="Aplicar" Width="100px"
                        CausesValidation="False" OnClick="btnAplicarFiltro_Click"/>
                    </div>
                    <div>
                        <asp:Button ID="btnLimparFiltro" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                        CausesValidation="False" OnClick="btnLimparFiltro_Click"/>
                    </div>
                </div>
                <div class="col-100" style="text-align: right;" id="divGrid" runat="server">

                <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>
                                <!-- Editar -->
                                <th>Tema</th>
                                <th>Título</th>
                                <th>Situação</th>
                                <th>Última Observação</th>
                                <th>Data Última Observação</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td style="width: 16px;">
                                            <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("NOM_TEMA") %></td>
                                        <td><%# Eval("DSC_TITULO") %></td>
                                        <td><%# Eval("TPO_SITUACAO") %></td>
                                        <td><%# Eval("LST_OBS") %></td>
                                        <td><%# Eval("DTA_OBS") %></td>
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
        </div>
    </form>
</asp:Content>
