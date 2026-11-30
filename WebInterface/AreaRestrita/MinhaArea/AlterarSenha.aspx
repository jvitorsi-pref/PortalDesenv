<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AlterarSenha.aspx.cs" Inherits="WebInterface.AreaRestrita.MinhaArea.AlterarSenha" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <style>
        /* CSS para o validador de senha */
        .validado {
            color: green; /* Cor verde para validado */
            font-weight: bold;
        }
        .pendente {
            color: red; /* Cor vermelha para pendente */
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <div class="row">
        <div class="col-50" style="text-align:left;">
            <uc:BotaoVoltar ID="BotaoVoltar1" runat="server" Destino="~/AreaRestrita/MenuAreaDadosPessoais.aspx" Modo="redirect" />
        </div>
        <div class="col-50" style="text-align:right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>
    
    <div class="row" style="background-color:#f4f4f4;">
        <h2 Class="Titulo" style="text-align:center;"><br />Alterar Senha</h2>
        <h3 class="Subtitulo" style="text-align:center;">A alteração dessa senha também altera a 
            senha para <u>login do seu usuário</u> no QGIS e Geomedia</h3>

        <div class="row">
            <div class="col-16" style="text-align:left;font-weight:bold;">Senha atual:</div>
            <div class="col-83" style="text-align:left;">
                <input type=password class="form-control input-underline input-lg" placeholder="Digite a senha atual" 
                    id="senha_atual" name="senha_atual" style="border:solid thin #045127;width:200px;height:45px;">
                <i id="myEye1" class="fa-solid fa-eye" onclick="show1()" style="cursor:pointer; color: #045127;"></i>
                <asp:TextBox ID="txtSenhaAtual" runat="server" Visible="false"></asp:textbox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Senha nova:</div>
            <div class="col-83" style="text-align:left;">
                <input type=password class="form-control input-underline input-lg" placeholder="Digite a senha nova" 
                    id="senha_nova" name="senha_nova" style="border: solid thin #045127;width:200px;height:45px;" onkeyup="validarSenha()">
                <i id="myEye2" class="fa-solid fa-eye" onclick="show2()" style="cursor:pointer; color: #045127;"></i>
                <asp:TextBox ID="txtSenhaNova" runat="server" 
                    cssclass="caixa_texto_menor" Visible="false"></asp:textbox>
            </div>
            <div class="col-16" style="text-align:left;font-weight:bold;">Senha nova (repetir):</div>
            <div class="col-83" style="text-align:left;">
                <input type=password class="form-control input-underline input-lg" placeholder="Digite a senha nova" 
                    id="senha_repetir" name="senha_repetir" style="border: solid thin #045127;width:200px;height:45px;" >
                <i id="myEye3" class="fa-solid fa-eye" onclick="show3()" style="cursor:pointer; color: #045127;"></i>
                <asp:TextBox ID="txtRepetirSenha" runat="server" Visible="false"></asp:textbox>
            </div>
            <div class="col-100" style="text-align:left;color:#045127;">
                <b>Regras para Senha:</b><br />
                <span id="regra_tamanho"></span> No mínimo 08 e no máximo 20 caracteres<br />
                <span id="regra_maiuscula"></span> Pelo menos uma letra maiúscula<br />
                <span id="regra_minuscula"></span> Pelo menos uma letra minúscula<br />
                <span id="regra_numero"></span> Pelo menos um número<br />
                <span id="regra_especial"></span> Pelo menos um caractere especial (!#$%&*()[]{}?,.<>~^;:/\|+=-_), <b>exceto @</b>
            </div>
        </div>
        <div class="col-100" style="text-align:center;">
            <asp:button id="btnGravar" runat="server" cssclass="botao" text="Alterar" Width="100px"
            causesvalidation="False" onclick="btnGravar_Click" />
        </div>
    </div>

    <script>                        
	function show1() {
	    var senha = document.getElementById("senha_atual");
        var eye = document.getElementById("myEye1");
        if (senha.type === "password") {
            senha.type = "text";
            // Troca o ícone de olho (fa-eye) para olho cortado (fa-eye-slash)
            eye.classList.remove("fa-eye");
            eye.classList.add("fa-eye-slash");
        } else {
            senha.type = "password";
            // Troca o ícone de volta
            eye.classList.remove("fa-eye-slash");
            eye.classList.add("fa-eye");
        }
	}
	function show2() {
	    var senha = document.getElementById("senha_nova");
        var eye = document.getElementById("myEye2");
        if (senha.type === "password") {
            senha.type = "text";
            // Troca o ícone de olho (fa-eye) para olho cortado (fa-eye-slash)
            eye.classList.remove("fa-eye");
            eye.classList.add("fa-eye-slash");
        } else {
            senha.type = "password";
            // Troca o ícone de volta
            eye.classList.remove("fa-eye-slash");
            eye.classList.add("fa-eye");
        }
	}
	function show3() {
	    var senha = document.getElementById("senha_repetir");
        var eye = document.getElementById("myEye3");
        if (senha.type === "password") {
            senha.type = "text";
            // Troca o ícone de olho (fa-eye) para olho cortado (fa-eye-slash)
            eye.classList.remove("fa-eye");
            eye.classList.add("fa-eye-slash");
        } else {
            senha.type = "password";
            // Troca o ícone de volta
            eye.classList.remove("fa-eye-slash");
            eye.classList.add("fa-eye");
        }
	}
    /**
     * Função para atualizar o status de uma regra
     * @param {string} idElemento - ID do span da regra (e.g., 'regra_tamanho')
     * @param {boolean} atende - true se a regra for atendida, false caso contrário
     */
    function atualizarRegra(idElemento, atende) {
        const elemento = document.getElementById(idElemento);
        if (!elemento) return;

        if (atende) {
            elemento.innerHTML = '&#10003;'; // Checkmark
            elemento.className = 'validado';
        } else {
            elemento.innerHTML = '&#10007;'; // X mark
            elemento.className = 'pendente';
        }
    }

    /**
     * Executa as validações da senha em tempo real e atualiza o display
     */
    function validarSenha() {
        const senha = document.getElementById("senha_nova").value;

        // --- Validações de Regras Individuais ---
    
        // 1. Tamanho (8 a 20 caracteres)
        const atendeTamanho = senha.length >= 8 && senha.length <= 20;
        atualizarRegra('regra_tamanho', atendeTamanho);

        // 2. Letra Maiúscula
        const atendeMaiuscula = /[A-Z]/.test(senha);
        atualizarRegra('regra_maiuscula', atendeMaiuscula);

        // 3. Letra Minúscula
        const atendeMinuscula = /[a-z]/.test(senha);
        atualizarRegra('regra_minuscula', atendeMinuscula);

        // 4. Número
        const atendeNumero = /[0-9]/.test(senha);
        atualizarRegra('regra_numero', atendeNumero);

        // 5. Caractere Especial (Novo Cálculo)
    
        // Regex para checar se HÁ pelo menos um dos caracteres especiais PERMITIDOS:
        // !#$%&*()[]{}?,.<>~^;:/\|+=-_
        // OBS: Alguns caracteres são reservados em regex e precisam ser escapados com '\' (como [, ], {, }, ?, ., <, >, |, +, = , -, * )
        const regexEspecialPermitido = /[!#$%&*()\[\]{}?,.<>~^;:/\\|+=/_\-]/;
    
        const possuiEspecialPermitido = regexEspecialPermitido.test(senha);
        const naoPossuiArroba = !senha.includes('@'); // Verifica se NÃO contém o caractere '@'
    
        // A regra é atendida SE: (Possui Especial Permitido) E (NÃO possui @)
        const atendeEspecial = possuiEspecialPermitido && naoPossuiArroba;
    
        // Para o feedback visual, se houver '@', o feedback deve ser vermelho,
        // mesmo que o usuário tenha digitado um caractere permitido.
        // E a descrição da regra na tela deve ser alterada para:
        // Pelo menos um caractere especial (!#$%&*., etc.)
    
        // Se a senha contém '@', exibe o X e cor vermelha.
        // Se não contém '@', mas não tem caractere especial, exibe o X e cor vermelha.
        // Se atende ambos (tem especial permitido E não tem @), exibe o Check e cor verde.
        atualizarRegra('regra_especial', atendeEspecial);

    }

    // Inicializa o estado das regras quando a página carrega
    window.onload = function() {
        // Para garantir que as regras fiquem com o 'X' (pendente) ao carregar a página
        atualizarRegra('regra_tamanho', false);
        atualizarRegra('regra_maiuscula', false);
        atualizarRegra('regra_minuscula', false);
        atualizarRegra('regra_numero', false);
        atualizarRegra('regra_especial', false);
    };
    </script>
</form>
</asp:Content>