using PortalSiga.OracleDAL.AreaRestrita.NovasCamadas;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Camadas
{
    public partial class CamadasObserv : PageBase
    {
        override protected void OnInit(EventArgs e)
        {
            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            gdvPesquisar.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(gdvPesquisar_ItemCommand);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                txtSituacao.Text = Request.QueryString.Get("pSituacao");
                txtIds.Text = Request.QueryString.Get("pIDs");
                List<string> lista = txtIds.Text.Split(';').ToList();
                txtIDNovaCamada.Text = lista[0].ToString();
                txtIndex.Text = "0";
                DataTable dt = new NovasCamadasDAL().SelecionarRetornTable(txtIDNovaCamada.Text);
                lblTitulo.Text = dt.Rows[0]["NOM_TEMA"].ToString() + " - " + dt.Rows[0]["DSC_TITULO"].ToString();
                lblSituacao.Text = dt.Rows[0]["DSC_SITUACAO"].ToString();


                PesquisarObservacoes();

                int indexMax = lista.Count - 1;
                if (txtIndex.Text == "0")
                {
                    btnAntes.Enabled = false;
                    btnAntes.Style.Add("opacity", "0.5");
                }
                if(Convert.ToInt32(txtIndex.Text) == indexMax)
                {
                    btnDepois.Enabled = false;
                    btnDepois.Style.Add("opacity", "0.5");
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasListar.aspx?pSituacao=" + txtSituacao.Text);
        }
        protected void btnAntes_Click(object sender, EventArgs e)
        {
            List<string> lista = txtIds.Text.Split(';').ToList();
            int indexMax = lista.Count - 1;
            int index = Convert.ToInt32(txtIndex.Text);
            int indexAntes = index - 1;

            txtIDNovaCamada.Text = lista[indexAntes].ToString();
            txtIndex.Text = indexAntes.ToString();
            DataTable dt = new NovasCamadasDAL().SelecionarRetornTable(txtIDNovaCamada.Text);
            lblTitulo.Text = dt.Rows[0]["NOM_TEMA"].ToString() + " - " + dt.Rows[0]["DSC_TITULO"].ToString();
            lblSituacao.Text = dt.Rows[0]["DSC_SITUACAO"].ToString();

            PesquisarObservacoes();

            if (indexAntes == 0)
            {
                btnAntes.Enabled = false;
                btnAntes.Style.Add("opacity", "0.5");
            }
            else
            {
                btnAntes.Enabled = true;
                btnAntes.Style.Add("opacity", "1.0");
            }
            if (indexAntes == indexMax)
            {
                btnDepois.Enabled = false;
                btnDepois.Style.Add("opacity", "0.5");
            }
            else
            {
                btnDepois.Enabled = true;
                btnDepois.Style.Add("opacity", "1.0");
            }
        }
        protected void btnDepois_Click(object sender, EventArgs e)
        {
            List<string> lista = txtIds.Text.Split(';').ToList();
            int indexMax = lista.Count - 1;
            int index = Convert.ToInt32(txtIndex.Text);
            int indexDepois = index + 1;

            txtIDNovaCamada.Text = lista[indexDepois].ToString();
            txtIndex.Text = indexDepois.ToString();
            DataTable dt = new NovasCamadasDAL().SelecionarRetornTable(txtIDNovaCamada.Text);
            lblTitulo.Text = dt.Rows[0]["NOM_TEMA"].ToString() + " - " + dt.Rows[0]["DSC_TITULO"].ToString();
            lblSituacao.Text = dt.Rows[0]["DSC_SITUACAO"].ToString();

            PesquisarObservacoes();

            if (indexDepois == 0)
            {
                btnAntes.Enabled = false;
                btnAntes.Style.Add("opacity", "0.5");
            }
            else
            {
                btnAntes.Enabled = true;
                btnAntes.Style.Add("opacity", "1.0");
            }
            if (indexDepois == indexMax)
            {
                btnDepois.Enabled = false;
                btnDepois.Style.Add("opacity", "0.5");
            }
            else
            {
                btnDepois.Enabled = true;
                btnDepois.Style.Add("opacity", "1.0");
            }
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (txtObservacao.Text != "")
            {
                if (txtIdObs.Text != "")
                {
                    try
                    {
                        new NovasCamadasDAL().AlterarDados(txtIdObs.Text, txtObservacao.Text);
                        PesquisarObservacoes();
                        txtObservacao.Text = string.Empty;
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }
                else
                {
                    try
                    {
                        new NovasCamadasDAL().IncluirDados(txtIDNovaCamada.Text, txtObservacao.Text);
                        PesquisarObservacoes();
                        txtObservacao.Text = string.Empty;
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                        return;
                    }
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo Observação deve ser preenchido.', 'warning')", true);
            }
            txtObservacao.Focus();
        }
        private void PesquisarObservacoes()
        {
            DataTable dt = new NovasCamadasDAL().ListarDadosDesc(txtIDNovaCamada.Text);
            if (dt.Rows.Count > 0)
            {
                gdvPesquisar.DataSource = dt;
                gdvPesquisar.DataBind();
                trGrid.Visible = true;
            }
        }
        protected void MsgDetalhe_Click(object sender, ImageClickEventArgs e)
        {
            DataTable dt = new NovasCamadasDAL().SelecionarRetornTable(txtIDNovaCamada.Text);

            string Mensagem = "<b>Descrição - </b> " + dt.Rows[0]["DSC_DESCRICAO"].ToString();

            Mensagem += "<br /><br /><b>Área solicitante: </b> " + dt.Rows[0]["NOM_AREA_SOLICITA"].ToString();
            Mensagem += "<br /><b>Nome(s) solicitante(s): </b> " + dt.Rows[0]["NOM_RESP_SOLICITA"].ToString();

            Mensagem += "<br /><br /><b>Resp. Modelagem: </b> " + dt.Rows[0]["NOM_RESP_MODELA"].ToString();

            Mensagem += "<br /><b>Data Modelagem: </b> " + (dt.Rows[0]["DTA_MODELAGEM_INI"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_MODELAGEM_INI"].ToString());
            Mensagem += " - " + (dt.Rows[0]["DTA_MODELAGEM_FIM"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_MODELAGEM_FIM"].ToString());

            Mensagem += "<br /><br /><b>Data Validação: </b> " + (dt.Rows[0]["DTA_VALIDACAO_INI"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_VALIDACAO_INI"].ToString());
            Mensagem += " - " + (dt.Rows[0]["DTA_VALIDACAO_FIM"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_VALIDACAO_FIM"].ToString());

            Mensagem += "<br /><br /><b>Data Metadados: </b> " + (dt.Rows[0]["DTA_METADADO_INI"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_METADADO_INI"].ToString());
            Mensagem += " - " + (dt.Rows[0]["DTA_METADADO_FIM"].ToString() == "" ? "não informado" : dt.Rows[0]["DTA_METADADO_FIM"].ToString());

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Detalhes!', '"+ Mensagem + "', 'info')", true);
        }
        private void gdvPesquisar_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            if (e.CommandName == "edit")
            {
                txtIdObs.Text = e.Item.Cells[0].Text;
                txtObservacao.Text = e.Item.Cells[3].Text;
            }
        }
    }
}