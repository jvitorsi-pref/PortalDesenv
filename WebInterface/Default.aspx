<%@ Page Title="SIGA Pagina Inicial" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebInterface.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css?v=2.0" />
    <link rel="stylesheet" href="https://unpkg.com/swiper/swiper-bundle.min.css" />
    <script src="https://unpkg.com/swiper/swiper-bundle.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container">
    <div class="card">
        <div class="card-body">

                <div class="row">
                    <div class="col-33">
                        <div class="containerMapa">
                            <h2>Visualizador de Mapas</h2>
	                        <a href="https://sigamapa.santoandre.sp.gov.br/" title="Mapa Geral" target="_blank">
		                        <img src="Includes/Imagens/mapa_geral.jpg" class="imageMapa" alt="Visualizador de Mapas" />
	                        </a>
                          <div class="middleMapa">
                              <a href="https://sigamapa.santoandre.sp.gov.br/" title="Mapa Geral" target="_blank">
                                Clique aqui para navegar no mapa
                              </a>
                          </div>
                        </div>
                    </div>
                    <div class="col-33">
                        <div class="containerMapa">
                            <h2>Mapas Comparativos</h2>
	                        <a href="https://sigamapa.santoandre.sp.gov.br/indexComparativo.aspx" 
                                title="Mapa Comparativo" target="_blank">
		                        <img src="Includes/Imagens/mapa_comparativo.png" class="imageMapa" alt="Mapas Comparativos" />
	                        </a>
                          <div class="middleMapa">
                              <a href="https://sigamapa.santoandre.sp.gov.br/indexComparativo.aspx" 
                                  title="Mapa Comparativo" target="_blank">
                                    Clique aqui para navegar no mapa
                              </a>
                          </div>
                        </div>
                    </div>
                    <div class="col-33">
                        <div class="containerMapa">
                            <h2>Consulta Classificação Fiscal</h2>
                            <a href="https://sigamapa.santoandre.sp.gov.br//index.aspx?id=search_sql" title="Mapa Geral" target="_blank">
		                        <img src="Includes/Imagens/mapa_quadra_fiscal.jpg" class="imageMapa" alt="Consulta Classificação Fiscal" />
	                        </a>
                            <div class="middleMapa">
                                <a href="https://sigamapa.santoandre.sp.gov.br//index.aspx?id=search_sql" 
                                    title="Consulta Classificação Fiscal" target="_blank">
                                Clique aqui para navegar no mapa
                              </a>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="section-header-background">
                    <div class="container"> <h2 class="TituloPagInicialSiga">SIGA Setorial</h2>
                        <p class="Texto14Gray">Visite o SIGA com informações especificas e tenha uma experiência mais detalhada.</p>
                        <div class="siga-setorial-grid">

                            <a href="https://satrans.santoandre.sp.gov.br/portal/servicos/1009/itinerarios/" title="SATRANS" target="_blank" class="setorial-card card-satrans">
                                <img src="Includes/Imagens/setores/logo_siga_satrans.png" alt="Logo SIGA SATRANS" />
                            </a>

                            <a href="https://portais.santoandre.sp.gov.br/sigainvest/" title="SIGA Invest" target="_blank" class="setorial-card card-invest">
                                <img src="Includes/Imagens/setores/logo_siga_invest.png" alt="Logo SIGA Invest" />
                            </a>

                            <a href="https://siga.santoandre.sp.gov.br/EnderecoDigital" title="Endereço Digital" target="_blank" class="setorial-card card-digital">
                                <img src="Includes/Imagens/setores/logo_siga_endereco_digital.png" alt="Logo SIGA Endereço Digital" />
                            </a>

                            <a href="https://portais.santoandre.sp.gov.br/roteirobotanicoandreense/" title="Roteiro Botânico Andreense" target="_blank" class="setorial-card card-botanico">
                                <img src="Includes/Imagens/setores/logo_siga_roteiro_botanico.png" alt="Logo SIGA Roteiro Botânico" />
                            </a>

                            <a href="https://siga.santoandre.sp.gov.br/BairrosOficiais" title="Bairros Oficiais" target="_blank" class="setorial-card card-bairros">
                                <img src="Includes/Imagens/setores/logo_siga_bairros_oficiais.png" alt="Logo SIGA Bairros Oficiais" />
                            </a>

                            <a href="https://portais.santoandre.sp.gov.br/saude/mapa-das-unidades/" title="Siga Saúde" target="_blank" class="setorial-card card-saude">
                                <img src="Includes/Imagens/setores/logo_siga_saude.png" alt="Logo SIGA Saúde" />
                            </a>
                            
                            <%--<a href="https://siga.santoandre.sp.gov.br/" title="Siga Gov. Climática" target="_blank" class="setorial-card card-govclimatica">
                                <img src="Includes/Imagens/setores/logo_siga_gov_climatica.png" alt="Logo SIGA Gov. Climática" />
                            </a>--%>

                        </div>
                    </div>
                </div>

                <div class="row novidades-secao">
                <h2 class="TituloPagInicialSiga">Últimas novidades</h2>
                    <br />
                    <div class="col-100">

                        <div class="swiper news-carousel">
                            <div class="swiper-wrapper">

                                <asp:Repeater ID="repeaterNoticias" runat="server">
                                    <ItemTemplate>
                                        <div class="swiper-slide">
                                            <div class="news-card">
                                                <div class="news-card-image">
                                                    <img src='<%# Eval("URL_IMAGEM") %>' alt='<%# Eval("DSC_TITULO") %>' />
                                                </div>
                                                <div class="news-card-content">
                                                    <h3 class="news-card-title"><%# Eval("DSC_TITULO") %></h3>
                                                </div>
                                                <div class="news-card-footer">
                                                    <a href='Noticia.aspx?pID=<%# Eval("ID") %>' class="news-card-button">Saiba Mais</a>
                                                </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>

                            </div>
                            <div class="swiper-button-next"></div>
                            <div class="swiper-button-prev"></div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-100" style="text-align:center;">
                        <div class="row">
                            <div class="col-60">
                                <h2 style="color:#48a638;">Recursos e Documentação</h2>
                                <p class="Texto14Gray">Atalhos para links de apoio e suporte do Portal SIGA</p>
                                <br />
                                <div class="siga-ajuda-grid">
                                    <a href="https://siga.santoandre.sp.gov.br/Biblioteca" title="Biblioteca" class="ajuda-card">
                                        <h4 title="Biblioteca">Biblioteca</h4>
                                    </a>

                                    <a href="https://siga.santoandre.sp.gov.br/Glossario" title="Glossário" class="ajuda-card">
                                        <h4 title="Glossário">Glossário</h4>
                                    </a>

                                    <a href="https://siga.santoandre.sp.gov.br/Perguntas" title="Perguntas" class="ajuda-card">
                                        <h4 title="Perguntas">Perguntas</h4>
                                    </a>

                                    <a href="https://siga.santoandre.sp.gov.br/Tutorial" title="Tutorial" class="ajuda-card">
                                        <h4 title="Tutorial">Tutorial</h4>
                                    </a>
                                </div>
                            </div>
                            <div class="col-40">
                                <h2 style="color:#48a638;">Membro Oficial</h2>
                                <p class="Texto14Gray">Infraestrutura Nacional de Dados Espaciais - INDE</p>
                                <a href="https://inde.gov.br/" title="INDE" target="_blank">
		                            <img src="Includes/Imagens/INDE_Logo_271x103.png" class="imgINDE" style="background-color:white;" alt="" width="180px" />
	                            </a>
                                <p class="Texto14Gray">
                                    <a href='https://metadados.inde.gov.br/geonetwork/srv/por/catalog.search#/search?facet.q=category%2FSPPSantoAndre' target="_blank" 
                                        class="news-card-button">Metadados das camadas na INDE</a>
                                    <br /><br />
                                    <a href='https://visualizador.inde.gov.br/' target="_blank" 
                                        class="news-card-button">Visualizador de mapas da INDE</a>
                                </p>
                            </div>
                        </div>
                    </div>
                </div>

            <br /><br />
                
        </div>
    </div>
</div>

<div class="alert text-center cookiealert" role="alert">
    Usamos cookies em nosso site para fornecer uma experiência mais relevante 
     de navegação, lembrando suas preferências e visitas repetidas.
     <a href="PoliticaCookies.aspx" target="_blank">Leia mais</a>
    <button type="button" class="btn btn-primary btn-sm acceptcookies">
        Concordo
    </button>
</div>
<script src="Includes/cookies/cookiealert.js?v=2.0"></script>

<script type="text/javascript">
    var swiper = new Swiper('.news-carousel', {
        // Quantos slides aparecerão por vez
        slidesPerView: 1,
        // Espaço entre os slides
        spaceBetween: 30,
        // Habilita a navegação com as setas
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        },
        // Define quantos slides aparecerão para diferentes tamanhos de tela (responsivo)
        breakpoints: {
            // quando a tela for >= 640px
            640: {
                slidesPerView: 2,
            },
            // quando a tela for >= 768px
            768: {
                slidesPerView: 3,
            },
            // quando a tela for >= 1024px
            1024: {
                slidesPerView: 4,
            },
        }
    });
</script>
</asp:Content>
