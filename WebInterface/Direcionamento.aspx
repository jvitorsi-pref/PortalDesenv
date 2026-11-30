<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Direcionamento.aspx.cs" Inherits="WebInterface.Direcionamento" %>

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
        <div class="header">
            <div class="headerleft">
                <img id="imgLogo" runat="server" src="https://siga.santoandre.sp.gov.br/Includes/Imagens/Logo_Siga_Nome_540x86.png" alt="" />
            </div>
            <div class="headerright">
                <img src="https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPsa.png" alt="" style="float:right;"/>
            </div>
        </div>
        <hr />
        <div>
		    <div class="row" style="color:#045127;font-size:18px;font-weight:bold;width:90%">
			    <br />
			    <div class="col-100">
			    Caro usuário,
			    </div>
			    <div class="col-100" style="margin-left:100px;">
				    <br />
				    Comunicamos que esta plataforma (e-geo) foi substituída.
			    </div>
			    <div class="col-100" style="margin-left:100px;">
				    <br />
				    Com grande satisfação, informamos que os dados georreferenciados de Santo André 
				    estão disponíveis em um Portal modernizado.
			    </div>
			    <div class="col-100" style="margin-left:100px;">
				    <br />
				    Acesse o novo Portal SIGA: 
				    <a href="https://siga.santoandre.sp.gov.br/" target="_blank" 
				    style="font-size:18px;font-weight:bold;color:blue;text-decoration:underline;">
				    https://siga.santoandre.sp.gov.br</a>
			    </div>
			    <div class="col-100" style="margin-left:100px;">
				    <br /><br /><br />
				    Atenciosamente,
			    </div>
			    <div class="col-100" style="margin-left:200px;">
					    <br />
					    Equipe SIGA
			    </div>
			    <div class="col-100" style="margin-left:200px;color:black;">
					    Gerência de Geoinformação
					    <br />
					    Secretaria de Inovação e Tecnologia
					    <br />
					    Prefeitura Municipal de Santo André - SP
			    <br /><br /><br />
			    </div>
		    </div>
        </div>
    </form>
</body>
</html>
