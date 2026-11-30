using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito.Hierarquizacao
{
    public partial class Hierarquizacao : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoHierarquizacao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divEditar.Visible = false;
                divMapa.Visible = true;
                divLogra.Visible = true;
                comboHierarquizacao();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AreaRestrita/Transito/MenuHierarquizacao.aspx");
            LimparCampos();
        }
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;

                comboIdHierarquizacao(txtCodLog.Text);
            }
            //txtNomLog.Enabled = false;
        }
        private bool Valida()
        {
            if (hdfSelecao.Value == "LogNum")
            {
                if (txtNomLog.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Nome do Logradouro deve ser informado.', 'warning')", true);
                    return false;
                }
                if (txtCodLog.Text == "")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome do Logradouro deve ser selecionado pela lista.', 'warning')", true);
                    txtNomLog.Text = string.Empty;
                    return false;
                }
            }
            if (ddlID.SelectedIndex == -1 || ddlID.SelectedItem.Text == "Selecione")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'ID da Hierarquização deve ser informado.', 'warning')", true);
                return false;
            }
            if (ddlHierarquizacao.SelectedItem.Text == "" || ddlHierarquizacao.SelectedItem.Text == "Selecione")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Tipo de Hierarquização deve ser informado.', 'warning')", true);
                return false;
            }
            return true;
        }
        private void LimparCampos()
        {
            ddlID.SelectedIndex = -1;
            ddlHierarquizacao.SelectedIndex = -1;
            txtNomLog.Text = string.Empty;


            ddlHierarquizacao.Enabled = true;
            ddlID.Enabled = true;
            txtNomLog.Enabled = false;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        public void comboHierarquizacao()
        {
            DataTable dt2 = new HierarquizacaoViariaDAL().ComboHierarquizacao();
            HashSet<string> uniqueItems = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            DataTable dtUnique = dt2.Clone();

            foreach (DataRow row in dt2.Rows)
            {
                string description = row["DSC"].ToString().Trim();
                if (string.IsNullOrEmpty(description))
                {
                    description = "NÃO INFORMADO";
                }

                if (uniqueItems.Add(description))
                {
                    DataRow newRow = dtUnique.NewRow();
                    newRow["DSC"] = description;
                    dtUnique.Rows.Add(newRow);
                }
            }

            ddlHierarquizacao.DataSource = dtUnique;
            ddlHierarquizacao.DataTextField = "DSC";
            ddlHierarquizacao.DataValueField = "DSC";
            ddlHierarquizacao.DataBind();

            ddlHierarquizacao.Items.Insert(0, new ListItem("Selecione", ""));
        }
        public void comboIdHierarquizacao(string codLogradouro)
        {
            DataTable dt1 = new HierarquizacaoViariaDAL().ComboIDHierarquizacao(codLogradouro);

            ddlID.DataSource = dt1;
            ddlID.DataTextField = "COD";
            ddlID.DataValueField = "COD";
            ddlID.DataBind();

            ddlID.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnAtualizar_Click(object sender, EventArgs e)
        {
            HierarquizacaoViariaInfo Info = new HierarquizacaoViariaInfo();
            if (Valida())
            {
                Info.Id = ddlID.SelectedValue;
                Info.DscHierarquizacao = ddlHierarquizacao.SelectedItem.Text;

                new HierarquizacaoViariaDAL().Alterar(Info);

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                //ddlID.Enabled = false;
                //ddlHierarquizacao.Enabled = false;
                //btnAtualizar.Visible = true;
            }
        }
        protected void btnVerMapa_Click(object sender, EventArgs e)
        {
            if (txtCodLog.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção', 'Selecione um logradouro para visualizar o mapa', 'warning')", true);
            }
            else
            {
                divMapa.Style["display"] = "block";
                divMapa.Visible = true;
                divEditar.Visible = true;
                btnVerMapa.Visible = false;
                txtNomLog.Enabled = false;
            }
        }
        protected void btnNovaConsulta_Click(object sender, EventArgs e)
        {
            LimparCampos();
            divMapa.Visible = false;
            divEditar.Visible = false;
            txtNomLog.Enabled = true;
            btnVerMapa.Visible = true;
        }
        protected void ddlID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlID.SelectedValue))
            {
                string idSelecionado = ddlID.SelectedValue;

                DataTable dtHierarquizacao = new HierarquizacaoViariaDAL().ObterHierarquizacaoPorID(idSelecionado);

                foreach (DataRow row in dtHierarquizacao.Rows)
                {
                    if (string.IsNullOrEmpty(row["DSC_HIERARQUIZACAO"].ToString().Trim()))
                    {
                        row["DSC_HIERARQUIZACAO"] = "Não Informado".ToUpper();
                    }
                }

                if (dtHierarquizacao != null && dtHierarquizacao.Rows.Count > 0)
                {
                    ddlHierarquizacao.SelectedValue = dtHierarquizacao.Rows[0]["DSC_HIERARQUIZACAO"].ToString();
                }

                comboHierarquizacao();
                btnAtualizar.Focus();
            }
        }
    }
}
