Imports System.Text.RegularExpressions
Imports BitMiracle.Docotic
Imports BitMiracle.Docotic.Pdf

Namespace BitMiracle.Docotic.Pdf.Samples
    Public NotInheritable Class ReplaceText
        Public Shared Sub Main()
            ' NOTE:
            ' Without a license, the library won't allow you to create or read PDF documents.
            ' To get a free time-limited license key, use the form on
            ' https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE")

            Const PathToFile As String = "ReplaceText.pdf"

            Using pdf = New PdfDocument("..\Sample Data\jfif3.pdf")
                ' The first regex group matches phone numbers, and the second matches email addresses.
                Dim phoneOrEmailRegex = New Regex("(\+\d{1,3} \d{3} \d{3}-\d{4})|([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})")
                Dim options = New PdfTextReplacementOptions()

                Dim editor = New PdfContentEditor(pdf)
                editor.EditText(
                    phoneOrEmailRegex,
                    Function(m)
                        Dim result = New PdfTextEditResult()

                        For Each span In m.GetSpans()
                            Dim newText = New String("*"c, span.Text.Length)
                            result.Replace(span, newText, options)
                        Next

                        Return result
                    End Function)

                pdf.Save(PathToFile)
            End Using

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}")

            Process.Start(New ProcessStartInfo(PathToFile) With {.UseShellExecute = True})
        End Sub
    End Class
End Namespace