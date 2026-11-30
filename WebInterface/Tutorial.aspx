<%@ Page Title="SIGA Tutoriais" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tutorial.aspx.cs" Inherits="WebInterface.Tutorial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css" />
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js" />
    <script type="text/javascript" src="Includes/JavaScripts/jquery.min.js"></script>
    <link rel="stylesheet" href="Includes/SweetAlert/sweetalert2.min.css" />
    <script type="text/javascript" src="Includes/SweetAlert/sweetalert2.min.js"></script>
    <script type="text/javascript">
        jQuery(function () {
            jQuery('.showSingle').click(function () {
                var target = $(this).attr('target');
                $('#div' + target).toggle('.hide');
            });
        });
    </script>
    <link rel="stylesheet" href="Includes/Estilos/styleVideosTutoriais.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-body">
                <div class="row">
                    <div class="col-100">
                        <p class="Titulo">Videos Tutoriais</p>
                        <p class="Subtitulo">Funcionalidades e Ferramentas da Plataforma SIGA</p>
                        <asp:Repeater ID="rpTutoriais" runat="server">
                            <ItemTemplate>
                                <div style="display: flex; align-items: center; text-align: left; margin-left: 50px;">
                                    <div class="hoverTutorial" onclick="openModal('<%# Eval("DSC_TITULO") %>', '<%# Eval("DSC_URL") %>')">
                                        <img src="Includes/Icones/ico_Video.png" style="margin-right: 5px;" alt="" />
                                        <span><%# Eval("DSC_TITULO") %></span>
                                    </div>
                                </div>
                                <br />
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div id="modal" class="modal" onclick="closeModal(event)" style="overflow: auto;">
                    <div class="modal-content" onclick="event.stopPropagation()" style="position: absolute; top: 30px;">
                        <button class="modal-close" onclick="closeModal()">×</button>
                        <div class="modal-header" id="modalHeader"></div>
                        <div class="modal-body">
                            <div style="background-color: rgb(223, 223, 223); width: 100%; padding: 20px; border-radius: 20px;">
                                <p class="Titulo" style="font-size: 26px; border-bottom: 1px solid #ccc; text-align: center;">Sobre o vídeo</p>
                                <br />
                                <div style="display: flex;">
                                    <div id="sobreVideos" class="col-50">

                                        <div id="sobre_siga_setorial" style="display: none;">
                                            <p>
                                                A função "SIGA Setorial" no Sistema de Informações Geográficas Andreense (SIGA) é uma versão 
                                                especializada do sistema voltada para os diferentes setores da administração pública de Santo 
                                                André. Ela permite que cada secretaria ou departamento visualize e trabalhe apenas com os dados 
                                                geográficos relevantes para sua área, como saúde, educação, urbanismo ou meio ambiente. Com isso, os órgãos municipais conseguem planejar ações com base territorial, alimentar o sistema com informações próprias e realizar análises técnicas mais precisas. O acesso é restrito e controlado 
                                                por login institucional, garantindo segurança e personalização conforme o perfil do usuário.
                                            </p>
                                        </div>

                                        <div id="sobre_visualizando_camadas" style="display: none;">
                                            <p>
                                                A função <b>"Visualizando Camadas"</b> no SIGA é essencial
                                                 para explorar os dados georreferenciados disponíveis sobre o município de Santo André.
                                            </p>

                                        </div>

                                        <div id="sobre_acessar_inde" style="display: none;">
                                            <p>
                                                A função "Acessar INDE" no site do SIGA (Sistema de Informações Geográficas Andreense) de Santo
                                                    André
                                                    está relacionada ao acesso à Infraestrutura Nacional de Dados Espaciais (INDE). Essa infraestrutura
                                                    é
                                                    uma iniciativa federal que reúne dados geoespaciais de diversas instituições públicas brasileiras.
                                            </p>
                                        </div>

                                        <div id="sobre_aproximacao_na_camada" style="display: none;">
                                            <p>
                                                Essa funcionalidade ajuda os usuários a explorar os dados com mais precisão,facilitando análises
                                                    urbanas,
                                                    pesquisas acadêmicas ou até mesmo consultas cotidianas sobre serviços públicos.
                                            </p>

                                        </div>

                                        <div id="sobre_busca_por_bairro_e_logradouro" style="display: none;">
                                            <p>
                                                <b>Busca por Bairro e Logradouro</b> no site do SIGA de Santo André
                                                    permite que você encontre informações georreferenciadas sobre a cidade,
                                                    facilitando o acesso a dados oficiais sobre bairros, logradouros (como ruas e avenidas), e outros
                                                    elementos urbanos
                                                    <br />
                                            </p>
                                        </div>

                                        <div id="sobre_base_para_camadas" style="display: none;">
                                            <p>
                                                A Base para Camadas no SIGA de Santo André é a <b>estrutura fundamental do mapa.</b>
                                                Ela funciona como o "chão" ou a referência principal, contendo informações geográficas básicas e
                                                    estáveis, como:
                                            </p>
                                        </div>
                                        <!--fim alice-->

                                        <!--arthur-->
                                        <div id="sobre_busca_por_equipamento" style="display: none;">
                                            <p>
                                                Com o busca por equipamento, você consegue localizar qualquer equipamento dentro de Santo André,
                                                    basta entrar no site, clicar em "Visualizador de Mapas" e depois em "Busca por Equipamento"
                                                    <br />
                                                <br />
                                                Ele é muito importante, pois existem muitas pessoas que não conhecem ou são novas em Santo André,
                                                    com essa ferramenta, elas conseguem localizar os locais que desejam com mais facilidade
                                            </p>
                                        </div>

                                        <div id="sobre_busca_por_latitude_longitude_e_pluscode" style="display: none;">
                                            <p style="float: left;">
                                                Este é o mapa de Busca por Latitude/Longitude e Endereço Fiscal da Prefeitura de Santo André, onde
                                                    você
                                                    pode procurar localizações usando
                                                    coordenadas (latitude e longitude),endereço, endereço digital ou clicar no mapa para encontrar sua
                                                    lozalização.
                                                    <br />
                                                <br />
                                                Nesta imagem, colocamos coordenadas especificas e o mapa nos apresenta o local exato dentro de Santo
                                                    André.

                                                    Também existem outras ferramentas que você pode utilizar, como o zoom, medir distância e outras
                                                    informações no
                                                    mapa.

                                            </p>
                                        </div>

                                        <div id="sobre_catalogo_de_camadas" style="display: none;">
                                            <p>
                                                O catálogo de camadas apresenta algumas informações sobre a cidade de Santo André.
                                                    <br />
                                                Por exemplo: densidade populacional, infraestrutura das casas (água, esgoto, luz...), e mais.
                                            </p>
                                        </div>

                                        <div id="sobre_como_colocar_titulo_no_mapa_impresso" style="display: none;">
                                            <p>
                                                Para adicionar um título ao mapa impresso, acesse o SIGA Santo André e clique na opção “Visualizador
                                                    de
                                                    Mapas”.
                                                    Em seguida, abra a aba “Temas Disponíveis” e selecione o tema de sua preferência.
                                            </p>
                                        </div>
                                        <!--fim arthur-->

                                        <!--incio jessica-->
                                        <div id="sobre_conectar_wms_no_siga" style="display: none;">
                                            <p>
                                                O WMS é um <b>sistema</b> que é utilizado para <b>controlar, organizar e automatizar</b> tarefas.
                                                    Ele ajuda na gestão da logística de uma empresa.
                                            </p>
                                        </div>

                                        <div id="sobre_consulta_classificacao_fiscal" style="display: none;">

                                            <p>
                                                A consulta com classificação fiscal da a capacidade de <b>verificar</b> a classificação fiscal
                                                    de um <b>imóvel ou propriedade</b> dentro do território de Santo André,
                                                    utilizando o <b>Sistema de Informações Geográficas Andreense.
                                                    </b>
                                            </p>
                                        </div>

                                        <div id="sobre_consulta_classificacao_fiscal_com_infraestrutura" style="display: none;">
                                            <p>
                                                A <b>"classificação fiscal"</b>
                                                no SIGA se refere à categorização de lotes e imóveis com base em
                                                    <b>critérios fiscais</b>, como uso do solo e valores para impostos.
                                                    Já <b>"infraestrutura"</b> nessa consulta mostra informações sobre os
                                                    <b>equipamentos e características urbanas</b> presentes nos lotes, como redes públicas (água,
                                                    esgoto, energia)
                                                    e equipamentos de saúde, educação e lazer.
                                            </p>
                                        </div>

                                        <div id="sobre_ferramentas_de_opacidade_das_bases" style="display: none;">

                                            <p>
                                                A ferramenta de <b>opacidade das bases</b> no SIGA Santo André
                                                    (Sistema de Informações Geográficas Andreense) <b>serve para ajustar a transparência das
                                                        camadas de dados georreferenciados
                                                    </b>exibidas no mapa interativo da plataforma.
                                            </p>

                                        </div>
                                        <!--fim jessica -->

                                        <!--juliana-->
                                        <div id="sobre_ferramentas_de_opacidade_das_camadas" style="display: none;">
                                            <p>
                                                A ferramenta de opacidade do SIGA é uma simples ferramenta visual que controla o nível de
                                                    transparência de um elemento. Pense na ferramenta de opacidade como um filtro que você aplica quando
                                                    quer que algo se torne <b>mais ou menos visível</b>.<br />
                                            </p>
                                        </div>

                                        <div id="sobre_impressao_cancelada_1" style="display: none;">
                                            <p>
                                                A ferramenta de <b>impressão do SIGA</b> está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> exibida no mapa.
                                            </p>
                                        </div>

                                        <div id="sobre_impressao_cancelada_2" style="display: none;">
                                            <p>
                                                A ferramenta de <b>impressão do SIGA</b> está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> presente em seu
                                                    mapa.
                                            </p>
                                        </div>

                                        <div id="sobre_impressao_de_mapas" style="display: none;">
                                            <p>
                                                A ferramenta de <b>impressão do SIGA </b>está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> presente em seu
                                                    mapa.
                                            </p>
                                        </div>
                                        <!--fim juliana-->

                                        <!--nicolas-->
                                        <div id="sobre_pagina_inicial" style="display: none;">
                                            <p>
                                                A página inicial do SIGA é um portal centrado em um mapa interativo de Santo André. 
                                                Nele, você pode pesquisar endereços e visualizar diversas camadas de informações públicas, 
                                                como escolas, unidades de saúde e dados de zoneamento. É a ferramenta ideal para explorar a cidade e seus serviços de forma visual.
                                            </p>
                                        </div>

                                        <div id="sobre_metadados_abre_facil" style="display: none;">
                                            <p>
                                                A função <b>Metadados</b> do SIGA de Santo André serve para mostrar <b>informações detalhadas</b>
                                                sobre os <b>dados
                                                        geográficos
                                                </b>disponíveis na plataforma. Quando você acessa uma camada de mapa, como por
                                                    exemplo
                                                    áreas verdes, zoneamento urbano ou rede de transporte, os metadados explicam de onde esses dados
                                                    vieram, quando foram criados ou atualizados,
                                                    qual é a escala usada, e para que finalidade eles foram produzidos.
                                            </p>
                                        </div>

                                        <div id="sobre_ordenacao_das_camadas" style="display: none;">
                                            <p>
                                                A <b>ordenação de camadas</b> no SIGA de Santo André serve para escolher a <b>ordem</b> em que as
                                                    informações
                                                    aparecem no mapa. Você pode decidir qual camada
                                                    fica por cima e qual fica por baixo, facilitando a visualização dos dados que você precisa.
                                            </p>
                                        </div>

                                        <div id="sobre_menu_de_ajuda" style="display: none;">
                                            <p>
                                                O <b>Menu de Ajuda</b> no SIGA é uma ferramenta valiosa que oferece diversos recursos para auxiliar
                                                    os
                                                    usuários, desde guias detalhados até glossários e vídeos tutoriais.
                                            </p>
                                        </div>
                                        <!--fim nicolas-->

                                        <!--começo yasmin-->
                                        <div id="sobre_informacao_de_interferencia_de_outras_camadas" style="display: none;">
                                            <p>
                                                Essa ferramenta do site Siga é utilizada para analisar camadas que se sobrepõem. Ela mostra se a
                                                    área que
                                                    você pesquisou, como um terreno ou lote, está em uma zona fiscal específica ou próxima a algum
                                                    equipamento
                                                    público cadastrado.
                                            </p>
                                        </div>

                                        <div id="sobre_localizacao_em_tempo_real_no_mapa" style="display: none;">
                                            <p>
                                                No mapa do SIGA Santo André (Sistema de Informações Geográficas Andreense), a
                                                    expressão <b>"localização em tempo real"</b> se refere à capacidade de exibir dados
                                                    georreferenciados que são atualizados dinamicamente, ou seja, que refletem a
                                                    <b>situação atual de determinados elementos na cidade.</b>
                                            </p>
                                        </div>

                                        <div id="sobre_mapas_comparativos" style="display: none;">
                                            <p>
                                                A ferramenta de mapas comparativos do SIGA é ótima para analisar a evolução de uma cidade,
                                                    permitindo
                                                    que você compare dois mapas lado a lado na mesma tela. É uma forma eficiente e prática de acompanhar
                                                    o desenvolvimento de uma cidade ao longo do tempo.
                                            </p>
                                        </div>

                                        <div id="sobre_medida_linear_e_area" style="display: none;">
                                            <p>
                                                A ferramenta de medição do SIGA serve para medir distâncias em metros e para calcular a área em
                                                    metros
                                                    quadrados. É útil tanto para empresas quanto para pessoas físicas, ajudando no planejamento, tomada
                                                    de
                                                    decisão e verificação de informações geográficas.
                                            </p>
                                        </div>
                                        <!--fim yasmin-->

                                    </div>
                                    <video id="videoAula" class="col-50" controls controlslist="nodownload" style="width: 500px"></video>
                                </div>
                            </div>

                            <div id="passoApasso" style="border-radius: 20px; margin-top: 20px;">

                                <p class="Titulo" style="font-size: 26px; border-bottom: 1px solid #ccc;">Passo a Passo</p>
                                <!--começo alice-->
                                <div id="acessar_inde" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Acessar INDE </p>
                                            <p></p>
                                            <p>
                                                Para ter acesso a uma vasta gama de dados geoespaciais, como mapas, imagens de satélite e
                                                    informações
                                                    geográficas de diversas instituições do governo brasileiro, você pode acessar a <b>Infraestrutura
                                                        Nacional
                                                        de Dados Espaciais (INDE).
                                                    </b>
                                            </p>
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/acessar inde imagem 2.PNG" alt="imagem 2" style="max-width: 490px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2- Utilização da Ferramenta "Metadados".</p>
                                            <p>
                                                Quando você clica em "Metadados das camadas na INDE", você é direcionado aos catálogos do Siga.
                                                    Pense nos metadados como as "informações sobre os dados". Eles não são os mapas ou imagens em si,
                                                    mas sim os dados que os descrevem.
                                            </p>
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/acessar inde imagem 1.PNG" alt="img 1" style="max-width: 490px;">
                                            </div>
                                            <br />
                                            </br>
                                            <br />
                                            <p>
                                                Para mexer no "Metadados" é algo bem simples de fazer, basta você clicar na barra de pesquisa abaizo
                                                    do
                                                    nome
                                                    do site, e você já consegue buscar informações que deseja saber sobre os parques e alguns outros
                                                    lugares.
                                            </p>
                                            <div class="img04">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/acessar inde imagem 5.PNG" alt="img 5" style="max-width: 550px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Utilização da Ferramenta "Visualizar".</p>
                                            <p>
                                                Volte à página principal, clique em "Visualizador de mapas da INDE", o botão que fica abaixo de
                                                    "Metadados".<br />
                                                Você será direcionado para uma página onde poderá explorar os mapas e as principais informações
                                                    geográficas. Clique no ícone do "+", localizado na lateral direita do site.
                                            </p>
                                            <br />
                                            </br>
                                            <p>
                                                Agora, você pode adicionar ou pesquisar camadas de sua preferência. Esta funcionalidade é útil para
                                                    ter
                                                    informações detalhadas sobre diferentes locais e para uma melhor visualização e localização no mapa.
                                            </p>
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/acessar inde imagem 3.PNG" alt="Ícone de mais na lateral"
                                                    style="max-width: 490px;">
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="aproximacao_na_camada" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">Aproximação na Camada</p>
                                            <p>
                                                Essa funcionalidade ajuda os usuários a explorar os dados com mais precisão,facilitando análises
                                                    urbanas,
                                                    pesquisas acadêmicas ou até mesmo consultas cotidianas sobre serviços públicos.
                                            </p>

                                            <br />

                                            <p class="PassoPassoSub">1 - Abra o menu lateral de temas do SIGA</p>
                                            <p>
                                                O menu de temas do SIGA fica na lateral esquerda do site. No canto superior, você verá este ícone:
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 1.PNG" alt="imagem 2" style="max-width: 490px;">
                                                clique nele, e ele abrirá o filtro de temas/assuntos do SIGA. Em seguida selecione a opção
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 4.PNG" alt="imagem 2" style="max-width: 490px;">e
                                                    clique no
                                                    sinal
                                                    de
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 2.PNG" alt="imagem 2" style="max-width: 490px;">
                                                ao
                                                    lado.
                                            </p>
                                            <br />


                                            <p class="PassoPassoSub">2 - Selecione o + novamente</p>
                                            <p>
                                                Após clicar no sinal de "+" ao lado de "Cadastro Fiscal", será exibida uma lista com
                                                    subcategorias ou opções adicionais.

                                                    Em seguida, clique no próximo sinal de "+" correspondente à opção desejada — esse passo serve
                                                    para expandir ainda mais a hierarquia de dados ou categorias disponíveis.
                                                    <br />
                                                Ao fazer isso, você verá novas opções relacionadas, como "Lotes" e "Setores".<br />
                                                <div class="img02">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 7.PNG" alt="imagem 2"
                                                        style="max-width: 400px;">
                                                </div>
                                                <br />
                                                </br>

                                                <p>
                                                    Escolha o lote e o setor que deseja consultar ou editar, clicando sobre eles. Isso permitirá que
                                                    você visualize ou manipule as informações específicas de determinada área fiscal do
                                                    sistema.<br />
                                                    Esse processo de navegação por meio dos sinais de "+" é comum em sistemas baseados em árvore
                                                    (treeview), permitindo que você acesse dados organizados de forma hierárquica, de maneira
                                                    intuitiva e estruturada.<br />
                                                </p>

                                                <p class="PassoPassoSub">3 - Opacidade da Camada</p>
                                                <p>
                                                    Para ajustar a opacidade da camada, localize o controle ao lado do nome da camada no painel, que
                                                    pode ser um ícone de deslizante ou campo numérico.
                                                    Clique neste ícone:
                                                        <br />
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 5.PNG" alt="imagem 2" style="max-width: 490px;">
                                                    Para mostrar um controle deslizante, arraste o controle para a esquerda ou direita para diminuir ou
                                                    aumentar a transparência, ou
                                                    digite um valor entre 0% e 100%.
                                                    A alteração será aplicada automaticamente.
                                                </p>
                                                <div class="img02">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Aproximação na camada 6.PNG" alt="imagem 2"
                                                        style="max-width: 390px;">
                                                </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="busca_por_bairro_e_logradouro" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">Busca por Bairro e Logradouro</p>
                                            <p>
                                                <b>Busca por Bairro e Logradouro</b> no site do SIGA de Santo André
                                                    permite que você encontre informações georreferenciadas sobre a cidade,
                                                    facilitando o acesso a dados oficiais sobre bairros, logradouros (como ruas e avenidas), e outros
                                                    elementos urbanos
                                                    <br />
                                            </p>

                                            <br />
                                            </br>

                                            <p class="PassoPassoSub">1 - Acesse a página principal do SIGA. </p>
                                            <p>
                                                Ao abrir o site do SIGA, clique em um dos mapas que escolher que atomaticamente ele te mandara para
                                                    o mapa escolhido.<br />
                                                Quando clicar, ele vai te direcionar a uma nova página, que tera o mapa e umas informações na
                                                    lateral esquerda.
                                                    <br />
                                                Quando aparecer os ícone na lateral, clique no ícone da lupa:
                                                    <br />
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Busca por Bairro e Logradouro - img 1.PNG" alt=""
                                                    class="img-menu-lateral">
                                                <br />
                                                Este ícone serve para para realizar pesquisas por endereços específicos dentro do mapa.
                                            </p>
                                            <br />
                                            </br>

                                            <p class="PassoPassoSub">2 - Pesquisar por bairro e logradouro </p>
                                            <p>
                                                Com o ícone aberto ele mostra alguns campos para você preencher da maneira que desejar.<br />
                                                Ele permite que você coloque bairros ou logradouro que deseja procurar no mapa, para saber de
                                                    informações espesificas.
                                                    <br />
                                                <div class="img01">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Busca por Bairro e Logradouro - img 2.PNG" alt="imagem 2"
                                                        style="max-width: 400px;">
                                                </div>
                                            </p>

                                            <br />
                                            </br>

                                            <p class="PassoPassoSub">3 - Dicas para uso </p>
                                            <p>
                                                <b>Para Pessoas Físicas:</b>
                                                A ferramenta é ótima para quem quer comprar,
                                                    alugar ou simplesmente conhecer melhor uma área. Ela permite verificar dados de imóveis,
                                                    pesquisar bairros e consultar informações fiscais de forma simples.
                                                    <br />
                                                <p>
                                                    <b>Para Empresas:</b>
                                                    Imobiliárias, construtoras e empreendedores podem usá-la para fazer análise de mercado e verificar a
                                                    viabilidade de negócios.
                                                    Já as empresas de logística conseguem otimizar suas rotas de entrega.
                                                </p>
                                        </div>
                                    </div>
                                </div>

                                <div id="base_para_camadas" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">

                                            <p class="PassoPassoSub">Busca por Bairro e Logradouro</p>
                                            <p>
                                                A Base para Camadas no SIGA de Santo André é a <b>estrutura fundamental do mapa.</b>
                                                Ela funciona como o "chão" ou a referência principal, contendo informações geográficas básicas e
                                                    estáveis, como:
                                            </p>
                                            <b>Ruas e avenidas;</b>
                                            <br />
                                            <b>Rios e córregos;</b>
                                            <br />
                                            <b>Limites de cada bairro.</b>
                                            </ul>
                                                <br />
                                            <p>
                                            </p>

                                            <br />
                                            </br>

                                            <p class="PassoPassoSub">1- Acesse a página principal do SIGA. </p>
                                            <p>
                                                Ao abrir o site do SIGA, clique em um dos mapas disponíveis. Automaticamente, você será
                                                    direcionado
                                                    para o mapa escolhido.
                                                    Ao clicar, uma nova página será aberta, exibindo o mapa e algumas informações na lateral
                                                    esquerda.
                                                    Clique no ícone:
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/bases para camadas - img 1.PNG" alt="imagem 2" style="max-width: 20px;">
                                                Ele serve para você selecionar as camadas que deseja aplicar no mapa, de acordo com as
                                                    informações
                                                    que precisa.
                                            </p>


                                            <br />
                                            </br>

                                            <p class="PassoPassoSub">2 - Bases </p>
                                            <p>
                                                Ao clicar no ícone de tema, uma barra lateral será exibida, mostrando as opções de camadas que você
                                                    pode
                                                    adicionar ao seu mapa.<br />
                                                Vá até a parte de baixo e clique em:<br />
                                                <div class="img04">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/bases para camadas - img 2.PNG" alt="imagem 2"
                                                        style="max-width: 490px;">
                                                </div>
                                                <br />
                                                <p>
                                                    O ícone é uma ferramenta poderosa e multifuncional dentro do visualizador de mapas. Ele
                                                    serve, essencialmente, para mudar o estilo de visualização do mapa, oferecendo a flexibilidade de
                                                    adaptá-lo às suas necessidades e preferências.

                                                    Com essa funcionalidade, você não está limitado a uma única representação gráfica. É possível
                                                    alternar
                                                    entre diferentes estilos, como, por exemplo, um mapa com foco em ruas e limites de terrenos ou uma
                                                    visão
                                                    com detalhes de vegetação e elevações.
                                                </p>
                                            </p>
                                        </div>
                                    </div>
                                </div>
                                <!--fim alice-->

                                <!--arthur-->
                                <div id="busca_por_equipamento" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">1- Busca por Equipamento </p>
                                            <p>
                                                Com o busca por equipamento, você consegue localizar qualquer equipamento dentro de Santo André,
                                                    basta entrar no site, clicar em "Visualizador de Mapas" e depois em "Busca por Equipamento"
                                                    <br />
                                                <br />
                                                Ele é muito importante, pois existem muitas pessoas que não conhecem ou são novas em Santo André,
                                                    com essa ferramenta, elas conseguem localizar os locais que desejam com mais facilidade
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Busca_Por_Equipamento_01.png" alt="img01" />
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2- Buscar Um Equipamento</p>
                                            <div class="img-text-row">
                                                <p>
                                                    Ao clicar em busca por equipamento,<br />
                                                    você pode escolher entre algumas categorias, sendo elas:<br />
                                                    <br />
                                                    Assistência Social e Cidadania;<br />
                                                    Conselhos;<br />
                                                    Cultura e Lazer;<br />
                                                    Educação;<br />
                                                    Esporte e Práticas Esportivas;<br />
                                                    Saúde;<br />
                                                    Segurança Pública (exceto os Hidrantes);<br />
                                                    Serviços aos Cidadãos.<br />
                                                    <br />
                                                    Escolha um de sua preferência e então clique em "buscar"
                                                </p>
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Busca_Por_Equipamento_02.png" alt="img02" />
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Resultado Da Busca</p>
                                            <p>
                                                Após buscar, ele te trará algumas informações sobre o local desejado, como:
                                                    <br />
                                                nome;
                                                    <br />
                                                endereço;<br />
                                                telefone;<br />
                                                funcionamento;<br />
                                                classificação fiscal;<br />
                                                bairro;<br />
                                                entre outros.
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Busca_Por_Equipamento_03.png" alt="img03" style="max-width: 550px;" />
                                            </div>

                                            <br />
                                            <div class="info">
                                                (as informações podem variar de acordo com o local escolhido)
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="busca_por_latitude_longitude_e_pluscode" style="display: none;">
                                    <div class="container">
                                        <div class="passo">

                                            <p class="PassoPassoSub">1- Busca por Latitude/Longitude e Endereço Fiscal</p>
                                            <p style="float: left;">
                                                Este é o mapa de Busca por Latitude/Longitude e Endereço Fiscal da Prefeitura de Santo André, onde
                                                    você
                                                    pode procurar localizações usando
                                                    coordenadas (latitude e longitude),endereço, endereço digital ou clicar no mapa para encontrar sua
                                                    lozalização.
                                                    <br />
                                                <br />
                                                Nesta imagem, colocamos coordenadas especificas e o mapa nos apresenta o local exato dentro de Santo
                                                    André.

                                                    Também existem outras ferramentas que você pode utilizar, como o zoom, medir distância e outras
                                                    informações no
                                                    mapa.

                                            </p>
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/busca_por_latitude_longitude_endereço_fiscal_01.png" alt="img01"
                                                    style="float: right;">
                                            </div>

                                            <p>
                                                <i>
                                                    <strong>
                                                        <br />
                                                        <br />
                                                        <br />
                                                        <br />
                                                        <br />
                                                        Para acessar, entre no SIGA Santo André e clique na opção "Visualizador de Mapas"<br />
                                                        "Busca por Lat
                                                            Long/endereço digital"
                                                            <br />
                                                        e escolha um endereço de sua preferencia.
                                                            <br />
                                                        <br />
                                                        Após escolhido, clique em "buscar"
                                                            <br />
                                                        <br />

                                                        <br />
                                                    </strong>
                                                </i>
                                            </p>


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
                                            <br />
                                            <br />
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2- Pesquisar usando Latitude e Longitude </p>
                                            <p>
                                                Após clicar em "buscar", o SIGA nos
                                                    mostra a área específica dentro da cidade
                                                    e o ponto, exatamente na coordenada que inserimos anteriormente,<br />
                                            </p>
                                            <div class="info">
                                                (nesse caso - próximo a Avenida
                                                    Portugal e da Rua Dona Elisa Flaquer).
                                            </div>
                                            <p>
                                                Ele também nos mostra outras informações sobre ele. como o Endereço Digital, que é um código, usado
                                                    para
                                                    identificar esse
                                                    local no sistema
                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/busca_por_latitude_longitude_endereço_fiscal_02.png" alt="img02">
                                            </div>


                                            <br />
                                            <br />
                                            <p class="PassoPassoSub">3- Pesquisar por Endereço </p>
                                            <p>
                                                É possivel também utilizar o endereço para achar o local desejado no mapa!
                                            </br>
                                            para isso, utilizamos a ferramenta "Pesquisar por Endereço", apenas insira o nome da
                                                    rua e o número, por exemplo: Rua Carlota Joaquina, nº 1 e clique em "buscar".
                                                    <br />
                                                Após isso, o SIGA encontrará a localização exata no mapa e mostrará algumas informações sobre ele.
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/busca_por_latitude_longitude_endereço_fiscal_03.png" alt="img03">
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="catalogo_de_camadas" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">1- Catálogo de Camadas</p>
                                            <p>
                                                O catálogo de camadas apresenta algumas informações sobre a cidade de Santo André.
                                                    <br />
                                                Por exemplo: densidade populacional, infraestrutura das casas (água, esgoto, luz...), e mais.
                                            </p>


                                            <p>
                                                <i>
                                                    <strong>Para acessar, entre no site do SIGA,
                                                            então clique em "Catálogo"
                                                            E escolha uma camada de sua preferência.
                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Catálogo_De_Camadas_01.png" alt="img01">
                                            </div>
                                            <br />

                                            <div class="info">
                                                (Caso não encontre, você pode usar uma das ferramentas de pesquisa, como o "Tema", "Camada",
                                                    "Responsável" e
                                                    "Palavra Chave")
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2- Dados de Camada </p>
                                            <p>
                                                Ao escolher uma camada, você será redirecionado á página de detalhes da camada escolhida, nesse
                                                    exemplo,
                                                    ela mostra onde ficam os CREAS (centros de
                                                    assistência social).
                                                    <br />
                                                Ele também te informa a data em que a coluna foi atualizada, algumas opções para fazer o download do
                                                    arquivo, o setor responsável,
                                                    a localização desses serviços sociais (em Santo André) e um breve resumo sobre ele.
                                                    <br />
                                                <br />

                                                <div class="info">
                                                    (Escolha uma forma de download de sua preferência para continuar)
                                                </div>


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Catálogo_De_Camadas_02.png" alt="img02">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Informações Técnicas</p>
                                            <p style="float: left;">
                                                após fazer o download (neste caso PDF)
                                                    <br />
                                                ele te mostrará algumas informações técnicas,

                                                    por exemplo:
                                                    <br />
                                                <br />
                                                Identificação;
                                                    <br />
                                                Palavras Chave;
                                                    <br />
                                                Extenção Geográfica;
                                                    <br />
                                                Declaração de Qualidade;
                                                    <br />
                                                Responsável;
                                                    <br />
                                                Status;
                                                    <br />
                                                E um resumo sobre o tema.
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Catálogo_De_Camadas_03.png" alt="img03" style="max-width: 450px;">
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="como_colocar_titulo_no_mapa_impresso" style="display: none;">
                                    <div class="container">
                                        <div class="passo">

                                            <p class="PassoPassoSub">1- Como colocar Título no Mapa Impresso</p>
                                            <p>
                                                Para adicionar um título ao mapa impresso, acesse o SIGA Santo André e clique na opção “Visualizador
                                                    de
                                                    Mapas”.
                                                    Em seguida, abra a aba “Temas Disponíveis” e selecione o tema de sua preferência.
                                            </p>

                                            <div class="img04">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/como_colocar_titulo_no_mapa_impresso_04.png" alt="img04"
                                                    style="max-width: 450px; float: right;">
                                            </div>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/como_colocar_titulo_no_mapa_impresso_01.png" alt="img01"
                                                    style="max-width: 330px; float: none;">
                                            </div>

                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2-Entrar Na Aba Imprimir </p>
                                            <p>
                                                Depois de selecionar o tema, o mapa será exibido como mostra a imagem abaixo.
                                                    Feche a aba “Temas” e clique na aba “Imprimir” para continuar.

                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/como_colocar_titulo_no_mapa_impresso_02.png" alt="img02"
                                                    style="max-width: 600px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3-Mudar o Título </p>
                                            <p>
                                                Agora, personalize o título do mapa conforme desejar.
                                                    Nesta aba, também é possível ajustar outras configurações, como:
                                                    <br />
                                                Tamanho da folha
                                                    <br />
                                                Margens
                                                    <br />
                                                Escala
                                                    <br />
                                                Legenda
                                                    <br />
                                                Entre outros elementos do layout
                                                    <br />
                                                <br />
                                                Após concluir as edições, clique em “Salvar como...” e escolha o formato desejado para exportar o
                                                    mapa.

                                                    <br />
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/como_colocar_titulo_no_mapa_impresso_04.png" alt="img03">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!--fim arthur-->

                                <!--incio jessica-->
                                <div id="conectar_wms_no_siga" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Abrir "Habilita/Desabilita Serviços WMS"</p>
                                            <p>
                                                A função "Habilita/Desabilita Serviços WMS" é uma ferramenta administrativa disponível no
                                                    sistema SIGA, voltada para o controle e
                                                    gerenciamento dos serviços do módulo WMS.
                                                    Essa funcionalidade permite ativar ou desativar, de forma prática e segura,
                                                    serviços específicos utilizados no gerenciamento de operações logísticas e de armazém.
                                                    <br />
                                                <br />
                                                Para utilizar a função "Habilita/Desabilita Serviços WMS", acesse o site do SIGA com seu login e
                                                    senha.
                                                    Após entrar, localize o menu à esquerda da tela.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 1.PNG"
                                                        alt="" class="img-menu-lateral">
                                                Nele, você encontrará a opção "Habilita/Desabilita Serviços WMS". Clique nessa opção para abrir a
                                                    tela
                                                    de controle dos serviços do WMS.
                                                    <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>Por fim, clique no botão "Buscar" para visualizar os resultados da pesquisa.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 9.PNG" alt="img01" style="max-width: 450px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                <!--  (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André" logo
                                                    acima.).-->
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Clique para escolher o serviço WMS </p>
                                            <p>
                                                Após acessar a função "Habilita/Desabilita Serviços WMS" no SIGA, você verá uma lista de serviços
                                                    disponíveis.
                                                    Para selecionar um serviço específico, clique na caixa suspensa ao lado
                                                    do campo "Serviço WMS" ou "URL". Na lista que aparecerá, escolha a opção "UFABC" para continuar.
                                                    Assim como o exemplo da imagem abaixo.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 2.PNG" alt="img02" style="max-width: 150px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Escolha a opção de SA</p>
                                            <p style="float: left;">
                                                Após selecionar a opção "UFABC", será exibida uma lista com várias opções de serviços.
                                                    Nessa lista, localize e clique na opção chamada
                                                    "Aptidao_a_Urbanizacao_SA". Em seguida, clique no botão "Carregar" para prosseguir.



                                                    <!--
                                                    por exemplo:
                                                    <br />
                                                    <br />
                                                    Identificação;
                                                    <br />
                                                    Palavras Chave;
                                                    <br />
                                                    Extenção Geográfica;
                                                    <br />
                                                    Declaração de Qualidade;
                                                    <br />
                                                    Responsável;
                                                    <br />
                                                    Status;
                                                    <br />
                                                    E um resumo sobre o tema.-->
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 3.PNG" alt="img03" style="max-width: 450px;">
                                            </div>
                                            <br />
                                            <br />
                                            <br />
                                            <p class="PassoPassoSub">4- Pronto! </p>
                                            <p>
                                                Agora que você conectou o WMS ao SIGA, caso queira remover essa conexão,
                                                    basta acessar o menu lateral do SIGA. Clique no ícone correspondente à função de gerenciamento de
                                                    serviços
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 7.PNG" alt="" class="img-menu-lateral">
                                                Na tela que abrir, role para baixo até encontrar a opção que você ativou anteriormente.
                                                    Ao lado dessa opção, haverá um botão ou caixa que indica que o serviço está ativo.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 6.PNG" alt="" class="img-menu-lateral">
                                                <br />
                                                Clique nessa opção para desmarcar e desativar o serviço. Após isso, o WMS estará desconectado do
                                                    SIGA.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img04">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Conectar WMS no SIGA 4.PNG" alt="img04" style="max-width: 350px;">
                                            </div>


                                        </div>
                                    </div>
                                </div>

                                <div id="consulta_classificacao_fiscal" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Clique na lupa:</p>
                                            <p>
                                                No site do SIGA, localize e clique no ícone no canto esquerdo da tela para acessar a função de
                                                    pesquisa.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Consulta com classificação fiscal 1.PNG" alt="" class="img-menu-lateral">
                                                Na tela que abrir, você verá campos para preencher com o número do Setor, da Quadra e do Lote
                                                    que deseja pesquisar. Preencha esses campos com as informações correspondentes. Após preencher,
                                                    selecione a opção "Mostrar apenas o lote pesquisado" ou outra de sua preferência,
                                                    conforme necessário.
                                                    <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>Por fim, clique no botão "Buscar" para visualizar os resultados da pesquisa.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Consulta com classificação fiscal 2.PNG" alt="img03" style="max-width: 450px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André"
                                                    logo
                                                    acima.).
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Confira o campo. </p>
                                            <p>
                                                Após realizar a busca pelo setor, quadra e lote desejados, o sistema exibirá uma lista com os
                                                    resultados correspondentes. Nessa lista, localize o lote específico que você deseja consultar.
                                                    Para visualizar informações mais detalhadas sobre esse lote, basta clicar diretamente sobre ele.
                                                    Ao fazer isso, clique na opção "Clique aqui" para ver mais informações.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Consulta com classificação fiscal 4.PNG" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Imprima a foto do seu lote.</p>
                                            <p style="float: left;">
                                                Para imprimir a foto ou os detalhes do seu lote no SIGA, clique em "Clique aqui para imprimir"
                                                    logo abaixo do botão "Buscar". Na janela de visualização que abrir, ajuste a imagem conforme
                                                    necessário. Depois, clique em "Imprimir" para abrir a janela de impressão.
                                                    Escolha a impressora desejada e clique em "Imprimir" para finalizar.



                                                    <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Consulta com classificação fiscal 10.PNG" alt="img03"
                                                        style="max-width: 450px;">
                                                </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="consulta_classificacao_fiscal_com_infraestrutura" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Abra o menu lateral do SIGA</p>
                                            <p>
                                                Após fazer login no SIGA, localize o menu lateral à esquerda da tela. Dentro desse menu,
                                                    procure pela opção com o ícone de lupa.
                                                    Clique nesse ícone para acessar a ferramenta de Busca por classicação Fiscal.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/consulta classificação fiscal com infraestrutura.PNG" alt="" class="">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>Depois de acessar a tela de busca, digite os números do Setor, Quadra e Lote que deseja
                                                            consultar.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/consulta classificação fiscal com infraestrutura 5.PNG" alt="img01"
                                                    style="max-width: 350px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André"
                                                    logo acima.).
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Selecione "Mostrar Infraestrutura" </p>
                                            <p>
                                                Logo abaixo dos campos de busca, marque a opção "Mostrar Infraestrutura"
                                                    para incluir essas informações nos resultados.
                                                    Por fim, clique no botão "Buscar" para visualizar os dados do lote.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/consulta classificação fiscal com infraestrutura 3.PNG" alt="img02"
                                                    style="max-width: 450px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Confira o lote.</p>
                                            <p style="float: left;">
                                                Assim que o lote for carregado na tela, verifique se as informações exibidas
                                                    correspondem ao lote que você pesquisou. Certifique-se também de que o filtro foi
                                                    aplicado corretamente, conforme mostrado no exemplo da imagem abaixo.
                                                    Isso garante que os dados apresentados estejam completos e atualizados.



                                                    <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/consulta classificação fiscal com infraestrutura 4.PNG" alt="img03"
                                                        style="max-width: 450px;">
                                                </div>
                                        </div>
                                    </div>


                                </div>

                                <div id="ferramentas_de_opacidade_das_bases" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Abrir menu lateral</p>
                                            <p>
                                                Para iniciar, clique no menu lateral no canto esquerdo da tela e clique no ícone de "Temas
                                                    Disponíveis":
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Ferramenta de Opacidade das Bases 1.PNG" alt=""
                                                        class="img-menu-lateral">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>Em seguida selecione a opção "Distritos" assim como o exemplo abaixo:
                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Ferramenta de Opacidade das Bases 2.PNG" alt="img01" style="max-width: 450px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                (Caso não encontre, você pode usar a ferramenta de pesquisa acima "Pesquisar Camadas").
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Ajuste a opacidade </p>
                                            <p>
                                                Para ajustar a opacidade das bases no SIGA, clique no ícone de configurações,
                                                    localizado na parte lateral da tela.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Ferramenta de Opacidade das Bases 3.png" alt="" class="img-menu-lateral">
                                                Na janela que se abrir, você verá uma lista de camadas
                                                    disponíveis. Ao lado de cada camada, há um controle
                                                    deslizante que permite ajustar a opacidade. Deslize para a esquerda ou para
                                                    a direita para diminuir ou aumentar a transparência da camada, conforme sua preferência.
                                                    Isso facilita a visualização das informações sobrepostas no mapa.
                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Ferramenta de Opacidade das Bases 4.PNG" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Exemplo</p>
                                            <p style="float: left;">
                                                A seguir, apresento um exemplo de como
                                                    <br />
                                                a visualização ficará após o ajuste da opacidade das bases.



                                                    <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Ferramenta de Opacidade das Bases 5.PNG" alt="img03" style="max-width: 450px;">
                                                </div>
                                        </div>
                                    </div>
                                </div>
                                <!--fim jessica -->

                                <!--juliana-->
                                <div id="ferramentas_de_opacidade_das_camadas" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p>
                                                A ferramenta de opacidade do SIGA é uma simples ferramenta visual que controla o nível de
                                                    transparência de um elemento. Pense na ferramenta de opacidade como um filtro que você aplica quando
                                                    quer que algo se torne <b>mais ou menos visível</b>.<br />
                                            </p>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">1- Abra o menu lateral de temas do SIGA</p>
                                            <p>
                                                O menu lateral de temas do SIGA está localizado na parte esquerda do site. Lá na parte
                                                    superior, você observará este ícone:
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/ferramenta de opacidade das camadas 1.png"
                                                        alt="img01">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>clique nele, e ele abrirá o filtro de temas/assuntos do SIGA.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <!--  <div class="img03">
                                                    <img src="./assets/img/Consulta com classificação fiscal 2.PNG" alt="img03"   style=" max-width: 450px;">
                                                </div>-->
                                            <br />

                                            <div class="info">
                                                (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André"
                                                    logo
                                                    acima.).
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Selecione a camada </p>
                                            <p>
                                                Ao clicar no ícone e acessar a aba das camadas, você precisa selecionar qual
                                                    camada gostaria de visualizar no mapa, para assim acessar a ferramenta de opacidade do SIGA.
                                                    Neste exemplo, utilizaremos a camada de limites.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/ferramenta de opacidade das camadas 2.png" alt="img02"
                                                    style="max-width: 350px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Abra a Ferramenta de Opacidade</p>
                                            <p style="float: left;">
                                                Depois de escolher em qual camada você irá utilizar a ferramenta de opacidade,
                                                    clique no ícone circulado na imagem ao lado. Ele abrirá a ferramenta de opacidade.



                                                    <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/ferramenta de opacidade das camadas 3.png" alt="img03"
                                                        style="max-width: 450px;">
                                                </div>
                                                <p class="PassoPassoSub">4- Utilização da Ferramenta </p>
                                                <p>
                                                    Após clicar nesse ícone, você terá acesso à ferramenta de opacidade.
                                                        <br />
                                                    Será possível definir o quão visível sua camada ficará. Basta arrastar o controle
                                                    deslizante de opacidade.

                                                    <br />
                                                    <br />

                                                    <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->
                                                </p>
                                                <div class="img02">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/ferramenta de opacidade das camadas 4.png" alt="img02"
                                                        style="max-width: 250px;">
                                                </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="impressao_cancelada_1" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p>
                                                A ferramenta de <b>impressão do SIGA</b> está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> exibida no mapa.
                                            </p>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">1- Como Utilizar</p>
                                            <p>
                                                Para acessar a ferramenta de impressão, primeiro vá até a aba "Busca por Classificação Fiscal". Para
                                                    isso, clique no
                                                    menu lateral
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao cancelada 1.png" alt="" class="">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>E procure por este ícone:


                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao cancelada 2.png" alt="img01" style="max-width: 150px;">
                                            </div>
                                            <br />
                                            <p>
                                                Ao clicar nesse ícone, uma aba se abrirá no lado esquerdo da tela. Com essa aba aberta, você poderá
                                                    digitar o setor, quadra e lote, e então clicar em "Buscar". O SIGA o direcionará para a localização
                                                    desejada.
                                            </p>
                                            <br />

                                            <!-- <div class="info">
                                                    (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André" logo acima.).
                                                </div> -->


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Ferramenta de Impressão </p>
                                            <p>
                                                Ao ser direcionado para a localização e o resultado for carregado na tela, será exibido o botão
                                                    <strong>"Clique aqui para imprimir"</strong>.<br />
                                                Se estiver tudo certo com o seu navegador, um quadrado azul aparecerá na tela para que você
                                                    possa direcioná-lo para a parte do mapa que deseja imprimir.<br />
                                                Porém, se o zoom da tela do seu computador estiver maior que 100%, uma mensagem de aviso será
                                                    exibida. Nesse caso, acesse o menu do navegador, vá até a opção "Zoom" e ajuste para 100%.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao cancelada 3.png" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Como Evitar Problemas</p>
                                            <p style="float: left;">
                                                Para evitar esse problema, antes de clicar em "Imprimir", verifique se a tela do seu computador
                                                    está com zoom igual ou inferior a 100%.<br />
                                                Uma maneira fácil de verificar isso é clicar nos três pontinhos no canto superior direito do
                                                    navegador. No menu que será exibido, localize a opção "Zoom" e confira o valor.<br />
                                                Se o zoom estiver maior que 100%, diminua-o. Outra forma de ajustar rapidamente é pressionar as
                                                    teclas <strong>Ctrl</strong> e <strong>-</strong> ao mesmo tempo para reduzir o zoom da tela.


                                                    <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressão cancelada 4.png" alt="img03" style="max-width: 450px;">
                                                </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="impressao_cancelada_2" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p>
                                                A ferramenta de <b>impressão do SIGA</b> está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> presente em seu
                                                    mapa.
                                            </p>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">1- Como Utilizar</p>
                                            <p>
                                                Para acessar a ferramenta de impressão, primeiro acesse a aba "Busca por Classificação Fiscal". Para
                                                    isso, clique no
                                                    menu lateral
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao cancelada 2.1.png" alt="" class="">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>E procure por este ícone:

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao cancelada 2.2.png" alt="img01" style="max-width: 150px;">
                                            </div>
                                            <br />

                                            <!-- <div class="info">
                                                    (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André" logo acima.).
                                                </div>-->
                                            <br />
                                            <p>
                                                Ao clicar nesse ícone, uma aba será aberta do lado esquerdo da tela. Com essa aba aberta, você poderá
                                                    digitar o setor, quadra e lote e clicar em "Buscar".
                                                    O SIGA então o direcionará para a localização correspondente.
                                            </p>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Impressão e Problemas Comuns </p>
                                            <p>
                                                Ao ser direcionado para a localização e o resultado for carregado, será exibido o botão
                                                    <strong>"Clique aqui para imprimir"</strong>.<br />
                                                Se estiver tudo certo com seu navegador, um quadrado azul aparecerá na tela, permitindo que você
                                                    direcione a área do mapa que deseja imprimir.<br />
                                                Porém, se o zoom da tela do seu computador estiver maior que 100%, uma mensagem de aviso será
                                                    exibida.
                                                    Para corrigir, abra o menu do navegador e vá até a opção de zoom para ajustar.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressão cancelada 2.3.png" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Como Evitar o Problema</p>
                                            <p style="float: left;">
                                                Uma forma de evitar esse problema é ajustando o zoom diretamente no navegador, acessando as
                                                    configurações e definindo o zoom para 100%.<br />
                                                Outra alternativa é ajustar o zoom nas configurações do próprio computador. Para isso:
                                                    <br />
                                                <br />
                                                - Vá em <strong>Configurações</strong><br />
                                                - Clique em <strong>Sistema</strong><br />
                                                - No menu lateral, selecione <strong>Tela</strong><br />
                                                - Em "Ajustar escala e layout", verifique e altere o valor de escala, se necessário.
                                            </p>
                                            <br />  <br />  <br /> <br />  <br />  <br />  <br />  <br />  <br /> <br /> <br />  <br />  <br />  <br />
                                        </div>
                                    </div>
                                </div>

                                <div id="impressao_de_mapas" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">


                                            <p>
                                                A ferramenta de <b>impressão do SIGA </b>está presente na aba <b>"Busca por Classificação
                                                        Fiscal"
                                                </b>e
                                                    serve para que você consiga imprimir a imagem de uma <b>classificação fiscal</b> presente em seu
                                                    mapa.
                                            </p>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">1- Como Utilizar</p>
                                            <p>
                                                Para acessar a ferramenta de impressão de mapas, você precisa primeiro acessar a aba "Busca por
                                                    Classificação Fiscal". Para isso, clique no menu lateral
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao de mapas 1.png" alt="" class="">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>E procure por este ícone:
                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao de mapas 2.png" alt="img01" style="max-width: 150px;">
                                            </div>
                                            <br />
                                            <br />
                                            <br />
                                            <p class="PassoPassoSub">2- Funcionalidades da Ferramenta </p>
                                            <p>
                                                A ferramenta de impressão do SIGA é útil para pessoas que precisam imprimir mapas com a
                                                    visualização das camadas ativadas.
                                                    Ao acessar a aba de impressão, além de imprimir seus mapas, você poderá salvá-los como imagem
                                                    (PNG, JPEG ou PDF).<br />
                                                Também é possível salvar as legendas do mapa nos mesmos formatos.

                                                    <br />
                                                <br />
                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/impressao de mapas 3.png" alt="img02" style="max-width: 300px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Utilidades Adicionais</p>
                                            <p style="float: left;">
                                                A ferramenta de mapas oferece diversas opções de personalização para a apresentação do seu
                                                    mapa antes de imprimi-lo ou salvá-lo. Você pode adicionar um título e incluir margens
                                                    personalizadas. Também é possível inserir uma escala cartográfica e escolher se deseja exibir
                                                    ou não elementos como a legenda, a seta norte e o título. Essas
                                                    funcionalidades garantem que o usuário tenha controle total sobre a aparência final do seu mapa.
                                            </p>
                                            
                                            <br />
                                            <br />
                                            <br />
                                            <br />
                                            <br />
                                            <br />
                                        </div>
                                    </div>
                                </div>
                                <!--fim juliana-->

                                <!--nicolas-->
                                <div id="pagina_inicial" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">

                                            <p class="PassoPassoSub">1-Como utilizar a página inicial</p>
                                            <p>Após acessar o site SIGA direcione-se para o Menu.</p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial1.png" alt="pagina_inicial" class="img01">
                                            </div>
                                            <br />
                                            <p class="PassoPassoSub">2- SIGA</p>
                                            <strong>Aqui você encontra 3 seções</strong>
                                            <ul>
                                                <li>Área restrita (não é permitido que o público faça login);</li>
                                                <li>Equipe;</li>
                                                <li>Sobre.</li>
                                            </ul>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial2.png" alt="pagina_inicial" style="max-width: 200px;">
                                            </div>
                                            <br />


                                            <p class="PassoPassoSub">Ajuda</p>
                                            <p>Aqui você encontra 6 seções.</p>
                                            <li>Biblioteca;</li>
                                            <li>Glossário;</li>
                                            <li>Perguntas;</li>
                                            <li>Vídeos Tutoriais;</li>
                                            <li>Cookies;</li>
                                            <li>Termos de uso.</li>
                                            <br />
                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial3.png" alt="pagina_inicial" class="img03"
                                                    style="max-width: 200px;">
                                            </div>
                                            <br />

                                            <p class="PassoPassoSub">Estudos/Parcerias</p>
                                            <p>Aqui você encontra 4 seções.</p>
                                            <li>Estudos Acadêmicos;</li>
                                            <li>Estudos Fotovoltaico;</li>
                                            <li>Parceria INDE;</li>
                                            <li>Mapeamento de UC.</li>
                                            <br />
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial4.png" alt="pagina_inicial" class="img01"
                                                    style="width: 220px; height: 300px;">
                                            </div>
                                            <br />
                                            <p class="PassoPassoSub">Catálogo</p>
                                            <p>Aqui você encontra o catálogo de camadas.</p>
                                            <br />
                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial5.png" alt="pagina_inicial" class="img03"
                                                    style="max-width: 400px;">
                                            </div>
                                            <br />

                                            <p class="PassoPassoSub">Waze</p>
                                            <p>
                                                em <b>Waze</b> você encontra um mapa do Waze com informações sobre o transito de Santo André.
                                            </p>
                                            <br />
                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial6.png" alt="pagina_inicial" class="img03"
                                                    style="max-width: 600px;">
                                            </div>
                                            <br />
                                            <h2 class="card-step">Novidades</p>
                                                <p>Em Novidades você encontra as novidades do <b>SIGA.</b></p>

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial7.png" alt="pagina_inicial" class="img03"
                                                        style="max-width: 600px;">
                                                    <br />
                                                </div>

                                                <p class="PassoPassoSub">Fale Conosco</p>
                                                <p>Fale conosco é o suporte do <b>SIGA.</b></p>

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial8.png" alt="pagina_inicial" class="img03"
                                                        style="max-width: 600px;">
                                                </div>
                                                <br />
                                                <p class="PassoPassoSub">Home</p>
                                                <p>O home faz você voltar para a página inicial do <b>SIGA.</b></p>

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial9.png" alt="pagina_inicial" class="img03"
                                                        style="max-width: 600px;">
                                                </div>
                                                <br />

                                                <p class="PassoPassoSub">INDE</p>
                                                <p>
                                                    Infraestrutura Nacional de Dados Espaciais - INDE.
                                                        <br />
                                                </p>
                                                <li>Metadados - Direciona ao site de <b>Metadados</b> do <b>INDE.</b>
                                                </li>
                                                <li>Visualizador - Direciona para um mapa do <b>INDE.</b></li>
                                                <br />
                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial10.png" alt="" class="" style="max-width: 400px;">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial11.png" alt="" class="" style="max-width: 400px;">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial12.png" alt="" class="" style="max-width: 400px;">
                                                </div>
                                                <br />

                                                <p class="PassoPassoSub">SIGA SATRANS</p>
                                                <p>Leva para um site do transporte público de Santo André</p>

                                                <div class="img03">
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial13.png" alt="pagina_inicial" class="img03"
                                                        style="max-width: 400px;">
                                                </div>
                                                <br />
                                                <h2 class="card-step">SIGA BAIRROS OFICIAIS</p>
                                                <p>Leva para um site que mostra os bairros oficiais de Santo André</p>

                                                    <div class="img03">
                                                        <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/inicial14.png" alt="pagina_inicial" class="img03"
                                                            style="max-width: 400px;">
                                                    </div>
                                                    <br />
                                        </div>
                                    </div>
                                </div>

                                <div id="metadados_abre_facil" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p>
                                                A função <b>Metadados</b> do SIGA de Santo André serve para mostrar <b>informações detalhadas</b>
                                                sobre os <b>dados
                                                        geográficos
                                                </b>disponíveis na plataforma. Quando você acessa uma camada de mapa, como por
                                                    exemplo
                                                    áreas verdes, zoneamento urbano ou rede de transporte, os metadados explicam de onde esses dados
                                                    vieram, quando foram criados ou atualizados,
                                                    qual é a escala usada, e para que finalidade eles foram produzidos.
                                            </p>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">1- Como Acessar o Metadado?</p>
                                            <p>
                                                Primeiro, entre no site do SIGA. Em seguida, procure e clique na opção Visualizador de Mapas.
                                                    Dentro dessa ferramenta, você encontrará uma opção chamada "Temas".

                                            </p>

                                            <!---->
                                            <p>
                                                <i>
                                                    <strong>Clique nessa opção.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/metadados1.png" alt="img01" style="max-width: 450px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                <!--  (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André" logo
                                                    acima.).-->
                                            </div>


                                            <br />
                                            <br />


                                            <p class="PassoPassoSub">2- Desça a tela </p>
                                            <p>
                                                Depois de abrir o menu, role a tela para baixo até a seção Limites. Lá, clique no ícone "i"
                                                    que está ao lado de qualquer uma das opções para ver os detalhes.

                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/metadados2.png" alt="img02" style="max-width: 350px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Pronto</p>
                                            <!--  <p style="float: left;"> -->
                                            <p>
                                                Pronto, o arquivo de Metadados está disponível.



                                                    <!--
                                                    por exemplo:
                                                    <br />
                                                    <br />
                                                    Identificação;
                                                    <br />
                                                    Palavras Chave;
                                                    <br />
                                                    Extenção Geográfica;
                                                    <br />
                                                    Declaração de Qualidade;
                                                    <br />
                                                    Responsável;
                                                    <br />
                                                    Status;
                                                    <br />
                                                    E um resumo sobre o tema.-->
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/metadados3.png" alt="img03" style="max-width: 550px;">
                                            </div>
                                            <br />
                                            <br />
                                            <br />
                                        </div>
                                    </div>

                                </div>

                                <div id="ordenacao_das_camadas" style="display: none;">
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Clique</p>
                                            <p>
                                                Acesse o site SIGA, clique em visualizador de mapas, após isso vá em <b>Temas.</b>.

                                            </p>

                                            <!---->
                                            <p>
                                                <i>
                                                    <strong>Clique nessa opção.

                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/camadas1.png" alt="img01" style="max-width: 450px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                <!--  (Se preferir, você também pode realizar a
                                                    pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André" logo
                                                    acima.).-->
                                            </div>


                                            <br />
                                            <br />



                                            <p class="PassoPassoSub">2- Abra as janelas </p>
                                            <p>
                                                Após acessar o <b>Temas,</b> desça e abra as janelas: <b>Meio ambiente > Meio Físico > Relevo.</b>
                                                <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/camadas2.png" alt="img02" style="max-width: 350px;">
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Selecione</p>
                                            <!--  <p style="float: left;"> -->
                                            <p>
                                                Selecione as opções: <b>Declividade</b> e <b>Geologia.</b>



                                                <!--
                                                    por exemplo:
                                                    <br />
                                                    <br />
                                                    Identificação;
                                                    <br />
                                                    Palavras Chave;
                                                    <br />
                                                    Extenção Geográfica;
                                                    <br />
                                                    Declaração de Qualidade;
                                                    <br />
                                                    Responsável;
                                                    <br />
                                                    Status;
                                                    <br />
                                                    E um resumo sobre o tema.-->
                                            </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/camadas3.png" alt="img03" style="max-width: 550px;">
                                            </div>
                                            <br />
                                            <br />
                                            <br />
                                            <p class="PassoPassoSub">4- Arraste o mouse </p>
                                            <p>
                                                Se você segurar as setinhas na esqueda e arrastar
                                                    com o mouse para cima ou para baixo ira mudar a ordem das camadas.
                                                    <br />

                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img04">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/camadas4.png" alt="img04" style="max-width: 350px;">
                                            </div>
                                            <br />
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">5- Arraste o mouse </p>
                                            <p>
                                                Clicando no quadrado com 3 pontinhos você pode alterar a opacidade das camadas.
                                                    <br />
                                                <br />

                                                <!-- <div class="info">
                                                        (Escolha uma forma de download de sua preferência para continuar)
                                                    </div> -->


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/camadas5.png" alt="img02" style="max-width: 350px;">
                                            </div>

                                        </div>
                                    </div>


                                </div>

                                <div id="menu_de_ajuda" style="display: none;">
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">Menu de Ajuda</p>
                                            <p>
                                                O <b>Menu de Ajuda</b> no SIGA é uma ferramenta valiosa que oferece diversos recursos para auxiliar
                                                    os
                                                    usuários, desde guias detalhados até glossários e vídeos tutoriais.
                                            </p>
                                            <br />
                                            <p class="PassoPassoSub">1 - Como Acessar o Menu de Ajuda</p>
                                            <p>
                                                Para acessar o menu, entre no site do SIGA. No canto superior esquerdo, clique no botão
                                                    <b>Ajuda.</b>
                                                Ao fazer isso, uma lista com as seguintes opções será exibida:
                                            </p>
                                            <p>
                                                Biblioteca,
                                                    Glossário,
                                                    Perguntas,
                                                    Vídeos Tutoriais,
                                                    Cookies,
                                                    Termos de uso.
                                            </p>
                                            <br />
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/menudeajuda2.PNG" alt="img01" style="max-width: 490px;">
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!--fim nicolas-->

                                <!--começo yasmin-->
                                <div id="informacao_de_interferencia_de_outras_camadas" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">1- Informação de Interferência de outras Camadas </p>
                                            <p>
                                                Essa ferramenta do site Siga é utilizada para analisar camadas que se sobrepõem. Ela mostra se a
                                                    área que
                                                    você pesquisou, como um terreno ou lote, está em uma zona fiscal específica ou próxima a algum
                                                    equipamento
                                                    público cadastrado.
                                            </p>


                                            <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Informação de Interferência de outras Camadas01.PNG"
                                                alt="Ícone da ferramenta no menu" />

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2- Como Utilizar</p>
                                            <p>
                                                Para acessar essa ferramenta, entre no menu lateral "Busque por classificação fiscal" e procure
                                                    pelo ícone acima.
                                                    Ao clicar nesse ícone, uma aba será aberta do lado esquerdo da tela. Com ela aberta, você pode
                                                    digitar o setor, quadra e lote e clicar em "Buscar". O SIGA então o direcionará para a localização
                                                    correspondente que mostrará o seu lote.
                                            </p>
                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Informação de Interferência de outras Camadas02.PNG" alt=""
                                                    style="max-width: 300px;" />
                                            </div>
                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3- Mais detalhes de como usar essa ferramenta</p>
                                            <div class="img-text-row">
                                                <p>
                                                    Depois de encontrar o lote no mapa, toque nele e selecione **Detalhes** para ver as informações
                                                        completas.
                                                        Para verificar as restrições do lote, clique no ícone do menu lateral. No menu, procure por
                                                        **Legislação** e
                                                        depois **Restrições**. Lá, você verá as possíveis camadas de informação que se aplicam ao seu
                                                        lote.
                                                </p>
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Informação de Interferência de outras Camadas03.PNG"
                                                    alt="Menu de restrições" />
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">4- Aplicações práticas da ferramenta</p>
                                            <p>
                                                A ferramenta de análise de interferências de camadas é útil tanto para empresas quanto para o setor
                                                    público e pessoas físicas.
                                            </p>

                                            <h3>Para empresas:</h3>
                                            <br />
                                            <ul>
                                                <strong>Planejamento urbano:</strong> Visualiza camadas de uso do solo e infraestrutura para
                                                    evitar conflitos.
                                                    <br />
                                                <strong>Gestão de recursos:</strong> Identifica sobreposição de redes e áreas para usar melhor
                                                    os recursos.
                                                    <br />
                                                <strong>Análise ambiental:</strong> Avalia impactos ambientais ao cruzar dados de solo, água e
                                                    vegetação.
                                                    <br />
                                            </ul>
                                            <br />

                                            <h3>Para pessoas e setor público:</h3>
                                            <br />
                                            <ul>
                                                <strong>Expansão de negócios:</strong> Ajuda a escolher locais livres de restrições para abrir
                                                    empresas.
                                                    <br />
                                                <strong>Logística e entrega:</strong> Planeja rotas evitando áreas com restrições ou
                                                    interferências.
                                                    <br />
                                                <strong>Análise de risco:</strong> Mostra áreas de risco para prevenção e ações rápidas.
                                            </ul>

                                            <br />
                                            <div class="info">
                                                (As imagens e informações podem variar dependendo da versão do site.)
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="localizacao_em_tempo_real_no_mapa" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">1 - Localização em tempo real no mapa</p>
                                            <p>
                                                No mapa do SIGA Santo André (Sistema de Informações Geográficas Andreense), a
                                                    expressão <b>"localização em tempo real"</b> se refere à capacidade de exibir dados
                                                    georreferenciados que são atualizados dinamicamente, ou seja, que refletem a
                                                    <b>situação atual de determinados elementos na cidade.</b>
                                            </p>
                                            <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/localizacao_em_tempo_real_no_mapa (1).PNG" alt="" style="max-width: 300px;" />

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2 - Permita sua localização</p>
                                            <div class="img-text-row">
                                                <p>
                                                    Para saber sua <b>localização em tempo real</b> no SIGA, clique no ícone
                                                        mostrado acima ao lado do menu principal. Após clicar, vai aparecer uma
                                                        <b>notificação</b> para você <b>permitir sua localização</b> dentro do site do SIGA. Logo após a
                                                        permissão, o site do SIGA já vai mostrar sua
                                                        <b>localização em tempo real</b>, assim como no exemplo abaixo
                                                </p>
                                            </div>
                                            <div class="duas-imagens-lado-a-lado">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Localização em tempo real no mapa 2.PNG" alt="" class="img-opacidade1"
                                                    style="max-width: 400px;" />
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/Localização em tempo real no mapa .PNG" alt="" class="img-opacidade1"
                                                    style="max-width: 300px;" />
                                            </div>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3 - Mais utilidades da ferramenta </p>
                                            <div class="img-text-row">
                                                <p>
                                                    <b>Planejamento de Rota: </b>Ajuda a encontrar e traçar o caminho até o ponto de interesse
                                                        mais próximo, como uma Unidade de Saúde.
                                                        <br />
                                                    <b>Informações sobre o Bairro: </b>Fornece dados relevantes sobre a sua região,
                                                        como população, comércio e limites territoriais.
                                                        <br />
                                                    <b>Acesso a Dados Ambientais: </b>consultar informações detalhadas sobre o ambiente local,
                                                        como tipo de solo e restrições de construção.
                                                </p>
                                            </div>

                                            <br />
                                            <div class="info">
                                                (As informações podem variar de acordo com o dispositivo e as permissões de localização)
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div id="mapas_comparativos" style="display: none;">
                                    <div class="container">
                                        <div class="passo">


                                            <p class="PassoPassoSub">1 - Mapas Comparativos</p>
                                            <p>
                                                A ferramenta de mapas comparativos do SIGA é ótima para analisar a evolução de uma cidade,
                                                    permitindo
                                                    que você compare dois mapas lado a lado na mesma tela. É uma forma eficiente e prática de acompanhar
                                                    o desenvolvimento de uma cidade ao longo do tempo.
                                            </p>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">2 - Como Usar a Comparação de Mapas</p>

                                            <p>
                                                Para começar, clique em **Mapas Comparativos**. Em seguida, clique no ícone
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/mapacomparativo02.PNG" alt="" class="img-menu-lateral">
                                                de menu e escolha uma camada de dados para o primeiro mapa e outra para o segundo.

                                                    Ao selecionar as camadas, os mapas serão exibidos. Você pode arrastar a linha divisória para
                                                    visualizar as diferenças e as cores correspondentes a cada conjunto de dados.
                                            </p>

                                            <br />
                                            <br />

                                            <p class="PassoPassoSub">3 - Comparando Sinistros de Trânsito</p>
                                            <p>
                                                Outro uso comum é comparar dados de **Sinistros de Trânsito**. No menu, clique em **Mobilidade
                                                    Urbana**
                                                    e depois no ícone "+". Uma opção **Sinistros de Trânsito** irá aparecer. Clique no "+" ao lado dela
                                                    e,
                                                    em seguida, no "+" ao lado dos anos que deseja comparar.
                                            </p>

                                            <p>
                                                Você poderá escolher entre categorias de acidentes, como atropelamentos com e sem vítimas ou
                                                    atropelamento de animais. Selecione os tipos de acontecimentos que você quer comparar nos dois
                                                    mapas.
                                            </p>

                                            <div class="duas-imagens-lado-a-lado">

                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/mapacomparativo03.PNG" alt="Mapas comparativos exibidos na tela"
                                                    style="max-width: 550px;" />
                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <div id="medida_linear_e_area" style="display: none;">
                                    <div class="container">
                                        <div class="passo">

                                            <p>
                                                A ferramenta de medição do SIGA serve para medir distâncias em metros e para calcular a área em
                                                    metros
                                                    quadrados. É útil tanto para empresas quanto para pessoas físicas, ajudando no planejamento, tomada
                                                    de
                                                    decisão e verificação de informações geográficas.
                                            </p>

                                            <p class="PassoPassoSub">1 - Como Utilizar a Ferramenta</p>

                                            <p>
                                                Ao entrar em um mapa, você irá apertar o ícone do menu.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/medidalinearearea01.PNG" alt="Ícone do menu" class="img-menu-lateral">
                                                Em seguida, procure pelo ícone de medição.
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/medidalinearearea03.PNG" alt="Campos de setor, lote e quadra"
                                                        class="img-menu-lateral">
                                                Preencha os campos de setor, lote e quadra que preferir, e clique no ícone de medição

                                                    Aparecerão três ícones que te ajudarão na medição. O primeiro é usado para iniciar a medida.
                                                    Depois de fazê-la, aperte o terceiro ícone para salvar. Se quiser fazer uma medida comparativa,
                                                    aperte o segundo ícone e depois o terceiro.
                                            </p>



                                            <p class="PassoPassoSub">2 - Principais Utilidades da Medição Linear e de Área</p>
                                            <p>
                                                Essas medições são fundamentais para garantir precisão em projetos urbanos e rurais, evitar
                                                    conflitos
                                                    de limites e facilitar a gestão eficiente do espaço. Com elas, é possível tomar decisões mais
                                                    seguras e
                                                    sustentáveis, otimizando recursos e respeitando normas legais.
                                            </p>
                                            <div class="img-text-row">
                                                <h3>Para empresas:</h3>
                                                <ul>
                                                    <li>Planejamento de negócios e escolha de localização ideal.</li>
                                                    <li>Análise de mercado e estudo de áreas com maior circulação.</li>
                                                    <li>Avaliação de infraestrutura e acesso a serviços públicos.</li>
                                                    <li>Verificação de áreas para implantação de projetos ou expansão.</li>
                                                </ul>
                                                </p>

                                                    <h3>Para pessoas:</h3>
                                                <ul>
                                                    <li>Consulta e conferência de dados cadastrais de imóveis.</li>
                                                    <li>Planejamento de construção, reformas ou divisões de terreno.</li>
                                                    <li>Verificação de recuos, distâncias e limites de terreno.</li>
                                                    <li>Análise da vizinhança e proximidade de pontos de interesse (escolas, parques, transporte).
                                                    </li>
                                                </ul>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!--fim yasmin-->
                                <div id="siga_setorial" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Entre na página principal</p>
                                            <p>
                                                Ao entrar na página principal desça até encontrar as opções do SIGA Setorial. Nesse tutorial irei mostrar um pouco 
                            somente sobre o "SIGA SATrans" e o "SIGA Bairros Oficiais".
                            <br />
                                            </p>

                                            <!--    <p>
                            <i>
                                <strong>Em seguida você já vai poder escolher a camada que desejar
                                    ver com mais detalhes no mapa:
                                        <br />
                                </strong>
                            </i>
                        </p> -->

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/siga setorial  2.PNG" style="width: 350px;">
                                            </div>
                                            <br />

                                            <!--       <div class="info">
                            (Caso não encontre a camada desejada, você pode pesquisar o nome dela na parte de 
                            cima em "Pesquisar Camadas").
                        </div>-->
                                            <br />


                                            <p class="PassoPassoSub">2- SIGA SATrans </p>
                                            <p>
                                                O SIGA SATrans é usado para gerenciar e analisar o transporte público e o tráfego em Santo André. 
                            Ele mostra mapas com linhas de ônibus,
                             pontos de parada e dados viários, ajudando a SATrans a planejar e melhorar a mobilidade urbana.
                            <br />
                                                <br />
                                                SIGA SATrans também permite visualizar semáforos da cidade, acompanhar contagens veiculares em 
                            cruzamentos, consultar pontos de táxi e transporte escolar, e acessar dados sobre corredores de 
                            transporte e travessias elevadas. Ele inclui camadas como pontos de recarga para bilhetes
                             eletrônicos e câmeras de monitoramento, além de oferecer ferramentas para baixar planilhas 
                             com dados detalhados sobre o tráfego. Tudo isso ajuda
                             a SATrans a planejar melhor a mobilidade urbana e a tomar decisões com base em dados atualizados
                            <br />
                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/siga setorial  3.PNG" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />

                                            <!--    <p class="PassoPassoSub">3- Dica</p>
                        <p style="float: left;">
                           Lembrando que você consegue selecionar mais de uma camada de uma vez. -->


                                            <!--
                                    por exemplo:
                                    <br />
                                    <br />
                                    Identificação;
                                    <br />
                                    Palavras Chave;
                                    <br />
                                    Extenção Geográfica;
                                    <br />
                                    Declaração de Qualidade;
                                    <br />
                                    Responsável;
                                    <br />
                                    Status;
                                    <br />
                                    E um resumo sobre o tema.
                                </p>-->
                                            <p class="PassoPassoSub">2- SIGA Bairros Oficiais </p>
                                            <p>
                                                A função SIGA Setorial Bairros Oficiais é uma ferramenta de 
                                    geoprocessamento que apresenta os limites oficiais dos bairros de Santo 
                                    André, conforme definidos pela legislação municipal. Ela tem como 
                                    objetivo principal organizar o território da cidade de forma padronizada,
                                        permitindo que diferentes órgãos públicos utilizem uma base comum para planejamento,
                                        análise de dados e tomada de decisões. Com isso, é possível localizar serviços públicos,
                                        como escolas e unidades de saúde, com mais precisão, além de garantir que os dados 
                                        estatísticos estejam alinhados com a divisão territorial oficial. Essa padronização evita 
                                        confusões com outras formas de subdivisão, como regiões administrativas ou zonas eleitorais, 
                                        e contribui para uma gestão urbana mais eficiente e integrada.



                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/siga setorial  4.PNG" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />

                                            <p class="PassoPassoSub">3- Conclusão </p>
                                            <p>
                                                Juntas, essas ferramentas permitem uma análise mais precisa e estratégica do espaço urbano, 
                                    facilitando o planejamento de políticas públicas, a distribuição de recursos e a melhoria dos 
                                    serviços oferecidos à população. Essa sinergia entre mobilidade e organização territorial 
                                    fortalece a transparência, a eficiência administrativa 
                                    e o envolvimento da sociedade na construção de uma cidade mais inteligente e inclusiva.



                                            </p>


                                        </div>
                                    </div>
                                </div>

                                <div id="visualizando_camadas" style="display: none;">
                                    <h1></h1>
                                    <div class="container">
                                        <div class="passo">
                                            <p class="PassoPassoSub">1- Abrir "Temas disponíveis"</p>
                                            <p>
                                                Para iniciar, clique no menu lateral no canto esquerdo da tela e clique no ícone de "Temas
                                                    Disponíveis":
                                                    <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/ferramenta de opacidade das camadas 1.png" alt=""
                                                        class="img-menu-lateral">
                                                <br />
                                            </p>

                                            <p>
                                                <i>
                                                    <strong>Em seguida você já vai poder escolher a camada que desejar
                                                        ver com mais detalhes no mapa:
                                                            <br />
                                                    </strong>
                                                </i>
                                            </p>

                                            <div class="img01">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/visualizando camadas.PNG" style="width: 350px;">
                                            </div>
                                            <br />

                                            <div class="info">
                                                (Caso não encontre a camada desejada, você pode pesquisar o nome dela na parte de 
                                                cima em "Pesquisar Camadas").
                                            </div>
                                            <br />


                                            <p class="PassoPassoSub">2- Exemplos </p>
                                            <p>
                                                Para mostrar um exemplo estarei utilizando a camada "Educação" e escolhendo 
                                                somente a opção "Estaduais". O exemplo abaixo mostra como deve estar mostrando no mapa.
                                                    <br />
                                                <br />

                                                <div class="info">
                                                    (Lembrando que você pode usar mais de uma camada de uma vez)
                                                </div>


                                            </p>
                                            <div class="img02">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/visualizando camadas 2.PNG" alt="img02" style="max-width: 450px;">
                                            </div>

                                            <br />

                                            <!--    <p class="PassoPassoSub">3- Dica</p>
                                            <p style="float: left;">
                                               Lembrando que você consegue selecionar mais de uma camada de uma vez. -->


                                            <!--
                                                        por exemplo:
                                                        <br />
                                                        <br />
                                                        Identificação;
                                                        <br />
                                                        Palavras Chave;
                                                        <br />
                                                        Extenção Geográfica;
                                                        <br />
                                                        Declaração de Qualidade;
                                                        <br />
                                                        Responsável;
                                                        <br />
                                                        Status;
                                                        <br />
                                                        E um resumo sobre o tema.
                                                    </p>-->
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <%-- Conteúdos dos tutorial --%>
                            <%--<iframe id="paginaTutorial" style="margin-top: 20px; overflow:hidden; border:none; width="100%" height="100%"> </iframe>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="alert text-center cookiealert" role="alert">
        Usamos cookies em nosso site para fornecer uma experiência mais relevante 
         de navegação, lembrando suas preferências e visitas repetidas.
         <a href="PoliticaCookies.aspx" target="_blank">Leia mais</a>
        <button type="button" class="btn btn-primary btn-sm acceptcookies">
            Concordo
        </button>
    </div>
    <script type="text/javascript" src="Includes/cookies/cookiealert.js"></script>

    <script type="text/javascript">

        // Função genérica para remover acentos
        function removerAcentos(texto) {
            return texto
                .normalize("NFD")
                .replace(/[\u0300-\u036f]/g, "")
                .toUpperCase();
        };

        function openModal(nomVideo, arqVideo) {
            document.body.style.overflow = 'hidden';
            // 1. Define constantes e armazena elementos do DOM para evitar buscas repetidas.
            const modal = document.getElementById('modal');
            const modalHeader = document.getElementById('modalHeader');
            const videoPlayer = document.getElementById('videoAula');
            const videoBaseUrl = "https://siga.santoandre.sp.gov.br/Arquivos/Tutoriais/";

            // 2. Processa o nome do vídeo para criar um ID válido.
            // A função `removerAcentos` é mantida como no original.
            const videoId = removerAcentos(nomVideo)
                .toLowerCase()
                .replace(/ /g, '_')
                .replace(/,/g, '');

            // 3. Esconde todos os elementos de informação de uma só vez usando uma classe comum.
            // É MUITO mais eficiente do que esconder um por um.
            const allInfoElements = document.querySelectorAll('.video-info');
            allInfoElements.forEach(el => el.style.display = 'none');

            // 4. Mostra dinamicamente os elementos corretos com base no ID processado.
            // Isso elimina completamente a necessidade de uma longa cadeia de `if/else if`.
            const videoElement = document.getElementById(videoId);
            const aboutElement = document.getElementById(`sobre_${videoId}`);

            console.log(videoId)
            console.log(videoElement)

            if (videoElement && aboutElement) {
                videoElement.style.display = 'block';
                aboutElement.style.display = 'block';
            }

            // 5. Configura e exibe o modal.
            modalHeader.textContent = nomVideo; // Usa o nome original para o título
            videoPlayer.src = `${videoBaseUrl}${arqVideo}`;
            modal.style.display = 'flex';
        }

        function closeModal(event) {
            docuemnt.getElementById('modal').innerHTML = '';
            document.body.style.overflow = 'auto';
            document.getElementById('modal').style.display = 'none';
        }
    </script>
</asp:Content>
