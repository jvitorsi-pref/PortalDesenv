<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelatorioEmeief.aspx.cs" Inherits="WebInterface.AreaRestrita.Educacao.Relatorios.RelatorioEmeief" %>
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

        <div class="row" style="background-color: #f4f4f4;">
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;">Relatório EMEIEF</h2>
                <br />
                <div class="row" id="divListar" runat="server" clientidmode="Static">
                    <div class="col-33" style="text-align:left">
                        <div id="divBairro" runat="server" clientidmode="Static">
                            <b>Bairro</b>
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox" DataTextField="DSC"
                                DataValueField="COD" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="ddlBairro_SelectedIndexChanged" TabIndex="1"/>
                        </div>
                    </div>
                    <div class="col-66" style="text-align:left">
                        <div id="divPalavra" runat="server" clientidmode="Static">
                            <b>Palavra Chave</b>
                                <asp:TextBox ID="txtPalavraChave" runat="server" CssClass="caixa_texto_menor"
                                    Width="200px" Height="48px" ClientIDMode="Static" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" OnClick="btnPesquisar_Click" Text="Pesquisar"  TabIndex="3"/>
                        </div>
                    </div>
                </div>

                <div class="row" id="divVisualizar" runat="server">
                    <div class="col-100" style="text-align: right;">
                        <asp:DataGrid ID="gdvGrid" runat="server" SelectedItemStyle-Font-Bold="true" AutoGenerateColumns="false"
                            SelectedItemStyle-BorderStyle="Solid" SelectedItemStyle-Font-Italic="true" CellPadding="4"
                            BorderWidth="1px" Width="100%" CssClass="tabelaFonteMenor" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left"
                            TabIndex="5" EnableViewState="true">
                            <PagerStyle HorizontalAlign="Right" CssClass="titulo_grid" Mode="NumericPages"></PagerStyle>
                            <SelectedItemStyle Font-Italic="True" Font-Bold="True" BorderStyle="Solid" BackColor="BurlyWood"></SelectedItemStyle>
                            <AlternatingItemStyle BackColor="#d4d4d4"></AlternatingItemStyle>
                            <HeaderStyle CssClass="DataGridHeader"></HeaderStyle>
                            <Columns>
                                <asp:BoundColumn DataField="ID" HeaderText="ID" ItemStyle-CssClass="DataGridOcultaID" HeaderStyle-CssClass="DataGridOcultaID"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NOM_EDUCACAO" HeaderText="Nome do Equipamento"></asp:BoundColumn>
                                <asp:BoundColumn DataField="HORA_FUNCIONAM" HeaderText="Funcionamento" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NUM_PRE_CAPACID_TOTAL" HeaderText="Capacidade Total - Pré" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NUM_PRE_VAGAS_DISP" HeaderText="Vagas Disponíveis - Pré" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NUM_FUND_1A5_CAPAC_TOTAL" HeaderText="Capacidade Total - Fund. I" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NUM_FUND_1A5_VAGAS_DISP" HeaderText="Vgas Disponívbeis - Fund. I" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NOM_BAIRRO" HeaderText="Nome Bairro" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NOM_LOGRADOURO" HeaderText="Nome do Logradouro" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna"></asp:BoundColumn>
                                <asp:BoundColumn DataField="NUM_LOGRADOURO" HeaderText="Número do Logradouro" ItemStyle-CssClass="DataGridOcultaColuna" HeaderStyle-CssClass="DataGridOcultaColuna" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
                            </Columns>
                        </asp:DataGrid>
                        <br />
                        <asp:Label ID="lblTotal" runat="server" Font-Bold="true"></asp:Label>
                        <asp:TextBox ID="txtPaginacao" runat="server" Visible="false"></asp:TextBox>
                    </div>
                </div>
                <div class="col-100" runat="server" id="divBotoes">
                    <asp:Panel ID="panelButtons" runat="server" Style="text-align: center;">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/Includes/filetype-ico/csv-icon-72x72.png"
                            OnClick="btnExcel_Click" ToolTip="CSV" />
                        <asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                            OnClick="btnGerarPDF_Click" />
                    </asp:Panel>
                </div>
            </div>
        </div>

        <script>
            function focusOnEnter(event, targetId) {
                if (event.key === "Enter") {
                    event.preventDefault(); // Impede o envio padrão do formulário
                    document.getElementById(targetId).focus(); // Foca no botão de pesquisa
                }
            }
        </script>
    </form>
</asp:Content>
