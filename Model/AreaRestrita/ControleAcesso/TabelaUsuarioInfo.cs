using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.ControleAcesso
{
    public class TabelaUsuarioInfo
    {
        public TabelaUsuarioInfo()
        {
        }
        public TabelaUsuarioInfo(string pTpoOperacao
                               , string pNomeTabela
                               , string pCodigoQGIS)

        {
            TpoOperacao = pTpoOperacao;
            NomeTabela = pNomeTabela;
            CodigoQGIS = pCodigoQGIS;
        }
        public string TpoOperacao { get; set; }
        public string NomeTabela { get; set; }
        public string CodigoQGIS { get; set; }
    }
}