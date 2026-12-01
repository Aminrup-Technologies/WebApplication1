using System;
using System.IO;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace WebApplication1.bussiness.production
{
    public partial class lms_certificate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!LmsStore.EnsureLoggedIn(this)) return;
            int certificateId;
            if (!int.TryParse(Request.QueryString["id"], out certificateId))
            {
                WriteText("Certificate not found.");
                return;
            }
            LmsCertificateInfo info = LmsStore.Certificate(certificateId, LmsStore.CurrentWorkman(this), LmsStore.CanAdminister());
            if (info == null)
            {
                WriteText("Certificate not found.");
                return;
            }
            WritePdf(info);
        }

        private void WriteText(string message)
        {
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write(message);
            Response.End();
        }

        private void WritePdf(LmsCertificateInfo info)
        {
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "inline;filename=" + info.CertificateNo + ".pdf");
            using (MemoryStream stream = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4.Rotate(), 48f, 48f, 56f, 48f);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();
                Font titleFont = new Font(Font.FontFamily.TIMES_ROMAN, 28, Font.BOLD, new BaseColor(22, 68, 110));
                Font bodyFont = new Font(Font.FontFamily.TIMES_ROMAN, 16, Font.NORMAL, BaseColor.BLACK);
                Font smallFont = new Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL, new BaseColor(80, 80, 80));
                Paragraph title = new Paragraph("Certificate of Completion", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);
                doc.Add(new Paragraph(" "));
                Paragraph line = new Paragraph("This certifies that", bodyFont);
                line.Alignment = Element.ALIGN_CENTER;
                doc.Add(line);
                Paragraph name = new Paragraph(info.EmployeeName, new Font(Font.FontFamily.TIMES_ROMAN, 22, Font.BOLD, BaseColor.BLACK));
                name.Alignment = Element.ALIGN_CENTER;
                doc.Add(name);
                Paragraph code = new Paragraph(info.WorkmanSL + (string.IsNullOrWhiteSpace(info.Designation) ? "" : "  ·  " + info.Designation), smallFont);
                code.Alignment = Element.ALIGN_CENTER;
                doc.Add(code);
                doc.Add(new Paragraph(" "));
                string subject = info.Scope == "Topic"
                    ? "has passed the topic \"" + info.TopicName + "\" in the course \"" + info.CourseName + "\"."
                    : "has passed every active topic in the course \"" + info.CourseName + "\".";
                Paragraph body = new Paragraph(subject, bodyFont);
                body.Alignment = Element.ALIGN_CENTER;
                doc.Add(body);
                Paragraph score = new Paragraph("Score: " + info.ScorePercent.ToString() + "%     Issued: " + info.IssuedOn.ToString("dd MMM yyyy"), bodyFont);
                score.Alignment = Element.ALIGN_CENTER;
                doc.Add(score);
                doc.Add(new Paragraph(" "));
                Paragraph number = new Paragraph(info.CertificateNo, smallFont);
                number.Alignment = Element.ALIGN_CENTER;
                doc.Add(number);
                doc.Close();
                Response.BinaryWrite(stream.ToArray());
            }
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}
