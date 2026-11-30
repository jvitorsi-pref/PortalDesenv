using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class TabelasSemaforoInfo
    {
        public TabelasSemaforoInfo()
        {
        }
        public TabelasSemaforoInfo(string P_TPO_TABELA,
                            string P_CODIGO,
                            string P_NOME)

        {
            TPO_TABELA = P_TPO_TABELA;
            CODIGO = P_CODIGO;
            NOME = P_NOME;
        }
        public string TPO_TABELA { get; set; }
        public string CODIGO { get; set; }
        public string NOME { get; set; }
    }
}