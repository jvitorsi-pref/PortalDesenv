using PortalSiga.Model.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.WebControls;
using System;
using System.Data;

namespace WebInterface.AreaRestrita.AdmSiga.Cursos
{
    public partial class CursoModulo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "AdminSiga";

            if (!IsPostBack)
            {
                txtIDCurso.Text = Request.QueryString.Get("pID");
                DadosCurso();
                divModulo.Visible = false;
                divDatas.Visible = false;
                CarregaModulos();
            }
        }
        private void DadosCurso()
        {
            string pCurso = string.Empty;
            CursoCadastroInfo Info = new CursoCadastroInfo();
            Info = new CursoCadastroDAL().Selecionar(txtIDCurso.Text);
            if (Info != null)
            {
                pCurso = "<b>" + Info.NomeCurso + "</b>";
                pCurso += "<br />" + Info.DscCurso;
                pCurso += "<br />Disponível para inscrição: " + Info.DscDisponivel;
                pCurso += "<br />Lista de espera: " + (Info.IndListaEspera == "S" ? "Sim" : "Não");
                lblCurso.Text = pCurso;
            }
        }
        private void CarregaModulos()
        {
            DataTable dt = new CursoModuloDAL().ListarPorCurso(txtIDCurso.Text);
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados1.DataSource = dt;
                rptTabelaDados1.DataBind();
                divModulo.Visible = true;
            }
            else
            {
                divModulo.Visible = false;
            }
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {
            if (hfAcao1.Value == "editar")
            {
                txtIdModulo.Text = hfIdRegistro1.Value;
                CursoModuloInfo Info = new CursoModuloDAL().Selecionar(txtIdModulo.Text);
                txtNumModulo.Text = Info.NumModulo;
                txtNomModulo.Text = Info.NomModulo;
                txtDscModulo.Text = Info.DscModulo;

                CursoCadastroInfo curso = new CursoCadastroDAL().Selecionar(txtIDCurso.Text);

                if (curso != null && (curso.IndListaEspera == "S" || curso.IndListaEspera == "s"))
                {
                    FecharAreaDatas();
                    CarregarDatas();

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Não é possível cadastrar datas em lista de espera.', 'warning')", true);
                }
                else
                {
                    CarregarDatas();
                    divDatas.Visible = true;
                }
            }
            else if (hfAcao1.Value == "excluir")
            {
                try
                {
                    new CursoDatasDAL().ExcluirPorModulo(hfIdRegistro1.Value);
                    new CursoModuloDAL().Excluir(hfIdRegistro1.Value);

                    CarregaModulos();

                    FecharAreaDatas();

                    txtIdModulo.Text = string.Empty;
                    txtNumModulo.Text = string.Empty;
                    txtNomModulo.Text = string.Empty;
                    txtDscModulo.Text = string.Empty;
                    txtIdData.Text = string.Empty;
                    txtDta.Text = string.Empty;
                    txtHraInicial.Text = string.Empty;
                    txtHraFinal.Text = string.Empty;
                    txtCapacidade.Text = string.Empty;

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Módulo excluido com sucesso.', 'success')", true);
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }
        }
        protected void btnIncluirModulo_Click(object sender, EventArgs e)
        {
            if (txtNumModulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Número do módulo deve ser preenchido.', 'warning')", true);
                return;
            }
            if (txtNomModulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Nome do módulo deve ser preenchido.', 'warning')", true);
                return;
            }
            if (txtDscModulo.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Descrição do módulo deve ser preenchido.', 'warning')", true);
                return;
            }
            try
            {
                CursoModuloInfo Info = new CursoModuloInfo();
                Info.IdCurso = txtIDCurso.Text;
                Info.NumModulo = txtNumModulo.Text;
                Info.NomModulo = txtNomModulo.Text;
                Info.DscModulo = txtDscModulo.Text;

                if (txtIdModulo.Text == "")
                {
                    new CursoModuloDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Módulo incluído com sucesso.', 'success')", true);

                    txtIdModulo.Text = string.Empty;
                    txtNumModulo.Text = string.Empty;
                    txtNomModulo.Text = string.Empty;
                    txtDscModulo.Text = string.Empty;

                    txtNumModulo.Focus();
                }
                else
                {
                    Info.Id = txtIdModulo.Text;
                    new CursoModuloDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Módulo atualizado com sucesso.', 'success')", true);
                    FecharAreaDatas();

                }
                CarregaModulos();
                txtIdModulo.Text = string.Empty;
                txtNumModulo.Text = string.Empty;
                txtNomModulo.Text = string.Empty;
                txtDscModulo.Text = string.Empty;
                rptTabelaDados1.Focus();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return;
            }
        }
        private void CarregarDatas()
        {
            DataTable dt = new CursoDatasDAL().ListarPorModulo(txtIdModulo.Text);
            if (dt.Rows.Count > 0)
            {
                rptTabelaDados2.DataSource = dt;
                rptTabelaDados2.DataBind();
                divGridDatas.Visible = true;
            }
            else
            {
                rptTabelaDados2.DataSource = null;
                rptTabelaDados2.DataBind();
                divGridDatas.Visible = false;
            }
            //foreach (DataGridItem row in gdvDatas.Items)
            //{
            //    if(DateTime.Parse(row.Cells[2].Text) < DateTime.Now.Date)
            //    {
            //        row.Cells[1].Enabled = false;
            //        row.Cells[1].Style.Add("opacity", "0.5");
            //    }
            //}
        }
        protected void btnTabelaDados2_Click(object sender, EventArgs e)
        {
            if (hfAcao2.Value == "editar")
            {
                txtIdData.Text = hfIdRegistro2.Value;
                CursoDatasInfo Info = new CursoDatasDAL().Selecionar(txtIdData.Text);
                txtDta.Text = Info.Data;
                txtHraInicial.Text = Info.HoraInicial;
                txtHraFinal.Text = Info.HoraFinal;
                txtCapacidade.Text = Info.Capacidade;
                ddlFormato.SelectedIndex = ddlFormato.Items.IndexOf(ddlFormato.Items.FindByValue(Info.Formato));
            }
            else if (hfAcao2.Value == "excluir")
            {
                try
                {
                    new CursoDatasDAL().Excluir(hfIdRegistro2.Value);

                    CarregarDatas();

                    txtIdData.Text = string.Empty;
                    txtDta.Text = string.Empty;
                    txtHraInicial.Text = string.Empty;
                    txtHraFinal.Text = string.Empty;
                    txtCapacidade.Text = string.Empty;
                    ddlFormato.SelectedIndex = ddlFormato.Items.IndexOf(ddlFormato.Items.FindByText(""));

                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Data Excluída com sucesso.', 'success')", true);

                    //Fecha a Div Data
                    FecharAreaDatas();
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                    return;
                }
            }
        }
        protected void btnIncluirData_Click(object sender, EventArgs e)
        {
            if (txtDta.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Data do módulo ser preenchida.', 'warning')", true);
                return;
            }
            DateTime data;
            if (!DateTime.TryParse(txtDta.Text, out data))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return;
            }
            //else
            //{
            //    if(DateTime.Parse(txtDta.Text) < DateTime.Now.Date)
            //    {
            //        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
            //        "swalPadrao('Atenção!', 'Data do módulo não pode ser anterior a hoje.', 'warning')", true);
            //        return;
            //    }
            //}

            TimeSpan horaInicial;
            if (!TimeSpan.TryParse(txtHraInicial.Text, out horaInicial))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Hora inicial inválida. Use HH:mm.', 'warning')", true);
                return;
            }

            TimeSpan horaFinal;
            if (!TimeSpan.TryParse(txtHraFinal.Text, out horaFinal))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Hora final inválida. Use HH:mm.', 'warning')", true);
                return;
            }

            if (horaFinal <= horaInicial)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Hora final deve ser maior que a inicial.', 'warning')", true);
                return;
            }

            int capacidade;
            if (!int.TryParse(txtCapacidade.Text, out capacidade))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Capacidade deve ser um número inteiro.', 'warning')", true);
                return;
            }
            if (txtHraInicial.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Hora inicial do módulo deve ser preenchida.', 'warning')", true);
                return;
            }
            if (txtHraFinal.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Hora final do módulo deve ser preenchida.', 'warning')", true);
                return;
            }
            if (txtCapacidade.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A capacidade deve ser preenchida.', 'warning')", true);
                return;
            }
            if (ddlFormato.SelectedItem.Value == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Selecione o formato do curso.', 'warning')", true);
                return;
            }

            try
            {
                CursoDatasInfo Info = new CursoDatasInfo();
                Info.IdModulo = txtIdModulo.Text;
                Info.Data = txtDta.Text;
                Info.HoraInicial = txtHraInicial.Text;
                Info.HoraFinal = txtHraFinal.Text;
                Info.Capacidade = txtCapacidade.Text;
                Info.Formato = ddlFormato.SelectedItem.Text == "Selecione" ? "" : ddlFormato.SelectedItem.Text;

                if (txtIdData.Text == "")
                {
                    new CursoDatasDAL().Incluir(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Data incluída com sucesso.', 'success')", true);

                    //Fecha a div de data
                    FecharAreaDatas();

                    txtIdModulo.Text = string.Empty;
                    txtNumModulo.Text = string.Empty;
                    txtNomModulo.Text = string.Empty;
                    txtDscModulo.Text = string.Empty;

                    txtNumModulo.Focus();
                }
                else
                {
                    Info.Id = txtIdData.Text;
                    new CursoDatasDAL().Alterar(Info);
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                    "swalPadrao('Sucesso!', 'Data atualizada com sucesso.', 'success')", true);

                    //Fecha a div de data
                    FecharAreaDatas();
                }
                txtIdData.Text = string.Empty;
                txtDta.Text = string.Empty;
                txtHraInicial.Text = string.Empty;
                txtHraFinal.Text = string.Empty;
                txtCapacidade.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Erro!', 'Erro:" + ex.Message + "', 'error')", true);
                return;
            }
        }
        private void FecharAreaDatas()
        {
            divDatas.Visible = false;
            divGridDatas.Visible = false;

            rptTabelaDados2.DataSource = null;
            rptTabelaDados2.DataBind();

            txtIdData.Text = string.Empty;
            txtDta.Text = string.Empty;
            txtHraInicial.Text = string.Empty;
            txtHraFinal.Text = string.Empty;
            txtCapacidade.Text = string.Empty;

            ddlFormato.SelectedIndex = ddlFormato.Items.IndexOf(
                ddlFormato.Items.FindByText("Selecione")
            );
        }
    }
}