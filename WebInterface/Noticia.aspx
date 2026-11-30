<%@ Page Title="SIGA Noticia" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Noticia.aspx.cs" Inherits="WebInterface.Noticia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />
    <script src="Includes/JavaScripts/jquery.min.js" type="text/javascript"></script>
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
          <div class="col-75">
              <asp:Label ID="lblNoticia" runat="server"></asp:Label>
          </div>
          <div class="col-25">
            <h4 style="color:#045127">Últimas atualizações</h4>
              <asp:Label ID="lblUltimasNoticias" runat="server"></asp:Label>
              <asp:TextBox ID="txtID" runat="server" Visible="false"></asp:TextBox>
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
<script src="Includes/cookies/cookiealert.js" type="text/javascript"></script>

</asp:Content>
