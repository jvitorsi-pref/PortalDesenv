using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.ServicoCidadao
{
    public class LocaisAtendimentoInfo
    {
        public LocaisAtendimentoInfo()
        {
        }
        public LocaisAtendimentoInfo(  string pID
                                    , string pNomEquipamento
                                    , string pDscEndereco
                                    , string pDscComplemento
                                    , string pNomBairro
                                    , string pNumTelefone0800
                                    , string pDscHorarioAtendim
                                    , string pDscInformacaoCompl
                                    , string pDscLinkPortalServCid
                                    , string pDscLinkGuiaServ
                                    , string pNumFoneFacil
                                    , string pNumNumero
                                    , string pNumCep
                                    , string pCodSetor
                                    , string pCodQuadra
                                    , string pCodLote
                                    , string pCodBairro
                                    , string pIndAtivo
                                    , string pCodLogradouro
                                    , string pNumLogradouro
                                    , string pDscLatitude
                                    , string pDscLongitude
                                    ,string pTpoGeometria)
        {
            ID = pID;
            NomEquipamento = pNomEquipamento;
            DscEndereco = pDscEndereco;
            DscComplemento = pDscComplemento;
            NomBairro = pNomBairro;
            NumTelefone0800 = pNumTelefone0800;
            DscHorarioAtendim = pDscHorarioAtendim;
            DscInformacaoCompl = pDscInformacaoCompl;
            DscLinkPortalServCid = pDscLinkPortalServCid;
            DscLinkGuiaServ = pDscLinkGuiaServ;
            NumFoneFacil = pNumFoneFacil;
            NumNumero = pNumNumero;
            NumCep = pNumCep;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            CodBairro = pCodBairro;
            IndAtivo = pIndAtivo;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria= pTpoGeometria;
        }
        public string ID { get; set; }
        public string NomEquipamento { get; set; }
        public string DscEndereco { get; set; } 
        public string DscComplemento { get; set; }
        public string NomBairro { get; set; }
        public string NumTelefone0800 { get; set; }
        public string DscHorarioAtendim { get; set; }
        public string DscInformacaoCompl { get; set; }
        public string DscLinkPortalServCid { get; set; }
        public string DscLinkGuiaServ { get; set; }
        public string NumFoneFacil { get; set; }
        public string NumNumero { get; set; }
        public string NumCep { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string CodBairro { get; set; }
        public string  IndAtivo { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
    }
}

  