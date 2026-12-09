using Awazira.Pdf;
using Awazira.Pdf.Extract;
using Awazira.Pdf.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rotativa.AspNetCore.Tests
{
    public class PdfTester
    {
        private byte[] pdfContent;
        private string pdfText;
        private PdfFile pdfFile;

        public bool PdfIsValid { get; set; }
        public Exception PdfException { get; set; }

        public void LoadPdf(byte[] pdfcontent)
        {
            try
            {
                this.pdfFile = PdfFile.Open(pdfcontent);
                var parser = new PDFParser();
                var parsed = parser.ExtractTextFromPDFBytes(pdfcontent);
                this.PdfIsValid = true;
            }
            catch (PdfParseException ex)
            {
                this.PdfException = ex;
                this.PdfIsValid = false;
            }
        }

        public bool PdfContains(string text)
        {
            var extractor = new PdfExtractor(this.pdfFile);

            for (int page = 0; page < extractor.PageCount; page++)
            {
                string currentText = extractor.GetPage(page).GetText(TextMode.ContentOrder);

                currentText = Encoding.UTF8.GetString(ASCIIEncoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(currentText)));
                // Some wkhtmltopdf builds (e.g. macOS) separate words with tabs, so compare on normalized whitespace.
                currentText = Regex.Replace(currentText, @"\s+", " ");
                if (currentText.Contains(text))
                    return true;
            }
            return false;
        }
    }
}
