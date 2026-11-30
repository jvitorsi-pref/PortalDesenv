using PortalSiga.OracleDAL.AreaRestrita.Transito;
using PortalSiga.WebControls;
using System;
using System.Data;
using System.Web.UI;

namespace WebInterface.AreaRestrita.Transito.Acidentes
{
    public partial class MapearAcidentes : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Define qual permissão é necessária para acessar essa página
            PermissaoNecessaria = "TransitoAcidentes";

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mostrarLoading", "mostrarLoading();", true);
                CarregaStatus();
            }
        }
        private void CarregaStatus()
        {
            lblTotalEat.Text = string.Empty;
            lblTotalMapeado.Text = string.Empty;
            lblTotalNovos.Text = string.Empty;
            lblTotalMap.Text = string.Empty;
            lblTotalNaoMap.Text = string.Empty;
            lbltotal2010.Text = string.Empty;
            lbltotal2010Map.Text = string.Empty;
            lbltotal2010NoMap.Text = string.Empty;
            lblTotal2009.Text = string.Empty;
            lbltotal2009Map.Text = string.Empty;
            lbltotal2009NoMap.Text = string.Empty;
            lblMapVia.Text = string.Empty;
            lblMapCru.Text = string.Empty;
            lblNoMapVia.Text = string.Empty;
            lblNoMapCru.Text = string.Empty;

            DataTable dtSatus = new AcidentesDAL().ListarStatus();
            if (dtSatus.Rows.Count > 0)
            {
                //TOTALIZAÇÃO DE BOLETINS
                lblTotalEat.Text = "Cadastrados no EAT: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_EAT"]).Replace(',', '.');
                lblTotalMapeado.Text = "Mapeados no GEO: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_GEO"]).Replace(',', '.');
                lblTotalNovos.Text = "Novos para mapear: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NOVOS_EAT"]).Replace(',', '.');
                //TOTALIZAÇÃO DE MAPEAMENTO
                lblTotalMap.Text = "Mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_MAPEADO"]).Replace(',', '.') + " (" + dtSatus.Rows[0]["PERC_MAPEADO"].ToString() + "%)";
                lblTotalNaoMap.Text = "Não mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NAO_MAPEADO"]).Replace(',', '.') + " (" + dtSatus.Rows[0]["PERC_NAO_MAPEADO"].ToString() + "%)";
                //MAPEADOO
                lblMapVia.Text = "Via: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_MAPEADO_VIA"]).Replace(',', '.');
                lblMapCru.Text = "Cruzamento: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_MAPEADO_CRU"]).Replace(',', '.');
                //MAPEAMENTO A PARTIR DE 2010
                lbltotal2010.Text = "Total: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_2010"]).Replace(',', '.');
                lbltotal2010Map.Text = "Mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_MAP_2010"]).Replace(',', '.');
                lbltotal2010NoMap.Text = "Não mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NO_MAP_2010"]).Replace(',', '.');
                //MAPEAMENTO ATÉ 2009
                lblTotal2009.Text = "Total: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_2009"]).Replace(',', '.');
                lbltotal2009Map.Text = "Mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_MAP_2009"]).Replace(',', '.');
                lbltotal2009NoMap.Text = "Não mapeados: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NO_MAP_2009"]).Replace(',', '.');
                //NÃO MAPEADOO
                lblNoMapVia.Text = "Via: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NO_MAPEADO_VIA"]).Replace(',', '.');
                lblNoMapCru.Text = "Cruzamento: " + String.Format(@"{0:0,0}", dtSatus.Rows[0]["TOTAL_NO_MAPEADO_CRU"]).Replace(',', '.');
            }
            // Ao final do processamento, registre um script para esconder o loading
            ScriptManager.RegisterStartupScript(this, GetType(), "esconderLoading", "esconderLoading();", true);
        }
        //Mapear Novos
        protected void btnMapearVia_Click(object sender, EventArgs e)
        {
            //Mapear boletins nas vias - cod_log2 = 0
            try
            {
                //Vai pegar os registros novos do EAT que não passaram por tentativas de mapear
                //Registros que não estão nem no EAT_TRANS_BOLETIM e nem no EAT_TRANS_BOLETIM_NAO_MAPEADO
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().MapearLog1();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
        protected void btnMapearCruzamento_Click(object sender, EventArgs e)
        {
            //Mapear boletins nos cruzamentos - cod_log2 > 0
            try
            {
                //Vai pegar os registros novos do EAT que não passaram por tentativas de mapear
                //Registros que não estão nem no EAT_TRANS_BOLETIM e nem no EAT_TRANS_BOLETIM_NAO_MAPEADO
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().MapearLog1Log2();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
        //Refazer Mapear
        protected void btnReMapeadoVia_Click(object sender, EventArgs e)
        {
            //Mapear boletins nas vias - cod_log2 = 0
            //Está na tabela EAT_TRANS_BOLETIM_NAO_MAPEADO
            try
            {
                //Vai pegar os registros novos do EAT que não passaram por tentativas de mapear
                //Registros que não estão nem no EAT_TRANS_BOLETIM e nem no EAT_TRANS_BOLETIM_NAO_MAPEADO
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().ReMapearLog1();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
        protected void btnReMapeadoCruzamento_Click(object sender, EventArgs e)
        {
            //Mapear boletins nos cruzamentos - cod_log2 > 0
            //Está na tabela EAT_TRANS_BOLETIM_NAO_MAPEADO
            try
            {
                //Vai pegar os registros novos do EAT que não passaram por tentativas de mapear
                //Registros que não estão nem no EAT_TRANS_BOLETIM e nem no EAT_TRANS_BOLETIM_NAO_MAPEADO
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().ReMapearLog1Log2();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
        //Mapear Vitimas Veiculos
        protected void btnVitimaVeiculo_Click(object sender, EventArgs e)
        {
            //Mapear boletins nos cruzamentos - cod_log2 > 0
            //Está na tabela EAT_TRANS_BOLETIM_NAO_MAPEADO
            try
            {
                //Vai pegar os registros novos do EAT que não passaram por tentativas de mapear
                //Registros que não estão nem no EAT_TRANS_BOLETIM e nem no EAT_TRANS_BOLETIM_NAO_MAPEADO
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().ReMapearLog1Log2();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
        //Refazer Mapear - troca de cod_log
        protected void btnRemapearCodLog_Click(object sender, EventArgs e)
        {
            //Mapear boletins nas vias - cod_log2 = 0
            //Está na tabela EAT_TRANS_BOLETIM_NAO_MAPEADO
            //Mapear boletins nos cruzamentos - cod_log2 > 0
            //Está na tabela EAT_TRANS_BOLETIM_NAO_MAPEADO
            try
            {
                //Vai pegar os registros do EAT que tiveram cod_log alterado e estão mapeados
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().ReMapearTrocaLog_Via();
                //Vai pegar os registros novos do EAT que tiveram cod_log alterado e estão mapeados
                //Se encontrar grava na tabela EAT_TRANS_BOLETIM e na EAT_TRANS_BOLETIM_<ano>
                //Se não encontrar localização grava no EAT_TRANS_BOLETIM_NAO_MAPEADO
                new AcidentesDAL().ReMapearTrocaLog_Cruza();
                ClientScript.RegisterClientScriptBlock(GetType(), "alert",
                "swalPadrao('Sucesso!', 'Boletins incluídos com sucesso!', 'success')", true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            CarregaStatus();
        }
    }
}