using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Educacao
{
    
    public class EduRelatoriosInfo
    {
        public EduRelatoriosInfo()
        {
        }
        
        public string Id { get; set; }
        public string NomEquipamento { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string IndFuncionamento { get; set; }
        public string IndTpoEquipamento { get; set; }
        public string DscEnsino { get; set; }
        public string IndAtivo { get; set; }
        public string Endereco { get; set; } 
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        

        public string IndFuncSeg { get; set; }
        public string IndFuncTer { get; set; }
        public string IndFuncQua { get; set; }
        public string IndFuncQui { get; set; }
        public string IndFuncSex { get; set; }
        public string IndFuncSab { get; set; }
        public string IndFuncDom { get; set; }
        

        public string NumCapacidTotal { get; set; }
        public string NumVagasDisp { get; set; }
        public string NumListaEspera { get; set; }
        public string NumPreCapacidTotal { get; set; }
        public string NumFund_1_CapacTotal { get; set; }
        public string NumPreVagasDisp { get; set; }
        public string NumFund_1_VagasDisp { get; set; }
        public string NumClasses { get; set; }
        public string NumCapacidClasse { get; set; }
        

        public string NumCie { get; set; }
        public string CodIe { get; set; }
        public string NomSigla { get; set; }
        public string DscCategoria { get; set; }
        public string DscEmec { get; set; }
        public string DscCompl { get; set; }
    }
}