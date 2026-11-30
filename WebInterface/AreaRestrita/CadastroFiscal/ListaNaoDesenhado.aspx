<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ListaNaoDesenhado.aspx.cs" Inherits="WebInterface.AreaRestrita.CadastroFiscal.ListaNaoDesenhado" %>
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
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
        <div class="row">
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;">LISTAR CLASSIFICAÇÕES FISCAIS NÃO DESENHADAS</h2>
                <br /><br />
				<%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="hfAcao1" data-hf-id="hfIdRegistro1" data-botao="btnTabelaDados1" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Data de Cadastro</th>
                            <th>Setor</th>
                            <th>Quadra</th>
                            <th>Lote</th>
                            <th>Origem Lote</th>
                            <th>Classificação Fiscal Origem</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("DATA_CADASTRO", "{0:dd/MM/yyyy}") %></td>
                                    <td><%# Eval("COD_SETOR") %></td>
                                    <td><%# Eval("COD_QUADRA") %></td>
                                    <td><%# Eval("COD_LOTE") %></td>
                                    <td><%# Eval("ORIGEM_LOTE") %></td>
                                    <td><%# Eval("CLASS_FISCAL_ORIGEM") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
        <div class="row" style="text-align: right;">
            <asp:ImageButton ID="btnDownload" runat="server"
                ImageUrl="~/Includes/filetype-ico/csv-icon-64x64.png" Width="55px"
                OnClick="btnDownload_Click" />
            <asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-64x64.png"
                Width="55px" OnClick="btnGerarPDF_Click" />
        </div>
    </div>
</form>
</asp:Content>

