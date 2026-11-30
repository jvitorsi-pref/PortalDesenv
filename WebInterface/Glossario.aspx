<%@ Page Title="SIGA Glossario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Glossario.aspx.cs" Inherits="WebInterface.Glossario" %>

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
                <p class="Titulo">Glossário</p>
                <asp:Label ID="lblGlossario" runat="server"></asp:Label>
            </div>
    
            <div style="text-align:right;font-weight:bold;font-size:12px;">Fonte: http://geoeduc.com</div><br />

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
