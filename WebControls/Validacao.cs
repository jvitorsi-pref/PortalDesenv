using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortalSiga.WebControls
{
    public class Validacao
    {
        public void DisparaMensagemErro(Page page, List<string> mensagensErro, List<string> camposErro = null)
        {
            string mensagemFinal = string.Join("<br>", mensagensErro);
            string mensagemEscapada = System.Web.HttpUtility.JavaScriptStringEncode(mensagemFinal);
            string camposJson = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(camposErro);

            ScriptManager.RegisterStartupScript(page, page.GetType(),
            "swalScript",
            "dispararSwal('" + mensagemEscapada + "', '" + camposJson + "');",
            true);
        }

        public bool ValidaTXT(Page page, TextBox campo, string Mensagem = "")
        {
            if (campo != null && string.IsNullOrWhiteSpace(campo.Text))
            {
                if (!string.IsNullOrEmpty(Mensagem))
                {
                    page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                        "Swal.fire('Atenção!', '" + Mensagem + "', 'warning');", true);
                }

                return false;
            }
            return true;
        }
        public bool ValidaDDL(Page page, DropDownList drop, string Mensagem = "")
        {
            if (drop != null && drop.SelectedIndex <= 0)
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + Mensagem + "', 'warning');", true);
                return false;
            }
            return true;
        }
        //Validação de dois campos com mensagem única
        public bool Valida_TXTouTXT(Page page, TextBox campo1, TextBox campo2, string mensagem)
        {
            if ((campo1 != null && string.IsNullOrWhiteSpace(campo1.Text)) ||
                (campo2 != null && string.IsNullOrWhiteSpace(campo2.Text)))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + mensagem + "', 'warning');", true);
                return false;
            }
            return true;
        }
        public bool Valida_TXTeTXT(Page page, TextBox campo1, TextBox campo2, string mensagem)
        {
            if ((campo1 != null && string.IsNullOrWhiteSpace(campo1.Text)) &&
                (campo2 != null && string.IsNullOrWhiteSpace(campo2.Text)))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + mensagem + "', 'warning');", true);
                return false;
            }
            return true;
        }
        //Validação de três campos com mensagem única
        public bool Valida_TXTouTXTouTXT(Page page, TextBox campo1, TextBox campo2, TextBox campo3, string mensagem)
        {
            if ((campo1 != null && string.IsNullOrWhiteSpace(campo1.Text)) ||
                (campo2 != null && string.IsNullOrWhiteSpace(campo2.Text)) ||
                (campo3 != null && string.IsNullOrWhiteSpace(campo3.Text)))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + mensagem + "', 'warning');", true);
                return false;
            }
            return true;
        }
        //Email
        public bool ValidaEMAIL(Page page, TextBox campo, string Mensagem)
        {
            if (campo == null || string.IsNullOrWhiteSpace(campo.Text))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + Mensagem + "', 'warning');", true);
                return false;
            }
            string email = campo.Text.Trim();
            // Expressão regular para e-mail básico
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', 'O e-mail informado não é válido.', 'warning');", true);
                return false;
            }
            return true;
        }

        // Data
        public bool ValidaDataTXT(Page page, TextBox campo, string Mensagem)
        {
            if (campo != null && !string.IsNullOrWhiteSpace(campo.Text))
            {
                DateTime data;
                // Verifica se está no formato dd/MM/yyyy
                if (!DateTime.TryParseExact(campo.Text, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out data))
                {
                    page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                        "Swal.fire('Atenção!', '" + Mensagem + "', 'warning');", true);
                    return false;
                }
            }
            else
            {
                page.ClientScript.RegisterStartupScript(page.GetType(), "alert",
                    "Swal.fire('Atenção!', '" + Mensagem + "', 'warning');", true);
                return false;
            }

            return true;
        }

        //Arquivo
        public bool ValidaArquivo(Page page, FileUpload fileUpload)
        {
            if (!fileUpload.HasFile)
            {
                return false;
            }

            return true;
        }
    }
}