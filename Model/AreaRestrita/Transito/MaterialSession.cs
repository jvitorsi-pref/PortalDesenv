using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.Model.AreaRestrita.Transito
{
    [Serializable]
    public class MaterialSession
    {
        public int Id { get; set; } // 0 para novos, > 0 para existentes no banco
        public string Guid { get; set; } // Identificador único para controle na session
        public string DscServico { get; set; }
        public string Cor { get; set; }
        public string TpoMaterial { get; set; }
        public float Qtd { get; set; }
        public float Ml { get; set; }
        public float Largura { get; set; }
        public float M2 { get; set; }
        public bool Excluido { get; set; } // Para marcar itens do banco que devem ser excluídos
        public bool Editado { get; set; } // Para marcar itens do banco que foram alterados
    }
}