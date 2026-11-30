<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="GerenciarSemaforo.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.GerenciarSemaforo" %>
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
            <h2 Class="Titulo" style="text-align:center;"><br />Gerenciar Semafóro</h2>
            <div class="col-50" style="text-align:left;"><b>Número Cruzamento:</b>
                <asp:TextBox ID="txtCodigoSemaforo" runat="server" Width="300px" CssClass="caixa_texto_menor" 
                            placeholder="Código (somente números)" onkeyup="formataInteiro(this,event)"></asp:TextBox>
                <asp:button id="btnSelecionar" runat="server" causesvalidation="False" 
                            cssclass="botao" OnClick="btnSelecionar_Click" text="Selecionar" />
            </div>
            <div class="col-50" style="text-align:right;">
                <asp:button id="btnAdicionar" runat="server" cssclass="botao" text="Adicionar" Width="100px" causesvalidation="False" onclick="btnAdicionar_Click" tooltip="Adicionar" />
                <br /><br />
                <asp:button id="btnListar" runat="server" cssclass="botao" text="Listar" Width="100px" causesvalidation="False" onclick="btnListar_Click" tooltip="Listar" />
            </div>
        </div>

        <div class="row" id="divListar" runat="server">
            <br /><h2 Class="Titulo" id="TitListar" runat="server" style="text-align:center;"><br />Listar Semafóros</h2>
            <br /><br />

            <%--Datatable iniciar--%>
            <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                <thead>
                    <tr>
                        <th class="no-sort coluna-icone"></th>
                        <!-- Editar -->
                        <th>Código do Cruzamento</th>
                        <th>Nome</th>
                        <th>Logradouro 01</th>
                        <th>Nome Logradouro 01</th>
                        <th>Logradouro 02</th>
                        <th>Nome Logradouro 02</th>
                        <th>Controlador</th>
                        <th>Situação</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptTabelaDados1" runat="server">
                        <ItemTemplate>
                            <tr data-id='<%# Eval("ID") %>'>
                                <td style="width:16px;">
                                    <img src="../../../Includes/Icones/ico_Editar.png" class="action-icon" data-action="editar" title="Editar" style="cursor: pointer;" />

                                </td>
                                <td><%# Eval("COD_SEMAFORO") %></td>
                                <td><%# Eval("NOME") %></td>
                                <td><%# Eval("CODLOG1") %></td>
                                <td><%# Eval("NOM_LOG1") %></td>
                                <td><%# Eval("CODLOG2") %></td>
                                <td><%# Eval("NOM_LOG2") %></td>
                                <td><%# Eval("CONTROLADOR") %></td>
                                <td><%# Eval("IND_SITUACAO") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:HiddenField ID="hfAcao1" runat="server" />
            <asp:HiddenField ID="hfIdRegistro1" runat="server" />
            <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
            <%--Datatable Final - Não incluir nenhum componente entre Datatable iniciar e final--%>

            <asp:Label ID="lblGrid" runat="server" Visible="false"></asp:Label>

        </div>
        <div class="row" style="background-color:#f4f4f4;" id="divEditar" runat="server">
            <br /><h2 Class="Titulo" id="TitEditar" runat="server" style="text-align:center;">Incluir Semafóro</h2>
            <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>

                <!--<div class="col-16" style="text-align:left;font-weight:bold;">Tipo do local:</div>
	            <div class="col-83" style="text-align:left;">
                    <asp:dropdownlist id="ddlTipoLocal" runat="server" cssclass="ComboBox"
                        width="150px" autopostback="True" OnSelectedIndexChanged="ddlTipoLocal_SelectedIndexChanged">
                            <asp:ListItem Text="Selecione" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Cruzamento" Value="Cruzamento"></asp:ListItem>
                            <asp:ListItem Text="Via" Value="Via"></asp:ListItem>
                        </asp:dropdownlist>
                </div>-->

                <div class="col-16" style="text-align:left;font-weight:bold;" id="divLog1a" runat="server">Logradouro 1:</div>
	            <div class="col-83" style="text-align:left;" id="divLog1b" runat="server">
                    <asp:dropdownlist id="ddlLog1" runat="server" cssclass="ComboBox" datatextfield="NOME"
                    datavaluefield="CODIGO" width="300px" autopostback="True" OnSelectedIndexChanged="ddlLog1_SelectedIndexChanged">
                    </asp:dropdownlist>
	            </div>
        
                <div class="col-16" style="text-align:left;font-weight:bold;" id="divLog2a" runat="server">Logradouro 2:</div>
	            <div class="col-83" style="text-align:left;" id="divLog2b" runat="server">
                    <asp:dropdownlist id="ddlLog2" runat="server" cssclass="ComboBox" datatextfield="NOME" Enabled="false"
                    datavaluefield="CODIGO" width="300px" autopostback="True" OnSelectedIndexChanged="ddlLog2_SelectedIndexChanged">
                    </asp:dropdownlist>
	            </div>

                <!--<div class="col-16" style="text-align:left;font-weight:bold;" id="divNumLog1a" runat="server">Númeração:</div>
	            <div class="col-83" style="text-align:left;" id="divNumLog1b" runat="server">
                    <asp:TextBox ID="txtNumVia" runat="server" Width="30px" CssClass="caixa_texto_menor" onkeyup="formataInteiro(this,event)"
                                placeholder="Número da via"></asp:TextBox>
	            </div>-->
        
                <div class="row" id="divCampos" runat="server">
                    <div class="col-16" style="text-align:left;font-weight:bold;">Número Cruzamento:</div>
	                <div class="col-83" style="text-align:left;">
                        <asp:TextBox ID="txtNumSemaforo" runat="server" Width="300px" CssClass="caixa_texto_menor" 
                                    placeholder="Código (somente números)" onkeyup="formataInteiro(this,event)"></asp:TextBox>
	                </div>

                    <div class="col-16" style="text-align:left;font-weight:bold;">Nome:</div>
	                <div class="col-83" style="text-align:left;">
                        <asp:TextBox ID="txtNome" runat="server" Width="300px" CssClass="caixa_texto_menor" 
                                    placeholder="Nome descritivo do semafóro"></asp:TextBox>
	                </div>
        
                    <div class="col-16" style="text-align:left;font-weight:bold;">Complemento:</div>
	                <div class="col-83" style="text-align:left;">
                        <asp:TextBox ID="txtCompl" runat="server" Width="300px" CssClass="caixa_texto_menor" 
                                    placeholder="Complemento descritivo do semafóro"></asp:TextBox>
	                </div>

                    <div class="col-16" style="text-align:left;font-weight:bold;">Controlador:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:TextBox ID="txtControlador" runat="server" Width="150px" CssClass="caixa_texto_menor"></asp:TextBox>
	                </div>
            
                    <div class="col-16" style="text-align:left;font-weight:bold;">Tipo Controlador:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlTpoControlador" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>

                    <div class="col-16" style="text-align:left;font-weight:bold;">Situação:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlSituacao" runat="server" cssclass="ComboBox"
                        width="150px">
                            <asp:ListItem Text="Selecione" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Ativo" Value="Ativo"></asp:ListItem>
                            <asp:ListItem Text="Inativo" Value="Inativo"></asp:ListItem>
                        </asp:dropdownlist>
	                </div>

                    <div class="col-16" style="text-align:left;font-weight:bold;">Voltagem:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlVoltagem" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Amperagem:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:TextBox ID="txtAmperagem" runat="server" Width="150px" CssClass="caixa_texto_menor"></asp:TextBox>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Potência:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:TextBox ID="txtPotencia" runat="server" Width="150px" CssClass="caixa_texto_menor"></asp:TextBox>
	                </div>

