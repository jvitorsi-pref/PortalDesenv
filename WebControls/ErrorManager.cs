using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortalSiga.WebControls
{
    public class ErrorManager
    {
        public static void TratarError(Exception ex, System.Web.UI.Page pPagina)
        {
            WebUtil.Alert(ex.Message, pPagina);
        }
    }
}
