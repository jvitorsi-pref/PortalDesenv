<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="EntornoClassFiscal.aspx.cs" Inherits="WebInterface.AreaRestrita.Consultas.EntornoClassFiscal" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">

    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuConsultas.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <div class="row">
        <h2 Class="Titulo" style="text-align:center;"><br />Consulta unidades educação/saúde no entorno da Classificação Fiscal</h2>

        <div class="row">
            <div class="col-33" style="text-align:left;font-weight:bold;">Classificação Fiscal:</div>
            <div class="col-66" style="text-align:left;">
                <asp:TextBox ID="txtSetor" runat="server" Width="15px" MaxLength="2" cssclass="caixa_texto_menor" onkeyup="formataInteiro(this,event);"></asp:TextBox>
                &nbsp;.
                <asp:TextBox ID="txtQuadra" runat="server" Width="23px" MaxLength="3" cssclass="caixa_texto_menor" onkeyup="formataInteiro(this,event);"></asp:TextBox>
                &nbsp;.
                <asp:TextBox ID="txtLote" runat="server" Width="23px" MaxLength="3" cssclass="caixa_texto_menor" onkeyup="formataInteiro(this,event);"></asp:TextBox>
            </div>
            <div class="col-33" style="text-align:left;font-weight:bold;">Distância de Unidades da Educação (metros):</div>
            <div class="col-66" style="text-align:left;">
                <asp:TextBox ID="txtEducacao" runat="server" Width="71px" MaxLength="10" cssclass="caixa_texto_menor" onkeyup="formataInteiro(this,event);"></asp:TextBox>
            </div>
            <div class="col-33" style="text-align:left;font-weight:bold;">Distância de Unidades da Saúde (metros):</div>
            <div class="col-66" style="text-align:left;">
                <asp:TextBox ID="txtSaude" runat="server" Width="71px" MaxLength="10" cssclass="caixa_texto_menor" onkeyup="formataInteiro(this,event);"></asp:TextBox>
            </div>
        </div>
        <div class="row">
            <div class="col-100" style="text-align:center;">
                <asp:button id="btnPesquisar" runat="server" cssclass="botao" text="Pesquisar" Width="100px"
                causesvalidation="False" onclick="btnPesquisar_Click" />
                &nbsp;<asp:button id="btnLimpar" runat="server" cssclass="botao" text="Limpar" Width="100px"
                causesvalidation="False" onclick="btnLimpar_Click" />
            </div>
        </div>

        <div class="row" id="tabEducacao" runat="server">
            <div class="col-100">
                <%--Datatable iniciar--%>
                <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Distância</th>
                            <th>Nome</th>
                            <th>Logradouro</th>
                            <th>Bairro</th>
                            <th>Tipo</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados1" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("DISTANCIA") %></td>
                                    <td><%# Eval("NOME ESCOLA") %></td>
                                    <td><%# Eval("LOGRADOURO") %></td>
                                    <td><%# Eval("BAIRRO") %></td>
                                    <td><%# Eval("TIPO ESCOLA") %></td>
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

        <div class="row" id="tabSaude" runat="server">
            <div class="col-100">
				<%--Datatable iniciar--%>
                <table id="TabelaDados2" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao2.ClientID %>" data-hf-id="<%= hfIdRegistro2.ClientID %>" data-botao="<%= btnTabelaDados2.ClientID %>" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Distância</th>
                            <th>Nome</th>
                            <th>Logradouro</th>
                            <th>Bairro</th>
                            <th>Natureza</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptTabelaDados2" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("DISTANCIA") %></td>
                                    <td><%# Eval("NOME UNIDADE") %></td>
                                    <td><%# Eval("LOGRADOURO") %></td>
                                    <td><%# Eval("BAIRRO") %></td>
                                    <td><%# Eval("NATUREZA UNIDADE") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:HiddenField ID="hfAcao2" runat="server" />
                <asp:HiddenField ID="hfIdRegistro2" runat="server" />
                <asp:Button ID="btnTabelaDados2" runat="server" OnClick="btnTabelaDados2_Click" style="display:none;" />
				<%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>
            </div>
        </div>
        <br />
    </div>
</div>
</form>
</asp:Content>
