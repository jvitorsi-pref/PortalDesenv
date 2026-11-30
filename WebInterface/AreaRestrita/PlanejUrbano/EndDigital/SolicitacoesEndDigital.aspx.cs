using PortalSiga.OracleDAL.AreaRestrita.PlanejUrbano;

using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using System.Collections.Generic;

namespace WebInterface.AreaRestrita.PlanejUrbano.EndDigital
{
    public partial class SolicitacoesEndDigital : PageBase
    {
        // =-Padrão-= //
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TecnologiaEndDigital";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divResposta.Visible = false;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/PlanejUrbano/MenuEndDigital.aspx");
            }
            else
            {
                CarregarGrid();
                LimpaCampos();
                divListar.Visible = true;
                divResposta.Visible = false;
            }
        }
        public void descerpag(int n)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimpaCampos()
        {
            txtID.Text = string.Empty;
            lblID.Text = string.Empty;
            lblDe.Text = string.Empty;
            lblEmailDe.Text = string.Empty;
            lblTelefoneDe.Text = string.Empty;
            lblDtaDe.Text = string.Empty;
            lblAssunto.Text = string.Empty;
            lblRegiao.Text = string.Empty;
            lblMsgDe.Text = string.Empty;
            txtResposta.Text = string.Empty;
            hfIdResposta.Value = string.Empty;
            txtObservacoes.Text = string.Empty;

            // Limpar a grid Anexo
            rptTabelaDados3.DataSource = null;
            rptTabelaDados3.DataBind();

            // Limpar a grid Observação
            rptTabelaDados4.DataSource = null;
            rptTabelaDados4.DataBind();
        }

        // =-Email-= //
        protected void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            List<Attachment> anexosParaEnviar = new List<Attachment>();
            try
            {
                DataTable dtAnexoEnviar = new EnderecoDigitalDAL().SelecionarAnexo(txtID.Text);
                if (dtAnexoEnviar.Rows != null && dtAnexoEnviar.Rows.Count > 0)
                {
                    foreach (DataRow linha in dtAnexoEnviar.Rows)
                    {
                        string nomeArquivo = linha["DSC_LINK_ARQUIVO"].ToString();

                        if (!string.IsNullOrWhiteSpace(nomeArquivo))
                        {
                            string caminhoArquivo = $@"D:\SITES\PORTAL\ARQUIVOS\CONTATO\END_DIGITAL\{txtID.Text}\{HttpUtility.HtmlDecode(nomeArquivo)}";

                            if (File.Exists(caminhoArquivo))
                            {
                                Attachment anexo = new Attachment(caminhoArquivo);
                                anexosParaEnviar.Add(anexo);
                            }
                            else
                            {
                                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                    "Swal.fire('Atenção!', 'Algum arquivo não foi encontrado.', 'warning')", true);
                                return;
                            }

                        }
                    }
                }
                new EnvioEmail().EnviarEmail_EndDigital(lblEmail.Text, "Dúvida - Endereço Digital de Santo André", lblDscEmail.Text, anexosParaEnviar);
                lblDscEmail.Text = string.Empty;
                new EnderecoDigitalDAL().AlterarDtaEnvioEmail(txtID.Text);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'E-mail enviado com sucesso.', 'success')", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return;
            }
            finally
            {
                // Fecha anexos abertos para liberar recursos
                foreach (var a in anexosParaEnviar)
                    a.Dispose();

                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void MontarEmail(DataTable dt)
        {
            string strHTML = string.Empty;
            string strMes = string.Empty;
            string strData = string.Empty;
            strMes = WebUtil.MontaMesExtenso(Convert.ToInt16(DateTime.Today.ToString("MM")));
            strData = DateTime.Today.ToString("dd") + " de " + strMes + " de " + DateTime.Today.ToString("yyyy");

            strHTML = "<table class='tabela' id='Table1' cellspacing='1' cellpadding='1' align='center' border='0' width='90%'>";
            strHTML += "<tr><td><img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/imgPSA.png' /></td></tr>";

            strHTML += "<tr><td align='right'><br /><b style='font-size:small;'>Santo André, " + strData + "</b></td></tr>";

            strHTML += "<tr><td align='left'>";
            strHTML += "<br /><br /><b>Assunto: </b>" + dt.Rows[0]["DSC_ASSUNTO"].ToString();
            strHTML += "<br /><b>Mensagem:</b> " + dt.Rows[0]["DSC_SOLICITACAO"].ToString();

            strHTML += "<br /><br />Prezado(a) " + dt.Rows[0]["NOM_SOLICITANTE"].ToString();
            strHTML += "<br />Recebemos sua dúvida na data: " + dt.Rows[0]["DTA_SOLICITACAO"].ToString();

            strHTML += "<br />" + txtResposta.Text;

            strHTML += "<br /><br /><br /><br />Atenciosamente,";
            strHTML += "<br /><br /><span style='color:blue'><b>Equipe Endereço Digital</b></span>";
            strHTML += "<br />Gerência de Geoinformação";
            strHTML += "<br />Secretaria de Inovação e Tecnologia";
            strHTML += "<br /><b>Prefeitura Municipal de Santo André</b>";

            strHTML += "</td></tr><tr><td align='center'>";
            strHTML += "<br /><br /><b style='font-size:small; color: Red;'>*** Favor não responder esse e-mail. ***</b></td></tr></table>";

            strHTML += "";

            lblDscEmail.Text = strHTML;
        }


        // =-Edição-= //
        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            DataTable dtResposta = new EnderecoDigitalDAL().SelecionarResposta(txtID.Text);
            string tpoOperacao = "";
            string respostaAnterior; 
            
            // Monta os demais parâmetros para o DAL
            string usuarioResposta = SessaoUsuario.LoginUsuario;

            if (!string.IsNullOrWhiteSpace(txtResposta.Text))
            {
                string respostaAtual = txtResposta.Text.Trim();
                if(dtResposta == null || dtResposta.Rows.Count == 0)
                {
                    respostaAnterior = "";
                    // Atualiza na mesma tabela
                    new EnderecoDigitalDAL().InserirResposta(txtID.Text, txtResposta.Text, usuarioResposta);
                    tpoOperacao = "adicionada";
                }
                else
                {
                    respostaAnterior = dtResposta.Rows[0]["DSC_RESPOSTA"].ToString();
                    // Verifica se mudou
                    if (respostaAtual != respostaAnterior)
                    {
                        // Atualiza na mesma tabela
                        new EnderecoDigitalDAL().AlterarResposta(txtID.Text, txtResposta.Text, usuarioResposta);
                        tpoOperacao = "alterada";
                    }
                }

                

                if (!string.IsNullOrEmpty(tpoOperacao))
                {
                    // Recarrega a resposta para atualizar os labels
                    DataTable dtAtualizada = new EnderecoDigitalDAL().SelecionarResposta(txtID.Text);
                    if (dtAtualizada != null && dtAtualizada.Rows.Count > 0)
                    {
                        lblDtaResposta.Text = dtAtualizada.Rows[0]["DTA_RESPOSTA"].ToString();
                        lblUsuarioResposta.Text = dtAtualizada.Rows[0]["DSC_USR_RESPOSTA"].ToString();
                    }

                    // Exibe a mensagem de sucesso
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        $"swalPadrao('Sucesso!', 'Resposta {tpoOperacao} com sucesso.', 'success');",true);
                    descerpag(600);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Digite a resposta.', 'warning');", true);
                descerpag(600);
                return;
            }
        }
        protected void Msg1_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', 'Está é a mensagem que o solicitante irá receber.', 'info')", true);
            descerpag(550);
        }
        protected void Msg2_Click(object sender, ImageClickEventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Informação!', 'Está observação é sobre o andamento da resposta e informações convenientes sobre a resposta ao solicitante', 'info')", true);
            descerpag(1500);
        }


        // =-Tabela Principal-= //
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            txtTipo.Text = hfAcao1.Value;
            txtID.Text = hfIdRegistro1.Value;
            DataTable dt = new EnderecoDigitalDAL().Selecionar(txtID.Text);
            DataTable dt2 = new EnderecoDigitalDAL().SelecionarResposta(txtID.Text);
            PesquisarRespostas(txtID.Text);

            switch (txtTipo.Text)
            {
                case "editar":
                    CarregarEdição(dt, dt2);
                    break;

                case "enviar-email":
                    lblEmail.Text = dt.Rows[0]["DSC_EMAIL"].ToString();
                    PesquisarAnexosEmail(txtID.Text);

                    if (dt2 != null && dt2.Rows.Count > 0)
                    {
                        string emailEnviado = dt2.Rows[0]["DTA_ENVIO_EMAIL"].ToString();

                        if (!string.IsNullOrEmpty(emailEnviado))
                        {
                            btnEnviarEmail.Enabled = false;
                            btnEnviarEmail.Style["background-color"] = "#a0a0a0";
                            btnEnviarEmail.Style["border-color"] = "#a0a0a0";
                        }
                        else
                        {
                            btnEnviarEmail.Enabled = true;
                            btnEnviarEmail.Style["background-color"] = "#48a638";
                            btnEnviarEmail.Style["border-color"] = "#48a638";
                        }
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Nenhuma resposta cadastrada.', 'warning')", true);
                        return;
                    }
                    MontarEmail(dt);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowPopup", "showPopup();", true);
                    break;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        private void CarregarGrid()
        {
            DataTable dt = new EnderecoDigitalDAL().Listar();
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
        private void CarregarEdição(DataTable dt, DataTable dt2)
        {
            string anexo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();

            if(!string.IsNullOrEmpty(anexo))
            {
                linkArquivo.Visible = true;
            }
            else
            {
                linkArquivo.Visible = false;
            }

            divListar.Visible = false;
            divResposta.Visible = true;
            if (dt2 != null && dt2.Rows.Count > 0)
            {
                string emailEnviado = dt2.Rows[0]["DTA_ENVIO_EMAIL"]?.ToString();

                if (!string.IsNullOrEmpty(emailEnviado))
                {
                    btnSalvar.Enabled = false;
                    btnSalvar.Style["background-color"] = "#a0a0a0";
                    btnSalvar.Style["border-color"] = "#a0a0a0";
                    btnPreResposta.Enabled = false;
                    btnPreResposta.Style["background-color"] = "#a0a0a0";
                    btnPreResposta.Style["border-color"] = "#a0a0a0";
                    AnexoUpload.Enabled = false;
                    btnIncluirAnexo.Enabled = false;
                    btnIncluirAnexo.Style["background-color"] = "#a0a0a0";
                    btnIncluirAnexo.Style["border-color"] = "#a0a0a0";
                    txtObservacoes.Enabled = false;
                    FileUpload.Enabled = false;
                    btnIncluir.Enabled = false;
                    btnIncluir.Style["background-color"] = "#a0a0a0";
                    btnIncluir.Style["border-color"] = "#a0a0a0";
                }
                else
                {
                    btnSalvar.Enabled = true;
                    btnSalvar.Style["background-color"] = "#48a638";
                    btnSalvar.Style["border-color"] = "#48a638";
                    btnPreResposta.Enabled = true;
                    btnPreResposta.Style["background-color"] = "#48a638";
                    btnPreResposta.Style["border-color"] = "#48a638";
                    AnexoUpload.Enabled = true;
                    btnIncluirAnexo.Enabled = true;
                    btnIncluirAnexo.Style["background-color"] = "#48a638";
                    btnIncluirAnexo.Style["border-color"] = "#48a638";
                    txtObservacoes.Enabled = true;
                    FileUpload.Enabled = true;
                    btnIncluir.Enabled = true;
                    btnIncluir.Style["background-color"] = "#48a638";
                    btnIncluir.Style["border-color"] = "#48a638";
                }
            }
            if (dt.Rows.Count > 0)
            {
                lblID.Text = txtID.Text;
                lblDe.Text = dt.Rows[0]["NOM_SOLICITANTE"].ToString();
                lblEmailDe.Text = dt.Rows[0]["DSC_EMAIL"].ToString();
                lblTelefoneDe.Text = dt.Rows[0]["NUM_TELEFONE"].ToString();
                lblDtaDe.Text = dt.Rows[0]["DTA_SOLICITACAO"].ToString();
                lblAssunto.Text = dt.Rows[0]["DSC_ASSUNTO"].ToString();
                lblRegiao.Text = dt.Rows[0]["DSC_COMUNIDADE"].ToString();
                lblMsgDe.Text = dt.Rows[0]["DSC_SOLICITACAO"].ToString();
                PesquisarObservacoes(txtID.Text);
                if (hfIdResposta.Value != "")
                {
                    PesquisarAnexos(txtID.Text);
                }
                btnIncluir.Text = "Incluir";
                txtIdObs.Text = string.Empty;
            }
        }


        // =-Respostas-= //
        private void PesquisarRespostas(string IdContato)
        {
            DataTable dt2 = new EnderecoDigitalDAL().SelecionarResposta(IdContato);
            //ID_CONTATO_END_DIGITAL
            if (dt2 != null)
            {
                hfIdResposta.Value = dt2.Rows[0]["ID"].ToString();
                txtResposta.Text = dt2.Rows[0]["DSC_RESPOSTA"].ToString();
                lblDtaResposta.Text = dt2.Rows[0]["DTA_RESPOSTA"].ToString();
                lblUsuarioResposta.Text = dt2.Rows[0]["DSC_USR_RESPOSTA"].ToString();

                if (string.IsNullOrEmpty(dt2.Rows[0]["DTA_ENVIO_EMAIL"].ToString()))
                    lblDtaEnvioEmail.Text = "Não ocorreu envio de e-mail";
                else
                    lblDtaEnvioEmail.Text = dt2.Rows[0]["DTA_ENVIO_EMAIL"].ToString();
               
            }
            else
            {
                lblDtaResposta.Text = "Não ocorreu atualização.";
                lblUsuarioResposta.Text = "Não ocorreu atualização.";
                lblDtaEnvioEmail.Text = "Não ocorreu envio de e-mail.";
            }
            PesquisarAnexos(IdContato);
            PesquisarObservacoes(IdContato);
        }

        // =-Pré Respostas-= //
        protected void PesquisarPreRespostas()
        {
            DataTable dtPreResposta = new PreRespostasDAL().ListarPreRespostas("END_DIGITAL");

            if (dtPreResposta != null && dtPreResposta.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dtPreResposta;
                rptTabelaDados2.DataBind();
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnPreResposta_Click(object sender, EventArgs e)
        {
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            string acao = hfAcao2.Value;
            string id = hfIdRegistro2.Value;
            txtTituloPreResposta.Enabled = true;
            txtPreResposta.Enabled = true;
            btnAdicionarResp.Visible = true;
            btnConfirmar.Visible = false;
            DataTable dt = new PreRespostasDAL().SelecionarPreRespostas(id);

            switch (acao)
            {
                case "editar":
                    if (dt.Rows.Count > 0)
                    {
                        txtTituloPreResposta.Text = dt.Rows[0]["DSC_TITULO"].ToString();
                        txtPreResposta.Text = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();

                        txtTituloPreResposta.ReadOnly = false;
                        txtPreResposta.ReadOnly = false;

                        btnAdicionarResp.Visible = true;
                        btnAdicionarResp.Text = "Salvar";

                        ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta", "abrirResposta();", true);
                    }
                    break;

                case "select":
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string pre = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();
                        txtResposta.Text += pre;

                        ScriptManager.RegisterStartupScript(this, GetType(), "closeModal", "closeModalPreResposta();", true);
                    }
                    break;

                case "excluir":
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                       "swalPadrao('Atenção!', 'Verifique os Dados Antes de Prosseguir', 'warning')", true);
                    txtTituloPreResposta.Text = dt.Rows[0]["DSC_TITULO"].ToString();
                    txtPreResposta.Text = dt.Rows[0]["DSC_PRE_RESPOSTA"].ToString();
                    txtTituloPreResposta.Enabled = false;
                    txtPreResposta.Enabled = false;
                    btnAdicionarResp.Visible = false;
                    btnConfirmar.Visible = true;

                    ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta", "abrirResposta();", true);
                    break;
            }
        }
        protected void btnAddPreResposta_Click(object sender, EventArgs e)
        {
            txtTituloPreResposta.Text = "";
            txtPreResposta.Text = "";
            txtTituloPreResposta.ReadOnly = false;
            txtPreResposta.ReadOnly = false;
            btnAdicionarResp.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "abrirResposta()", "abrirResposta();", true);
        }
        protected void btnAdicionarResp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTituloPreResposta.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Erro!', 'O título da resposta deve ser informado.', 'error')", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPreResposta.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "Swal.fire('Erro!', 'O conteúdo da resposta deve ser informado.', 'error')", true);
                return;
            }

            if (hfAcao2.Value == "editar")
            {
                new PreRespostasDAL().AlterarPreRespostas(hfIdRegistro2.Value, txtTituloPreResposta.Text, txtPreResposta.Text);
                hfAcao2.Value = "";
            }
            else
            {
                new PreRespostasDAL().InserirPreRespostas("END_DIGITAL", txtTituloPreResposta.Text, txtPreResposta.Text);
            }

            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                           "Swal.fire('Sucesso!', 'Resposta salva.', 'success')", true);

            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);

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
        private void Deletar()
        {
            string id = hfIdRegistro2.Value;
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Sucesso!', 'Exclusão Efetuada com sucesso', 'success')", true);
            new PreRespostasDAL().DeletarPreRespostas(id);
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }
        private void NaoDeletou()
        {
            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            "swalPadrao('Cancelado', 'O seu item está seguro :)', 'info');", true);
            PesquisarPreRespostas();
            ScriptManager.RegisterStartupScript(this, GetType(), "openModalPreResposta", "openModalPreResposta();", true);
        }


        // =-Anexos-= //
        protected void btnLinkArquivo_Click(object sender, EventArgs e)
        {
            DataTable dt = new EnderecoDigitalDAL().Selecionar(txtID.Text);

            string nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();
            string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/end_digital/{txtID.Text}/" + nomeArquivo;

            using(var webClient = new System.Net.WebClient())
                    {
                byte[] fileData = webClient.DownloadData(fileUrl);

                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", $"attachment; filename={nomeArquivo}");
                Response.BinaryWrite(fileData);
                Response.End();
            }
        }
        private void PesquisarAnexos(string IdContato)
        {
            DataTable dt = new EnderecoDigitalDAL().SelecionarAnexo(IdContato);
            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados3.DataSource = dt;
                rptTabelaDados3.DataBind();
            }
            else
            {
                rptTabelaDados3.DataSource = null;
                rptTabelaDados3.DataBind();
            }
        }
        private void PesquisarAnexosEmail(string IdContato)
        {
            DataTable dt = new EnderecoDigitalDAL().SelecionarAnexo(IdContato);
            if (dt != null && dt.Rows.Count > 0)
            {
                rpArquivos.DataSource = dt;
                rpArquivos.DataBind();
            }
            else
            {
                rpArquivos.DataSource = null;
                rpArquivos.DataBind();
            }
            pnlAnexos.Visible = dt != null && dt.Rows.Count > 0;
        }
        protected void btnTabelaDados3_Click(object sender, EventArgs e)
        {
            string acao = hfAcao3.Value;
            string id = hfIdRegistro3.Value;
            string nomeArquivo =  String.Empty;

            DataTable dt = new EnderecoDigitalDAL().SelecionarAnexo(txtID.Text);

            switch (acao)
            {
                case "excluir":
                    nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();
                    string savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//{txtID.Text}";
                    string fullPath = Path.Combine(savePath, nomeArquivo);

                    new EnderecoDigitalDAL().DeletarAnexo(id);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Anexo deletado.', 'success')", true);
                    }
                    PesquisarAnexos(txtID.Text);
                    descerpag(3000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;

                case "ver":
                    nomeArquivo = dt.Rows[0]["DSC_LINK_ARQUIVO"].ToString();
                    string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/end_digital/{txtID.Text}/" + nomeArquivo;

                    using (var webClient = new System.Net.WebClient())
                    {
                        byte[] fileData = webClient.DownloadData(fileUrl);

                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", $"attachment; filename={nomeArquivo}");
                        Response.BinaryWrite(fileData);
                        Response.End();
                    }
                    descerpag(3000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    break;
            }
        }
        protected void CriarCaminhoPasta()
        {
            string basePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//";
            string pastaID = Path.Combine(basePath, txtID.Text);
            if (!Directory.Exists(pastaID))
            {
                Directory.CreateDirectory(pastaID);
            }
        }
        protected void btnIncluirAnexo_Click(object sender, EventArgs e)
        {
            if (AnexoUpload.HasFile)
            {
                try
                {
                    CriarCaminhoPasta();
                    string fileExtension = Path.GetExtension(AnexoUpload.FileName).ToLower();
                    string fileName = txtID.Text + "_ANEXO_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + fileExtension;

                    // Caminho de produção
                    string savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//{txtID.Text}";
                    string fullFilePath = Path.Combine(savePath, fileName);

                    new EnderecoDigitalDAL().InserirAnexo(txtID.Text, fileName);

                    AnexoUpload.SaveAs(fullFilePath);

                    PesquisarAnexos(txtID.Text);
                    descerpag(3000);
                    ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Anexo inserido.', 'success')", true);
                    return;
                }
                catch (UnauthorizedAccessException ex)
                {
                    descerpag(3000);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível salvar o arquivo. Erro: " + ex + "', 'erro')", true);
                }

            }
            else
            {
                descerpag(3000);
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Aviso!', 'Nenhum arquivo foi selecionado.', 'warning')", true);
            }
        }


        // =-Observações-= //
        private void PesquisarObservacoes(string IdContato)
        {
            DataTable dt = new EnderecoDigitalDAL().SelecionarObservacao(IdContato);
            if (dt != null && dt.Rows.Count > 0)
            {
                rptTabelaDados4.DataSource = dt;
                rptTabelaDados4.DataBind();
            }
            else
            {
                rptTabelaDados4.DataSource = null;
                rptTabelaDados4.DataBind();
            }
        }
        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtObservacoes.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'O campo de observação deve ser preenchido.', 'warning')", true);
                txtObservacoes.Focus();
                return;
            }

            // Verifica se é alteração ou inserção
            bool isAlteracao = !string.IsNullOrWhiteSpace(txtIdObs.Text);
            string nomeArquivo = null;

            if (FileUpload.HasFile)
            {
                try
                {
                    CriarCaminhoPasta();
                    string extensao = Path.GetExtension(FileUpload.FileName).ToLower();
                    nomeArquivo = $"{txtID.Text}_OBS_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}{extensao}";

                    string caminho = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//{txtID.Text}//{nomeArquivo}";
                    FileUpload.SaveAs(caminho);
                }
                catch (UnauthorizedAccessException)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Não foi possível salvar o arquivo.', 'error')", true);
                    return;
                }
            }

            EnderecoDigitalDAL EnderecoDal = new EnderecoDigitalDAL();

            if (isAlteracao)
                EnderecoDal.AlterarObservacao(txtIdObs.Text, txtObservacoes.Text, nomeArquivo);
            else
                EnderecoDal.InserirObservacao(txtID.Text, txtObservacoes.Text, nomeArquivo);
            
            PesquisarObservacoes(txtID.Text);
            txtIdObs.Text = string.Empty;
            txtObservacoes.Text = string.Empty;
            btnIncluir.Text = "Incluir";

            txtObservacoes.Focus();
            PesquisarObservacoes(txtID.Text);
            descerpag(5000);
        }
        protected void btnTabelaDados4_Click(object sender, EventArgs e)
        {
            string acao = hfAcao4.Value;
            string id = hfIdRegistro4.Value;
            txtIdObs.Text = id;
            string nomeArquivo = String.Empty;
            DataTable dt = new EnderecoDigitalDAL().SelecionarObservacao(txtID.Text);

            // Encontra a linha com o ID da observação selecionada
            DataRow selectedRow = dt.AsEnumerable().FirstOrDefault(r => r["ID"].ToString() == id) ?? dt.Rows[0];

            switch (acao)
            {
                case "editar":
                    btnIncluir.Text = "Alterar";
                    txtIdObs.Text = selectedRow["ID"].ToString();
                    txtObservacoes.Text = selectedRow["DSC_OBSERVACAO"].ToString();
                    txtObservacoes.Focus();
                    descerpag(5000);
                    break;

                case "excluir":
                    nomeArquivo = selectedRow["DSC_LINK_ARQUIVO"].ToString();
                    string savePath = $"D://SITES//PORTAL//ARQUIVOS//CONTATO//END_DIGITAL//{txtID.Text}//";
                    string fullPath = Path.Combine(savePath, nomeArquivo);
                    
                    new EnderecoDigitalDAL().DeletarObservacao(id);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                    PesquisarObservacoes(txtID.Text);
                    descerpag(5000);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Observação deletada.', 'success')", true);
                    break;

                case "ver":
                    nomeArquivo = selectedRow["DSC_LINK_ARQUIVO"].ToString();
                    string fileUrl = $"https://siga.santoandre.sp.gov.br/arquivos/contato/end_digital/{txtID.Text}/" + nomeArquivo;

                    using (var webClient = new System.Net.WebClient())
                    {
                        byte[] fileData = webClient.DownloadData(fileUrl);

                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AddHeader("Content-Disposition", $"attachment; filename={nomeArquivo}");
                        Response.BinaryWrite(fileData);
                        Response.End();
                    }
                    descerpag(5000);
                    break;
            }      
        }
    }
}