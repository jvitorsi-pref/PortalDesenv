using PortalSiga.OracleDAL.AreaRestrita.SDGE;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Text;

namespace WebInterface.AreaRestrita.SDGE
{
    public partial class ProcessosVRE : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "SDGEProcessoViabilidade";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                btnPesquisa.Visible = true;
                divGravar.Visible = false;
                divConsultas.Visible = false;
                divEducacao.Visible = false;
                divSaude.Visible = false;
            }
        }
        private bool Validar()
        {
            if ((txtNumProcesso.Text == "") || (txtAnoProcesso.Text == ""))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O número e ano do processo deve ser preenchido.', 'warning')", true);
                return false;
            }
            if ((txtSetor.Text == "") || (txtQuadra.Text == "") || (txtLote.Text == ""))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A classificação fiscal deve ser preenchida.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;
            CarregarGrid("nao");
        }
        private void CarregarGrid(string pReload)
        {
            string pMudaSituacao = string.Empty;
            divGravar.Visible = true;
            DataTable dtTabela = new ProcessoDAL().ValidaSQL(txtSetor.Text, txtQuadra.Text, txtLote.Text);
            if (dtTabela.Rows.Count > 0)
            {
                DataTable dtTabela1 = new ProcessoDAL().ListarConsultas(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dtTabela1.Rows.Count > 0)
                {
                    Consultas(dtTabela1);
                    divConsultas.Visible = true;
                }

                DataTable dtTabela2 = new ProcessoDAL().ListarEducacao(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dtTabela2.Rows.Count > 0)
                {
                    rptTabelaDados2.DataSource = dtTabela2;
                    rptTabelaDados2.DataBind();
                    divEducacao.Visible = true;
                }
                DataTable dtTabela3 = new ProcessoDAL().ListarSaude(txtSetor.Text, txtQuadra.Text, txtLote.Text);
                if (dtTabela3.Rows.Count > 0)
                {
                    rptTabelaDados3.DataSource = dtTabela3;
                    rptTabelaDados3.DataBind();
                    divSaude.Visible = true;
                }
                if ((dtTabela2.Rows.Count > 0) || (dtTabela3.Rows.Count > 0))
                {
                    lblDeferido.Text = "INDEFERIDA A VIABILIDADE";
                    chkViabilidade.Text = "ALTERAR PARA DEFERIDA";
                    divVisualizar.Visible = true;

                    if (dtTabela1.Rows.Count > 0)
                    {
                        if (dtTabela1.Rows[0]["SITUACAO"].ToString() == "DEFERIDA")
                        {
                            lblDeferido.Text = "DEFERIDA A VIABILIDADE";
                            chkViabilidade.Text = "ALTERAR PARA INDEFERIDA";
                            divVisualizar.Visible = true;
                        }
                    }
                }
                else
                {
                    lblDeferido.Text = "DEFERIDA A VIABILIDADE";
                    chkViabilidade.Text = "ALTERAR PARA INDEFERIDA";
                    divVisualizar.Visible = true;

                    if (dtTabela1.Rows.Count > 0)
                    {
                        if (dtTabela1.Rows[0]["SITUACAO"].ToString() == "INDEFERIDA")
                        {
                            lblDeferido.Text = "INDEFERIDA A VIABILIDADE";
                            chkViabilidade.Text = "ALTERAR PARA DEFERIDA";
                            divVisualizar.Visible = true;
                        }
                    }
                }

                if (lblDeferido.Text == "INDEFERIDA A VIABILIDADE")
                {
                    lblDeferido.BackColor = System.Drawing.Color.Red;
                    chkViabilidade.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblDeferido.BackColor = System.Drawing.Color.Green;
                    chkViabilidade.ForeColor = System.Drawing.Color.Red;
                }

                string strUsuario = SessaoUsuario.LoginUsuario.Split('@')[0].ToUpper();

                if (pReload == "nao")
                    Gravar(strUsuario.ToUpper(), txtNumProcesso.Text, txtAnoProcesso.Text, txtSetor.Text, txtQuadra.Text, txtLote.Text, dtTabela2, dtTabela3);

                divPesquisa.Disabled = true;
                txtNumProcesso.Enabled = false;
                txtAnoProcesso.Enabled = false;
                txtSetor.Enabled = false;
                txtQuadra.Enabled = false;
                txtLote.Enabled = false;
                btnPesquisa.Visible = false;
                btnLimpar.Visible = true;
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A classificação fiscal não existe ou não está desenhada no Geoprocessamento (verifique com o Cadastro Fiscal).', 'warning')", true);
                return;
            }
        }
        private void Consultas(DataTable dtTabela)
        {
            rptTabelaDados1.DataSource = dtTabela;
            rptTabelaDados1.DataBind();
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/MenuPlanejamentoUrbano.aspx");
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void LimparCampos()
        {

            txtNumProcesso.Text = string.Empty;
            txtAnoProcesso.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            lblDeferido.Text = string.Empty;
            txtObservacao.Text = string.Empty;

            chkViabilidade.Checked = false;

            rptTabelaDados1.DataSource = null;
            rptTabelaDados1.DataBind();
            rptTabelaDados2.DataSource = null;
            rptTabelaDados2.DataBind();
            rptTabelaDados3.DataSource = null;
            rptTabelaDados3.DataBind();

            divPesquisa.Disabled = false;
            txtNumProcesso.Enabled = true;
            txtAnoProcesso.Enabled = true;
            txtSetor.Enabled = true;
            txtQuadra.Enabled = true;
            txtLote.Enabled = true;

            divConsultas.Visible = false;
            divVisualizar.Visible = false;
            divEducacao.Visible = false;
            divSaude.Visible = false;
            btnLimpar.Visible = true;
            btnPesquisa.Visible = true;
            divGravar.Visible = false;
        }
        private void Gravar(string pUsuario, string pNumProc, string pAnoProc, string pSetor, string pQuadra, string pLote, DataTable dtTabela2, DataTable dtTabela3)
        {
            string pSituacao = ((lblDeferido.Text == "DEFERIDA A VIABILIDADE") ? "DEFERIDA" : "INDEFERIDA");
            string pArquivo = string.Empty;
            string pObservacao = string.Empty;
            StringBuilder sbArquivo = new StringBuilder();

            if (dtTabela2.Rows.Count > 0)
            {
                sbArquivo.Append("Educacao" + Environment.NewLine);
                for (int i = 0; i < dtTabela2.Rows.Count; i++)
                {
                    sbArquivo.Append(dtTabela2.Rows[i][0] + " - " + Environment.NewLine);
                    sbArquivo.Append(dtTabela2.Rows[i][1] + " - " + Environment.NewLine);
                    sbArquivo.Append(dtTabela2.Rows[i][4] + ";" + Environment.NewLine);
                }
            }
            if (dtTabela3.Rows.Count > 0)
            {
                sbArquivo.Append("Saude" + Environment.NewLine);
                for (int i = 0; i < dtTabela3.Rows.Count; i++)
                {
                    sbArquivo.Append(dtTabela3.Rows[i][0] + " - " + Environment.NewLine);
                    sbArquivo.Append(dtTabela3.Rows[i][1] + " - " + Environment.NewLine);
                    sbArquivo.Append(dtTabela3.Rows[i][4] + ";" + Environment.NewLine);
                }
            }
            pArquivo = sbArquivo.ToString();
            DataTable dtGravar = new ProcessoDAL().Insert_Consulta(pUsuario, pNumProc, pAnoProc, pSetor, pQuadra, pLote, pArquivo, pSituacao, pObservacao);
            lblSequence.Text = dtGravar.Rows[0][0].ToString();
        }
        protected void btnGravar_Click(object sender, EventArgs e)
        {
            string pSituacao = ((lblDeferido.Text == "DEFERIDA A VIABILIDADE") ? "DEFERIDA" : "INDEFERIDA");
            if (chkViabilidade.Checked == true)
            {
                if (pSituacao == "DEFERIDA")
                    pSituacao = "INDEFERIDA";
                else
                    pSituacao = "DEFERIDA";
            }

            if (chkViabilidade.Checked == true)
            {
                if (txtObservacao.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Para alterar a viabilidade, informe as informações necessárias no campo observação.', 'warning')", true);
                    return;
                }
            }

            new ProcessoDAL().Update_Consulta(lblSequence.Text, txtObservacao.Text, pSituacao);

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Atenção!', 'Dados gravados com sucesso.', 'warning')", true);

            CarregarGrid("sim");
            txtObservacao.Text = string.Empty;
            chkViabilidade.Checked = false;
            divVisualizar.Visible = false;
            divGravar.Visible = false;
        }
    }
}