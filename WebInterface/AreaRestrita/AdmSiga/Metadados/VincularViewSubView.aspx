<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="VincularViewSubView.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.Metadados.VincularViewSubView" %>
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
        <div class="row">
            <h2 Class="Titulo" style="text-align:center;"><br />Vincular View com SubView (sem metadados)</h2>
            <div class="col-100" id="divListar" runat="server">
                <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                    Clique para adicionar:
                <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Adicionar" Width="100px"
                    onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="3" 
                    OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                </div>
                <div class="col-25" style="text-align:right;font-weight:bold;">Nome da View:</div>
	            <div class="col-75" style="text-align:left;">
                    <asp:dropdownlist id="ddlViewListar" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlViewListar_SelectedIndexChanged">
                    </asp:dropdownlist>
	            </div>
                <div class="col-100">
				    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th> <!-- Editar -->
                                <th>Nome da SubView</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td><img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor:pointer;" /></td>
                                        <td><%# Eval("NOM_SUB_VIEW") %></td>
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
            <div class="col-100" id="divCadastrar" runat="server">
                <div class="col-100" style="text-align:center;" id="divCombo1" runat="server"><b>Nome da View:</b>&nbsp;
                    <asp:dropdownlist id="ddlView" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlView_SelectedIndexChanged">
                    </asp:dropdownlist>
	            </div>
                <div class="col-100" style="text-align:center;" id="divRelacional" runat="server">
                    <asp:DataGrid ID="gdvDadosRelacional" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
				        SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
				        BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" ItemStyle-HorizontalAlign="Left"
                        HeaderStyle-HorizontalAlign="Center">
				        <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood">
				        </SelectedItemStyle>
				        <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
				        <HeaderStyle CssClass="DataGridHeader">
				        </HeaderStyle>
				        <Columns>
					        <asp:BoundColumn DataField="ID" HeaderText="ID" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="NOM_SUB_VIEW" HeaderText="Nome da SubView" ItemStyle-Width="100%"></asp:BoundColumn>
                        </Columns>
				        <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
			        </asp:DataGrid>
                </div>
                <div class="col-100" style="text-align:center;" id="divCombo2" runat="server"><b>Nome da SubView</b>
                    <asp:dropdownlist id="ddlSubView" runat="server" cssclass="ComboBox" datatextfield="DSC"
                    datavaluefield="COD" width="300px" autopostback="True" OnSelectedIndexChanged="ddlSubView_SelectedIndexChanged">
                    </asp:dropdownlist>
	            </div>
                <div class="col-100" style="text-align:center;">
                    <asp:button id="btnIncluir" runat="server" cssclass="botao" text="Incluir"
                    causesvalidation="False" onclick="btnIncluir_Click" tooltip="Salvar" />

                    <asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar"
                    causesvalidation="False" onclick="btnLimpar_Click" tooltip="Limpar" />
                </div>
            </div>
        </div>
    </div>
</form>
</asp:Content>
