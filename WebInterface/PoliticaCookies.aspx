<%@ Page Title="SIGA Politicas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PoliticaCookies.aspx.cs" Inherits="WebInterface.PoliticaCookies" %>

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

        <div class="row" onload="Carregar();">
            <div class="col-100">
                <p class="Titulo">Sobre a nossa política de cookies</p>
                <p style='margin-left:50px; line-height:30px;'>Esta Política de Cookies explica o que são cookies e como os usamos, os tipos de cookies que usamos, ou seja, 
                    as informações que coletamos usando cookies e como essas informações são usadas e como controlar as preferências de cookies.
                <br />Você pode, a qualquer momento, alterar ou retirar seu consentimento da Declaração de Cookie em nosso site
                <br />Seu consentimento se aplica aos seguintes domínios: 
                    <a href="https://siga.santoandre.sp.gov.br/" target="_blank" style="color:blue">https://siga.santoandre.sp.gov.br</a></p>

                <p class="Titulo">O que são cookies?</p>
                <p style='margin-left:50px; line-height:30px;'>Cookies são pequenos arquivos de texto usados ​​para armazenar pequenas informações. Eles são armazenados em 
                    seu dispositivo quando o site é carregado em seu navegador. Esses cookies nos ajudam a fazer o site funcionar corretamente, torná-lo 
                    mais seguro, fornecer uma melhor experiência do usuário e entender como o site funciona e analisar o que funciona e onde precisa ser 
                    melhorado.
                    <br />Como usamos cookies?
                    <br />Como a maioria dos serviços online, nosso site usa cookies primários e de terceiros para diversos fins. Os 
                    cookies primários são principalmente necessários para o funcionamento correto do site e não coletam nenhum de seus dados de identificação 
                    pessoal.
                    <br />Os cookies de terceiros usados ​​em nosso site são principalmente para entender como o site funciona, como você 
                    interage com nosso site, mantendo nossos serviços seguros, fornecendo anúncios que são relevantes para você e, em suma, proporcionando-lhe
                    um usuário melhor e melhor experiência e ajudar a agilizar suas futuras interações com nosso site.</p>
                <p class="Titulo">Que tipos de cookies usamos?</p>
                <p style='margin-left:50px; line-height:30px;'><b>Essencial: </b>Alguns cookies são essenciais para que você possa experimentar todas as funcionalidades do nosso 
                    site. Eles nos permitem manter as sessões do usuário e prevenir quaisquer ameaças à segurança. Eles não coletam ou armazenam nenhuma 
                    informação pessoal. Por exemplo, esses cookies permitem que você faça login em sua conta, adicione produtos à sua cesta e finalize a 
                    compra com segurança.
                    <br /><b>Estatísticas: </b>Esses cookies armazenam informações como o número de visitantes do site, o número de 
                    visitantes únicos, quais páginas do site foram visitadas, a origem da visita, etc. Esses dados nos ajudam a compreender e analisar 
                    o desempenho do site e onde precisa de melhorias.
                    <br /><b>Funcional: </b>Estes são os cookies que auxiliam certas funcionalidades não essenciais em nosso site. Essas 
                    funcionalidades incluem a incorporação de conteúdo como vídeos ou o compartilhamento de conteúdo do site em plataformas de mídia social.
                    <br /><b>Preferências: </b>Esses cookies nos ajudam a armazenar suas configurações e preferências de navegação, como 
                    preferências de idioma, para que você tenha uma experiência melhor e eficiente em futuras visitas ao site.</p>

                <p class="Titulo">Como posso controlar as preferências de cookies?</p>
                <p style='margin-left:50px; line-height:30px;'>Caso decida alterar suas preferências posteriormente durante a sessão de navegação, você pode clicar na 
                    guia “Política de Privacidade e Cookies” em sua tela. Isso exibirá o aviso de consentimento novamente, permitindo que você 
                    altere suas preferências ou retire totalmente o seu consentimento.
                    <br />Além disso, diferentes navegadores fornecem métodos diferentes para bloquear e excluir cookies usados ​​
                    por sites. Você pode alterar as configurações do seu navegador para bloquear/excluir os cookies. Para saber mais sobre 
                    como gerenciar e excluir cookies, visite <a href="http://wikipedia.org/" target="_blank" style="color:blue">wikipedia.org</a> e 
                    <a href="http://www.allaboutcookies.org/" target="_blank" style="color:blue"> www.allaboutcookies.org</a>.</p>

                <p class="Titulo">Visão Geral de Privacidade</p>
                <p style='margin-left:50px; line-height:30px;'>Este site usa cookies para melhorar sua experiência enquanto você navega pelo site. Destes, os cookies que 
                    são categorizados como necessários são armazenados no seu navegador, pois são essenciais para o funcionamento das funcionalidades 
                    básicas do site. Também usamos cookies de terceiros que nos ajudam a analisar e entender como você usa este site. Esses cookies 
                    serão armazenados em seu navegador apenas com o seu consentimento. Você também tem a opção de cancelar esses cookies. Mas desativar 
                    alguns desses cookies pode afetar sua experiência de navegação.</p>
                
                <p class="Titulo">Necessário - <u>Sempre ativado</u></p>
                <p style='margin-left:50px; line-height:30px;'>
                    Os cookies necessários são absolutamente essenciais para o funcionamento adequado do site. 
                        Esta categoria inclui apenas cookies que garantem funcionalidades básicas e recursos de segurança do site. 
                        Esses cookies não armazenam nenhuma informação pessoal.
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
