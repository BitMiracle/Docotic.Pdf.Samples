using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace BitMiracle.Docotic.Pdf.Samples
{
    public static partial class ReplaceText
    {
        public static void Main()
        {
            // NOTE:
            // Without a license, the library won't allow you to create or read PDF documents.
            // To get a free time-limited license key, use the form on
            // https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE");

            const string PathToFile = "ReplaceText.pdf";

            using (var pdf = new PdfDocument(@"..\Sample Data\jfif3.pdf"))
            {
                var options = new PdfTextReplacementOptions();

                var editor = new PdfContentEditor(pdf);
                editor.EditText(PhoneOrEmailRegex(), m =>
                {
                    var result = new PdfTextEditResult();

                    foreach (var span in m.GetSpans())
                    {
                        var newText = new string('*', span.Text.Length);
                        result.Replace(span, newText, options);
                    }

                    return result;
                });

                pdf.Save(PathToFile);
            }

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}");

            Process.Start(new ProcessStartInfo(PathToFile) { UseShellExecute = true });
        }

        // The first regex group matches phone numbers, and the second matches email addresses.
        [GeneratedRegex(@"(\+\d{1,3} \d{3} \d{3}-\d{4})|([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})")]
        private static partial Regex PhoneOrEmailRegex();
    }
}