<%--                    <div class="col-16" style="text-align:left;font-weight:bold;">Tipo de Lampâda:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlLampada" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>--%>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Foco Veicular:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:TextBox ID="txtFocoVeicular" runat="server" Width="150px" CssClass="caixa_texto_menor"></asp:TextBox>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Foco Pedestre:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:TextBox ID="txtFocoPedestre" runat="server" Width="150px" CssClass="caixa_texto_menor"></asp:TextBox>
	                </div>
        
                    <div class="col-16" style="text-align:left;font-weight:bold;">Rota:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlRota" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Rede:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlRede" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Sincronismo:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlSincronismo" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
        
                    <div class="col-16" style="text-align:left;font-weight:bold;">Programação:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlProgramacao" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Empresa Responsável:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlEmpresaResponsavel" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Controle Central:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlControleCentral" runat="server" cssclass="ComboBox"
                        width="150px">
                            <asp:ListItem Text="Selecione" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="SIM" Value="SIM"></asp:ListItem>
                            <asp:ListItem Text="NÃO" Value="NÃO"></asp:ListItem>
                        </asp:dropdownlist>
	                </div>
        
                    <div class="col-16" style="text-align:left;font-weight:bold;">Manutenção Semafóro:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlManutSemaforo" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Manutenção Controlador:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlManutControlador" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px">
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Programação Controlador:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlProgControlador" runat="server" cssclass="ComboBox" datatextfield="NOME"
                        datavaluefield="CODIGO" width="150px" >
                        </asp:dropdownlist>
	                </div>
                    <div class="col-16" style="text-align:left;font-weight:bold;">Semafóro Inteligente:</div>
	                <div class="col-16" style="text-align:left;">
                        <asp:dropdownlist id="ddlInteligente" runat="server" cssclass="ComboBox"
                        width="150px">
                            <asp:ListItem Text="Selecione" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="SIM" Value="S"></asp:ListItem>
                            <asp:ListItem Text="NÃO" Value="N"></asp:ListItem>
                        </asp:dropdownlist>
	                </div>

                    <div class="col-100" style="text-align:center;">
                        <asp:button id="btnAcao" runat="server" causesvalidation="False" 
                                cssclass="botao" OnClick="btnAcao_Click" text="Salvar" />
                    </div>
                </div>
            <br />
        </div>
    </div>
</form>
</asp:Content>