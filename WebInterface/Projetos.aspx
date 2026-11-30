<%@ Page Title="SIGA Projetos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projetos.aspx.cs" Inherits="WebInterface.Projetos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />
    <script src="Includes/JavaScripts/jquery.min.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="container">
    <div class="card">
        <div class="card-body">
        <div class="row">
            <div class="col-100">
                <asp:Label CssClass="Titulo" runat="server">Estudos/Parcerias</asp:Label>
                <br />
                <asp:TextBox ID="txtProjeto" runat="server" Visible="false"></asp:TextBox>
                <br />
                <br />
                <asp:Label ID="lblProjeto" runat="server"></asp:Label>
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
