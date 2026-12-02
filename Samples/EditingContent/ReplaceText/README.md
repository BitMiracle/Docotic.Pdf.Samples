# Replace text in PDF documents in C# and VB.NET
This sample demonstrates how to replace specific text in PDF documents using [Docotic.Pdf library](https://bitmiracle.com/pdf-library/).

## Description

Use the [PdfContentEditor.EditText](https://api.docotic.com/pdfcontenteditor-edittext) method to find and replace searchable text using a regular expression.

The [PdfTextMatch class](https://api.docotic.com/pdftextmatch) corresponds to the .NET `Match` class from the `System.Text.RegularExpressions` namespace. You can replace entire matches, individual groups or captures.

This sample masks phone numbers and email addresses with asterisks (\*).

## See also
* [Get free time-limited license key](https://bitmiracle.com/pdf-library/download)
* [Remove specific text](/Samples/EditingContent/RemoveSpecificText) sample
* [Remove all searchable text](/Samples/EditingContent/RemoveAllText) sample
* [Remove painted images](/Samples/EditingContent/RemovePaintedImages) sample
* Other [PDF editing features](https://bitmiracle.com/pdf-library/edit/) for your C# and VB.NET solutions