<%@ Page Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="AulasPORTAL.aspx.cs" Inherits="WebInterface.AreaRestrita.Videoaulas.AulasPORTAL" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href='<%= ResolveUrl("~/Includes/Estilos/styleVideosTutoriais.css") %>' />
    <style>
        .column {
                flex: 1;
                background-color: #fff;
                border-radius: 4px;
                box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
                padding: 16px;
                display: flex;
                flex-direction: column;
        }

        .column-header {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-bottom: 16px;
            text-align: center;
        }

        .card{
            max-height: 200px;
            border: 1px solid #d4d4d4;
            border-radius: 4px;
            padding: 12px;
            margin-bottom: 12px;
            text-align: center;
            cursor: pointer;
            transition: transform 0.2s;
            overflow: ellipsis;
        }

        .link {
            display: flex;
            align-items: center;
            text-align: left;
            cursor: pointer;
            transition: all 0.1s ease;
        }

        .link:hover{
            transform: scale(1.05);
        }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<form id="frmMasterPortal" method="post" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

    <div id="loading" class="loadingDiv">
        <div id="loadingMessage"></div>  
    </div>

    <div class="row">
        <div class="col-50" style="text-align: left;">
            <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Modo="visibilidade" />
        </div>
        <div class="col-50" style="text-align: right;">
            <uc:BotaoSair runat="server" ID="BotaoSair1" />
        </div>
    </div>

