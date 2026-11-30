using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.NovasCamadas;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Camadas
{
    public partial class CamadasListar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                string strTema = Request.QueryString.Get("pTema");
                string[] strSituacoes = { };
                if (!string.IsNullOrEmpty(Request.QueryString.Get("pSituacao")))
                {
                    strSituacoes = Request.QueryString.Get("pSituacao").Split(';');
                }
                
                CarregarCombos();
                foreach (ListItem item in ddlSituacao.Items)
                {
                    item.Selected = strSituacoes.Length > 0 ? strSituacoes.Contains(item.Text) : true;
                }
                if (strTema != "")
                    ddlTema.SelectedIndex = ddlTema.Items.IndexOf(ddlTema.Items.FindByText(strTema));
                Pesquisar();
            }
        }
        private void CarregarCombos()
        {
            DataTable dt1 = new NovasCamadasDAL().ComboSituacao();
            ddlSituacao.DataSource = dt1;
            ddlSituacao.DataBind();

            DataTable dt2 = new TemaDAL().ComboTema();
            ddlTema.DataSource = dt2;
            ddlTema.DataBind();
            ddlTema.Items.Insert(0, new ListItem("Todos", "-1"));
        }
        private void Pesquisar()
        {
            //string pSituacao = ddlSituacao.SelectedItem == null ? "" : ddlSituacao.SelectedItem.Value;
            string pTema = (ddlTema.SelectedItem.Text == "Todos" ? "" : ddlTema.SelectedItem.Value);
            bool itemSelecionado = false;
            DataTable dtAtual = new DataTable();
            DataTable dt1 = new DataTable();

            foreach (ListItem item in ddlSituacao.Items)
            {
                if (item.Selected)
                {
                    itemSelecionado = true;
                    dt1 = new NovasCamadasDAL().Pesquisar(item.Value, pTema);
                    if (dt1.Rows.Count > 0)
                    {
                        dtAtual.Merge(dt1);
                    }
                }
            }

            dtAtual = itemSelecionado ? dtAtual : dt1;
            AplicarID(dtAtual);
            rptTabelaDados1.DataSource = dtAtual;
            rptTabelaDados1.DataBind();
            divGrid.Visible = true;


            if (dtAtual.Rows.Count == 0)
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                divGrid.Visible = false;
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
            }
        }

        private void AplicarID(DataTable dt1)
        {
            txtIds.Text = string.Empty;
            foreach (DataRow dr in dt1.Rows)
            {
                txtIds.Text += string.IsNullOrEmpty(txtIds.Text) ? dr["ID"].ToString() : ";" + dr["ID"].ToString();
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            switch (hfAcao1.Value)
            {
                case ("editar"):
                    Response.Redirect("CamadasEditar.aspx?pTipo=Editar&pSituacao=" + concatenarSituacoes() + "&pID=" + hfIdRegistro1.Value
                        + "&pTema=" + ddlTema.SelectedItem.Text);
                    break;
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CamadasEditar.aspx?pTipo=Adicionar&pSituacao=" + concatenarSituacoes() + "&pID=");
        }
        //protected void ddlSituacao_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    Pesquisar();
        //}

        protected void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
        //protected void ddlTema_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    Pesquisar();
        //}

        protected void btnLimparFiltro_Click(object sender, EventArgs e)
        {
            ddlSituacao.ClearSelection();
            ddlTema.SelectedValue = "-1";
            Pesquisar();
        }
        protected void btnNavegar_Click(object sender, EventArgs e)
        {            
            Response.Redirect("CamadasObserv.aspx?pSituacao=" + concatenarSituacoes() + "&pIDs=" + txtIds.Text);
        }

        protected string concatenarSituacoes()
        {
            string situacoes = "";
            foreach (ListItem item in ddlSituacao.Items)
            {
                if (item.Selected)
                {
                    situacoes += item.Text + ";";
                }
            }

            return situacoes;
        }

    }
}