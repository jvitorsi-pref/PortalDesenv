using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Metadados
{
    public partial class MetadadosListar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                CarregarCombos();

                if (Request.QueryString.Get("pPagTema") != "")
                    ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByValue(Request.QueryString.Get("pPagTema")));
                if (Request.QueryString.Get("pPagCamada") != "")
                    ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByValue(Request.QueryString.Get("pPagCamada")));
                if (Request.QueryString.Get("pPagResponsavel") != "")
                    ddlResponsavel.SelectedIndex = ddlResponsavel.Items.IndexOf(ddlResponsavel.Items.FindByValue(Request.QueryString.Get("pPagResponsavel")));
                if (Request.QueryString.Get("pPagPalavraChave") != "")
                    txtPalavraChave.Text = Request.QueryString.Get("pPagPalavraChave");
                divMapa.Visible = false;
                Pesquisar();
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt1;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt2 = new CamadasDAL().ComboCamada();
            ddlCamada.DataSource = dt2;
            ddlCamada.DataBind();
            ddlCamada.Items.Insert(0, new ListItem("Selecione", "-1"));

            DataTable dt3 = new MetadadoDAL().ComboResponsavel();
            ddlResponsavel.DataSource = dt3;
            ddlResponsavel.DataBind();
            ddlResponsavel.Items.Insert(0, new ListItem("Selecione", "-1"));
        }
        private void Pesquisar()
        {
            string pTema = (ddlTema.SelectedItem.Value == "-1" ? "0" : ddlTema.SelectedItem.Value);
            string pCamada = (ddlCamada.SelectedItem.Value == "-1" ? "0" : ddlCamada.SelectedItem.Value);
            string pResponsavel = (ddlResponsavel.SelectedItem.Text == "Selecione" ? "" : ddlResponsavel.SelectedItem.Text);

            DataTable dt1 = new MetadadoDAL().ListaMetadadoPublicadoEsse(pTema, pCamada, pResponsavel, txtPalavraChave.Text);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;
            if (acao == "ver")
            {
                Response.Redirect("MetadadosVer.aspx?pID=" + id
                    + "&pPagina=Publico"
                    + "&pPagTema=" + ddlTema.SelectedItem.Value
                    + "&pPagCamada=" + ddlCamada.SelectedItem.Value
                    + "&pPagResponsavel=" + ddlResponsavel.SelectedItem.Value
                    + "&pPagPalavraChave=" + txtPalavraChave.Text
                    + "&pPagSituacao=");
            }
            else if (acao == "pagvalida")//Página validação
            {
                DataTable dt = new MetadadoPagValidaDAL().SelecionaNomePagina(id);
                if (dt.Rows.Count <= 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não existe página de validação cadastrada.', 'warning')", true);
                }
                else
                {
                    string pNomPagina = dt.Rows[0]["NOM_PAGINA_VALIDA"].ToString();
                    txtNomPagina.Text = pNomPagina;
                    divListar.Visible = false;
                    divPesquisar.Visible = false;
                    divMapa.Visible = true;
                }
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuMetadados.aspx");
            }
            else if (divMapa.Visible)
            {
                divListar.Visible = true;
                divPesquisar.Visible = true;
                divMapa.Visible = false;
            }
        }
        protected void Combos_TextChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        private void Limpar()
        {
            ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByText("Selecione"));
            ddlCamada.SelectedIndex = ddlCamada.Items.IndexOf(ddlCamada.Items.FindByText("Selecione"));
            ddlResponsavel.SelectedIndex = ddlResponsavel.Items.IndexOf(ddlResponsavel.Items.FindByText("Selecione"));
            txtPalavraChave.Text = string.Empty;
            Pesquisar();
        }
    }
}