<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DadosBairros.aspx.cs" Inherits="WebInterface.AreaRestrita.PlanejUrbano.DicionarioRuas.DadosBairros" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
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
            <div class="col-100" style="text-align:center;">
                <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>

                <div class="row" id="divListar" runat="server">

                    <div class="col-100" style="text-align: right;">
						<%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                            <thead>
                                <tr>
                                    <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                    <th>Código do bairro</th>
                                    <th>Nome do bairro</th>
                                    <th>Loteamentos</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTabelaDados1" runat="server">
                                    <ItemTemplate>
                                        <tr data-id='<%# Eval("COD_BAIRRO") %>'>
                                            <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                            <td><%# Eval("COD_BAIRRO") %></td>
                                            <td><%# Eval("NOM_BAIRRO") %></td>
                                            <td><%# Eval("DSC_LOTEAMENTO") %></td>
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
                    <div class="col-25" style="text-align: left; font-weight: bold;">Código do Bairro:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtCodBairro" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" Enabled="false"></asp:TextBox>
                        <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                    </div>

                    <div>
                        <div class="col-25" style="text-align: left; font-weight: bold;">Nome do Bairro:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtNomBairro" runat="server" Width="500px" CssClass="caixa_texto_menor" MaxLength="500" Enabled="false"></asp:TextBox>
                        </div>
                    </div>

                    <div>
                        <div class="col-25" style="text-align: left; font-weight: bold;">História:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtHistoria" runat="server" Width="500px" MaxLength="4000"
                                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" onkeypress="javascript:return handleEnter(this, event);"
                                placeholder="Breve descrição da história do bairro."></asp:TextBox>
                        </div>
                    </div>

                    <div>
                        <div class="col-25" style="text-align: left; font-weight: bold;">Legislação:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtLegislacao" runat="server" Width="500px" MaxLength="4000"
                                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" onkeypress="javascript:return handleEnter(this, event);"
                                placeholder="Breve descrição da legislação do bairro."></asp:TextBox>
                        </div>
                    </div>

                    <div>
                        <div class="col-25" style="text-align: left; font-weight: bold;">Loteamentos:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtLoteamentos" runat="server" Width="500px" MaxLength="2000"
                                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" onkeypress="javascript:return handleEnter(this, event);"
                                placeholder="Breve descrição dos loteamentos que compõem o bairro."></asp:TextBox>
                        </div>
                    </div>

                    <div>
                        <div class="col-25" style="text-align: left; font-weight: bold;">Fonte:</div>
                        <div class="col-75" style="text-align: left;">
                            <asp:TextBox ID="txtFonte" runat="server" Width="500px" MaxLength="2000"
                                CssClass="caixa_texto_menor" Height="200px" TextMode="MultiLine" onkeypress="javascript:return handleEnter(this, event);"
                                placeholder="Breve descrição dos loteamentos que compõem o bairro."></asp:TextBox>
                        </div>

                        <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Acao" Style="margin-left: 10px; padding: 10px; height: auto; cursor: pointer;"
                                TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" OnClick="btnAcao_Click" />
                        </div>

                    </div>
                </div>
    
            </div>
        </div>
    </div>
</form>
</asp:Content>
