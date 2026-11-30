<%@ Page Title="SIGA Termos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TermosUso.aspx.cs" Inherits="WebInterface.TermosUso" %>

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
                    <p class="Titulo">Termos de uso</p>
                    <p style='margin-left:50px; line-height:30px;'>O <b>Sistema de Informações Geográficas Andreense (SIGA) </b> disponibiliza dados abertos sob 
                     a licença <a href="https://opendatacommons.org/licenses/odbl/" target="_blank" style="color:blue">Open Data Commons Open 
                         Database License (ODbL)</a>, ou seja, o usuário tem o direito de copiar, distribuir, transmitir e adaptar os dados de 
                        forma livre, desde que atribua a fonte ao Sistema SIGA.
                    <br /><br />De acordo com a <a href="https://okfn.org/" target="_blank" style="color:blue">Open Knowledge 
                        Foundation</a>, dados abertos são dados que podem ser livremente acessados, utilizados, 
                        modificados e compartilhados por qualquer pessoa, estando sujeitos apenas a exigências que visem preservar sua 
                        proveniência e abertura (citação da fonte ou divulgação com a mesma licença).
                    <br /><br />A definição de dados abertos (do inglês Open Definition) estabelece um significado preciso de “aberto” no que diz respeito ao conhecimento,
                        promovendo duas importantes ideias:
                    <br />1) conhecimento é um bem-comum, ou seja, qualquer pessoa pode usar e participar de sua construção;
                    <br /> 2) informatizados ou não, os sistemas devem ser “interoperáveis”, o que significa ampliar ao máximo sua capacidade de se comunicar de forma 
                        transparente e de se conectar com outros sistemas.
                    <br /><br /><b>Em resumo:</b></p>
                    <p class="Subtitulo" style='line-height:30px; font-size:20px;'>"O conhecimento é aberto se qualquer pessoa está livre para acessá-lo, utilizá-lo, modificá-lo, e compartilhá‑lo — restrito, no máximo, 
                        a medidas que preservam a proveniência e abertura."</p>
                    <p style='text-align:right; font-size:12px;'>Fonte: https://ok.org.br/dados-abertos/</p>
                    <br />
                    <p style='margin-left:50px; line-height:30px;'>Para maiores informações, <a href="https://opendatacommons.org/licenses/odbl/1-0/" target="_blank" 
                        style="color:blue">CLIQUE AQUI</a>.</p>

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
