using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Semaforos.Relatorios
{
    public partial class RelServicos : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divPesquisar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
                btnPesquisar.Visible = true;
                LimparCampos();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divVisualizar.Visible)
            {
                LimparCampos();
            }
            else
            {
                Response.Redirect("~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx");
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (Validar())
            {
                DataTable dtTabela = new RelatorioDAL().CruzamServicos(txtDataInicial.Text, txtDataFinal.Text);
                if (dtTabela.Rows.Count > 0)
                {
                    GerenciarGrid();
                    Cruzamentos();
                    divPesquisar.Disabled = true;
                    txtDataInicial.Enabled = false;
                    txtDataFinal.Enabled = false;
                    divVisualizar.Visible = true;
                    btnPesquisar.Visible = false;
                    divBotoes.Visible = true;
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                }
                // Ao final do processamento, registre um script para esconder o loading
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private bool Validar()
        {
            if (txtDataInicial.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "Alert",
                "swalPadrao('Atenção!', 'A Data Inicial Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A Data Final Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            string[] formats = { "dd/MM/yyyy" };
            var dateTimeI = DateTime.ParseExact(txtDataInicial.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            var dateTimeF = DateTime.ParseExact(txtDataFinal.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            if (dateTimeI > dateTimeF)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A data inicial não pode ser posterior a data final.', 'warning')", true);
                return false;
            }
            if (txtDataInicial.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (!ValidaData(txtDataInicial.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return false;
            }
            int totalDias = (DateTime.Parse(txtDataFinal.Text).Subtract(DateTime.Parse(txtDataInicial.Text))).Days;
            if (totalDias > 8)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
               "swalPadrao('Atenção!', 'Intervalo entre as datas não pode ser maior que 7 dias.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected bool ValidaData(string sData)
        {
            int sDia = Convert.ToInt32(sData.Substring(0, 2));
            int sMes = Convert.ToInt32(sData.Substring(3, 2));
            int sAno = Convert.ToInt32(sData.Substring(6, 4));
            if ((sDia == 0) || (sMes == 0) || (sAno == 0))
                return false;
            if ((DateTime.IsLeapYear(sAno)) && (sMes == 2) && (sDia > 29))
                return false;
            if ((sMes == 1) || (sMes == 3) || (sMes == 5) || (sMes == 7) || (sMes == 8) || (sMes == 10) || (sMes == 12))
                if (sDia > 31)
                    return false;
            if ((sMes == 2) || (sMes == 4) || (sMes == 6) || (sMes == 9) || (sMes == 11))
                if (sDia > 30)
                    return false;
            return true;
        }
        private void LimparCampos()
        {
            txtDataInicial.Text = string.Empty;
            txtDataFinal.Text = string.Empty;
            rptTabelaDados.DataSource = null;
            rptTabelaDados.DataBind();
            divPesquisar.Disabled = false;
            txtDataInicial.Enabled = true;
            txtDataFinal.Enabled = true;
            divVisualizar.Visible = false;
            divBotoes.Visible = false;
            btnPesquisar.Visible = true;
        }
        private void Cruzamentos()
        {
            DataTable dtTabela = new RelatorioDAL().CruzamentosServicos(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
            rptTabelaDados2.DataSource = dtTabela;
            rptTabelaDados2.DataBind();
        }
        //private void GerenciarGrid()
        //{
        //    DataTable dtTabela = new DataTable();
        //    DataColumn column;
        //    column = new DataColumn();
        //    column.DataType = Type.GetType("System.String");
        //    column.ColumnName = "SERVICOS";
        //    dtTabela.Columns.Add("SERVICOS");

        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        column = new DataColumn();
        //        column.DataType = Type.GetType("System.String");
        //        column.ColumnName = data.ToString(); // Formato Ano-Mês-Dia
        //        dtTabela.Columns.Add(column);
        //    }
        //    column = new DataColumn();
        //    column.DataType = Type.GetType("System.String");
        //    column.ColumnName = "TOTAL POR SERVICO";
        //    dtTabela.Columns.Add("TOTAL POR SERVICO");

        //    int intTotal = 0;
        //    DataRow row;
        //    row = dtTabela.NewRow();
        //    int i = 1;

        //    row[0] = "COND_SEM_APAGADO";
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[i] = dt.Rows[0]["COND_SEM_APAGADO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COND_SEM_APAGADO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COND_SEM_AMAR_PISC";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COND_SEM_AMAR_PISC"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COND_SEM_AMAR_PISC"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COND_SEM_OPERANDO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COND_SEM_OPERANDO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COND_SEM_OPERANDO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COND_SEM_NORMAL";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COND_SEM_NORMAL"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COND_SEM_NORMAL"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SERV_IMPLANTACAO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SERV_IMPLANTACAO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SERV_IMPLANTACAO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SERV_REFORMA";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SERV_REFORMA"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SERV_REFORMA"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SERV_ACIDENTE";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SERV_ACIDENTE"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SERV_ACIDENTE"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MANUTENCAO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MANUTENCAO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MANUTENCAO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SERV_FURTO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SERV_FURTO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SERV_FURTO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SERV_VANDALISMO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SERV_VANDALISMO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SERV_VANDALISMO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "EQUIPE_UM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["EQUIPE_UM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["EQUIPE_UM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "EQUIPE_DOIS";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["EQUIPE_DOIS"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["EQUIPE_DOIS"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "EQUIPE_TRES";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["EQUIPE_TRES"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["EQUIPE_TRES"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "EQUIPE_QUATRO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["EQUIPE_QUATRO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["EQUIPE_QUATRO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "EQUIPE_MARIO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["EQUIPE_MARIO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["EQUIPE_MARIO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ABRACADEIRA";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ABRACADEIRA"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ABRACADEIRA"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ANTEPARO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ANTEPARO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ANTEPARO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "BOTOEIRAS";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["BOTOEIRAS"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["BOTOEIRAS"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "BRACOPROJETADO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["BRACOPROJETADO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["BRACOPROJETADO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "BRAQUETES";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["BRAQUETES"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["BRAQUETES"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CAIXAPASSAGEM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CAIXAPASSAGEM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CAIXAPASSAGEM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COBREFOCOVEIC";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COBREFOCOVEIC"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COBREFOCOVEIC"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COBREFOCOPED";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COBREFOCOPED"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COBREFOCOPED"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COL_101MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COL_101MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COL_101MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "COL_114MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["COL_114MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["COL_114MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "DUTOS100";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["DUTOS100"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["DUTOS100"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "FUZIVEL";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["FUZIVEL"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["FUZIVEL"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "RECEPTACULO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["RECEPTACULO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["RECEPTACULO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "RELE";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["RELE"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["RELE"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ROLDANA";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ROLDANA"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ROLDANA"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SUPORTE_101";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SUPORTE_101"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SUPORTE_101"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SUPORTE_114";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SUPORTE_114"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SUPORTE_114"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SUPORTEBASCUL";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SUPORTEBASCUL"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SUPORTEBASCUL"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "TRIAC";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["TRIAC"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["TRIAC"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CABO_4X15MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CABO_4X15MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CABO_4X15MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CABO_2X10MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CABO_2X10MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CABO_2X10MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CABO_2X25MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CABO_2X25MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CABO_2X25MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CABO_2X40MM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CABO_2X40MM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CABO_2X40MM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CABO_FLAT";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CABO_FLAT"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CABO_FLAT"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPARO_FIACAO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPARO_FIACAO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPARO_FIACAO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "LIGACAO_SEMAFORO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["LIGACAO_SEMAFORO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["LIGACAO_SEMAFORO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPAROBRACO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPAROBRACO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPAROBRACO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPAROCAIXAPASSAGEM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPAROCAIXAPASSAGEM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPAROCAIXAPASSAGEM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPARO101";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPARO101"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPARO101"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPARO104";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPARO104"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPARO104"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPAROGRUPOFOCPED";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPAROGRUPOFOCPED"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPAROGRUPOFOCPED"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPAROGRUPOFOCPROJ";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPAROGRUPOFOCPROJ"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPAROGRUPOFOCPROJ"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPAROGRUPOFOCREP";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPAROGRUPOFOCREP"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPAROGRUPOFOCREP"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPROGRAMACAO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPROGRAMACAO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPROGRAMACAO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "REPARO_CONTROLAD";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["REPARO_CONTROLAD"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["REPARO_CONTROLAD"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "RESETAR";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["RESETAR"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["RESETAR"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "SINCRONISMO";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["SINCRONISMO"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["SINCRONISMO"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "TROCAGRUPOFOCPED";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["TROCAGRUPOFOCPED"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["TROCAGRUPOFOCPED"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "TROCAGRUPOFOCPROJ";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["TROCAGRUPOFOCPROJ"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["TROCAGRUPOFOCPROJ"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "TROCAGRUPOFOCREP";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["TROCAGRUPOFOCREP"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["TROCAGRUPOFOCREP"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_100X127";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_100X127"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_100X127"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_60X127";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_60X127"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_60X127"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_100X220";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_100X220"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_100X220"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_60X220";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_60X220"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_60X220"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_50X12";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_50X12"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_50X12"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_LEDVM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_LEDVM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_LEDVM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_LEDAM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_LEDAM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_LEDAM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_LEDVD";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_LEDVD"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_LEDVD"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_PEDVM";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_PEDVM"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_PEDVM"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "ILUM_PEDVD";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["ILUM_PEDVD"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["ILUM_PEDVD"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CONTROL_FLEXIII4F";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CONTROL_FLEXIII4F"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CONTROL_FLEXIII4F"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CONTROL_FLEXIII8F";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CONTROL_FLEXIII8F"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CONTROL_FLEXIII8F"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "CONTROL_FLEXIII12F";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["CONTROL_FLEXIII12F"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["CONTROL_FLEXIII12F"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_MFT";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_MFT"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_MFT"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_MPT";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_MPT"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_MPT"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_MCXFT";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_MCXFT"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_MCXFT"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_MCX";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_MCX"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_MCX"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_MCP";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_MCP"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_MCP"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    row = dtTabela.NewRow();
        //    row[0] = "MODULO_GPS";
        //    i = 1;
        //    intTotal = 0;
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
        //    {
        //        DataTable dt = new RelatorioDAL().ValoresServicos(data.ToString());
        //        row[data.ToString()] = dt.Rows[0]["MODULO_GPS"].ToString();
        //        intTotal = intTotal + Convert.ToInt32(dt.Rows[0]["MODULO_GPS"].ToString());
        //        i++;
        //    }
        //    row[i] = intTotal;
        //    dtTabela.Rows.Add(row);

        //    int linhas = dtTabela.Rows.Count - 1;

        //    intTotal = 0;
        //    row = dtTabela.NewRow();
        //    row[0] = "TOTAL POR DIA";
        //    int a = 1;
        //    DateTime datafim = Convert.ToDateTime(txtDataFinal.Text).AddDays(1.0);
        //    for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= datafim; data = data.AddDays(1.0))
        //    {
        //        for (int l = 0; l <= linhas - 1; l++)
        //        {
        //            intTotal = intTotal + Convert.ToInt32(dtTabela.Rows[l][a]);
        //        }
        //        row[a] = intTotal;
        //        intTotal = 0;
        //        a++;
        //    }
        //    dtTabela.Rows.Add(row);
        //    for (int c = 1; c < dtTabela.Columns.Count - 1; c++)
        //    {
        //        string headerAtual = dtTabela.Columns[c].ColumnName;
        //        if (headerAtual.Length == 19)
        //        {
        //            string novaData = headerAtual.Substring(0, 10);
        //            dtTabela.Columns[c].ColumnName = novaData;
        //            string headerNovo = dtTabela.Columns[c].ColumnName;
        //        }
        //        // Se for diferente de 19 caracteres, mantém o cabeçalho original
        //        else
        //        {
        //            dtTabela.Columns[c].ColumnName = headerAtual;
        //        }
        //    }


        //    int colunas = dtTabela.Columns.Count;

        //    for (int l = 0; l < dtTabela.Rows.Count; l++)
        //    {
        //        if (Convert.ToInt32(dtTabela.Rows[l][colunas - 1]) == 0) // Verifica o valor na última coluna
        //        {
        //            dtTabela.Rows[l].Delete();
        //        }
        //    }

        //    // Para efetivar a remoção das linhas marcadas como excluídas
        //    dtTabela.AcceptChanges();

        //    // Atualiza o GridView com o DataTable modificado
        //    DataSet dataSet = new DataSet();
        //    dataSet.Tables.Add(dtTabela);

        //    gdvManutencao.DataSource = dataSet;
        //    gdvManutencao.DataBind();

        //    colunas = gdvManutencao.Items[0].Cells.Count - 1;
        //    linhas = gdvManutencao.Items.Count - 1;
        //    for (int c = 0; c <= colunas; c++)
        //    {
        //        gdvManutencao.Items[linhas].Cells[c].BackColor = System.Drawing.Color.Gainsboro;
        //        gdvManutencao.Items[linhas].Cells[c].Font.Bold = true;
        //    }
        //}

        private void GerenciarGrid()
        {
            DateTime dataInicial = Convert.ToDateTime(txtDataInicial.Text);
            DateTime dataFinal = Convert.ToDateTime(txtDataFinal.Text);

            // =================================================================================
            // PASSO 1: COLETAR OS DADOS (CHAMADAS AO BANCO)
            // Armazenaremos o resultado de cada dia em um dicionário para fácil acesso.
            // A chave é a data, e o valor é o DataTable retornado pela sua procedure.
            // =================================================================================
            var dadosPorDia = new Dictionary<DateTime, DataTable>();
            for (DateTime data = dataInicial; data <= dataFinal; data = data.AddDays(1))
            {
                // Chama o seu método inalterado para cada dia
                DataTable dtResultadoDia = new RelatorioDAL().ValoresServicos(data.ToString());

                if (dtResultadoDia != null && dtResultadoDia.Rows.Count > 0)
                {
                    dadosPorDia.Add(data.Date, dtResultadoDia);
                }
            }

            // =================================================================================
            // PASSO 2: MONTAR A TABELA PIVOTADA (Tudo em memória, sem tocar no banco)
            // A lógica abaixo é muito parecida com a anterior, mas agora ela usa os
            // dados que já coletamos no dicionário 'dadosPorDia'.
            // =================================================================================

            // Lista de serviços para evitar a repetição de código
            var servicos = new List<string> {
        "COND_SEM_APAGADO", "COND_SEM_AMAR_PISC", "COND_SEM_OPERANDO", "COND_SEM_NORMAL",
        "SERV_IMPLANTACAO", "SERV_REFORMA", "SERV_ACIDENTE", "MANUTENCAO", "SERV_FURTO",
        "SERV_VANDALISMO", "EQUIPE_UM", "EQUIPE_DOIS", "EQUIPE_TRES", "EQUIPE_QUATRO",
        "EQUIPE_MARIO", "ABRACADEIRA", "ANTEPARO", "BOTOEIRAS", "BRACOPROJETADO",
        "BRAQUETES", "CAIXAPASSAGEM", "COBREFOCOVEIC", "COBREFOCOPED", "COL_101MM",
        "COL_114MM", "DUTOS100", "FUZIVEL", "RECEPTACULO", "RELE", "ROLDANA",
        "SUPORTE_101", "SUPORTE_114", "SUPORTEBASCUL", "TRIAC", "CABO_4X15MM",
        "CABO_2X10MM", "CABO_2X25MM", "CABO_2X40MM", "CABO_FLAT", "REPARO_FIACAO",
        "LIGACAO_SEMAFORO", "REPAROBRACO", "REPAROCAIXAPASSAGEM", "REPARO101",
        "REPARO104", "REPAROGRUPOFOCPED", "REPAROGRUPOFOCPROJ", "REPAROGRUPOFOCREP",
        "REPROGRAMACAO", "REPARO_CONTROLAD", "RESETAR", "SINCRONISMO",
        "TROCAGRUPOFOCPED", "TROCAGRUPOFOCPROJ", "TROCAGRUPOFOCREP", "ILUM_100X127",
        "ILUM_60X127", "ILUM_100X220", "ILUM_60X220", "ILUM_50X12", "ILUM_LEDVM",
        "ILUM_LEDAM", "ILUM_LEDVD", "ILUM_PEDVM", "ILUM_PEDVD", "CONTROL_FLEXIII4F",
        "CONTROL_FLEXIII8F", "CONTROL_FLEXIII12F", "MODULO_MFT", "MODULO_MPT",
        "MODULO_MCXFT", "MODULO_MCX", "MODULO_MCP", "MODULO_GPS"
    };

            // Monta a estrutura da tabela final
            DataTable dtTabela = new DataTable();
            dtTabela.Columns.Add("SERVICOS", typeof(string));
            List<DateTime> diasNoPeriodo = new List<DateTime>();
            for (DateTime data = dataInicial; data <= dataFinal; data = data.AddDays(1))
            {
                dtTabela.Columns.Add(data.ToString("dd/MM/yyyy"), typeof(int));
                diasNoPeriodo.Add(data);
            }
            dtTabela.Columns.Add("TOTAL POR SERVICO", typeof(int));

            // Preenche a tabela final
            foreach (string servico in servicos)
            {
                DataRow novaLinha = dtTabela.NewRow();
                novaLinha["SERVICOS"] = servico;
                int totalPorServico = 0;

                foreach (DateTime dia in diasNoPeriodo)
                {
                    int valor = 0;
                    // Verifica se temos dados para este dia no nosso dicionário
                    if (dadosPorDia.ContainsKey(dia.Date))
                    {
                        // Pega o valor da coluna correspondente ao serviço
                        valor = Convert.ToInt32(dadosPorDia[dia.Date].Rows[0][servico]);
                    }

                    novaLinha[dia.ToString("dd/MM/yyyy")] = valor;
                    totalPorServico += valor;
                }

                novaLinha["TOTAL POR SERVICO"] = totalPorServico;
                dtTabela.Rows.Add(novaLinha);
            }

            // O restante do código (remover linhas zeradas, calcular totais e fazer o bind)
            // permanece exatamente igual ao da resposta anterior.

            // 5. Remove linhas cujo total é zero
            var linhasParaManter = dtTabela.AsEnumerable()
                .Where(row => row.Field<int>("TOTAL POR SERVICO") > 0)
                .ToList();

            if (!linhasParaManter.Any())
            {
                rptTabelaDados.DataSource = null;
                rptTabelaDados.DataBind();
                ltrCabecalho.Text = "<th>Nenhum dado encontrado no período.</th>";
                ltrRodape.Text = "";
                return;
            }

            dtTabela = linhasParaManter.CopyToDataTable();

            // 6. Calcula a linha de totais
            DataRow linhaTotal = dtTabela.NewRow();
            linhaTotal["SERVICOS"] = "TOTAL POR DIA";
            foreach (DataColumn col in dtTabela.Columns)
            {
                if (col.DataType == typeof(int))
                {
                    linhaTotal[col.ColumnName] = dtTabela.AsEnumerable().Sum(row => row.Field<int>(col.ColumnName));
                }
            }
            dtTabela.Rows.Add(linhaTotal);

            // 7. Preenche os controles da página
            var a = new System.Text.StringBuilder();
            foreach (DataColumn col in dtTabela.Columns)
            {
                a.AppendFormat("<th>{0}</th>", col.ColumnName);
            }
            ltrCabecalho.Text = a.ToString();

            DataRow totalRow = dtTabela.Rows[dtTabela.Rows.Count - 1];
            var b = new System.Text.StringBuilder();
            foreach (var item in totalRow.ItemArray)
            {
                b.AppendFormat("<td>{0}</td>", item);
            }
            ltrRodape.Text = b.ToString();

            dtTabela.Rows.RemoveAt(dtTabela.Rows.Count - 1);

            rptTabelaDados.DataSource = dtTabela;
            rptTabelaDados.DataBind();
        }

        protected void rptTabelaDados_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;
                Repeater rptCelulas = (Repeater)e.Item.FindControl("rptCelulas");
                var celulas = drv.Row.ItemArray.ToList();
                rptCelulas.DataSource = celulas;
                rptCelulas.DataBind();
            }
        }
        /*PDF*/
        protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        {
            DataTable dtTabela = new RelatorioDAL().CruzamServicos(txtDataInicial.Text, txtDataFinal.Text);
            GerenciarGrid();
            Cruzamentos();

            // Assume que os DataSources dos Repeaters estão disponíveis (não são nulos)
            if (rptTabelaDados.DataSource == null || rptTabelaDados2.DataSource == null)
            {
                // Opcional: Adicionar uma mensagem de erro se os dados não estiverem disponíveis
                return;
            }

            // Converte os DataSources para DataTables
            DataTable dtTabela1 = (DataTable)rptTabelaDados.DataSource;
            DataTable dtTabela2 = (DataTable)rptTabelaDados2.DataSource;

            // ===================================================================
            // INICIALIZAÇÃO DO DOCUMENTO PDF (Sem alterações)
            // ===================================================================
            Document Doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 50f, 10f);
            MemoryStream memoryStream = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(Doc, memoryStream);
            PageNumber pageNumb = new PageNumber();
            writer.PageEvent = pageNumb;
            Doc.Open();

            // Adicionando imagem e título (Sem alterações)
            string imageUrl = "https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png";
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imageUrl);
            img.ScaleToFit(575f, 200f);
            img.Alignment = Element.ALIGN_CENTER;
            Doc.Add(img);

            BaseColor color = new BaseColor(4, 81, 39);
            Font font = FontFactory.GetFont(FontFactory.HELVETICA, 20, color);
            Paragraph title = new Paragraph("Relatório Serviços", font);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingBefore = 10f;
            title.SpacingAfter = 10f;
            Doc.Add(title);

            // ===================================================================
            // PROCESSAMENTO DA PRIMEIRA TABELA (rptTabelaDados)
            // ===================================================================
            int colunasTabela1 = dtTabela1.Columns.Count;
            PdfPTable table1 = new PdfPTable(colunasTabela1);

            // Lógica de largura das colunas (mantida, mas agora usa a contagem do DataTable)
            float larguraPrimeiraUltimaColuna = 22f;
            float larguraDemaisColunas = 20f;
            float[] columnWidths = new float[colunasTabela1];
            for (int i = 0; i < colunasTabela1; i++)
            {
                columnWidths[i] = (i == 0 || i == colunasTabela1 - 1) ? larguraPrimeiraUltimaColuna : larguraDemaisColunas;
            }
            table1.SetWidths(columnWidths);

            // Adicionando o cabeçalho dinâmico (lógica mantida, pois depende dos campos de data)
            BaseColor headerColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#48a638"));

            PdfPCell servicosHeader = new PdfPCell(new Phrase("SERVIÇOS"));
            servicosHeader.HorizontalAlignment = Element.ALIGN_CENTER;
            servicosHeader.BackgroundColor = headerColor;
            servicosHeader.FixedHeight = 40f;
            table1.AddCell(servicosHeader);

            for (DateTime data = Convert.ToDateTime(txtDataInicial.Text); data <= Convert.ToDateTime(txtDataFinal.Text); data = data.AddDays(1.0))
            {
                PdfPCell dataCell = new PdfPCell(new Phrase(data.ToShortDateString()));
                dataCell.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCell.BackgroundColor = headerColor;
                dataCell.FixedHeight = 40f;
                table1.AddCell(dataCell);
            }

            PdfPCell totalCell = new PdfPCell(new Phrase("TOTAL POR SERVIÇO"));
            totalCell.HorizontalAlignment = Element.ALIGN_CENTER;
            totalCell.BackgroundColor = headerColor;
            totalCell.FixedHeight = 40f;
            table1.AddCell(totalCell);

            // Adicionando os dados da Tabela 1 a partir do DataTable
            bool altRow = false;
            foreach (DataRow row in dtTabela1.Rows)
            {
                altRow = !altRow;
                BaseColor rowColor = new BaseColor(altRow ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF") : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));

                foreach (object item in row.ItemArray)
                {
                    string cellText = item.ToString().Trim();
                    PdfPCell pdfCell = new PdfPCell(new Phrase(cellText, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    pdfCell.BackgroundColor = rowColor;
                    pdfCell.MinimumHeight = 20f;
                    table1.AddCell(pdfCell);
                }
            }
            Doc.Add(table1);
            Doc.Add(new Paragraph("\n")); // Espaço entre as tabelas

            // ===================================================================
            // PROCESSAMENTO DA SEGUNDA TABELA (rptTabelaDados2)
            // ===================================================================
            int colunasTabela2 = dtTabela2.Columns.Count;
            PdfPTable table2 = new PdfPTable(colunasTabela2);

            // Adicionando o cabeçalho estático
            string[] headersTabela2 = { "Código do semáforo", "Código do logradouro 1", "Nome do logradouro 1", "Código do logradouro 2", "Nome do logradouro 2" };
            foreach (string headerText in headersTabela2)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(headerText));
                headerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCell.BackgroundColor = headerColor;
                headerCell.FixedHeight = 40f;
                table2.AddCell(headerCell);
            }

            // Adicionando os dados da Tabela 2 a partir do DataTable
            altRow = false; // Resetar cor
            foreach (DataRow row in dtTabela2.Rows)
            {
                altRow = !altRow;
                BaseColor rowColor = new BaseColor(altRow ? System.Drawing.ColorTranslator.FromHtml("#FFFFFF") : System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));

                // Adiciona as células na ordem das colunas do DataTable
                string[] columnNames = { "ID_COD_SEMAFORO", "COD_LOGRAD1", "NOM_LOGRAD1", "COD_LOGRAD2", "NOM_LOGRAD2" };
                foreach (string colName in columnNames)
                {
                    string cellText = row[colName].ToString().Trim();
                    PdfPCell pdfCell = new PdfPCell(new Phrase(cellText, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    pdfCell.BackgroundColor = rowColor;
                    pdfCell.MinimumHeight = 20f;
                    table2.AddCell(pdfCell);
                }
            }
            Doc.Add(table2);

            // ===================================================================
            // FINALIZAÇÃO DO DOCUMENTO (Sem alterações)
            // ===================================================================
            Doc.Close();
            string nomeArquivo = "RelatorioServiços_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + nomeArquivo);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(memoryStream.ToArray());
            Response.End();
        }
    }
}