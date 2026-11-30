<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BairrosOficiais.aspx.cs" Inherits="WebInterface.BairrosOficiais" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Bairros Oficiais - SIGA - Sistema de Informações Geográficas Andreense - Prefeitura de Santo André</title>
	<meta name="google-site-verification" content="mXmiiXQzaateFn4QjeMJUbDcAJyh7rUB8VuVRZ_V9iY" />
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
	<meta name="viewport" content="width=device-width, initial-scale=1.0"/>
	<meta name="description" content="Acesse o SIGA - o sistema de informações geográficas de Santo André."/>
    <meta name="robots" content="index, follow"/>
	<meta content="SIGA,mapas" name="keywords"/>

    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css" />
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/styleBairrosOficiais.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
    <link rel="stylesheet" href="path/to/font-awesome/css/font-awesome.min.css"/>
    <link href="https://viglino.github.io/font-gis/css/font-gis.css" rel="stylesheet" />
    <script src="Includes/JavaScripts/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function () {
            jQuery('.showSingle').click(function () {
                var target = $(this).attr('target');
                $('#div' + target).toggle('.hide');
            });
        });
    </script>
    <script type="text/javascript" src="Includes/SweetAlert/sweetalert2.min.js"></script>
    <link rel="stylesheet" href="Includes/SweetAlert/sweetalert2.min.css" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js" integrity="sha384-YvpcrYf0tY3lHB60NNkmXc5s9fDVZLESaAA55NDzOxhy9GkcIdslK1eN7N6jIeHz" crossorigin="anonymous"></script>

    <link rel="preconnect" href="https://fonts.googleapis.com"/>
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin/>
    <link href="https://fonts.googleapis.com/css2?family=Tinos:ital,wght@0,400;0,700;1,400;1,700&display=swap" rel="stylesheet"/>
</head>

