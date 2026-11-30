<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SobreProjetos.aspx.cs" Inherits="WebInterface.SobreProjetos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js">
    <script src="Includes/JavaScripts/jquery.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="container">
    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class="col-100">
                    <p class="Titulo">Sobre Projetos</p>
                    <p style='margin-left:50px'>O <b>SIGA – Sistema de Informações Geográficas Andreense</b> é portal de geoinformação da Prefeitura de Santo André
                        e atráves dele vários estudos e projetos são desenvolvidos pelos funcionários da prefeitura e também pelas áreas acadêmicas.</p>
                    
                    <p style='margin-left:50px'>
                        Queremos divulgar os projetos relacionados ao SIGA, são projetos de atualização de informações/dados georreferenciados, de 
                        estudos para o planejamento da nossa cidade, de interface com o geoprocessamento e trabalhos acadêmicos.
                    </p>

                    <p style='margin-left:50px'>Os trabalho de conclusão de curso, monografia, tese, estudo de caso ou projeto utilizando nossos
                        dados seja divulgado no nosso Portal SIGA! Queremos que você também faça parte da equipe!
                    </p>
                    
                    <p style='margin-left:50px'>Para ter seu trabalho aqui, envie um e-mail para siga@santoandre.sp.gov.br com seu trabalho em PDF e os dados que
                        deseja que apareça aqui como: nome, profissão, 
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
