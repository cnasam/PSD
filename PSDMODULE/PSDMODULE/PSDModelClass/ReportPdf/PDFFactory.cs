using iText.Html2pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSDMODULE.PSDModelClass.ReportPdf
{
    public class PDFFactory
    {

        public static void ConvertHtmlToPDFFile(string htmlDocument, string pdfFilePath)
        {

            // Create a FileStream to write the output PDF
            using (FileStream outputStream = new FileStream(pdfFilePath, FileMode.Create))
            {
                // Use iText.Html2pdf library to convert HTML to PDF
                HtmlConverter.ConvertToPdf(htmlDocument, outputStream);
            }

        }

        public static Byte[] ConvertHtmlToPDFStream(string htmlDocument)
        {
            // Create a FileStream to write the output PDF
            using (MemoryStream outputStream = new MemoryStream())
            {
                // Use iText.Html2pdf library to convert HTML to PDF
                HtmlConverter.ConvertToPdf(htmlDocument, outputStream);
                return outputStream.ToArray();
            }

        }
    }
}
