using iTextSharp.text;
using iTextSharp.text.pdf;
using System;

namespace PortalSiga.WebControls
{
    public class PageNumber : PdfPageEventHelper
    {
        PdfContentByte cb;
        PdfTemplate template;
        BaseFont bf = null;
        DateTime PrintTime = DateTime.Now;

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            base.OnOpenDocument(writer, document);
            cb = writer.DirectContent;
            template = cb.CreateTemplate(50, 50);
            bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);

            int pageN = writer.PageNumber;
            String text = "Página " + pageN.ToString() + " de ";

            float len = bf.GetWidthPoint(text, 8);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(document.PageSize.GetRight(70), document.PageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, document.PageSize.GetRight(70) + len, document.PageSize.GetBottom(30));
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);

            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText((writer.PageNumber).ToString());
            template.EndText();
        }
    }
    public class Impressao
    {

    }

}