<body>
    <form id="form1" runat="server">
        <div class="row" style="width:90%; margin: 0 auto;">
            <div class="colu-90" style=" text-align: center;">

                <%--<div id="Municipio" class="row" style="background-image:url(Includes/Imagens/BairrosOficiais/rino_levi_centro_civico_santo_andre_rlesa_01.jpg);background-repeat:no-repeat;
                 background-position:center;">--%>
                <div id="Municipio" class="row" >
                    <div class="col-100">
                        <img src="Includes/Imagens/imgPSA.png" alt="Imagem" />
                    </div>
                    <div class="col-100" style="text-align:center; background-color:aliceblue; width:100%">
                        <h1 class="SubSubtituloBairrosOficiais" style="font-size:50px; text-align:center;text-shadow:0.1em 0.1em 0.2em white;">
                        Você sabia que Santo André tem 112 bairros oficiais?</h1>
                    </div>
                    <div class="col-100">
                        <img src="Includes/Imagens/BairrosOficiais/LimiteBairrosOficiaisPsa.png" 
                                    style="width:70%;border-radius: 20px 20px 20px 20px"" alt="Imagem" />
                    </div>
                </div>

                <div id="Legislação" class="row" style="padding: 15px;">
                    <div style="display: flex; align-items:center; text-align:center; justify-content: center;background-color:aliceblue">
                        <h2 class="SubSubtituloBairrosOficiais" style="letter-spacing: 2px; font-size: 50px; padding-right: 20px;">Legislação</h2>
                        <%--<img src="Includes/Imagens/BairrosOficiais/balanca.gif" style="width:6%"/>--%>
                    </div>
                        <p class="pBairrosOficiais" style="text-align:justify">
                            Pela primeira vez, desde o final de 2018, os bairros de Santo André se tornaram oficiais com a aprovação das Leis Municipais nº 10.136/2018 e 10.312/2020.
                            <br /><br />
                            O que tínhamos de oficial, até então, era o Decreto nº 15.913/2009 que dividia a cidade em Unidades Territoriais, denominadas Áreas Censitárias, em atendimento ao IBGE.
                            <br /><br />
                            Durante a década de 1990 foram realizados amplos estudos para melhor definir os limites de cada bairro.
                            <br /><br />
                            Nestes estudos, foram consideradas as múltiplas dimensões que constituem a cidade, como: composição dos loteamentos*, infraestrutura urbana, malha viária, distribuição de 
                            equipamentos de saúde e educação, atividades ligadas ao comércio e indústria e os territórios reconhecidos pela população andreense (lugares definidos 
                            por laços de pertencimento) que definiu a delimitação dos bairros que estão na Lei.
                            <br /><br />
                            <span style="font-size:16px;color:#00284c"><b>Nota:</b>&nbsp;
                            (*) Os loteamentos são glebas, porções de terras que são parceladas (divididas), seguindo regras estabelecidas pela legislação municipal vigente à época da sua aprovação.
                            </span><br />
                            <a href="https://siga.santoandre.sp.gov.br/ARQUIVOS/LEIS/LEI_ORDINARIA10136_2018.pdf" target="_blank" style="text-decoration:none;" title="Lei Ordinária nº 10.136/2018">
                                <img alt="" src="Includes/Imagens/BairrosOficiais/pdf-icon-64x64.png" style="width:24px"/>
                                <span style="font-size:14px;color:#00284c">&nbsp;Lei Ordinária nº 10.136/2018</span></a>
                            <br />
                            <a href="https://siga.santoandre.sp.gov.br/ARQUIVOS/LEIS/LEI_ORDINARIA10312_2020.pdf" target="_blank" style="text-decoration:none" title="Lei Ordinária nº 10.312/2020">
                                <img alt="" src="Includes/Imagens/BairrosOficiais/pdf-icon-64x64.png" style="width:24px"/>
                                <span style="font-size:14px;color:#00284c">&nbsp;Lei Ordinária nº 10.312/2020</span></a>
                        </p>                              
                </div>
                <br />
                <div id="mapaBairros" class="row">
                    <div style="display: flex; align-items:center; text-align:center; justify-content: center;background-color:aliceblue">
                        <h2 class="SubSubtituloBairrosOficiais" style="letter-spacing: 2px; font-size: 50px; padding-right: 20px;background-color:aliceblue">Busque mais informações no mapa</h2>
                    </div>
                    <p class="pBairrosOficiais" style="text-align:justify">
                        <i class="fa fa-binoculars"></i>&nbsp;<b> Onde está o bairro?</b>
                        <br />Nesta busca, selecionamos o bairro da lista de bairros oficiais e exibimos no mapa onde ele está localizado dentro do município.<br />
                        
                        <br /><i class="fg-search-home"></i>&nbsp;<b> Em que bairro está a rua?</b>
                        <br />Coloque o nome da rua e exibimos no mapa a localização desta rua e verá em qual(is) bairro(s) do município ela está presente.
                        <br />
                        
                        <br /><i class="fa fa-location-arrow"></i>&nbsp;<b> Em que bairro estou?</b>
                        <br />Informe o nome da rua e o número do imóvel e colocaremos um ponto no mapa e verá em qual bairro do município está localizado.
                    </p>
                    <div class="col-100" style="background-color:aliceblue">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/index_Bairros_Oficiais.aspx"
                            style="border: none; width: 100%; min-height: 700px"></iframe>
                        <br />
                        <p class="MsgMapa">Para uma melhor experiência no mapa, use um computador</p>
                    </div>
                </div>
                <br />
                <div id="Macrozonas" class="row" style="border: 2px solid purple; border-radius: 20px 20px 20px 20px">
                    <div id="imagemMZA">
                        <div class="containerImg">                                      
                            <div  id="ImagemMacrozonas" class="MaxImages">
                                <img src="Includes/Imagens/BairrosOficiais/Limite-Bairros-Oficiais-MZU-MZPA.png" class='image-item-Bairros-Oficiais' style='width: 70%; height:70%' alt='Imagem' onclick='ampliarImagem(this, "imagemAmpliadaMZA", "imagemAmpliadaMZASrc")' />
                                <p style="margin-top:0">Clique na imagem para ampliá-la</p>
                            </div>
                            <p id="pTxtMacrozonas" class="pBairrosOficiais" style="text-align:justify;">
                                São <b>88 bairros</b> na Macrozona Urbana (MZU) que é a área correspondente à 
                                porção urbanizada do território.
                                <br />Situando-se em áreas pertencentes às bacias do Rio Tamanduateí e dos Córregos Oratório e Meninos
                            <br /><br />
                                São <b>24 bairros</b> na Macrozona de Proteção Ambiental (MZA) que é a área 
                                correspondente às áreas de proteção do ambiente natural.
                                <br />Compreendendo as bacias dos Rios Grande e Pequeno - Área de Proteção e Recuperação dos 
                                Mananciais - e a Bacia do Rio Mogi.
                            </p>
                        </div>
                        <div id="imagemAmpliadaMZA" class="imagem-ampliada-Bairros-Oficiais" onclick="fecharImagem('imagemAmpliadaMZA')">
                            <span class="fechar-btn" onclick="fecharImagem('imagemAmpliadaMZA', event)">X</span>
                            <img id="imagemAmpliadaMZASrc" src="">
                        </div>
                    </div>
                </div> 
                <br />
                <div id="DePara" class="row" style="padding: 15px;">
                    <div style="display: flex; align-items:center; text-align:center; justify-content: center;background-color:aliceblue; margin-bottom: 10px">
                        <h2 class="SubSubtituloBairrosOficiais" style="letter-spacing: 2px; font-size: 50px; padding-right: 20px;">Lista Comparativa</h2>
                    </div>
                    <p class="pBairrosOficiais" style="text-align:justify">
                        Comparativo da alteração das denominações das áreas censitárias para a denominação dos bairros oficiais.
                    </p>
                    <br />
                    <div id="gridBairrosEsquerda" class="col-33" >
                       <div class="container text-center">
                          <div class="row row-cols-2">
                            <div class="col container-title" style="color:purple;font-size:18px;">Bairro Oficial</div>
                            <div class="col container-title" style="color:purple;font-size:18px;">Área censitária</div>
                              
                            <div class="col container-conteudo">Acampamento Anchieta</div>
                            <div class="col container-conteudo">Acampamento Anchieta</div>
                            <div class="col container-conteudo conteudo-lavender">Araçaúva</div>
                            <div class="col container-conteudo conteudo-lavender">Cabeceiras do Araçaúva</div>
                            <div class="col container-conteudo">Bangú</div>
                            <div class="col container-conteudo">Bangú</div>
                            <div class="col container-conteudo conteudo-lavender">Campestre</div>
                            <div class="col container-conteudo conteudo-lavender">Campestre<br /> Tamanduateí 1</div>
                            <div class="col container-conteudo">Campo Grande</div>
                            <div class="col container-conteudo">Campo Grande<br /> Rio Grande</div>
                            <div class="col container-conteudo conteudo-lavender">Casa Branca</div>
                            <div class="col container-conteudo conteudo-lavender">Casa Branca<br /> Tamanduateí 7(Parcial)</div>
                            <div class="col container-conteudo">Cata Preta</div>
                            <div class="col container-conteudo">Cata Preta(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Centreville</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Gerassi Centreville(Parcial)</div>
                            <div class="col container-conteudo">Centro</div>
                            <div class="col container-conteudo">Centro</div>
                            <div class="col container-conteudo conteudo-lavender">Cidade São Jorge</div>
                            <div class="col container-conteudo conteudo-lavender">Cidade São Jorge<br /> Jardim Marek(Parcial)</div>
                            <div class="col container-conteudo">Condomínio Maracanã</div>
                            <div class="col container-conteudo">Condomínio Maracanã</div>
                            <div class="col container-conteudo conteudo-lavender">Estância Rio Grande</div>
                            <div class="col container-conteudo conteudo-lavender">Estância Rio Grande</div>
                            <div class="col container-conteudo">Jardim</div>
                            <div class="col container-conteudo">Jardim<br /> Tamanduateí 3</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Alvorada</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Alvorada</div>
                            <div class="col container-conteudo">Jardim Alzira Franco</div>
                            <div class="col container-conteudo">Jardim Alzira Franco<br /> Tamanduateí 8(Parcial</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Ana Maria</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Ana Maria</div>
                            <div class="col container-conteudo">Jardim Bela Vista</div>
                            <div class="col container-conteudo">Jardim Bela Vista<br /> Vila Alice(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Bom Pastor</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Bom Pastor</div>
                            <div class="col container-conteudo">Jardim Cipreste</div>
                            <div class="col container-conteudo">Cata Preta(Parcial)<br />Sítio dos Vianas(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Clube de Campo</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Clube de Campo</div>
                            <div class="col container-conteudo">Jardim Cristiane</div>
                            <div class="col container-conteudo">Jardim Cristiane</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim das Maravilhas</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim das Maravilhas</div>
                            <div class="col container-conteudo">Jardim do Estádio</div>
                            <div class="col container-conteudo">Jardim do Estádio<br />Vila Junqueira(Parcial)<br /> Vila Helena(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Guarará</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Luzita(Parcial)</div>
                            <div class="col container-conteudo">Jardim Guaripocaba</div>
                            <div class="col container-conteudo">Jardim Guaripocaba</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Ipanema</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Ipanema<br /> Vila Progresso(Parcial)</div>
                            <div class="col container-conteudo">Jardim Irene</div>
                            <div class="col container-conteudo">Jardim Irene(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Itapoan</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Itapoan</div>
                            <div class="col container-conteudo">Jardim Jamaica</div>
                            <div class="col container-conteudo">Jardim Stella(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Joaquim Eugênio de Lima</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Joaquim Eugênio de Lima</div>
                            <div class="col container-conteudo">Jardim Las Vegas</div>
                            <div class="col container-conteudo">Jardim Las Vegas</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Marek</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Marek(Parcial)</div>
                            <div class="col container-conteudo">Jardim Rina</div>
                            <div class="col container-conteudo">Jardim Rina(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santa Cristina</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santa Cristina(Parcial)</div>
                          </div>
                        </div>
                    </div>

                    <div id="gridBairrosMeio" class="col-33">
                        <div class="container text-center">
                          <div class="row row-cols-2">
                            <div class="col container-title" style="color:purple;font-size:18px;">Bairro Oficial</div>
                            <div class="col container-title" style="color:purple;font-size:18px;">Área censitária</div>
                            
							<div class="col container-conteudo">Jardim Santo Alberto</div>
                            <div class="col container-conteudo">Jardim Santo Alberto</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santo André</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santo André</div>
                            <div class="col container-conteudo">Jardim Santo André CDHU</div>
                            <div class="col container-conteudo">Parque dos Pássaros</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santo Antônio</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santo Antônio</div>
                            <div class="col container-conteudo">Jardim Stella</div>
                            <div class="col container-conteudo">Jardim Stella(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Telles de Menezes</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Santa Cristina(Parcial)</div>
                            <div class="col container-conteudo">Jardim Utinga</div>
                            <div class="col container-conteudo">Jardim Utinga</div>
                            <div class="col container-conteudo conteudo-lavender">Jardim Vila Rica</div>
                            <div class="col container-conteudo conteudo-lavender">Vila João Ramalho(Parcial)</div>
                            <div class="col container-conteudo">Miami Riviera</div>
                            <div class="col container-conteudo">Parque Miami e Jardim Riviera</div>
                            <div class="col container-conteudo conteudo-lavender">Novo Homero Thon</div>
                            <div class="col container-conteudo conteudo-lavender">Tamanduateí 7(Parcial)<br /> Casa Branca(Parcial)</div>
                            <div class="col container-conteudo">Paraíso</div>
                            <div class="col container-conteudo">Paraíso</div>
                            <div class="col container-conteudo conteudo-lavender">Paranapiacaba</div>
                            <div class="col container-conteudo conteudo-lavender">Paranapiacaba</div>
                            <div class="col container-conteudo">Parque América</div>
                            <div class="col container-conteudo">Parque América</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Capuava</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Capuava<br /> Tamanduateí 8(Parcial)<br /> Jardim Rina(Parcial)</div>
                            <div class="col container-conteudo">Parque das Garças</div>
                            <div class="col container-conteudo">Parque das Garças</div>
                            <div class="col container-conteudo conteudo-lavender">Parque das Nações</div>
                            <div class="col container-conteudo conteudo-lavender">Parque das Nações</div>
                            <div class="col container-conteudo">Parque do Pedroso</div>
                            <div class="col container-conteudo">Parque do Pedroso</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Erasmo Assunção</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Erasmo Assunção</div>
                            <div class="col container-conteudo">Parque Gerassi</div>
                            <div class="col container-conteudo">Parque Gerassi Centreville(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Jaçatuba</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Jaçatuba<br /> Tamanduateí 8(Parcial)</div>
                            <div class="col container-conteudo">Parque João Ramalho</div>
                            <div class="col container-conteudo">Parque João Ramalho<br /> Tamanduateí 8(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Marajoara</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Marajoara<br /> Tamanduateí 7(Parcial)</div>
                            <div class="col container-conteudo">Parque Novo Oratório</div>
                            <div class="col container-conteudo">Parque Novo Oratório</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Oratório</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Oratório</div>
                            <div class="col container-conteudo">Parque Represa Billings II</div>
                            <div class="col container-conteudo">Parque Represa Billings II</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Represa Billings III</div>
                            <div class="col container-conteudo conteudo-lavender">Parque Represa Billings III</div>
                            <div class="col container-conteudo">Parque Rio Grande</div>
                            <div class="col container-conteudo">Parque Rio Grande</div>
                            <div class="col container-conteudo conteudo-lavender">Pinheirinho</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Gilda(Parcial)</div>
                            <div class="col container-conteudo">Pólo Petroquímico Capuava</div>
                            <div class="col container-conteudo">Pólo Petroquímico Capuava</div>
                            <div class="col container-conteudo conteudo-lavender">Recreio da Borda do Campo</div>
                            <div class="col container-conteudo conteudo-lavender">Recreio da Borda do Campo</div>
                            <div class="col container-conteudo">Rio Bonito</div>
                            <div class="col container-conteudo">Várzea do Rio Grande</div>
                            <div class="col container-conteudo conteudo-lavender">Rio Grande</div>
                            <div class="col container-conteudo conteudo-lavender">Cabeceiras do Rio Grande</div>
                            <div class="col container-conteudo">Rio Mogi</div>
                            <div class="col container-conteudo">Rio Mogi<br /> Reserva Biológica Alto da Serra<br /> Parque Estadual da Serra do Mar</div>
                            <div class="col container-conteudo conteudo-lavender">Rio Pequeno</div>
                            <div class="col container-conteudo conteudo-lavender">Cabeçeiras do Rio Pequeno</div>                        
                          </div>
                        </div>
                    </div>

                   <div id="gridBairrosDireita" class="col-33">
                        <div class="container text-center">
                          <div class="row row-cols-2">
                            <div class="col container-title" style="color:purple;font-size:18px;">Bairro Oficial</div>
                            <div class="col container-title" style="color:purple;font-size:18px;">Área censitária</div>
                            
                            <div class="col container-conteudo">Santa Terezinha</div>
                            <div class="col container-conteudo">Santa Terezinha<br /> Tamanduateí 4(Parcial)</div> 
                            <div class="col container-conteudo conteudo-lavender">Silveira</div>
                            <div class="col container-conteudo conteudo-lavender">Silveira</div>
                            <div class="col container-conteudo conteudo-lavender">Sítio dos Teco</div>
                            <div class="col container-conteudo conteudo-lavender">Fazenda dos Teco</div>
                            <div class="col container-conteudo">Sítio dos Vianas</div>
                            <div class="col container-conteudo">Sítio dos Vianas(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Sítio Taquaral</div>
                            <div class="col container-conteudo conteudo-lavender">Sítio Taquaral</div>
                            <div class="col container-conteudo">Três Divisas</div>
                            <div class="col container-conteudo">Três Divisas</div>
                            <div class="col container-conteudo conteudo-lavender">Várzea do Tamanduateí</div>
                            <div class="col container-conteudo conteudo-lavender">Tamanduateí 6</div>
                            <div class="col container-conteudo">Vila Alice</div>
                            <div class="col container-conteudo">Vila Alice(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Alpina</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Alpina</div>
                            <div class="col container-conteudo">Vila Alzira</div>
                            <div class="col container-conteudo">Vila Alzira</div>
                            <div class="col container-conteudo conteudo-lavender">Vila América</div>
                            <div class="col container-conteudo conteudo-lavender">Vila América(Parcial)</div>
                            <div class="col container-conteudo">Vila Aquilino</div>
                            <div class="col container-conteudo">Vila Sacadura Cabral(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Assunção</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Assunção</div>
                            <div class="col container-conteudo">Vila Bastos</div>
                            <div class="col container-conteudo">Vila Bastos(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Camilópolis</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Camilópolis</div>
                            <div class="col container-conteudo">Vila Curuçá</div>
                            <div class="col container-conteudo">Vila Curuçá</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Floresta</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Floresta</div>
                            <div class="col container-conteudo">Vila Francisco Matarazzo</div>
                            <div class="col container-conteudo">Vila Francisco Matarazzo</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Gilda</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Gilda(Parcial)</div>
                            <div class="col container-conteudo">Vila Guaraciaba</div>
                            <div class="col container-conteudo">Vila Guaraciaba</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Guarani</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Guarani</div>
                            <div class="col container-conteudo">Vila Guiomar</div>
                            <div class="col container-conteudo">Vila Guiomar<br /> Vila Príncipe de Gales(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Helena</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Helena(Parcial)</div>
                            <div class="col container-conteudo">Vila Homero Thon</div>
                            <div class="col container-conteudo">Vila Homero Thon</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Humaitá</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Humaitá<br /> Vila América(Parcial)</div>
                            <div class="col container-conteudo">Vila João Ramalho</div>
                            <div class="col container-conteudo">Vila João Ramalho(Parcial)<br /> Jardim Irene(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Junqueira</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Junqueira(Parcial)</div>
                            <div class="col container-conteudo">Vila Linda</div>
                            <div class="col container-conteudo">Vila Linda</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Lucinda</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Lucinda</div>
                            <div class="col container-conteudo">Vila Lutécia</div>
                            <div class="col container-conteudo">Vila Lutécia</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Luzita</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Luzita(Parcial)</div>
                            <div class="col container-conteudo">Vila Metalúrgica</div>
                            <div class="col container-conteudo">Vila Metalúrgica<br /> Tamanduateí 2<br /> Tamanduateí 4(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Palmares</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Palmares</div>
                            <div class="col container-conteudo">Vila Pires</div>
                            <div class="col container-conteudo">Vila Pires<br /> Vila Helena(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Príncipe de Gales</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Príncipe de Gales(Parcial)</div>
                            <div class="col container-conteudo">Vila Progresso</div>
                            <div class="col container-conteudo">Vila Progresso(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Sacadura Cabral</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Sacadura Cabral(Parcial)</div>
                            <div class="col container-conteudo">Vila Scarpelli</div>
                            <div class="col container-conteudo">Vila Scarpelli</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Suíça</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Suíça</div>
                            <div class="col container-conteudo">Vila Tibiriçá</div>
                            <div class="col container-conteudo">Vila Tibiriçá</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Valparaíso</div>
                            <div class="col container-conteudo conteudo-lavender">Vila Valparaíso</div>
                            <div class="col container-conteudo">Vila Vitória</div>
                            <div class="col container-conteudo">Vila Junqueira(Parcial)</div>
                            <div class="col container-conteudo conteudo-lavender">Waisberg</div>
                            <div class="col container-conteudo conteudo-lavender">Waisberg I e Waisberg II</div>             
                          </div>
                        </div>
                    </div>
                    
                </div> 
                <br />
                <div id="MapaComparativo">
                    <div style="display: flex; align-items:center; text-align:center; justify-content: center;background-color:aliceblue; margin-bottom: 10px">
                        <h2 class="SubSubtituloBairrosOficiais" style="letter-spacing: 2px; font-size: 50px; padding-right: 20px;">Mapa Comparativo</h2>
                    </div>
                    <p class="pBairrosOficiais" style="text-align:justify">
                        Mapa comparativo da alteração das denominações e dos limites das áreas censitárias para os bairros oficiais.
                        <br />
                        Do lado esquerdo (azul) está os limites dos bairro oficiais (Leis Municipais nº 10.136/2018 e 10.312/2020)
                        <br />
                        Do lado direito (roxo) está os limites censitários (Decreto nº 15.913/2009).
                        <br />
                        Utilize o separador no centro do mapa para ver a diferença, arrastando para os lados.
                    </p>
                    <div class="col-100" style="background-color:aliceblue; margin-top: 10px">
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/indexcomparativo_Bairros.aspx"
                            style="border: none; width: 100%; min-height: 700px"></iframe>
                        <br />
                        <p class="MsgMapa">Para uma melhor experiência no mapa, use um computador</p>
                    </div>
                </div>

                <div id="perguntas" class="row" style="padding: 15px;">
                    <div style="display: flex; align-items:center; text-align:center; justify-content: center;background-color:aliceblue">
                        <h2 class="SubSubtituloBairrosOficiais" style="letter-spacing: 2px; font-size: 50px; padding-right: 20px;">Perguntas Frequentes</h2>
                    </div>
                    <br />
                    <p class="pBairrosOficiais" style="text-align:justify">
                        Dúvidas frequentes sobre a Oficialização dos bairros.
                    </p>
                    <br />
                    <div class="faq-container">
                        <div class="faq-item">
                            <button class="faq-question" type="button">Por que meu bairro está com o nome diferente?</button>
                            <div class="faq-answer">
                                <p style="text-align: justify; font-size: 15px">Seu bairro pode estar com o nome diferente, pois em 2018 a Prefeitura de Santo André 
                                    oficalizou o nome dos bairros da cidade. 
                                    <br /> Pode ser que o nome que você conheça como sendo do bairro seja, na verdade, o nome de um loteamento.
                                    <br />Um bairro pode ser formado por um ou mais loteamentos.
                                </p>
                            </div>
                        </div>
                        <div class="faq-item">
                            <button class="faq-question" type="button">Porque quando busco no Google meu bairro está diferente do Oficial?</button>
                            <div class="faq-answer">
                                <p style="text-align: justify; font-size: 15px">Após a oficialização dos bairros da cidade, a Prefeitura iniciou um processo de atualização 
                                    dessa informação na base de dados
                                    do órgão municipal e, em seguida, iniciou os trâmites para solicitar que empresas privadas, como o Google e OSM, atualizassem essa 
                                    informação.
                                </p>
                            </div>
                        </div>
                        <div class="faq-item">
                            <button class="faq-question" type="button">Porque quando pesquiso meu bairro no site dos Correios, ele está diferente do cadastro da Prefeitura?</button>
                            <div class="faq-answer">
                                <p style="text-align: justify; font-size: 15px">Após a oficialização dos bairros da cidade, a Prefeitura iniciou um processo de atualização 
                                    dessa informação na base de dados
                                    do órgão municipal e, em seguida, iniciou os trâmites para solicitar que órgãos públicos, como os Correios, atualizassem essa informação.
                                </p>
                            </div>
                        </div>
                        <div class="faq-item">
                            <button class="faq-question" type="button">Porque o vizinho na frente da minha casa fica em outro bairro?</button>
                            <div class="faq-answer">
                                <p style="text-align: justify; font-size: 15px">As Ruas são utilizadas como limite de um Bairro e a representação é através do eixo, ou seja, 
                                    pelo meio da Rua, por este motivo pode ocorrer um lado da rua pertencer a um bairro e o outro lado da Rua outro Bairro.
                                </p>
                            </div>
                        </div>
                        <div class="faq-item">
                            <button class="faq-question" type="button">Qual a diferença de bairro, loteamento e área censitária?</button>
                            <div class="faq-answer">
                                <p style="text-align: justify; font-size: 15px">O Bairro é formado por um ou mais loteamento. A sua delimitação é dada a partir de estudos como
								os laços de pertencimento e a infraestrutura local: comércios, escolas, unidades de saúde, áreas verdes que visam atender as necessidades 
								mínimas dos moradores.
                                    <br />Loteamentos são glebas, porções de terras que são parceladas (divididas), seguindo regras estabelecidas pela legislação municipal 
                                    vigente à época da sua aprovação.
                                    <br />Áreas censitárias são Unidades Territoriais, para fins de Censo, em atendimento ao IBGE.
                                </p>
                            </div>
                        </div>

                    </div>          
                </div>
                <br />
                <div id="footer">
                    <div class="footerBairrosOficiais" style="display: flex; align-items: center; justify-content: center;">
                        <div class="row">
                            <div class="col-100">
                                <div class="row">
                                    <div class="col-100 socialDiv" style="display: flex; align-items: center; justify-content: space-around;">
                                        <img alt="" src="Includes/Imagens/2logo-psa-1-300x76.png" style="margin: 20px 0 40px 0;" />
                                        <div style="margin-left: 5px;">
                                            <a href="https://www.facebook.com/PrefeituradeSantoAndre/" target="_blank">
                                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgFacebook.png" class="imgLink" /></a>
                                            <a href="https://www.instagram.com/prefeituradesantoandre/" target="_blank">
                                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgInstagram.png" class="imgLink" /></a>
                                            <a href="https://www.youtube.com/user/stoandre1" target="_blank">
                                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgYoutube.png" class="imgLink" /></a>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-25" style="width:25%">
                                        <img src="Includes/Imagens/EnderecoDigital/imgPrefeitura.png" class="footerImg" />
                                        <br />
                                        <h3 class="TextoFooterBairrosOficiaisAzul">Prefeitura</h3>
                                        <h4 class="TextoFooterBairrosOficiaisBco">Praça Quarto Centenário, 01, Centro
                                            <br />
                                            CNPJ: 46.522.942/0001-30</h4>
                                    </div>
                                    <div class="col-25" style="width:25%">
                                        <img src="Includes/Imagens/EnderecoDigital/imgContato.png" class="footerImg" />
                                        <br />
                                        <h3 class="TextoFooterBairrosOficiaisAzul">Contato</h3>
                                        <h4 class="TextoFooterBairrosOficiaisBco">Central de Atendimento: 0800 019 19 44 ou 156 – 
                                        PABX: 4433-0111</h4>
                                    </div>
                                    <div class="col-25" style="width:25%">
                                        <img src="Includes/Imagens/EnderecoDigital/imgAtendimento.png" class="footerImg" />
                                        <br />
                                        <h3 class="TextoFooterBairrosOficiaisAzul">Atendimento</h3>
                                        <h4 class="TextoFooterBairrosOficiaisBco"><a href="https://web.santoandre.sp.gov.br/portal/servicos/1006/atendimento/"
                                            target="_parent" style="text-decoration: none; color: #fff; cursor: pointer;">Clique aqui</a> e acesse nossos canais e
                                                horários de atendimento</h4>
                                    </div>
                                    <div class="col-25" style="width:25%">
                                        <img src="Includes/Imagens/EnderecoDigital/imgNewsletter.png" class="footerImg" />
                                        <br />
                                        <h3 class="TextoFooterBairrosOficiaisAzul">Newsletter</h3>
                                        <h4 class="TextoFooterBairrosOficiaisBco"><a href="https://web.santoandre.sp.gov.br/portal/internautas/cadastrar/pf"
                                            target="_parent" style="text-decoration: none; color: #fff; cursor: pointer;">Inscreva-se</a> e receba regularmente 
                                        nossos informativos</h4>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="footerBairrosOficiaisTexto" style="background: #32ccfe; color: #184596;">
                            <div class="row">
                                <div class="col-100">
                                    © Copyright Prefeitura de Santo André. Todos os direitos reservados.
                                </div>
                            </div>
                        </div>
                </div>
            </div>
        </div>
    </form>
    <script>
        function ampliarImagem(element, ampliadaId, srcId) {
            // Obtém o caminho da imagem
            let caminhoImagem = element.src;

            // Define o caminho da imagem ampliada
            document.getElementById(srcId).src = caminhoImagem;

            // Exibe a imagem ampliada
            document.getElementById(ampliadaId).style.display = 'flex';

            // Aplica o desfoque ao restante da página
            document.querySelectorAll('.containerImg').forEach(container => {
                container.style.filter = 'blur(5px)';
            });
        }

        function fecharImagem(ampliadaId, event) {
            if (event) {
                event.stopPropagation();
            }

            // Esconde a imagem ampliada
            document.getElementById(ampliadaId).style.display = 'none';

            // Remove o desfoque da página
            document.querySelectorAll('.containerImg').forEach(container => {
                container.style.filter = 'none';
            });
        }

        document.querySelectorAll('.imagem-ampliada-Bairros-Oficiais img').forEach(img => {
            img.addEventListener('click', function(event) {
                event.stopPropagation();
                this.classList.toggle('zoomed');
            });
        });
    </script>

    <script>            
        document.addEventListener('DOMContentLoaded', function () {
        var faqItems = document.querySelectorAll('.faq-item');

        faqItems.forEach(function (item) {
            var question = item.querySelector('.faq-question');
            var answer = item.querySelector('.faq-answer');

            question.addEventListener('click', function () {
                var currentlyActive = document.querySelector('.faq-answer.activeVisible');
            
                if (currentlyActive && currentlyActive !== answer) {
                    currentlyActive.classList.remove('activeVisible');
                    currentlyActive.style.display = 'none';
                }
            
                if (answer.style.display === 'none' || !answer.style.display) {
                    answer.style.display = 'block';
                    answer.classList.add('activeVisible');
                } else {
                    answer.style.display = 'none';
                    answer.classList.remove('activeVisible');
                }
            });
        });
    });


    </script>
</body>
</html>
