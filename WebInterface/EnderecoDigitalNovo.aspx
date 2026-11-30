<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnderecoDigitalNovo.aspx.cs" Inherits="WebInterface.EnderecoDigitalNovo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SIGA - Endereço Digital</title>
    <%--<meta name="google-site-verification" content="mXmiiXQzaateFn4QjeMJUbDcAJyh7rUB8VuVRZ_V9iY" />--%>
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
    <link rel="stylesheet" href="Includes/Estilos/bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/styleEnderecoDigitalNovo.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
    <script src="Includes/cookies/cookiealert.js" type="text/javascript"></script>
    <script src="Includes/JavaScripts/jquery.min.js" type="text/javascript"></script>
    <script src="Includes/JavaScripts/bootstrap.bundle.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        jQuery(function () {
            jQuery('.showSingle').click(function () {
                var target = $(this).attr('target');
                $('#div' + target).toggle('.hide');
            });
        });
    </script>


</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>
        </div>
        <div class="row">

            <!-- Navegação da página -->
            <nav class="navbar navbar-expand-lg navbar-light ed-navbar sticky-top" aria-label="Navegação principal">
                <a class="navbar-brand ed-brand" href="#HomeFooder" aria-label="Endereço Digital, início">
                    <img src='Includes/Imagens/setores/logo-siga-prefeitura.png' alt="Logo do SIGA endereço Digital junto com a logo da prefeitura de Santo André" />
          
                </a>
                <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#menuEnderecoDigital" aria-controls="menuEnderecoDigital" aria-expanded="false" aria-label="Abrir ou fechar menu">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="menuEnderecoDigital">
                    <ul class="navbar-nav ml-auto align-items-lg-center">
                        <li class="nav-item"><a class="nav-link" href="#HomeFooder">Início</a></li>
                        <li class="nav-item"><a class="nav-link" href="#BannerMao">Benefícios</a></li>
                        <li class="nav-item"><a class="nav-link" href="#explicacaoEndDidital">Como usar</a></li>
                        <li class="nav-item"><a class="nav-link" href="#buscaEndDigital">Encontrar endereço</a></li>
                        <li class="nav-item"><a class="nav-link" href="#perguntas">Dúvidas</a></li>
                        <li class="nav-item"><a class="nav-link" href="#noticias">Notícias</a></li>
                        <li class="nav-item"><a class="nav-link" href="#FaleConosco">Contato</a></li>
                        <li class="nav-item ml-lg-2"><a class="btn btn-outline-primary ed-back-link" href="https://siga.santoandre.sp.gov.br/">Voltar ao SIGA</a></li>
                    </ul>
                </div>
            </nav>

            <main class="ed-main">
                <section id="HomeFooder" class="ed-intro">
                    <div class="ed-intro-copy">
                        <span class="ed-kicker">Santo André mais conectado</span>
                        <h1 class="tituloEndDigital">Um endereço que aproxima você dos serviços da cidade.</h1>
                        <p class="pEnderecoDigital">O Endereço Digital identifica residências em comunidades e áreas rurais que ainda não possuem endereço oficial reconhecido. É gratuito, fácil de consultar e ajuda a ampliar o acesso a serviços essenciais.</p>
                        <a href="#buscaEndDigital" class="btn btn-primary ed-primary-action">Encontre seu endereço</a>
                    </div>
                    <div class="ed-intro-art">
                        <img src="Includes/Imagens/EnderecoDigital/mulherComunidade.jpg" class="imageMulherBanner" alt="Moradora utilizando o Endereço Digital" />
                    </div>
                </section>

                <section id="BannerMao" class="ed-section ed-benefits">
                    <div class="ed-section-heading">
                        <span class="ed-kicker">Mais acesso e cidadania</span>
                        <h2 class="SubSubtituloEndDigital">Para que serve o Endereço Digital?</h2>
                        <p class="pEnderecoDigital">Um código simples pode facilitar sua identificação e o atendimento em diferentes serviços.</p>
                    </div>
                    <div class="ed-benefit-grid">
                        <article class="ed-benefit-card"><span class="ed-benefit-number">01</span><h3>Assistência e saúde</h3><p>Facilita o atendimento nas unidades de Saúde e nos serviços da Assistência Social.</p></article>
                        <article class="ed-benefit-card"><span class="ed-benefit-number">02</span><h3>Emergências</h3><p>Ajuda equipes do SAMU e da Defesa Civil a localizar sua residência.</p></article>
                        <article class="ed-benefit-card"><span class="ed-benefit-number">03</span><h3>Educação e trabalho</h3><p>Pode ser informado em matrículas e cadastros para vagas de emprego.</p></article>
                        <article class="ed-benefit-card"><span class="ed-benefit-number">04</span><h3>Serviços municipais</h3><p>Use também nos serviços da Praça de Atendimento da Prefeitura.</p></article>
                    </div>
                </section>

                <section id="explicacaoEndDidital" class="ed-section ed-howto">
                    <div class="ed-howto-copy">
                        <span class="ed-kicker">Como usar</span>
                        <h2 class="SubSubtituloEndDigital">Informe seu código quando pedirem o complemento do endereço</h2>
                        <p class="pEnderecoDigital">O Endereço Digital tem até 9 caracteres entre letras e números. Informe o código no campo “Complemento” do formulário, no mesmo local usado para número de apartamento ou outra informação complementar.</p>
                        <p class="pEnderecoDigital">Você pode utilizá-lo em diversos serviços públicos da Prefeitura de Santo André.</p>
                    </div>
                    <img src="Includes/Imagens/EnderecoDigital/placaEndDigital.png" class="imagePlacaEndDigital" alt="Placa de identificação do Endereço Digital" />
                </section>

                <section id="parceiros" class="ed-partners">
                    <img src="Includes/Imagens/EnderecoDigital/imgVarios.png" alt="Serviços e parceiros que podem utilizar o Endereço Digital" />
                </section>

                <section id="buscaEndDigital" class="row ed-section ed-search">
                    <div class="colu-100">
                        <span class="ed-kicker">Consulta de endereço</span>
                        <h2 class="SubSubtituloEndDigital">Encontre o seu Endereço Digital</h2>
                        <p class="pEnderecoDigital">Pesquise pelo código, pelo nome da rua ou pelo bairro.</p>
                        <div class="tipoBuscaContainer">
                            <asp:Button ID="btnEnd" runat="server" CausesValidation="False" OnClick="selecionarTipo" Text="Endereço Digital"/>
                            <asp:Button ID="btnRua" runat="server" CausesValidation="False" OnClick="selecionarTipo" Text="Rua"/>
                            <asp:Button ID="btnBairro" runat="server" CausesValidation="False" OnClick="selecionarTipo" Text="Bairro"/>
                        </div>
                        <div class="inputEndRua">
                            <asp:TextBox ID="txtEnderecoDigital" runat="server" CssClass="txtInput pesquisaInput" placeholder="Exemplo: 8FV9+3P"></asp:TextBox>
                            <asp:TextBox ID="txtRuasProx" runat="server" CssClass="txtInput pesquisaInput" OnTextChanged="txtRuasProx_TextChanged" AutoPostBack="true" placeholder="Digite o nome da rua"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtRuasProx" runat="server" ServicePath="WebServices/BuscaLogradouros.asmx" ServiceMethod="GetCompletionLogradouro" UseContextKey="True" CompletionSetCount="20" CompletionListCssClass="autocomplete_completionListElement" CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" />
                            <asp:TextBox ID="txtCodLog" runat="server" Visible="false"></asp:TextBox>
                            <asp:DropDownList ID="ddlBairro" runat="server" CssClass="ComboBox pesquisaInput" DataTextField="DSC" DataValueField="COD" OnSelectedIndexChanged="ddlBairro_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            <asp:Button ID="btnEncontrarEnderecoDigital" runat="server" CssClass="botao" Text="Encontrar" onclick="btnEncontrar_Click"/>
                        </div>
                        <div class="ed-map-wrap" aria-label="Mapa de consulta do Endereço Digital">
                            <iframe title="Mapa de endereços digitais de Santo André" src="https://sigamapa.santoandre.sp.gov.br/index_EnderecoDigital.aspx?<%= lblEnderecoDigital.Text %>"></iframe>
                        </div>
                        <asp:Label ID="lblEnderecoDigital" runat="server" Visible="false"></asp:Label>
                    </div>
                </section>
                <!-- Perguntas Frequentes -->
                 <div id="perguntas" class="colu-100">
                      <div class="faq-container">
                        <h2 class="SubSubtituloEndDigital">Perguntas Frequentes </h2>

                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title">O que é o Endereço Digital?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" />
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
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" />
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
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">As <b>placas do Endereço Digital</b> permitem que residências em locais sem endereçamento oficial tenham um <b>endereço exato e verificável</b>, 
                                    facilitando a identificação e o atendimento nessas regiões.</p>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <button class="accordion-header">
                                <span class="accordion-title">Como posso tirar dúvidas sobre o serviço?</span>
                                <i class="accordion-icon">
                                    <img src="../Includes/Imagens/EnderecoDigital/seta-baixo.png" />
                                </i>
                            </button>
                            <div class="accordion-content">
                                <p class="TituloFormulario">Use o formulário da seção <b>Fale Conosco</b> para enviar sua dúvida à equipe. Informe seu nome, e-mail, região e uma descrição clara do que precisa; se necessário, anexe um arquivo para ajudar no atendimento.</p>
                            </div>
                        </div>
                    </div>
                </div>

                <section id="noticias" class="ed-section ed-news-section" aria-labelledby="newsTitle">
                    <div class="ed-section-heading">
                        <span class="ed-kicker">Fique por dentro</span>
                        <h2 id="newsTitle" class="SubSubtituloEndDigital">Notícias</h2>
                        <p class="pEnderecoDigital">Acompanhe as novidades sobre o Endereço Digital.</p>
                    </div>
                    <div id="newsCarousel" class="ed-news-carousel" aria-live="polite">

                        <%-- Para cadastrar uma notícia, copie o bloco ed-news-slide e preencha imagem, fonte, manchete e link no HTML. --%>

                       <%-- <article class="ed-news-slide">
                            <div class="ed-news-visual">
                                <div class="ed-news-image-frame"><span class="ed-news-image-placeholder">Novidades em breve</span></div>
                                <p class="ed-news-source"><span>Fonte</span><span>Prefeitura de Santo André</span></p>
                            </div>
                            <div class="ed-news-copy">
                                <div class="ed-news-headline-wrap"><h3>Em breve, novas notícias sobre o Endereço Digital.</h3></div>
                            </div>
                        </article>--%>
                        
                         <%-- 1° Noticia--%>
                        <article class="ed-news-slide" hidden>
                            <div class="ed-news-visual">
                                <div class="ed-news-image-frame"><img src="Includes\Imagens\EnderecoDigital\noticias\noticia1.jpg" alt="Homem negro com camiseta polo bege e calça clara sentado em escadaria estreita de pedra entre paredes altas. 
                                    Ambiente externo com iluminação natural e vegetação ao fundo. Leandro Kibom é líder social do Morro da Kibom, em Santo André (SP) - Renato Stockler - 17.ago.2026/Folhapress" /></div>
                                <p class="ed-news-source"><span>Fonte</span><span>Folha de São Paulo - Publicado 03/11/2026</span><br /></p>
                            </div>
                            <div class="ed-news-copy">
                                <div class="ed-news-headline-wrap">
                                    <h3>Não ter CEP é não ter dignidade, diz líder comunitário de morro em Santo André</h3>
                                    <a class="ed-news-link" href="https://www1.folha.uol.com.br/folha-social-mais/2026/11/nao-ter-cep-e-nao-ter-dignidade-diz-lider-comunitario-de-morro-em-santo-andre.shtml" 
                                    target="_blank" rel="noopener noreferrer" aria-label="Abrir notícia original"><i class="fa fa-link" aria-hidden="true"></i></a>
                                </div>
                            </div>
                        </article>

                        <%-- 2° Noticia--%>
                        <article class="ed-news-slide" hidden>
                            <div class="ed-news-visual">
                                <div class="ed-news-image-frame"><img src="Includes\Imagens\EnderecoDigital\noticias\noticia2.jpg" alt="CEP Digital de Santo André ganha premiação nacional de cidades inteligentes. Foto: Divulgação" /></div>
                                <p class="ed-news-source"><span>Fonte</span><span>Redação ABCD Jornal - Publicado 29/03/2026</span><br /></p>
                            </div>
                            <div class="ed-news-copy">
                                <div class="ed-news-headline-wrap">
                                    <h3>CEP Digital de Santo André ganha premiação nacional de cidades inteligentes.</h3>
                                    <a class="ed-news-link" href="https://abcdjornal.com.br/santo-andre/noticia/2026/03/29/cep-digital-de-santo-andre-ganha-premiacao-nacional-de-cidades-inteligentes/" 
                                    target="_blank" rel="noopener noreferrer" aria-label="Abrir notícia original"><i class="fa fa-link" aria-hidden="true"></i></a>
                                </div>
                            </div>
                        </article>

                        <%-- 3° Noticia--%>
                        <article class="ed-news-slide" hidden>
                            <div class="ed-news-visual">
                                <div class="ed-news-image-frame"><img src="Includes/Imagens/EnderecoDigital/noticias/noticia3.jpg" alt="Ilustração de jornal, imagem de exemplo" /></div>
                                <p class="ed-news-source"><span>Fonte</span><span>PSA - Publicado 28/08/2025</span></p>
                            </div>
                            <div class="ed-news-copy">
                                <div class="ed-news-headline-wrap">
                                    <h3>Santo André leva 1.250 CEPs Digitais ao Jardim Santa Cristina.</h3>
                                    <a class="ed-news-link" href="https://web.santoandre.sp.gov.br/portal/noticias/0/3/19239/santo-andre-leva-1250-ceps-digitais-ao-jardim-santa-cristina" 
                                    target="_blank" rel="noopener noreferrer" aria-label="Abrir notícia original"><i class="fa fa-link" aria-hidden="true"></i></a>
                                </div>
                            </div>
                        </article>
                        
                    </div>
                    <div class="ed-news-controls">
                        <button type="button" id="newsPrevious" class="ed-news-arrow" aria-label="Notícia anterior"><span class="ed-news-chevron" aria-hidden="true">&#8249;</span></button>
                        <span id="newsPosition" class="ed-news-position">1 / 1</span>
                        <button type="button" id="newsNext" class="ed-news-arrow" aria-label="Próxima notícia"><span class="ed-news-chevron" aria-hidden="true">&#8250;</span></button>
                    </div>
                </section>

                <!-- Forms fale conosco -->
                <div id="FaleConosco" class="row">
                    <div class="colu-100">
                        <h2 class="SubSubtituloEndDigital">Fale Conosco</h2>
                        <div class="row">
                            <div class="colu-100">
                                <p class="pEnderecoDigital">Entre em contato conosco através do formulário abaixo.</p>
                            </div>
                        </div>
                        <div>
                            <div class="row colu-90 ed-contact-grid">

                                <div class="ed-hidden-field"><asp:HiddenField id="hdfIdSolicitacao" runat="server"/>
                                </div>


                                <div class="colu-25 TituloFormulario">Nome Completo:<br/></div>
                                <div class="colu-75">
                                    <asp:TextBox ID="txtNome" runat="server" CssClass="txtInput formResponsivo" MaxLength="254" TabIndex="5" placeholder="Coloque o seu nome completo" onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>


                                <div class="colu-25  TituloFormulario">E-mail:<br/></div>
                                <div class="colu-75">
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="txtInput formResponsivo" MaxLength="254" TabIndex="6" placeholder="Preencha com o seu e-mail para receber sua resposta." onkeypress="javascript:return handleEnter(this, event);"></asp:TextBox>
                                </div>

                                <div class="colu-25  TituloFormulario">Telefone fixo ou celular:<br/></div>
                                <div class="colu-75">
                                    <asp:TextBox ID="txtTelefone" runat="server" CssClass="txtInput formResponsivo" MaxLength="50" TabIndex="7" placeholder="Preencha somente com número" onkeypress="javascript:return handleEnter(this, event);" onkeydown="formataTelefone(this, event)"></asp:TextBox>
                                </div>

                                <div class="colu-25 TituloFormulario">Assunto:<br/></div>
                                <div class="colu-25 comboResponsivo">
                                    <asp:DropDownList ID="ddlAssunto" AutoPostBack="true" runat="server" cssclass="ComboBox" TabIndex="8" OnSelectedIndexChanged="ddlAssunto_SelectedIndexChanged">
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
                            
                                <div class="colu-25 TituloFormulario tituloCombo">Qual a sua região?<br/></div>
                                <div class="colu-25 comboResponsivo">
                                    <asp:DropDownList ID="ddlComunidade"  AutoPostBack="true" runat="server" cssclass="ComboBox" TabIndex="9"  OnSelectedIndexChanged="ddlComunidade_SelectedIndexChanged">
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

                                <div class="colu-90 TituloFormulario">
                                        Mensagem:<br />
                                        <asp:TextBox CssClass="txtInput" ID="txtMensagem" runat="server"
                                            onkeypress="javascript:return handleEnter(this, event);" Font-Names="Verdana" TabIndex="10"
                                            placeholder="Conta pra gente qual é a sua dúvida. Quanto mais detalhes você der, melhor a gente vai conseguir te ajudar!" TextMode="MultiLine"></asp:TextBox>
                                </div>

                                <div class="colu-100 TituloFormulario">
                                    Anexo de Arquivo: <br />
                                    <div class="file-upload-wrapper">
                                        <asp:FileUpload ID="FileUpload" runat="server" CssClass="input-file" />
                                        <label for="<%= FileUpload.ClientID %>" class="label-file" tabindex="11">Escolher arquivo</label>
                                        <span class="file-name" id="file-name">Nenhum arquivo escolhido</span>
                                    </div>
                                </div>
                                

                                <%--<div class="g-recaptcha colu-100" data-sitekey="6LciIEMrAAAAANREj-yOH7_WqqBCqRMvM-IeY4We"></div>--%>
                            </div>
                        </div>

                        <div class="row">
                            <div class="colu-100">
                                <br />
                                <asp:Button ID="btnEnviar" runat="server" Text="Enviar" CssClass="botao" CausesValidation="False" TabIndex="12"
                                    OnClick="btnEnviar_Click" OnClientClick="mostrarLoading(); document.body.classList.add('no-scroll');" />
                            </div>
                        </div>
                    </div>
                </div>
            </main>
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

            document.addEventListener('DOMContentLoaded', function () {
                const carousel = document.getElementById('newsCarousel');
                const news = Array.prototype.slice.call(carousel.querySelectorAll('.ed-news-slide'));
                let currentIndex = 0;
                function render() {
                    news.forEach(function (slide, index) { slide.hidden = index !== currentIndex; });
                    document.getElementById('newsPosition').textContent = (currentIndex + 1) + ' / ' + news.length;
                    document.getElementById('newsPrevious').disabled = news.length < 2;
                    document.getElementById('newsNext').disabled = news.length < 2;
                }
                function move(step) { currentIndex = (currentIndex + step + news.length) % news.length; render(); }
                document.getElementById('newsPrevious').addEventListener('click', function () { if (news.length > 1) move(-1); });
                document.getElementById('newsNext').addEventListener('click', function () { if (news.length > 1) move(1); });
                render();
            });

        </script>
        
       <%-- <script src="https://www.google.com/recaptcha/api.js"></script>--%>
        <script>
            function onSubmit(token) {
                document.getElementById("demo-form").submit();
            }
        </script>
    </form>
    <footer>
        <div class="footerEndDigital">
            <div class="row">
                    <div class="socialDiv">
                        <div>
                            <img alt="" src="Includes/Imagens/EnderecoDigital/brasao-branco.svg" />
                            <img alt="" src="Includes/Imagens/EnderecoDigital/logo-rodape.png"/>
                        </div>
                        <div>
                            <a href="https://www.facebook.com/PrefeituradeSantoAndre/" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/facebook_logo.png" class="imgLink"/></a>
                            <a href="https://www.instagram.com/prefeituradesantoandre/" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/instagram_logo.png" class="imgLink" /></a>
                            <a href="https://www.youtube.com/user/stoandre1" target="_blank">
                                <img alt="" src="Includes/Imagens/EnderecoDigital/youtube_logo.png" class="imgLink" /></a>
                        </div>
                    </div>
                <div class="row footerResponsivo">
                    <div class="colu-25">
                        <img src="Includes/Imagens/EnderecoDigital/svg_predio.svg" class="footerImg" />
                        <br />
                        <h3 class="TextoFooterEndDigitalAzul">Prefeitura</h3>
                        <h4 class="TextoFooterEndDigitalBco">Praça Quarto Centenário, 01, Centro
                                    <br />
                            CNPJ: 46.522.942/0001-30</h4>
                    </div>
                    <div class="colu-25">
                        <img src="Includes/Imagens/EnderecoDigital/svg_contato.svg" class="footerImg" />
                        <br />
                        <h3 class="TextoFooterEndDigitalAzul">Contato</h3>
                        <h4 class="TextoFooterEndDigitalBco">Central de Atendimento: 0800 019 19 44 ou 156 – 
                                PABX: 4433-0111</h4>
                    </div>
                   <div class="colu-25">
                        <a href="https://web.santoandre.sp.gov.br/portal/servicos/1006/atendimento/" class="linkFooter">
                            <img src="Includes/Imagens/EnderecoDigital/svg_relogio.svg" class="footerImgTransform" /><br />
                            <h3 class="TextoFooterEndDigitalAzul">Atendimento</h3>
                            <h4 class="TextoFooterEndDigitalBco">
                                <span class="cliqueAqui">Clique aqui</span> e acesse nossos canais e horários de atendimento
                            </h4>
                        </a>
                    </div>
                    <div class="colu-25">
                        <a href="https://web.santoandre.sp.gov.br/portal/internautas/cadastrar/pf" class="linkFooter">
                            <img src="Includes/Imagens/EnderecoDigital/svg_newsletter.svg" class="footerImgTransform" />
                            <br />
                            <h3 class="TextoFooterEndDigitalAzul">Newsletter</h3>
                            <h4 class="TextoFooterEndDigitalBco">
                                <span class="cliqueAqui">Inscreva-se</span> e receba regularmente nossos informativos</h4>
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <div class="footerEndDigitalTexto">
            <div class="row">
                <div>
                    © Copyright Prefeitura de Santo André. Todos os direitos reservados.
                </div>
            </div>
        </div>
    </footer>
</body>
</html>
