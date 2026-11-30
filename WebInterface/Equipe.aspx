<%@ Page Title="SIGA Equipe" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Equipe.aspx.cs" Inherits="WebInterface.Equipe" %>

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
                    <p class="Titulo">Equipe SIGA</p>
                    <p style='margin-left:100px'>
                        Andreia Cristina dos Santos Gusmão
                        <br />Augusto Mota dos Santos
                        <br />Daniel Vicente Batista
                        <br />Daniela Rosas
                        <br />Eleandro Silva de Almeida
                        <br />Fernanda Paganelli Toller França
                        <br />João Vitor de Oliveira Silva
                    </p>
                
                    <p class="Titulo">Colaboradores</p>

                    <p class="Subtitulo"></p>
                    <p style='margin-left:100px'>
                        Aguinaldo Gonçalves - Arquiteto (2018-2020)
                        <br />Amanda Santos Silva - Estagiária Planejamento (2019-2019)
                        <br />Ana Julia Domingues das Neves Brandão - Arquiteta (2019-2021)
                        <br />Bianca Nogueira de Sousa - Estagiária Planejamento (2020-2021)
                        <br />Brenno de Callis - Estagiário Tecnologia (2023-2023)
                        <br />Cintia Pessolato Efraim - Arquiteta (2018-2024)
                        <br />Cristina Pegurer - Arquiteta (2019-2022)
                        <br />Douglas Silva Alencar - Estagiário Tecnologia (2022-2023)
					    <br />Fernanda Donegá Martins - Estagiária Planejamento (2021-2023)
                        <br />Gabriel Pereira de Souza - Estagiário Tecnologia (2026-2026)
                        <br />Giácomo Botaro Borges - Geógrafo (2019-2024)
                        <br />Giulia Caroline Claro - Estagiária Tecnologia (2025-2025)
                        <br />Giulia Rodrigues da Silva - Estagiária Arquitetura (2023-2024)
                        <br />João Paulo Ladeia Santana - Estagiário Tecnologia (2024-2024)
                        <br />José Gonçalves Ramalho Júnior - Analista de Sistema (2019-2022)
                        <br />Leandro Marinho - Estagiário Tecnologia (2022-2022)
                        <br />Leonardo Dias dos Santos - Estagiário Tecnologia (2024 - 2026)
                        <br />Melyssa Vitória da Silva Moya - Estagiária Tecnologia (2023-2024)
                        <br />Nicolas Svaiger Santos - Estagiário Tecnologia (2022-2024)
                        <br />Rafael Cruz de Góes - Arquiteto (2018-2024)
                        <br />Rafael Gamba Ramos - Estagiário Tecnologia (2024-2024)
                        <br />Vanessa de Matos - Analista de BI (2021-2024)
                        <br />Walmir Antunes da Silva - Analista de Sistema (2019-2022)
                        <br />Yuri Furtado de Almeida - Estagiário Tecnologia (2021-2021)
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
