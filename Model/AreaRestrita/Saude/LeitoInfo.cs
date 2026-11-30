using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class LeitoInfo
    {
        public LeitoInfo()
        {
        }
        public LeitoInfo(string pID
                        ,string pIDEquipamento      
                        ,string PNumTotLeitoIntern
                        ,string pNumTotLeitoUTI
                        ,string pDscObsLeitoUTI
                        ,string pDscTpoEquipamento
                        ,string pIDTpoEquipamento
            )
        {
            ID = pID;
            IDEquipamento = pIDEquipamento;
            NumTotLeitoIntern = PNumTotLeitoIntern;
            NumTotLeitoUTI = pNumTotLeitoUTI;
            DscObsLeitoUTI = pDscObsLeitoUTI;
            DscTpoEquipamento = pDscTpoEquipamento;
            IDTpoEquipamento = pIDTpoEquipamento;

        }
        public string ID { get; set; }
        public string IDEquipamento { get; set; }
        public string NumTotLeitoIntern { get; set; }
        public string NumTotLeitoUTI { get; set; }
        public string DscObsLeitoUTI { get; set; }
        public string DscTpoEquipamento { get; set; }
        public string IDTpoEquipamento { get; set; }
    }
}