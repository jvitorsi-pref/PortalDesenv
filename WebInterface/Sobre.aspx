<%@ Page Title="SIGA Sobre" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Sobre.aspx.cs" Inherits="WebInterface.Sobre" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js">
    <script src="Includes/JavaScripts/jquery.min.js"></script>
    <script>
        jQuery(function(){
            jQuery('.showSingle').click(function(){
               var target = $(this).attr('target');
                $('#div'+target).toggle('.hide');
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="container">
    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class="col-100">
                    <p class="Titulo">Sobre</p>
                    <!--<p style='margin-left:50px; line-height:30px;'>O <b>SIGA – Sistema de Informações Geográficas Andreense</b> é uma plataforma de consulta e difusão de diversas informações e 
                        serviços relativos ao município de Santo André. Além disso, se mostra também como uma importante ferramenta de planejamento 
                        e gestão, que tem a função de integrar diversos dados, espaciais ou não, em um único sistema. Isso permite combinar 
                        informações de diferentes fontes e tipos, provenientes de diversos bancos de dados, que servem de subsídio para pesquisas, 
                        planejamento e tomadas de decisões nos diversos setores da administração municipal.</p>
                    <p style='margin-left:50px; line-height:30px;'>Todo o sistema foi baseado na utilização de softwares livres, interfaces amigáveis e dados abertos. Isso possibilita que, 
                        tanto a Prefeitura de Santo André quanto os munícipes, tenham acesso às informações municipais com a utilização de softwares 
                        com tecnologia atualizada e sem custos financeiros, visando à democratização do acesso à informação, atendendo à Lei 
                        nº 12.527/2011, conhecida como Lei de Acesso à Informação – LAI.</p>
                    <p style='margin-left:50px; line-height:30px;'>O SIGA foi desenvolvido por servidores da Prefeitura de Santo André e conta com a colaboração das diversas secretarias e 
                        autarquias municipais que compõem o Grupo Gestor da Informação – GGI, sob a coordenação do Departamento de Desenvolvimento 
                        e Projetos Urbanos da Unidade de Planejamento e Assuntos Estratégicos.</p>
                    <p style='margin-left:50px; line-height:30px;'>Para a construção do sistema, contamos também com o apoio de alguns parceiros:<br />
                	    &#10004; <a href="https://www.ufabc.edu.br/" target="_blank" style="color:blue">UFABC – Universidade Federal do ABC</a><br />
                	    &#10004; <a href="https://datageo.ambiente.sp.gov.br/" target="_blank" style="color:blue">Sistema Ambiental Paulista – Datageo</a><br />
                        &#10004; <a href="http://geosampa.prefeitura.sp.gov.br/PaginasPublicas/_SBC.aspx" target="_blank" style="color:blue">Mapa Digital da Cidade de São Paulo – Geosampa</a><br />
                	    &#10004; <a href="https://portal.prodam.sp.gov.br/" target="_blank" style="color:blue">PRODAM – Empresa de Tecnologia da Informação e Comunicação do Município de São Paulo</a>
                   <br /><br />
                    <b>Aos quais agradecemos imensamente.</b></p>
                    <p style='margin-left:50px; line-height:30px;'>A plataforma entrou no ar em fase experimental em 18 de dezembro de 2019, apenas para os servidores municipais através da
                        Intranet da Prefeitura de Santo André, e em 27 de maio de 2021 na internet para acesso público em geral. </p>
                    <p style='margin-left:50px; line-height:30px;'>O SIGA estará sempre em constante atualização e crescimento, com a inclusão de novas ferramentas e informações.</p>
                -->
                    <p style='margin-left:25px; line-height:30px;'>O <b>Sistema de Informações Geográficas Andreense (SIGA)</b> é a plataforma oficial de dados 
                        geoespaciais do município de Santo André. Desenvolvido e gerenciado através da Gerência de 
                        Geoinformação, o SIGA integra e disponibiliza informações essenciais para a gestão pública, planejamento urbano e acesso da população 
                        aos dados municipais, promovendo transparência e inovação.
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>Criado e codificado por servidores de carreira da Prefeitura de Santo André, o SIGA foi 
                        desenvolvido majoritariamente com soluções próprias, contando apenas com a utilização de tecnologias livres, como o OpenLayers 
                        (para visualização de mapas) e o GeoServer (para disponibilização de dados geoespaciais), como complementos. Essa abordagem combina 
                        inovação interna com ferramentas abertas, assegurando o acesso gratuito e atualizado às informações municipais, em conformidade 
                        com a Lei nº 12.527/2011 – Lei de Acesso à Informação (LAI).
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>O <b>SIGA</b> integra dados espaciais e não espaciais em um único ambiente, permitindo a 
                        combinação de informações provenientes de diferentes fontes e bancos de dados. Essa integração serve de base para pesquisas, 
                        planejamentos e tomadas de decisão em diversas áreas da administração pública.
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>Durante a fase inicial de desenvolvimento do SIGA, contamos com o importante apoio de parceiros 
                        que contribuíram com conhecimentos, tecnologias e referências fundamentais para a estruturação do sistema:
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>
                	    &#10004; <a href="https://www.ufabc.edu.br/" target="_blank" style="color:blue">UFABC – Universidade Federal do ABC</a><br />
                	    &#10004; <a href="https://datageo.ambiente.sp.gov.br/" target="_blank" style="color:blue">Sistema Ambiental Paulista – Datageo</a><br />
                        &#10004; <a href="http://geosampa.prefeitura.sp.gov.br/PaginasPublicas/_SBC.aspx" target="_blank" style="color:blue">Mapa Digital da Cidade de São Paulo – Geosampa</a><br />
                	    &#10004; <a href="https://portal.prodam.sp.gov.br/" target="_blank" style="color:blue">PRODAM – Empresa de Tecnologia da Informação e Comunicação do Município de São Paulo</a>
                   <br /><br />
                    <b>A todos os parceiros, registramos nosso sincero agradecimento pela colaboração nesse momento decisivo.</b></p>
                    <p style='margin-left:25px; line-height:30px;'>O SIGA e o Grupo Gestor da Informação (GGI) foram reestruturados por meio do Decreto nº 18.406, 
                        de 14 de abril de 2025, que define suas atribuições, estrutura e funcionamento. O Grupo Gestor da Informação Georreferenciada (GGI), 
                        coordenado pela Gerência de Geoinformação da Secretaria de Inovação e Tecnologia, é composto por dois núcleos: o Núcleo de Informação 
                        e Tecnologia, responsável pela padronização, integração e atualização tecnológica dos dados geoespaciais, e o Núcleo Setorial, 
                        formado por representantes das secretarias e autarquias municipais, encarregado da coleta, validação e atualização das informações 
                        específicas de cada área. Atuando de forma integrada, o GGI apoia a manutenção, atualização e ampliação contínua da plataforma SIGA, 
                        assegurando a qualidade, confiabilidade e expansão permanente dos dados municipais.
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>A plataforma entrou no ar em fase experimental em 18 de dezembro de 2019, inicialmente 
                        disponível apenas para servidores municipais via Intranet. Em 27 de maio de 2021, foi aberta ao acesso público pela internet.
                    </p>
                    <p style='margin-left:25px; line-height:30px;'>Atualmente, o SIGA segue em constante evolução, com a inclusão permanente de novas 
                        ferramentas e informações, reafirmando o compromisso da Prefeitura de Santo André com a modernização da gestão pública e a 
                        democratização do acesso à informação.
                    </p>
                </div>
            </div>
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
<script src="Includes/cookies/cookiealert.js"></script>

</asp:Content>