using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Logging;
using PdfSharp.Pdf;
using Proxoft.DocxToPdf.Builders;
using Proxoft.DocxToPdf.Documents;
using Proxoft.DocxToPdf.Layouts.Pages;
using Proxoft.DocxToPdf.LayoutsBuilders;
using Proxoft.DocxToPdf.LayoutsRendering;

namespace Proxoft.DocxToPdf;

public class PdfGeneratorV2
{
    public byte[] CreatePdf(Stream docxStream, ILogger logger)
    {
        try
        {
            using WordprocessingDocument docx = WordprocessingDocument.Open(docxStream, isEditable: false);
            DocumentModel dm = docx.CreateDocumentModel();
            PageLayout[] pages = new LayoutBuilder().CreatePages(dm);

            using PdfDocument pdfDocument = LayoutRenderer.CreatePdf(pages, new RenderOptions());
            using MemoryStream ms = new();
            pdfDocument.Save(ms);

            return ms.ToArray();
        }
        catch(Exception ex)
        {
            logger.LogError(ex, "Failed to create Pdf");
            return [];
        }
    }
}
