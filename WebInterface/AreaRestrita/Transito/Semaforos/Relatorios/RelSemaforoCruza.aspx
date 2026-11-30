<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="RelSemaforoCruza.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelSemaforoCruza" %>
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
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

    <div class="AreaNaveg">
         <div style="width:100%; text-align:center;">
            <div class="row">
                <br />
                <h2 class="Titulo" style="text-align: center;">RELATÓRIO QUANTITATIVO DE CRUZAMENTOS SEMAFÓRIZADOS</h2>

                <div class="row" id="divVisualizar" runat="server" clientidmode="Static"> 
                    <div class="col-75">
                       <div class="row">

                            <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Tipo de Lâmpadas</h4>
                                <div class="DivAjuste">Incandescente:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblLamp_Incandescente" runat="server" Width="75px" />
                                </div>
                                <div class="DivAjuste">Halógena:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblLamp_Halogena" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">LED:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblLamp_LED" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Misto:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblLamp_Misto" runat="server" Width="75px"  />
                                </div>
                            </div> 
                           
                           <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Tipo de Rotas</h4>
                                <div class="DivAjuste">Rota 1:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRota_1" runat="server" Width="75px" v />
                                </div>
                                <div class="DivAjuste">Rota 2:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRota_2" runat="server" Width="75px" />
                                </div>
                                <div class="DivAjuste">Rota 3:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRota_3" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rota 4:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRota_4" runat="server" Width="75px"  />
                                </div>
                            </div> 
                           
                           <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Tipo de Sincronismo</h4>
                                <div class="DivAjuste">Cabo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSinc_Cabo" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">GPS:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSinc_GPS" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">ISOL:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSinc_ISOL" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">SBC:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblSinc_SBC" runat="server" Width="75px"  />
                                </div> 
                            </div>  

                       </div>

                        <div class="row">

                            <div class="col-33">
                                <div class ="row">
                                    <h4 class="SubSubtitulo" style="text-align: center;">Semafóros</h4>
                                    <div class="DivAjuste">Cadastrado:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblSema_Cadas" runat="server" Width="75px"  />
                                    </div>
                                    <div class="DivAjuste">Em cruzamentos:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblSema_CadasCruza" runat="server" Width="75px"  />
                                    </div>
                                    <div class="DivAjuste">Em vias:
                                        <asp:Label CssClass="caixa_texto_baixa" ID="lblSema_CadasVias" runat="server" Width="75px"  />
                                    </div>
                                    <div class="row">
                                        <h4 class="SubSubtitulo" style="text-align: center;">Quantidade por Tipo de Voltagem</h4>
                                        <div class="DivAjuste">110 V:
                                            <asp:Label CssClass="caixa_texto_baixa" ID="lblVolt_110" runat="server" Width="75px"  />
                                        </div>
                                        <div class="DivAjuste">127 V:
                                            <asp:Label CssClass="caixa_texto_baixa" ID="lblVolt_127" runat="server" Width="75px"  />
                                        </div>
                                        <div class="DivAjuste">220 V:
                                            <asp:Label CssClass="caixa_texto_baixa" ID="lblVolt_220" runat="server" Width="75px"  />
                                        </div>
                                    </div>
                                </div>
                            </div> 
                           
                           <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Cadastros Incompletos</h4>
                                <div class="DivAjuste" style="  text-align:left">Ausência Informação:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Cruza" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Rotas:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Rotas" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Controladores:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Contro" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Rede:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Rede" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Lâmpada:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Lamp" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Sincronismo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Sinc" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Tipo de Voltagem:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCadasIncom_Volt" runat="server" Width="75px"  />
                                </div>
                            </div> 
                           
                           <div class="col-33">
                                <h4 class="SubSubtitulo" style="text-align: center;">Tipos de Controladores</h4>
                                <div class="DivAjuste">FLEXCON I:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_FlexconI" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">FLEXCON III:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_FlexconIII" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">IPISIS:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_IPISIS" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">FLEXCON IV:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_FlexconIV" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">GW 1:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_GW1" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">GW 3:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_GW3" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">GW SIEMENS:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblCont_GWSIEMENS" runat="server" Width="75px"  />
                                </div>
                            </div>  

                       </div>
                    </div>
                    <div class="col-25">
                        <h4 class="Subtitulo" style="color: #045127; text-align: center; margin-left: 0">Tipo de Rede</h4>
                        <div class="row">
                                <div class="DivAjuste">Rede 1:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_1" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 2:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_2" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 4:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_4" runat="server" Width="75px" />
                                </div>
                                <div class="DivAjuste">Rede 6:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_6" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 7:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_7" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 8:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_8" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 9:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_9" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 11:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_11" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 12:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_12" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 13:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_13" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 14:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_14" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Rede 15:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_15" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">Cabo:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_Cabo" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">IP01:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_IP01" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">IP02:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_IP02" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">ISOL:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_ISOL" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">SIEMENS:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_SIEMENS" runat="server" Width="75px"  />
                                </div>
                                <div class="DivAjuste">SINC:
                                    <asp:Label CssClass="caixa_texto_baixa" ID="lblRede_SINC" runat="server" Width="75px"  />
                                </div>
                            </div>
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
    <br />

    </div>
</form>
</asp:Content>
