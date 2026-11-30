using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.PlanejUrbano.EADECO
{
    public partial class InserirEadeco : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "InserirEadeco;";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                string Usuario = SessaoUsuario.LoginUsuario;
                Usuario = Usuario.Split('@')[0].ToString();
                CarregarCombos();
                divCadastrar.Visible = true;
                txtDtaCadastro.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtUsrCadastro.Text = Usuario;
                //txtDtaAlteracao.Text = DateTime.Now.ToString("dd/MM/yyyy");
                //txtUsrAlteracao.Text = Nome;

                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(string));
                dt.Columns.Add("SUBCATEGORIA", typeof(string));
                // Armazene o DataTable na ViewState
                ViewState["SubCategoriasTable"] = dt;
                BindGrid();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divCadastrar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuEadeco.aspx");
            }
        }
        protected void btnCarregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (FileUpload.HasFile)
                {
                    string strNomeArq = FileUpload.FileName;
                    txtUrlArq.Text = strNomeArq;
                    string savePath = @"D://Sites/PORTAL/EADECO/" + txtUrlArq.Text;
                    if (!File.Exists(savePath))
                    {
                        FileUpload.SaveAs(savePath);
                        FileUpload.Visible = false;
                        btnCarregar.Text = "Carregar";
                        btnCarregar.Visible = false;
                        lblCarregado.Text = "Arquivo " + strNomeArq + " carregado";

                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Arquivo carregado com sucesso.', 'success')", true);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Aviso!', 'Já existe um arquivo salvo com este nome.', 'warning')", true);
                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Aviso!', 'Selecione um arquivo antes de carregar!', 'warning')", true);
                    descerpag(2000);
                }

            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.PlanejUrbano.InserirEadeco - btnCarregar_Click<br />Erro:" + ex.ToString());
            }
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            try
            {
                EadecoInfo info = new EadecoInfo();
                info.SEQ_ID = txtSeqId.Text;

                info.COD_CATEGORIA = ddlCategoria.SelectedItem.Value;
                info.TITULO = txtTituloEdit.Text;
                info.DESCRICAO = txtDescricaoEdit.Text;
                info.DSC_LOCALIZACAO = txtDscLocalizacao.Text;
                info.COD_LOGRAD = txtCodLogradouro.Text;
                info.NOM_LOGRAD = txtLogradouro.Text;
                info.COD_BAIRRO = ddlBairro.SelectedItem.Value;
                info.NOM_BAIRRO = ddlBairro.SelectedItem.Text == "Selecione" ? "" : ddlBairro.SelectedItem.Text;
                info.NOM_LOTEAMENTO = txtLoteamento.Text;
                info.COD_SETOR = txtSetor.Text;
                info.COD_QUADRA = txtQuadra.Text;
                info.COD_LOTE = txtLote.Text;
                info.NOM_ARQUIVO = txtNomArq.Text;
                info.URL_ARQUIVO = txtUrlArq.Text;
                info.MES_ARQUIVO = txtMesArquivo.Text;
                info.ANO_ARQUIVO = txtAnoArquivo.Text;
                info.NOM_TUBO = txtTubo.Text;
                info.NOM_AUTOR = txtAutor.Text;
                info.NOM_DESENHISTA = txtDesenhista.Text;
                info.COD_MATERIAL = ddlMaterial.SelectedItem.Value;
                info.NOM_MATERIAL = ddlMaterial.SelectedItem.Text;
                info.NOM_CLASSE = txtClasse.Text;
                info.NOM_TIPO = txtTipo.Text;
                info.FLH_REVISAO = txtFlhRev.Text;
                info.DTA_REVISAO = txtDtaRev.Text;
                info.NOM_ESCALA = txtEscala.Text;
                info.IND_EXIBE = ddlExibe.SelectedItem.Value;
                info.OBSERVACAO = txtObservacao.Text;
                info.COD_DESENHO = txtCodDesenho.Text;
                info.USR_CADASTRO = txtUsrCadastro.Text;
                info.DTA_CADASTRO = txtDtaCadastro.Text;
                info.USR_ALTERACAO = null;
                info.DTA_ALTERACAO = null;
                EadecoDAL eadecoDAL = new EadecoDAL();
                int seqId = eadecoDAL.Incluir(info);
                info.SEQ_ID = seqId.ToString();
                txtSeqId.Text = info.SEQ_ID;
                DataTable dt = (DataTable)ViewState["SubCategoriasTable"];
                foreach (DataRow row in dt.Rows)
                {
                    new EadecoDAL().IncluirSubCategoria(txtSeqId.Text, row["ID"].ToString());
                }
                Limpar();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);

            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'O administrador do sistema foi informado do erro!', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                   , "Página: WebInterface.AreaRestrita.PlanejUrbano.InserirEadeco - btnAcao_Click<br />Erro:" + ex.ToString());
            }
        }

        private void CarregarCombos()
        {
            DataTable dt1 = new EadecoDAL().ComboCategoria();
            ddlCategoria.DataSource = dt1;
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt2 = new EadecoDAL().ComboSubCategoria();
            ddlSubcategoria.DataSource = dt2;
            ddlSubcategoria.DataBind();
            ddlSubcategoria.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt3 = new EadecoDAL().ComboMaterial();
            ddlMaterial.DataSource = dt3;
            ddlMaterial.DataBind();
            ddlMaterial.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt5 = new EadecoDAL().ComboExibe();
            ddlExibe.DataSource = dt5;
            ddlExibe.DataBind();
            ddlExibe.Items.Insert(0, new ListItem("Selecione", ""));

            // Carrega lista completa de bairros como fallback (caso usuário não use autocomplete de logradouro)
            DataTable dtBairros = new ConsultaBairrosDAL().ComboBairros();
            ddlBairro.DataSource = dtBairros;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void Limpar()
        {
            ddlCategoria.SelectedIndex = -1;
            ddlSubcategoria.SelectedIndex = -1;
            txtTituloEdit.Text = string.Empty;
            txtDescricaoEdit.Text = string.Empty;
            txtDscLocalizacao.Text = string.Empty;
            txtCodLogradouro.Text = string.Empty;
            txtLogradouro.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            txtLoteamento.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtNomArq.Text = string.Empty;
            txtUrlArq.Text = string.Empty;
            txtMesArquivo.Text = string.Empty;
            txtAnoArquivo.Text = string.Empty;
            txtTubo.Text = string.Empty;
            txtAutor.Text = string.Empty;
            txtDesenhista.Text = string.Empty;
            ddlMaterial.SelectedIndex = -1;
            txtClasse.Text = string.Empty;
            txtTipo.Text = string.Empty;
            txtFlhRev.Text = string.Empty;
            txtDtaRev.Text = string.Empty;
            txtEscala.Text = string.Empty;
            ddlExibe.SelectedIndex = -1;
            txtObservacao.Text = string.Empty;
            txtCodDesenho.Text = string.Empty;

            DataTable dt = (DataTable)ViewState["SubCategoriasTable"];
            if (dt != null)
            {
                dt.Clear(); // Método mais eficiente para limpar todas as linhas de uma DataTable
            }
            ViewState["SubCategoriasTable"] = dt;
            BindGrid();

            FileUpload.Visible = true;
            btnCarregar.Visible = true;
            lblCarregado.Text = "Arquivo não carregado";
        }
        protected void Msg1_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string Mensagem = "Ao incluir ou excluir uma subcategoria, é preciso salvar no final da página.";
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
        }

        public string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
        // Auto-complete Logradouro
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
        protected void txtLogradouro_TextChanged(object sender, EventArgs e)
        {
            if (txtLogradouro.Text.Contains(" - "))
            {
                string nome_log = txtLogradouro.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLogradouro.Text = nome_log.Trim();
                txtLogradouro.Text = conteudoAntes;
            }
            CarregarBairros(txtCodLogradouro.Text);
            descerpag(300);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarBairros(string codLograd)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLograd);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));

        }
        protected void ddlCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Aproveita dados já em ViewState se disponíveis, evitando query extra ao banco
            DataTable dt = ViewState["ComboSubCategoriaCache"] as DataTable;
            if (dt == null)
            {
                dt = new EadecoDAL().ComboSubCategoria();
                ViewState["ComboSubCategoriaCache"] = dt;
            }

            if (ddlCategoria.SelectedItem.Text == "QUADRAS FISCAIS")
            {
                DataView dvFiltrado = new DataView(dt);
                dvFiltrado.RowFilter = "DSC LIKE '%QUADRAS FISCAIS%'";
                ddlSubcategoria.DataSource = dvFiltrado;
            }
            else
            {
                ddlSubcategoria.DataSource = dt;
            }
            ddlSubcategoria.DataBind();
            ddlSubcategoria.Items.Insert(0, new ListItem("Selecione", ""));
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            txtTipoEquip.Text = hfAcao2.Value;
            string id = hfIdRegistro2.Value;

            if (txtTipoEquip.Text == "excluir")
            {
                // Recuperar o DataTable do ViewState
                DataTable dt = (DataTable)ViewState["SubCategoriasTable"];

                // Localiza a linha pelo valor do campo "ID"
                DataRow rowToDelete = dt.AsEnumerable()
                    .FirstOrDefault(r => r["ID"].ToString() == id);

                if (rowToDelete != null)
                {
                    dt.Rows.Remove(rowToDelete);
                    ViewState["SubCategoriasTable"] = dt;
                    BindGrid();
                }
            }
            
        }
        private void BindGrid()
        {
            if (ViewState["SubCategoriasTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["SubCategoriasTable"];
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
                ViewState["SubCategoriasTable"] = dt;
            }
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (ddlSubcategoria.SelectedItem.Value != "")
            {
                DataTable dt;
                if (ViewState["SubCategoriasTable"] == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("ID", typeof(string));
                    dt.Columns.Add("SUBCATEGORIA", typeof(string));
                }
                else
                {
                    dt = (DataTable)ViewState["SubCategoriasTable"];
                }

                bool exists = false;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["ID"].ToString() == ddlSubcategoria.SelectedItem.Value)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {

                    DataRow NewRow = dt.NewRow();
                    NewRow["ID"] = ddlSubcategoria.SelectedItem.Value;
                    NewRow["SUBCATEGORIA"] = ddlSubcategoria.SelectedItem.Text;
                    dt.Rows.Add(NewRow);

                    // Atualizar o ViewState com o novo DataTable
                    ViewState["SubCategoriasTable"] = dt;

                    BindGrid();
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Incluir SubCategoria', 'Essa Subcategoria já está inclusa.', 'info')", true);
                }

            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
    }
}