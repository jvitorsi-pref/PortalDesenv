using PortalSiga.WebControls;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using System;
using System.Data;
using System.Web;
using PortalSiga.Model.AreaRestrita.Website;
using System.IO;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace WebInterface.AreaRestrita.AdmSiga.Website
{
    public partial class GerenciarTutorial : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;
            btnTabelaDados1.Attributes["data-clientid"] = btnTabelaDados1.ClientID;

            if (!IsPostBack)
            {
                divListar.Visible = true;
                divEditar.Visible = false;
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
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            LimparCampos();
            string acao = hfAcao1.Value;
            txtTipo.Text = (acao == "") ? txtTipo.Text : acao;
            string id = hfIdRegistro1.Value;
            txtID.Text = id;

            divListar.Visible = false;
            divEditar.Visible = true;
            
            TutorialInfo Info = new TutorialInfo();

            if (acao == "editar")
            {
                txtTitulo.Enabled = true;
                ddlDisponivel.Enabled = true;
                FileUpload.Enabled = true;

                txtTipo.Text = "Atualizar";
                btnAcao.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Tutorial";

                Info = new TutorialDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                aCaminho.Text = "<a class='linkhref' href = '../../../Arquivos/Tutoriais/" + Info.Url + "' target='_blank'>";
                aCaminho.Text += "<img src='../../../Includes/Icones/ico_Download.png' style='border:none;' alt='Baixar'>";
                aCaminho.Text += "Clique para baixar o arquivo (" + Info.Url + ")</a>";
                aCaminho.Visible = true;
                lblUrl.Text = Info.Url;
            }
            else if (acao == "excluir")
            {
                txtTitulo.Enabled = false;
                ddlDisponivel.Enabled = false;
                FileUpload.Enabled = false;

                txtTipo.Text = "Excluir";
                btnAcao.Text = "Excluir";
                lblTitulo.Text = "Excluir Tutorial";

                Info = new TutorialDAL().Selecionar(txtID.Text);
                txtTitulo.Text = Info.Titulo;
                ddlDisponivel.SelectedIndex = ddlDisponivel.Items.IndexOf(ddlDisponivel.Items.FindByText(Info.Disponivel));
                aCaminho.Text = "<a class='linkhref' href = '../../../Arquivos/Tutoriais/" + Info.Url + "' target='_blank'>";
                aCaminho.Text += "<img src='../../../Includes/Icones/ico_Download.png' style='border:none;' alt='Baixar'>";
                aCaminho.Text += "Clique para baixar o arquivo (" + Info.Url + ")</a>";
                aCaminho.Visible = true;
                lblUrl.Text = Info.Url;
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
        // Listar //
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTitulo.Enabled= true;
            ddlDisponivel.Enabled = true;
            FileUpload.Enabled = true;

            txtTipo.Text = "Adicionar";
            divListar.Visible = false;
            divEditar.Visible = true;
            btnAcao.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Tutorial";
            LimparCampos();
        }
        private void Pesquisar()
        {
            DataTable dt = new TutorialDAL().Listar();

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
        // Adicionar-Editar-Excluir //
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            TutorialInfo Info = new TutorialInfo();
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
                            Info.Url = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".mp4";
                            new TutorialDAL().Incluir(Info);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Adicionado com sucesso', 'success')", true);
                        }
                    }
                    break;
                case "Atulizar":
                    if (Valida())
                    {
                        if (FileUpload.PostedFile.ContentLength > 0)
                        {
                            Carregar();
                            Info.Url = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".mp4";
                            Info.Codigo = txtID.Text;
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.Titulo = txtTitulo.Text;

                            new TutorialDAL().Alterar(Info);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        }
                        else
                        {
                            Info.Url = lblUrl.Text;
                            Info.Codigo = txtID.Text;
                            Info.Disponivel = ddlDisponivel.SelectedItem.Value;
                            Info.Titulo = txtTitulo.Text;

                            new TutorialDAL().Alterar(Info);
                            divListar.Visible = true;
                            divEditar.Visible = false;
                            Pesquisar();
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Alteração efetuada com sucesso', 'success')", true);
                        }
                    }
                    break;
                case "Excluir":
                    Info = new TutorialDAL().Selecionar(txtID.Text);
                    new TutorialDAL().Excluir(txtID.Text);

                    string savePath = "D://SITES//PORTAL//ARQUIVOS//TUTORIAIS//" + Info.Url;

                    if (File.Exists(savePath))
                    {
                        File.Delete(savePath);
                    }

                    divListar.Visible = true;
                    divEditar.Visible = false;
                    Pesquisar();

                    //Popup de sucesso ao excluir registro
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Exclusão efetuada com sucesso', 'success')", true);

                    break;
            }
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            if (!validador.ValidaTXT(this, txtTitulo, "O título deve ser informado")) return false;
            if (!validador.ValidaDDL(this, ddlDisponivel, "O tipo de disponibilidade deve ser selecionado")) return false;

            if (FileUpload.PostedFile.ContentLength <= 0 && lblUrl.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Arquivo deve ser carregado.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected bool Carregar()
        {
            try
            {
                string strNomeArq = new FuncoesGenericas().SomenteTexto(txtTitulo.Text).Replace("  ", " ").Replace(" ", "-") + ".mp4";
                if (FileUpload.PostedFile != null)
                {
                    string fileExtension = Path.GetExtension(FileUpload.FileName).ToLower();
                    if (fileExtension != ".mp4")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O arquivo não é do tipo MP4.', 'warning')", true);
                        return false;
                    }
                    else
                    {
                        //Enviar Arquivo
                        string savePathOrigem = "D://SITES//PORTAL//ARQUIVOS//TUTORIAIS//" + FileUpload.FileName;
                        string savePathDestino = "D://SITES//PORTAL//ARQUIVOS//TUTORIAIS//" + strNomeArq;

                        if (!File.Exists(savePathDestino))
                        {
                            FileUpload.SaveAs(savePathOrigem);
                            File.Move(savePathOrigem, savePathDestino);
                            return true;
                        }
                        else if (lblUrl.Text != "")
                        {
                            File.Delete(savePathDestino);
                            FileUpload.SaveAs(savePathOrigem);
                            File.Move(savePathOrigem, savePathDestino);
                            return true;
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Já existe um arquivo com este nome.<br />Renomeie antes de carregar novamente.', 'warning')", true);
                            return false;
                        }
                    }
                }
                return false;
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
            aCaminho.Text = string.Empty;
            aCaminho.Visible = false;
            lblUrl.Text = string.Empty;
        }
    }
}