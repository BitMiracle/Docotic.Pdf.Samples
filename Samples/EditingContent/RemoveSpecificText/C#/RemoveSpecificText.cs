using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace BitMiracle.Docotic.Pdf.Samples
{
    public static partial class RemoveSpecificText
    {
        public static void Main()
        {
            // NOTE:
            // Without a license, the library won't allow you to create or read PDF documents.
            // To get a free time-limited license key, use the form on
            // https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE");

            const string PathToFile = "RemoveSpecificText.pdf";

            using (var pdf = new PdfDocument(@"..\Sample Data\jfif3.pdf"))
            {
                var editor = new PdfContentEditor(pdf);

                // Remove text using a plain string
                editor.RemoveText("JPEG File");

                // Remove text using a regular expression
                editor.RemoveText(PhoneRegex());

                // Remove selected matches by regular expression
                int matchIndex = 0;
                editor.EditText(RegexWithGroup(), m =>
                {
                    ++matchIndex;
                    var result = new PdfTextEditResult();

                    // Remove only the fragments captured by the first group
                    foreach (var s in m.Groups[1].GetSpans())
                        result.Remove(s);

                    // Stop after 8 matches
                    if (matchIndex == 8)
                        result.Stop();

                    return result;
                });

                pdf.Save(PathToFile);
            }

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}");

            Process.Start(new ProcessStartInfo(PathToFile) { UseShellExecute = true });
        }

        [GeneratedRegex(@"\+\d{1,3} \d{3} \d{3}-\d{4}")]
        private static partial Regex PhoneRegex();

        [GeneratedRegex(@"(\w+)\sformat", RegexOptions.IgnoreCase)]
        private static partial Regex RegexWithGroup();
    }
}
