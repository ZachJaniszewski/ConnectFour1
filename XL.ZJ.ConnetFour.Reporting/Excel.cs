using ClosedXML.Excel;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.IO;

namespace XL.ZJ.ConnetFour.Reporting
{
    public static class Excel
    {
        public static void Export(string filename, string[,] data)
        {
            try
            {
                //paths
                string fullExcelPath = Path.GetFullPath(filename);
                string directory = Path.GetDirectoryName(fullExcelPath);
                string excelFilename = Path.GetFileName(fullExcelPath);
                string pdfFilename = Path.ChangeExtension(excelFilename, ".pdf");
                string fullPdfPath = Path.Combine(directory, pdfFilename);

                Console.WriteLine("DEBUG: Using the following paths:");
                Console.WriteLine($"Input filename: {filename}");
                Console.WriteLine($"Full Excel path: {fullExcelPath}");
                Console.WriteLine($"Directory: {directory}");
                Console.WriteLine($"PDF filename: {pdfFilename}");
                Console.WriteLine($"Full PDF path: {fullPdfPath}");

                // Create and save Excel file
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.AddWorksheet("Data");

                    // Get dimensions of the data array
                    int rows = data.GetLength(0);
                    int cols = data.GetLength(1);

                    // Fill Excel data
                    for (int iRow = 0; iRow < rows; iRow++)
                    {
                        for (int iCol = 0; iCol < cols; iCol++)
                        {
                            ws.Cell(iRow + 1, iCol + 1).Value = data[iRow, iCol] ?? string.Empty;
                        }
                    }

                    Console.WriteLine($"Saving Excel file to: {fullExcelPath}");
                    wb.SaveAs(fullExcelPath);
                    Console.WriteLine("Excel file saved successfully");
                }

                try
                {
                    Console.WriteLine($"Creating PDF file at: {fullPdfPath}");
                    using (var writer = new PdfWriter(fullPdfPath))
                    using (var pdf = new PdfDocument(writer))
                    using (var document = new Document(pdf))
                    {
                        document.Add(new Paragraph("Data Export")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(16));

                        document.Add(new Paragraph("Generated: " + DateTime.Now.ToString())
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(10));

                        document.Add(new Paragraph("\n"));

                        // Simple table
                        var table = new Table(data.GetLength(1));

                        // Add data
                        for (int i = 0; i < data.GetLength(0); i++)
                        {
                            for (int j = 0; j < data.GetLength(1); j++)
                            {
                                table.AddCell(new Cell().Add(new Paragraph(data[i, j] ?? "")));
                            }
                        }

                        document.Add(table);
                    }
                    Console.WriteLine("PDF created successfully");
                }
                catch (Exception pdfEx)
                {
                    Console.WriteLine($"Error creating PDF: {pdfEx.Message}");
                    Console.WriteLine($"PDF Error stack trace: {pdfEx.StackTrace}");

                    
                    try
                    {
                        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        string desktopPdfPath = Path.Combine(desktopPath, pdfFilename);

                        Console.WriteLine($"Trying alternative location: {desktopPdfPath}");

                        using (var writer = new PdfWriter(desktopPdfPath))
                        using (var pdf = new PdfDocument(writer))
                        using (var document = new Document(pdf))
                        {
                            document.Add(new Paragraph("Data Export (Backup)"));
                            document.Add(new Paragraph("This is a backup PDF saved to desktop due to errors."));

                            // Simple table
                            var table = new Table(data.GetLength(1));
                            for (int i = 0; i < data.GetLength(0); i++)
                            {
                                for (int j = 0; j < data.GetLength(1); j++)
                                {
                                    table.AddCell(new Cell().Add(new Paragraph(data[i, j] ?? "")));
                                }
                            }
                            document.Add(table);
                        }

                        Console.WriteLine($"Backup PDF created at: {desktopPdfPath}");
                    }
                    catch (Exception backupEx)
                    {
                        Console.WriteLine($"Failed to create backup PDF: {backupEx.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Main error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }
    }
}