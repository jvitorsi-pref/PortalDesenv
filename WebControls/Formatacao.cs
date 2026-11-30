namespace PortalSiga.WebControls
{
    public class Formatacao
    {
        public string FormataCoordenadas(string pTexto)
        {
            pTexto = pTexto.Replace(".", ",");

            // Verifica se há um "-" antes do número
            if (pTexto.IndexOf('-') != 0 && pTexto.IndexOf(',') == 0)
            {
                pTexto = "-" + pTexto.Substring(1);
            }

            return pTexto;
        }
    }
}