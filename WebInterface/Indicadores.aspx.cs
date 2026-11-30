using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.AnalyticsData.v1beta;
using Google.Apis.AnalyticsData.v1beta.Data;
using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using PortalSiga.OracleDAL.AreaRestrita;

namespace WebInterface
{
    public partial class Indicadores : System.Web.UI.Page
    {
        public class DailyEngagementData
        {
            public string Date { get; set; }
            public DateTime DateValue { get; set; }
            public double PageViewsPerSession { get; set; }
            public double EngagementRate { get; set; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarDadosBD();//Primeira linha de dados
                CarregarIndicadoresDiaria();//Segunda linha de dados
                CarregarIndicadoresUltimosSeteDias();//Terceira linha de dados
                CarregarIndicadoresUltimosTrintaDias();//Quarta linha de dados

                // Buscar dados Usuários Ativos
                var dadosUsuariosAtivos = BuscarUsuariosAtivosUltimos30Dias();
                string jsonLabelsUsuariosAtivos = Newtonsoft.Json.JsonConvert.SerializeObject(dadosUsuariosAtivos.Select(d => d.Date));
                string jsonDataUsuariosAtivos = Newtonsoft.Json.JsonConvert.SerializeObject(dadosUsuariosAtivos.Select(d => d.ActiveUsers));

                // Buscar dados Novos Usuários
                var dadosNovosUsuarios = BuscarNovosUsuariosUltimos30Dias();
                string jsonLabelsNovosUsuarios = Newtonsoft.Json.JsonConvert.SerializeObject(dadosNovosUsuarios.Select(d => d.Date));
                string jsonDataNovosUsuarios = Newtonsoft.Json.JsonConvert.SerializeObject(dadosNovosUsuarios.Select(d => d.NewUsers));

                // Buscar dados de Engajamento
                var dadosEngajamento = BuscarDadosDeEngajamentoUltimos30Dias();
                string jsonLabelsEngajamento = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.Date));
                string jsonDataVisualizacoesPorSessao = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.PageViewsPerSession));
                string jsonDataTaxaEngajamento = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.EngagementRate));

                // --- Dados para a barra de progresso de Sessões ---
                int totalSessions30Dias = dadosUsuariosAtivos.Sum(d => d.ActiveUsers);
                int metaMensalSessoes = 50000; // ajuste a meta
                double porcentagemMetaSessoes = Math.Min(100, ((double)totalSessions30Dias / metaMensalSessoes) * 100);
                string porcentagemSessoesFormatada = porcentagemMetaSessoes.ToString("F0");

                // --- Dados para a barra de progresso de Novos Usuários (NOVO) ---
                int totalNewUsers30Dias = dadosNovosUsuarios.Sum(d => d.NewUsers);
                int metaMensalNovosUsuarios = 10000; // Defina a sua nova meta aqui
                double porcentagemMetaNovosUsuarios = Math.Min(100, ((double)totalNewUsers30Dias / metaMensalNovosUsuarios) * 100);
                string porcentagemNovosUsuariosFormatada = porcentagemMetaNovosUsuarios.ToString("F0");

                // --- Dados para Rosca de dispositivos (exemplo, substituir por dados reais do GA) ---
                var dispositivos = new List<string> { "desktop", "mobile", "tablet" };
                var qtdPorDispositivo = new List<int> { 1200, 800, 200 };
                string jsonLabelsDispositivo = Newtonsoft.Json.JsonConvert.SerializeObject(dispositivos);
                string jsonDataDispositivo = Newtonsoft.Json.JsonConvert.SerializeObject(qtdPorDispositivo);

                // --- Montar o HTML do Card de Progresso ---
                string htmlCardProgress = $@"
                            <div class='PainelGoogleAnalytics-card'>
                                <h3>Meta de Sessões (30 dias)</h3>
                                <div style='background: #e0e0e0; border-radius: 10px; height: 20px; width: 100%;'>
                                    <div style='background: #48a638; height: 100%; width: {porcentagemSessoesFormatada}%; border-radius: 10px;'></div>
                                </div>
                                <p>{porcentagemSessoesFormatada}% atingido</p>
                            </div>";
                litCardProgress.Text = htmlCardProgress;

                // --- Montar o HTML do Card de Progresso de Novos Usuários (NOVO) ---
                string htmlCardProgressNewUsers = $@"
                        <div class='PainelGoogleAnalytics-card'>
                            <h3>Meta de Novos Usuários (30 dias)</h3>
                            <div style='background: #e0e0e0; border-radius: 10px; height: 20px; width: 100%;'>
                                <div style='background: #f4c20d; height: 100%; width: {porcentagemNovosUsuariosFormatada}%; border-radius: 10px;'></div>
                            </div>
                            <p>{porcentagemNovosUsuariosFormatada}% atingido</p>
                        </div>";
                litCardProgressNewUsers.Text = htmlCardProgressNewUsers; // Atribua ao novo Literal

                // Montar o script que cria os dois gráficos, carregando Chart.js apenas uma vez
                string script = $@"
                <script src='https://cdn.jsdelivr.net/npm/chart.js'></script>
                <script src='https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels'></script>
                <script>
                    
                   // --- Gráfico Usuários Ativos ---
                    const labelsUsuariosAtivos = {jsonLabelsUsuariosAtivos};
                    const dataUsuariosAtivos = {jsonDataUsuariosAtivos};
                    const ctxUsuariosAtivos = document.getElementById('graficoUsuariosAtivos').getContext('2d');
                    new Chart(ctxUsuariosAtivos, {{
                        type: 'line',
                        data: {{
                            labels: labelsUsuariosAtivos,
                            datasets: [{{        
                                label: 'Usuários ativos (30 dias)',
                                data: dataUsuariosAtivos,
                                borderColor: '#045127',
                                fill: false
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{
                                tooltip: {{
                                    displayColors: false,
                                    callbacks: {{
                                        title: function() {{
                                            return '';
                                        }},
                                        label: function(context) {{
                                            return context.label + ' - ' + context.parsed.y;
                                        }}
                                    }}
                                }}
                            }}
                        }}
                    }});

                    // --- Gráfico Novos Usuários ---
                    const labelsNovosUsuarios = {jsonLabelsNovosUsuarios};
                    const dataNovosUsuarios = {jsonDataNovosUsuarios};
                    const ctxNovosUsuarios = document.getElementById('graficoNovosUsuarios').getContext('2d');
                    new Chart(ctxNovosUsuarios, {{
                        type: 'bar',
                        data: {{
                            labels: labelsNovosUsuarios,
                            datasets: [{{
                                label: 'Novos Usuários (30 dias)',
                                data: dataNovosUsuarios,
                                backgroundColor: 'rgba(72,166,56, 0.7)',
                                borderColor: 'rgba(72,166,56,1)',
                                borderWidth: 1
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            scales: {{
                                y: {{
                                    beginAtZero: true
                                }}
                            }},
                            plugins: {{
                                tooltip: {{
                                    displayColors: false,
                                    callbacks: {{
                                        title: function() {{
                                            return '';
                                        }},
                                        label: function(context) {{
                                            return context.label + ' - ' + context.parsed.y;
                                        }}
                                    }}
                                }}
                            }}
                        }}
                    }});
                    // --- Rosca por Dispositivo ---
                    const ctxDispositivo = document.getElementById('graficoDispositivo').getContext('2d');
                    new Chart(ctxDispositivo, {{
                        type: 'doughnut',
                        data: {{
                            labels: {jsonLabelsDispositivo},
                            datasets: [{{
                                data: {jsonDataDispositivo},
                                backgroundColor: ['#2c7','#f4c20d','#db4437']
                            }}]
                        }},
                        options: {{
                            responsive: true,
                            plugins: {{
                                legend: {{
                                    position: 'bottom'
                                }}
                            }}
                        }}
                    }});
                    // --- Gráfico de Visualizações por Sessão ---
                    const labelsEngajamento = {jsonLabelsEngajamento};
                    const ctxVisualizacoesPorSessao = document.getElementById('graficoVisualizacoesPorSessao').getContext('2d');
                    new Chart(ctxVisualizacoesPorSessao, {{
                        type: 'line',
                        data: {{
                            labels: labelsEngajamento,
                            datasets: [{{
                                label: 'Visualizações por Sessão (30 dias)',
                                data: {jsonDataVisualizacoesPorSessao},
                                borderColor: '#2c7', // Verde
                                fill: false
                            }}]
                        }},
                        options: {{ responsive: true }}
                    }});

                    // --- Gráfico de Taxa de Engajamento ---
                    const ctxTaxaEngajamento = document.getElementById('graficoTaxaEngajamento').getContext('2d');
                    new Chart(ctxTaxaEngajamento, {{
                        type: 'line',
                        data: {{
                            labels: labelsEngajamento,
                            datasets: [{{
                                label: 'Taxa de Engajamento (30 dias)',
                                data: {jsonDataTaxaEngajamento},
                                borderColor: '#f4c20d', // Amarelo
                                fill: false
                            }}]
                        }},
                        options: {{ responsive: true }}
                    }});
                </script>";

                ClientScript.RegisterStartupScript(this.GetType(), "ChartScripts", script);
            }
        }
        private void CarregarDadosBD()
        {
            var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
            int totalTemas = resultado["TOTAL_TEMA"] != null ? Convert.ToInt32(resultado["TOTAL_TEMA"]) : 0;
            int totalCamadas = resultado["TOTAL_CAMADAS"] != null ? Convert.ToInt32(resultado["TOTAL_CAMADAS"]) : 0;
            int totalSetorial = resultado["TOTAL_SETORIAL"] != null ? Convert.ToInt32(resultado["TOTAL_SETORIAL"]) : 0;
            int totalPedidos = resultado["TOTAL_PEDIDOS"] != null ? Convert.ToInt32(resultado["TOTAL_PEDIDOS"]) : 0;

            litDadosBD.Text = string.Join(Environment.NewLine, new[]
            {
                MontarCard("Temas", totalTemas),
                MontarCard("Camadas", totalCamadas),
                MontarCard("Setoriais", totalSetorial),
                MontarCard("Atendimentos", totalPedidos)
            });
        }
        private void CarregarIndicadoresDiaria()
        {
            {
                try
                {
                    string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
                    string propertyId = "268260820";

                    GoogleCredential credential;
                    using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
                    {
                        // Especifique explicitamente o tipo <ServiceAccountCredential>
                        credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                                      .ToGoogleCredential()
                                                      .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
                    }

                    var service = new AnalyticsDataService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = credential,
                        ApplicationName = "IndicadoresSIGA"
                    });

                    var request = new RunReportRequest
                    {
                        DateRanges = new[] { new DateRange { StartDate = "today", EndDate = "today" } },
                        Metrics = new[]
                        {
                new Metric { Name = "sessions" },
                new Metric { Name = "activeUsers" },
                new Metric { Name = "bounceRate" },
                new Metric { Name = "averageSessionDuration" },
                new Metric { Name = "screenPageViews" },
                new Metric { Name = "newUsers" }
            },
                        Dimensions = new Dimension[] { }  // sem dimensão para trazer só resumo do dia
                    };

                    var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

                    if (response.Rows != null && response.Rows.Count > 0)
                    {
                        var row = response.Rows[0];

                        int.TryParse(row.MetricValues[0].Value, out int sessions);
                        int.TryParse(row.MetricValues[1].Value, out int users);
                        double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double bounceRate);
                        double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double avgSessionDuration);
                        int.TryParse(row.MetricValues[4].Value, out int pageViews);
                        int.TryParse(row.MetricValues[5].Value, out int newUsers);

                        var duration = TimeSpan.FromSeconds(avgSessionDuration);
                        string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
                            (int)duration.TotalHours,
                            duration.Minutes,
                            duration.Seconds);

                        var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
                        int totalConsultasCF = resultado["TOTAL_HOJE"] != null ? Convert.ToInt32(resultado["TOTAL_HOJE"]): 0;

                        litIndicadoresDiaria.Text = string.Join(Environment.NewLine, new[]
                        {
                            MontarCard("Sessões", sessions),
                            MontarCard("Usuários", users),
                            MontarCard("Novos Usuários", newUsers),
                            MontarCard("Visualizações de Página", pageViews),
                            MontarCard("Tempo Médio Sessão", tempoFormatado, false),
                            MontarCard("Consultas Class. Fiscal", totalConsultasCF)
                        });
                    }
                    else
                    {
                        litIndicadoresDiaria.Text = "Nenhum dado encontrado.";
                    }
                }
                catch (Exception ex)
                {
                    litIndicadoresDiaria.Text = "Erro: " + ex.Message;
                }
            }
        }
        private void CarregarIndicadoresUltimosSeteDias()
        {
            try
            {
                string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
                string propertyId = "268260820";

                GoogleCredential credential;
                using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
                {
                    // Especifique explicitamente o tipo <ServiceAccountCredential>
                    credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                                  .ToGoogleCredential()
                                                  .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
                }

                var service = new AnalyticsDataService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "IndicadoresSIGA"
                });

                var request = new RunReportRequest
                {
                    DateRanges = new[] { new DateRange { StartDate = "7daysAgo", EndDate = "today" } },
                    Metrics = new[]
                    {
                new Metric { Name = "sessions" },               // sessões
                new Metric { Name = "activeUsers" },            // usuários ativos
                new Metric { Name = "bounceRate" },             // taxa de rejeição (decimal)
                new Metric { Name = "averageSessionDuration" }, // tempo médio da sessão (segundos)
                new Metric { Name = "screenPageViews" },        // visualizações de página
                new Metric { Name = "newUsers" }                 // novos usuários
            },
                    Dimensions = new[] { new Dimension { Name = "date" } }
                };

                var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

                int totalSessions = 0;
                int totalUsers = 0;
                double totalBounceRate = 0;
                double totalAvgSessionDuration = 0;
                int totalPageViews = 0;
                int totalNewUsers = 0;

                if (response.Rows != null && response.Rows.Count > 0)
                {
                    // Variáveis temporárias para TryParse dentro do loop
                    double tempBounceRate;
                    double tempSessionDuration;

                    foreach (var row in response.Rows)
                    {
                        int.TryParse(row.MetricValues[0].Value, out int sessions);
                        int.TryParse(row.MetricValues[1].Value, out int users);
                        double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempBounceRate);
                        double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempSessionDuration);
                        int.TryParse(row.MetricValues[4].Value, out int pageViews);
                        int.TryParse(row.MetricValues[5].Value, out int newUsers);

                        totalSessions += sessions;
                        totalUsers += users;
                        totalBounceRate += tempBounceRate;
                        totalAvgSessionDuration += tempSessionDuration;
                        totalPageViews += pageViews;
                        totalNewUsers += newUsers;
                    }

                    int rowCount = response.Rows.Count;
                    double avgBounceRate = totalBounceRate / rowCount;
                    double avgSessionDuration = totalAvgSessionDuration / rowCount;

                    var duration = TimeSpan.FromSeconds(avgSessionDuration);
                    string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
                        (int)duration.TotalHours,
                        duration.Minutes,
                        duration.Seconds);

                    var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
                    int totalConsultasCF = resultado["TOTAL_7DIAS"] != null ? Convert.ToInt32(resultado["TOTAL_7DIAS"]) : 0;

                    litIndicadores7Dias.Text = string.Join(Environment.NewLine, new[]
                        {
                            MontarCard("Sessões", totalSessions),
                            MontarCard("Usuários", totalUsers),
                            MontarCard("Novos Usuários", totalNewUsers),
                            MontarCard("Visualizações de Página", totalPageViews),
                            MontarCard("Tempo Médio Sessão", tempoFormatado, false),
                            MontarCard("Consultas Class. Fiscal", totalConsultasCF)
                        });
                }
                else
                {
                    litIndicadores7Dias.Text = "Nenhum dado encontrado.";
                }
            }
            catch (Exception ex)
            {
                litIndicadores7Dias.Text = "Erro: " + ex.Message;
            }
        }
        private void CarregarIndicadoresUltimosTrintaDias()
        {
            try
            {
                string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
                string propertyId = "268260820";

                GoogleCredential credential;
                using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
                {
                    // Especifique explicitamente o tipo <ServiceAccountCredential>
                    credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                                  .ToGoogleCredential()
                                                  .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
                }

                var service = new AnalyticsDataService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "IndicadoresSIGA"
                });

                var request = new RunReportRequest
                {
                    DateRanges = new[] { new DateRange { StartDate = "30daysAgo", EndDate = "today" } }, // Alterado para 30 dias
                    Metrics = new[]
                    {
                new Metric { Name = "sessions" },               // sessões
                new Metric { Name = "activeUsers" },            // usuários ativos
                new Metric { Name = "bounceRate" },             // taxa de rejeição (decimal)
                new Metric { Name = "averageSessionDuration" }, // tempo médio da sessão (segundos)
                new Metric { Name = "screenPageViews" },        // visualizações de página
                new Metric { Name = "newUsers" }                 // novos usuários
            },
                    Dimensions = new[] { new Dimension { Name = "date" } }
                };

                var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

                int totalSessions = 0;
                int totalUsers = 0;
                double totalBounceRate = 0;
                double totalAvgSessionDuration = 0;
                int totalPageViews = 0;
                int totalNewUsers = 0;

                if (response.Rows != null && response.Rows.Count > 0)
                {
                    // Variáveis temporárias para TryParse dentro do loop
                    double tempBounceRate;
                    double tempSessionDuration;

                    foreach (var row in response.Rows)
                    {
                        int.TryParse(row.MetricValues[0].Value, out int sessions);
                        int.TryParse(row.MetricValues[1].Value, out int users);
                        double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempBounceRate);
                        double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempSessionDuration);
                        int.TryParse(row.MetricValues[4].Value, out int pageViews);
                        int.TryParse(row.MetricValues[5].Value, out int newUsers);

                        totalSessions += sessions;
                        totalUsers += users;
                        totalBounceRate += tempBounceRate;
                        totalAvgSessionDuration += tempSessionDuration;
                        totalPageViews += pageViews;
                        totalNewUsers += newUsers;
                    }

                    int rowCount = response.Rows.Count;
                    double avgBounceRate = totalBounceRate / rowCount;
                    double avgSessionDuration = totalAvgSessionDuration / rowCount;

                    var duration = TimeSpan.FromSeconds(avgSessionDuration);
                    string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
                        (int)duration.TotalHours,
                        duration.Minutes,
                        duration.Seconds);

                    var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
                    int totalConsultasCF = resultado["TOTAL_30DIAS"] != null ? Convert.ToInt32(resultado["TOTAL_30DIAS"]) : 0;

                    litIndicadores30Dias.Text = string.Join(Environment.NewLine, new[]
                        {
                            MontarCard("Sessões", totalSessions),
                            MontarCard("Usuários", totalUsers),
                            MontarCard("Novos Usuários", totalNewUsers),
                            MontarCard("Visualizações de Página", totalPageViews),
                            MontarCard("Tempo Médio Sessão", tempoFormatado, false),
                            MontarCard("Consultas Class. Fiscal", totalConsultasCF)
                        });
                }
                else
                {
                    litIndicadores30Dias.Text = "Nenhum dado encontrado.";
                }
            }
            catch (Exception ex)
            {
                litIndicadores30Dias.Text = "Erro: " + ex.Message;
            }
        }
        public class DailyActiveUsers
        {
            public string Date { get; set; }
            public DateTime DateValue { get; set; } // para ordenar
            public int ActiveUsers { get; set; }
        }
        private List<DailyActiveUsers> BuscarUsuariosAtivosUltimos30Dias()
        {
            string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
            string propertyId = "268260820";

            GoogleCredential credential;
            using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
            {
                // Especifique explicitamente o tipo <ServiceAccountCredential>
                credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                              .ToGoogleCredential()
                                              .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
            }

            var service = new AnalyticsDataService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "IndicadoresSIGA"
            });

            var request = new RunReportRequest
            {
                DateRanges = new[] { new DateRange { StartDate = "30daysAgo", EndDate = "today" } },
                Metrics = new[] { new Metric { Name = "activeUsers" } },
                Dimensions = new[] { new Dimension { Name = "date" } }
            };

            var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();
            var lista = new List<DailyActiveUsers>();

            if (response.Rows != null)
            {
                foreach (var row in response.Rows)
                {
                    string dateRaw = row.DimensionValues[0].Value; // formato: "20250811"
                    DateTime date = DateTime.ParseExact(dateRaw, "yyyyMMdd", CultureInfo.InvariantCulture);
                    int.TryParse(row.MetricValues[0].Value, out int activeUsers);

                    lista.Add(new DailyActiveUsers
                    {
                        Date = date.ToString("dd MMM (ddd)", new CultureInfo("pt-BR")), // ex: 14 ago (qui)
                        DateValue = date, // guarde o DateTime para ordenar
                        ActiveUsers = activeUsers
                    });
                }
            }
            lista = lista.OrderBy(d => d.DateValue).ToList();
            return lista;
        }
        public class DailyNewUsers
        {
            public string Date { get; set; }
            public DateTime DateValue { get; set; }
            public int NewUsers { get; set; }
        }
        private List<DailyNewUsers> BuscarNovosUsuariosUltimos30Dias()
        {
            string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
            string propertyId = "268260820";

            GoogleCredential credential;
            using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
            {
                // Especifique explicitamente o tipo <ServiceAccountCredential>
                credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                              .ToGoogleCredential()
                                              .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
            }

            var service = new AnalyticsDataService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "IndicadoresSIGA"
            });

            var request = new RunReportRequest
            {
                DateRanges = new[] { new DateRange { StartDate = "30daysAgo", EndDate = "today" } },
                Metrics = new[] { new Metric { Name = "newUsers" } },
                Dimensions = new[] { new Dimension { Name = "date" } }
            };

            var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

            var lista = new List<DailyNewUsers>();

            if (response.Rows != null)
            {
                foreach (var row in response.Rows)
                {
                    string dateRaw = row.DimensionValues[0].Value;
                    DateTime dateValue = DateTime.ParseExact(dateRaw, "yyyyMMdd", CultureInfo.InvariantCulture);
                    string formattedDate = dateValue.ToString("dd MMM (ddd)", new CultureInfo("pt-BR")).ToLower();

                    int.TryParse(row.MetricValues[0].Value, out int newUsers);

                    lista.Add(new DailyNewUsers
                    {
                        Date = formattedDate,  // string formatada para exibição
                        DateValue = dateValue, // DateTime real para ordenação
                        NewUsers = newUsers
                    });
                }
            }

            return lista.OrderBy(d => d.DateValue).ToList();
        }
        private string MontarCard(string titulo, object valor, bool formatarNumero = true)
        {
            bool ehTempo = valor is string && valor.ToString().Contains(":"); // Detecta HH:mm:ss
            string valorInicial = ehTempo ? "00:00:00" : "0";
            string dataValor = ehTempo ? valor.ToString() : (valor is IFormattable && formatarNumero ? Convert.ToInt32(valor).ToString() : valor.ToString());

            return $@"
                <div class='PainelGoogleAnalytics-card'>
                    <h3>{titulo}</h3>
                    <p class='contador' data-valor='{dataValor}' data-tempo='{ehTempo.ToString().ToLower()}'>{valorInicial}</p>
                </div>";
        }
        private List<DailyEngagementData> BuscarDadosDeEngajamentoUltimos30Dias()
        {
            string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
            string propertyId = "268260820";

            GoogleCredential credential;
            using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
            {
                // Especifique explicitamente o tipo <ServiceAccountCredential>
                credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                                              .ToGoogleCredential()
                                              .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
            }

            var service = new AnalyticsDataService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "IndicadoresSIGA"
            });

            var request = new RunReportRequest
            {
                DateRanges = new[] { new DateRange { StartDate = "30daysAgo", EndDate = "today" } },
                Metrics = new[] {
            new Metric { Name = "screenPageViews" },
            new Metric { Name = "sessions" },
            new Metric { Name = "engagementRate" }
        },
                Dimensions = new[] { new Dimension { Name = "date" } }
            };

            var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();
            var lista = new List<DailyEngagementData>();

            if (response.Rows != null)
            {
                foreach (var row in response.Rows)
                {
                    string dateRaw = row.DimensionValues[0].Value;
                    DateTime dateValue = DateTime.ParseExact(dateRaw, "yyyyMMdd", CultureInfo.InvariantCulture);
                    string formattedDate = dateValue.ToString("dd MMM", new CultureInfo("pt-BR")).ToLower();

                    int.TryParse(row.MetricValues[0].Value, out int pageViews);
                    int.TryParse(row.MetricValues[1].Value, out int sessions);
                    double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double engagementRate);

                    // Calcula Visualizações por Sessão
                    double pageViewsPerSession = sessions > 0 ? (double)pageViews / sessions : 0;

                    lista.Add(new DailyEngagementData
                    {
                        Date = formattedDate,
                        DateValue = dateValue,
                        PageViewsPerSession = pageViewsPerSession,
                        EngagementRate = engagementRate * 100 // Multiplica por 100 para ter a porcentagem
                    });
                }
            }
            return lista.OrderBy(d => d.DateValue).ToList();
        }
    }
}