using PortalSiga.WebControls;
using System;
using System.Data;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;

namespace WebInterface.AreaRestrita.Consultas
{
    public partial class EntornoClassFiscal : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;
            btnTabelaDados2.Attributes["data-clientid"] = btnTabelaDados2.ClientID;

            if (!IsPostBack)
            {
                tabEducacao.Visible = false;
                tabSaude.Visible = false;
                btnPesquisar.Visible = true;
                btnLimpar.Enabled = true;
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;
            Pesquisar();
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private bool Validar()
        {
            Validacao validador = new Validacao();
            if (!validador.Valida_TXTeTXT(this, txtEducacao, txtSaude, "Não há metragem definida nem para educação nem saúde")) return false;
            if (!validador.Valida_TXTouTXTouTXT(this, txtSetor, txtQuadra, txtLote, "A classificação fiscal deve ser preenchida")) return false;
            return true;
        }
        private void Pesquisar()
        {
            DataTable dtTabela = new ConsultaClassFiscal().ValidaSQL(txtSetor.Text, txtQuadra.Text, txtLote.Text);
            if (dtTabela.Rows.Count > 0)
            {
                if (txtEducacao.Text != "")
                {
                    DataTable dtTabela2 = new ConsultaEducacao().ListarEducacaoMetros(txtSetor.Text, txtQuadra.Text, txtLote.Text, txtEducacao.Text);
                    if (dtTabela2.Rows.Count > 0)
                    {
                        rptTabelaDados1.DataSource = dtTabela2;
                        rptTabelaDados1.DataBind();
                        tabEducacao.Visible = true;
                    }
                    else
                    {
                        tabEducacao.Visible = true;
                    }
                }
                if (txtSaude.Text != "")
                {
                    DataTable dtTabela3 = new ConsultaSaude().ListarSaudeMetros(txtSetor.Text, txtQuadra.Text, txtLote.Text, txtSaude.Text);
                    if (dtTabela3.Rows.Count > 0)
                    {
                        rptTabelaDados2.DataSource = dtTabela3;
                        rptTabelaDados2.DataBind();
                        tabSaude.Visible = true;
                    }
                    else
                    {
                        tabSaude.Visible = true;
                    }
                }

                txtSetor.Enabled = false;
                txtQuadra.Enabled = false;
                txtLote.Enabled = false;
                txtSaude.Enabled = false;
                txtEducacao.Enabled = false;
                tabEducacao.Visible = true;
                tabSaude.Visible = true;
                btnPesquisar.Visible = false;
                btnLimpar.Visible = true;
                btnLimpar.Enabled = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A classificação fiscal não existe ou não está desenhada no Geoprocessamento (verifique com o Cadastro Fiscal).', 'warning')", true);
                return;
            }
        }
        private void LimparCampos()
        {
            txtEducacao.Text = string.Empty;
            txtSaude.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            rptTabelaDados2.DataSource = null;
            rptTabelaDados2.DataBind();

            txtSetor.Enabled = true;
            txtQuadra.Enabled = true;
            txtLote.Enabled = true;
            txtSaude.Enabled = true;
            txtEducacao.Enabled = true;

            tabEducacao.Visible = false;
            tabSaude.Visible = false;
            btnLimpar.Visible = false;
            btnPesquisar.Visible = true;
            btnLimpar.Enabled = true;
        }

        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {

        }

        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {

        }
    }
}