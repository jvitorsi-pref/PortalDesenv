using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model.AreaRestrita.Metadados
{
    public class MetadadoViewInfo
    {
        public MetadadoViewInfo()
        {
        }
        public MetadadoViewInfo(string pId
                               , string pNomeView
                               , string pIdMetadado)
        {
            Id = pId;
            NomeView = pNomeView;
            IdMetadado = pIdMetadado;
        }
        public string Id { get; set; }
        public string NomeView { get; set; }
        public string IdMetadado { get; set; }
    }
}