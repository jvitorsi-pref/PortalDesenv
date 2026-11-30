﻿<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnderecoDigital.aspx.cs" Inherits="WebInterface.EnderecoDigital" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Endereço Digital - SIGA - Sistema de Informações Geográficas Andreense - Prefeitura de Santo André</title>
    <meta name="google-site-verification" content="mXmiiXQzaateFn4QjeMJUbDcAJyh7rUB8VuVRZ_V9iY" />
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="description" content="Acesse o SIGA - o sistema de informações geográficas de Santo André." />
    <meta name="robots" content="index, follow" />
    <meta content="SIGA,mapas" name="keywords" />


    <script type="text/javascript" src="Includes/JavaScripts/mascara.js"></script>
    <script type="text/javascript" src="Includes/JavaScripts/Loading.js"></script>

    <!-- Sweet Alert -->
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.all.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/SweetAlert/sweetalert2.all.min.js") %>'></script>
    <link rel="stylesheet" href="Includes/JavaScripts/font-awesome.min.css" />
    <link rel="stylesheet" href="Includes/SweetAlert/sweetalert2.min.css" />
    <script type="text/javascript" src='<%= ResolveUrl("~/Includes/JavaScripts/funcoesSwal.js") %>'></script>

    <!-- Styles -->
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/styleEnderecoDigital.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />
    <script src="Includes/JavaScripts/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function () {
            jQuery('.showSingle').click(function () {
                var target = $(this).attr('target');
                $('#div' + target).toggle('.hide');
            });
        });
    </script>


</head>

