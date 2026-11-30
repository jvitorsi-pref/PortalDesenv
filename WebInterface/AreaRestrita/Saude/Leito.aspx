<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Leito.aspx.cs" Inherits="WebInterface.AreaRestrita.Saude.Leito" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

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
                <div class="col-100" style="text-align: center;">
                        <asp:Label CssClass="Titulo" ID="lblTitulo" runat="server"></asp:Label>

                    <div class="row" id="divListar" runat="server">
                        <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                            <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Novo registro"
                                onkeypress="javascript:return handleEnter(this, event);" CausesValidation="False" TabIndex="1" OnClick="btnAdicionar_Click" AccessKey="A" ToolTip="Adicionar (Alt + A)" />
                        </div>

                        <div class="col-100" style="text-align: right;">
                            <%--Datatable iniciar--%>
                            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                                <thead>
                                    <tr>
                                        <!--Editar-->
                                        <th class="no-sort coluna-icone"></th>
                                        <!--Excluir-->
                                        <th class="no-sort coluna-icone"></th>
                                        <th>Nome do Equipamento</th>
                                        <th>Nº Total Interno</th>
                                        <th>Nº Total UTI</th>
                                        <th>Descrição UTI</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                                        <ItemTemplate>
                                            <tr data-id='<%# Eval("ID") %>'>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />
                                                </td>
                                                <td>
                                                    <img src="../../Includes/Icones/ico_Excluir.png" class="action-icon" data-action="excluir" title="Excluir" style="cursor: pointer;" />
                                                </td>
                                                <td><%# Eval("ID_EQUIPAMENTO") %></td>
                                                <td><%# Eval("NUM_TOT_LEITO_INTERN") %></td>
                                                <td><%# Eval("NUM_TOT_LEITO_UTI") %></td>
                                                <td><%# Eval("DSC_OBS_LEITO_UTI") %></td>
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

                    <div class="row" id="divEditar" runat="server" clientidmode="Static">

                            <asp:TextBox ID="txtID" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>
                            <asp:TextBox ID="txtTipo" runat="server" CssClass="DataGridOcultaID"></asp:TextBox>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Equipamento:</div>
                        <div class="col-80" style="text-align: left;">
                           <asp:DropDownList ID="ddlIDEquipamento" runat="server" CssClass="ComboBox" Width="80%"
                                DataTextField="DSC" DataValueField="COD" OnSelectedIndexChanged="ddlIDEquipamento_SelectedIndexChanged" TabIndex="1">
                            </asp:DropDownList>
                        </div> 

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Total Interno:</div>
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNumTotLeitoIntern" runat="server" Width="18%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Somente Nº" TabIndex="2" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div> 
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Total UTI:</div> 
                        <div class="col-80" style="text-align: left;">
                            <asp:TextBox ID="txtNumTotLeitoUTI" runat="server" Width="18%" CssClass="caixa_texto_restrita" MaxLength="254" placeholder="Somente Nº" TabIndex="3" onkeyup="formataInteiro(this,event)" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                        </div>
                   
                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Leito Uti:</div>
                        <div class="col-80" style="text-align: left;">
                           <asp:DropDownList ID="ddlObsLeito" runat="server" Width="36%" CssClass="ComboBox" TabIndex="4"  onkeypress="javascript:return handleEnter(this, event);">
                               <asp:ListItem Value="">Selecione</asp:ListItem>
                               <asp:ListItem Value="Internação">Internação</asp:ListItem>
                               <asp:ListItem Value="Unidade de Isolamento">Unidade de Isolamento</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-20" style="text-align: left; font-weight: bold; padding-top: 30px;">Descrição Equipamento:</div>
                                <div class="col-80" style="text-align: left;">
                            <asp:DropDownList ID="ddlEquipamentoDsc" runat="server" CssClass="ComboBox" width="36%"
                                DataTextField="DSC" DataValueField="COD" OnSelectedIndexChanged="ddlEquipamentoDsc_SelectedIndexChanged" TabIndex="6">
                            </asp:DropDownList> 
                            </div> 

                    
                         <div class="col-100" style="text-align: center;">
                            <asp:Button ID="btnAcao" runat="server" CssClass="botao" Text="Salvar" Width="100px"
                                onkeypress="javascript:return handleEnter(this, event);" AccessKey="M" CausesValidation="False" OnClick="btnAcao_Click" />             
                            <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClick="btnExcluir_Click" />
                            <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClientClick="event.preventDefault(); swalExclusao().then(function(result) { 
                            if (result.isConfirmed) { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Sim'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); }
                            else { document.getElementById('ContentPlaceHolder1_txtConfirmacao').value = 'Nao'; document.getElementById('ContentPlaceHolder1_btnExcluir').click(); } }); return false; mostrarLoading()"/>
                            <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                        </div>
                    </div>    
                    </div>
             </div>
        </div>
        </form>
</asp:Content>
