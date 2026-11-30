using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class ListarAlunosCurso : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                divModDta.Visible = false;
                trLogo.Visible = false;
                trImprimir.Visible = false;
                CarregaCombo();
            }
        }
        private void CarregaCombo()
        {
            DataTable dt = new CursoCadastroDAL().ComboCursosTodos();
            ddlCurso.DataSource = dt;
            ddlCurso.DataBind();
            ddlCurso.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Selecione", ""));
        }
        protected void ddlCurso_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCurso.SelectedItem.Value == "")
            {
                divModDta.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione um curso.', 'warning')", true);
                return;
            }
            else
            {
                divModDta.Visible = true;
                DadosCurso();
                DataTable dt = new CursoCadastroDAL().ListaDatasCursos(ddlCurso.SelectedItem.Value);
                if (dt.Rows.Count > 0)
                {
                    rptTabelaDados1.DataSource = dt;
                    rptTabelaDados1.DataBind();
                    rptTabelaDados1.Visible = true;
                    btnAcao.Visible = true;
                }
                else
                {
                    rptTabelaDados1.Visible = false;
                    btnAcao.Visible = false;
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não existem datas para este curso.', 'warning')", true);
                }
            }
        }
        private void DadosCurso()
        {
            string pCurso = string.Empty;
            CursoCadastroInfo Info = new CursoCadastroInfo();
            Info = new CursoCadastroDAL().Selecionar(ddlCurso.SelectedItem.Value);
            pCurso = "<b>Curso: </b>" + Info.NomeCurso;
            pCurso += "<br /><b>Descrição: </b>" + Info.DscCurso;
            pCurso += "<br /><b>Disponível para inscrição: </b>" + Info.DscDisponivel;
            lblCurso.Text = pCurso;
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            string pMesAntes = string.Empty;
            string pMesDepois = string.Empty;
            foreach (RepeaterItem row in rptTabelaDados1.Items)
            {
                if (row.ItemType == ListItemType.Item || row.ItemType == ListItemType.AlternatingItem)
                {
                    var chk = (CheckBox)row.FindControl("chkRowData");

                    if (chk != null && chk.Checked)
                    {
                        var lblData = (Label)row.FindControl("lblDataAula");
                        string dataTexto = lblData.Text;
                        
                        if (pMesAntes == "")
                        {
                            pMesAntes = dataTexto.Substring(3, 2);
                        }
                        else
                        {
                            pMesDepois = dataTexto.Substring(3, 2);

                            if (pMesAntes != pMesDepois)
                            {
                                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                                "swalPadrao('Atenção!', 'Selecione módulos em meses iguais.', 'warning')", true);
                                return;
                            }
                            pMesAntes = pMesDepois;
                        }
                    }
                }
            }

            DataTable dtCurso = new DataTable();
            dtCurso.Columns.Add("IdCurso",typeof(string));
            dtCurso.Columns.Add("DtaCurso", typeof(string));
            DataRow rwCurso;
            foreach (RepeaterItem row in rptTabelaDados1.Items)
            {
                // Verifica se é item de dados (ignora cabeçalho/rodapé)
                if (row.ItemType == ListItemType.Item || row.ItemType == ListItemType.AlternatingItem)
                {
                    var chk = (CheckBox)row.FindControl("chkRowData");

                    if (chk != null && chk.Checked)
                    {
                        var lblId = (Label)row.FindControl("lblIdCurso");
                        var lblData = (Label)row.FindControl("lblDataAula");
                        
                        rwCurso = dtCurso.NewRow();
                        
                        rwCurso[0] = lblId.Text;
                        rwCurso[1] = lblData.Text;

                        dtCurso.Rows.Add(rwCurso);
                    }
                }
            }

            string pGrid = "";
            if (dtCurso.Rows.Count > 0)
            {
                foreach (DataRow linha in dtCurso.Rows)
                {
                    pGrid += "<table style='width:100%; border-collapse:collapse; margin-bottom:20px; font-family:Arial; font-size:12px;'>";

                    // linha da data
                    pGrid += "<tr>";
                    pGrid += "<td colspan='4' style='border:1px solid #045127; padding:14px 12px; font-weight:bold; text-align:left;'>";
                    pGrid += linha["DtaCurso"].ToString();
                    pGrid += "</td>";
                    pGrid += "</tr>";

                    // cabeçalho verde
                    pGrid += "<tr>";
                    pGrid += "<td style='border:1px solid #045127; padding:14px 12px; font-weight:bold; background-color:#4EA72E; width:25%;'>NOME</td>";
                    pGrid += "<td style='border:1px solid #045127; padding:14px 12px; font-weight:bold; background-color:#4EA72E; width:25%;'>E-MAIL</td>";
                    pGrid += "<td style='border:1px solid #045127; padding:14px 12px; font-weight:bold; background-color:#4EA72E; width:25%;'>ÁREA</td>";
                    pGrid += "<td style='border:1px solid #045127; padding:14px 12px; font-weight:bold; background-color:#4EA72E; width:25%;'>ASSINATURA</td>";
                    pGrid += "</tr>";

                    DataTable dt = new CursosMatriculaDAL().ListaAlunosMatriculadosDta(linha["IdCurso"].ToString());

                    foreach (DataRow r in dt.Rows)
                    {
                        pGrid += "<tr>";
                        pGrid += "<td style='border:1px solid #045127; padding:14px 12px;'>" + r["DSC_NOME"].ToString() + "</td>";
                        pGrid += "<td style='border:1px solid #045127; padding:14px 12px;'>" + r["DSC_EMAIL"].ToString() + "</td>";
                        pGrid += "<td style='border:1px solid #045127; padding:14px 12px;'>" + r["AREA"].ToString() + "</td>";
                        pGrid += "<td style='border:1px solid #045127; padding:14px 12px;'>" + r["ASS"].ToString() + "</td>";
                        pGrid += "</tr>";
                    }

                    pGrid += "</table><br/><br/>";
                }

                lblGrid.Text = pGrid;
                trImprimir.Visible = true;
            }
            else
            {
                lblGrid.Text = "";
                trImprimir.Visible = false;
            }
        }
        protected void btnPDF_Click(object sender, EventArgs e)
        {
            GerarPDF();
        }
        protected void GerarPDF()
        {
            trLogo.Visible = true;
            btnPDF.Visible = false;

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=ListagemAula.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);

            StringWriter stringWriter = new StringWriter();
            HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
            trImprimir.RenderControl(htmlTextWriter);
            string htmlContent = stringWriter.ToString();

            Document Doc = new Document(PageSize.A4, 20f, 20f, 20f, 40f);
            PdfWriter writer = PdfWriter.GetInstance(Doc, Response.OutputStream);
            Doc.Open();

            using (var stringReader = new StringReader(htmlContent))
            {
                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, Doc, stringReader);
            }

            Doc.Close();

            trLogo.Visible = false;
            btnPDF.Visible = true;

            Response.End();
        }
    }
}