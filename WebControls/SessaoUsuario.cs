using System.Web;

namespace PortalSiga.WebControls
{
    public static class SessaoUsuario
    {
        private const string ChaveLoginUsuario = "LoginUsuario";
        private const string ChaveSenhaUsuario = "SenhaUsuario";
        private const string ChaveNomeUsuario = "NomeUsuario";
        private const string ChaveEmailUsuario = "EmailUsuario";
        private const string ChaveTipoConexao = "TipoConexao";
        private const string ChaveTrocarSenha = "PrecisaTrocarSenha";
        private const string ChavePermissoesTelas = "PermissoesTelas";
        private const string ChaveMsgAlertaCurso = "MsgAlertaCurso";

        public static string LoginUsuario
        {
            get => HttpContext.Current.Session[ChaveLoginUsuario] as string;
            set => HttpContext.Current.Session[ChaveLoginUsuario] = value;
        }
        public static string SenhaUsuario
        {
            get => HttpContext.Current.Session[ChaveSenhaUsuario] as string;
            set => HttpContext.Current.Session[ChaveSenhaUsuario] = value;
        }
        public static string NomeUsuario
        {
            get => HttpContext.Current.Session[ChaveNomeUsuario] as string;
            set => HttpContext.Current.Session[ChaveNomeUsuario] = value;
        }
        public static string EmailUsuario
        {
            get => HttpContext.Current.Session[ChaveEmailUsuario] as string;
            set => HttpContext.Current.Session[ChaveEmailUsuario] = value;
        }
        public static string TrocarSenha
        {
            get => HttpContext.Current.Session[ChaveTrocarSenha] as string;
            set => HttpContext.Current.Session[ChaveTrocarSenha] = value;
        }
        public static string PermissoesTelas
        {
            get => HttpContext.Current.Session[ChavePermissoesTelas] as string;
            set => HttpContext.Current.Session[ChavePermissoesTelas] = value;
        }
        public static string TipoConexao
        {
            get => HttpContext.Current.Session[ChaveTipoConexao] as string;
            set => HttpContext.Current.Session[ChaveTipoConexao] = value;
        }
        public static string MsgAlertaCurso
        {
            get => HttpContext.Current.Session[ChaveMsgAlertaCurso] as string;
            set => HttpContext.Current.Session[ChaveMsgAlertaCurso] = value;
        }
    }
}