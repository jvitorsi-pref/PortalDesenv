using PortalSiga.OracleDAL.AreaRestrita;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.Services;

namespace WebInterface.AreaRestrita.Webservice
{
    public partial class DadosLoteRestrito2004 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtSetor.Text = Request.QueryString.Get("pCOD_SETOR");
                txtQuadra.Text = Request.QueryString.Get("pCOD_QUADRA");
                txtLote.Text = Request.QueryString.Get("pCOD_LOTE");

                int.TryParse(txtSetor.Text, out int codSetor);
                int.TryParse(txtQuadra.Text, out int codQuadra);
                int.TryParse(txtLote.Text, out int codLote);

                lblSQL.Text = codSetor.ToString("D2") + "." + codQuadra.ToString("D3") + "." + codLote.ToString("D3");
            }
        }

        // Classes de modelo para retorno do WebMethod
        public class ItemDado
        {
            public string Título { get; set; }
            public string Valor { get; set; }
        }

        public class RetornoLoteRestrito
        {
            public List<ItemDado> ListaDados { get; set; } = new List<ItemDado>();
            public List<ItemDado> ListaRestricoes { get; set; } = new List<ItemDado>();
            public bool TemCroqui { get; set; }
        }

        [WebMethod]
        public static RetornoLoteRestrito ObterDadosLoteRestrito(int codSetor, int codQuadra, int codLote)
        {
            var retorno = new RetornoLoteRestrito();

            DataTable dt = new WebServiceFichaLoteDAL().RetornaDadosLoteRestrito(codSetor, codQuadra, codLote);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow linhaUnica = dt.Rows[0];

                foreach (DataColumn coluna in dt.Columns)
                {
                    string colNome = coluna.ColumnName;
                    string valor = linhaUnica[coluna] != DBNull.Value ? linhaUnica[coluna].ToString() : string.Empty;

                    if (colNome.StartsWith("#", StringComparison.OrdinalIgnoreCase))
                    {
                        retorno.ListaRestricoes.Add(new ItemDado { Título = colNome.Replace("#", ""), Valor = valor });
                    }
                    else
                    {
                        retorno.ListaDados.Add(new ItemDado { Título = colNome, Valor = valor });
                    }
                }
            }

            // Checagem física da existência do Croqui SVG
            try
            {
                string sSetor = codSetor.ToString("D2");
                string sQuadra = codQuadra.ToString("D3");
                string sLote = codLote.ToString("D3");
                string strArquivo = sSetor + "/" + sSetor + sQuadra + sLote + ".svg";
                string caminho = "D://SITES//PORTAL//CROQUI//Setor" + strArquivo;

                retorno.TemCroqui = File.Exists(caminho);
            }
            catch
            {
                retorno.TemCroqui = false;
            }

            return retorno;
        }
    }
}