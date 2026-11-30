using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Metadados
{
    public partial class MeusMetadadosListar : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "MetadadosEdicao";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divMapa.Visible = false;
                rptTabelaDados1.ItemDataBound += rptTabelaDados1_ItemDataBound;
                Pesquisar();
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
                divMapa.Visible = false;
            }
        }
        private void Pesquisar()
        {
            DataTable dt1 = new MetadadoDAL().ListaMetadadosUsuario(SessaoUsuario.LoginUsuario);
            if (dt1.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt1;
                rptTabelaDados1.DataBind();
                rptTabelaDados1.Visible = true;
            }
            else
            {
                rptTabelaDados1.DataSource = null;
                rptTabelaDados1.DataBind();
                rptTabelaDados1.Visible = false;

                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nenhum metadados de sua responsabilidade foi encontrado.', 'warning')", true);
            }
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;
                string situacao = row["SITUACAO_METADADOS"].ToString();
                HtmlTableRow linha = (HtmlTableRow)e.Item.FindControl("linhaRepeater");

                if (situacao == "Novo")
                    linha.Attributes["style"] = "color: #FF0000;"; // ou background-color
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            string acao = hfAcao1.Value;
            string id = hfIdRegistro1.Value;

            DataTable dt = new MetadadoPagValidaDAL().SelecionaNomePagina(id);
            string pNomPagina = dt.Rows[0]["NOM_PAGINA_VALIDA"].ToString();
            string pAcesso = dt.Rows[0]["IND_ACESSO"].ToString();
            int pId = Convert.ToInt32(dt.Rows[0]["ID"]);
            int pIdMeta = Convert.ToInt32(dt.Rows[0]["ID_METADADO"]);

            if (acao == "editar")
            {
                if(pAcesso == "N")
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Verifique a página de validação antes de preencher o metadados.', 'warning')", true);
                    return;
                }
                Response.Redirect("MeusMetadadosEditar.aspx?pID=" + id);
            }
            else if (acao == "pagvalida")//Página validação
            {
                if (dt.Rows.Count <= 0)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não existe página de validação cadastrada.', 'warning')", true);
                }
                else
                {
                    new MetadadoPagValidaDAL().ConfirmaAcessoPagValida(pId, pIdMeta);
                    txtNomPagina.Text = pNomPagina;
                    divListar.Visible = false;
                    divMapa.Visible = true;
                }
            }
        }
        
    }
}