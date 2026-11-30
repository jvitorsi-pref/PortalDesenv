using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class BaseSAMUInfo
    {
        public BaseSAMUInfo()
        {
        }
        public BaseSAMUInfo(  string pID
                            , string pNomEquipamento
                            , string pNomDiretorClinico
                            , string pIdGestao
                            , string pIdFluxoClientela
                            , string pNumTelefone
                            , string pIdHorarioFuncionamento
                            , string pTpoAmbulancia1
                            , string pTpoAmbulancia2
                            , string pNomLog
                            , string pCodLog
                            , string pNumLog
                            , string pCodBairro
                            , string pCodSetor
                            , string pCodQuadra
                            , string pCodLote
                            , string pDscLatitute
                            , string pDscLongitude
                            , string pIndAtivo
                            , string pTpoGeometria)
        {
            ID = pID;
            NomEquipamento = pNomEquipamento;
            NomDiretorClinico = pNomDiretorClinico;
            IdGestao = pIdGestao;
            IdFluxoClientela = pIdFluxoClientela;
            NumTelefone = pNumTelefone;
            IdHorarioFuncionamento = pIdHorarioFuncionamento;
            TpoAmbulancia1 = pTpoAmbulancia1;
            TpoAmbulancia2 = pTpoAmbulancia2;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLog = pNumLog;
            CodBairro = pCodBairro;
            CodSetor = pCodSetor;
            CodQuadra = pCodQuadra;
            CodLote = pCodLote;
            DscLatitute = pDscLatitute;
            DscLongitude = pDscLongitude;
            IndAtivo = pIndAtivo;
            TpoGeometria = pTpoGeometria;
        }

        public string ID { get; set; }
        public string NomEquipamento { get; set; }
        public string NomDiretorClinico { get; set; }
        public string IdGestao { get; set; }
        public string IdFluxoClientela { get; set; }
        public string NumTelefone { get; set; }
        public string IdHorarioFuncionamento { get; set; }
        public string TpoAmbulancia1 { get; set; }
        public string TpoAmbulancia2 { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string CodBairro { get; set; }
        public string CodSetor { get; set; }
        public string CodQuadra { get; set; }
        public string CodLote { get; set; }
        public string DscLatitute { get; set; }
        public string DscLongitude { get; set; }
        public string IndAtivo { get; set; }
        public string TpoGeometria { get; set; }
    }
}