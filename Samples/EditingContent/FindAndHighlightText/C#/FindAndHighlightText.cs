using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace BitMiracle.Docotic.Pdf.Samples
{
    public static partial class FindAndHighlightText
    {
        public static void Main()
        {
            // NOTE:
            // Without a license, the library won't allow you to create or read PDF documents.
            // To get a free time-limited license key, use the form on
            // https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE");

            string pathToFile = "FindAndHighlightText.pdf";

            using (var pdf = new PdfDocument(@"..\Sample Data\jfif3.pdf"))
            {
                // Find text fragments to highlight
                var matches = new List<PdfTextMatch>();
                var editor = new PdfContentEditor(pdf);
                editor.EditText(Expression(), m =>
                {
                    matches.Add(m);
                    return new PdfTextEditResult();
                });

                // Highlight the found fragments
                var highlightColor = new PdfRgbColor(255, 255, 0);
                var pages = pdf.Pages;
                foreach (var m in matches)
                {
                    var spans = m.GetSpans().ToArray();
                    if (spans.Length == 0)
                        continue;

                    PdfTextSpan firstSpan = spans[0];
                    PdfPage page = pages[firstSpan.PageIndex];
                    PdfHighlightAnnotation annot = page.AddHighlightAnnotation(
                        string.Empty, firstSpan.Bounds, highlightColor);
                    if (spans.Length > 1)
                        annot.SetTextBounds(spans.Select(s => (PdfQuadrilateral)s.Bounds));

                    //// Alternatively, use vector graphics to highlight the text:
                    //page.Canvas.Brush.Color = highlightColor;
                    //page.Canvas.Brush.Opacity = 25;
                    //foreach (var s in spans)
                    //    page.Canvas.DrawRectangle(s.Bounds, PdfDrawMode.Fill);
                }

                pdf.Save(pathToFile);
            }

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}");

            Process.Start(new ProcessStartInfo(pathToFile) { UseShellExecute = true });
        }

        [GeneratedRegex(@"JPEG\sFile\sInterchange\sFormat", RegexOptions.IgnoreCase)]
        private static partial Regex Expression();
    }
}
