<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="ManutencaoSemaforo.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.ManutencaoSemaforo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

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
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;"><asp:Label CssClass="Titulo" ID="txtTitulo" runat="server"></asp:Label></h2>
                <asp:TextBox ID="txtTipo" runat="server" Visible="false"></asp:TextBox>
                <div class="row" id="divPesquisar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px;">
                        <asp:Button ID="btnAdicionar" runat="server" CssClass="botao" Text="Cadastrar" Width="100px"
                                    TabIndex="1" onkeypress="javascript:return handleEnter(this, event);" AccessKey="A" CausesValidation="False" 
                                    OnClick="btnAdicionar_Click" ToolTip="Clique para cadastrar uma nova manutenção"/>
                    </div>
                    <div class="col-25" style="text-align: right; font-weight: bold; padding-top:30px">Número do Cadastro de Manutenção:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtCadNumManut" runat="server" Width="500px"  CssClass="caixa_texto_menor" 
                            MaxLength="500" placeholder="Digite o Número do Cadastro de Manutenção (Somente números)" onkeyup="formataInteiro(this,event)" 
                            TabIndex="2" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    <div class="col-25" style="text-align: right; font-weight: bold; padding-top:30px">Número do Cadastro do Cruzamento:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtCadNumCruza" runat="server" Width="500px"  CssClass="caixa_texto_menor" 
                            MaxLength="500" placeholder="Digite o Número do Cadastro do Cruzamento (Somente números)" onkeyup="formataInteiro(this,event)" 
                            TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                    </div>
                    <div class="col-25" style="text-align: right; font-weight: bold; padding-top:20px">Data da Manutenção:</div>
                    <div class="col-75" style="text-align: left;">
                        <asp:TextBox ID="txtDataManut" runat="server" Width="150px" CssClass="caixa_texto_menor" MaxLength="10" placeholder="DD/MM/AAAA" TabIndex="4" onkeyup="formataData(this,event);"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDataManut" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                    </div>
                    <div class="col-50" style="text-align: right; padding-right: 7.5px;">
                        
                        <asp:Button ID="btnLimparPesquisa" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                                TabIndex="5" onkeypress="javascript:return handleEnter(this, event);" AccessKey="L" CausesValidation="False" 
                            OnClick="btnLimparPesquisa_Click" />
                    </div>
                    <div class="col-50" style="text-align: left; padding-left: 7.5px;">
                            <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                                TabIndex="6" onkeypress="javascript:return handleEnter(this, event);" AccessKey="P" CausesValidation="False" 
                                OnClick="btnPesquisar_Click" />
                    </div>
                </div>

                <div class="row" id="divSelecionar" runat="server" clientidmode="Static">
                    <%--Datatable iniciar--%>
                    <table id="TabelaDados1" class="display DtaGrid DtaGridTable" data-hf-acao="<%= hfAcao1.ClientID %>" data-hf-id="<%= hfIdRegistro1.ClientID %>" data-botao="<%= btnTabelaDados1.ClientID %>" style="width: 100%;">
                        <thead>
                            <tr>
                                <th class="no-sort coluna-icone"></th>  <!-- Listar -->
                                <th>Código</th>
                                <th>Nome Log 1</th>
                                <th>Nome Log 2</th>
                                <th>Data</th>
                                <th>Equipe</th>
                                <th>Condição</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTabelaDados1" runat="server">
                                <ItemTemplate>
                                    <tr data-id='<%# Eval("ID") %>'>
                                        <td>
                                            <img src="../../../Includes/Icones/ico_Listar.png" class="action-icon" data-action="ver" title="Ver" style="cursor: pointer;" />
                                        </td>
                                        <td><%# Eval("ID_COD_SEMAFORO") %></td>
                                        <td><%# Eval("LOGRADOURO1") %></td>
                                        <td><%# Eval("LOGRADOURO2") %></td>
                                        <td><%# Eval("DTA_INICIAL", "{0:dd/MM/yyyy}") %></td>
                                        <td><%# Eval("COD_EQUIPE") %></td>
                                        <td><%# Eval("DSC_COND_SEMAFORO") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:HiddenField ID="hfAcao1" runat="server" />
                    <asp:HiddenField ID="hfIdRegistro1" runat="server" />
                    <asp:Button ID="btnTabelaDados1" runat="server" OnClick="btnTabelaDados1_Click" Style="display: none;" />
                </div>

                <div class="row" id="divVisualizar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px; font-weight: bold; color: darkgreen">
                        Cadastro de Manutenção Nº&nbsp;
                        <asp:TextBox ID="lblNumCadManut" runat="server" CssClass="caixa_texto_menor" Width="100px"></asp:TextBox>
                    </div>
                
                    <div class="col-25" style="text-align:left; font-weight:bold;">Cruzamento:</div>
                    <div class="col-75" style="text-align:left;">
                        <asp:DropDownList ID="ddlCruzamentos" runat="server" CssClass="ComboBox" DataTextField="DESCRICAO"
                                DataValueField="CODIGO" Width="420px" AutoPostBack="false" TabIndex="8"  >
                        </asp:DropDownList>
                    </div>
                
                    <div class="col-25" style="text-align:left; font-weight: bold;">Data e Hora Inicial:</div>
                    <div class="col-25" style="text-align:left;">
                        <asp:TextBox ID="txtDataInicial" runat="server" Width="120px" CssClass="caixa_texto_menor" 
                            MaxLength="10" placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="9"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDataInicial" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        <asp:TextBox ID="txtHoraInicial" runat="server" Width="80px" CssClass="caixa_texto_menor" 
                            MaxLength="5" placeholder="HH:MM" onkeyup="formataHora(this,event)" TabIndex="10"></asp:TextBox>
                    </div>
                    <div class="col-25" style="text-align:left; font-weight: bold;">Data e Hora Final:</div>
                    <div class="col-25" style="text-align:left;">
                        <asp:TextBox ID="txtDataFinal" runat="server" Width="120px" CssClass="caixa_texto_menor" MaxLength="10" 
                            placeholder="DD/MM/AAAA" onkeyup="formataData(this,event)" TabIndex="11"></asp:TextBox>
                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtDataFinal" Format="dd/MM/yyyy"></cc1:CalendarExtender>
                        <asp:TextBox ID="txtHoraFinal" runat="server" Width="80px" CssClass="caixa_texto_menor" MaxLength="5" 
                            placeholder="HH:MM" onkeyup="formataHora(this,event)" TabIndex="12"></asp:TextBox>
                    </div>

                    <div class="col-25" style="text-align:left; font-weight: bold;">Equipe:</div>
                    <div class="col-25" style="text-align:left;">
                        <asp:dropdownlist id="ddlEquipe" runat="server" CssClass="ComboBox" datatextfield="NOME"
                            AutoPostBack="True" datavaluefield="CODIGO" width="150px" TabIndex="13" >
                        </asp:dropdownlist>
                    </div>
                    <div class="col-25" style="text-align:left; font-weight: bold;">Condições do Semáforo:</div>
                    <div class="col-25" style="text-align:left;">
                        <asp:dropdownlist id="ddlCONDICAO_SEMAFORO" runat="server" CssClass="ComboBox" datatextfield="NOME"
                            AutoPostBack="True" datavaluefield="CODIGO"  width="150px" TabIndex="14">
                        </asp:dropdownlist>
                    </div>

                    <div class="col-25" style="text-align:left; font-weight:bold;">Serviço:</div>
                    <div class="col-75" style="text-align:left;">
                        <asp:dropdownlist id="ddlServico" runat="server" CssClass="ComboBox" datatextfield="CODIGO"
                            AutoPostBack="True" datavaluefield="CODIGO"  width="420px" TabIndex="15" >
                        </asp:dropdownlist>
                    </div>

                    <div class="col-50" style="padding: 0">
                        <div class="row">
                            <div class="col-100">
                                <h4 class="SubSubtitulo" style="text-align: center;">Serviços</h4>
                                <div class="col-50" style="padding: 0">
                                    <div class="DivAjuste">Ligação de Semáforo Novo:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLigacSemafNovo" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                    </div>
                                    <div class="DivAjuste">Reparo Braço Projetado:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepBraco" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                    </div>
                                    <div class="DivAjuste">Reparo Caixa de Passagem:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepCaixaPass" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                    </div>
                                    <div class="DivAjuste">Reparo Coluna 101mm:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepColuna101" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                    </div>
                                    <div class="DivAjuste">Reparo Coluna 114mm:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepColuna114" runat="server" Width="75px"
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Reparo Grupo Focal Projetado:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepFocProj" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                    </div>
                                </div>
                                <div class="col-50" style="padding: 0">
                                    <div class="DivAjuste">Reparo Grupo Focal Repetidor:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepFocRepet" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Reparo Grupo Focal Pedestre:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepFocPed" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Reprogramação:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepRepro" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Reparo Controlador:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepCont" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Reset:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepReset" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                    <div class="DivAjuste">Sincronismo - ajuste:
                                        <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRepSinc" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-50">
                                <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca de Cabos</h4>
                                <div class="DivAjuste">2x1,0mm:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTroca2x1mm" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">4x1,5mm:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTroca4x15mm" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">2x2,5mm:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTroca2x25mm" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">2x4,0mm:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTroca2x4mm" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">Flat:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTrocaFlat" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">Reparo Fiação:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTrocaRepFio" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                            <div class="col-50">
                                <h4 class="SubSubtitulo" style="text-align: center;">Troca Módulos/Placas</h4>
                                <div class="DivAjuste">MFT:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMFT" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">MPT:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMPT" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">MCXFT:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMCXFT" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">MCX:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMCX" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">MCP:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMCP" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">GPS:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGPS" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">MCP3NT:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtMCP3NT" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-50">
                                <h4 class="Subtitulo" style="color: #045127; text-align: center; margin-left:0;">Troca Grupo Focal Completo</h4>
                                <div class="DivAjuste">Projetado:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFocoProj" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">Repetidor:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFocoRepet" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">Pedestre:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFocoPed" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                            <div class="col-50">
                                <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca Controladores</h4>
                                <div class="DivAjuste">FLEX III - 4 Fases:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFlex4" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">FLEX III - 8 Fases:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFlex8" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">FLEX III - 12 Fases:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFlex12" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-25">
                        <div class="row">
                            <div class="col-100">
                                <h4 class="Subtitulo" style="color: #045127; text-align: center; margin-left: 0">Troca de Materiais Diversos</h4>
                                <div class="col-100">
                                    <div class="row">
                                        <div class="DivAjuste">Abraçadeira:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtAbracadeira" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Anteparo:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtAnteparo" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Botoeiras:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtBotoeiras" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>
                                        <div class="DivAjuste">Braço Projetado:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtBracoProjetado" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Braquetes:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtBraquetes" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>
                                        <div class="DivAjuste">Caixa de Passagem:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtCaixaPassagem" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Cobre Foco Veicular:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtCobreFocoVeicular" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Cobre Foco Pedestre:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtCobreFocoPedestre" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>
                                        <div class="DivAjuste">Coluna 101mm:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtColuna101" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Coluna 114mm:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtColuna114" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Dutos 100mm:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtDutos100" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Fuzível:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtFuzivel" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>
                                        <%--<div class="DivAjuste">Receptáculo:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtReceptaculo" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>--%>
                                        <%--<div class="DivAjuste">Rele:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRele" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>--%>
                                        <div class="DivAjuste">Roldana:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtRoldana" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Suporte 101mm:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtSuporte101" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Suporte 114mm:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtSuporte114" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>
                                        <div class="DivAjuste">Suporte Basculante:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtSuporteBasculante" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                        </div>
                                        <%--<div class="DivAjuste">Triac:
                                            <asp:TextBox CssClass="caixa_texto_baixa" ID="txtTriac" runat="server" Width="75px" 
                                                    onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                        </div>--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    
                    <div class="col-25">
                        <div class="row">
                            <div class="col-100">
                                <h4 class="SubSubtitulo" style="text-align: center;">Troca Iluminação</h4>
                                <%--<div class="DivAjuste">100W/127V:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txt100W127V" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">60W/127V:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txt60W127V" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">100W/220V:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txt100W220V" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">60W/220V:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txt60W220V" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">50W/12V:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txt50W12V" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>--%>
                                <div class="DivAjuste">LED VEIC VM:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLedVM" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">LED VEIC AM:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLedAM" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">LED VEIC VD:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtLedVD" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">PED PED VM:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtPedVM" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);" />
                                </div>
                                <div class="DivAjuste">PED PED VD:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtPedVD" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100">
                                <h4 class="SubSubtitulo" style="text-align: center;">Uso de Gerador</h4>
                                <div class="DivAjuste">Gerador 01:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador01" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 02:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador02" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 03:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador03" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 04:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador04" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 05:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador05" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 06:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador06" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 07:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador07" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 08:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador08" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                                <div class="DivAjuste">Gerador 09:
                                    <asp:TextBox CssClass="caixa_texto_baixa" ID="txtGerador09" runat="server" Width="75px" 
                                            onkeyup="formataDouble(this,event)" MaxLength="6" onkeypress="javascript:return handleEnter(this, event);"/>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-100">
                            <h4 class="SubSubtitulo" style="text-align: center;">Observações</h4>
                            <asp:TextBox ID="txtOBSERVACAO" runat="server" Width="100%" MaxLength="500"  
                            CssClass="caixa_texto_menor" Height="275px" TextMode="MultiLine" 
                                placeholder="Descreva as observações necessárias." ></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row" id="divBotoes" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnGravar" runat="server" CssClass="botao" Text="Gravar" Width="100px"
                            CausesValidation="False" OnClick="btnGravar_Click" onkeypress="javascript:return handleEnter(this, event);" />
                        <asp:Button ID="btnExcluir" runat="server" CssClass="DataGridOcultaID" Width="100px"
                            CausesValidation="False" OnClick="btnExcluir_Click" onkeypress="javascript:return handleEnter(this, event);" />
                        <asp:Button ID="btnConfirmar" runat="server" CssClass="botao" Text="Excluir" Width="100px"
                                CausesValidation="False" OnClientClick="return ConfirmacaoExcluir();" />
                        <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                            CausesValidation="False" OnClick="btnLimpar_Click" onkeypress="javascript:return handleEnter(this, event);" />
                        <asp:HiddenField ID="txtConfirmacao" runat="server"></asp:HiddenField>
                    </div>
                </div>
            </div>
        </div>

    <script>
        function obterHTMLDivVisualizar() {
            var divContent = document.getElementById('divVisualizar').innerHTML;
            return divContent;
        }

         function ConfirmacaoExcluir() {
                const TxtConfirmacao = document.getElementById("<%= txtConfirmacao.ClientID %>");
                const botao = document.getElementById('<%= btnExcluir.ClientID %>');
                if (TxtConfirmacao) {
                    Swal.fire({
                        title: 'Tem Certeza?',
                        text: 'Após clicar em Excluir, não será possível recuperar os dados.',
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonColor: '#3085d6',
                        cancelButtonColor: '#d33',
                        confirmButtonText: 'Sim, deletar!',
                        cancelButtonText: 'Cancelar'
                    }).then((result) => {
                        if (result.isConfirmed) {
                            TxtConfirmacao.value = "Sim";
                            __doPostBack('btnConfirmar', ''); // Substitua 'btnExcluir' pelo ID do botão ASP.NET
                            botao.click();
                        } else if (result.dismiss) {
                            TxtConfirmacao.value = "Nao";
                            __doPostBack('btnConfirmar', ''); // Substitua 'btnExcluir' pelo ID do botão ASP.NET
                            botao.click();
                        }
                    });
                } else {
                    alert("Elemento não encontrado.");
                }
                return false; // Isso previne o postback automático do botão ASP.NET
            }
        </script>
    </div>
</form>
</asp:Content>
