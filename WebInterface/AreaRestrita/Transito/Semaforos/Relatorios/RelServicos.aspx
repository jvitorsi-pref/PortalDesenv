<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelServicos.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelServicos" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        #TabelaDados1 tfoot .total-row {
            background-color: #f0f0f0; /* Equivalente a Gainsboro */
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager2" runat="server" EnablePageMethods="true"></asp:ScriptManager>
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
                <h2 class="Titulo" style="text-align: center;">RELATÓRIO DE SERVIÇOS POR DIA</h2>

                <div class="row" id="divPesquisar" runat="server" clientidmode="Static">
                    <div class="col-50" style="text-align: right; font-weight: bold;">
                        Período de:
                        <asp:TextBox ID="txtDataInicial" runat="server" Width="120px" CssClass="caixa_texto_menor" 
                        MaxLength="10" placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="1"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDataInicial" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>
                    <div class="col-50" style="text-align: left; font-weight: bold;">
                        Até:
                        <asp:TextBox ID="txtDataFinal" runat="server" Width="120px" CssClass="caixa_texto_menor" 
                        MaxLength="10" placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="2"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDataFinal" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                            TabIndex="4" onkeypress="javascript:return handleEnter(this, event);" AccessKey="P" 
                            CausesValidation="False" OnClientClick="mostrarLoading()" OnClick="btnPesquisar_Click" />
                    </div>
                </div>
                
                
                <div class="row" id="divVisualizar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right;">

                        <%--Datatable iniciar--%>
                        <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <asp:Literal ID="ltrCabecalho" runat="server"></asp:Literal>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados" runat="server" OnItemDataBound="rptTabelaDados_ItemDataBound">
                                <ItemTemplate>
                                    <tr>
                                        <asp:Repeater ID="rptCelulas" runat="server">
                                            <ItemTemplate>
                                                <td><%# Container.DataItem %></td>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                        <tfoot>
                            <tr class="total-row">
                                <asp:Literal ID="ltrRodape" runat="server"></asp:Literal>
                            </tr>
                        </tfoot>
                    </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

                    
                        <br />

                        <%--Datatable iniciar--%>
                            <table id="TabelaDados2" class="display DtaGrid DtaGridTable" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <th>Código do semáforo</th>
                                        <th>Código do logradouro 1</th>
                                        <th>Nome do logradouro 1</th>
                                        <th>Código do logradouro 2</th>
                                        <th>Nome do logradouro 2</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados2" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("ID_COD_SEMAFORO") %></td>
                                                <td><%# Eval("COD_LOGRAD1") %></td>
                                                <td><%# Eval("NOM_LOGRAD1") %></td>
                                                <td><%# Eval("COD_LOGRAD2") %></td>
                                                <td><%# Eval("NOM_LOGRAD2") %></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>



                    </div>
                </div>

                <div class="row" id="divBotoes" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                            CausesValidation="False" OnClick="btnLimpar_Click" />
                    </div>
                    <div class="col-100" style="text-align: center">
                        <asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                            OnClick="btnGerarPDF_Click" />
                    </div>
                </div>

            </div>
        </div>

        <script>
            function obterHTMLDivVisualizar() {
                var divContent = document.getElementById('divVisualizar').innerHTML;
                return divContent;
            }
        </script>

    </div>
</form>
</asp:Content>
