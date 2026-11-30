using iTextSharp.text;
using iTextSharp.text.pdf;
using PortalSiga.Model.AreaRestrita.Transito;
using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using iTextSharp.tool.xml;

namespace WebInterface.AreaRestrita.Transito.Semaforos.Relatorios
{
    public partial class RelManutSemaforo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoSemaforos;TransitoSemaforosOperacional";
            //Botão Voltar
            BotaoVoltar.Click += BotaoVoltar_Click;

            if (!IsPostBack)
            {
                divPesquisar.Visible = true;
                divVisualizar.Visible = false;
                divBotoes.Visible = false;
                btnPesquisar.Visible = true;
            }
        }
        protected void BotaoVoltar_Click(object sender, EventArgs e)
        {
            if (divVisualizar.Visible)
            {
                LimparCampos();
            }
            else
            {
                Response.Redirect("~/AreaRestrita/Transito/Semaforos/MenuRelatorios.aspx");
            }
        }
        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            DataRow dr = new RelatorioDAL().RelatorioCountManutencao(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
            lblTotal.Text = dr[0].ToString();
            RelatorioInfo Relatorio = new RelatorioDAL().RelatorioManutencao(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());

            lblAmareloPiscante.Text = Relatorio.COND_SEM_AMAR_PISC;
            lblAmareloPiscante.ControlStyle.BackColor = (Relatorio.COND_SEM_AMAR_PISC != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblApagado.Text = Relatorio.COND_SEM_APAGADO;
            lblApagado.ControlStyle.BackColor = (Relatorio.COND_SEM_APAGADO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblNormal.Text = Relatorio.COND_SEM_NORMAL;
            lblNormal.ControlStyle.BackColor = (Relatorio.COND_SEM_NORMAL != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblOperando.Text = Relatorio.COND_SEM_OPERANDO;
            lblOperando.ControlStyle.BackColor = (Relatorio.COND_SEM_OPERANDO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblAcidente.Text = Relatorio.SERV_ACIDENTE;
            lblAcidente.ControlStyle.BackColor = (Relatorio.SERV_ACIDENTE != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFurto.Text = Relatorio.SERV_FURTO;
            lblFurto.ControlStyle.BackColor = (Relatorio.SERV_FURTO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblImplantacao.Text = Relatorio.SERV_IMPLANTACAO;
            lblImplantacao.ControlStyle.BackColor = (Relatorio.SERV_IMPLANTACAO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblManutencao.Text = Relatorio.SERV_MANUTENCAO;
            lblManutencao.ControlStyle.BackColor = (Relatorio.SERV_MANUTENCAO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblReforma.Text = Relatorio.SERV_REFORMA;
            lblReforma.ControlStyle.BackColor = (Relatorio.SERV_REFORMA != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblVandalismo.Text = Relatorio.SERV_VANDALISMO;
            lblVandalismo.ControlStyle.BackColor = (Relatorio.SERV_VANDALISMO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblEquipeUm.Text = Relatorio.EQUIPE_UM;
            lblEquipeUm.ControlStyle.BackColor = (Relatorio.EQUIPE_UM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            LblEquipeDois.Text = Relatorio.EQUIPE_DOIS;
            LblEquipeDois.ControlStyle.BackColor = (Relatorio.EQUIPE_DOIS != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblEquipeTres.Text = Relatorio.EQUIPE_TRES;
            lblEquipeTres.ControlStyle.BackColor = (Relatorio.EQUIPE_TRES != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblEquipeQuatro.Text = Relatorio.EQUIPE_QUATRO;
            lblEquipeQuatro.ControlStyle.BackColor = (Relatorio.EQUIPE_QUATRO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblEquipeMario.Text = Relatorio.EQUIPE_MARIO;
            lblEquipeMario.ControlStyle.BackColor = (Relatorio.EQUIPE_MARIO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);

            lblAbracadeira.Text = Relatorio.ABRACADEIRA;
            lblAbracadeira.ControlStyle.BackColor = (Relatorio.ABRACADEIRA != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblAnteparo.Text = Relatorio.ANTEPARO;
            lblAnteparo.ControlStyle.BackColor = (Relatorio.ANTEPARO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblBotoeiras.Text = Relatorio.BOTOEIRAS;
            lblBotoeiras.ControlStyle.BackColor = (Relatorio.BOTOEIRAS != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblBracoProjetado.Text = Relatorio.BRACOPROJETADO;
            lblBracoProjetado.ControlStyle.BackColor = (Relatorio.BRACOPROJETADO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblBraquetes.Text = Relatorio.BRAQUETES;
            lblBraquetes.ControlStyle.BackColor = (Relatorio.BRAQUETES != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblCaixaPassagem.Text = Relatorio.CAIXAPASSAGEM;
            lblCaixaPassagem.ControlStyle.BackColor = (Relatorio.CAIXAPASSAGEM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblCobreFocoVeicular.Text = Relatorio.COBREFOCOVEIC;
            lblCobreFocoVeicular.ControlStyle.BackColor = (Relatorio.COBREFOCOVEIC != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblCobreFocoPedestre.Text = Relatorio.COBREFOCOPED;
            lblCobreFocoPedestre.ControlStyle.BackColor = (Relatorio.COBREFOCOPED != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblColuna101.Text = Relatorio.COL_101MM;
            lblColuna101.ControlStyle.BackColor = (Relatorio.COL_101MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblColuna114.Text = Relatorio.COL_114MM;
            lblColuna114.ControlStyle.BackColor = (Relatorio.COL_114MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblDutos100.Text = Relatorio.DUTOS100;
            lblDutos100.ControlStyle.BackColor = (Relatorio.DUTOS100 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFuzivel.Text = Relatorio.FUZIVEL;
            lblFuzivel.ControlStyle.BackColor = (Relatorio.FUZIVEL != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblReceptaculo.Text = Relatorio.RECEPTACULO;
            lblReceptaculo.ControlStyle.BackColor = (Relatorio.RECEPTACULO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRele.Text = Relatorio.RELE;
            lblRele.ControlStyle.BackColor = (Relatorio.RELE != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRoldana.Text = Relatorio.ROLDANA;
            lblRoldana.ControlStyle.BackColor = (Relatorio.ROLDANA != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblSuporte101.Text = Relatorio.SUPORTE_101;
            lblSuporte101.ControlStyle.BackColor = (Relatorio.SUPORTE_101 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblSuporte114.Text = Relatorio.SUPORTE_114;
            lblSuporte114.ControlStyle.BackColor = (Relatorio.SUPORTE_114 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblSuporteBasculante.Text = Relatorio.SUPORTEBASCUL;
            lblSuporteBasculante.ControlStyle.BackColor = (Relatorio.SUPORTEBASCUL != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTriac.Text = Relatorio.TRIAC;
            lblTriac.ControlStyle.BackColor = (Relatorio.TRIAC != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTroca1mm.Text = Relatorio.CABO_2X10MM;
            lblTroca1mm.ControlStyle.BackColor = (Relatorio.CABO_2X10MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTroca25mm.Text = Relatorio.CABO_2X25MM;
            lblTroca25mm.ControlStyle.BackColor = (Relatorio.CABO_2X25MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTroca4mm.Text = Relatorio.CABO_2X40MM;
            lblTroca4mm.ControlStyle.BackColor = (Relatorio.CABO_2X40MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTroca15mm.Text = Relatorio.CABO_4X15MM;
            lblTroca15mm.ControlStyle.BackColor = (Relatorio.CABO_4X15MM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTrocaFlat.Text = Relatorio.CABO_FLAT;
            lblTrocaFlat.ControlStyle.BackColor = (Relatorio.CABO_FLAT != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblTrocaRepFio.Text = Relatorio.REPARO_FIACAO;
            lblTrocaRepFio.ControlStyle.BackColor = (Relatorio.REPARO_FIACAO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblSemafaroNovo.Text = Relatorio.LIGACAO_SEMAFORO;
            lblSemafaroNovo.ControlStyle.BackColor = (Relatorio.LIGACAO_SEMAFORO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepBraco.Text = Relatorio.REPAROBRACO;
            lblRepBraco.ControlStyle.BackColor = (Relatorio.REPAROBRACO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepCaixaPass.Text = Relatorio.REPAROCAIXAPASSAGEM;
            lblRepCaixaPass.ControlStyle.BackColor = (Relatorio.REPAROCAIXAPASSAGEM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepColuna101.Text = Relatorio.REPARO101;
            lblRepColuna101.ControlStyle.BackColor = (Relatorio.REPARO101 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepColuna114.Text = Relatorio.REPARO114;
            lblRepColuna114.ControlStyle.BackColor = (Relatorio.REPARO114 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepFocPed.Text = Relatorio.ReparoGrupoFocPed;
            lblRepFocPed.ControlStyle.BackColor = (Relatorio.ReparoGrupoFocPed != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepFocProj.Text = Relatorio.ReparoGrupoFocProj;
            lblRepFocProj.ControlStyle.BackColor = (Relatorio.ReparoGrupoFocProj != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepFocRepet.Text = Relatorio.ReparoGrupoFocRep;
            lblRepFocRepet.ControlStyle.BackColor = (Relatorio.ReparoGrupoFocRep != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepRepro.Text = Relatorio.REPROGRAMACAO;
            lblRepRepro.ControlStyle.BackColor = (Relatorio.REPROGRAMACAO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepCont.Text = Relatorio.REPARO_CONTROLAD;
            lblRepCont.ControlStyle.BackColor = (Relatorio.REPARO_CONTROLAD != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepReset.Text = Relatorio.RESETAR;
            lblRepReset.ControlStyle.BackColor = (Relatorio.RESETAR != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblRepSinc.Text = Relatorio.SINCRONISMO;
            lblRepSinc.ControlStyle.BackColor = (Relatorio.SINCRONISMO != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFocoPed.Text = Relatorio.TrocaGrupoFocPed;
            lblFocoPed.ControlStyle.BackColor = (Relatorio.TrocaGrupoFocPed != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFocoProj.Text = Relatorio.TrocaGrupoFocProj;
            lblFocoProj.ControlStyle.BackColor = (Relatorio.TrocaGrupoFocProj != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFocoRepet.Text = Relatorio.TrocaGrupoFocRep;
            lblFocoRepet.ControlStyle.BackColor = (Relatorio.TrocaGrupoFocRep != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lbl100W127V.Text = Relatorio.ILUM_100X127;
            lbl100W127V.ControlStyle.BackColor = (Relatorio.ILUM_100X127 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lbl100W220V.Text = Relatorio.ILUM_100X220;
            lbl100W220V.ControlStyle.BackColor = (Relatorio.ILUM_100X220 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lbl50W12V.Text = Relatorio.ILUM_50X12;
            lbl50W12V.ControlStyle.BackColor = (Relatorio.ILUM_50X12 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lbl60W127V.Text = Relatorio.ILUM_60X127;
            lbl60W127V.ControlStyle.BackColor = (Relatorio.ILUM_60X127 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lbl60W220V.Text = Relatorio.ILUM_60X220;
            lbl60W220V.ControlStyle.BackColor = (Relatorio.ILUM_60X220 != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblLedAM.Text = Relatorio.ILUM_LEDAM;
            lblLedAM.ControlStyle.BackColor = (Relatorio.ILUM_LEDAM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblLedVD.Text = Relatorio.ILUM_LEDVD;
            lblLedVD.ControlStyle.BackColor = (Relatorio.ILUM_LEDVD != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblLedVM.Text = Relatorio.ILUM_LEDVM;
            lblLedVM.ControlStyle.BackColor = (Relatorio.ILUM_LEDVM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblPedVD.Text = Relatorio.ILUM_PEDVD;
            lblPedVD.ControlStyle.BackColor = (Relatorio.ILUM_PEDVD != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblPedVM.Text = Relatorio.ILUM_PEDVM;
            lblPedVM.ControlStyle.BackColor = (Relatorio.ILUM_PEDVM != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFlex12.Text = Relatorio.CONTROL_FLEXIII12F;
            lblFlex12.ControlStyle.BackColor = (Relatorio.CONTROL_FLEXIII12F != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFlex4.Text = Relatorio.CONTROL_FLEXIII4F;
            lblFlex4.ControlStyle.BackColor = (Relatorio.CONTROL_FLEXIII4F != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblFlex8.Text = Relatorio.CONTROL_FLEXIII8F;
            lblFlex8.ControlStyle.BackColor = (Relatorio.CONTROL_FLEXIII8F != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblMCP.Text = Relatorio.MODULO_MCP;
            lblMCP.ControlStyle.BackColor = (Relatorio.MODULO_MCP != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblMCX.Text = Relatorio.MODULO_MCX;
            lblMCX.ControlStyle.BackColor = (Relatorio.MODULO_MCX != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblMCXFT.Text = Relatorio.MODULO_MCXFT;
            lblMCXFT.ControlStyle.BackColor = (Relatorio.MODULO_MCXFT != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblMFT.Text = Relatorio.MODULO_MFT;
            lblMFT.ControlStyle.BackColor = (Relatorio.MODULO_MFT != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblMPT.Text = Relatorio.MODULO_MPT;
            lblMPT.ControlStyle.BackColor = (Relatorio.MODULO_MPT != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);
            lblGPS.Text = Relatorio.MODULO_GPS;
            lblGPS.ControlStyle.BackColor = (Relatorio.MODULO_GPS != "0" ? ColorTranslator.FromHtml("#ade0a4") : Color.White);

            txtDataFinal.Enabled = false;
            txtDataInicial.Enabled = false;
            divVisualizar.Visible = true;
            divBotoes.Visible = true;
            btnPesquisar.Visible = false;
            // Ao final do processamento, registre um script para esconder o loading
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        protected void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            ArquivoExcel();
        }
        //protected void btnGerarPDF_Click(object sender, ImageClickEventArgs e)
        //{
        //    GerarPDF();
        //}
        private bool Validar()
        {
            if (txtDataInicial.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A Data Inicial Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text == "")
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A Data Final Precisa Ser Informada.', 'warning')", true);
                return false;
            }
            string[] formats = { "dd/MM/yyyy" };
            var dateTimeI = DateTime.ParseExact(txtDataInicial.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            var dateTimeF = DateTime.ParseExact(txtDataFinal.Text, formats, new CultureInfo("en-US"), DateTimeStyles.None);
            if (dateTimeI > dateTimeF)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'A data inicial não pode ser posterior a data final.', 'warning')", true);
                return false;
            }
            if (txtDataInicial.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (txtDataFinal.Text.Length != 10)
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'O campo data deve ter o formato DD/MM/AAAA. Exemplo: 01/01/2017.', 'warning')", true);
                return false;
            }
            if (!ValidaData(txtDataInicial.Text))
            {
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Atenção!', 'Data inválida.', 'warning')", true);
                return false;
            }
            return true;
        }
        protected bool ValidaData(string sData)
        {
            int sDia = Convert.ToInt32(sData.Substring(0, 2));
            int sMes = Convert.ToInt32(sData.Substring(3, 2));
            int sAno = Convert.ToInt32(sData.Substring(6, 4));

            if ((sDia == 0) || (sMes == 0) || (sAno == 0))
                return false;
            if ((DateTime.IsLeapYear(sAno)) && (sMes == 2) && (sDia > 29))
                return false;
            if ((sMes == 1) || (sMes == 3) || (sMes == 5) || (sMes == 7) || (sMes == 8) || (sMes == 10) || (sMes == 12))
                if (sDia > 31)
                    return false;
            if ((sMes == 2) || (sMes == 4) || (sMes == 6) || (sMes == 9) || (sMes == 11))
                if (sDia > 30)
                    return false;
            return true;
        }
        private void LimparCampos()
        {
            lblAbracadeira.Text = string.Empty;
            lblAnteparo.Text = string.Empty;
            lblBotoeiras.Text = string.Empty;
            lblBracoProjetado.Text = string.Empty;
            lblBraquetes.Text = string.Empty;
            lblCaixaPassagem.Text = string.Empty;
            lblCobreFocoVeicular.Text = string.Empty;
            lblCobreFocoPedestre.Text = string.Empty;
            lblColuna101.Text = string.Empty;
            lblColuna114.Text = string.Empty;
            lblDutos100.Text = string.Empty;
            lblFuzivel.Text = string.Empty;
            lblReceptaculo.Text = string.Empty;
            lblRele.Text = string.Empty;
            lblRoldana.Text = string.Empty;
            lblSuporte101.Text = string.Empty;
            lblSuporte114.Text = string.Empty;
            lblSuporteBasculante.Text = string.Empty;
            lblTriac.Text = string.Empty;
            lblTroca1mm.Text = string.Empty;
            lblTroca25mm.Text = string.Empty;
            lblTroca4mm.Text = string.Empty;
            lblTroca15mm.Text = string.Empty;
            lblTrocaFlat.Text = string.Empty;
            lblTrocaRepFio.Text = string.Empty;
            lblSemafaroNovo.Text = string.Empty;
            lblRepBraco.Text = string.Empty;
            lblRepCaixaPass.Text = string.Empty;
            lblRepColuna101.Text = string.Empty;
            lblRepColuna114.Text = string.Empty;
            lblRepFocPed.Text = string.Empty;
            lblRepFocProj.Text = string.Empty;
            lblRepFocRepet.Text = string.Empty;
            lblRepRepro.Text = string.Empty;
            lblRepCont.Text = string.Empty;
            lblRepReset.Text = string.Empty;
            lblRepSinc.Text = string.Empty;
            lblFocoPed.Text = string.Empty;
            lblFocoProj.Text = string.Empty;
            lblFocoRepet.Text = string.Empty;
            lbl100W127V.Text = string.Empty;
            lbl100W220V.Text = string.Empty;
            lbl50W12V.Text = string.Empty;
            lbl60W127V.Text = string.Empty;
            lbl60W220V.Text = string.Empty;
            lblLedAM.Text = string.Empty;
            lblLedVD.Text = string.Empty;
            lblLedVM.Text = string.Empty;
            lblPedVD.Text = string.Empty;
            lblPedVM.Text = string.Empty;
            lblFlex12.Text = string.Empty;
            lblFlex4.Text = string.Empty;
            lblFlex8.Text = string.Empty;
            lblMCP.Text = string.Empty;
            lblMCX.Text = string.Empty;
            lblMCXFT.Text = string.Empty;
            lblMFT.Text = string.Empty;
            lblMPT.Text = string.Empty;
            lblGPS.Text = string.Empty;

            lblAmareloPiscante.Text = string.Empty;
            lblApagado.Text = string.Empty;
            lblNormal.Text = string.Empty;
            lblOperando.Text = string.Empty;
            lblAcidente.Text = string.Empty;
            lblFurto.Text = string.Empty;
            lblImplantacao.Text = string.Empty;
            lblManutencao.Text = string.Empty;
            lblReforma.Text = string.Empty;
            lblVandalismo.Text = string.Empty;
            lblEquipeUm.Text = string.Empty;
            LblEquipeDois.Text = string.Empty;
            lblEquipeTres.Text = string.Empty;
            lblEquipeQuatro.Text = string.Empty;
            lblEquipeMario.Text = string.Empty;
            txtDataFinal.Text = string.Empty;
            txtDataInicial.Text = string.Empty;

            divPesquisar.Disabled = false;
            txtDataInicial.Enabled = true;
            txtDataFinal.Enabled = true;
            divVisualizar.Visible = false;
            btnLimpar.Visible = false;
            btnPesquisar.Visible = true;
            btnExcel.Visible = false;
            //btnGerarPDF.Visible = false;
        }
        /*PDF*/
        private void GerarPDF()
        {
            DataRow dr = new RelatorioDAL().RelatorioCountManutencao(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
            FuncoesGenericas gen = new FuncoesGenericas();
            RelatorioInfo Relatorio = new RelatorioDAL().RelatorioManutencao(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());

            #region html-pdf
            string html = $@"
                <div class='row' id='divVisualizar'>
                    <div style='text-align: center;'>
                        <img src='https://siga.santoandre.sp.gov.br/Includes/Imagens/SIGA--logo-brasao-para-PDF.png'/>
                    </div>
                    <br/>   
                    <h2 style='text-align: center;color: #045127; font-size: 18px; font-weight: bold; '>RELATÓRIO QUANTITATIVO DE MANUTENÇÃO POR PERÍODO</h2>
                    <br/>
                    <div style='text-align: right; padding-bottom: 5px; font-weight: bold; color: darkgreen;'>
                        Total de Registros encontrados neste período: {dr[0].ToString()}
                    </div>
                    <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Serviço</h4>
                            <div>
                                <b>Implantação:</b> {Relatorio.SERV_IMPLANTACAO}
                            </div>
                            <div>
                                <b>Reforma:</b> {Relatorio.SERV_REFORMA}
                            </div>
                            <div>
                                <b>Acidente:</b> {Relatorio.SERV_ACIDENTE}
                            </div>
                            <div>
                                <b>Manutenção:</b> {Relatorio.SERV_MANUTENCAO}
                            </div>
                            <div>
                                <b>Furto:</b> {Relatorio.SERV_FURTO}
                            </div>
                            <div>
                                <b>Vandalismo:</b> {Relatorio.SERV_VANDALISMO}
                            </div>
                        </div>
                        <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Serviços</h4>
                            <div>
                                <div>
                                    <b>Ligação de Semáforo Novo:</b> {Relatorio.LIGACAO_SEMAFORO}
                                </div>
                                <div>
                                    <b>Reparo Braço Projetado:</b> {Relatorio.REPAROBRACO}    
                                </div>
                                <div>
                                    <b>Reparo Caixa de Passagem:</b>  {Relatorio.REPAROCAIXAPASSAGEM} 
                                </div>
                                <div>
                                    <b>Reparo Coluna 101mm:</b> {Relatorio.REPARO101}
                                </div>
                                <div>
                                    <b>Reparo Coluna 114mm:</b> {Relatorio.REPARO114}   
                                </div>
                                <div>
                                    <b>Reparo Grupo Focal Projetado:</b> {Relatorio.ReparoGrupoFocProj}
                                </div>
                                <div>
                                    <b>Reparo Grupo Focal Repetidor:</b> {Relatorio.ReparoGrupoFocRep}
                                </div>
                                <div>
                                    <b>Reparo Grupo Focal Pedestre:</b> {Relatorio.ReparoGrupoFocPed}
                                </div>
                                <div>
                                    <b>Reprogramação:</b> {Relatorio.REPROGRAMACAO}
                                </div>
                                <div>
                                    <b>Reparo Controlador:</b> {Relatorio.REPARO_CONTROLAD}
                                </div>
                                <div>
                                    <b>Reset:</b> {Relatorio.RESETAR}
                                </div>
                                <div>
                                    <b>Sincronismo - ajuste:</b> {Relatorio.SINCRONISMO}
                                </div>
                        </div>
                        <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Troca de Cabos</h4>
                            <div>
                                <div>
                                    <b>2x1,0mm:</b> {Relatorio.CABO_2X10MM}
                                </div>
                                <div>
                                     <b>4x1,5mm:</b> {Relatorio.CABO_4X15MM}
                                </div>
                                <div>
                                     <b>2x2,5mm:</b> {Relatorio.CABO_2X25MM}
                                </div>
                                <div>
                                     <b>2x4,0mm:</b> {Relatorio.CABO_2X40MM}
                                </div>
                                <div>
                                    <b>Flat:</b> {Relatorio.CABO_FLAT}
                                </div>
                                <div>
                                    <b>Reparo Fiação:</b> {Relatorio.REPARO_FIACAO}
                                </div>
                        </div>
                        <br/>
                         <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Troca Módulos/Placas</h4>
                            <div>
                                <div>
                                    <b>MFT:</b> {Relatorio.MODULO_MFT}
                                </div>
                                <div>
                                     <b>MPT:</b> {Relatorio.MODULO_MPT}
                                </div>
                                <div>
                                     <b>MCXFT:</b> {Relatorio.MODULO_MCXFT}
                                </div>                      
                                <div>
                                    <b>MCX:</b> {Relatorio.MODULO_MCX}
                                </div>
                                <div>
                                    <b>MCP:</b> {Relatorio.MODULO_MCP}
                                </div>
                                <div>
                                    <b>GPS:</b> {Relatorio.MODULO_GPS}
                                </div>
                        </div> 
                        <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Equipe</h4>
                            <div>
                                <div>
                                    <b>Um::</b> {Relatorio.EQUIPE_UM}
                                </div>
                                <div>
                                     <b>Dois:</b> {Relatorio.EQUIPE_DOIS}
                                </div>
                                <div>
                                     <b>Três:</b> {Relatorio.EQUIPE_TRES}
                                </div>                      
                                <div>
                                    <b>Quatro:</b> {Relatorio.EQUIPE_QUATRO}
                                </div>
                                <div>
                                    <b>Mario:</b> {Relatorio.EQUIPE_MARIO}
                                </div>
                        </div> 
                        <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Troca Grupo Focal Completo</h4>
                            <div>
                                <div>
                                    <b>Projetado:</b> {Relatorio.TrocaGrupoFocProj}
                                </div>
                                <div>
                                     <b>Repetidor:</b> {Relatorio.TrocaGrupoFocRep}
                                </div>
                                <div>
                                     <b>Pedestre:</b> {Relatorio.TrocaGrupoFocPed}
                                </div>                      
                                
                        </div> 
                        <br/>
                        <div>
                            <h4 style='color: #045127; font-size: 16px; font-weight: bold;'>Troca Controladores</h4>
                            <div>
                                <div>
                                    <b>FLEX III - 4 Fases:</b> {Relatorio.CONTROL_FLEXIII4F}
                                </div>
                                <div>
                                     <b>FLEX III - 8 Fases:</b> {Relatorio.CONTROL_FLEXIII8F}
                                </div>
                                <div>
                                     <b>FLEX III - 12 Fases:</b> {Relatorio.CONTROL_FLEXIII12F}
                                </div>                      
                        </div> 
                        <br/>
                        </div>";
            #endregion

            try
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Configurar o documento PDF
                    Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 50f, 10f);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
                    pdfDoc.Open();
                    // Converter HTML para PDF com XMLWorkerHelper
                    using (StringReader sr = new StringReader(html))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                    }
                    pdfDoc.Close();
                    // Enviar o PDF como resposta HTTP
                    byte[] bytes = memoryStream.ToArray();
                    Response.OutputStream.Write(bytes, 0, bytes.Length);
                    Response.Flush();
                    Response.End();
                }

                //    // Configuração da resposta HTTP
                //    Response.ContentType = "application/pdf";
                //Response.AddHeader("content-disposition", "attachment;filename=Rel_ManutSemaforo.pdf");
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);

                //// Criar um MemoryStream para escrever o PDF
                //MemoryStream memoryStream = new MemoryStream();
                //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);

                //// Abrir o documento
                //pdfDoc.Open();

                //// Converter a string HTML para PDF
                //using (StringReader stringReader = new StringReader(html))
                //{
                //    HTMLWorker htmlWorker = new HTMLWorker(pdfDoc);
                //    htmlWorker.Parse(stringReader);
                //}

                //// Fechar o documento PDF
                //pdfDoc.Close();

                //// Enviar o PDF como resposta HTTP
                //byte[] bytes = memoryStream.ToArray();
                //memoryStream.Close();
                //Response.BinaryWrite(bytes);
                //Response.Flush();
                //Response.End();
            }
            catch (Exception ex)
            {
                string erro = ex.ToString();
                //new EnvioEmail().EnviarmailErro_ParaGeo(SessaoUsuario.LoginUsuario, SessaoUsuario.NomeUsuario
                //    , "Página: WebInterface.AreaRestrita.Transito.Semaforos.Relatorios.RelSemaforo<br />Erro:" + ex.ToString());
            }
        }
        /*EXCEL*/
        private void ArquivoExcel()
        {
            string pNomeArquivo = "RelManutSemaforoPeriodo" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";
            DataTable dtNomeColunas = NomeColunasControle();
            DataTable dtDadosRelatorio = new RelatorioDAL().RelatorioManutencaoTabela(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());

            int icolMax = 74;
            using (var sw = new StreamWriter("D:/Sites/PORTAL/ARQUIVOS/Temp" + pNomeArquivo, true, Encoding.Default))
            {
                if (dtDadosRelatorio != null)
                {
                    StringBuilder header = new StringBuilder();
                    DataRow drColuna = dtNomeColunas.Rows[0];
                    string strColuna = string.Empty;
                    for (int j = 0; j < icolMax; j++)
                    {
                        strColuna = drColuna.ItemArray[j].ToString();
                        header.Append("" + strColuna + ";");
                    }
                    sw.WriteLine(header.ToString());
                    foreach (DataRow drLinha in dtDadosRelatorio.Rows)
                    {
                        StringBuilder body = new StringBuilder();
                        strColuna = string.Empty;

                        for (int j = 0; j < icolMax; j++)
                        {
                            strColuna = drColuna.ItemArray[j].ToString();
                            body.Append(drLinha["" + strColuna + ""].ToString().Trim() + ";");
                        }
                        sw.WriteLine(body.ToString());
                    }
                }
                sw.Close();
            }
            string nomeArquivo = "D:/Sites/PORTAL/ARQUIVOS/Temp" + pNomeArquivo;

            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-disposition", "attachment;filename=RelManutSemaforoPeriodo" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv");

            System.IO.FileStream sourceFile = new System.IO.FileStream(nomeArquivo, System.IO.FileMode.Open);
            long fileSize = sourceFile.Length;

            Response.AddHeader("Content-Length", fileSize.ToString());
            byte[] getContent = new byte[(int)fileSize];
            sourceFile.Read(getContent, 0, Convert.ToInt32(fileSize));
            sourceFile.Close();

            Response.BinaryWrite(getContent);
            Response.Flush();
            Response.Clear();
            Response.Close();

            // Exclui o arquivo gerado
            if (File.Exists(nomeArquivo))
            {
                File.Delete(nomeArquivo);
            }
        }
        private DataTable NomeColunasControle()
        {
            DataTable table = new DataTable();
            DataRow row;
            DataColumn column;
            for (int j = 0; j < 74; j++)
            {
                column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.ColumnName = "" + j + "";
                table.Columns.Add(column);
            }
            row = table.NewRow();
            row["0"] = "COND_SEM_APAGADO";
            row["1"] = "COND_SEM_AMAR_PISC";
            row["2"] = "COND_SEM_OPERANDO";
            row["3"] = "COND_SEM_NORMAL";
            row["4"] = "SERV_IMPLANTACAO";
            row["5"] = "SERV_REFORMA";
            row["6"] = "SERV_ACIDENTE";
            row["7"] = "SERV_MANUTENCAO";
            row["8"] = "SERV_FURTO";
            row["9"] = "SERV_VANDALISMO";
            row["10"] = "EQUIPE_UM";
            row["11"] = "EQUIPE_DOIS";
            row["12"] = "EQUIPE_TRES";
            row["13"] = "EQUIPE_QUATRO";
            row["14"] = "EQUIPE_MARIO";
            row["15"] = "ABRACADEIRA";
            row["16"] = "ANTEPARO";
            row["17"] = "BOTOEIRAS";
            row["18"] = "BRACOPROJETADO";
            row["19"] = "BRAQUETES";
            row["20"] = "CAIXAPASSAGEM";
            row["21"] = "COBREFOCOVEIC";
            row["22"] = "COBREFOCOPED";
            row["23"] = "COL_101MM";
            row["24"] = "COL_114MM";
            row["25"] = "DUTOS100";
            row["26"] = "FUZIVEL";
            row["27"] = "RECEPTACULO";
            row["28"] = "FUZIVEL";
            row["29"] = "ROLDANA";
            row["30"] = "SUPORTE_101";
            row["31"] = "SUPORTE_114";
            row["32"] = "SUPORTEBASCUL";
            row["33"] = "TRIAC";
            row["34"] = "CABO_4X15MM";
            row["35"] = "CABO_2X10MM";
            row["36"] = "CABO_2X25MM";
            row["37"] = "CABO_2X40MM";
            row["38"] = "CABO_FLAT";
            row["39"] = "REPARO_FIACAO";
            row["40"] = "LIGACAO_SEMAFORO";
            row["41"] = "REPAROBRACO";
            row["42"] = "REPAROCAIXAPASSAGEM";
            row["43"] = "REPARO101";
            row["44"] = "REPARO104";
            row["45"] = "REPAROGRUPOFOCPED";
            row["46"] = "REPAROGRUPOFOCPROJ";
            row["47"] = "REPAROGRUPOFOCREP";
            row["48"] = "REPROGRAMACAO";
            row["49"] = "REPARO_CONTROLAD";
            row["50"] = "RESETAR";
            row["51"] = "SINCRONISMO";
            row["52"] = "TROCAGRUPOFOCPED";
            row["53"] = "TROCAGRUPOFOCPROJ";
            row["54"] = "TROCAGRUPOFOCREP";
            row["55"] = "ILUM_100X127";
            row["56"] = "ILUM_60X127";
            row["57"] = "ILUM_100X220";
            row["58"] = "ILUM_60X220";
            row["59"] = "ILUM_50X12";
            row["60"] = "ILUM_LEDVM";
            row["61"] = "ILUM_LEDAM";
            row["62"] = "ILUM_LEDVD";
            row["63"] = "ILUM_PEDVM";
            row["64"] = "ILUM_PEDVD";
            row["65"] = "CONTROL_FLEXIII4F";
            row["66"] = "CONTROL_FLEXIII8F";
            row["67"] = "CONTROL_FLEXIII12F";
            row["68"] = "MODULO_MFT";
            row["69"] = "MODULO_MPT";
            row["70"] = "MODULO_MCXFT";
            row["71"] = "MODULO_MCX";
            row["72"] = "MODULO_MCP";
            row["73"] = "MODULO_GPS";

            table.Rows.Add(row);
            return table;
        }
        private DataTable DadosExtras()
        {
            FuncoesGenericas gen = new FuncoesGenericas();
            DataTable dtAuxiliar = new DataTable();
            RelatorioInfo Relatorio = new RelatorioDAL().RelatorioManutencao(txtDataInicial.Text.ToString(), txtDataFinal.Text.ToString());
            DataRow row;
            DataColumn column;

            column = new DataColumn();
            column.DataType = Type.GetType("System.String");
            column.ColumnName = "0";
            dtAuxiliar.Columns.Add(column);

            row = dtAuxiliar.NewRow();
            row["0"] = "Semaforo Amarelo Piscante: " + Relatorio.COND_SEM_AMAR_PISC;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Semaforo Apagado: " + Relatorio.COND_SEM_APAGADO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Semaforo Normal: " + Relatorio.COND_SEM_NORMAL;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Semaforo Operando: " + Relatorio.COND_SEM_OPERANDO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Acidente: " + Relatorio.SERV_ACIDENTE;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Furto: " + Relatorio.SERV_FURTO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Implantacao: " + Relatorio.SERV_IMPLANTACAO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Manutencao: " + Relatorio.SERV_MANUTENCAO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reforma: " + Relatorio.SERV_REFORMA;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Vandalismo: " + Relatorio.SERV_VANDALISMO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Equipe 1: " + Relatorio.EQUIPE_UM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Equipe 2: " + Relatorio.EQUIPE_DOIS;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Equipe 3: " + Relatorio.EQUIPE_TRES;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Equipe 4: " + Relatorio.EQUIPE_QUATRO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Equipe Mario: " + Relatorio.EQUIPE_MARIO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Abracadeira: " + Relatorio.ABRACADEIRA;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Anteparo: " + Relatorio.ANTEPARO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Botoeiras: " + Relatorio.BOTOEIRAS;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Braco Projetado: " + Relatorio.BRACOPROJETADO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Braquetes: " + Relatorio.BRAQUETES;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Caixa Passagem: " + Relatorio.CAIXAPASSAGEM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cobre Focal Veiculo: " + Relatorio.COBREFOCOVEIC;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cobre Focal Pedestre: " + Relatorio.COBREFOCOPED;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Coluna 101mm: " + Relatorio.COL_101MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Coluna 114mm: " + Relatorio.COL_114MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "dutos 100: " + Relatorio.DUTOS100;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Fuzivel: " + Relatorio.FUZIVEL;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Receptaculo: " + Relatorio.RECEPTACULO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Rele: " + Relatorio.RELE;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Roldana: " + Relatorio.ROLDANA;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Suporte 101: " + Relatorio.SUPORTE_101;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "suporte 114: " + Relatorio.SUPORTE_114;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Suporte Basculante: " + Relatorio.SUPORTEBASCUL;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Triac: " + Relatorio.TRIAC;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cabo 2x10mm: " + Relatorio.CABO_2X10MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cabo 2x25mm: " + Relatorio.CABO_2X25MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cabo 2x40mm: " + Relatorio.CABO_2X40MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cabo 4x15mm: " + Relatorio.CABO_4X15MM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Cabo Flat: " + Relatorio.CABO_FLAT;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Fiacao: " + Relatorio.REPARO_FIACAO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Ligacao Semaforo: " + Relatorio.LIGACAO_SEMAFORO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Braco: " + Relatorio.REPAROBRACO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Repaco Caixa Passagem: " + Relatorio.REPAROCAIXAPASSAGEM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo 101: " + Relatorio.REPARO101;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo 114: " + Relatorio.REPARO114;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Grupo Focal Pedestre: " + Relatorio.ReparoGrupoFocPed;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Grupo Focal Projetado: " + Relatorio.ReparoGrupoFocProj;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Grupo Focal Rep: " + Relatorio.ReparoGrupoFocRep;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reprogramacao: " + Relatorio.REPROGRAMACAO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Reparo Controlador: " + Relatorio.REPARO_CONTROLAD;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Resetar: " + Relatorio.RESETAR;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Sincronismo: " + Relatorio.SINCRONISMO;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Troca Grupo Focal Pedestre: " + Relatorio.TrocaGrupoFocPed;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Troca Grupo Focal Projetado: " + Relatorio.TrocaGrupoFocProj;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Troca Grupo Focal Rep: " + Relatorio.TrocaGrupoFocRep;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao 100X127: " + Relatorio.ILUM_100X127;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao 100X220: " + Relatorio.ILUM_100X220;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao 50X12: " + Relatorio.ILUM_50X12;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao 60X127: " + Relatorio.ILUM_60X127;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao 60x220: " + Relatorio.ILUM_60X220;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao LEDAM: " + Relatorio.ILUM_LEDAM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao LEDVD: " + Relatorio.ILUM_LEDVD;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao LEDVM: " + Relatorio.ILUM_LEDVM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao PEDVD: " + Relatorio.ILUM_PEDVD;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Iluminacao PEDVM: " + Relatorio.ILUM_PEDVM;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Controlador FLEXIII12F: " + Relatorio.CONTROL_FLEXIII12F;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Controlador FLEXIII4F: " + Relatorio.CONTROL_FLEXIII4F;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Controlador FLEXIII8F: " + Relatorio.CONTROL_FLEXIII8F;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo MCP: " + Relatorio.MODULO_MCP;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo MCX: " + Relatorio.MODULO_MCX;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo MCXFT: " + Relatorio.MODULO_MCXFT;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo MFT: " + Relatorio.MODULO_MFT;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo MPT: " + Relatorio.MODULO_MPT;
            dtAuxiliar.Rows.Add(row);

            row = dtAuxiliar.NewRow();
            row["0"] = "Modulo GPS: " + Relatorio.MODULO_GPS;
            dtAuxiliar.Rows.Add(row);

            return dtAuxiliar;
        }
    }
}