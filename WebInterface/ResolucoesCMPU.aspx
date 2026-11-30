<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResolucoesCMPU.aspx.cs" Inherits="WebInterface.ResolucoesCMPU" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SIGA - Sistema de Informações Geográficas Andreense - Prefeitura de Santo André</title>
	<meta name="google-site-verification" content="mXmiiXQzaateFn4QjeMJUbDcAJyh7rUB8VuVRZ_V9iY" />
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
	<meta name="viewport" content="width=device-width, initial-scale=1.0"/>
	<meta name="description" content="Acesse o SIGA - o sistema de informações geográficas de Santo André."/>
    <meta name="robots" content="index, follow"/>
	<meta content="SIGA,mapas" name="keywords"/>

	<link rel="icon" href="https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGACompartilha.png" />
	<meta property="og:title" content="SIGA" />
	<meta property="og:type" content="website" />
	<meta property="og:url" content="https://siga.santoandre.sp.gov.br" />
	<meta property="og:image" itemprop="image" content="https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGACompartilha.png" />
	<meta property="og:description" content="Sistema de Informações Geográficas Andreense" />
    	
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css"/>
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>

    <script type="text/javascript">
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault(); // Impede a abertura do menu de contexto
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="row" style="background-color:#f4f4f4;" id="divMapa" runat="server">
                <div class="col-100" style="text-align:left;font-weight:bold;">
                    <asp:Label ID="lblFrame" runat="server"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
