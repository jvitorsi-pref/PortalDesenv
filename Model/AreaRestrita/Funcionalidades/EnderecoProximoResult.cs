using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Funcionalidades
{
    public class EnderecoProximoResult
    {
        public string NomeLogradouro { get; set; }
        public decimal? NumeroAproximado { get; set; }
        public string NomeBairro { get; set; }
        public decimal? DistanciaMetros { get; set; }
        public decimal? CodLogradouro { get; set; }
        public decimal? CodBairroOficial { get; set; }
        public string EnderecoFormatado { get; set; }
    }
}