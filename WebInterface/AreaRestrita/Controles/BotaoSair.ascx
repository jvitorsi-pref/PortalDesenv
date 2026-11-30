<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BotaoSair.ascx.cs" Inherits="WebInterface.AreaRestrita.Controles.BotaoSair" %>

<asp:Label ID="lblUsuario" runat="server" Text="lblUsuario" CssClass="Texto14VerdeClaro"
                Font-Names="Verdana" Font-Bold="True"></asp:Label>
            &nbsp;
<asp:LinkButton ID="btnSair" runat="server" CssClass="botaoSair" OnClick="btnSair_Click">
    <i class="fa-solid fa-arrow-right-from-bracket"></i> Sair
    <%--<i class="fa-solid fa-right-from-bracket"></i> Sair--%>
    <%--<i class="fa-solid fa-person-hiking"></i> Sair--%>
</asp:LinkButton>