<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="CarregarInfosiga.aspx.cs" Inherits="WebInterface.AreaRestrita.Transito.Acidentes.CarregarInfosiga" %>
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
        <div class="row">
            <div class="col-100 Subtitulo" style="border:none;">
                <h2 Class="Titulo" style="text-align:center;"><br />Mapeamento de Sinistros do INFOSIGA</h2>
                Quantidade de registros georeferenciados:<b>&nbsp;<asp:Label ID="lblQtdGeoref" runat="server"></asp:Label></b>
                <br />
                Quantidade de registros <u>NÃO</u> georeferenciados:<b>&nbsp;<asp:Label ID="lblQtdNaoGeoref" runat="server"></asp:Label></b>
            </div>

            <div class="col-100" style="text-align:left">
                <h2 Class="Subtitulo" style="margin-left:0;"><br />ATENÇÃO! Leia as instruções antes de prosseguir.</h2>

                        A primeira linha deve ser o nome das colunas, o excel deve ter apenas 150 linhas incluindo do cabeçalho e o 
                        excel deve ter apenas uma aba (só esta será lida).<br /><br />

                        <b>As colunas devem estar nesta sequencia:</b><br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ID da Delegacia  - OBS.: campo não pode ter nulo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Número do Bo (RDO)  - OBS.: campo não pode ter nulo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Ano do BO (RDO)  - OBS.: campo não pode ter nulo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Data do Óbito  - OBS.: campo não pode ter nulo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Data do Acidente  - OBS.: campo não pode ter nulo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Dia da Semana<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Hora do Acidente<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Logradouro<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Númeral/KM<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;LAT_(GEO) - OBS.: Mapeado por este campo, sem informação não mapeia<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;LONG_(GEO) - OBS.: Mapeado por este campo, sem informação não mapeia<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tipo do veículo da vítima<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tipo de vítima<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Local do óbito<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tipo de acidente<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sub Tipo do Acidente<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sexo<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Faixa etária<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Idade da vítima<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Outro Veículo Envolvido<br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tempo entre o Acidente e o Óbito<br />
          </div>

            <div class="col-100" style="text-align:center">
                    <b>Selecione o arquivo excel com os dados do infosiga:</b>
                    <asp:FileUpload ID="FileUpload" CssClass="caixa_texto_menor" runat="server" BorderColor="DarkGreen"></asp:FileUpload>
                <br />
                <br />               
                <asp:button id="btnCarregar" runat="server" cssclass="botao" text="Carregar" OnClientClick="mostrarLoading()"
                                causesvalidation="False" onclick="btnCarregar_Click" />
            </div>

        </div>
    </div>
</form>
</asp:Content>
