using PortalSiga.OracleDAL.AreaRestrita;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services;

namespace WebInterface
{
    public partial class DadosLotePublico2004 : System.Web.UI.Page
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

                // Os dados não são carregados aqui para a página abrir instantaneamente no modal
            }
        }

        // Classes de modelo para retorno JSON
        public class ItemDado
        {
            public string TITULO { get; set; }
            public string VALOR { get; set; }
        }

        public class RetornoLote
        {
            public List<ItemDado> ListaDados { get; set; } = new List<ItemDado>();
            public List<ItemDado> ListaRestricoes { get; set; } = new List<ItemDado>();
        }

        [WebMethod]
        public static RetornoLote ObterDadosLote(int codSetor, int codQuadra, int codLote)
        {
            var retorno = new RetornoLote();

            // Método DAL específico da versão 2004
            DataTable dt = new WebServiceFichaLoteDAL().RetornaDadosLotePublico(codSetor, codQuadra, codLote);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow linhaUnica = dt.Rows[0];

                foreach (DataColumn coluna in dt.Columns)
                {
                    string colNome = coluna.ColumnName;
                    string valor = linhaUnica[coluna] != DBNull.Value ? linhaUnica[coluna].ToString() : string.Empty;

                    if (!colNome.StartsWith("#"))
                    {
                        retorno.ListaDados.Add(new ItemDado { TITULO = colNome, VALOR = valor });
                    }
                    else
                    {
                        retorno.ListaRestricoes.Add(new ItemDado { TITULO = colNome.Replace("#", ""), VALOR = valor });
                    }
                }
            }

            return retorno;
        }
    }
}