<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Waze.aspx.cs" Inherits="WebInterface.AreaRestrita.MapaSiga.Waze" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    <div class="row" style="background-color:#f4f4f4;">
            <div class="col-100" style="text-align:left;font-weight:bold;">
                <iframe src="https://embed.waze.com/iframe?zoom=16&lat=-23.656098&lon=-46.530460&ct=livemap" 
                    style="border:none;width:100%;min-height:700px;" allowfullscreen></iframe>
        </div>
    </div>

</form>
</asp:Content>
