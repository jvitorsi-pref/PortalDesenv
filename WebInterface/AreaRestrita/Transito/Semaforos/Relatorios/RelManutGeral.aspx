<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelManutGeral.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelManutGeral" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                <h2 class="Titulo" style="text-align: center;">RELATÓRIO DE TIPO DE MANUTENÇÃO DOS SEMAFÓROS</h2>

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
                            TabIndex="3" onkeypress="javascript:return handleEnter(this, event);" AccessKey="P" 
                            OnClientClick="mostrarLoading()" CausesValidation="False" OnClick="btnPesquisar_Click" />
                    </div>
                </div>
                <div class="row" id="divVisualizar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px; font-weight: bold; color: darkgreen">
                        Total de Registros encontrados neste período:
                        <asp:Label ID="lblTotal" runat="server"></asp:Label>
                    </div>

                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" style="width: 100%;">
                        <thead>
                            <tr>
                                <th>Tipo Manutenção</th>
                                <th>Cruzamento</th>
                                <th>Nome Lograd1</th>
                                <th>Nome Lograd2</th>
                                <th>Data Inicial</th>
                                <th>Hora Inicial</th>
                                <th>Data Final</th>
                                <th>Hora Final</th>
                                <th>Equipe</th>
                                <th>Condição Semaforo</th>
                                <th>Tipo Serviço</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("MANUTENCAO") %></td>
                                        <td><%# Eval("SEQ_CRUZAMENTO") %></td>
                                        <td><%# Eval("NOM_LOGRAD1") %></td>
                                        <td><%# Eval("NOM_LOGRAD2") %></td>
                                        <td><%# Eval("DATA_CADASTRO") %></td>
                                        <td><%# Eval("HRA_CADASTRO") %></td>
                                        <td><%# Eval("DATA_CADASTROFINAL") %></td>
                                        <td><%# Eval("HRA_CADASTROFINAL") %></td>
                                        <td><%# Eval("COD_EQUIPE") %></td>
                                        <td><%# Eval("CONDICAO_SEMAFORO") %></td>
                                        <td><%# Eval("SERV_SERVICO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>



                </div>
                <div class="row" id="divBotoes" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                            CausesValidation="False" OnClick="btnLimpar_Click" />
                    </div>
                    <div class="col-100" style="text-align: center">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/Includes/filetype-ico/csv-icon-72x72.png"
                            OnClick="btnExcel_Click" ToolTip="CSV" />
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
