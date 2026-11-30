<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarTabelasAuxiliares.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.GerenciarTabelasAuxiliares" %>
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
        <div class="row" id="divGerenciar" runat="server">
            <h2 Class="Titulo" style="text-align:center;"><br />Gerenciar tabelas auxiliares</h2>
        
            <div class="col-16" style="text-align:right;font-weight:bold; padding-top:30px">Situação:</div>
            <div class="col-83" style="text-align:left;">
                <asp:DropDownList ID="ddlTabelas" runat="server" cssclass="ComboBox" 
                    width="250px" autopostback="True" OnSelectedIndexChanged="ddlTabelas_SelectedIndexChanged">
                    <asp:ListItem Value="-1" Selected="True">SELECIONE</asp:ListItem>
                    <asp:ListItem Value="1">Assunto</asp:ListItem>                  
                    <asp:ListItem Value="2">Condições do semafóro</asp:ListItem>
                    <asp:ListItem Value="21">Empresa responsável</asp:ListItem>
                    <asp:ListItem Value="19">Equipe</asp:ListItem>
                    <asp:ListItem Value="5">Equipe de execução</asp:ListItem>                  
                    <asp:ListItem Value="6">Funcionários</asp:ListItem>                  
                    <%--<asp:ListItem Value="7">Lâmpadas</asp:ListItem>--%>
                    <asp:ListItem Value="20">Programação</asp:ListItem>
                    <asp:ListItem Value="17">Rede</asp:ListItem>
                    <asp:ListItem Value="4">Relação entre logradouros</asp:ListItem>
                    <asp:ListItem Value="16">Rota</asp:ListItem>
                    <asp:ListItem Value="9">Serviço proveniente de</asp:ListItem>
                    <asp:ListItem Value="18">Sincronismo</asp:ListItem>
                    <asp:ListItem Value="13">Situação</asp:ListItem>
                    <asp:ListItem Value="3">Tipo de controlador</asp:ListItem>
                    <asp:ListItem Value="11">Tipo de documento</asp:ListItem>
                    <asp:ListItem Value="8">Tipo de sinalização</asp:ListItem>
                    <asp:ListItem Value="10">Tipo de solicitante</asp:ListItem>                  
                    <asp:ListItem Value="12">Voltagem</asp:ListItem>
                </asp:DropDownList>
                <br /><br />
            </div>

        </div>

        <div class="row" id="divListar" runat="server">
            <br /><h2 Class="Titulo" id="TitListar" runat="server" style="text-align:center;"><br />Listar tabelas auxiliares</h2>
            <asp:button id="btnAdicionar" runat="server" cssclass="botao" text="Novo Registro" Width="140px"
                causesvalidation="False" onclick="btnAdicionar_Click" tooltip="Adicionar Registro" />
            <br /><br />

            <%--Datatable iniciar--%>
            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                <thead>
                    <tr>
                        <th class="no-sort">Editar</th>
                        <th>Nome</th>
                        <th style="display:none;"></th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                        <ItemTemplate>
                            <tr data-id='<%# Eval("CODIGO") %>'>
                                <td>
                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" /></td>
                                <td><%# Eval("NOME") %></td>
                                <td style="display:none;"><%# Eval("CODIGO") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:HiddenField ID="hfAcao1" runat="server" />
            <asp:HiddenField ID="hfIdRegistro1" runat="server" />
            <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

            <br />
        </div>

        <div class="row" id="divEditar" runat="server">
            <br /><h2 Class="Titulo" id="TitEditar" runat="server" style="text-align:center;"></h2>
        
            <div class="col-16" style="text-align:right;font-weight:bold;">Nome:</div>
            <div class="col-83" style="text-align:left;">
                <asp:TextBox ID="txtNome" runat="server" Width="600px" CssClass="caixa_texto_menor" 
                            placeholder="Descrição"></asp:TextBox>
                <asp:button id="btnSalvar" runat="server" causesvalidation="False" 
                            cssclass="botao" OnClick="btnSalvar_Click" text="Salvar" />
                <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
            </div>
        </div>
    </div>
</form>
</asp:Content>