<div class="AreaNaveg">
    <div class="row" id="divLista" runat="server">
        <h2 class="Titulo" style="text-align: center;"><br />Videoaulas Portal</h2>
        <div class="col-100" style="text-align: right; padding-top: 5px;">
                <asp:TextBox ID="txtPesquisar" runat="server" CssClass="caixa_texto_menor" Height="30px" Width="290px" placeholder="Palavra Chave" TabIndex="1" 
                    onkeypress="javascript:return handleEnter(this, event);" />
                <asp:Button ID="btnPesquisar" runat="server" CssClass="botao" Text="Pesquisar" Width="100px"
                    CausesValidation="False" OnClick="btnPesquisar_Click" TabIndex="2" AccessKey="P" ToolTip="Pesquisar Equipamento (ALT + P)" OnClientClick="mostrarLoading()" />
            </div>

        <div id="detailData" style="display: flex; gap: 16px; padding: 16px; background-color: #f4f5f7;">
            <div class="column">
                    
                <asp:Repeater id="rpAulas" runat="server">
                    <ItemTemplate>
                    <div class="card">
                        <div style="display: flex; align-items: center; justify-content: space-between;">
                            <div class="link"
                                    onclick="openModal('<%# Eval("DSC_NOM_VIDEO") %>', '<%# Eval("DSC_ARQ_VIDEO") %>')">
                                <img src="../../Includes/Icones/ico_Video.png" style="margin-right: 10px;"/>
                                <u style="text-decoration:none;"><span><%# Eval("DSC_NOM_VIDEO") %></span></u>
                            </div>

                            <span class="seta" style="font-size: 18px; margin-left: 10px; cursor: pointer;"
                                    onclick="toggleDescricao(this)">▼</span> 
                        </div>

                        <div class="descricao" style="display: none; padding-left: 25px; margin-top: 5px; text-align:left;">
                            <b>Descrição: </b><%# Eval("DSC_DESCRICAO") %>
                        </div>
                    </div>
                </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div id="modal" class="modal" onclick="closeModal(event)" style="overflow:auto;">
            <div class="modal-content" onclick="event.stopPropagation()" style="position: absolute; top:30px;">
                <button class="modal-close" onclick="closeModal()">×</button>
                <div class="modal-header" id="modalHeader"></div>
                <div class="modal-body">
                    <div style="background-color: rgb(223, 223, 223); width: 100%; padding: 20px; border-radius: 20px;">
                        <p class="Titulo" style="font-size: 26px; border-bottom: 1px solid #ccc; text-align: center;">Sobre o vídeo</p>
                        <br />
                        <div style="display: flex; align-items: center;">
                            <div id="sobreVideos" class="col-50">
                                <!--Sobre Alice-->
                                <div
                                  id="sobre_camada_de_desenho_selecionando_uma_camada"
                                  style="display: none"
                                >
                                  <p>
                                    "Camada de Desenho: Selecionando uma Camada" no Sistema de
                                    Informações Geográficas Andreense (SIGA) se refere à função que
                                    permite aos usuários adicionar ou visualizar diferentes
                                    conjuntos de dados geográficos no mapa da cidade de Santo André.
                                    Em um sistema de informações geográficas (SIG), as camadas são
                                    como "folhas transparentes" que contêm informações específicas.
                                    Cada camada representa um tipo de informação, como: Ruas e
                                    avenidas, Setores fiscais, Corredores comerciais, Dados
                                    demográficos.
                                  </p>
                                </div>

                                <div id="sobre_camada_de_desenho_pontos" style="display: none">
                                  <p>
                                    A camada de desenho - Pontos é uma funcionalidade que permite ao
                                    usuário adicionar pontos específicos ao mapa para criar suas
                                    próprias anotações ou representações. Em sistemas de informações
                                    geográficas, como o SIGA, os dados são organizados em "camadas".
                                    Por exemplo, há uma camada com as ruas, outra com os bairros, e
                                    mais uma com as escolas ou hospitais. Essas camadas são
                                    predefinidas e contêm dados oficiais da prefeitura.
                                  </p>
                                </div>

                                <div
                                  id="sobre_camada_de_desenho_criacao_de_nova_camada"
                                  style="display: none"
                                >
                                  <p >
                                    A funcionalidade "Camada de Desenho: Criação de Nova Camada" é
                                    uma ferramenta que permite que você se torne o cartógrafo. Em
                                    vez de apenas ver o que já está no mapa de Santo André, você
                                    pode desenhar e adicionar suas próprias informações geográficas.
                                    <br>
                                    Essa opção funciona como uma "folha transparente" digital, na qual você pode:
                                    <br>
                                    - Desenhar pontos para marcar locais específicos, como endereços,
                                    pontos de interesse ou a localização de clientes.
                                    <br>
                                    - Criar linhas para traçar rotas, percursos ou limites, como uma
                                    nova ciclovia ou uma rota de entrega.
                                    <br>
                                    - Delimitar áreas com polígonos, perfeitos para mapear zonas de
                                    estudo, setores de um projeto ou a área de cobertura de um
                                    serviço.
                                  </p>
                                </div>

                                <div id="sobre_camada_de_desenho_linhas" style="display: none">
                                  <p>
                                      O Vídeo demonstra o uso da funcionalidade de "Linhas" que está disponível para a camada de desenhos.
                                      Em que, você pode selecionar um começo para a linha e então ir clicando uma vez para fazer dobras na linha e para finalizar apenas necessita
                                      clicar duas vezes.
                                  </p>
                                </div>

                                <div id="sobre_camada_de_desenho_circulos" style="display: none;">
                                  <p>
                                    A funcionalidade "Camada de Desenho" do SIGA permite que você personalize o mapa de Santo André, 
                                    adicionando suas próprias informações. Em vez de apenas visualizar os dados oficiais, como ruas e bairros, 
                                    você pode: desenhar pontos para marcar locais específicos, 
                                    como endereços ou pontos de interesse; traçar linhas para criar rotas e caminhos, 
                                    como uma ciclovia ou um percurso de entrega; delimitar polígonos para definir áreas de interesse, 
                                    como um setor de um projeto ou a área de um bairro; e adicionar círculos para mapear áreas de cobertura ou de influência, 
                                    como a área de serviço de uma escola.
                                  </p>
                                </div>
                                <!--Fim Alice-->

                                <!--Sobre Jessica-->
                                <div
                                  id="sobre_filtros_adicionar_filtro_na_camada_restrita"
                                  style="display: none"
                                >
                                  <p>
                                    A função "Adicionar filtro na camada restrita" no SIGA serve para
                                    refinar a visualização de dados geográficos que estão protegidos
                                    por algum nível de acesso.
                                  </p>
                                </div>

                                <div
                                  id="sobre_como_selecionar_camadas_no_mapa"
                                  style="display: none"
                                >
                                  <p>
                                    A função permite ao usuário escolher quais tipos de informações
                                    geográficas serão exibidas no mapa interativo.
                                  </p>
                                </div>

                                <div
                                  id="sobre_filtros_download_e_personalizacao_da_camada"
                                  style="display: none"
                                >
                                  <p>
                                    A opção "Filtros: Download e Personalização da Camada" no SIGA
                                    de Santo André é uma funcionalidade avançada que permite aos
                                    usuários interagir de forma mais profunda com os dados
                                    geográficos exibidos no mapa. Ela é especialmente útil para quem
                                    precisa fazer análises específicas ou exportar dados para uso
                                    externo.
                                    <br>
                                  </p>
                                </div>

                                <div id="sobre_medida_de_area" style="display: none">
                                  <p>
                                    A função "Medida da área" no SIGA (Sistema de Informações
                                    Geográficas Andreense) de Santo André serve para calcular a
                                    extensão superficial de uma determinada região diretamente no
                                    mapa interativo.
                                  </p>
                                </div>

                                <div id="sobre_mensagem_ao_entrar_usuario_ainda_nao_tem_camadas_na_area_restrita" style="display: none">
                                  <p>
                                    A mensagem "Usuário ainda não tem camadas na área restrita" no
                                    SIGA (Sistema de Informações Geográficas Andreense) de Santo
                                    André significa que o seu perfil de acesso ainda não está
                                    vinculado a nenhuma camada de dados restritos dentro do sistema.
                                  </p>
                                </div>
                                <!--Fim Jessica-->

                                <!--Sobre Yasmin-->
                                <div id="sobre_camada_de_desenho_poligono" style="display: none">
                                  <p>
                                    A camada de desenho de polígono é uma ferramenta essencial para
                                    demarcar e analisar áreas no mapa. Com ela, você pode
                                    identificar o perímetro de terrenos, lotes, construções e outros
                                    espaços de forma precisa, facilitando a visualização e o
                                    planejamento de projetos urbanos.
                                  </p>
                                </div>

                                <div
                                  id="sobre_camada_de_desenho_modificar_e_redimensionar"
                                  style="display: none"
                                >
                                  <p>
                                    Essa ferramenta permite criar e editar elementos gráficos
                                    diretamente no mapa, auxiliando no planejamento e análise. Com
                                    ela, é possível modificar polígonos, criar novos e ajustar seu
                                    formato e tamanho.
                                  </p>
                                </div>

                                <div id="sobre_camada_de_desenho_editar_camada_e_ou_geometria_existente" style="display: none">
                                  <p>
                                    A camada de desenho é uma ferramenta essencial para demarcar e
                                    analisar áreas no mapa. Com ela, você pode criar e editar
                                    polígonos, linhas e pontos, garantindo que as informações do
                                    mapa estejam sempre precisas e atualizadas para o planejamento e
                                    análise de projetos.
                                  </p>
                                </div>

                                <div
                                  id="sobre_camada_de_desenho_download_e_upload"
                                  style="display: none"
                                >
                                  <p>
                                    A ferramenta Download e Upload do SIGA Santo André permite a
                                    você salvar os desenhos do mapa em seu computador e importar
                                    arquivos criados em outros programas. Isso possibilita fazer
                                    backup dos seus projetos, analisar dados offline e combinar
                                    informações de diferentes fontes, tornando o SIGA mais flexível
                                    e integrado ao seu fluxo de trabalho.
                                  </p>
                                </div>
                                <!--Fim Yasmin-->
                              </div>
                            <video id="videoAula" class="col-50" controls controlslist="nodownload" style="width: 500px; padding:0; height:282px;"></video>
                        </div>
                    </div>

                    <div id="passoApasso" style="display:flex; flex-direction:column; align-items:flex-start; margin-top: 20px">
                        <p class="Titulo" style="font-size: 26px; border-bottom: 1px solid #ccc">
                        Passo a Passo
                        </p>

                        <!--começo alice-->
                        <!--MODIFICAR ISSO TBM-->
                        <div id="camada_de_desenho_selecionando_uma_camada"
                        style="display: none" width:100%;
                        >
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                          
                            <p class="PassoPassoSub">1 - Clicar em: "Meu Mapa Restrito"</p>
                            <p>
                                Para começar, clique em "Meu Mapa Restrito". Você será levado a
                                uma nova página com um mapa e um painel de informações à esquerda.
                                Neste painel, você encontrará todos os ícones necessários para
                                fazer alterações e buscar dados.
                            </p>

                            <br>

                            <p class="PassoPassoSub">2 - Entendendo a função do mapa</p>
                            <p>
                                Quando você clicar em "Meu Mapa Restrito" ele te direcionará para
                                uma página de mapa. Esta seção do site foi criada para que você
                                possa desenhar e delimitar regiões específicas em Santo André,
                                facilitando a marcação de áreas de interesse.
                            </p>

                            <br>

                            <p class="PassoPassoSub">3 - Ícones para desenhar no mapa</p>
                            <p style="margin:0; display:flex; align-items:center; gap:5px; flex-wrap: wrap;">
                                Para desenhar no mapa e delimitar regiões, basta clicar no ícone
                                de lápis:
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Selecionando uma Camada 2.PNG"
                                alt=""
                                style="max-width: 25px"
                                />
                                Depois de clicar nele, outros ícones irão aparecer. Clique no
                                ícone de desenho, que serve para fazer marcações no mapa. Ao
                                clicar, uma mensagem irá se abrir para que você selecione a
                                camada.

                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Selecionando uma Camada 3.PNG"
                                alt=""
                                style="max-width: 25px"
                                />
                                Este é um ícone que serve para que você consiga desenhar dentro do
                                mapa, para fazer marcações.
                            </p>
                            <br>
                            <p style="margin:0;">
                                Quando clicar naquele ícone, abrirá uma mensagem para selecionar
                                a camada,
                                clique em "selecionar camada"
                                que logo abaixo mostrará a mensagem de camadas para desenho.
                                Aperte esse botão e logo após ela te mostrará mais ícones de
                                desenhos.
                            </p>
                                 
                            <div style="width:100%; display: flex; align-items: center; margin-top:3%;">
                                <div class="img02" style="display:flex; justify-content:center; width:50%;">
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Selecionando uma Camada 4..PNG"
                                    alt="img04"
                                    style="max-width: 400px; margin:0;"
                                    />
                                </div>

                                <div class="img02" style="display:flex; justify-content:center; width:50%;">
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Selecionando uma Camada 5.PNG"
                                    alt="img5"
                                    style="max-width: 400px; margin:0;"
                                    />
                                </div>
                            </div>
                            </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_pontos" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1 - Primeiros passos</p>
                            <p style="display:flex; align-items:center; flex-wrap:wrap; gap:7px; margin:0;">
                                Abra a seção "Meu Mapa Restrito" e deixe selecionado a opção de
                                desenhos.
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 4.PNG"
                                alt="img04"
                                style="max-width: 25px"
                                />
                                E depois clique no ícone de ponto para marcar o local desejado no
                                mapa.
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 1.1.PNG"
                                alt="img04"
                                style="max-width: 25px"
                                />
                                logo depois, desative a ferramenta, pois não vamos usar agora.
                            </p>

                            <br>

                            <p class="PassoPassoSub">2 - Nomear os campos</p> 
                            <div style=" display:flex; flex-wrap:wrap; gap:5px; width: 100%;">
                                <p style="float: left;">
                                    Para começar a nomear os pontos marcados, <br>
                                    clique na opção ao lado do primeiro botão clicado.
                                    <img 
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 3.PNG" 
                                    alt="img03"
                                    /> 
                                </p>
                                <div class="img04" style="display:flex; justify-content:center; width:50%;"> 
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 2.PNG" 
                                    alt="img02"
                                    style="max-width: 360px; margin:0;"  
                                    />
                                </div>
                                <p style="margin-top: -10%;">
                                    E depois abrirá uma mensagem no mapa <br>
                                    em cima do ponto marcado.
                                </p>
                            </div>
 
                            <br> 
                            <p style="float: left;">
                                Clique em cima dela <br>
                                que logo mostrará um pequeno campo para
                                digitar. <br>
                                Escreva no campo o nome que desejar. <br> 
                                Como por exemplo o <br>
                                que está na imagem abaixo:
                            </p>
                            <div class="img04" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 1.PNG"
                                alt="img1"
                                style="max-width: 360px; margin:0;" 
                                />
                            </div>

                            <br>

                            <p class="PassoPassoSub">3 - Adicionar/nomear os atributos</p>
                            <p style="float: left; display:flex; align-items:center; flex-wrap:wrap; gap:5px; width:50%;">
                            Para finalizar, clique em:
                            <br>
                            <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 5.PNG" alt="" />
                            <br>
                            Ele permite que você adicione/modifique a quantidade e o nome dos
                            atributos
                                <br>
                            E por fim, está pronto. Agora você pode adicionar quantos
                            pontos quiser.
                            </p>
                               
                            <div class="img04" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camada de Desenho Pontos 8.PNG"
                                alt=""
                                style="max-width: 360px; margin:0;"
                                />
                            </div>
                            <br>
             
                            </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_criacao_de_nova_camada" style="display: none; width:100%">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">
                                1 - Adicionar camadas para desenhar no mapa
                            </p>
                            <p style="float: left;">
                                Com o seu mapa aberto, <br> 
                                clique no ícone para adicionar uma nova 
                                camada de desenho:
                            <br>
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Camadas de desenho nova camada 2.PNG"
                                alt="Ícone de nova camada"
                                style="max-width: 25px"/>
                            <br>
                                Ao clicar, uma nova camada será criada, <br>
                                e uma mensagem confirmará 
                                que sua camada foi adicionada com sucesso: <br>
                            </p>
                            <br>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camadas de desenhos nova camada 1.PNG"
                                alt="Mensagem de camada adicionada"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>

                            <p class="PassoPassoSub">2 - Como começar a desenhar</p>
                            <p>
                                Após criar a nova camada, clique no ícone para habilitar as
                                ferramentas de desenho:
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camadas de desenhos nova camada 3.PNG"
                                alt="Ícone de habilitar desenhos"
                                style="max-width: 25px"/>
                            <br>
                                Em seguida, uma janela pedirá que você selecione a camada na qual
                                deseja desenhar.
    
                            <div class="img03" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camadas de desenhos nova camada 5.PNG"
                                alt="Janela para selecionar a camada"
                                style="max-width: 350px; margin:0;"/>
                            </div>
                                <p>Selecione a camada que você acabou de adicionar para começar a desenhar da maneira que preferir.
                            </p>
                            <br>
                            </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_linhas" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1 - Desenho de Linhas</p>
                            <p style="float: left;">
                                Com o mapa aberto, clique no ícone para desenhar linhas:
                                <br>
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 1.PNG"
                                alt="Ícone de desenhar linhas"
                                style="max-width: 25px"
                            />
                            <br>
                                É fundamental que o ícone de camadas esteja ativado, <br>
                                pois sua
                                desativação <br>
                                impede o funcionamento das ferramentas de desenho. <br>
            
                            <br>
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 2.PNG"
                                alt="Ícone de camadas ativado"
                                style="max-width: 25px"
                            />
                            <br>
            
                                Para desenhar, <br>
                                pressione e segure o botão direito do mouse, <br>
                                arraste até o ponto desejado e, <br>
                                em seguida, solte-o para finalizar <br>
                                a linha. <br>
                            </p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 3.PNG"
                                alt="Desenho de linhas"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>

                            <p class="PassoPassoSub">2 - Modificação do nome da linha</p>
                            <p style="float: left;">
                                Após desenhar a linha, clique no ícone de Tabela de Atributos:
                            <br>
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 5.PNG"
                                alt="Ícone de Tabela de Atributos"
                                style="max-width: 25px"/><br>
                            Em seguida, clique no ícone que aparecerá abaixo: 
                            <br>
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 6.PNG"
                                alt="Ícone para edição"
                                style="max-width: 25px"
                            />
                            <br>
                                Para modificar o nome, clique na linha que foi desenhada no mapa. <br>
                                A seguinte janela será exibida: <br>
            
                            <div class="img01" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 7.PNG"
                                alt="Janela de edição de nome"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>
                            <br>
                                (Nela, é possível alterar o nome da linha, como exemplificado na
                                imagem.)
                            </p>

                            <br>

                            <p class="PassoPassoSub">3 - Adição de atributos</p>
                            <p style="float: left;">
                                Para adicionar atributos (informações complementares), <br>
                                clique no ícone de "+" localizado abaixo das Tabelas. <br>
                                Uma mensagem será exibida  <br>
                                para que você selecione a camada de desenho desejada: <br>
            
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 9.PNG"
                                alt="Janela de seleção de camada"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>
            
                                <p style="float: left;"> Em seguida, <br>
                                uma nova janela permitirá adicionar <br>
                                ou modificar a
                                quantidade e o nome dos campos: <br>
                            </p>
                            <div class="img02"  style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 11.PNG"
                                alt="Janela de edição de campos"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <p style="float: left;">
                                Para finalizar, <br>
                                clique na linha criada para verificar <br>
                                se as alterações foram aplicadas corretamente. <br>
                                Se o processo for bem-sucedido, <br>
                                a mensagem abaixo será exibida: <br>
                            </p>
                            <br>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 10.PNG"
                                alt="Mensagem de confirmação"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>
                            </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_circulos" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1 - Criar Círculos no Mapa</p>
                            <p>
                                Para criar um círculo, primeiro, ative o ícone/opção de habilitar os desenhos e selecione a camada em que deseja trabalhar. 
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 2.PNG"
                                alt="Ícone de camadas ativado"
                                style="max-width: 25px"/>
                            <br />

                                Com o mapa aberto e o ícone ativado, clique no ícone para desenhar os círculos:

                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 1.PNG"
                                alt="Ícone de desenhar circulos"
                                style="max-width: 25px"
                            />
                            <br>
          
                                Para desenhar um círculo, basta seguir um processo bem simples. Primeiro, você deve clicar no ícone de círculo na barra de ferramentas.
                                Em seguida, posicione o cursor no local onde você quer que o centro do círculo seja. Depois, clique e segure o botão do mouse, arrastando-o para fora.
                                O círculo crescerá conforme você arrasta. Por fim, solte o botão do mouse quando o círculo estiver com o tamanho desejado.

                                <br>

                                Veja os exemplos abaixo para ter uma imagem visual de como ficariam os círculos no mapa.
                            </p>
                            <br>

           
                            <p>Exemplo 1</p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 2.PNG"
                                alt="Desenho de circulos"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <p>Exemplo 2</p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 5.PNG"
                                alt="Desenho de circulos"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>

                            <p class="PassoPassoSub">2 - Renomear os círculos</p>
                            <p>Com o círculo desenhado, selecione o ícone Tabela de Atributos. Em seguida, clique no ícone:  
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 5.PNG"
                                alt="Ícone de Tabela de Atributos"
                                style="max-width: 25px"

                            />
                            <br>
                            Em seguida, clique no ícone :
                            <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 6.PNG"
                                alt="Ícone para edição"
                                style="max-width: 25px"
                            />
                            <br>
                                Com o círculo desenhado, selecione o ícone Tabela de Atributos. Em seguida, clique no ícone que aparecerá abaixo.
                                Após clicar no círculo que você desenhou, uma janela de edição será exibida imediatamente.
                                Essa nova janela permitirá que você altere o nome do objeto, facilitando a sua organização e identificação no mapa.
                            </p>

                            <p>Exemplo 1</p>
                            <div class="img01" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 3.PNG"
                                alt="Janela de edição de nome"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>

                            <p>Exemplo 2</p>
                            <div class="img01" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 4.PNG"
                                alt="Janela de edição de nome"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>
                            <p class="PassoPassoSub">3 - Modificação nos atributos</p>
                            <p>
                                Para incluir informações adicionais, o usuário deve acionar o ícone de adição, 
                                representado pelo símbolo +, que está posicionado na seção inferior das tabelas. 
                                Após essa ação, será exibida uma interface de solicitação, na qual será necessário selecionar a camada de desenho apropriada 
                                para a inserção dos novos elementos.
                            </p>
                            <br>

                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/linhas 9.PNG"
                                alt="Janela de seleção de camada"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>
                            <br>
                                (Para continuar, por favor, preste atenção aos próximos passos!)
                            <br>
                            <br>
                            <p>
                                Após a seleção da camada de interesse, uma nova interface de usuário será apresentada,
                                a qual disponibiliza funcionalidades para a gestão completa dos atributos de dados. 
                                Por meio desta ferramenta, o usuário poderá realizar ajustes minuciosos,
                                tais como a adição de novos campos, a modificação da quantidade de campos existentes e a redefinição de seus respectivos nomes. 
                                Tal processo permite uma personalização detalhada para atender a requisitos específicos, 
                                como a inclusão de informações de endereçamento, conforme ilustrado no exemplo a seguir.
                            </p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 9.PNG"
                                alt="Janela de edição de campos"
                                style="max-width: 350px; margin:0;"
                                />
                            </div>

                            <br>

                            <p>
                                Para finalizar suas anotações, clique no botão Tabelas de
                                Atributos e, em seguida, no ícone que se assemelha a uma caneta e um papel.
                                <br>

                                (Os botões que você tem que deixar selecionado
                                para realizar essa etapa são os em verde claro) 
              
                                <br>

                                Por fim, clique no círculo para abrir um campo
                                onde você poderá modificar o nome
                                e os outros campos que foram adicionados.
                            </p>

                                <br>
                
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Círculos 8.PNG" alt="" style="max-width: 350px; margin:0;"/>
                            </div>
                            <br>
                  
          
                            </div>
                        </div>
                        </div>

                        <!--fim alice-->

                        <!--incio jessica-->
                        <div id="filtros_adicionar_filtro_na_camada_restrita" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1- Selecione</p>
                            <p style="display:flex; align-items:center; margin: 0; gap: 5px;">
                                Ao entrar no mapa restrito do SIGA selecione o ícone de "Temas
                                Disponíveis"
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 1.PNG"
                                alt=""
                                class=""
                                />
                           </p>
                                <br>
                            <p style="margin: 0;">
                                Depois de acessar os temas disponíveis clique na opção "Camada Restrita", "SEG_CIDADA_CAM_MONITORA" e no botão "Clique para mostrar/ocultar botões adicionais"<br />
                                Assim como o exemplo abaixo.
                            </p>

                            <div class="img03">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 2.PNG"
                                alt="img03"
                                style="max-width: 450px"
                                />
                            </div>
                            <br>
                            <p class="PassoPassoSub">2- Opções.</p>
                            <p>
                                Assim que você clicar vai poder ver algumas opções para
                                selecionar. A primeira serve para se aproximar a camada e a segunda você
                                consegue selecionar um filtro desejado para a camada que
                                preferir. Além disso você pode ajustar a opacidade através
                                do controle deslizante.

                                <br>
                                <br>

                                <!-- <div class="info">
                                                    (Escolha uma forma de download de sua preferência para continuar)
                                                </div> -->
                            </p>
                            <div class="img02">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 3.PNG"
                                alt="img02"
                                style="max-width: 450px"
                                />
                            </div>

                            <br>
                            <br>

                            <p class="PassoPassoSub">3- Filtro.</p>
                            <p>
                                Na parte para selecionar um filtro basta apenas digitar o
                                atributo desejado, escolha a segunda opção e digite o valor.
                                <br>
                                Para finalizar clique em "Ok".
                                <br>
                                <br>
                                (Caso queira excluir as opções digitadas, basta apertar em "Limpar
                                filtro".).
                            </p>
                            <!--
                                                    por exemplo:
                                                    <br>
                                                    <br>
                                                    Identificação;
                                                    <br>
                                                    Palavras Chave;
                                                    <br>
                                                    Extenção Geográfica;
                                                    <br>
                                                    Declaração de Qualidade;
                                                    <br>
                                                    Responsável;
                                                    <br>
                                                    Status;
                                                    <br>
                                                    E um resumo sobre o tema.
                                                </p>-->

                            <div class="img03">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 4.PNG"
                                alt="img03"
                                style="max-width: 450px"
                                />
                            </div>
                            </div>
                        </div>
                        </div>

                        <div id="como_selecionar_camadas_no_mapa" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            
                            <p class="PassoPassoSub">1- Selecione.</p>
                            <p style="float: left; margin:0;">
                              Após fazer seu login na área restrita do SIGA,<br />
                                clique na opção "Meu mapa restrito"
                            </p>

                            <div class="img03" style="display:flex; justify-content:center;">
                              <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/como selecionar camada no mapa 1.PNG"
                                alt="img03"
                                style="max-width: 300px; margin:0;"
                              />
                            </div>
                            <br />

                            <!--      <div class="info">
                                            (Se preferir, você também pode realizar a
                                                pesquisa utilizando o nome da rua do lote, selecionando a opção "Logradouro Oficial Santo André"
                                                logo
                                                acima.).
                                        </div>-->

                            <br>
                            <br>

                            <p class="PassoPassoSub">2- Clique em "Temas Disponíveis".</p>
                            <p style="margin:0; display: flex; align-items: center; gap: 5px;">
                                Assim que carregar o mapa vá para o menu no lado esquerdo e clique
                                neste ícone:
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/como selecionar camada no mapa 2.png"
                                alt=""
                                class=""
                                />
                            </p>
                                <br>
                            <p style="margin:0;">
                                Depois de acessar o ícone de temas selecione a camada que deseja
                                verificar.
                                No caso desse exemplo estarei usando a opção "Mais Acessados" e
                                "Câmeras".
                            </p>

                            <div class="img02">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/como selecionar camada no mapa 3.PNG"
                                alt="img02"
                                style="max-width: 300px"
                                />
                            </div>

                            <br>
                            <br>

                            <p class="PassoPassoSub">3- Confira a camada.</p>
                            <p style="float:left;">
                                Agora você já pode conferir a camada escolhida.<br />
                                Assim como o exemplo ao lado.

                                <!--
                                                    por exemplo:
                                                    <br>
                                                    <br>
                                                    Identificação;
                                                    <br>
                                                    Palavras Chave;
                                                    <br>
                                                    Extenção Geográfica;
                                                    <br>
                                                    Declaração de Qualidade;
                                                    <br>
                                                    Responsável;
                                                    <br>
                                                    Status;
                                                    <br>
                                                    E um resumo sobre o tema.
                                                </p>-->
                            </p>

                            <div class="img03" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/como selecionar camada no mapa 4.PNG"
                                alt="img03"
                                style="max-width: 300px; margin:0;"
                                />
                            </div>
                            </div>
                        </div>
                        </div>

                        <div id="filtros_download_e_personalizacao_da_camada" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1- Selecione</p>
                            <p style="margin:0; display:flex; align-items:center; gap:5px;">
                                Ao entrar no mapa restrito do SIGA selecione o ícone de "Temas
                                Disponíveis"
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 1.PNG"
                                alt=""
                                class=""
                                />
                            </p>
                                <br>
                                <br>
                            <p style="margin:0;">
                                Depois de acessar os temas disponíveis clique na opção "Camada
                                Restrita", "SEG_CIDADA_CAM_MONITORA" e no botão "Clique para mostrar/ocultar
                                botões adicionais" <br>Assim como o exemplo abaixo.
                            </p>

                            <div class="img01" style="display: flex; justify-content: center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Adicionar filtros na camada restrita 2.PNG"
                                alt="img01"
                                style="max-width: 500px; margin:0;"
                                />
                            </div>
                            <br>

                            <!--    <div class="info">
                                            (Caso não encontre, você pode usar a ferramenta de pesquisa acima "Pesquisar Camadas").
                                        </div> -->

                            <br>
                            <br>

                            <p class="PassoPassoSub">2- Opções.</p>
                            <p style="float: left">
                                Assim que você clicar vai poder ver algumas opções para selecionar
                                e <br>clique na terceira opção para fazer seu Download.
                                <br>
                                <br>

                                <!-- <div class="info">
                                                    (Escolha uma forma de download de sua preferência para continuar)
                                                </div> -->
                            </p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Download e Personalização da Camada 1.PNG"
                                alt="img02"
                                style="max-width: 300px; margin:0;"
                                />
                            </div>

                            <br>
                            <br>

                            <p class="PassoPassoSub">3- Alterar estilo</p>
                            <p style="float: left">
                                Para alterar o estilo da camada selecione a quarta opção.
                            </p>
                            <div class="img03" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Download e Personalização da Camada 2.PNG"
                                alt="img03"
                                style="max-width: 300px; margin:0;"
                                />
                            </div>
                            <br>
                            <p style="float: left">
                            (Para finalizar você pode estilizar da forma que preferir
                            <br>mudando as cores e espessura.).
                            </p>

                            <div class="img03">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Download e Personalização da Camada 3.PNG"
                                alt="img03"
                                style="max-width: 300px"
                                />
                            </div>
                            </div>
                        </div>
                        </div>

                        <div id="medida_de_area" style="display: none">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1- Selecione</p>
                            <p style="margin:0;">
                                Para começar, assim que você abrir o SIGA selecione o "Meu Mapa
                                Restrito" e no menu lateral clique no ícone "Medida <span style="display:flex; align-items:center; gap:5px;">de Área".
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Medida da Área 1.PNG" alt="" class="" /></span>
                                <br>
                            </p>

                            <p style="margin:0; display:flex; align-items:center; gap:5px;">
                                Após isso clique no ícone ao lado também chamado de "Medida de
                                Área".
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Medida da Área 2.PNG" alt="" class="" />
                            </p>

                            <br>
                            <br>

                            <p class="PassoPassoSub">2- Faça sua medida</p>
                            <p style="float: left">
                                Após fazer o passo a passo número um você já pode medir a <br>
                                distância que quiser, assim como o exemplo abaixo:
                                <br>
                                <br>
                            </p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Medida da Área 3.PNG"
                                alt="img02"
                                style="max-width: 200px; margin:0;"
                                />
                                <br>
                            </div>
                            <p style="float: left;">
                                (Para selecionar a distância que precisa, basta clicar uma vez<br /> em cima do ponto azul onde termina a distância e<span style=" display: flex; align-items: center; gap: 5px;">clicar no ícone:
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Medida da Área 5.PNG" alt="" class="" />).</span> 
                            </p>

                            <div class="img02">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Medida da Área 4.PNG"
                                alt="img02"
                                style="max-width: 200px"
                                />
                            </div>

                            <!-- <p class="PassoPassoSub">3- Exemplo</p>
                                        <p style="float: left;">
                                            A seguir, apresento um exemplo de como
                                                <br>
                                            a visualização ficará após o ajuste da opacidade das bases.



                                
                                                    por exemplo:
                                                    <br>
                                                    <br>
                                                    Identificação;
                                                    <br>
                                                    Palavras Chave;
                                                    <br>
                                                    Extenção Geográfica;
                                                    <br>
                                                    Declaração de Qualidade;
                                                    <br>
                                                    Responsável;
                                                    <br>
                                                    Status;
                                                    <br>
                                                    E um resumo sobre o tema.
                                                </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/VIDEO_AULAS/imagens/Ferramenta de Opacidade das Bases 5.PNG" alt="img03" style="max-width: 450px;">
                                            </div> -->
                            </div>
                        </div>
                        </div>

                        <div id="mensagem_ao_entrar_usuario_ainda_nao_tem_camadas_na_area_restrita" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            
                            <p class="PassoPassoSub">1- Selecione "Meu Mapa Restrito"</p>

                            <p style="float: left">
                                Selecione a opção "Meu Mapa Restrito".
                                <br>
                            </p>

                            <div class="img01" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/como selecionar camada no mapa 1.PNG"
                                alt="img01"
                                style="max-width: 300px; margin:0;"
                                />
                            </div>
                            <br>

                            <div class="info"></div>

                            <br>
                            <br>

                            <p class="PassoPassoSub">2- Mensagem</p>
                            <p style="float: left">
                                Assim que entrar no mapa já vai aparecer a <br>
                                mensagem, assim como o exemplo abaixo:
                                <br>
                                <br>

                                <!-- <div class="info">
                                                    (Escolha uma forma de download de sua preferência para continuar)
                                                </div> -->
                            </p>
                            <div class="img02" style="display:flex; justify-content:center;">
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/Mensagem ao entrar 1.PNG"
                                alt="img02"
                                style="max-width: 300px; margin:0;"
                                />
                            </div>

                            <br>
                            <br>

                            <!--             <p class="PassoPassoSub">3- Exemplo</p>
                                        <p style="float: left;">
                                            A seguir, apresento um exemplo de como
                                                <br>
                                            a visualização ficará após o ajuste da opacidade das bases.



                                
                                                    por exemplo:
                                                    <br>
                                                    <br>
                                                    Identificação;
                                                    <br>
                                                    Palavras Chave;
                                                    <br>
                                                    Extenção Geográfica;
                                                    <br>
                                                    Declaração de Qualidade;
                                                    <br>
                                                    Responsável;
                                                    <br>
                                                    Status;
                                                    <br>
                                                    E um resumo sobre o tema.
                                                </p>

                                            <div class="img03">
                                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/VIDEO_AULAS/imagens/Ferramenta de Opacidade das Bases 5.PNG" alt="img03" style="max-width: 450px;">
                                            </div>-->
                            </div>
                        </div>
                        </div>
                        <!--fim jessica-->

                        <!--começo yasmin-->
                        <div id="camada_de_desenho_poligono" style="display: none; width:100%;">
                        <h1></h1>
                        <div class="container">
                            <div class="passo">
                            <p class="PassoPassoSub">1-Como utilizar?</p>

                            <p>
                                Ao entrar no mapa restrito, procure o ícone de lápis para
                                habilitar as ferramentas de desenho.
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 1.PNG" alt="img02" />
                                <br>
                                Em seguida, clique no ícone de polígono para escolher a camada e
                                começar a desenhar.
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 2.PNG" alt="img02" />
                                <br>
                                Por fim, trace a forma desejada diretamente no mapa.
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 3.PNG" alt="img02" />
                            </p>
                            <p class="PassoPassoSub">2 - Como mudar o nome dos polígonos</p>
                            <p>
                                Após desenhar o polígono no mapa, clique no ícone mostrado abaixo:

                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 1.3.PNG"
                                alt="Ícone para acessar opções de edição"
                                />

                                Isso abrirá três novos ícones. Você deve clicar no terceiro ícone,
                                como mostrado ao lado:

                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 1.4.PNG"
                                alt="Ícone para editar o nome do polígono"
                                />

                                Em seguida, clique sobre o polígono que deseja editar. As
                                informações do polígono serão exibidas, e logo acima delas você
                                verá o campo onde poderá alterar o nome.
                            </p>

                            <div class="img01" style="display:flex; justify-content:center;">
                                <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 1.5.PNG"
                                    alt="img01"
                                    style="max-width: 450px; margin:0;"
                                />
                            </div>
                            
                            <p class="PassoPassoSub">3-Utilidades dos ícones</p>
                            <p>
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 4.PNG" alt="img02" />:
                                Usado para adicionar um ponto simples no mapa.<br/><br />
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 5.PNG" alt="img02" />:
                                Utilizado para desenhar uma linha ou uma polilinha, que é uma
                                série de segmentos de linha conectados.<br /><br />
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 6.PNG" alt="img02" />:
                                Serve para desenhar uma área em forma de círculo, geralmente
                                definindo um ponto central e um raio. <br /><br />
                                <img
                                src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 7.PNG"
                                alt="img02"
                                />:A principal ferramenta para desenhar uma área fechada ou um
                                polígono, unindo vários pontos para formar um formato irregular.
                                <br /><br />
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 8.PNG" alt="img02" />:
                                Permite desenhar uma forma à mão livre, sem seguir linhas retas,
                                ideal para áreas com contornos irregulares. <br /><br />
                                <img src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho 9.PNG" alt="img02" />:
                                Este ícone é comumente usado para mover, redimensionar ou
                                manipular a forma (ponto, linha ou polígono) que você desenhou.
                                <br /><br />

                                <br>
                                <!-- <div class="info">
                                        (as informações podem variar de acordo com o local escolhido)
                                    </div>-->
                            </p>
                            </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_modificar_e_redimensionar" style="display: none; width:100%;">
                        <div class="container">
                            <div class="passo">
                                <p class="PassoPassoSub">1-Como utilizar a ferramenta?</p>
                                <p>
                                    Ao entrar no mapa da área restrita, procure pelo ícone de lápis
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho modificar 1.PNG"
                                    alt="img02"
                                    />. Em seguida, escolha uma camada neste ícone
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho modificar 2.PNG"
                                    alt="img02"
                                    />
                                    e desenhe o polígono de sua preferência. Se desejar editar o
                                    polígono, vá até a ferramenta de modificar e redimensionar
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho modificar 3.PNG"
                                    alt="img02"
                                    />. Faça as alterações que quiser, seja no formato, tamanho ou
                                    local. A alteração será salva automaticamente. Para excluir o
                                    polígono, clique no ícone da lixeira
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho modificar 4.PNG"
                                    alt="img02"
                                    />.
                                </p>

                                <p class="PassoPassoSub">2-Exemplo de uso</p>
                                <p>
                                    A camada de desenho é extremamente útil para o planejamento. Por
                                    exemplo, uma empresa pode usar a ferramenta para demarcar
                                    visualmente no mapa a área exata onde um novo empreendimento será
                                    construído. Essa marcação pode incluir a futura entrada de
                                    veículos, a área do estacionamento e até mesmo a localização de
                                    novos acessos, tudo de forma precisa e direta no mapa da cidade.
                                </p>
                                <br>
                            <!--<div class="info">
                                        (as informações podem variar de acordo com o local escolhido)
                                    </div>-->
                        </div>
                        </div>
                        </div>

                        <div id="camada_de_desenho_editar_camada_e_ou_geometria_existente" style="display: none">
                        <div class="container">
                            <div class="passo">
                                <p class="PassoPassoSub">1-Como utilizar?</p>
                                <p>

                                    Para utilizar a ferramenta, acesse o mapa restritivo e clique
            
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de editar 1.PNG"
                                    alt="Ícone de lápis"
                                    style="vertical-align: middle; max-height: 22px"
                                    /> no ícone de lápis. Em seguida, desenhe um polígono sobre o mapa e
                                    clique no ícone com a letra "A" para nomear a nova camada. 
             
          
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de editar 2.PNG"
                                    alt="Ícone com a letra A"
                                    style="vertical-align: middle; max-height: 22px"
                                    />
                                    <br />
                                    Clique em "Camada de desenho" e escolha o nome que desejar. Após salvar, a camada
                                    aparecerá listada neste ícone
           
            
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de editar 4.PNG"
                                    alt="Ícone de lista de camadas"
                                    style="vertical-align: middle; max-height: 22px"
                                    />  . Para alterar a cor da linha do polígono ou 
                                    modificar o nome da 
                                    camada, clique no ícone de pincel.

                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de editar 5.PNG"
                                    alt="Ícone de pincel"
                                    style="vertical-align: middle; max-height: 22px"
                
                                    />
                                    
                                    <br />
                                    Isso abrirá a primeira tela de configuração de estilo.
                                    Selecione a opção "Camada" e clique em OK. Em seguida, escolha a
                                    camada na lista e confirme novamente. Uma segunda tela será
                                    exibida, onde você poderá ajustar o preenchimento, a cor e a
                                    espessura da linha, além da cor e visibilidade do nome da camada.
                                    <br>

                                    Abaixo está um exemplo de como a camada pode aparecer após ser
                                    nomeada e configurada:
                                </p>

                                <div class="img01" style="display:flex; justify-content:center;">
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de editar 3.PNG"
                                    alt="Exemplo da camada de desenho nomeada"
                                    style="max-width: 300px; height: auto; margin:0;"
                                    />
                                </div>

                                <p class="PassoPassoSub">2-Utilidades da ferramenta:</p>
                                <p>
                                    Tanto na vida cotidiana quanto na vida empresarial essa ferramenta
                                    tem grande importância para ajustar o tamanho de terrenos ou mover
                                    o endereço de um lugar para o ponto certo. Já nas empresas, ela
                                    ajuda a manter o mapa das cidades e dos projetos sempre atualizado
                                    para não ter erro no planejamento.
                                </p>
                                <br>
                                <!--<div class="info">
                                            (as informações podem variar de acordo com o local escolhido)
                                        </div>-->
                            </div>
                        </div>
                        </div>
     
                        <div id="camada_de_desenho_download_e_upload" style="display: none; width:100%;">
                        <div class="container">
                            <div class="passo">
                               <p class="PassoPassoSub">1-Como fazer o Download de polígonos?</p>

                                <p style="float: left;">
                                    Para utilizar a ferramenta de camada de desenho com a opção de<br>
                                    download, primeiro acesse o mapa restrito. Se desejar fazer o <br>
                                    download de um polígono que já foi criado, clique neste ícone <br>
          
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de Download e Upload 1.PNG"
                                    alt=""
                                    />

                                    e escolha a camada de sua preferência. Depois, escolha o formato <br>
                                    para o download, se será GeoJSON ou Shapefile. <br>
                                </p>
                                <div>
                                    <img
                                        src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de Download e Upload 3.PNG"
                                        alt="" style="max-width: 550px; height: auto; margin-left: 30px; border: 2px solid transparent; border-radius: 15px;" />
                                </div>

                                <p class="PassoPassoSub">2-Como fazer o Upload de polígonos?</p>
                                <p >
                                    Ainda no mapa restrito, para fazer o upload clique neste ícone 
                                    <img
                                    src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de Download e Upload 2.PNG"
                                    alt=""
                                    />. Em seguida, aparecerá a opção de escolher um arquivo. Ao
                                    clicar nela, sua pasta será exibida para que você possa selecionar 
                                    o arquivo de sua preferência. Por fim, este arquivo será exibido 
                                    no mapa. 
                                </p>
                                <div class="img01" style="display:flex; justify-content:center;">
                                    <img
                                        src="https://siga.santoandre.sp.gov.br/ARQUIVOS/TUTORIAIS/imagens/restrita/camada de desenho de Download e Upload 4.PNG"
                                        alt="" style="max-width:330px; margin:0; border: 2px solid transparent; border-radius: 15px;" />
                                </div>
                                <br>
                                <p class="PassoPassoSub">
                                    3-Download e Upload de Dados Geográficos
                                </p>
                                <p>
                                    A ferramenta "Download e Upload" do SIGA Santo André é uma ponte
                                    entre o ambiente online e o seu computador. Ela permite que você
                                    salve seus desenhos do mapa e importe arquivos de outros
                                    programas, facilitando o backup, a análise offline e a integração
                                    de dados de diferentes fontes em um único lugar.
                                </p>

                                <br>
                                <!-- <div class="info">
                                            (as informações podem variar de acordo com o local escolhido)
                                        </div>-->
                            </div>
                        </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <script>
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
            const videoBaseUrl = "https://siga.santoandre.sp.gov.br/ARQUIVOS/VIDEO_AULAS/";

            // 2. Processa o nome do vídeo para criar um ID válido.
            // A função `removerAcentos` é mantida como no original.
            const videoId = removerAcentos(nomVideo)
                .toLowerCase()
                .replace(/^.*?-\s*/, '')
                .replace(/ /g, '_')
                .replace(/\//g, '_')
                .replace(/:/g, '')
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

            document.body.style.overflow = 'auto';
            document.getElementById('modal').style.display = 'none';
        }

        function toggleDescricao(seta) {
            var descricao = seta.parentElement.nextElementSibling;

            if (descricao.style.display === "none" || descricao.style.display === "") {
                descricao.style.display = "block";
                seta.textContent = "▲"; // Muda a seta para cima
            } else {
                descricao.style.display = "none";
                seta.textContent = "▼"; // Muda a seta para baixo
            }
        }

    </script>

</div>
</form>
</asp:Content>




