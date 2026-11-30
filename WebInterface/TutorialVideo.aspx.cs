using System;
using PortalSiga.Model.AreaRestrita.Website;
using PortalSiga.OracleDAL.AreaRestrita.Website;
using PortalSiga.WebControls;

namespace WebInterface
{
    public partial class TutorialVideo : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string pID = Request.QueryString.Get("pID");
            int id;
            if (QueryStringHelper.TryGetID("pID", out id))
            {
                string strVideo = string.Empty;
                TutorialInfo Info = new TutorialDAL().Selecionar(pID);
                if (Info != null)
                {
                    strVideo += "<p class='Titulo'>" + Info.Titulo + "</p><br />";
                    strVideo += "<video class='videoTutorial' controls controlslist='nodownload' src = 'Arquivos/Tutoriais/" + Info.Url + "'></video>";
                }
                lblVideo.Text = strVideo;
            }
        }
    }
}