using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class GridSomaMateriais
    {
        public int QTDE_SERVICO { get; set; }
        public long ML { get; set; }
        public long PRETO { get; set; }
        public long BRANCO { get; set; }
        public long AZUL { get; set; }
        public long AMARELO { get; set; }
        public long VERMELHO { get; set; }
        public long VERDE { get; set; }
        public long TOTAL => PRETO + BRANCO + AZUL + AMARELO + VERMELHO + VERDE;
    }
}