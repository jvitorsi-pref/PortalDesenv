﻿﻿using PortalSiga.OracleDAL.AreaRestrita.Cursos;
using PortalSiga.OracleDAL.AreaRestrita.Metadados;
using PortalSiga.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;

namespace WebInterface.AreaRestrita
{
    public partial class Principal : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {            
            if (!IsPostBack)
            {
                DesabilitaTodos();
                if (SessaoUsuario.TrocarSenha == "S")
                {
                    HabilitaDesabilitaPrimeiros(false, "0.5");
                    ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'É preciso alterar a senha. " +
                        "Entre em Minha Área.', 'warning')", true);
                    return;
                }
                else
                {
                    if (!SessaoUsuario.LoginUsuario.EndsWith("@santoandre.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !SessaoUsuario.LoginUsuario.EndsWith("@semasa.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !SessaoUsuario.LoginUsuario.EndsWith("@craisa.com.br", StringComparison.OrdinalIgnoreCase) &&
                    !SessaoUsuario.LoginUsuario.EndsWith("@sfmsa.sp.gov.br", StringComparison.OrdinalIgnoreCase) &&
                    !SessaoUsuario.LoginUsuario.EndsWith("@emhap.com.br", StringComparison.OrdinalIgnoreCase))
                    {
                        HabilitaDesabilitaPrimeiros(false, "0.5");
                    }
                    else
                    {
                        HabilitaDesabilitaPrimeiros(true, "1.0");
                    }
                    ValidaPermissoes();
                    VerificaMensagens();
                    //if (SessaoUsuario.MsgAlertaCurso == "false")
                    //    MensagemCursos();
                }
            }
        }
        private void HabilitaDesabilitaPrimeiros(bool blnEnable, string strOpacidade)
        {
            string pointerEvents = blnEnable ? "auto" : "none";
            linkMapaRestrito.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkMapaComparativo.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkMapaSetorial.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkMetadados.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkConsultas.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkProcedimentos.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkCursos.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
            linkVideoaulas.Attributes["style"] = $"pointer-events: {pointerEvents}; opacity: {strOpacidade};";
        }
        private void DesabilitaTodos()
        {
            // Função auxiliar para aplicar o estilo de desabilitado
            void Desabilita(HtmlAnchor link)
            {
                if (link != null)
                {
                    link.Attributes["style"] = "pointer-events: none; opacity: 0.5;";
                }
            }
            Desabilita(linkMapaSetorial);
            // Outros dessa linha estavam comentados e seguem habilitados
            Desabilita(linkAssistSocial);
            Desabilita(linkCadastroFiscal);
            Desabilita(linkConselhos);
            Desabilita(linkCultura);
            Desabilita(linkDefesaCivil);
            Desabilita(linkEducacao);
            Desabilita(linkEsporte);
            Desabilita(linkFuneraria);
            Desabilita(linkFundoSocial);
            Desabilita(linkHabitacao);
            Desabilita(linkDefis);
            Desabilita(linkPlanejamento);
            Desabilita(linkSatrans);
            Desabilita(linkSaude);
            Desabilita(linkSDGE);
            Desabilita(linkSeguranca);
            Desabilita(linkSemasa);
            Desabilita(linkTransito);
            Desabilita(linkTecnologia);
            ///////////ADMIN///////////
            linkAreaAdmin.Visible = false; // Oculta totalmente
            Desabilita(linkAreaAdmin);     // Redundante, mas garante estilo se não for ocultado
            linkSigaApp.Visible = false; // Oculta totalmente
            Desabilita(linkSigaApp);     // Redundante, mas garante estilo se não for ocultado
            linkSiga3D.Visible = false; // Oculta totalmente
            Desabilita(linkSiga3D);     // Redundante, mas garante estilo se não for ocultado
        }
        private void ValidaPermissoes()
        {
            List<string> list2 = SessaoUsuario.PermissoesTelas.Split(';').ToList();

            foreach (var role in list2)
            {
                switch (role)
                {
                    case string r when r.StartsWith("MapaSetorial"):
                        linkMapaSetorial.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "AssistenciaSocial":
                        linkAssistSocial.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "CadastroFiscal":
                        linkCadastroFiscal.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Conselhos":
                        linkConselhos.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Cultura":
                        linkCultura.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "DefesaCivil":
                        linkDefesaCivil.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Educacao":
                        linkEducacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Esporte":
                        linkEsporte.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Funeraria":
                        linkFuneraria.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "FundoSocial":
                        linkFundoSocial.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Habitacao":
                        linkHabitacao.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Defis":
                        linkDefis.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "InserirEadeco":
                    case "PlanejamentoUrbanoEadeco":
                    case "PlanejamentoUrbanoDicionario":
                    case "PlanejamentoUrbanoMobUrbano":
                    case "PlanejamentoResolucaoCMPU":
                    case "PlanejamentoUrbanoLegislacao":
                    case "SDGEProcessoViabilidade":
                        linkPlanejamento.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SaTrans":
                        linkSatrans.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Saude":
                        linkSaude.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "SDGEAntenasTelefonia":
                    case "SDGEShoppingCenters":
                    case "SDGECorredoresComerciais":
                        linkSDGE.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Seguranca":
                        linkSeguranca.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "Semasa":
                        linkSemasa.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TecnologiaGateway":
                    case "TecnologiaWifiLivre":
                    case "TecnologiaEndDigital":
                    case "TecnologiaCameraMonit":
                    case "TecnologiaFluviometro":
                        linkTecnologia.Visible = true;
                        linkTecnologia.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "TransitoAcidentes":
                    case "TransitoSemaforos":
                    case "TransitoSinalizacao":
                    case "TransitoRadares":
                    case "TransitoHierarquizacao":
                    case "TransitoSemaforosOperacional":
                        linkTransito.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    ///////////ADMIN///////////
                    case "AdminSiga":
                        linkAreaAdmin.Visible = true;
                        linkAreaAdmin.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    ///////////////////////////
                    case "MapaSigaApp":
                        linkSigaApp.Visible = true;
                        linkSigaApp.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                    case "MapaSiga3D":
                        linkSiga3D.Visible = true;
                        linkSiga3D.Attributes["style"] = "pointer-events: auto; opacity: 1.0;";
                        break;
                }
            }
        }
        private void VerificaMensagens()
        {
            DataTable dt1 = new MetadadoDAL().ListaMetadadosUsuario(SessaoUsuario.LoginUsuario);

            if (dt1.Rows.Count > 0)
            {
                foreach(DataRow r in dt1.Rows)
                {
                    if (r["SITUACAO_METADADOS"].ToString() == "Novo")
                    {
                        ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                        "swalPadrao('Atenção!', 'Existem metadados novos sob sua responsabilidade aguardando validação e preenchimento das informações.', 'warning')", true);
                        return;
                    }
                }
            }
        }
        private  void MensagemCursos()
        {
            int total1 = Convert.ToInt32(new CursoAlunoInscritoDAL().TotalInscritosCurso("102"));//Portal SIGA 29/06/2026
            int total2 = Convert.ToInt32(new CursoAlunoInscritoDAL().TotalInscritosCurso("121"));//Portal SIGA 30/06/2026

            if((total1<= 10) || (total2 <= 10))
            {
                SessaoUsuario.MsgAlertaCurso = "true";
                ClientScript.RegisterClientScriptBlock(GetType(), "info",
                    "swalPadrao('Oportunidade!', 'As inscrições para os cursos do Portal SIGA estão abertas. " +
                    "Acesse o menu de Cursos e garanta a sua vaga.', 'info')", true);
                return;
            }
            else
            {
                SessaoUsuario.MsgAlertaCurso = "false";
            }
        }
    }
}