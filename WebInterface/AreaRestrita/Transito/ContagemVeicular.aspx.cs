using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita;
using PortalSiga.OracleDAL.AreaRestrita.Consultas;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebInterface.AreaRestrita.Transito
{
    public partial class ContagemVeicular : PageBase
    {
        protected string latitude;
        protected string longitude;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoContagemVeicular";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                CarregarGrid();
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                lblTitulo.Text = "Gerenciar Contagem Veicular";

                if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                {
                    var operacao = Request.QueryString["msg"];
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Sucesso!', 'Item " + operacao + " com sucesso', 'success').then(() => { window.history.replaceState({}, '', window.location.pathname); });", true);
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divListar.Visible)
            {
                Response.Redirect("~/AreaRestrita/MenuTransito.aspx");
                LimparCampos();
            }

            else if (divEditar.Visible)
            {
                if (divMapa.Visible)
                {
                    if (txtTipo.Text == "Deletar")
                    {
                        divListar.Visible = true;
                        lblTitulo.Text = "Gerenciar Contagem Veicular";
                        divEditar.Visible = false;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtPostoCont.Enabled = false;
                        txtLocalPosto.Enabled = false;
                        txtComplemento.Enabled = false;
                        txtCarros.Enabled = false;
                        txtMoto.Enabled = false;
                        txtCaminhao.Enabled = false;
                        txtOnibus.Enabled = false;
                        txtBicicleta.Enabled = false;
                        txtTotal.ReadOnly = true;
                        txtPerido.Enabled = false;
                        txtLinkPLa.Enabled = false;
                        txtDtaAtual.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtNomLog2.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;
                        FileUploadPlanilha.Enabled = false;
                        btnCarregarPlanilha.Enabled = false;

                        btnAlertRadio.Visible = true;
                    }
                    else
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = false;
                        divBotoesMapa.Visible = false;

                        txtPostoCont.Enabled = true;
                        txtLocalPosto.Enabled = true;
                        txtComplemento.Enabled = true;
                        txtCarros.Enabled = true;
                        txtMoto.Enabled = true;
                        txtCaminhao.Enabled = true;
                        txtOnibus.Enabled = true;
                        txtBicicleta.Enabled = true;
                        txtTotal.Enabled = true;
                        txtPerido.Enabled = true;
                        txtLinkPLa.Enabled = true;
                        txtDtaAtual.Enabled = true;
                        dllGeometria.Enabled = true;
                        txtNomLog.Enabled = true;
                        txtNumLog.Enabled = true;
                        txtNomLog2.Enabled = true;
                        txtLatitude.Enabled = true;
                        txtLongitude.Enabled = true;
                        FileUploadPlanilha.Enabled = true;
                        btnCarregarPlanilha.Enabled = true;

                        btnAlertRadio.Visible = true;
                    };

                    //imgMeuMapa.Style.Add("opacity", "0.5");
                }
                else
                {
                    LimparCampos();
                    divListar.Visible = true;
                    lblTitulo.Text = "Gerenciar Contagem Veicular";
                    divEditar.Visible = false;

                }
            }
        }
        protected void btnAdicionar_Click(object sender, EventArgs e)
        {
            txtTipo.Text = "Adicionar";
            btnAcaoMapa.Text = "Adicionar";
            lblTitulo.Text = "Adicionar Nova Contagem Veicular";
            divListar.Visible = false;
            divEditar.Visible = true;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            btnAlertRadio.Visible = true;
            txtLatitude.Text = "-23,";
            txtLongitude.Text = "-46,";
            txtCarros.Text = "0";
            txtMoto.Text = "0";
            txtCaminhao.Text = "0";
            txtOnibus.Text = "0";
            txtBicicleta.Text = "0";
            txtTotal.Text = "0";
            dllGeometria.SelectedIndex = dllGeometria.Items.IndexOf(dllGeometria.Items.FindByText("Selecione"));
            divVia.Visible = false;
            divCruzamento.Visible = false;
        }
        protected void btnTabelaDados1_Click(object sender, EventArgs e)
        {

            if (hfAcao1.Value == "excluir")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", "swalConfirm();", true);
            }
            else
            {
                txtTipo.Text = "Atualizar";
                btnAcaoMapa.Text = "Atualizar";
                lblTitulo.Text = "Atualizar Contagem Veicular";
                btnMapa.Visible = true;
                btnAcaoMapa.Visible = true;

                LimparCampos();
                divListar.Visible = false;
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtID.Text = hfIdRegistro1.Value;
                ContagemVeicularInfo Info = new ContagemVeicularDAL().Selecionar(txtID.Text);
                txtPostoCont.Text = Info.DscPostos;
                txtLocalPosto.Text = Info.DscLocal;
                txtComplemento.Text = Info.DscComplemento;
                txtCarros.Text = Info.TotCarro;
                txtMoto.Text = Info.TotMoto;
                txtCaminhao.Text = Info.TotCaminhao;
                txtOnibus.Text = Info.TotOnibus;
                txtBicicleta.Text = Info.NumTotalBicicleta;
                txtTotal.Text = Info.TotTotal;
                txtPerido.Text = Info.Periodo;
                txtLinkPLa.Text = Info.Planilha;
                if (Info.Planilha != "")
                {
                    string caminho = Info.Planilha;
                    string searchPattern = "contagem_veicular/";
                    string NomeArquivoPlanilha = "";

                    // Encontra o índice de onde começa "contagem_veicular/" e soma o comprimento da string
                    if (caminho.Contains(searchPattern))
                    {
                        int indicePlanilha = caminho.IndexOf(searchPattern) + searchPattern.Length;

                        //Pega tudo após "contagem_veicular/"
                        NomeArquivoPlanilha = caminho.Substring(indicePlanilha);
                    }
                    else
                    {
                        NomeArquivoPlanilha = caminho;
                    }

                    // Atualiza o label com o nome do arquivo
                    lblCarregadoPlanilha.Text = "Arquivo " + NomeArquivoPlanilha + " já foi carregado";
                    btnCarregarPlanilha.Visible = true;
                    FileUploadPlanilha.Visible = true;
                }
                txtDtaAtual.Text = Info.Data;
                txtCodLog.Text = Info.CodLogradouro1;
                txtNomLog.Text = Info.NomLogradouro1;
                if (Info.CodLogradouro2 == "" && (Info.NumLogradouro1 != ""))
                {
                    dllGeometria.SelectedValue = "0";
                    divVia.Visible = true;
                    divCruzamento.Visible = false;
                }
                else
                {
                    dllGeometria.SelectedValue = "1";
                    divCruzamento.Visible = true;
                    divVia.Visible = false;
                }
                txtNumLog.Text = Info.NumLogradouro1;
                txtCodLog2.Text = Info.CodLogradouro2;
                txtNomLog2.Text = Info.NomLogradouro2;
                if (Info.Latitude == "")
                {
                    txtLatitude.Text = "-23,";
                }
                else
                {
                    txtLatitude.Text = Info.Latitude;
                }
                if (Info.Longitude == "")
                {
                    txtLongitude.Text = "-46,";
                }
                else
                {
                    txtLongitude.Text = Info.Longitude;
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "calcularSoma", "calcularSoma();", true);
            }


            btnAlertRadio.Visible = true;
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);

        }
        protected void btnOkMapa_Click(object sender, EventArgs e)
        {
            latitude = txtLatitude.Text;
            longitude = txtLongitude.Text;

            ScriptManager.RegisterStartupScript(this, GetType(), @"mostrarMapa", "document.getElementById('" + btnAcao.ClientID + @"').click();", true);
        }
        protected void btnCliqueMapa_Click(object sender, EventArgs e)
        {
            if (Valida())
            {
                ScriptManager.RegisterStartupScript(this, GetType(), @"AbrirModal", "openModal();", true);

            }
        }
        // Auto-complete Logradouro
        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static string[] GetCompletionLogradouro(string prefixText, int count, string contextKey)
        {
            List<string> txtItems = new List<string>();
            string dbValues;
            if (prefixText.Length >= 3)
            {
                DataTable Result = new DataTable();
                DataTable dt = new ConsultaLogradourosDAL().AutoCompleteLogradouros(prefixText.ToUpper());

                foreach (DataRow row in dt.Rows)
                {
                    dbValues = row["NOM_LOG"].ToString().ToUpper() + " - " + row["COD_LOG"].ToString().ToUpper();
                    txtItems.Add(dbValues);
                }
            }
            return txtItems.ToArray();
        }
        protected void txtNomLog_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog.Text.Contains(" - "))
            {
                string nome_log = txtNomLog.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog.Text = nome_log.Trim();
                txtNomLog.Text = conteudoAntes;
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void txtNomLog2_TextChanged(object sender, EventArgs e)
        {
            if (txtNomLog2.Text.Contains(" - "))
            {
                string nome_log = txtNomLog2.Text;
                int posicaoCaractere = nome_log.LastIndexOf("- ");
                string conteudoAntes = nome_log.Substring(0, posicaoCaractere).Trim();
                nome_log = nome_log.Substring(posicaoCaractere + 1);
                txtCodLog2.Text = nome_log.Trim();
                txtNomLog2.Text = conteudoAntes;
            }
            descerpag(1000);
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnAcao_Click(object sender, EventArgs e)
        {
            Formatacao formatacao = new Formatacao();
            ContagemVeicularInfo Info = new ContagemVeicularInfo();

            if (Valida())
            {
                Info.Id = txtID.Text;
                Info.DscPostos = txtPostoCont.Text;
                Info.DscLocal = txtLocalPosto.Text;
                Info.DscComplemento = txtComplemento.Text;
                Info.TotCarro = txtCarros.Text;
                Info.TotMoto = txtMoto.Text;
                Info.TotCaminhao = txtCaminhao.Text;
                Info.TotOnibus = txtOnibus.Text;
                Info.NumTotalBicicleta = txtBicicleta.Text;
                CalcularSoma();
                Info.TotTotal = txtTotal.Text;
                Info.Periodo = txtPerido.Text;
                Info.Planilha = txtLinkPLa.Text;
                Info.Data = txtDtaAtual.Text;
                Info.CodLogradouro1 = txtCodLog.Text;
                Info.NomLogradouro1 = txtNomLog.Text;
                Info.NumLogradouro1 = txtNumLog.Text;
                Info.CodLogradouro2 = txtCodLog2.Text;
                Info.NomLogradouro2 = txtNomLog2.Text;
                Info.Latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                Info.Longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
                Info.TipoGeometria = dllGeometria.SelectedItem.Text;

                if (hdfSelecao.Value == "LogNum")
                {
                    if ((txtCodLog2.Text == "" || txtCodLog2.Text == "0") && txtNumLog.Text != "")
                    {
                        Info.TipoGeometria = "Via";
                    }
                    else
                    {
                        Info.TipoGeometria = "Cruzamento";
                    }
                }
                else if (hdfSelecao.Value == "LatLong")
                {
                    Info.TipoGeometria = "LatLong";
                }

                switch (txtTipo.Text)
                {
                    case "Adicionar":
                        btnAcaoMapa.Text = "Adicionar";
                        new ContagemVeicularDAL().Incluir(Info);
                        break;
                    case "Atualizar":
                        btnAcaoMapa.Text = "Atualizar";
                        new ContagemVeicularDAL().Alterar(Info);
                        break;
                }

                LimparCampos();
                lblTitulo.Text = "Gerenciar Contagem Veicular";
                divListar.Visible = true;
                divEditar.Visible = false;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtNomLog.Enabled = true;
                btnAlertRadio.Visible = true;
                CarregarGrid();
                ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
                RecarregarSemPostBack(btnAcaoMapa.Text == "Adicionar" ? "adicionado" : "atualizado");
            }
        }

        protected void RecarregarSemPostBack(string operacao)
        {
            Response.Redirect(Request.Url.AbsolutePath + "?msg=" + operacao);
        }

        protected void btnMapa_Click(object sender, EventArgs e)
        {
            txtNomLog.Enabled = true;
            if (divMapa.Visible && divEditar.Visible)
            {
                divEditar.Visible = true;
                divMapa.Visible = false;
                divBotoesMapa.Visible = false;
                txtPostoCont.Enabled = true;
                txtLocalPosto.Enabled = true;
                txtComplemento.Enabled = true;
                txtCarros.Enabled = true;
                txtMoto.Enabled = true;
                txtCaminhao.Enabled = true;
                txtOnibus.Enabled = true;
                txtBicicleta.Enabled = true;
                txtTotal.Enabled = true;
                txtPerido.Enabled = true;
                txtLinkPLa.Enabled = true;
                txtDtaAtual.Enabled = true;
                dllGeometria.Enabled = true;
                txtNomLog.Enabled = true;
                txtNumLog.Enabled = true;
                txtNomLog2.Enabled = true;
                txtLatitude.Enabled = true;
                txtLongitude.Enabled = true;
                btnAcaoMapa.Visible = true;
                btnAlertRadio.Visible = true;
                hdfSelecao.Value = "";

            }
            else if (divEditar.Visible)
            {
                if (Valida() && hdfSelecao.Value != "undefined")
                {
                    if (LatLong())
                    {
                        divEditar.Visible = true;
                        divMapa.Visible = true;
                        divBotoesMapa.Visible = true;
                        btnAcaoMapa.Visible = true;
                        txtLatitude.Text = latitude;
                        txtLongitude.Text = longitude;
                        txtPostoCont.Enabled = false;
                        txtLocalPosto.Enabled = false;
                        txtComplemento.Enabled = false;
                        txtCarros.Enabled = false;
                        txtMoto.Enabled = false;
                        txtCaminhao.Enabled = false;
                        txtOnibus.Enabled = false;
                        txtBicicleta.Enabled = false;
                        txtTotal.ReadOnly = true;
                        txtPerido.Enabled = false;
                        txtLinkPLa.Enabled = false;
                        txtDtaAtual.Enabled = false;
                        dllGeometria.Enabled = false;
                        txtNomLog.Enabled = false;
                        txtNumLog.Enabled = false;
                        txtNomLog2.Enabled = false;
                        txtLatitude.Enabled = false;
                        txtLongitude.Enabled = false;

                        btnAlertRadio.Visible = false;
                    }

                }
                ScriptManager.RegisterStartupScript(this, GetType(), "calcularSoma", "calcularSoma();", true);
                descerpag(1000);
            }
        }
        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            new ContagemVeicularDAL().Deletar(hfIdRegistro1.Value);
            btnAcaoMapa.Text = "Excluir";
            lblTitulo.Text = "Gerenciar Contagem Veicular";
            divListar.Visible = true;
            divEditar.Visible = false;
            divMapa.Visible = false;
            divBotoesMapa.Visible = false;
            txtNomLog.Enabled = true;
            CarregarGrid();
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
            RecarregarSemPostBack("excluído");


        }
        private void CarregarGrid()
        {
            DataTable dt = new ContagemVeicularDAL().Listar();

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
        public void descerpag(int n)

        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollDown", $"window.scrollBy(0,{n});", true);
        }
        private void LimparCampos()
        {
            txtID.Text = string.Empty;
            txtPostoCont.Text = string.Empty;
            txtLocalPosto.Text = string.Empty;
            txtComplemento.Text = string.Empty;
            txtCarros.Text = "0";
            txtMoto.Text = "0";
            txtCaminhao.Text = "0";
            txtOnibus.Text = "0";
            txtBicicleta.Text = "0";
            txtTotal.Text = string.Empty;
            txtPerido.Text = string.Empty;
            txtLinkPLa.Text = string.Empty;
            txtDtaAtual.Text = string.Empty;
            dllGeometria.SelectedIndex = -1;
            txtNomLog.Text = string.Empty;
            txtNumLog.Text = string.Empty;
            txtNomLog2.Text = string.Empty;
            txtLatitude.Text = string.Empty;
            txtLongitude.Text = string.Empty;
            lblCarregadoPlanilha.Text = string.Empty;

            txtPostoCont.Enabled = true;
            txtLocalPosto.Enabled = true;
            txtComplemento.Enabled = true;
            txtCarros.Enabled = true;
            txtMoto.Enabled = true;
            txtCaminhao.Enabled = true;
            txtOnibus.Enabled = true;
            txtBicicleta.Enabled = true;
            txtPerido.Enabled = true;
            txtLinkPLa.Enabled = true;
            txtDtaAtual.Enabled = true;
            dllGeometria.Enabled = true;
            txtNomLog.Enabled = true;
            txtNumLog.Enabled = true;
            txtNomLog2.Enabled = true;
            txtLatitude.Enabled = true;
            txtLongitude.Enabled = true;
            FileUploadPlanilha.Enabled = true;
            btnCarregarPlanilha.Visible = true;
            FileUploadPlanilha.Visible = true;

        }
        private bool LatLong()
        {
            Formatacao formatacao = new Formatacao();
            Valida();
            string txtLatLong = hdfSelecao.Value;
            if (txtLatLong == "LogNum")
            {
                string ViaOuCruza = dllGeometria.SelectedItem.Text;
                if (ViaOuCruza == "Via")
                {
                    if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtNumLog.Text, out int numLog))
                    {

                        DataTable dt = new WebServiceDAL().RetornaLatLongEndereco(codLog, numLog);

                        if (dt.Rows.Count > 0)
                        {
                            latitude = dt.Rows[0]["Latitude"].ToString();
                            longitude = dt.Rows[0]["Longitude"].ToString();
                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                            return false;
                        }
                    }

                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O endereço da via não foi encontrada.', 'warning')", true);
                        return false;
                    }
                    txtLatLong = "Via";
                }
                if (ViaOuCruza == "Cruzamento")
                {

                    if (int.TryParse(txtCodLog.Text, out int codLog) && int.TryParse(txtCodLog2.Text, out int codlog2))
                    {
                        DataTable dt = new DataTable();

                        try
                        {
                            dt = new WebServiceDAL().RetornaLatLongCruza(codLog, codlog2);

                        }
                        catch (Exception ex) // Captura qualquer outro tipo de erro não tratado
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Cruzamento não encontrado. Erro: " + ex + "', 'warning')", true);
                            return false;
                        }
                        if (dt.Rows.Count > 0)
                        {
                            latitude = dt.Rows[0]["Latitude"].ToString();
                            longitude = dt.Rows[0]["Longitude"].ToString();

                        }
                        else
                        {
                            ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Atenção!', 'Nenhum registro encontrado.', 'warning')", true);
                            return false;
                        }
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'O endereço do cruzamento não foi encontrado.', 'warning')", true);
                        return false;
                    }

                    txtLatLong = "Cruzamento";
                }
            }
            else if (txtLatLong == "LatLong")
            {
                latitude = formatacao.FormataCoordenadas(txtLatitude.Text);
                longitude = formatacao.FormataCoordenadas(txtLongitude.Text);
            }


            return true;
        }
        private bool Valida()
        {
            Validacao validador = new Validacao();
            List<string> mensagensErro = new List<string>();
            List<string> camposErro = new List<string>();
            bool algumVeiculoPreenchido = false;

            if (txtTipo.Text == "Atualizar")
            {
                if (!validador.ValidaTXT(this, txtID))
                {
                    mensagensErro.Add("- A identificação do registro (ID) deve ser informada.");
                }
            }

            if (!validador.ValidaTXT(this, txtPostoCont))
            {
                mensagensErro.Add("- Descrição do Posto deve ser informado.");
                camposErro.Add("txtPostoCont");
            }

            if (!validador.ValidaTXT(this, txtLocalPosto))
            {
                mensagensErro.Add("- Descrição do Local deve ser informado.");
                camposErro.Add("txtLocalPosto");
            }

            var camposVeiculosLista = new[]
            {
                (txtCarros, "txtCarros"),
                (txtMoto, "txtMoto"),
                (txtCaminhao, "txtCaminhao"),
                (txtOnibus, "txtOnibus"),
                (txtBicicleta, "txtBicicleta")
            };
            foreach (var (campo, nome) in camposVeiculosLista)
            {
                if (campo.Text != "0")
                {
                    algumVeiculoPreenchido = true;
                }
            }

            if (!algumVeiculoPreenchido)
            {
                mensagensErro.Add("- Pelo menos um dos campos de veículos deve ser preenchido!");
                camposErro.AddRange(camposVeiculosLista.Select(c => c.Item2));
            }

            if (!validador.ValidaTXT(this, txtPerido))
            {
                mensagensErro.Add("- O periodo deve ser informado.");
                camposErro.Add("txtPerido");
            }

            if (!validador.ValidaArquivo(this, FileUploadPlanilha) && lblCarregadoPlanilha.Text.Contains("Arquivo não carregado"))
            {
                mensagensErro.Add("- A planilha deve ser anexada.");
                camposErro.Add("FileUploadPlanilha");
            }

            if (!validador.ValidaTXT(this, txtDtaAtual))
            {
                mensagensErro.Add("- Data deve ser informada.");
                camposErro.Add("txtDtaAtual");
            }

            if (!validador.ValidaDDL(this, dllGeometria))
            {
                mensagensErro.Add("- Escolha via ou cruzamento.");
                camposErro.Add("dllGeometria");
            }

            if (hdfSelecao.Value == "LogNum")
            {
                if (!validador.ValidaTXT(this, txtNomLog))
                {
                    mensagensErro.Add("- Nome do Logradouro deve ser informado.");
                    camposErro.Add("txtNomLog");
                }
                if (!validador.ValidaTXT(this, txtCodLog))
                {
                    mensagensErro.Add("- O nome do Logradouro deve ser selecionado pela lista.");
                }
                if (dllGeometria.SelectedValue == "Via")
                {
                    if (!validador.ValidaTXT(this, txtNumLog))
                    {
                        mensagensErro.Add("- Número do Logradouro deve ser informado.");
                        camposErro.Add("txtNumLog");
                    }
                }
                else if (dllGeometria.SelectedValue == "Cruzamento")
                {
                    if (!validador.ValidaTXT(this, txtNomLog2))
                    {
                        mensagensErro.Add("- Nome do Segundo Logradouro deve ser informado.");
                        camposErro.Add("txtNomLog2");
                    }
                    if (!validador.ValidaTXT(this, txtCodLog2))
                    {
                        mensagensErro.Add("- O nome do Segundo Logradouro deve ser selecionado pela lista.");
                    }
                }
                else if (hdfSelecao.Value == "LatLong")
                {
                    if (!validador.ValidaTXT(this, txtLatitude))
                    {
                        mensagensErro.Add("- A Latitude deve ser informada.");
                        camposErro.Add("txtLatitude");
                    }
                    if (!validador.ValidaTXT(this, txtLongitude))
                    {
                        mensagensErro.Add("- A Longitude deve ser informado.");
                        camposErro.Add("txtLongitude");
                    }
                }
            }

            if (mensagensErro.Count > 0)
            {
                validador.DisparaMensagemErro(this, mensagensErro, camposErro);
                return false;
            }
            else
            {
                return true;
            }
        }
        protected void dllGeometria_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfSelecao.Value = dllGeometria.SelectedItem.Text;
            if (hdfSelecao.Value == "Via")
            {
                divVia.Visible = true;
                divCruzamento.Visible = false;
                txtNomLog2.Text = string.Empty;
                txtCodLog2.Text = string.Empty;

                descerpag(800);
            }
            else if (hdfSelecao.Value == "Cruzamento")
            {
                divCruzamento.Visible = true;
                divVia.Visible = false;
                txtNumLog.Text = string.Empty;
                descerpag(800);
            }
            else
            {
                divVia.Visible = false;
                divCruzamento.Visible = false;
                descerpag(800);
            }

            CalcularSoma();
        }

        protected void CalcularSoma()
        {
            int Carros = 0;
            int Motos = 0;
            int Caminhoes = 0;
            int Onibus = 0;
            int Bicicletas = 0;
            if (txtCarros.Text != "")
            {
                Carros = Convert.ToInt32(txtCarros.Text);
            }
            if (txtMoto.Text != "")
            {
                Motos = Convert.ToInt32(txtMoto.Text);
            }
            if (txtCaminhao.Text != "")
            {
                Caminhoes = Convert.ToInt32(txtCaminhao.Text);
            }
            if (txtOnibus.Text != "")
            {
                Onibus = Convert.ToInt32(txtOnibus.Text);
            }
            if (txtBicicleta.Text != "")
            {
                Bicicletas = Convert.ToInt32(txtBicicleta.Text);
            }

            int TotalVeiculos = Carros + Motos + Caminhoes + Onibus + Bicicletas;
            txtTotal.Text = Convert.ToString(TotalVeiculos);
        }

        protected void btnCarregarPlanilha_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPostoCont.Text))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                       "swalScriptPostoCont",
                       "dispararSwal('O posto de contagem deve ser informado antes de anexar o arquivo!');",
                       true);
                    return;
                }
                if (FileUploadPlanilha.HasFile)
                {
                    int IndexExtArq = FileUploadPlanilha.FileName.LastIndexOf('.');
                    string ExtensaoArq = FileUploadPlanilha.FileName.Substring(IndexExtArq, FileUploadPlanilha.FileName.Length - IndexExtArq); //TrimStart('.');

                    string baseDirectory = @"D:\Sites\SIGA\producao\files-siga\mobilidade_urbana\contagem_veicular";
                    string texto = txtPostoCont.Text.ToLowerInvariant();
                    string textoSemAcento = new string(texto.Normalize(NormalizationForm.FormD)
                        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                        .ToArray());
                    string strNomeArq = Regex.Replace(textoSemAcento, @"\s+", "_") + ExtensaoArq;
                    string savePath = Path.Combine(baseDirectory, strNomeArq);
                    txtLinkPLa.Text = "mobilidade_urbana/contagem_veicular/" + strNomeArq;
                    if (Directory.Exists(baseDirectory))
                    {
                        if (File.Exists(savePath))
                        {
                            // Define o novo nome para o arquivo existente com prefixo 'bkp_' + data (ddMMyyyy) + nome original do arquivo
                            string newFileName = "bkp_" + DateTime.Now.ToString("ddMMyyyy") + "_" + Path.GetFileName(savePath);
                            string newFilePath = Path.Combine(Path.GetDirectoryName(savePath), newFileName);

                            // Renomeia o arquivo existente
                            File.Move(savePath, newFilePath);
                        }
                        FileUploadPlanilha.SaveAs(savePath);
                        FileUploadPlanilha.Enabled = false;
                        btnCarregarPlanilha.Enabled = false;
                        lblCarregadoPlanilha.Text = "Arquivo " + strNomeArq + " já foi carregado";

                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Sucesso!', 'Arquivo carregado com sucesso.', 'success')", true);
                        descerpag(400);
                    }
                    else
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                            "swalPadrao('Erro!', 'Não foi possivel adicionar o arquivo, Tente Novamente', 'error')", true);
                        descerpag(400);
                    }
                }
                else
                {
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert", "swalPadrao('Atenção!', 'Nenhum arquivo foi selecionado!', 'warning')", true);
                    descerpag(400);
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("existente"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "swalScript",
                    "dispararSwal('Arquivo já existente no diretório informado!');",
                    true);
                }


                new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                    , "Página: WebInterface.AreaRestrita.Transito.ContagemVeicular<br />Erro:" + ex.ToString());
            }
        }
    }
}