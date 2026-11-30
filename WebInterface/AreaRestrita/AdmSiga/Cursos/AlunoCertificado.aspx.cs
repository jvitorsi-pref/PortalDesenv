using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class AlunoCertificado : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PermissaoNecessaria = "AdminSiga";

            BotaoVoltar1.Destino = "~/AreaRestrita/AdmSiga/Cursos/ListarInscritos.aspx?pSituacao="
                + Request.QueryString.Get("pSituacao")
                + "&pCurso=" + Request.QueryString.Get("pCurso");

            if (!IsPostBack)
            {
                lblIDAluno.Text = Request.QueryString.Get("pID");
                lblIDCurso.Text = Request.QueryString.Get("pIDCurso");
                lblIDInscricao.Text = Request.QueryString.Get("pIdInscricao");

                CarregarDados();
                CarregarCertificado();
            }
        }

        private void CarregarDados()
        {
            lblAluno.Text = Request.QueryString.Get("pAluno");
            lblCurso.Text = Request.QueryString.Get("pCurso");

            DataTable dt = new CursoAlunoInscritoDAL().SelecionarSituacaoInscrito(lblIDInscricao.Text);

            if (dt.Rows.Count > 0)
            {
                lblSituacaoAtual.Text = dt.Rows[0]["DSC_SITUACAO"].ToString().Trim();
            }
            else
            {
                lblSituacaoAtual.Text = "";
            }

            if (lblSituacaoAtual.Text.Trim().Equals("Inscrito", StringComparison.OrdinalIgnoreCase))
            {
                ClientScript.RegisterStartupScript(
                    GetType(),
                    "alertRedirect",
                    "swalPadrao('Atenção!', 'Essa página só pode ser utilizada para alunos matriculados ou com situação de ausência/parcial/total.', 'warning');" +
                    "setTimeout(function(){ window.location.href='ListarInscritos.aspx?pSituacao="
                    + Request.QueryString.Get("pSituacao")
                    + "&pCurso=" + Request.QueryString.Get("pCurso")
                    + "'; }, 1500);",
                    true
                );
                return;
            }

            ControlarBotoes();
        }

        private bool SituacaoPermiteCertificado()
        {
            string situacao = lblSituacaoAtual.Text.Trim().ToLower();

            return situacao == "matriculado"
                || situacao == "ausente"
                || situacao == "realizado - parcial"
                || situacao == "realizado - total";
        }

        private void CarregarCertificado()
        {
            DataTable dt = new CursoAlunoInscritoDAL().ListaModulosCertificado(
                lblIDCurso.Text,
                lblIDAluno.Text,
                lblIDInscricao.Text
            );

            rptCertificado.DataSource = dt;
            rptCertificado.DataBind();

            int totalEncontros = dt.Rows.Count;
            int totalPresencas = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["PRESENCA"].ToString() == "S")
                {
                    totalPresencas++;
                }
            }

            lblTotalEncontros.Text = totalEncontros.ToString();
            lblTotalPresencas.Text = totalPresencas.ToString();
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            DataTable dt = new CursoAlunoInscritoDAL().ListaModulosCertificado(
                lblIDCurso.Text,
                lblIDAluno.Text,
                lblIDInscricao.Text
            );

            int total = dt.Rows.Count;
            int presentes = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["PRESENCA"].ToString() == "S")
                {
                    presentes++;
                }
            }

            string novaSituacao = string.Empty;

            if (presentes == total && total > 0)
            {
                novaSituacao = "6";
                lblSituacaoAtual.Text = "Realizado - total";
            }
            else if (presentes > 0)
            {
                novaSituacao = "7";
                lblSituacaoAtual.Text = "Realizado - Parcial";
            }
            else
            {
                novaSituacao = "8";
                lblSituacaoAtual.Text = "Ausente";
            }

            new CursoAlunoInscritoDAL().AlterarSituacaoInscrito(
               lblIDAluno.Text,
               lblIDCurso.Text,
               lblIDInscricao.Text,
               novaSituacao
            );


            CarregarDados();

            ClientScript.RegisterClientScriptBlock(
                GetType(),
                "alert",
                "swalPadrao('Sucesso!', 'Situação do certificado atualizada com sucesso.', 'success')",
                true
            );
        }

        private void ControlarBotoes()
        {
            string situacao = lblSituacaoAtual.Text.Trim();

            if (situacao == "Realizado - total")
            {
                btnSalvar.Visible = false;
                btnEnviarCertificado.Visible = true;
                btnBaixarPdf.Visible = true;
            }
            else
            {
                btnSalvar.Visible = true;
                btnEnviarCertificado.Visible = false;
                btnBaixarPdf.Visible = false;
            }
        }

        protected void btnEnviarCertificado_Click(object sender, EventArgs e)
        {
            if (lblSituacaoAtual.Text.Trim() != "Realizado - total")
            {
                ClientScript.RegisterClientScriptBlock(
                    GetType(),
                    "alert",
                    "swalPadrao('Atenção!', 'O certificado só pode ser enviado para alunos com situação Realizado - Total.', 'warning')",
                    true
                );
                return;
            }

            EnviarEmailConclusao();

            ClientScript.RegisterClientScriptBlock(
                GetType(),
                "alert",
                "swalPadrao('Sucesso!', 'Certificado enviado com sucesso.', 'success')",
                true
            );
        }

        private void EnviarEmailConclusao()
        {
            DataTable dtAluno = new CursoAlunoInscritoDAL().DadosAlunoCurso(
                lblIDAluno.Text,
                lblIDCurso.Text,
                lblIDInscricao.Text
            );

            if (dtAluno.Rows.Count == 0)
                return;

            DataTable dtModulos = new CursoAlunoInscritoDAL().ListaModulosCertificado(
                lblIDCurso.Text,
                lblIDAluno.Text,
                lblIDInscricao.Text
            );

            string nomeAluno = dtAluno.Rows[0]["DSC_NOME"].ToString();
            string emailAluno = dtAluno.Rows[0]["DSC_EMAIL"].ToString();
            string nomeCurso = dtAluno.Rows[0]["NOM_CURSO"].ToString();

            string strHTML = string.Empty;

            strHTML += "<br /><br />Parabéns! Informamos que você concluiu com sucesso o curso <b>" + nomeCurso + "</b>.";
            strHTML += "<br /><br />Segue abaixo o resumo da sua participação:";

            string moduloAtual = string.Empty;

            foreach (DataRow row in dtModulos.Rows)
            {
                string modulo = row["NOM_MODULO"].ToString().Trim();

                string encontro = row["DSC_MODULO"].ToString().Trim()
                   + " - " + row["DATA_CURSO"].ToString().Trim()
                   + " - " + row["HORARIO"].ToString().Trim();

                if (moduloAtual != modulo)
                {
                    moduloAtual = modulo;
                    strHTML += "<br /><br /><b>" + moduloAtual + "</b>";
                }

                strHTML += "<br />- " + encontro;
            }

            strHTML += "<br /><br />Sua situação no curso foi registrada como <b>Realizado - Total</b>.";
            strHTML += "<br /><br />Agradecemos a sua participação e esperamos revê-lo(a) em novos cursos.";
            strHTML += "<br /><br />Caso precise falar conosco, entre em contato pelo e-mail <a href='mailto:ggi@santoandre.sp.gov.br'>ggi@santoandre.sp.gov.br</a>.";

            new EnvioEmail().EnviarEmail_CopiaGgi(
                emailAluno,
                "Conclusão do Curso " + nomeCurso,
                nomeAluno,
                strHTML
            );
        }

        protected void btnBaixarPdf_Click(object sender, EventArgs e)
        {
            if (lblSituacaoAtual.Text.Trim() != "Realizado - total")
            {
                ClientScript.RegisterClientScriptBlock(
                    GetType(),
                    "alert",
                    "swalPadrao('Atenção!', 'O PDF só pode ser gerado para alunos com situação Realizado - Total.', 'warning')",
                    true
                );
                return;
            }

            byte[] pdf = GerarPdfCertificado();

            if (pdf == null)
                return;

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Certificado.pdf");
            Response.BinaryWrite(pdf);
            Response.End();
        }

        private byte[] GerarPdfCertificado()
        {
            DataTable dtAluno = new CursoAlunoInscritoDAL().DadosAlunoCurso(
                lblIDAluno.Text,
                lblIDCurso.Text,
                lblIDInscricao.Text
            );

            if (dtAluno.Rows.Count == 0)
                return null;

            DataTable dtModulos = new CursoAlunoInscritoDAL().ListaModulosCertificado(
                lblIDCurso.Text,
                lblIDAluno.Text,
                lblIDInscricao.Text
            );

            string nomeAluno = dtAluno.Rows[0]["DSC_NOME"].ToString();
            string nomeCurso = dtAluno.Rows[0]["NOM_CURSO"].ToString();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40f, 40f, 50f, 50f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var normal = FontFactory.GetFont(FontFactory.HELVETICA, 11);
                var bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

                // TÍTULO
                Paragraph pTitulo = new Paragraph("CERTIFICADO DE CONCLUSÃO", titulo);
                pTitulo.Alignment = Element.ALIGN_CENTER;
                pTitulo.SpacingAfter = 20;
                doc.Add(pTitulo);

                // DATA
                Paragraph pData = new Paragraph("Santo André, " + DateTime.Now.ToString("dd/MM/yyyy"), normal);
                pData.Alignment = Element.ALIGN_RIGHT;
                pData.SpacingAfter = 20;
                doc.Add(pData);

                // TEXTO
                Paragraph pTexto = new Paragraph();
                pTexto.Add(new Chunk("Certificamos que ", normal));
                pTexto.Add(new Chunk(nomeAluno, bold));
                pTexto.Add(new Chunk(" concluiu com sucesso o curso ", normal));
                pTexto.Add(new Chunk(nomeCurso, bold));
                pTexto.Add(new Chunk(".", normal));
                pTexto.SpacingAfter = 20;
                pTexto.Alignment = Element.ALIGN_JUSTIFIED;
                doc.Add(pTexto);

                // TABELA
                PdfPTable tabela = new PdfPTable(3);
                tabela.WidthPercentage = 100;
                tabela.SetWidths(new float[] { 40, 30, 30 });

                tabela.AddCell("Módulo");
                tabela.AddCell("Data");
                tabela.AddCell("Horário");

                foreach (DataRow row in dtModulos.Rows)
                {
                    tabela.AddCell(row["NOM_MODULO"].ToString());
                    tabela.AddCell(row["DATA_CURSO"].ToString());
                    tabela.AddCell(row["HORARIO"].ToString());
                }

                doc.Add(tabela);

                // RODAPÉ
                Paragraph rodape = new Paragraph("\nSIGA - Sistema de Informações Geográficas Andreense", bold);
                rodape.Alignment = Element.ALIGN_CENTER;
                doc.Add(rodape);

                doc.Close();
                return ms.ToArray();
            }
        }
    }
}