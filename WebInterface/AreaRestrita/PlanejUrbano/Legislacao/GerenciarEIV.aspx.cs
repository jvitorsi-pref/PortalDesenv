using PortalSiga.Model.AreaRestrita.PlanejUrbano;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.WebControls;
using PotalSiga.OracleDAL.AreaRestrita.PlanejUrbano;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.PlanejUrbano.Legislacao
{
    public partial class GerenciarEIV : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "PlanejamentoUrbanoLegislacao;";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                lblTitulo.Text = "Gerenciar EIV's";
                divListar.Visible = true;
                divEditar.Visible = false;
                divResultado.Visible = false;
                divUploadFiles.Visible = false;
                CarregarGrid();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuLegislacao.aspx");
                LimparCampos();
            }
            else if (divEditar.Visible)
            {
                lblTitulo.Text = "Gerenciar EIV's";
                divListar.Visible = true;
                divEditar.Visible = false;
                divResultado.Visible = false;
                divUploadFiles.Visible = false;
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            lblTitulo.Text = "Adicionar nova EIV's";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            btnConfirmaExcluir.Visible = false;
            txtTipo.Text = "adicionar";
        }



        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;

            divListar.Visible = false;
            divEditar.Visible = true;
            divResultado.Visible = true;
            btnConfirmar.Visible = false;

            EivInfo Info = new EivDAL().Selecionar(txtID.Text);
            if (Info.COD_LOGRADOURO != "")
                CarregarBairros(Info.COD_LOGRADOURO);
            txtSetor.Text = Info.COD_SETOR;
            txtQuadra.Text = Info.COD_QUADRA;
            txtLote.Text = Info.COD_LOTE;

            txtNumProcesso.Text = Info.NUM_PROCESSO;
            txtAnoProcesso.Text = Info.NUM_ANO_PROCESSO;
            txtDtaProtocolo.Text = Info.DTA_PROTOCOLO;
            txtDscInteressado.Text = Info.DSC_INTERESSADO;

            txtCodLog.Text = Info.COD_LOGRADOURO;
            txtNomLog.Text = Info.DSC_LOGRADOURO;
            txtNumLog.Text = Info.NUM_LOGRADOURO;
            ddlBairro.SelectedIndex = ddlBairro.Items.IndexOf(ddlBairro.Items.FindByValue(Info.COD_BAIRRO));

            ddlTpoUso.SelectedIndex = ddlTpoUso.Items.IndexOf(ddlTpoUso.Items.FindByText(Info.DSC_USO));
            ddlAtividade.SelectedIndex = ddlAtividade.Items.IndexOf(ddlAtividade.Items.FindByText(Info.DSC_ATIVIDADE));
            ddlTipologia.SelectedIndex = ddlTipologia.Items.IndexOf(ddlTipologia.Items.FindByText(Info.DSC_TIPOLOGIA));
            txtNumAreaLote.Text = Info.NUM_AREA_LOTE;
            txtNumAreaConstruida.Text = Info.NUM_AREA_CONSTRUIDA;
            txtNumVaga.Text = Info.NUM_VAGA;
            txtNumPavimento.Text = Info.NUM_PAVIMENTO;
            txtNumUnidade.Text = Info.NUM_UNIDADE;
            txtParecer.Text = Info.DSC_PARECER;
            txtStatus.Text = Info.DSC_STATUS;
            if (Info.URL_EIV != "")
            {
                string caminho = Info.URL_EIV;
                int indiceEIV = caminho.IndexOf("EIV");
                string NomeArquivoEIV = caminho.Substring(indiceEIV);
                lblCarregadoEIV.Text = "Arquivo " + NomeArquivoEIV + " já foi carregado";
                btnCarregarEIV.Visible = false;
                FileUploadEIV.Visible = false;
            }
            else
            {
                btnCarregarEIV.Visible = true;
                FileUploadEIV.Visible = true;
            }
            if (Info.URL_RIT != "")
            {
                string caminho = Info.URL_RIT;
                int indiceRIT = caminho.IndexOf("RIT");
                string NomeArquivoRIT = caminho.Substring(indiceRIT);
                lblCarregadoRIT.Text = "Arquivo " + NomeArquivoRIT + " já foi carregado";
                btnCarregarRIT.Visible = false;
                FileUploadRIT.Visible = false;
            }
            else
            {
                btnCarregarRIT.Visible = true;
                FileUploadRIT.Visible = true;
            }
            txtClassFiscalSecund.Text = Info.DSC_CLASS_FISCAL_SEC;

            switch (txtTipo.Text)
            {
                case "editar":
                    btnAcao.Text = "Atualizar";
                    lblTitulo.Text = "Atualizar";
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    btnAcao.Visible = false;
                    txtSetor.Enabled = false;
                    txtQuadra.Enabled = false;
                    txtLote.Enabled = false;
                    txtNumProcesso.Enabled = false;
                    txtAnoProcesso.Enabled = false;
                    txtDtaProtocolo.Enabled = false;
                    txtDscInteressado.Enabled = false;
                    txtCodLog.Enabled = false;
                    txtNomLog.Enabled = false;
                    txtNumLog.Enabled = false;
                    ddlBairro.Enabled = false;
                    ddlTpoUso.Enabled = false;
                    ddlAtividade.Enabled = false;
                    ddlTipologia.Enabled = false;
                    txtNumAreaLote.Enabled = false;
                    txtNumAreaConstruida.Enabled = false;
                    txtNumVaga.Enabled = false;
                    txtNumPavimento.Enabled = false;
                    txtNumUnidade.Enabled = false;
                    txtParecer.Enabled = false;
                    txtStatus.Enabled = false;
                    lblCarregadoEIV.Enabled = false;
                    lblCarregadoRIT.Enabled = false;
                    txtClassFiscalSecund.Enabled = false;
                    break;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }



        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            txtSetor.Enabled = false;
            txtQuadra.Enabled = false;
            txtLote.Enabled = false;

            DataTable dt = new ConsultaClassFiscal().RetornaLogradouro(txtSetor.Text, txtQuadra.Text, txtLote.Text);
            if (dt.Rows.Count > 0)
            {
                // Acessa o valor do logradouro da primeira linha
                txtNomLog.Text = dt.Rows[0]["DSC_LOGRADOURO"].ToString();
                txtCodLog.Text = dt.Rows[0]["COD_LOGRADOURO"].ToString();
                CarregarBairros(txtCodLog.Text);

            }
            else
            {
                // Se o DataTable estiver vazio, você pode definir um valor padrão ou deixar o campo vazio
                txtNomLog.Text = "Logradouro não encontrado";
            }
            btnConfirmar.Visible = false;
            divResultado.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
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
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.Items.Clear();

            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;

                string[] logradouroItems = GetCompletionLogradouro(txtNomLog.Text, 10, "contextKey");
                if (!logradouroItems.Any(item => item.Contains(txtNomLog.Text.ToUpper())))
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                    txtNomLog.Text = string.Empty;
                    txtCodLog.Text = string.Empty;
                }
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O nome de logradouro não existe.', 'warning');", true);
                txtNomLog.Text = string.Empty;
                txtCodLog.Text = string.Empty;
            }
        }
        protected void imgBtnInfo_Click(object sender, ImageClickEventArgs e)
        {
            string Mensagem;
            Mensagem = "Caso o endereço, não possua númeração coloque 0.";
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
           "swalPadrao('Informação!', '" + Mensagem + "', 'info')", true);
            descerpag(300);
        }
        protected void btnCarregarEIV_Click(object sender, EventArgs e)
        {
            try
            {
                int IndexExtArq = FileUploadEIV.FileName.LastIndexOf('.');
                string ExtensaoArq = FileUploadEIV.FileName.Substring(IndexExtArq, 4); //TrimStart('.');
                //string baseDirectory = @"C://Files_Siga/planejamento_urbano/eiv/";
                string baseDirectory = @"D:\Sites\SIGA\producao\files-siga\planejamento_urbano\eiv";
                string TypeUseDirectory;
                if (txtUrlArquivos.Text == "Residencial")
                {
                    TypeUseDirectory = "02_EmpreendimentoResidencial/";
                }
                else
                {
                    TypeUseDirectory = "01_EmpreendimentoNaoResidencial";
                }
                string YearDirectory = txtAnoProcesso.Text + "/";
                string ProcessDirectory = "PA_" + txtNumProcesso.Text + "_" + txtAnoProcesso.Text + "/";
                string strNomeArq = "EIV_" + txtNumProcesso.Text + "_" + txtAnoProcesso.Text + ExtensaoArq;
                string savePath = Path.Combine(baseDirectory, TypeUseDirectory, YearDirectory, ProcessDirectory, strNomeArq);
                txtUrlEIV.Text = savePath;

                if (Directory.Exists(baseDirectory))
                {
                    string pathTpoUso = Path.Combine(baseDirectory, TypeUseDirectory);
                    if (!Directory.Exists(pathTpoUso))
                    {
                        Console.WriteLine("O subdiretório de tipo de uso não existe. Criando agora...");
                        Directory.CreateDirectory(pathTpoUso);
                    }

                    string pathYear = Path.Combine(pathTpoUso, YearDirectory);
                    if (!Directory.Exists(pathYear))
                    {
                        Console.WriteLine("O subdiretório de Ano não existe. Criando agora...");
                        Directory.CreateDirectory(pathYear);
                    }

                    string pathProcess = Path.Combine(pathYear, ProcessDirectory);
                    if (!Directory.Exists(pathProcess))
                    {
                        Console.WriteLine("O subdiretório de processo não existe. Criando agora...");
                        Directory.CreateDirectory(pathProcess);
                    }

                    if (!File.Exists(savePath))
                    {
                        FileUploadEIV.SaveAs(savePath);
                        FileUploadEIV.Visible = false;
                        btnCarregarEIV.Visible = false;
                        lblCarregadoEIV.Text = "Arquivo " + strNomeArq + " já foi carregado";

                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Arquivo carregado com sucesso.', 'success')", true);
                    }
                }
            }
            catch(Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'Administrador do sistema informado do erro: " + ex.ToString() + "', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                    , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEIV<br />Erro:" + ex.ToString());
            }
            descerpag(1500);
        }
        protected void btnCarregarRIT_Click(object sender, EventArgs e)
        {
            try
            {
                int IndexExtArq = FileUploadRIT.FileName.LastIndexOf('.');
                string ExtensaoArq = FileUploadRIT.FileName.Substring(IndexExtArq, 4);
                //string baseDirectory = @"C://Files_Siga/planejamento_urbano/eiv/";
                string baseDirectory = @"D:\Sites\SIGA\producao\files-siga\planejamento_urbano\eiv";
                string TypeUseDirectory;
                if (txtUrlArquivos.Text == "Residencial")
                {
                    TypeUseDirectory = "02_EmpreendimentoResidencial/";
                }
                else
                {
                    TypeUseDirectory = "01_EmpreendimentoNaoResidencial";
                }
                string YearDirectory = txtAnoProcesso.Text + "/";
                string ProcessDirectory = "PA_" + txtNumProcesso.Text + "_" + txtAnoProcesso.Text + "/";
                string strNomeArq = "RIT_"+txtNumProcesso.Text+"_"+txtAnoProcesso.Text +ExtensaoArq ;

                string savePath = Path.Combine(baseDirectory, TypeUseDirectory, YearDirectory, ProcessDirectory, strNomeArq);
                txtUrlRIT.Text = savePath;
                if (Directory.Exists(baseDirectory))
                {
                    string pathTpoUso = Path.Combine(baseDirectory, TypeUseDirectory);
                    if (!Directory.Exists(pathTpoUso))
                    {
                        Console.WriteLine("O subdiretório de tipo de uso não existe. Criando agora...");
                        Directory.CreateDirectory(pathTpoUso);
                    }

                    string pathYear = Path.Combine(pathTpoUso, YearDirectory);
                    if (!Directory.Exists(pathYear))
                    {
                        Console.WriteLine("O subdiretório de Ano não existe. Criando agora...");
                        Directory.CreateDirectory(pathYear);
                    }

                    string pathProcess = Path.Combine(pathYear, ProcessDirectory);
                    if (!Directory.Exists(pathProcess))
                    {
                        Console.WriteLine("O subdiretório de processo não existe. Criando agora...");
                        Directory.CreateDirectory(pathProcess);
                    }

                    if (!File.Exists(savePath))
                    {
                        FileUploadRIT.SaveAs(savePath);
                        FileUploadRIT.Visible = false;
                        btnCarregarRIT.Visible = false;
                        lblCarregadoRIT.Text = "Arquivo " + strNomeArq + " já foi carregado";

                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Arquivo carregado com sucesso.', 'success')", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                 "swalPadrao('Erro!', 'Administrador do sistema informado do erro: " + ex.ToString() + "', 'error')", true);

                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                    , "Página: WebInterface.AreaRestrita.PlanejUrbano.GerenciarEIV<br />Erro:" + ex.ToString());
            }
            descerpag(1500);
        }
        protected void ddlTpoUso_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtUrlArquivos.Text = ddlTpoUso.SelectedValue;
            ddlTpoUso.Enabled = false;
            divUploadFiles.Visible = true;
            descerpag(400);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            if (!Valida()) return;
            EivInfo Info = new EivInfo();
            Info.ID = txtID.Text;
            Info.COD_SETOR = txtSetor.Text;
            Info.COD_QUADRA = txtQuadra.Text;
            Info.COD_LOTE = txtLote.Text;
            Info.NUM_PROCESSO = txtNumProcesso.Text;
            Info.NUM_ANO_PROCESSO = txtAnoProcesso.Text;
            Info.DTA_PROTOCOLO = txtDtaProtocolo.Text;
            Info.DSC_INTERESSADO = txtDscInteressado.Text;
            Info.COD_LOGRADOURO = txtCodLog.Text;
            Info.DSC_LOGRADOURO = txtNomLog.Text;
            Info.NUM_LOGRADOURO = txtNumLog.Text;
            Info.COD_BAIRRO = ddlBairro.SelectedValue;
            Info.DSC_USO = ddlTpoUso.SelectedItem.Text;
            Info.DSC_ATIVIDADE = ddlAtividade.SelectedItem.Text;
            Info.DSC_TIPOLOGIA = ddlTipologia.SelectedItem.Text;
            Info.NUM_AREA_LOTE = txtNumAreaLote.Text;
            Info.NUM_AREA_CONSTRUIDA = txtNumAreaConstruida.Text;
            Info.NUM_VAGA = txtNumVaga.Text;
            Info.NUM_PAVIMENTO = txtNumPavimento.Text;
            Info.NUM_UNIDADE = txtNumUnidade.Text;
            Info.DSC_PARECER = txtParecer.Text;
            Info.DSC_STATUS = txtStatus.Text;
            Info.URL_EIV = txtUrlEIV.Text;
            Info.URL_RIT = txtUrlRIT.Text;
            Info.DSC_CLASS_FISCAL_SEC = txtClassFiscalSecund.Text;

            switch (txtTipo.Text)
            {
                case "adicionar":
                    btnAcao.Text = "Adicionar";
                    new EivDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                    break;
                case "editar":
                    btnAcao.Text = "Atualizar";
                    new EivDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                    break;
            }
            CarregarGrid();
            LimparCampos();
            lblTitulo.Text = "Gerenciar EIV's";
            divListar.Visible = true;
            divEditar.Visible = false;
            divResultado.Visible = false;
            divUploadFiles.Visible = false;
            txtNomLog.Enabled = true;
            btnAcao.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            string hdhConfirmacao = txtConfirmacao.Value;
            if (hdhConfirmacao == "Sim")
            {
                Deletar();
            }
            else if (hdhConfirmacao == "Nao")
            {

                NaoDeletou();
            }
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtSetor.Text = string.Empty;
            txtQuadra.Text = string.Empty;
            txtLote.Text = string.Empty;
            txtNumProcesso.Text = string.Empty;
            txtAnoProcesso.Text = string.Empty;
            txtDtaProtocolo.Text = string.Empty;
            txtDscInteressado.Text = string.Empty;
            txtNomLog.Text = string.Empty;
            txtCodLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            ddlBairro.SelectedIndex = -1;
            ddlTpoUso.SelectedIndex = -1;
            ddlAtividade.SelectedIndex = -1;
            ddlTipologia.SelectedIndex = -1;
            txtNumAreaLote.Text = string.Empty;
            txtNumAreaConstruida.Text = string.Empty;
            txtNumVaga.Text = string.Empty;
            txtNumPavimento.Text = string.Empty;
            txtNumUnidade.Text = string.Empty;
            txtParecer.Text = string.Empty;
            txtStatus.Text = string.Empty;
            txtUrlArquivos.Text = string.Empty;
            txtClassFiscalSecund.Text = string.Empty;

            txtSetor.Enabled = true;
            txtQuadra.Enabled = true;
            txtLote.Enabled = true;
            txtNumProcesso.Enabled = true;
            txtAnoProcesso.Enabled = true;
            txtDtaProtocolo.Enabled = true;
            txtDscInteressado.Enabled = true;
            txtNomLog.Enabled = true;
            txtCodLog.Enabled = true;
            txtNumLog.Enabled = true;
            ddlBairro.Enabled = true;
            ddlTpoUso.Enabled = true;
            ddlAtividade.Enabled = true;
            ddlTipologia.Enabled = true;
            txtNumAreaLote.Enabled = true;
            txtNumAreaConstruida.Enabled = true;
            txtNumVaga.Enabled = true;
            txtNumPavimento.Enabled = true;
            txtNumUnidade.Enabled = true;
            txtParecer.Enabled = true;
            txtStatus.Enabled = true;
            txtClassFiscalSecund.Enabled = true;


            btnConfirmar.Visible = true;
            btnCarregarEIV.Visible = true;
            FileUploadEIV.Visible = true;
            lblCarregadoEIV.Text = string.Empty;
            btnCarregarRIT.Visible = true;
            FileUploadRIT.Visible = true;
            lblCarregadoRIT.Text = string.Empty;
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new EivDAL().Listar();

            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        private void CarregarBairros(string codLog)
        {
            DataTable dt1 = new ConsultaBairrosDAL().ComboBairrosRua(codLog);
            ddlBairro.DataSource = dt1;
            ddlBairro.DataBind();
            ddlBairro.Items.Insert(0, new ListItem("Selecione", ""));
        }
        private void Deletar()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new EivDAL().Deletar(txtID.Text);
            lblTitulo.Text = "Gerenciar EIV's";
            divListar.Visible = true;
            divEditar.Visible = false;
            divResultado.Visible = false;
            divUploadFiles.Visible = false;
            btnConfirmar.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'Seu item está seguro :)', 'info');", true);
            lblTitulo.Text = "Gerenciar EIV's";
            divListar.Visible = true;
            divEditar.Visible = false;
            divResultado.Visible = false;
            divUploadFiles.Visible = false;
            btnConfirmar.Visible = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();

            if (txtTipo.Text == "editar")
                if (!validador.ValidaTXT(this, txtID, "A identificação do registro (ID) deve ser informada.")) return false;

            if (!validador.ValidaTXT(this, txtSetor, "O setor fiscal deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtQuadra, "A quadra fiscal deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtLote, "O lote fiscal deve ser informado.")) return false;

            if (!validador.ValidaTXT(this, txtNumProcesso, "O número do processo deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtAnoProcesso, "O ano do processo deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtDtaProtocolo, "A data do protocolo deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtDscInteressado, "O interessado deve ser informado.")) return false;

            if (!validador.ValidaTXT(this, txtNomLog, "O nome do logradouro deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtCodLog, "O nome do logradouro deve ser selecionado pela lista.")) return false;
            if (!validador.ValidaTXT(this, txtNumLog, "O número do logradouro deve ser informado.")) return false;
            if (!validador.ValidaDDL(this, ddlBairro, "O bairro deve ser selecionado.")) return false;

            if (!validador.ValidaDDL(this, ddlTpoUso, "O tipo de uso deve ser selecionado.")) return false;
            if (!validador.ValidaDDL(this, ddlAtividade, "O tipo de atividade deve ser selecionado.")) return false;
            if (!validador.ValidaDDL(this, ddlTipologia, "A tipologia deve ser selecionada.")) return false;
            if (!validador.ValidaTXT(this, txtNumAreaLote, "A área do lote deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumAreaConstruida, "A área contruída deve ser informada.")) return false;
            if (!validador.ValidaTXT(this, txtNumVaga, "O número da vaga deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumPavimento, "O número de pavimento deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtNumUnidade, "O número da unidade deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtParecer, "O parecer técnico deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtStatus, "O status do processo deve ser informado.")) return false;
            if (!validador.ValidaTXT(this, txtUrlEIV, "O Arquivo EIV deve ser inserido.")) return false;
            if (!validador.ValidaTXT(this, txtUrlRIT, "O Arquivo RIT deve ser inserido.")) return false;
            
            return true;
        }
    }
}