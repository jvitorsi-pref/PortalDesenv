using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Saude
{
    public class EquipamentoInfo
    {
        public EquipamentoInfo()
        {
        }
        public EquipamentoInfo(string pID
                              , string pNomEquipamento
                              , string pFluxoClientela
                              , string pHorarioFuncionam
                              , string pDscEndereco
                              , string pNumTelefone
                              , string pGestao
                              , string pNumRamal
                              , string pCodBairro
                              , string pIndSituacao
                              , string pCodLogradouro
                              , string pNomLogradouro
                              , string pNumLogradouro
                              , string pDscLatitude
                              , string pDscLongitude
                              , string pTpoGeometria)

        {
            ID = pID;
            NomEquipamento = pNomEquipamento;
            FluxoClientela = pFluxoClientela;
            HorarioFuncionam = pHorarioFuncionam;
            DscEndereco = pDscEndereco; 
            NumTelefone = pNumTelefone;
            Gestao = pGestao;
            NumRamal = pNumRamal;   
            CodBairro = pCodBairro;
            IndSituacao = pIndSituacao;
            CodLogradouro = pCodLogradouro;
            NomLogradouro = pNomLogradouro;
            NumLogradouro = pNumLogradouro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
            TpoGeometria = pTpoGeometria;

        }
            public string ID { get; set; }
            public string NomEquipamento { get; set; }
            public string FluxoClientela { get; set; }
            public string HorarioFuncionam { get; set; }
            public string DscEndereco { get; set; }
            public string NumTelefone { get; set; }
            public string Gestao { get; set; }
            public string NumRamal { get; set; }
            public string CodBairro { get; set; }
            public string IndSituacao { get; set; }
            public string CodLogradouro { get; set; }
            public string NomLogradouro { get; set; }
            public string NumLogradouro { get; set; }
            public string DscLatitude { get; set; }
            public string DscLongitude { get; set; }
            public string TpoGeometria { get; set; }


    }   
          
}