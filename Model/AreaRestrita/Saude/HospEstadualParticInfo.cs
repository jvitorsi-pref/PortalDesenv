using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class HospEstadualParticInfo
    {
        public HospEstadualParticInfo()
        {
        }
        public HospEstadualParticInfo(string pID
                                    , string pNomHospital
                                    , string pDscEndereco
                                    , string pNumTelefone
                                    , string pDscComplemento
                                    , string pIDCategoria
                                    , string pDscSite
                                    , string pIDTipoAtendimento
                                    , string pCodBairro
                                    , string pCodLogradouro
                                    , string pNumLogradouro
                                    , string pCodSetor
                                    , string pCodQuadra
                                    , string pCodLote
                                    , string pTpoGeometria)
        {
            ID = pID;
            NomHospital = pNomHospital;
            DscEndereco = pDscEndereco;
            NumTelefone = pNumTelefone;
            DscComplemento = pDscComplemento;
            IDCategoria = pIDCategoria;
            DscSite = pDscSite;
            IDTipoAtendimento = pIDTipoAtendimento;
            CodBairro = pCodBairro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            TpoGeometria= pTpoGeometria;
        }
        public string ID { get; set; }
        public string NomHospital { get; set; }
        public string DscEndereco { get; set; }
        public string NumTelefone { get; set; }
        public string DscComplemento { get; set;  }
        public string IDCategoria { get; set; }
        public string DscSite { get; set; }
        public string IDTipoAtendimento { get; set; }
        public string CodBairro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string TpoGeometria { get; set; }
    }
}