<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BotaoVoltar.ascx.cs" Inherits="WebInterface.AreaRestrita.Controles.BotaoVoltar" %>

<asp:LinkButton ID="btnVoltar" runat="server" CssClass="botaoVoltar" OnCommand="btnVoltar_Command">
    <i class="fa-solid fa-rotate-left"></i> Voltar
    <%--<i class="fa-solid fa-left-long"></i> Voltar--%>
</asp:LinkButton>