using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.WebControls
{
    public static class WebEnums
    {
        public enum TipoMensagem
        {
            ExitoSalvar
          , ExitoExcluir
          , RegistroNaoEncontrado
          , NenhumRegistroNaoEncontrado
          , CampoObrigatorio
          , CampoObrigatorioTema
          , ErroSalvar
          , ErroExcluir
          , TipoNecessario
        }

    }
}