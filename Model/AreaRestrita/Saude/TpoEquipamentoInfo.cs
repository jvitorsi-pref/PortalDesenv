using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class TpoEquipamentoInfo
    {
        public TpoEquipamentoInfo()
        {
        }
        public TpoEquipamentoInfo(string pID
            ,string pIdEquipamento
            ,string pIdTpoEquipamento
            ,string pDscTpoEquipamento

            )
        {
            ID = pID;
            IdEquipamento = pIdEquipamento;
            IdTpoEquipamento = pIdTpoEquipamento;
            DscTpoEquipamento = pDscTpoEquipamento;                                                                                                                                                                                                                             
        }
        public string ID { get; set; }
        public string IdEquipamento { get; set; }
        public string IdTpoEquipamento { get; set; }
        public string DscTpoEquipamento { get; set; }
    }
}