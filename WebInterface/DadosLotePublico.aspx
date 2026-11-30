<%@ Page Title="SIGA Dados Lote" Language="C#" AutoEventWireup="true" CodeBehind="DadosLotePublico.aspx.cs" Inherits="WebInterface.DadosLotePublico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1"/>
    <title>SIGA</title>
    <link rel="shortcut icon" href="Includes/Imagens/EnderecoDigital/brasaoPSA.ico" />
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>
    <script>
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault(); // Impede a abertura do menu de contexto
        });
    </script>
    <style>
        .linha-clara {
            background-color: #fff;
        }
        .linha-escura {
            background-color: #f4f4f4;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">
            <div class="headerleft">
                <img id="imgLogo" runat="server" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="" />
            </div>
            <div class="headerright">
                <img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPsa.png" alt="" style="float:right;"/>
            </div>
        </div>

        <div>
            <div class="row" style="background-color:#f4f4f4;">
                <p class="Titulo" style="text-align:center;"><br />Dados do Lote<br />
                <asp:Label CssClass="SubSubtituloPreto" style="font-size: large;" ID="lblSQL" runat="server" Text="00.000.000" 
                        visible="true"></asp:Label></p>
                        <asp:TextBox runat="server" Id="txtSetor" Visible="false"/>
                        <asp:TextBox runat="server" Id="txtQuadra" Visible="false"/>
                        <asp:TextBox runat="server" Id="txtLote" Visible="false"/>
                    <div class="row">

                        <asp:Repeater ID="Repeater1" runat="server">
                            <ItemTemplate>
                                <div class="col-100 <%# Container.ItemIndex % 2 == 0 ? "linha-clara" : "linha-escura" %>" style="padding:0;">
                                    <div class="col-33 SubSubtituloPretoBold" style="padding: 5px"><%# Eval("TITULO") %>:&nbsp;</div>
                                    <div class="col-66 SubSubtituloPreto" style="padding: 5px"><%# Eval("VALOR") %></div>
                                </div>
                                <br />
                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
            </div>
            <br />
            <div class="row">
                    <div class="col-100 Texto10Vermelho" style="font-size:12px;">
                        <b>(1)</b> Lei 10.191/19 - Anexo II<br />
                        <b>(2)</b> Lei 9.924/16 Art.43 Parágrafo 7<br />
                        <b>(3)</b> Lei 9.924/16 Art.81 Parágrafo 1
						<%--<b>(4)</b> Lei 9.924/16 – Anexo III e V--%>
                    </div>
            </div>
            <div class="row" style="background-color:#f4f4f4;">
                <p class="Titulo" style="text-align:center;"><br />Interferências ou Restrições<br /></p>

                <asp:Repeater ID="Repeater2" runat="server">
                    <ItemTemplate>
                        <div class="col-100 <%# Container.ItemIndex % 2 == 0 ? "linha-clara" : "linha-escura" %>" style="padding:0;">
                            <div class="col-33 SubSubtituloPretoBold" style="padding: 5px"><%# Eval("TITULO") %>:&nbsp;</div>
                            <div class="col-66 SubSubtituloPreto" style="padding: 5px"><%# Eval("VALOR") %></div>
                        </div>
                        <br />
                    </ItemTemplate>
                </asp:Repeater>

            </div>
            <br />
            <br />

        </div>

    </form>
</body>
</html>