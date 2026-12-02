Imports System.Text.RegularExpressions
Imports BitMiracle.Docotic
Imports BitMiracle.Docotic.Pdf

Namespace BitMiracle.Docotic.Pdf.Samples
    Public NotInheritable Class FindAndHighlightText
        Public Shared Sub Main()
            ' NOTE:
            ' Without a license, the library won't allow you to create or read PDF documents.
            ' To get a free time-limited license key, use the form on
            ' https://bitmiracle.com/pdf-library/download

            LicenseManager.AddLicenseData("PUT-LICENSE-HERE")

            Dim pathToFile As String = "FindAndHighlightText.pdf"

            Using pdf As New PdfDocument("..\Sample Data\jfif3.pdf")
                ' Find text fragments to highlight
                Dim regex = New Regex("JPEG\sFile\sInterchange\sFormat", RegexOptions.IgnoreCase)
                Dim matches = New List(Of PdfTextMatch)()
                Dim editor = New PdfContentEditor(pdf)
                editor.EditText(
                    regex,
                    Function(m)
                        matches.Add(m)
                        Return New PdfTextEditResult()
                    End Function)

                ' Highlight the found fragments
                Dim highlightColor = New PdfRgbColor(255, 255, 0)
                Dim pages = pdf.Pages
                For Each m In matches
                    Dim spans = m.GetSpans().ToArray()
                    If spans.Length = 0 Then
                        Continue For
                    End If

                    Dim firstSpan As PdfTextSpan = spans(0)
                    Dim page As PdfPage = pages(firstSpan.PageIndex)
                    Dim annot As PdfHighlightAnnotation = page.AddHighlightAnnotation(
                        String.Empty, firstSpan.Bounds, highlightColor)
                    If spans.Length > 1 Then
                        annot.SetTextBounds(spans.Select(Function(s) CType(s.Bounds, PdfQuadrilateral)))
                    End If

                    '' Alternatively, use vector graphics to highlight the text:
                    'page.Canvas.Brush.Color = highlightColor
                    'page.Canvas.Brush.Opacity = 25
                    'For Each s In spans
                    '    page.Canvas.DrawRectangle(s.Bounds, PdfDrawMode.Fill)
                    'Next
                Next

                pdf.Save(pathToFile)
            End Using

            Console.WriteLine($"The output is located in {Environment.CurrentDirectory}")

            Process.Start(New ProcessStartInfo(pathToFile) With {.UseShellExecute = True})
        End Sub
    End Class
End Namespace
