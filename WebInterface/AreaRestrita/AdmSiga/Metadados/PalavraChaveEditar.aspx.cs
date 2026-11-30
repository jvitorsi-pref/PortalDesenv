using PortalSiga.WebControls;
using System;
using System.Web;
using System.Web.UI;
using PortalSiga.Model.AreaRestrita.Metadados;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using System.Data;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.AdmSiga.Metadados
{
    public partial class PalavraChaveEditar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            txtID.Text = Request.QueryString.Get("pID");
            txtTipo.Text = Request.QueryString.Get("pTipo");

            CarregaCombos();
            PalavraChaveInfo Info = new PalavraChaveInfo();

            if (!IsPostBack)
            {
                switch (txtTipo.Text.ToString())
                {
                    case "Adicionar":
                        btnAcao.Text = "Adicionar";
                        lblTitulo.Text = "Adicionar Palavra Chave";
                        break;
                    case "Atualizar":
                        Info = new PalavraChaveDAL().Selecionar(txtID.Text);
                        txtPalavraChave.Text = Info.PalavraChave;
                        ddlIdentificacao.SelectedIndex = ddlIdentificacao.Items.IndexOf(ddlIdentificacao.Items.FindByValue(Info.Identificacao));
                        ddlTipoPalavra.SelectedIndex = ddlTipoPalavra.Items.IndexOf(ddlTipoPalavra.Items.FindByValue(Info.TipoPalavra));
                        btnAcao.Text = "Atualizar";
                        lblTitulo.Text = "Atualizar Palavra Chave";
                        break;
                    case "Excluir":
                        Info = new PalavraChaveDAL().Selecionar(txtID.Text);
                        txtPalavraChave.Text = Info.PalavraChave;
                        ddlIdentificacao.SelectedIndex = ddlIdentificacao.Items.IndexOf(ddlIdentificacao.Items.FindByValue(Info.Identificacao));
                        ddlTipoPalavra.SelectedIndex = ddlTipoPalavra.Items.IndexOf(ddlTipoPalavra.Items.FindByValue(Info.TipoPalavra));
                        btnAcao.Text = "Excluir";
                        lblTitulo.Text = "Excluir Palavra Chave";
                        break;
                }
            }
        }
        private void CarregaCombos()
        {
            DataTable dt1 = new PalavraChaveDAL().ComboIdentificacao();
            ddlIdentificacao.DataSource = dt1;
            ddlIdentificacao.DataBind();
            ddlIdentificacao.Items.Insert(0, new ListItem("Selecione", ""));

            DataTable dt2 = new PalavraChaveDAL().ComboTipoPalavra();
            ddlTipoPalavra.DataSource = dt2;
            ddlTipoPalavra.DataBind();
            ddlTipoPalavra.Items.Insert(0, new ListItem("Selecione", ""));
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            PalavraChaveInfo Info = new PalavraChaveInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        Info.PalavraChave = txtPalavraChave.Text;
                        Info.Identificacao = ddlIdentificacao.SelectedItem.Value;
                        Info.TipoPalavra = ddlTipoPalavra.SelectedItem.Value;
                        new PalavraChaveDAL().Incluir(Info);
                        Response.Redirect("PalavraChaveListar.aspx");
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        Info.Codigo = txtID.Text;
                        Info.PalavraChave = txtPalavraChave.Text;
                        Info.Identificacao = ddlIdentificacao.SelectedItem.Value;
                        Info.TipoPalavra = ddlTipoPalavra.SelectedItem.Value;
                        new PalavraChaveDAL().Alterar(Info);
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        Response.Redirect("PalavraChaveListar.aspx");
                    }
                    break;
                case "Excluir":
                    new PalavraChaveDAL().Excluir(txtID.Text);
                    Response.Redirect("PalavraChaveListar.aspx");
                    break;
            }
        }
        private bool Valida()
        {
            if (txtPalavraChave.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Palavra chave deve ser informada.', 'warning')", true);
                return false;
            }
            if (ddlIdentificacao.SelectedIndex == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Identificação deve ser informada.', 'warning')", true);
                return false;
            }
            if (ddlTipoPalavra.SelectedIndex == 0)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Tipo palavra chave deve ser informado.', 'warning')", true);
                return false;
            }
            return true;
        }
    }
}