Imports System.Text.RegularExpressions
Imports BitMiracle.Docotic
Imports BitMiracle.Docotic.Pdf

Namespace BitMiracle.Docotic.Pdf.Samples
    Public NotInheritable Class RemoveSpecificText
        Public Shared Sub Main()
            ' NOTE:
            ' Without a license, the library won't allow you to create or read PDF documents.
            ' To get a free time-limited license key, use the form on
            ' https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE")

            Const PathToFile As String = "RemoveSpecificText.pdf"

            Using pdf = New PdfDocument("..\Sample Data\jfif3.pdf")
                Dim editor = New PdfContentEditor(pdf)

                ' Remove text using a plain string
                editor.RemoveText("JPEG File")

                ' Remove text using a regular expression
                Dim phoneRegex = New Regex("\+\d{1,3} \d{3} \d{3}-\d{4}")
                editor.RemoveText(phoneRegex)

                ' Remove selected matches by regular expression
                Dim regexWithGroup = New Regex("(\w+)\sformat", RegexOptions.IgnoreCase)
                Dim matchIndex As Integer = 0
                editor.EditText(
                    regexWithGroup,
                    Function(m)
                        matchIndex += 1
                        Dim result = New PdfTextEditResult()

                        ' Remove only the fragments captured by the first group
                        For Each s In m.Groups(1).GetSpans()
                            result.Remove(s)
                        Next

                        ' Stop after 8 matches
                        If matchIndex = 8 Then
                            result.Stop()
                        End If

                        Return result
                    End Function)

                pdf.Save(PathToFile)
            End Using

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}")

            Process.Start(New ProcessStartInfo(PathToFile) With {.UseShellExecute = True})
        End Sub
    End Class
End Namespace