<body style="background-color: aliceblue;">
    <form id="form1" runat="server" style="display: flex; justify-content: center;">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>
        <div class="row" style="width: 90%;">

            <!-- Banner -->
            <div style="text-align: center;">

                <!-- Parte de cima -->
                <div id="HomeFooder" class="row bannerEndDigital">
                    <h1 class="tituloEndDigital">AGORA TODO MUNDO VAI TER UM
                        ENDEREÇO PARA CHAMAR DE SEU</h1>
                    <div class="content">
                        <div class="text-fields">
                            <div id="txtInicial" class="infosEnderecoDigital infosResponsivo">
                                <p class="pEnderecoDigital">A <b>Prefeitura de Santo André</b> está dando início ao mapeamento de casas localizadas em comunidades para a criação de um <b>endereço digital</b> nos locais que não possuem um endereço oficial reconhecido.</p>
                            </div>
                            <div id="txtInformacoes" class="infosEnderecoDigital infosResponsivo">
                                <div style="padding: 10px;">
                                    <h2 class="SubSubtituloEndDigital infoTitulo">FÁCIL DE USAR</h2>
                                    <p class="pEnderecoDigital infoText">Prático e Intuitivo</p>
                                    <br />
                                    <h2 class="SubSubtituloEndDigital infoTitulo">SEM INTERNET</h2>
                                    <p class="pEnderecoDigital infoText">Funciona mesmo offline</p>
                                    <br />
                                    <h2 class="SubSubtituloEndDigital infoTitulo">GRATUITO</h2>
                                    <p class="pEnderecoDigital infoText">Totalmente gratuito</p>
                                </div>
                            </div>
                        </div>
                        <img src="Includes/Imagens/EnderecoDigital/Flyer-CEP-DIGITAL_v9_Santo-André-4.png" class="imageMulherBanner" />
                    </div>
                </div>
                <br />

                <!-- Parte de Baixo -->
                <div id="BannerMao" class="row divBannerEndDigital">
                    <div class="content">
                        <img src="Includes/Imagens/EnderecoDigital/Mão.png" class="imageMaoBanner" />
                        <h2 id="TituloMao" class="tituloEndDigital" style="text-align: right; text-shadow: 5px 5px 5px black">POR QUE TER UM
                        <br />
                            ENDEREÇO DIGITAL?</h2>
                    </div>
                    <div class="listaEndDigital">
                        <ul>
                            <p class="pEnderecoDigital" style="text-align: center;">
                                O <b>Endereço Digital</b> facilita o 
                                acesso a diversos serviços prestados pela Prefeitura e outros como:
                            </p>
                            <br />
                            <li class="pEnderecoDigital">Serviços da Assistência Social</li>
                            <br />
                            <li class="pEnderecoDigital">Atendimento nas unidades de Saúde</li>
                            <br />
                            <li class="pEnderecoDigital">Serviços de emergência – SAMU e Defesa Civil</li>
                            <br />
                            <li class="pEnderecoDigital">Matrículas nas unidades de Educação</li>
                            <br />
                            <li class="pEnderecoDigital">Serviços da Praça de Atendimento</li>
                            <br />
                            <li class="pEnderecoDigital">Cadastro para vaga de emprego</li>
                            <br />
                            <br />
                        </ul>
                    </div>
                </div>

                <!-- Como usar o endereço -->
                <div id="explicacaoEndDidital" class="row infoEnderecoDigital">
                    <div class="colu-100" style="margin-top: 20px;">
                        <div class="info">
                            <h2 class="SubSubtituloEndDigital" style="letter-spacing: 2px; padding-right: 20px;">Como usar o Endereço Digital</h2>
                            <img src="Includes/Imagens/EnderecoDigital/placaEndDigital.png" class="imagePlacaEndDigital" />
                        </div>
                        <div class="colu-100" style="margin: 0 auto;">
                            <p class="pEnderecoDigital">
                                Você pode utilizá-lo como seu endereço em vários serviços públicos da <b>Prefeitura de Santo André</b>
                                quando for solicitado o endereço da sua residência.
                            <br />
                                <br />
                                Use o <b>Endereço Digital de até 9 dígitos</b> com letras e números informando no
                            campo Complemento do formulário (o mesmo onde é informado o
                            número do apartamento ou outra informação complementar do
                            endereço).
                            </p>
                        </div>
                    </div>
                </div>

                <!-- Imagem dos parceiros -->
                <div id="parceiros" class="row" style="display: flex; justify-content: center; align-items: center; margin-top: 20px;">
                    <div class="colu-100" style="display: flex; justify-content: center;">
                        <img src="Includes/Imagens/EnderecoDigital/imgVarios.png" style="border-radius: 5px; width: 100%" />
                    </div>
                </div>

                <!-- Pesquisa de endereço digital -->
                <div id="buscaEndDigital" class="row">
                    <div class="colu-100">
                        <h2 class="SubSubtituloEndDigital" style="text-align: center; padding-bottom: 10px;">
                            Encontre o seu Endereço Digital
                        </h2>
                        <p class="pEnderecoDigital" style="text-align: center">
                            Selecione o tipo de busca e preencha as informações abaixo.<br />
                            Você pode encontrar o seu <b>Endereço Digital</b> pelo próprio <b>código</b>, pelo nome da <b>rua</b> ou do <b>bairro</b>.
                        </p>

                        <!-- Seleção de tipo -->
                        <div class="tipoBuscaContainer">
                            <asp:Button ID="btnEnd" runat="server" CausesValidation="False" OnClick="selecionarTipo" Text="Endereço Digital"/>
                            <asp:Button ID="btnRua" runat="server" CausesValidation="False"  OnClick="selecionarTipo" Text="Rua"/>
                            <asp:Button ID="btnBairro" runat="server" CausesValidation="False" OnClick="selecionarTipo" Text="Bairro"/>
                        </div>

                        <!-- Campos de busca -->
                        <div class="inputEndRua" style="display: flex; justify-content: center; align-items: center; width:100%">
                            <asp:TextBox ID="txtEnderecoDigital" runat="server" CssClass="txtInput pesquisaInput"
                                placeholder="Exemplo: 8FV9+3P"></asp:TextBox>

                            <asp:TextBox ID="txtRuasProx" runat="server" CssClass="txtInput pesquisaInput" OnTextChanged="txtRuasProx_TextChanged" AutoPostBack="true"
                                placeholder="Digite o nome da rua" ></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtRuasProx" runat="server" ServicePath="WebServices/BuscaLogradouros.asmx"
                                    ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20"
                                    CompletionListCssClass="autocomplete_completionListElement"
                                    CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>

                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox pesquisaInput" style="font-family:Arial;"
                                DataTextField="DSC" DataValueField="COD" OnSelectedIndexChanged="ddlBairro_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>

                            <asp:Button ID="btnEncontrarEnderecoDigital" runat="server" CssClass="botao" Text="Encontrar" onclick="btnEncontrar_Click"/>
                        </div>
                        <br />
                        <br />

                        <!-- Mapa(index_EnderecoDigital.aspx) -->
                        <iframe src="https://sigamapa.santoandre.sp.gov.br/index_EnderecoDigital.aspx?<%= lblEnderecoDigital.Text %>"
                            style="border: none; width: 90%; min-height: 500px;"></iframe>
                        <asp:Label ID="lblEnderecoDigital" runat="server" Visible="false"></asp:Label>
                    </div>
                </div>
                <br />
                <br />

                <!-- Perguntas Frequentes -->
                 <div id="perguntas" class="colu-100" style="padding: 15px; display:flex; justify-content:center;">
                      <div class="faq-container">
                        <h2 class="SubSubtituloEndDigital" style="margin-bottom:3%; margin-top:0;">Perguntas Frequentes </h2>

                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title">O que é o Endereço Digital?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" style="width:20px;" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">O <b>Endereço Digital</b> no <b>SIGA</b> (código alfanumérico) é fundamental para identificar com precisão a localização de <b>residências e comércios</b>
                                    em comunidades e áreas rurais ainda <b>não oficializadas</b>.<br />
                                    Essa iniciativa garante o acesso a serviços essenciais, como <b>emergência</b>, <b>entregas</b> e <b>correspondências</b>, promovendo <b>cidadania e inclusão</b> para todos.
                                </p>
                            </div>
                        </div>

                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title">Endereço digital serve para receber entregas?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" style="width:20px;" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">Você pode utilizar o <b>Endereço Digital</b> para receber suas entregas, desde que a empresa atenda à sua região.<br />
                                    Para serviços da <b>Prefeitura</b>, a comunicação continuará sendo enviada para o endereço físico cadastrado.<br />
                                    <br />
                                    Envie o código alfanumérico do seu <b>Endereço Digital</b> ou compartilhe sua localização pelo <b>WhatsApp</b> ou <b>Google Maps</b>. Sempre inclua um <b>ponto de referência</b> para facilitar a entrega.</p>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title"> O que são as placas que foram instaladas?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" style="width:20px;" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">As <b>placas do Endereço Digital</b> permitem que residências em locais sem endereçamento oficial tenham um <b>endereço exato e verificável</b>, 
                                    facilitando a identificação e o atendimento nessas regiões.
                            </div>
                        </div>
                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title">Como tirar dúvidas de forma eficiente?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" style="width:20px;" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">Para <b>tirar dúvidas corretamente</b>, seja <b>claro</b> e <b>objetivo</b> sobre o que deseja saber, fornecendo <b>contexto</b> e <b>exemplos</b> sempre que possível.<br />
                                    Explique o que já tentou fazer para evitar respostas repetidas e agilizar o suporte.<br />
                                    Se puder, <b>anexe capturas de tela</b> — elas ajudam a resolver sua dúvida de forma <b>mais rápida e prática</b>.</p>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Forms fale conosco -->
                <div id="FaleConosco" class="row">
                    <div class="colu-100">
                        <h2 class="SubSubtituloEndDigital" style="text-align: center;">Fale Conosco</h2>
                        <div class="row">
                            <div class="colu-100" style="text-align: center">
                                <p class="pEnderecoDigital">Entre em contato conosco através do formulário abaixo.</p>
                            </div>
                        </div>
                        <div style="display: flex; justify-content:center;">
                            <div class="row colu-90" style="display: flex; align-items: center; flex-wrap: wrap; justify-content:center;">

                                <div style="display:none;">
                                    <asp:HiddenField id="hdfIdSolicitacao" runat="server"/>
                                </div>


                                <div class="colu-25 TituloFormulario" style="text-align: left; padding-left: 10px;">Nome Completo:</div>
                                <div class="colu-75" style="text-align: left;">
                                    <asp:TextBox ID="txtNome" runat="server" CssClass="txtInput formResponsivo" MaxLength="254" TabIndex="5"
                                        Style="margin-top: 2%;" placeholder="Coloque o seu nome completo" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>


                                <div class="colu-25  TituloFormulario" style="text-align: left; padding-left: 10px;">E-mail:</div>
                                <div class="colu-75" style="text-align: left;">
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="txtInput formResponsivo" MaxLength="254" TabIndex="6"
                                        Style="margin-top: 2%;" placeholder="Preencha com o seu e-mail para receber sua resposta." onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>

                                <div class="colu-25  TituloFormulario" style="text-align: left;padding-left: 10px; width: 25%">Telefone fixo ou celular:</div>
                                <div class="colu-75" style="text-align: left;">
                                    <asp:TextBox ID="txtTelefone" runat="server" CssClass="txtInput formResponsivo" MaxLength="50" TabIndex="7"
                                        Style="margin-top: 2%; margin-bottom:3%" placeholder="Preencha somente com número" onkeypress="javascript:return handleEnter(this, event);" onkeydown="formataTelefone(this, event)"></asp:TextBox>
                                </div>

                                <div class="colu-25 TituloFormulario" style="text-align: left;">Assunto:</div>
                                <div class="colu-25 comboResponsivo" style="text-align:left;">
                                    <asp:DropDownList ID="ddlAssunto" AutoPostBack="true" runat="server" cssclass="ComboBox" TabIndex="8" Style="margin-top: 2%;" OnSelectedIndexChanged="ddlAssunto_SelectedIndexChanged">
                                            <asp:ListItem Value=""            class="ListItem">Selecione</asp:ListItem>
                                            <asp:ListItem Value="Dúvidas"     class="ListItem">Dúvidas</asp:ListItem>
                                            <asp:ListItem Value="Elogio"      class="ListItem">Elogio</asp:ListItem>
                                            <asp:ListItem Value="Informação"  class="ListItem">Informação</asp:ListItem>
                                            <asp:ListItem Value="Reclamação"  class="ListItem">Reclamação</asp:ListItem>
                                            <asp:ListItem Value="Solicitação" class="ListItem">Solicitação</asp:ListItem>
                                            <asp:ListItem Value="Sugestão"    class="ListItem">Sugestão</asp:ListItem>
                                            <asp:ListItem Value="Outros"      class="ListItem">Outros</asp:ListItem>
                                    </asp:DropDownList>
			                    </div>
                            
                                <div class="colu-25 TituloFormulario tituloCombo">Qual a sua região?</div>
                                <div class="colu-25 comboResponsivo" style="text-align:left;">
                                    <asp:DropDownList ID="ddlComunidade"  AutoPostBack="true" runat="server" cssclass="ComboBox" TabIndex="9" Style="margin-top: 2%;"  OnSelectedIndexChanged="ddlComunidade_SelectedIndexChanged">
                                            <asp:ListItem Value=""                    class="ListItem">Selecione</asp:ListItem>
                                            <asp:ListItem Value="Amoritas"            class="ListItem">Amoritas</asp:ListItem>
                                            <asp:ListItem Value="Bougival"            class="ListItem">Bougival</asp:ListItem>
                                            <asp:ListItem Value="Capuava"             class="ListItem">Capuava</asp:ListItem>
                                            <asp:ListItem Value="Ciganos"             class="ListItem">Ciganos</asp:ListItem>
                                            <asp:ListItem Value="Condomínio Maracanã" class="ListItem">Condomínio Maracanã</asp:ListItem>
                                            <asp:ListItem Value="Espirito Santo"      class="ListItem">Espirito Santo</asp:ListItem>
                                            <asp:ListItem Value="Ipiranga I"          class="ListItem">Ipiranga I</asp:ListItem>
                                            <asp:ListItem Value="Jardim São Bernardo" class="ListItem">Jardim São Bernardo</asp:ListItem>
                                            <asp:ListItem Value="Kibon"               class="ListItem">Kibon</asp:ListItem>
                                            <asp:ListItem Value="Missionários"        class="ListItem">Missionários</asp:ListItem>
                                            <asp:ListItem Value="Pintassilgo"         class="ListItem">Pintassilgo</asp:ListItem>
                                            <asp:ListItem Value="Portelinha"          class="ListItem">Portelinha</asp:ListItem>
                                            <asp:ListItem Value="Queirós Filho"       class="ListItem">Queirós Filho</asp:ListItem>
                                            <asp:ListItem Value="Santa Cristina"      class="ListItem">Santa Cristina</asp:ListItem>
                                            <asp:ListItem Value="Saquarema"           class="ListItem">Saquarema</asp:ListItem>
                                            <asp:ListItem Value="Sarapuí"             class="ListItem">Sarapuí</asp:ListItem>
                                            <asp:ListItem Value="Titan"               class="ListItem">Titan</asp:ListItem>
                                            <asp:ListItem Value="Vila Esperança"      class="ListItem">Vila Esperança</asp:ListItem>
                                            <asp:ListItem Value="Outros"              class="ListItem">Outros</asp:ListItem>
                                    </asp:DropDownList>
			                    </div>

                                <div class="colu-90 TituloFormulario" style="width: 100%;">
                                        Mensagem:<br />
                                        <asp:TextBox CssClass="txtInput" ID="txtMensagem" runat="server" Width="100%" Height="200px" Style="margin-top: 2%; margin-right: 0; box-sizing: border-box;"
                                            onkeypress="javascript:return handleEnter(this, event);" Font-Names="Verdana" TabIndex="10"
                                            placeholder="Conta pra gente qual é a sua dúvida. Quanto mais detalhes você der, melhor a gente vai conseguir te ajudar!" TextMode="MultiLine"></asp:TextBox>
                                </div>

                                <div class="colu-100 TituloFormulario" style="text-align: left; padding-top:10px;">
                                    Anexo de Arquivo: <br />
                                    <div class="file-upload-wrapper" style="text-align: left;">
                                        <asp:FileUpload ID="FileUpload" runat="server" CssClass="input-file" />
                                        <label for="<%= FileUpload.ClientID %>" class="label-file" tabindex="11">Escolher arquivo</label>
                                        <span class="file-name" id="file-name">Nenhum arquivo escolhido</span>
                                    </div>
                                </div>
                                

                                <div class="g-recaptcha colu-100" data-sitekey="6LciIEMrAAAAANREj-yOH7_WqqBCqRMvM-IeY4We"></div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="colu-100" style="text-align: center;">
                                <br />
                                <asp:Button ID="btnEnviar" runat="server" Text="Enviar" CssClass="botao" CausesValidation="False" style="margin-bottom: 2%;" TabIndex="12"
                                    OnClick="btnEnviar_Click" OnClientClick="mostrarLoading(); document.body.classList.add('no-scroll');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script>
            document.addEventListener('DOMContentLoaded', function() {
                // 1. Seleciona todos os itens do acordeão
                const accordionItems = document.querySelectorAll('.accordion-item');

                accordionItems.forEach(item => {
                    // 2. Seleciona o botão/cabeçalho
                    const header = item.querySelector('.accordion-header');

                    // Adiciona o "ouvinte de evento" de clique
                    header.addEventListener('click', (event) => {
                    
                        event.preventDefault(); 
                    
                        const isActive = item.classList.contains('active');

                        // 3. Fecha todos os outros itens ativos
                        accordionItems.forEach(otherItem => {
                            otherItem.classList.remove('active');
                        });
                    
                        // 4. Se o item clicado não estava ativo, ele é ativado (aberto)
                        if (!isActive) {
                            item.classList.add('active');
                        }
                    });
                });
            });

             document.addEventListener("DOMContentLoaded", function () {
                const input = document.getElementById("<%= FileUpload.ClientID %>");
                const fileName = document.getElementById("file-name");

                input.addEventListener("change", function () {
                    if (input.files.length > 0) {
                        fileName.textContent = input.files[0].name;
                    } else {
                        fileName.textContent = "Nenhum arquivo escolhido";
                    }
                });
            });

        </script>

        <script src="https://www.google.com/recaptcha/api.js"></script>
        <script>
            function onSubmit(token) {
                document.getElementById("demo-form").submit();
            }
        </script>
    </form>
    <footer>
        <div class="footerEndDigital" style="display: flex; align-items: center; justify-content: center; width: 100%">
            <div class="row"  style="width: 80%; display: flex; flex-direction: column; align-items: center;">
                    <div class="socialDiv">
                        <div style="display: flex; align-items: center;">
                            <img alt="" src="Includes/Imagens/EnderecoDigital/brasao-branco.svg" style=" width: 20%;" />
                            <img alt="" src="Includes/Imagens/EnderecoDigital/logo-rodape.png" style="margin-bottom:2%;"/>
                        </div>
                        <div style="margin-left: 5px;">
                            <a href="https://www.facebook.com/PrefeituradeSantoAndre/" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgFacebook.png" class="imgLink" style="border-radius: 30px;"/></a>
                            <a href="https://www.instagram.com/prefeituradesantoandre/" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgInstagram.png" class="imgLink" /></a>
                            <a href="https://www.youtube.com/user/stoandre1" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/imgYoutube.png" class="imgLink" /></a>
                        </div>
                    </div>
                <div class="row footerResponsivo">
                    <div class="colu-25">
                        <img src="Includes/Imagens/EnderecoDigital/imgPrefeitura.png" class="footerImg" />
                        <br />
                        <h3 class="TextoFooterEndDigitalAzul">Prefeitura</h3>
                        <h4 class="TextoFooterEndDigitalBco">Praça Quarto Centenário, 01, Centro
                                    <br />
                            CNPJ: 46.522.942/0001-30</h4>
                    </div>
                    <div class="colu-25">
                        <img src="Includes/Imagens/EnderecoDigital/imgContato.png" class="footerImg" />
                        <br />
                        <h3 class="TextoFooterEndDigitalAzul">Contato</h3>
                        <h4 class="TextoFooterEndDigitalBco">Central de Atendimento: 0800 019 19 44 ou 156 – 
                                PABX: 4433-0111</h4>
                    </div>
                   <div class="colu-25">
                        <a href="https://web.santoandre.sp.gov.br/portal/servicos/1006/atendimento/" class="linkFooter">
                            <img src="Includes/Imagens/EnderecoDigital/imgAtendimento.png" class="footerImgTransform" />
                            <h3 class="TextoFooterEndDigitalAzul">Atendimento</h3>
                            <h4 class="TextoFooterEndDigitalBco">
                                <span class="cliqueAqui">Clique aqui</span> e acesse nossos canais e horários de atendimento
                            </h4>
                        </a>
                    </div>
                    <div class="colu-25">
                        <a href="https://web.santoandre.sp.gov.br/portal/internautas/cadastrar/pf" class="linkFooter">
                            <img src="Includes/Imagens/EnderecoDigital/imgNewsletter.png" class="footerImgTransform" />
                            <br />
                            <h3 class="TextoFooterEndDigitalAzul">Newsletter</h3>
                            <h4 class="TextoFooterEndDigitalBco">
                                <span class="cliqueAqui">Inscreva-se</span> e receba regularmente nossos informativos</h4>
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <div class="footerEndDigitalTexto" style="background: #95c0e4; color: #184596;">
            <div class="row">
                <div style="padding: 15px 0 15px 0; font-size:14px; font-family: 'Arial Narrow', sans-serif;">
                    © Copyright Prefeitura de Santo André. Todos os direitos reservados.
                </div>
            </div>
        </div>
    </footer>
</body>
</html>