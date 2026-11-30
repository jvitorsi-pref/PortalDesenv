<%@ Page Title="" Language="C#" MasterPageFile="~/AreaRestrita/Portal.Master" AutoEventWireup="true" CodeBehind="IndicadoresRestrito.aspx.cs" Inherits="WebInterface.AreaRestrita.AdmSiga.IndicadoresRestrito" %>

<%@ Register Src="~/AreaRestrita/Controles/BotaoSair.ascx" TagName="BotaoSair" TagPrefix="uc" %>
<%@ Register Src="~/AreaRestrita/Controles/BotaoVoltar.ascx" TagName="BotaoVoltar" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <script src="https://cdn.jsdelivr.net/npm/echarts/dist/echarts.min.js"></script>

    <style>
    /* --- CSS GERAL --- */
    .row-top {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 20px;
    }

    /* --- TABELA DE INDICADORES --- */
    .tabela-wrapper {
        width: 100%;
        overflow-x: auto; /* Permite scroll horizontal se necessário */
        padding: 0 0 30px 0;
    }

    .tabela-indicadores {
        display: grid;
        grid-template-columns: 1.5fr 1fr 1fr 1fr; /* 4 colunas */
        background: #fff;
        border: 1px solid #e0e0e0;
        border-radius: 8px;
        overflow: hidden;
        margin: 0 auto;
        max-width: 1000px;
        box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        min-width: 600px; /* Garante que a tabela não quebre demais */
    }

    /* Cabeçalho da tabela */
    .col-header {
        background-color: #48a638;
        font-weight: bold;
        padding: 15px;
        text-align: center;
        border-bottom: 2px solid #ddd;
        color: white;
        text-transform: uppercase;
        font-size: 1rem;
    }
    .col-header.first { text-align: left; padding-left: 20px; }

    /* Células de dados */
    .cell-titulo {
        padding: 12px 20px;
        border-bottom: 1px solid #eee;
        font-weight: 600;
        color: #333;
        display: flex;
        align-items: center;
        background-color: #fff;
    }

    .cell-dado {
        padding: 12px;
        border-bottom: 1px solid #eee;
        text-align: center;
        color: #666;
        font-size: 1rem;
        display: flex;
        align-items: center;
        justify-content: center;
        transition: transform 0.2s;
    }

    .cell-dado:hover { transform: scale(1.12); }

    .destaque {
        color: #2e7d32;
        font-weight: bold;
        background-color: #fcfcfc;
    }

    /* --- LAYOUT DE GRÁFICOS E CARDS --- */
    
    /* Container Flexível Responsivo */
    .flex-row-responsive {
        display: flex;
        flex-direction: row;
        gap: 20px;
        justify-content: center;
        width: 100%;
        margin-bottom: 30px;
    }

    /* Item dentro do container flex */
    .chart-wrapper {
        flex: 1;
        background: #fff;
        border-radius: 8px;
        padding: 10px;
        min-width: 300px; /* Evita que o gráfico fique muito estreito */
        box-shadow: 0 2px 4px rgba(0,0,0,0.05);
    }

    /* Área segura para o Canvas do Chart.js */
    .chart-container {
        position: relative;
        height: 300px; /* Altura fixa para o gráfico */
        width: 100%;
    }

    /* Layout específico para o Top 10 Camadas (ocupa 80% no desktop) */
    .top-camadas-container {
        width: 80%;
        margin: 0 auto;
    }

    /* Layout dos Cards de Progresso */
    .progress-cards-container {
        display: flex;
        flex-direction: row;
        gap: 20px;
    }
    .progress-card-item {
        flex: 1;
    }

    .AreaNaveg{
        min-height:275vh;
    }


    /* --- RESPONSIVIDADE (MOBILE/TABLET) --- */
    @media (max-width: 768px) {
        /* Transforma linhas em colunas */
        .flex-row-responsive {
            flex-direction: column;
        }

        .top-camadas-container {
            width: 100%; /* Ocupa tudo no mobile */
        }

        .progress-cards-container {
            flex-direction: column;
        }

        /* Tabela: Esconde colunas menos importantes no mobile */
        .tabela-indicadores { 
            grid-template-columns: 1fr 1fr; 
            min-width: auto; /* Remove largura mínima no mobile */
        }
        .col-header:nth-child(3), .col-header:nth-child(4),
        .cell-dado:nth-child(4n+3), .cell-dado:nth-child(4n+4) {
            display: none; 
        }

        /* Botões do topo */
        .row-top {
            flex-direction: column;
            gap: 10px;
        }
        .row-top > div {
            width: 100%;
            text-align: center !important;
        }

        /* Aumenta a área cinza para mobile */
        .AreaNaveg {
            min-height: 450vh;
        }
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="frmMasterPortal" method="post" runat="server">
        
        <div class="row-top">
            <div style="text-align: left;">
                <uc:BotaoVoltar ID="BotaoVoltar" runat="server" Destino="~/AreaRestrita/Principal.aspx" Modo="redirect" />
            </div>
            <div style="text-align: right;">
                <uc:BotaoSair runat="server" ID="BotaoSair1" />
            </div>
        </div>

        <div class="AreaNaveg">
            <div class="col-100">
                <p class="Titulo" style="text-align: center;">Indicadores do SIGA</p>

                <%-- Geral --%>
                <div style="text-align: center;">
                    <p class="Subtitulo" style="padding-bottom: 4px; border-bottom: 1px lightgray solid; margin-left: 0;">Geral</p>
                    <div class="PainelGoogleAnalytics">
                        <asp:Literal ID="litDadosBD" runat="server" />
                    </div>
                </div>

                <%-- Contador de camadas --%>
                <div class="col-100">
                    <p class="Subtitulo" style="text-align: center; padding-bottom: 4px; border-bottom: 1px lightgray solid; margin-left: 0;">
                        Top 10 Camadas Mais Acessadas
                    </p>
                    <div class="chart-wrapper top-camadas-container">
                        <div class="PainelGoogleAnalytics-graficos" style="position: relative; padding:15px; border-radius: 8px; width: 100%;">
                            <div class="chart-container" style="height: 400px;">
                                <canvas id="graficoCamadasMaisAcessadas"></canvas>
                            </div>
                        </div>
                    </div>
                </div>

                <%-- Comparação --%>
                <div class="col-100">
                    <p class="Subtitulo" style="text-align: center; padding-bottom: 4px; border-bottom: 1px lightgray solid; margin-left: 0;">
                        Performance Comparativa
                    </p>
                    
                    <div class="tabela-wrapper" >
                        <div class="tabela-indicadores">
                            <div class="col-header first">Indicador</div>
                            <div class="col-header">Hoje</div>
                            <div class="col-header">7 Dias</div>
                            <div class="col-header">30 Dias</div>

                            <div class="cell-titulo">Sessões</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblSessoesHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblSessoes7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblSessoes30" runat="server" Text="-" /></div>

                            <div class="cell-titulo">Usuários Ativos</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblUsersHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblUsers7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblUsers30" runat="server" Text="-" /></div>

                            <div class="cell-titulo">Novos Usuários</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblNewUsersHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblNewUsers7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblNewUsers30" runat="server" Text="-" /></div>

                            <div class="cell-titulo">Visualizações</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblViewsHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblViews7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblViews30" runat="server" Text="-" /></div>

                            <div class="cell-titulo">Tempo Médio</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblTempoHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblTempo7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblTempo30" runat="server" Text="-" /></div>

                            <div class="cell-titulo">Consultas Class. Fiscal</div>
                            <div class="cell-dado destaque"><asp:Label ID="lblCFHoje" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblCF7" runat="server" Text="-" /></div>
                            <div class="cell-dado"><asp:Label ID="lblCF30" runat="server" Text="-" /></div>
                        </div>
                    </div>
                </div>

                <%-- Paineis ocultos --%>
                <div style="display:none;"><asp:Literal ID="litIndicadoresDiaria" runat="server" /></div>
                <div style="display:none;"><asp:Literal ID="litIndicadores7Dias" runat="server" /></div>
                <div style="display:none;"><asp:Literal ID="litIndicadores30Dias" runat="server" /></div>

                <%-- Gráficos Analytics --%>
                <div style="text-align: center;">
                    <p class="Subtitulo" style="padding-bottom: 4px; border-bottom: 1px lightgray solid; margin-left: 0;">Gráficos</p>

                    <div class="flex-row-responsive">
                        <div class="chart-wrapper">
                            <p class="Subtitulo" style="margin-left: 0;">Usuários ativos</p>
                            <div class="chart-container">
                                <canvas id="graficoUsuariosAtivos"></canvas>
                            </div>
                        </div>
                        <div class="chart-wrapper">
                            <p class="Subtitulo" style="margin-left: 0;">Usuários novos</p>
                            <div class="chart-container">
                                <canvas id="graficoNovosUsuarios"></canvas>
                            </div>
                        </div>
                    </div>

                    <div class="flex-row-responsive">
                        <div class="chart-wrapper">
                            <p class="Subtitulo" style="margin-left: 0;">Visualizações por Sessão</p>
                            <div class="chart-container">
                                <canvas id="graficoVisualizacoesPorSessao"></canvas>
                            </div>
                        </div>
                        <div class="chart-wrapper">
                            <p class="Subtitulo" style="margin-left: 0;">Taxa de Engajamento</p>
                            <div class="chart-container">
                                <canvas id="graficoTaxaEngajamento"></canvas>
                            </div>
                        </div>
                    </div>

                    <div class="flex-row-responsive">
                        <div class="chart-wrapper" style="flex: 2;">
                            <p class="Subtitulo" style="margin-left: 0;">Progresso</p>
                            <div class="progress-cards-container">
                                <div class="progress-card-item">
                                    <asp:Literal ID="litCardProgress" runat="server" />
                                </div>
                                <div class="progress-card-item">
                                    <asp:Literal ID="litCardProgressNewUsers" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="chart-wrapper" style="flex: 2;">
                            <p class="Subtitulo" style="margin-left: 0;">Dispositivos de conexão</p>
                            <div class="chart-container" style="height: 250px;"> <canvas id="graficoDispositivo" style="margin: 0 auto;"></canvas>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            document.querySelectorAll('.contador').forEach(function (el) {
                let ehTempo = el.getAttribute('data-tempo') === 'true';
                let final = el.getAttribute('data-valor');

                if (!ehTempo) {
                    final = parseInt(final);
                    let atual = 0;
                    let incremento = Math.ceil(final / 200);
                    let intervalo = setInterval(() => {
                        atual += incremento;
                        if (atual >= final) { atual = final; clearInterval(intervalo); }
                        el.textContent = atual.toLocaleString('pt-BR');
                    }, 20);
                } else {
                    let partes = final.split(':').map(Number);
                    let horasF = partes[0], minF = partes[1], segF = partes[2];
                    let horasA = 0, minA = 0, segA = 0;
                    let intervalo = setInterval(() => {
                        if (segA < segF) segA++;
                        else if (minA < minF) { minA++; segA = 0; }
                        else if (horasA < horasF) { horasA++; minA = 0; segA = 0; }
                        el.textContent = String(horasA).padStart(2, '0') + ':' + String(minA).padStart(2, '0') + ':' + String(segA).padStart(2, '0');
                        if (horasA === horasF && minA === minF && segA === segF) clearInterval(intervalo);
                    }, 50);
                }
            });
        });
    </script>
    </form>
</asp:Content>