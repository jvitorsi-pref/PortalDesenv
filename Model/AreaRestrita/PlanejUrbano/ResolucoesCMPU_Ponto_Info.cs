using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.PlanejUrbano
{
    // NOVO (Fase 2 - multipontos): representa um único ponto de "Localização
    // Específica" de uma resolução. Cada ponto pertence a UMA única resolução,
    // com endereço/geometria próprios (confirmado com Giácomo, 31/08/2026).
    public class ResolucoesCMPU_Ponto_Info
    {
        public ResolucoesCMPU_Ponto_Info()
        {
        }
        public ResolucoesCMPU_Ponto_Info(string pId
                                        , string pIdResolucao
                                        , string pDscLogradouro
                                        , string pCodLogradouro
                                        , string pNumLogradouro
                                        , string pNomBairro
                                        , string pDscLatitude
                                        , string pDscLongitude)
        {
            Id = pId;
            IdResolucao = pIdResolucao;
            DscLogradouro = pDscLogradouro;
            CodLogradouro = pCodLogradouro;
            NumLogradouro = pNumLogradouro;
            NomBairro = pNomBairro;
            DscLatitude = pDscLatitude;
            DscLongitude = pDscLongitude;
        }
        public string Id { get; set; }
        public string IdResolucao { get; set; }
        public string DscLogradouro { get; set; }
        public string CodLogradouro { get; set; }
        public string NumLogradouro { get; set; }
        public string NomBairro { get; set; }
        public string DscLatitude { get; set; }
        public string DscLongitude { get; set; }
        // NOVO: referência aproximada da geocodificação reversa (ex. "Rua
        // Bragança, nº 136 - Vl. Linda"), calculada no momento do clique no
        // mapa. É só informativa/aproximada - não é o endereço oficial do
        // ponto (DscLogradouro/NumLogradouro/NomBairro continuam vazios
        // para pontos cadastrados por lat/long).
        public string DscReferenciaAproximada { get; set; }
        // Não persistido - só usado no momento do Inserir para indicar ao
        // package qual método de geocodificação usar (LATLONG ou LOGNUM).
        public string TipoGeometria { get; set; }
    }
}
