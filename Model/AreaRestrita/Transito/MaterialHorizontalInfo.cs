using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    public class MaterialHorizontalInfo
    {
        public Guid TempId { get; set; }
        public int ID_OS { get; set; }
        public int ID { get; set; }
        public string Nome { get; set; }
        public string DescricaoServico { get; set; }
        public string NOM_COR { get; set; }
        public string TPO_SINALIZACAO { get; set; }
        public string TPO_MATERIAL { get; set; }
        public float NUM_QTD_SERVICO { get; set; }
        public float NUM_ML_SERVICO { get; set; }
        public float NUM_LARGURA_SERVICO { get; set; }

        public float NUM_M2_MATERIAL => NUM_ML_SERVICO * NUM_LARGURA_SERVICO; // calculado automático
    }
}