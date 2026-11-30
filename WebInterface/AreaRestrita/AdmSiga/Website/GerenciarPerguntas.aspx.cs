using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using System;
using System.Data;
using System.Web;
using PortalSiga.Model.AreaRestrita.Website;
using System.Net;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarPerguntas : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            CKEditor1.BasePath = "/ckeditor/";
            CKEditor1.CustomConfig = ResolveUrl("~/ckeditor/config.js?v=1");
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
                LimparCampos();
                Pesquisar();
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/AdmSiga/MenuWebsiteGerenciar.aspx");
            }
            else if (divEditar.Visible)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
            }
        }
        // Listar //
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTitulo.Enabled = true;
            ddlDisponivel.Enabled = true;
            CKEditor1.Enabled = true;
            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Pergunta";
            LimparCampos();
        }
        private void Pesquisar()
        {
            DataTable dt = new PerguntasDAL().Listar();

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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;

            PerguntasInfo Info = new PerguntasInfo();
            string pHTML = string.Empty;

            if (acao == "editar")
            {
                txtTitulo.Enabled = true;
                ddlDisponivel.Enabled = true;
                CKEditor1.Enabled = true;

                Info = new PerguntasDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));

                pHTML = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + Info.Url;
                Converter(pHTML);
                lblUrl.Text = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + Info.Url;

                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Pergunta";
                txtTipo.Text = "Atualizar";
            }
            else if (acao == "excluir")
            {
                txtTitulo.Enabled = false;
                ddlDisponivel.Enabled = false;
                CKEditor1.Enabled = false;

                Info = new PerguntasDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));

                pHTML = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + Info.Url;
                Converter(pHTML);
                lblUrl.Text = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + Info.Url;

                btnAcao.Text = "Excluir";
                lblTitulo.Text = "Excluir Pergunta";
                txtTipo.Text = "Excluir";
            }
        }
        protected void rptTabelaDados1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                string status = DataBinder.Eval(e.Item.DataItem, "IND_DESTAQUE").ToString();

                Image imgStatus = (Image)e.Item.FindControl("imgStatus");

                // Define a imagem e a dica de texto com base no valor de "status"
                if (status == "SIM")
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Aprovado.png";
                    imgStatus.ToolTip = "Sim";
                }
                else
                {
                    imgStatus.ImageUrl = "~/Includes/Icones/ico_Reprovado.png";
                    imgStatus.ToolTip = "Não";
                }
            }
        }
        // Adicionar-Editar-Excluir //
        private void Converter(string pHTML)
        {
            using (WebClient client = new WebClient())
            {
                string strhtml = client.DownloadString(pHTML);
                CKEditor1.Text = strhtml;
            }
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtTitulo, "O título deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlDisponivel, "A disponibilidade deve ser selecionada")) return false;
            if (!validador.ValidaTXT(this, CKEditor1, "Não há procedimento descrito")) return false;

            return true;
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            PerguntasInfo Info = new PerguntasInfo();
            switch (txtTipo.Text)
            {
                case "Adicionar":
                    if (Valida())
                    {
                        if (Carregar())
                        {
                            Info.Codigo = txtID.Text;
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.Titulo = txtTitulo.Text;
                            Info.Url = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                            new PerguntasDAL().Incluir(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Inclusão efetuada com sucesso', 'success')", true);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                        }
                    }
                    break;
                case "Atualizar":
                    if (Valida())
                    {
                        if (Carregar())
                        {
                            Info.Codigo = txtID.Text;
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.Titulo = txtTitulo.Text;
                            Info.Url = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                            new PerguntasDAL().Alterar(Info);
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                        }
                    }
                    break;
                case "Excluir":
                    if (File.Exists(lblUrl.Text))
                    {
                        File.Delete(lblUrl.Text);
                    }
                    new PerguntasDAL().Excluir(txtID.Text);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);
                    divListar.Visible = true;
                    divEditar.Visible = false;
                    Pesquisar();
                    break;
            }
        }
        protected bool Carregar()
        {
            try
            {
                string strNomeArq = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".html";
                string caminho = "D://SITES//PORTAL//ARQUIVOS//PERGUNTAS//" + strNomeArq;
                string pHTML = string.Empty;

                if (lblUrl.Text != "")
                {
                    pHTML = CKEditor1.Text.ToString();
                    pHTML = "<html><body>" + pHTML + "</body></html>";

                    using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                    {
                        Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                        fs.Write(info, 0, info.Length);
                    }

                    if (lblUrl.Text != caminho)
                    {
                        File.Delete(lblUrl.Text);
                    }
                }
                else
                {
                    if (File.Exists(caminho))
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Já existe um arquivo com este nome, mude o título.', 'warning')", true);
                        return false;
                    }

                    pHTML = CKEditor1.Text.ToString();
                    pHTML = "<html><body>" + pHTML + "</body></html>";

                    using (FileStream fs = File.Create(caminho, (int)pHTML.Length))
                    {
                        Byte[] info = new UTF8Encoding(true).GetBytes(pHTML.ToString());
                        fs.Write(info, 0, info.Length);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return false;
            }
        }
        private void LimparCampos()
        {
            txtTitulo.Text = string.Empty;
            ddlDisponivel.SelectedIndex = -1;
            lblUrl.Text = string.Empty;
            CKEditor1.Text = string.Empty;
        }
    }
}