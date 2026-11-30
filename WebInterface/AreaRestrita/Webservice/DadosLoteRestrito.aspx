<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="DadosLoteRestrito.aspx.cs" Inherits="WebInterface.AreaRestrita.Webservice.DadosLoteRestrito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>SIGA</title>
    <link rel="shortcut icon" href="Includes/Imagens/ico_Siga.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link type="text/css" rel="stylesheet" href="Includes/Estilos/style.css"/>
    <script type="text/javascript" src="../../Includes/SweetAlert/sweetalert2.min.js"></script>
    <script type="text/javascript" src="../../Includes/JavaScripts/Loading.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css"/>
    <script>
        document.addEventListener('contextmenu', (event) => {
            event.preventDefault(); // Impede a abertura do menu de contexto
        });
    </script>
    <style>
        .linha-branca {
            background-color: #fff;
            padding: 0px;
        }

        .linha-cinza {
            background-color: #f4f4f4;
            padding: 00px;
        }

        #controls {
            margin-top: 20px;
            text-align: center;
        }

        /* Estilizando o slider */
        input[type="range"] {
            -webkit-appearance: none;
            appearance: none;
            width: 10%; /* O slider ocupará toda a largura disponível */
            height: 10px;
            background: #ddd; /* Inicialmente, a parte não preenchida será cinza */
            border-radius: 5px;
            margin-top: 10px;
            transition: background 0.2s ease-in-out; /* Efeito suave para o hover */
        }

        /* Estilo do botão (thumb) do slider */
        input[type="range"]::-webkit-slider-thumb {
            -webkit-appearance: none;
            appearance: none;
            width: 20px;
            height: 20px;
            background: #267430; /* Cor personalizada da bolinha */
            border-radius: 50%;
            cursor: pointer;
            margin-top: -5px; /* Para centralizar a bolinha no track */
        }

        /* Estilo para o botão (thumb) no Firefox */
        input[type="range"]::-moz-range-thumb {
            width: 20px;
            height: 20px;
            background: #267430; /* Cor personalizada da bolinha */
            border-radius: 50%;
            cursor: pointer;
        }

        /* Hover - alteração do fundo */
        input[type="range"]:hover {
            background: #003a14; /* Cor de fundo quando o mouse estiver sobre o slider */
        }

        /* Efeito de hover na parte do track do slider (apenas no navegador Webkit) */
        input[type="range"]:hover::-webkit-slider-thumb {
            background: #003a14; /* Cor da bolinha ao passar o mouse sobre ela */
        }

        /* Efeito de hover na parte do track do slider (apenas no Firefox) */
        input[type="range"]:hover::-moz-range-thumb {
            background: #003a14; /* Cor da bolinha ao passar o mouse sobre ela */
        }

        input[type="number"] {
            width: 60px;
            text-align: center;
        }
        .buttons {
            margin-top: 20px;
            padding: 10px 20px;
            background-color: #267430;
            color: #fff;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            font-size: 16px;
        }

        .buttons:hover {
            background-color: #003a14;
        }
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div id="loading" class="loadingDiv">
            <div id="loadingMessage"></div>  
        </div>

        <div class="row" style="background-color:#f4f4f4;">
            <p class="Titulo" style="text-align:center;"><br />Dados do Lote<br />
            <asp:Label CssClass="SubSubtituloPreto" style="font-size: large;" ID="lblSQL" runat="server" Text="00.000.000" 
            visible="true"></asp:Label></p>
                <asp:TextBox runat="server" Id="txtSetor" Visible="false"/>
                <asp:TextBox runat="server" Id="txtQuadra" Visible="false"/>
                <asp:TextBox runat="server" Id="txtLote" Visible="false"/>
        </div>
        <asp:Repeater id="rpDadosLotePrivado" runat="server" >
             <ItemTemplate>
                <div class="col-100 <%# Container.ItemIndex % 2 == 0 ? "linha-branca" : "linha-cinza" %>">
                    <div class="col-33 SubSubtituloPretoBold" style="padding: 5px;">
                        <%# Eval("Título") %>:&nbsp;
                    </div>
                    <div class="col-66 SubSubtituloPreto" style="padding: 5px;">
                       <%# Eval("Valor") %>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <div class="row">
            <div class="col-100 Texto10Vermelho" style="font-size:12px;">
                <b>(1)</b> Lei 10.191/19 - Anexo II<br />
                <b>(2)</b> Lei 9.924/16 Art.43 Parágrafo 7<br />
                <b>(3)</b> Lei 9.924/16 Art.81 Parágrafo 1<br />
				<b>(4)</b> Lei 9.924/16 – Anexo III e V
            </div>
        </div>
        <div class="row" style="background-color:#f4f4f4;">
            <p class="Titulo" style="text-align:center;"><br />Interferências ou Restrições<br />
            <asp:Repeater id="rpDadosInterferencia" runat="server" >
                 <ItemTemplate>
                    <div class="col-100 <%# Container.ItemIndex % 2 == 0 ? "linha-branca" : "linha-cinza" %>">
                        <div class="col-33 SubSubtituloPretoBold" style="padding: 5px;">
                            <%# Eval("Título") %>:&nbsp;
                        </div>
                        <div class="col-66" style="padding: 5px;">
                            <asp:Label CssClass="SubSubtituloPreto" ID="lblTituloLogradouro" runat="server" Text='<%# Eval("Valor") %>' Visible="true"></asp:Label>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <br />
        <br />
        <div class="row" style="background-color:#f4f4f4;">
            <div style="text-align:center;padding-top:10px;">
                <asp:Button id="btnVisualizar" runat="server" CssClass="botao" Text="Visualizar Croqui" Width="150px" 
                    CausesValidation="False" OnClick="btnVisualizar_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
            </div>
                <div class="col-100">
                    <div id="divCroqui" runat="server" clientidmode="Static" visible="false">
                        <p class="Titulo" style="text-align:center;"><b>Croqui</b></p>
                         <div id="viewer-container" style="width: 100%;height: 600px;border: 2px solid #045127;overflow: auto;position: relative;">
                            <div id="viewer" style="min-width: 800px;min-height: 600px;"></div> <!-- Área onde a imagem será exibida -->
                        </div>

                        <div id="controls">
                            <label for="size-slider">Tamanho da Imagem:</label>
                            <input type="range" id="size-slider" min="10" max="300" value="80">
                            <input type="number" id="size-input" value="80" min="10" max="300">
                            <span>%</span>
                        </div>

                        <div id="buttons" style="display: flex; justify-content: center;">
                            <asp:Button id="btnReturn" runat="server" CssClass="buttons" Text="Voltar" Width="100px"
                                 CausesValidation="False" OnClick="btnReturn_Click" onkeypress="javascript:return handleEnter(this, event);" OnClientClick="mostrarLoading()"/>
                            &nbsp;
                            <asp:Button id="btnDownload" runat="server" CssClass="buttons" Text="Baixar Arquivo" Width="142px"
                                 CausesValidation="False" OnClick="btnDownload_Click" onkeypress="javascript:return handleEnter(this, event);"/>
                            &nbsp;
                            <button class="buttons" style="width:100px" onclick="Imprimir()">Imprimir</button>
                        </div>
                    </div>
                </div>
        </div>
        <script>

            const sizeSlider = document.getElementById('size-slider');
            const sizeInput = document.getElementById('size-input');
            if (sizeInput) {
                // Impede a ação do Enter no campo de número
                document.getElementById('size-input').addEventListener('keydown', function (event) {
                    if (event.key === 'Enter') {
                        event.preventDefault(); // Impede a ação padrão do Enter
                    }
                });
    
                // Função para atualizar o fundo do slider com a parte verde
                function updateSliderBackground() {
                    const value = sizeSlider.value;
                    const percentage = (value - sizeSlider.min) / (sizeSlider.max - sizeSlider.min) * 100; // Calcula a porcentagem do valor
                    sizeSlider.style.background = `linear-gradient(to right, #4caf50 ${percentage}%, #ddd ${percentage}%)`;
                }

                // Atualiza o fundo ao carregar a página com o valor inicial
                updateSliderBackground();

                // Atualiza o fundo do slider quando o valor for alterado
                sizeSlider.addEventListener('input', updateSliderBackground);

                // Sincroniza o valor do slider com o campo de número e atualiza o fundo do slider
                sizeSlider.addEventListener('input', function() {
                    sizeInput.value = sizeSlider.value;
                    updateSliderBackground(); // Atualiza o fundo do slider ao alterar o valor
                });

                // Sincroniza o valor do campo de número com o slider e atualiza o fundo do slider
                sizeInput.addEventListener('input', function() {
                    sizeSlider.value = sizeInput.value;
                    updateSliderBackground(); // Atualiza o fundo do slider ao alterar o valor manualmente
                });
            }
            // Função para pegar o valor de um parâmetro da URL
            function getUrlParameter(name) {
                const urlParams = new URLSearchParams(window.location.search);
                return urlParams.get(name);
            }

            // Captura os parâmetros da URL
            const setor = getUrlParameter('pCOD_SETOR');
            const quadra = getUrlParameter('pCOD_QUADRA');
            const lote = getUrlParameter('pCOD_LOTE');

            // Verificar se todos os parâmetros necessários foram fornecidos
            if (setor && quadra && lote) {

                // Construir o nome do arquivo a partir dos parâmetros
                const fileName = `${setor}${quadra}${lote}.svg`;
            
                // Construir o caminho completo para o arquivo SVG
                const filePath = `https://siga.santoandre.sp.gov.br/CROQUI/Setor${setor}/${fileName}`;

                // Carregar o arquivo SVG no contêiner
                fetch(filePath)
                    .then(response => {
                        if (!response.ok) {
                            throw new Error(`Erro ao carregar o arquivo: ${response.statusText}`);
                        }
                        return response.text();
                    })
                    .then(svgContent => {
                       // Exibe o conteúdo SVG no visualizador
                        const viewer = document.getElementById('viewer');
                        viewer.innerHTML = svgContent; // Define o conteúdo SVG dentro do elemento viewer
                        // Reduz o tamanho do SVG com escala (CSS ou atributo de tamanho)
                        const svgElement = viewer.querySelector('svg');
                        if (svgElement) {
                            // Ajusta a largura e altura diretamente no elemento SVG
                            svgElement.style.width = '80%'; // Define a largura como 50% do container
                            svgElement.style.height = 'auto'; // Mantém a proporção
                            svgElement.style.display = 'block'; // Centraliza no container, opcional
                            svgElement.style.margin = '0 auto'; // Centraliza horizontalmente

                             // Centralizar a parte desenhada do SVG
                            const bbox = svgElement.getBBox(); // Obtém o tamanho da parte desenhada
                            const width = bbox.width;
                            const height = bbox.height;
                            const x = bbox.x;
                            const y = bbox.y;

                            // Ajustar o viewBox para centralizar a parte desenhada
                            svgElement.setAttribute('viewBox', `${x} ${y} ${width} ${height}`);
                            svgElement.style.transform = 'translate(-50%, -50%)'; // Centraliza o SVG dentro do contêiner
                            svgElement.style.position = 'absolute';
                            svgElement.style.top = '50%';
                            svgElement.style.left = '50%';
                        }

                        // Configura o controle de tamanho
                        const sizeSlider = document.getElementById('size-slider');
                        const sizeInput = document.getElementById('size-input');

                        // Atualiza o tamanho da imagem com base no slider
                        sizeSlider.addEventListener('input', () => {
                            const scale = sizeSlider.value;
                            sizeInput.value = scale; // Atualiza o campo de texto
                            svgElement.style.width = `${scale}%`; // Ajusta a largura
                            svgElement.style.height = 'auto'; // Mantém a proporção
                        });

                        // Atualiza o tamanho da imagem com base no campo de texto
                        sizeInput.addEventListener('input', () => {
                            const scale = sizeInput.value;
                            if (scale >= 10 && scale <= 200) {
                                sizeSlider.value = scale; // Atualiza o slider
                                svgElement.style.width = `${scale}%`; // Ajusta a largura
                                svgElement.style.height = 'auto'; // Mantém a proporção
                            }
                        });

                    })
                    .catch(error => {
                        console.error('Erro:', error);
                    });
            } else {
                alert('Parâmetros da URL estão incompletos!');
            }
                function Imprimir() {
                    // Cria uma nova janela ou documento para impressão
                    const printWindow = window.open('', '', 'width=800,height=600');
    
                    // Pega o conteúdo SVG da área de visualização
                    const svgContent = document.getElementById('viewer').innerHTML;

                    // Gera o conteúdo HTML para a impressão
                    printWindow.document.write('<html><head></head><body style="margin: 0; padding: 0; font-family: Arial, sans-serif;">');
                    printWindow.document.write('<header style="width: 100%; text-align: center; padding: 10px 0;">');
                    printWindow.document.write('<img src="../../Includes/Imagens/SIGA--logo-brasao-para-PDF.png" alt="" style="width: 100%; margin-bottom: 10px;">');
                    printWindow.document.write('</header>');
                    printWindow.document.write('<h2 style="text-align:center; margin-bottom: 20px;">CROQUI - Classificação Fiscal: ' + setor + '.' + quadra + '.' + lote + '</h2>'); // Título opcional

                    // Cria um container para o SVG
                    printWindow.document.write('<div id="print-svg-container" style="width: 100%; height: calc(100vh - 220px); overflow: hidden; display: flex; justify-content: center; align-items: center; box-sizing: border-box; padding: 10px;">');
                    printWindow.document.write(svgContent);
                    printWindow.document.write('</div>');

                    printWindow.document.write('</body></html>');

                    // Fecha a janela para que o navegador possa preparar a impressão
                    printWindow.document.close();

                    // Espera um pouco para garantir que a impressão seja configurada corretamente e chama a função de impressão
                    printWindow.onload = function () {
                        // Obtém o container do SVG na janela de impressão
                        const svgContainer = printWindow.document.getElementById('print-svg-container');

                        // Ajusta o SVG para preencher o container, respeitando o espaço abaixo dos logos e do título
                        const svgElement = svgContainer.querySelector('svg');
                        if (svgElement) {
                            svgElement.style.width = '100%'; // Preenche a largura do container
                            svgElement.style.height = '100%'; // Preenche a altura do container
                            svgElement.style.objectFit = 'contain'; // Ajusta o SVG para caber dentro do container mantendo a proporção
                            svgElement.style.overflow = 'hidden'; // Garante que nada saia do container
                            svgElement.style.position = 'relative';
                        }

                        // Inicia o processo de impressão
                        printWindow.print();
                        printWindow.close(); // Fecha a janela de impressão após imprimir
                    };
       
                }
        </script>
            <br />
            <br />
     </form>
</asp:Content>
