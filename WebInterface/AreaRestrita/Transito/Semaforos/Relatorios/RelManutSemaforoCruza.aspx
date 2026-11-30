<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelManutSemaforoCruza.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelManutSemaforoCruza" %>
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
            <div class="col-100">
                <h2 class="Titulo" style="text-align: center;">RELATÓRIO DE MANUTENÇÃO DOS SEMAFÓROS POR CRUZAMENTO</h2>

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
                    <div class="col-100" style="text-align: center; font-weight: bold;">
                       Cruzamento:
                        <asp:DropDownList ID="ddlCruzamentos" runat="server" CssClass="ComboBox" DataTextField="DESCRICAO"
                             DataValueField="CODIGO" Width="420px" AutoPostBack="True" TabIndex="3" OnSelectedIndexChanged="ddlCruzamentos_SelectedIndexChanged" >
                        </asp:DropDownList>
                        <asp:TextBox id="txt_Cruzamento" runat="server" cssclass="campo_oculto" width="50px"
                                    maxlength="500" style="text-transform:none" Enabled="False" TabIndex="1" 
                                    Visible="False"></asp:TextBox>
                    </div>
                    <div class="col-100" style="text-align: center;">
                        <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                            TabIndex="4" onkeypress="javascript:return handleEnter(this, event);" AccessKey="P" 
                            OnClientClick="mostrarLoading()" CausesValidation="False" OnClick="btnPesquisar_Click" />
                    </div>
                </div>
                <div class="row" id="divVisualizar" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: right; padding-bottom: 5px; font-weight: bold; color: darkgreen">
                        Total de Registros encontrados neste período:
                        <asp:Label ID="lblTotal" runat="server"></asp:Label>
                    </div>
                    <div class="col-75">
                        <div class="row">

                            <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Serviço</h4>
                                <div class="DivAjuste">Implantação:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblImplantacao" runat="server" />
                                </div>
                                <div class="DivAjuste">Reforma:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblReforma" runat="server" />
                                </div>
                                <div class="DivAjuste">Acidente:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblAcidente" runat="server" />
                                </div>
                                <div class="DivAjuste">Manutenção:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblManutencao" runat="server" />
                                </div>
                                <div class="DivAjuste">Furto:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblFurto" runat="server" />
                                </div>
                                <div class="DivAjuste">Vandalismo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblVandalismo" runat="server" />
                                </div>
                                
                            </div>

                            <div class="col-66">
                                <h4 class="SubSubtitulo" style="text-align: center;">Serviços</h4>
                                <div class="col-50" style="padding: 0">
                                    <div class="DivAjuste">Ligação de Semáforo Novo:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblSemafaroNovo" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Braço Projetado:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepBraco" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Caixa de Passagem:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepCaixaPass" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Coluna 101mm:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepColuna101" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Coluna 114mm:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepColuna114" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Grupo Focal Projetado:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepFocProj" runat="server" />
                                    </div>
                                </div>
                                <div class="col-50" style="padding: 0">
                                    <div class="DivAjuste">Reparo Grupo Focal Repetidor:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepFocRepet" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Grupo Focal Pedestre:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepFocPed" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reprogramação:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepRepro" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reparo Controlador:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepCont" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Reset:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepReset" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Sincronismo:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblRepSinc" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-33">
                                <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca de Cabos</h4>
                                <div class="DivAjuste">2x1,0mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTroca1mm" runat="server" />
                                </div>
                                <div class="DivAjuste">4x1,5mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTroca15mm" runat="server" />
                                </div>
                                <div class="DivAjuste">2x2,5mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTroca25mm" runat="server" />
                                </div>
                                <div class="DivAjuste">2x4,0mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTroca4mm" runat="server" />
                                </div>
                                <div class="DivAjuste">Flat:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTrocaFlat" runat="server" />
                                </div>
                                <div class="DivAjuste">Reparo Fiação:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTrocaRepFio" runat="server" />
                                </div>
                            </div>

                            <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Troca Módulos/Placas</h4>
                                <div class="DivAjuste">MFT:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblMFT" runat="server" />
                                </div>
                                <div class="DivAjuste">MPT:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblMPT" runat="server" />
                                </div>
                                <div class="DivAjuste">MCXFT:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblMCXFT" runat="server" />
                                </div>
                                <div class="DivAjuste">MCX:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblMCX" runat="server" />
                                </div>
                                <div class="DivAjuste">MCP:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblMCP" runat="server" />
                                </div>
                                <div class="DivAjuste">GPS:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblGPS" runat="server" />
                                </div>
                            </div>

                            <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Equipe</h4>
                                <div class="DivAjuste">Um:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblEquipeUm" runat="server" />
                                </div>
                                <div class="DivAjuste">Dois:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="LblEquipeDois" runat="server" />
                                </div>
                                <div class="DivAjuste">Tres:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblEquipeTres" runat="server" />
                                </div>
                                <div class="DivAjuste">Quatro:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblEquipeQuatro" runat="server" />
                                </div>
                                <div class="DivAjuste">Mario:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblEquipeMario" runat="server" />
                                </div>
                            </div>

                        </div>

                        <div class="row">
                            <div class="col-33">
                                <div class="row">
                                    <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca Grupo Focal Completo</h4>
                                    <div class="DivAjuste">Projetado:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFocoProj" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Repetidor:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFocoRepet" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Pedestre:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFocoPed" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca Controladores</h4>
                                    <div class="DivAjuste">FLEX III - 4 Fases:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFlex4" runat="server" />
                                    </div>
                                    <div class="DivAjuste">FLEX III - 8 Fases:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFlex8" runat="server" />
                                    </div>
                                    <div class="DivAjuste">FLEX III - 12 Fases:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblFlex12" runat="server" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-66">
                                <h4 class="SubSubtitulo" style="text-align: center;">Troca Iluminação</h4>
                                <div class="col-50">

                                    <div class="DivAjuste">100W/127V:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lbl100W127V" runat="server" />
                                    </div>
                                    <div class="DivAjuste">60W/127V:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lbl60W127V" runat="server" />
                                    </div>
                                    <div class="DivAjuste">100W/220V:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lbl100W220V" runat="server" />
                                    </div>
                                    <div class="DivAjuste">60W/220V:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lbl60W220V" runat="server" />
                                    </div>
                                    <div class="DivAjuste">50W/12V:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lbl50W12V" runat="server" />
                                    </div>
                                </div>
                                <div class="col-50">

                                    <div class="DivAjuste">LED VEIC VM:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblLedVM" runat="server" />
                                    </div>
                                    <div class="DivAjuste">LED VEIC AM:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblLedAM" runat="server" />
                                    </div>
                                    <div class="DivAjuste">LED VEIC VD:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblLedVD" runat="server" />
                                    </div>
                                    <div class="DivAjuste">PED PED VM:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblPedVM" runat="server" />
                                    </div>
                                    <div class="DivAjuste">PED PED VD:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblPedVD" runat="server" />
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>


                    <div class="col-25">
                        <h4 class="Subtitulo" style="color: #045127; text-align: center;">Troca de Materiais Diversos</h4>
                        <div class="col-100">
                            <div class="row">
                                <div class="DivAjuste">Abraçadeira:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblAbracadeira" runat="server" />
                                </div>
                                <div class="DivAjuste">Anteparo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblAnteparo" runat="server" />
                                </div>
                                <div class="DivAjuste">Botoeiras:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblBotoeiras" runat="server" />
                                </div>
                                <div class="DivAjuste">Braço Projetado:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblBracoProjetado" runat="server" />
                                </div>
                                <div class="DivAjuste">Braquetes:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblBraquetes" runat="server" />
                                </div>
                                <div class="DivAjuste">Caixa de Passagem:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCaixaPassagem" runat="server" />
                                </div>
                                <div class="DivAjuste">Cobre Foco Veicular:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCobreFocoVeicular" runat="server" />
                                </div>
                                <div class="DivAjuste">Cobre Foco Pedestre:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCobreFocoPedestre" runat="server" />
                                </div>
                                <div class="DivAjuste">Coluna 101mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblColuna101" runat="server" />
                                </div>

                                <div class="DivAjuste">Coluna 114mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblColuna114" runat="server" />
                                </div>
                                <div class="DivAjuste">Dutos 100mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblDutos100" runat="server" />
                                </div>
                                <div class="DivAjuste">Fuzível:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblFuzivel" runat="server" />
                                </div>
                                <div class="DivAjuste">Receptáculo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblReceptaculo" runat="server" />
                                </div>
                                <div class="DivAjuste">Rele:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRele" runat="server" />
                                </div>
                                <div class="DivAjuste">Roldana:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRoldana" runat="server" />
                                </div>
                                <div class="DivAjuste">Suporte 101mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSuporte101" runat="server" />
                                </div>
                                <div class="DivAjuste">Suporte 114mm:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSuporte114" runat="server" />
                                </div>
                                <div class="DivAjuste">Suporte Basculante:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSuporteBasculante" runat="server" />
                                </div>
                                <div class="DivAjuste">Triac:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblTriac" runat="server" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-100">
                                    <h4 class="Subtitulo" style="color: #045127; text-align: center;">Semáforo</h4>
                                    <div class="DivAjuste">Operando:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblOperando" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Amarelo Piscante:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblAmareloPiscante" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Apagado:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblApagado" runat="server" />
                                    </div>
                                    <div class="DivAjuste">Normal:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblNormal" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Literal ID="litDivContent" runat="server"></asp:Literal>

                </div>
                <div class="row" id="divBotoes" runat="server" clientidmode="Static">
                    <div class="col-100" style="text-align: center">
                        <asp:Button ID="btnLimpar" runat="server" CssClass="botao" Text="Limpar" Width="100px"
                            CausesValidation="False" OnClick="btnLimpar_Click" />
                    </div>
                    <div class="col-100" style="text-align: center">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/Includes/filetype-ico/excel-xls-icon-72x72.png"
                            OnClick="btnExcel_Click" ToolTip="CSV" />
                        <%--<asp:ImageButton ID="btnGerarPDF" runat="server" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png"
                            OnClick="btnGerarPDF_Click" />--%>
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
