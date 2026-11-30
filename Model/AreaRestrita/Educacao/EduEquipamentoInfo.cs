using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Educacao
{
    public class EduEquipamentoInfo
    {
        public EduEquipamentoInfo()
        {
        }
        public EduEquipamentoInfo(string pId
                                , string pNomEquipamento
                                , string pNumTelefone
                                , string pDscEmail
                                , string pIndTpoEquipamento
                                , string pIndTpoEnsino
                                , string pIndAtivo
                                , string pCodBairro
                                , string pNomLog
                                , string pCodLog
                                , string pNumLog
                                , string pNumCie
                                , string pCodIe
                                , string pNomSigla
                                , string pDscCategoria
                                , string pDscEmec
                                , string pDscCompl
                                , string pNumCapacidTotal
                                , string pNumPreCapacidTotal
                                , string pNumFundCapacTotal
                                , string pNumPreVagasDisp
                                , string pNumFundVagasDisp
                                , string pNumVagasDisp
                                , string pNumListaEspera
                                , string pNumClasses
                                , string pNumCapacidClasse
                                , string pDscLatitude
                                , string pDscLongitude
                                , string pDscFunc
                                , string pDscFuncSeg
                                , string pDscFuncTer
                                , string pDscFuncQua
                                , string pDscFuncQui
                                , string pDscFuncSex
                                , string pDscFuncSab
                                , string pDscFuncDom
                                ,string pCepDigital
                                , string pTpoGeometria)

        {
            Id = pId;
            NomEquipamento = pNomEquipamento;
            NumTelefone = pNumTelefone;
            DscEmail = pDscEmail;
            IndTpoEquipamento = pIndTpoEquipamento;
            IndTpoEnsino = pIndTpoEnsino;
            IndAtivo = pIndAtivo;
            CodBairro = pCodBairro;
            NomLog = pNomLog;
            CodLog = pCodLog;
            NumLog = pNumLog;
            NumCie = pNumCie;
            CodIe = pCodIe;
            NomSigla = pNomSigla;
            DscCategoria = pDscCategoria;
            DscEmec = pDscEmec;
            DscCompl = pDscCompl;
            NumCapacidTotal = pNumCapacidTotal;
            NumPreCapacidTotal = pNumPreCapacidTotal;
            NumFundCapacTotal = pNumFundCapacTotal;
            NumPreVagasDisp = pNumPreVagasDisp;
            NumFundVagasDisp = pNumFundVagasDisp;
            NumVagasDisp = pNumVagasDisp;
            NumListaEspera = pNumListaEspera;
            NumClasses = pNumClasses;
            NumCapacidClasse = pNumCapacidClasse;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            DscFunc = pDscFunc;
            DscFuncSeg = pDscFuncSeg;
            DscFuncTer = pDscFuncTer;
            DscFuncQua = pDscFuncQua;
            DscFuncQui = pDscFuncQui;
            DscFuncSex = pDscFuncSex;
            DscFuncSab = pDscFuncSab;
            DscFuncDom = pDscFuncDom;
            TpoGeometria = pTpoGeometria;
            CepDigital = pCepDigital;
        }
        public string Id { get; set; }
        public string NomEquipamento { get; set; }
        public string NumTelefone { get; set; }
        public string DscEmail { get; set; }
        public string IndTpoEquipamento { get; set; }
        public string IndTpoEnsino { get; set; }
        public string IndAtivo { get; set; }
        public string CodBairro { get; set; }
        public string NomLog { get; set; }
        public string CodLog { get; set; }
        public string NumLog { get; set; }
        public string NumCie { get; set; }
        public string CodIe { get; set; }
        public string NomSigla { get; set; }
        public string DscCategoria { get; set; }
        public string DscEmec { get; set; }
        public string DscCompl { get; set; }
        public string NumCapacidTotal { get; set; }
        public string NumPreCapacidTotal { get; set; }
        public string NumFundCapacTotal { get; set; }
        public string NumPreVagasDisp { get; set; }
        public string NumFundVagasDisp { get; set; }
        public string NumVagasDisp { get; set; }
        public string NumListaEspera { get; set; }
        public string NumClasses { get; set; }
        public string NumCapacidClasse { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        public string TpoGeometria { get; set; }
        public string DscFunc { get; set; }
        public string DscFuncSeg { get; set; }
        public string DscFuncTer { get; set; }
        public string DscFuncQua { get; set; }
        public string DscFuncQui { get; set; }
        public string DscFuncSex { get; set; }
        public string DscFuncSab { get; set; }
        public string DscFuncDom { get; set; }
        public string CepDigital { get; set; }

    }
}