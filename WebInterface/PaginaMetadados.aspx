<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaginaMetadados.aspx.cs" Inherits="WebInterface.PaginaMetadados" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SIGA - Sistema de Informações Geográficas Andreense - Prefeitura de Santo André</title>
	<meta name="google-site-verification" content="mXmiiXQzaateFn4QjeMJUbDcAJyh7rUB8VuVRZ_V9iY" />
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
	<meta name="viewport" content="width=device-width, initial-scale=1.0"/>
	<meta name="description" content="Acesse o SIGA - o sistema de informações geográficas de Santo André."/>
    <meta name="robots" content="index, follow"/>
	<meta content="SIGA,mapas" name="keywords"/>

	<link rel="icon" href="https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGACompartilha.png" />
	<meta property="og:title" content="SIGA" />
	<meta property="og:type" content="website" />
	<meta property="og:url" content="https://siga.santoandre.sp.gov.br" />
	<meta property="og:image" itemprop="image" content="https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGACompartilha.png" />
	<meta property="og:description" content="Sistema de Informações Geográficas Andreense" />
    	
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css"/>
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>

    <script type="text/javascript">
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault(); // Impede a abertura do menu de contexto
        });
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <div class="header">
            <div class="headerleft">
                <img id="imgLogo" runat="server" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="" />
            </div>
            <div class="headerright">
                <img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPsa.png" alt="" style="float:right;"/>
            </div>
        </div>

        <div>
            <div class="row" style="background-color:#fff;">

                <div class="row" style="background-color:#fff;">
                    <p class="Titulo">Dados de Camada</p>
                    <p class="Texto14Gray">O ícone de PDF disponibiliza a ficha de metadados da camada.
                        <br /><br />Os ícones de Shapefile (SHP), Comma-separeted values (CSV), Keyhole Markup Languade (KML),
                        JavaScript Object Notation com atributos espaciais (GeoJSON) e Drawing Exchange Format (DXF) - quando disponíveis - permitem o download das 
                        informações que são de responsabilidade da Prefeitura de Santo André.
                        <br /><br />Para ter acesso a informações de terceiros, solicitamos entrar em
                        contato com os órgãos ou instituições responsáveis pelas mesmas (indicado nos metadados da camada).
                    </p>
                    <p class="Subtitulo" id="divSetorQuadraLote" runat="server" style="margin-left:0px;"><u style="color: #045127;">ATENÇÃO:</u> A Base Cadastral Municipal (setor, quadra, lote) tem <u>fins exclusivamente fiscais
                        e tributários</u> e, por esse motivo, não substitui o levantamento topográfico, tanto para fins cartoriais como para elaboração de projetos.
                    </p>

                    <asp:ImageButton id="btnGerarPDF" ImageUrl="~/Includes/filetype-ico/pdf-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                            OnClick="btnGerarPDF_Click" runat="server"/>

                    <asp:ImageButton id="btnShapefile" ImageUrl="~/Includes/filetype-ico/shp-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnShapefile_Click" runat="server" Visible="false" ToolTip="Shapefile"/>
                    <asp:ImageButton id="btnCsv" ImageUrl="~/Includes/filetype-ico/csv-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnCsv_Click" runat="server" Visible="false" ToolTip="CSV"/>
                    <asp:ImageButton id="btnKml" ImageUrl="~/Includes/filetype-ico/kml-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnKml_Click" runat="server" Visible="false" ToolTip="KML"/>
                    <asp:ImageButton id="btnGeoJson" ImageUrl="~/Includes/filetype-ico/geojson-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnGeoJson_Click" runat="server" Visible="false" ToolTip="GeoJSON"/>
                    <asp:ImageButton id="btnDXF" ImageUrl="~/Includes/filetype-ico/dxf-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnDXF_Click" runat="server" Visible="false" ToolTip="DXF"/>
                    <asp:ImageButton id="btnTIFF" ImageUrl="~/Includes/filetype-ico/tiff-icon-72x72.png" OnClientClick="swalPadrao('Atenção!', 'Aguarde que o download começará em breve.', 'warning');"
                        OnClick="btnTIFF_Click" runat="server" Visible="false" ToolTip="TIFF"/>
                
                    <asp:TextBox ID="txtNomView" runat="server" Visible="false"></asp:TextBox>
                </div>
                <br />
                <div id="divSeletores" runat="server" style="display: flex; align-items: center; padding-bottom:2%;"> 
                        <div id="divSetor" runat="server" style="width:20%;">
                            <asp:DropDownList ID="ddlSetor"  runat="server" cssclass="ComboBox"
                                width="200px" AutoPostBack="false">
                                    <asp:ListItem Value="">Selecione o setor</asp:ListItem>
                                    <asp:ListItem Value="1">1</asp:ListItem>
                                    <asp:ListItem Value="2">2</asp:ListItem>
                                    <asp:ListItem Value="3">3</asp:ListItem>
                                    <asp:ListItem Value="4">4</asp:ListItem>
                                    <asp:ListItem Value="5">5</asp:ListItem>
                                    <asp:ListItem Value="6">6</asp:ListItem>
                                    <asp:ListItem Value="7">7</asp:ListItem>
                                    <asp:ListItem Value="8">8</asp:ListItem>
                                    <asp:ListItem Value="9">9</asp:ListItem>
                                    <asp:ListItem Value="10">10</asp:ListItem>
                                    <asp:ListItem Value="11">11</asp:ListItem>
                                    <asp:ListItem Value="12">12</asp:ListItem>
                                    <asp:ListItem Value="13">13</asp:ListItem>
                                    <asp:ListItem Value="14">14</asp:ListItem>
                                    <asp:ListItem Value="15">15</asp:ListItem>
                                    <asp:ListItem Value="16">16</asp:ListItem>
                                    <asp:ListItem Value="17">17</asp:ListItem>
                                    <asp:ListItem Value="19">19</asp:ListItem>
                                    <asp:ListItem Value="21">21</asp:ListItem>
                                    <asp:ListItem Value="23">23</asp:ListItem>
                                    <asp:ListItem Value="25">25</asp:ListItem>
                                    <asp:ListItem Value="27">27</asp:ListItem>
                                    <asp:ListItem Value="29">29</asp:ListItem>
                                    <asp:ListItem Value="31">31</asp:ListItem>
                                    <asp:ListItem Value="33">33</asp:ListItem>
                                    <asp:ListItem Value="35">35</asp:ListItem>
                                    <asp:ListItem Value="37">37</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div id="divOcorrencias" runat="server" style="width:20%;">
                            <asp:DropDownList ID="ddlOcorrencias"  runat="server" cssclass="ComboBox"
                                width="200px" AutoPostBack="false">
                                    <asp:ListItem Value="">Selecione o ano</asp:ListItem>
                                    <asp:ListItem Value="2004">2004</asp:ListItem>
                                    <asp:ListItem Value="2005">2005</asp:ListItem>
                                    <asp:ListItem Value="2006">2006</asp:ListItem>
                                    <asp:ListItem Value="2007">2007</asp:ListItem>
                                    <asp:ListItem Value="2008">2008</asp:ListItem>
                                    <asp:ListItem Value="2009">2009</asp:ListItem>
                                    <asp:ListItem Value="2010">2010</asp:ListItem>
                                    <asp:ListItem Value="2011">2011</asp:ListItem>
                                    <asp:ListItem Value="2012">2012</asp:ListItem>
                                    <asp:ListItem Value="2013">2013</asp:ListItem>
                                    <asp:ListItem Value="2014">2014</asp:ListItem>
                                    <asp:ListItem Value="2015">2015</asp:ListItem>
                                    <asp:ListItem Value="2016">2016</asp:ListItem>
                                    <asp:ListItem Value="2017">2017</asp:ListItem>
                                    <asp:ListItem Value="2018">2018</asp:ListItem>
                                    <asp:ListItem Value="2019">2019</asp:ListItem>
                                    <asp:ListItem Value="2020">2020</asp:ListItem>
                                    <asp:ListItem Value="2021">2021</asp:ListItem>
                                    <asp:ListItem Value="2022">2022</asp:ListItem>
                                    <asp:ListItem Value="2023">2023</asp:ListItem>
                                    <asp:ListItem Value="2024">2024</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div id="divSinistros" runat="server" style="width: 20%; margin-right: 10px;">
                            <asp:DropDownList ID="ddlSinistros" runat="server" CssClass="ComboBox"
                                Width="200px" AutoPostBack="false">
                                <asp:ListItem Value="">Selecione o ano</asp:ListItem>
                                <asp:ListItem Value="2013">2013</asp:ListItem>
                                <asp:ListItem Value="2014">2014</asp:ListItem>
                                <asp:ListItem Value="2015">2015</asp:ListItem>
                                <asp:ListItem Value="2016">2016</asp:ListItem>
                                <asp:ListItem Value="2017">2017</asp:ListItem>
                                <asp:ListItem Value="2018">2018</asp:ListItem>
                                <asp:ListItem Value="2019">2019</asp:ListItem>
                                <asp:ListItem Value="2020">2020</asp:ListItem>
                                <asp:ListItem Value="2021">2021</asp:ListItem>
                                <asp:ListItem Value="2022">2022</asp:ListItem>
                                <asp:ListItem Value="2023">2023</asp:ListItem>
                                <asp:ListItem Value="2024">2024</asp:ListItem>
                                <asp:ListItem Value="2025">2025</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <asp:Label ID="lblTipoArq" runat="server" Visible="false"></asp:Label>
                        <asp:Button ID="btnDownload" runat="server" CssClass="botao" OnClick="btnDownload_Click" Text="Download"/>
                    </div>
                <br />
                <div id="trImprimir" runat="server">
                    <div class="row" id="trLogo" runat="server">
                        <div class="col-100" style="text-align:center;">
                            <img src = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png" alt="" />
                            <br /><br />
                        </div>
                    </div>

                    <div class="row" style="background-color:#f8f4de;border:solid 1px #a90c0c;">
                        <div class="col-100" style="text-align:center;">
                            <h2 class="Titulo">Metadados</h2>
                            <asp:Label CssClass="SubSubtitulo" ID="lblDataGerado" runat="server" Text="Gerado em" 
                                Visible="false"></asp:Label>
                        </div>
                        <br />
	                    <div class="col-100" style="text-align:left;"><b>Tema - </b>
                            <asp:Label ID="lblTema" runat="server" CssClass="label"></asp:Label>
                            <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
                        </div>
	                    <div class="col-100" style="text-align:left;"><b>Camada - </b>
                            <asp:Label ID="lblCamada" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>IDENTIFICAÇÃO</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Título:</b>
                            <asp:Label ID="lblCitacaoTitulo" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Data:</b>
                            <asp:Label ID="lblCitacaoData" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Tipo de Data:</b>
                            <asp:Label ID="lblCitacaoTipoData" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Resumo:</b>
                            <asp:Label ID="lblCitacaoResumo" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Responsável:</b>
                            <asp:Label ID="lblRespNome" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Status:</b>
                            <asp:Label ID="lblCitacaoStatus" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>PALAVRAS CHAVE</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Tipo de Palavra:</b>
                            <asp:Label ID="lblPalavraChaveTipo" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Palavras Chaves:</b>
                            <asp:Label ID="lblPalavraChaveDesc" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>IDENTIFICAÇÃO DO CDG</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Tipo de Representação Espacial:</b>
                            <asp:Label ID="lblCDGTipoRepresEspacial" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Escala Equivalente:</b>
                            <asp:Label ID="lblCDGEscala" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Idioma:</b>
                            <asp:Label ID="lblCDGIdioma" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Norma de codificação de caracteres:</b>
                            <asp:Label ID="lblCDGNormaCodifCaract" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Categoria Temática:</b>
                            <asp:Label ID="lblCDGCategTematica" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>EXTENSÃO GEOGRÁFICA - Retangulo Envolvente</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Latitude Limitrofe Norte:</b>
                            <asp:Label ID="lblExtLatLimNorte" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Latitude Limitrofe Sul:</b>
                            <asp:Label ID="lblExtLatLimSul" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Longitude Limitrofe Leste:</b>
                            <asp:Label ID="lblExtLongLimLeste" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Longitude Limitrofe Oeste:</b>
                            <asp:Label ID="lblExtLongLimOeste" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>DECLARAÇÃO DE QUALIDADE</b></div>
	                    <div class="col-100" style="text-align:left;">
                            <asp:Label ID="lblQualidadeDeclaracao" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>MANUTENÇÃO</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Frequência:</b>
                            <asp:Label ID="lblManutFrequencia" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>DISTRIBUIÇÃO</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Nome do Formato:</b>
                            <asp:Label ID="lblDistribNomeFormato" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Versão do Formato:</b>
                            <asp:Label ID="lblDistribVersaoFormato" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Acesso Online - URL:</b>
                            <asp:Label ID="lblDistribUrl" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
                        <div class="col-100 Subtitulo" style="text-align:left;margin-left:0;"><b>SISTEMA DE COORDENADA DE REFERÊNCIA</b></div>
	                    <div class="col-100" style="text-align:left;"><b>Projeção:</b>
                            <asp:Label ID="lblSistCoordProjecao" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Elipsóide:</b>
                            <asp:Label ID="lblSistCoordElipsoide" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Datum:</b>
                            <asp:Label ID="lblSistCoordDatum" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Código Identificador:</b>
                            <asp:Label ID="lblSistCoordCodIdent" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                    <div class="row" style="background-color:#fff;border:solid 1px #045127;">
	                    <div class="col-100" style="text-align:left;"><b>Designação da Norma e Perfil de Metadados:</b>
                            <asp:Label ID="lblMetametaDesigNorma" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Versão da Norma dos Metadados:</b>
                            <asp:Label ID="lblMetametaVersaoNorma" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Data dos Metadados:</b>
                            <asp:Label ID="lblMetametaData" runat="server" CssClass="label"></asp:Label>
	                    </div>
	                    <div class="col-100" style="text-align:left;"><b>Identificador dos Metadados:</b>
                            <asp:Label ID="lblMetametaIdentificador" runat="server" CssClass="label"></asp:Label>
	                    </div>
                    </div>
                    <br />
                </div>

	        </div>
        </div>
    </form>
</body>
</html>