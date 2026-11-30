<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Indicadores.aspx.cs" Inherits="WebInterface.Indicadores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.css">
    <link rel="stylesheet" href="Includes/cookies/cookiealert.js">
    <script src="Includes/JavaScripts/jquery.min.js"></script>
    <script>
        jQuery(function(){
            jQuery('.showSingle').click(function(){
               var target = $(this).attr('target');
                $('#div'+target).toggle('.hide');
            });
        });
    </script>
    <style>
        body { font-family: Arial, sans-serif; padding: 20px; }
        .painel { border: 1px solid #ccc; border-radius: 8px; padding: 15px; width: 300px; }
        h2 { margin-top: 0; }
        .valor { font-size: 2em; color: #2c7; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-100">
            <p class="Titulo">Indicadores do SIGA
            </p>
                <div class="PainelGoogleAnalytics">
                    <asp:Literal ID="litDadosBD" runat="server" />
                </div>
                <div class="PainelGoogleAnalytics">
                    <p class="Subtitulo">Hoje</p>
                    <asp:Literal ID="litIndicadoresDiaria" runat="server" />
                </div>
                <div class="PainelGoogleAnalytics">
                    <p class="Subtitulo">Últimos 07 dias</p>
                    <asp:Literal ID="litIndicadores7Dias" runat="server" />
                </div>
                <br />
                <div class="PainelGoogleAnalytics">
                    <p class="Subtitulo">Últimos 30 dias</p>
                    <asp:Literal ID="litIndicadores30Dias" runat="server" />
                </div>
                <div class="PainelGoogleAnalytics-graficos">
                    <div style="flex: 1;">
                        <p class="Subtitulo">Úsuários ativos</p>
                        <canvas id="graficoUsuariosAtivos"></canvas>
                    </div>
                    <div style="flex: 1;">
                        <p class="Subtitulo">Úsuários novos</p>
                        <canvas id="graficoNovosUsuarios"></canvas>
                    </div>
                </div>
                <br />
                <div class="PainelGoogleAnalytics-graficos">
                    <div style="flex: 1;">
                        <p class="Subtitulo">Visualizações por Sessão</p>
                        <canvas id="graficoVisualizacoesPorSessao"></canvas>
                    </div>
                    <div style="flex: 1;">
                        <p class="Subtitulo">Taxa de Engajamento</p>
                        <canvas id="graficoTaxaEngajamento"></canvas>
                    </div>
                </div>
                <br />
                <div class="PainelGoogleAnalytics-graficos">
                    <div style="flex: 1;"></div>
                    <div style="flex: 1;">
                        <p class="Subtitulo">Progresso</p>
                        <asp:Literal ID="litCardProgress" runat="server" />
                        <br />
                        <asp:Literal ID="litCardProgressNewUsers" runat="server" />
                    </div>
                    <div style="flex: 1;">
                    <p class="Subtitulo">Dispositivos de conexão</p>
                        <canvas id="graficoDispositivo"></canvas> <!-- Rosca -->
                    </div>
                    <div style="flex: 1;"></div>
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
    <script src="Includes/cookies/cookiealert.js"></script>
    <script>
    document.addEventListener('DOMContentLoaded', function() {
    document.querySelectorAll('.contador').forEach(function(el) {
        let ehTempo = el.getAttribute('data-tempo') === 'true';
        let final = el.getAttribute('data-valor');

        if (!ehTempo) {
            // animação números inteiros
            final = parseInt(final);
            let atual = 0;
            let incremento = Math.ceil(final / 200);
            let intervalo = setInterval(() => {
                atual += incremento;
                if (atual >= final) { atual = final; clearInterval(intervalo); }
                el.textContent = atual.toLocaleString('pt-BR');
            }, 20);
        } else {
            // animação tempo HH:mm:ss
            let partes = final.split(':').map(Number);
            let horasF = partes[0], minF = partes[1], segF = partes[2];
            let horasA = 0, minA = 0, segA = 0;

            let intervalo = setInterval(() => {
                if (segA < segF) segA++;
                else if (minA < minF) { minA++; segA = 0; }
                else if (horasA < horasF) { horasA++; minA = 0; segA = 0; }

                el.textContent =
                    String(horasA).padStart(2,'0') + ':' +
                    String(minA).padStart(2,'0') + ':' +
                    String(segA).padStart(2,'0');

                if (horasA === horasF && minA === minF && segA === segF) clearInterval(intervalo);
            }, 50); // velocidade, pode ajustar
        }
    });
});
    </script>
</asp:Content>
