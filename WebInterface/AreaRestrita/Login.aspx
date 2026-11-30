<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebInterface.AreaRestrita.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="../Includes/SweetAlert/sweetalert2.min.css"/>
    <script type="text/javascript" src="../Includes/SweetAlert/sweetalert2.min.js"></script>
    <script src="https://js.hcaptcha.com/1/api.js?hl=pt" async defer></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="login-page" >
 		    <br />
		     <br />
		     <br />
		     <br />
		     <br />
		     <br />
		     <br />
		     <br />
		     <br />
		     <br />
        <div class="row">
            <div class="col-100">
                <h1>Acesso Restrito</h1>
            </div>
            <div class="col-100" style="color:#fff;font-weight:bold;text-align:center;">
                <input type=text class="form-control input-underline input-lg" id="email_login" name="email_login" placeholder="E-mail"
			    style="border: solid thin #045127;width:303px;" required="required" TabIndex="1" onkeypress="javascript:return handleEnter(this, event);">
                <asp:TextBox ID="txtUsuario" runat="server" Visible="false"></asp:TextBox>
            </div>

            <div class="col-100" style="color:#fff;font-weight:bold;text-align:center;">
                <input type=password class="form-control input-underline input-lg" placeholder=Senha id="senha_login" name="senha_login" 
			    style="border: solid thin #045127;width:281px;" TabIndex="2" onkeypress="javascript:return handleEnter(this, event);" >
                <img id="myEye" src="../Includes/Icones/eyeno_icon.png" onclick="Ver()" />
  
                <asp:TextBox ID="txtSenha" runat="server" Visible="false"></asp:TextBox>
                <br />
                <br />
                <br />
                <div id="hcaptcha" class="h-captcha" data-size="normal" data-sitekey="cec80038-3948-4ba6-bdf8-df32efcef57e" TabIndex="3" onkeypress="javascript:return handleEnter(this, event);"></div>
            </div>
            <div class="col-100">
                <asp:Button ID="btnLogin" runat="server" CssClass="botao" BorderColor="#045127" Text="ENTRAR" OnClick="btnLogin_Click" TabIndex="4"/>
            </div>
		    <div class="col-100">
			    <asp:button id="btnEsqueci" runat="server" cssclass="botaoLink" text="Esqueci minha senha" causesvalidation="False"
                    onclick="btnEsqueci_Click" width="150px" TabIndex="5"/>  
		    </div>
        </div>

        <script>   
            // Função para ajustar o hCaptcha
            function adjustCaptcha() {
                var width = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth;

                // Verifica se a tela é menor que 600px
                var size = width < 600 ? 'compact' : 'normal';
        
                var captchaDiv = document.getElementById('hcaptcha');
                var passwordLogin = document.getElementById('senha_login');
                var emailLogin = document.getElementById('email_login');

                // Se o captcha já existe, remova-o e crie novamente
                if (captchaDiv) {
                    captchaDiv.innerHTML = '';  // Limpa o conteúdo
                    grecaptcha.render(captchaDiv, {
                        sitekey: 'cec80038-3948-4ba6-bdf8-df32efcef57e',  // Substitua com sua chave
                        size: size
                    });
                }

                 // Ajusta a largura dos campos de login e senha
                if (size === 'compact') {
                    // Se for "compact", ajusta os campos de login e senha
                    emailLogin.style.width = '230px';
                    passwordLogin.style.width = '230px';
                } else {
                    // Se for "normal", mantém o tamanho original
                    emailLogin.style.width = '303px';  // Tamanho original para email
                    passwordLogin.style.width = '281px';  // Tamanho original para senha
                }

            }

            // Chama a função ao carregar a página e sempre que a janela for redimensionada
            window.onload = adjustCaptcha;
            window.onresize = adjustCaptcha;

            function Ver() {
                var senha = document.getElementById("senha_login");
                var eye = document.getElementById("myEye");
                if (senha.type === "password") {
                    senha.type = "text";
                    eye.src = "../Includes/Icones/eye_icon.png";
	              } else {
                    senha.type = "password";
                    eye.src = "../Includes/Icones/eyeno_icon.png";
	              }
            }
        </script> 
    
    </div>
</form>
</asp:Content>
