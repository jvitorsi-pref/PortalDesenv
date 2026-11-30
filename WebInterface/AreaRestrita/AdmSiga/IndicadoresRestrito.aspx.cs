using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.AnalyticsData.v1beta;
using Google.Apis.AnalyticsData.v1beta.Data;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using static WebInterface.Indicadores;
using System.Text;
using Newtonsoft.Json;
using System.Data;

namespace WebInterface.AreaRestrita.AdmSiga
{
    public partial class IndicadoresRestrito : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarIndicadores();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/AdmSiga/MenuAreaAdministrativa.aspx");
        }
        private void CarregarIndicadores()
        {
            // 1. Carrega dados do Banco (Cards do topo)
            CarregarDadosBD();

            // 2. Carrega a Matriz (Tabela nova)
            // Nota: Se você já está usando a tabela nova, pode comentar as chamadas antigas 
            // (CarregarIndicadoresDiaria, CarregarIndicadoresUltimosSeteDias, etc) para o site ficar mais rápido.
            var dadosHoje = BuscarAnalyticsGenerico("today", "today", "TOTAL_HOJE");
            var dados7 = BuscarAnalyticsGenerico("7daysAgo", "today", "TOTAL_7DIAS");
            var dados30 = BuscarAnalyticsGenerico("30daysAgo", "today", "TOTAL_30DIAS");

            PreencherTabela(dadosHoje, dados7, dados30);

            // 3. Prepara os dados para os GRÁFICOS (Analytics)
            var dadosUsuariosAtivos = BuscarUsuariosAtivosUltimos30Dias();
            string jsonLabelsUsuariosAtivos = Newtonsoft.Json.JsonConvert.SerializeObject(dadosUsuariosAtivos.Select(d => d.Date));
            string jsonDataUsuariosAtivos = Newtonsoft.Json.JsonConvert.SerializeObject(dadosUsuariosAtivos.Select(d => d.ActiveUsers));

            var dadosNovosUsuarios = BuscarNovosUsuariosUltimos30Dias();
            string jsonLabelsNovosUsuarios = Newtonsoft.Json.JsonConvert.SerializeObject(dadosNovosUsuarios.Select(d => d.Date));
            string jsonDataNovosUsuarios = Newtonsoft.Json.JsonConvert.SerializeObject(dadosNovosUsuarios.Select(d => d.NewUsers));

            var dadosEngajamento = BuscarDadosDeEngajamentoUltimos30Dias();
            string jsonLabelsEngajamento = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.Date));
            string jsonDataVisualizacoesPorSessao = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.PageViewsPerSession));
            string jsonDataTaxaEngajamento = Newtonsoft.Json.JsonConvert.SerializeObject(dadosEngajamento.Select(d => d.EngagementRate));

            // Dados estáticos (Rosca e Metas)
            var dispositivos = new List<string> { "desktop", "mobile", "tablet" };
            var qtdPorDispositivo = new List<int> { 1200, 800, 200 }; // Exemplo
            string jsonLabelsDispositivo = Newtonsoft.Json.JsonConvert.SerializeObject(dispositivos);
            string jsonDataDispositivo = Newtonsoft.Json.JsonConvert.SerializeObject(qtdPorDispositivo);

            // Atualiza Cards de Progresso
            AtualizarCardsDeProgresso(dadosUsuariosAtivos.Sum(d => d.ActiveUsers), dadosNovosUsuarios.Sum(d => d.NewUsers));

            // ---------------------------------------------------------
            // 4. CONSTRUÇÃO UNIFICADA DOS SCRIPTS (A CORREÇÃO ESTÁ AQUI)
            // ---------------------------------------------------------
            StringBuilder sbScript = new StringBuilder();

            // A) Carrega bibliotecas
            sbScript.AppendLine("<script src='https://cdn.jsdelivr.net/npm/chart.js'></script>");
            sbScript.AppendLine("<script src='https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels'></script>");

            // B) Abre a tag script
            sbScript.AppendLine("<script>");

            // C) Gráficos Padrão (Analytics)
            sbScript.AppendLine($@"
                    // --- Gráfico Usuários Ativos ---
                    const labelsUsuariosAtivos = {jsonLabelsUsuariosAtivos};
                    const dataUsuariosAtivos = {jsonDataUsuariosAtivos};
                    const ctxUsuariosAtivos = document.getElementById('graficoUsuariosAtivos').getContext('2d');
                    new Chart(ctxUsuariosAtivos, {{
                        type: 'line',
                        data: {{ labels: labelsUsuariosAtivos, datasets: [{{ label: 'Usuários ativos', data: dataUsuariosAtivos, borderColor: '#045127', fill: false }}] }},
                        options: {{ responsive: true, plugins: {{ tooltip: {{ displayColors: false }} }} }}
                    }});

                    // --- Gráfico Novos Usuários ---
                    const labelsNovosUsuarios = {jsonLabelsNovosUsuarios};
                    const dataNovosUsuarios = {jsonDataNovosUsuarios};
                    const ctxNovosUsuarios = document.getElementById('graficoNovosUsuarios').getContext('2d');
                    new Chart(ctxNovosUsuarios, {{
                        type: 'bar',
                        data: {{ labels: labelsNovosUsuarios, datasets: [{{ label: 'Novos Usuários', data: dataNovosUsuarios, backgroundColor: 'rgba(72,166,56, 0.7)', borderColor: 'rgba(72,166,56,1)', borderWidth: 1 }}] }},
                        options: {{ responsive: true, scales: {{ y: {{ beginAtZero: true }} }} }}
                    }});

                    // --- Rosca Dispositivos ---
                    const ctxDispositivo = document.getElementById('graficoDispositivo').getContext('2d');
                    new Chart(ctxDispositivo, {{
                        type: 'doughnut',
                        data: {{ labels: {jsonLabelsDispositivo}, datasets: [{{ data: {jsonDataDispositivo}, backgroundColor: ['#2c7','#f4c20d','#db4437'] }}] }},
                        options: {{ responsive: true, plugins: {{ legend: {{ position: 'bottom' }} }} }}
                    }});

                    // --- Visualizações por Sessão ---
                    const labelsEngajamento = {jsonLabelsEngajamento};
                    const ctxVisualizacoesPorSessao = document.getElementById('graficoVisualizacoesPorSessao').getContext('2d');
                    new Chart(ctxVisualizacoesPorSessao, {{
                        type: 'line',
                        data: {{ labels: labelsEngajamento, datasets: [{{ label: 'Visualizações/Sessão', data: {jsonDataVisualizacoesPorSessao}, borderColor: '#2c7', fill: false }}] }},
                        options: {{ responsive: true }}
                    }});

                    // --- Taxa de Engajamento ---
                    const ctxTaxaEngajamento = document.getElementById('graficoTaxaEngajamento').getContext('2d');
                    new Chart(ctxTaxaEngajamento, {{
                        type: 'line',
                        data: {{ labels: labelsEngajamento, datasets: [{{ label: 'Taxa de Engajamento', data: {jsonDataTaxaEngajamento}, borderColor: '#f4c20d', fill: false }}] }},
                        options: {{ responsive: true }}
                    }});
                ");

            //Contador de camadas
            DataTable dtRanking = new WebServiceDAL().RetornaRankingCamadas();

            string scriptCamadas = GerarScriptGraficoCamadas(dtRanking, "graficoCamadasMaisAcessadas");

            sbScript.AppendLine(scriptCamadas);

            sbScript.AppendLine("</script>");

            ClientScript.RegisterStartupScript(this.GetType(), "TodosGraficosUnificados", sbScript.ToString());
        }
        public class AnalyticsDTO
        {
            public string Sessions { get; set; } = "-";
            public string Users { get; set; } = "-";
            public string NewUsers { get; set; } = "-";
            public string PageViews { get; set; } = "-";
            public string AvgDuration { get; set; } = "-";
            public string ConsultasCF { get; set; } = "-";
        }
        private void AtualizarCardsDeProgresso(int totalSessions, int totalNewUsers)
        {
            // Meta Sessões
            int metaSessoes = 50000;
            double percSessoes = Math.Min(100, ((double)totalSessions / metaSessoes) * 100);
            string strPercSessoes = percSessoes.ToString("F0");

            litCardProgress.Text = $@"
                <div class='PainelGoogleAnalytics-card'>
                    <h3>Meta de Sessões</h3>
                    <div style='background: #e0e0e0; border-radius: 10px; height: 20px; width: 100%;'>
                        <div style='background: #48a638; height: 100%; width: {strPercSessoes}%; border-radius: 10px;'></div>
                    </div>
                    <p>{strPercSessoes}% atingido</p>
                </div>";

                    // Meta Novos Usuários
                    int metaUsers = 10000;
                    double percUsers = Math.Min(100, ((double)totalNewUsers / metaUsers) * 100);
                    string strPercUsers = percUsers.ToString("F0");

                    litCardProgressNewUsers.Text = $@"
                <div class='PainelGoogleAnalytics-card'>
                    <h3>Meta de Novos Usuários</h3>
                    <div style='background: #e0e0e0; border-radius: 10px; height: 20px; width: 100%;'>
                        <div style='background: #f4c20d; height: 100%; width: {strPercUsers}%; border-radius: 10px;'></div>
                    </div>
                    <p>{strPercUsers}% atingido</p>
                </div>";
        }
        private AnalyticsDTO BuscarAnalyticsGenerico(string start, string end, string oracleKey)
        {
            var dto = new AnalyticsDTO();
            try
            {
                // --- 1. Google Analytics ---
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
                    DateRanges = new[] { new DateRange { StartDate = start, EndDate = end } },
                    Metrics = new[]
                    {
                new Metric { Name = "sessions" },               // Indice 0
                new Metric { Name = "activeUsers" },            // Indice 1
                new Metric { Name = "bounceRate" },             // Indice 2 (Não usado na tabela, mas mantido p/ indice)
                new Metric { Name = "averageSessionDuration" }, // Indice 3
                new Metric { Name = "screenPageViews" },        // Indice 4
                new Metric { Name = "newUsers" }                // Indice 5
            }
                };

                var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

                // Acumuladores
                int totSessions = 0, totUsers = 0, totViews = 0, totNewUsers = 0;
                double totDuration = 0;
                int rowCount = 0;

                if (response.Rows != null)
                {
                    foreach (var row in response.Rows)
                    {
                        int.TryParse(row.MetricValues[0].Value, out int s);
                        int.TryParse(row.MetricValues[1].Value, out int u);
                        double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double d);
                        int.TryParse(row.MetricValues[4].Value, out int pv);
                        int.TryParse(row.MetricValues[5].Value, out int nu);

                        totSessions += s;
                        totUsers += u;
                        totDuration += d;
                        totViews += pv;
                        totNewUsers += nu;
                    }
                    rowCount = response.Rows.Count;
                }

                // Formatação
                double avgDur = rowCount > 0 ? totDuration / rowCount : 0;
                TimeSpan t = TimeSpan.FromSeconds(avgDur);

                dto.Sessions = totSessions.ToString("N0");
                dto.Users = totUsers.ToString("N0");
                dto.NewUsers = totNewUsers.ToString("N0");
                dto.PageViews = totViews.ToString("N0");
                dto.AvgDuration = string.Format("{0:D2}:{1:D2}:{2:D2}", (int)t.TotalHours, t.Minutes, t.Seconds);

                // --- 2. Oracle Database ---
                var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
                if (resultado[oracleKey] != null)
                {
                    dto.ConsultasCF = Convert.ToInt32(resultado[oracleKey]).ToString("N0");
                }
            }
            catch (Exception)
            {
                // Log de erro opcional
                dto.Sessions = "Erro";
            }

            return dto;
        }
        private void PreencherTabela(AnalyticsDTO hoje, AnalyticsDTO sem, AnalyticsDTO mes)
        {
            // Hoje
            lblSessoesHoje.Text = hoje.Sessions;
            lblUsersHoje.Text = hoje.Users;
            lblNewUsersHoje.Text = hoje.NewUsers;
            lblViewsHoje.Text = hoje.PageViews;
            lblTempoHoje.Text = hoje.AvgDuration;
            lblCFHoje.Text = hoje.ConsultasCF;

            // 7 Dias
            lblSessoes7.Text = sem.Sessions;
            lblUsers7.Text = sem.Users;
            lblNewUsers7.Text = sem.NewUsers;
            lblViews7.Text = sem.PageViews;
            lblTempo7.Text = sem.AvgDuration;
            lblCF7.Text = sem.ConsultasCF;

            // 30 Dias
            lblSessoes30.Text = mes.Sessions;
            lblUsers30.Text = mes.Users;
            lblNewUsers30.Text = mes.NewUsers;
            lblViews30.Text = mes.PageViews;
            lblTempo30.Text = mes.AvgDuration;
            lblCF30.Text = mes.ConsultasCF;
        }
        private void CarregarDadosBD()
        {
            var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
            string teste = resultado["MAIS_ACESSADOS"].ToString();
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
            var lista = new List<DailyEngagementData>();

            try
            {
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

                if (response.Rows != null)
                {
                    foreach (var row in response.Rows)
                    {
                        string dateRaw = row.DimensionValues[0].Value;
                        DateTime dateValue = DateTime.ParseExact(dateRaw, "yyyyMMdd", CultureInfo.InvariantCulture);

                        // Formatação pt-BR para exibição
                        string formattedDate = dateValue.ToString("dd MMM", new CultureInfo("pt-BR")).ToLower();

                        int.TryParse(row.MetricValues[0].Value, out int pageViews);
                        int.TryParse(row.MetricValues[1].Value, out int sessions);

                        // O Analytics retorna taxas como decimais (ex: 0.75 para 75%)
                        double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double engagementRate);

                        double pageViewsPerSession = sessions > 0 ? (double)pageViews / sessions : 0;

                        lista.Add(new DailyEngagementData
                        {
                            Date = formattedDate,
                            DateValue = dateValue,
                            PageViewsPerSession = pageViewsPerSession,
                            EngagementRate = engagementRate * 100
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Uso do 'ex' para evitar o warning CS0168 e facilitar o debug na sua infraestrutura de TI
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar dados do Analytics: {ex.Message}");
                // Aqui você pode logar em arquivo ou banco de dados conforme sua regra de governança
            }

            return lista.OrderBy(d => d.DateValue).ToList();
        }
        private string GerarScriptGraficoCamadas(DataTable dt, string canvasId)
        {
            // ... (Parte de tratamento de dados e Listas Labels/Data igual ao anterior) ...
            var labels = new List<string>();
            var data = new List<int>();

            if (dt != null && dt.Rows.Count > 0)
            {
                DataView dv = dt.DefaultView;
                dv.Sort = "TOTAL_ACESSOS DESC"; // Ordena do maior para o menor
                foreach (DataRow row in dv.ToTable().Rows)
                {
                    string nome = row["NOME_CAMADA"] != DBNull.Value ? row["NOME_CAMADA"].ToString() : "N/D";
                    if (nome.Length > 40) nome = nome.Substring(0, 37) + "...";
                    int acessos = row["TOTAL_ACESSOS"] != DBNull.Value ? Convert.ToInt32(row["TOTAL_ACESSOS"]) : 0;
                    labels.Add(nome);
                    data.Add(acessos);
                }
            }

            string jsonLabels = JsonConvert.SerializeObject(labels);
            string jsonData = JsonConvert.SerializeObject(data);
            string safeId = canvasId.Replace("-", "_");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"const ctx_{safeId} = document.getElementById('{canvasId}').getContext('2d');");
            
            sb.AppendLine("if (window.chartCamadas) { window.chartCamadas.destroy(); }");

            sb.AppendLine($"window.chartCamadas = new Chart(ctx_{safeId}, {{");
            sb.AppendLine("    type: 'bar',");
            sb.AppendLine("    data: {");
            sb.AppendLine($"        labels: {jsonLabels},");
            sb.AppendLine("        datasets: [{");
            sb.AppendLine($"            data: {jsonData},");
            sb.AppendLine("            backgroundColor: '#48a638',");
            sb.AppendLine("            borderColor: '#48a638',");
            sb.AppendLine("            borderWidth: 1");
            sb.AppendLine("        }]");
            sb.AppendLine("    },");
            sb.AppendLine("    options: {");
            sb.AppendLine("        indexAxis: 'y',");
            sb.AppendLine("        responsive: true,");
            sb.AppendLine("        maintainAspectRatio: false,");
            sb.AppendLine("        plugins: {");
            sb.AppendLine("            legend: { display: false },");
            sb.AppendLine("        },");
            sb.AppendLine("        scales: {");
            sb.AppendLine("            x: {");
            sb.AppendLine("                beginAtZero: true,");
            sb.AppendLine("                title: { display: true, text: 'Total de Acessos', font: { weight: 'bold' } }"); // Legenda do X (Horizontal)
            sb.AppendLine("            },");
            sb.AppendLine("            y: {");
            sb.AppendLine("                beginAtZero: true,");
            sb.AppendLine("            }");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("});");

            return sb.ToString();
        }

        //private void CarregarIndicadoresDiaria()
        //{
        //    {
        //        try
        //        {
        //            string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
        //            string propertyId = "268260820";

        //            GoogleCredential credential;
        //            using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
        //            {
        //                credential = GoogleCredential.FromStream(stream)
        //                    .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
        //            }

        //            var service = new AnalyticsDataService(new BaseClientService.Initializer()
        //            {
        //                HttpClientInitializer = credential,
        //                ApplicationName = "IndicadoresSIGA"
        //            });

        //            var request = new RunReportRequest
        //            {
        //                DateRanges = new[] { new DateRange { StartDate = "today", EndDate = "today" } },
        //                Metrics = new[]
        //                {
        //        new Metric { Name = "sessions" },
        //        new Metric { Name = "activeUsers" },
        //        new Metric { Name = "bounceRate" },
        //        new Metric { Name = "averageSessionDuration" },
        //        new Metric { Name = "screenPageViews" },
        //        new Metric { Name = "newUsers" }
        //    },
        //                Dimensions = new Dimension[] { }  // sem dimensão para trazer só resumo do dia
        //            };

        //            var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

        //            if (response.Rows != null && response.Rows.Count > 0)
        //            {
        //                var row = response.Rows[0];

        //                int.TryParse(row.MetricValues[0].Value, out int sessions);
        //                int.TryParse(row.MetricValues[1].Value, out int users);
        //                double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double bounceRate);
        //                double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double avgSessionDuration);
        //                int.TryParse(row.MetricValues[4].Value, out int pageViews);
        //                int.TryParse(row.MetricValues[5].Value, out int newUsers);

        //                var duration = TimeSpan.FromSeconds(avgSessionDuration);
        //                string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
        //                    (int)duration.TotalHours,
        //                    duration.Minutes,
        //                    duration.Seconds);

        //                var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
        //                int totalConsultasCF = resultado["TOTAL_HOJE"] != null ? Convert.ToInt32(resultado["TOTAL_HOJE"]) : 0;

        //                litIndicadoresDiaria.Text = string.Join(Environment.NewLine, new[]
        //                {
        //                    MontarCard("Sessões", sessions),
        //                    MontarCard("Usuários", users),
        //                    MontarCard("Novos Usuários", newUsers),
        //                    MontarCard("Visualizações de Página", pageViews),
        //                    MontarCard("Tempo Médio Sessão", tempoFormatado, false),
        //                    MontarCard("Consultas Class. Fiscal", totalConsultasCF)
        //                });
        //            }
        //            else
        //            {
        //                litIndicadoresDiaria.Text = "Nenhum dado encontrado.";
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            litIndicadoresDiaria.Text = "Erro: " + ex.Message;
        //        }
        //    }
        //}
        //private void CarregarIndicadoresUltimosSeteDias()
        //{
        //    try
        //    {
        //        string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
        //        string propertyId = "268260820";

        //        GoogleCredential credential;
        //        using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
        //        {
        //            credential = GoogleCredential.FromStream(stream)
        //                .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
        //        }

        //        var service = new AnalyticsDataService(new BaseClientService.Initializer()
        //        {
        //            HttpClientInitializer = credential,
        //            ApplicationName = "IndicadoresSIGA"
        //        });

        //        var request = new RunReportRequest
        //        {
        //            DateRanges = new[] { new DateRange { StartDate = "7daysAgo", EndDate = "today" } },
        //            Metrics = new[]
        //            {
        //        new Metric { Name = "sessions" },               // sessões
        //        new Metric { Name = "activeUsers" },            // usuários ativos
        //        new Metric { Name = "bounceRate" },             // taxa de rejeição (decimal)
        //        new Metric { Name = "averageSessionDuration" }, // tempo médio da sessão (segundos)
        //        new Metric { Name = "screenPageViews" },        // visualizações de página
        //        new Metric { Name = "newUsers" }                 // novos usuários
        //    },
        //            Dimensions = new[] { new Dimension { Name = "date" } }
        //        };

        //        var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

        //        int totalSessions = 0;
        //        int totalUsers = 0;
        //        double totalBounceRate = 0;
        //        double totalAvgSessionDuration = 0;
        //        int totalPageViews = 0;
        //        int totalNewUsers = 0;

        //        if (response.Rows != null && response.Rows.Count > 0)
        //        {
        //            // Variáveis temporárias para TryParse dentro do loop
        //            double tempBounceRate;
        //            double tempSessionDuration;

        //            foreach (var row in response.Rows)
        //            {
        //                int.TryParse(row.MetricValues[0].Value, out int sessions);
        //                int.TryParse(row.MetricValues[1].Value, out int users);
        //                double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempBounceRate);
        //                double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempSessionDuration);
        //                int.TryParse(row.MetricValues[4].Value, out int pageViews);
        //                int.TryParse(row.MetricValues[5].Value, out int newUsers);

        //                totalSessions += sessions;
        //                totalUsers += users;
        //                totalBounceRate += tempBounceRate;
        //                totalAvgSessionDuration += tempSessionDuration;
        //                totalPageViews += pageViews;
        //                totalNewUsers += newUsers;
        //            }

        //            int rowCount = response.Rows.Count;
        //            double avgBounceRate = totalBounceRate / rowCount;
        //            double avgSessionDuration = totalAvgSessionDuration / rowCount;

        //            var duration = TimeSpan.FromSeconds(avgSessionDuration);
        //            string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
        //                (int)duration.TotalHours,
        //                duration.Minutes,
        //                duration.Seconds);

        //            var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
        //            int totalConsultasCF = resultado["TOTAL_7DIAS"] != null ? Convert.ToInt32(resultado["TOTAL_7DIAS"]) : 0;

        //            litIndicadores7Dias.Text = string.Join(Environment.NewLine, new[]
        //                {
        //                    MontarCard("Sessões", totalSessions),
        //                    MontarCard("Usuários", totalUsers),
        //                    MontarCard("Novos Usuários", totalNewUsers),
        //                    MontarCard("Visualizações de Página", totalPageViews),
        //                    MontarCard("Tempo Médio Sessão", tempoFormatado, false),
        //                    MontarCard("Consultas Class. Fiscal", totalConsultasCF)
        //                });
        //        }
        //        else
        //        {
        //            litIndicadores7Dias.Text = "Nenhum dado encontrado.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litIndicadores7Dias.Text = "Erro: " + ex.Message;
        //    }
        //}
        //private void CarregarIndicadoresUltimosTrintaDias()
        //{
        //    try
        //    {
        //        string jsonPath = Server.MapPath("~/App_Data/chave-analytics.json");
        //        string propertyId = "268260820";

        //        GoogleCredential credential;
        //        using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
        //        {
        //            credential = GoogleCredential.FromStream(stream)
        //                .CreateScoped("https://www.googleapis.com/auth/analytics.readonly");
        //        }

        //        var service = new AnalyticsDataService(new BaseClientService.Initializer()
        //        {
        //            HttpClientInitializer = credential,
        //            ApplicationName = "IndicadoresSIGA"
        //        });

        //        var request = new RunReportRequest
        //        {
        //            DateRanges = new[] { new DateRange { StartDate = "30daysAgo", EndDate = "today" } }, // Alterado para 30 dias
        //            Metrics = new[]
        //            {
        //        new Metric { Name = "sessions" },               // sessões
        //        new Metric { Name = "activeUsers" },            // usuários ativos
        //        new Metric { Name = "bounceRate" },             // taxa de rejeição (decimal)
        //        new Metric { Name = "averageSessionDuration" }, // tempo médio da sessão (segundos)
        //        new Metric { Name = "screenPageViews" },        // visualizações de página
        //        new Metric { Name = "newUsers" }                 // novos usuários
        //    },
        //            Dimensions = new[] { new Dimension { Name = "date" } }
        //        };

        //        var response = service.Properties.RunReport(request, $"properties/{propertyId}").Execute();

        //        int totalSessions = 0;
        //        int totalUsers = 0;
        //        double totalBounceRate = 0;
        //        double totalAvgSessionDuration = 0;
        //        int totalPageViews = 0;
        //        int totalNewUsers = 0;

        //        if (response.Rows != null && response.Rows.Count > 0)
        //        {
        //            // Variáveis temporárias para TryParse dentro do loop
        //            double tempBounceRate;
        //            double tempSessionDuration;

        //            foreach (var row in response.Rows)
        //            {
        //                int.TryParse(row.MetricValues[0].Value, out int sessions);
        //                int.TryParse(row.MetricValues[1].Value, out int users);
        //                double.TryParse(row.MetricValues[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempBounceRate);
        //                double.TryParse(row.MetricValues[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out tempSessionDuration);
        //                int.TryParse(row.MetricValues[4].Value, out int pageViews);
        //                int.TryParse(row.MetricValues[5].Value, out int newUsers);

        //                totalSessions += sessions;
        //                totalUsers += users;
        //                totalBounceRate += tempBounceRate;
        //                totalAvgSessionDuration += tempSessionDuration;
        //                totalPageViews += pageViews;
        //                totalNewUsers += newUsers;
        //            }

        //            int rowCount = response.Rows.Count;
        //            double avgBounceRate = totalBounceRate / rowCount;
        //            double avgSessionDuration = totalAvgSessionDuration / rowCount;

        //            var duration = TimeSpan.FromSeconds(avgSessionDuration);
        //            string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}",
        //                (int)duration.TotalHours,
        //                duration.Minutes,
        //                duration.Seconds);

        //            var resultado = new WebServiceDAL().RetornaIndicadoresSiga();
        //            int totalConsultasCF = resultado["TOTAL_30DIAS"] != null ? Convert.ToInt32(resultado["TOTAL_30DIAS"]) : 0;

        //            litIndicadores30Dias.Text = string.Join(Environment.NewLine, new[]
        //                {
        //                    MontarCard("Sessões", totalSessions),
        //                    MontarCard("Usuários", totalUsers),
        //                    MontarCard("Novos Usuários", totalNewUsers),
        //                    MontarCard("Visualizações de Página", totalPageViews),
        //                    MontarCard("Tempo Médio Sessão", tempoFormatado, false),
        //                    MontarCard("Consultas Class. Fiscal", totalConsultasCF)
        //                });
        //        }
        //        else
        //        {
        //            litIndicadores30Dias.Text = "Nenhum dado encontrado.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litIndicadores30Dias.Text = "Erro: " + ex.Message;
        //    }
        //}
    }
}