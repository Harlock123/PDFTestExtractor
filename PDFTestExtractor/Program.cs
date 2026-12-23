using System;
using System.IO;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PdfTextExtractor
{
    class Program
    {
        /// <summary>"0.1.0", from the Version in the project file.</summary>
        static string Version =>
            typeof(Program).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

        static void Main(string[] args)
        {
            // Lets a build check that a published program starts.
            if (args is ["--version" or "-v"])
            {
                Console.WriteLine($"PDFTestExtractor {Version}");
                return;
            }

            if (args.Length == 0)
            {
                Console.WriteLine("Usage: PDFTestExtractor <path-to-pdf-file>");
                Console.WriteLine("       PDFTestExtractor --version");
                return;
            }

            string pdfPath = args[0];

            if (!File.Exists(pdfPath))
            {
                Console.WriteLine($"Error: File '{pdfPath}' not found.");
                return;
            }

            if (!Path.GetExtension(pdfPath).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Error: File must be a PDF.");
                return;
            }

            try
            {
                Console.WriteLine($"Extracting text from: {pdfPath}");
                string extractedText = ExtractTextFromPdf(pdfPath);

                if (string.IsNullOrWhiteSpace(extractedText))
                {
                    Console.WriteLine("No text found in the PDF or the PDF may contain only images.");
                }
                else
                {
                    Console.WriteLine("--- Extracted Text ---");
                    Console.WriteLine(extractedText);

                    // Optionally save to file
                    string outputPath = Path.ChangeExtension(pdfPath, ".txt");
                    File.WriteAllText(outputPath, extractedText, Encoding.UTF8);
                    Console.WriteLine($"\nText also saved to: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static string ExtractTextFromPdf(string pdfPath)
        {
            var textBuilder = new StringBuilder();

            using (PdfDocument document = PdfDocument.Open(pdfPath))
            {
                for (int pageNum = 1; pageNum <= document.NumberOfPages; pageNum++)
                {
                    Page page = document.GetPage(pageNum);
                    string pageText = page.Text;

                    if (!string.IsNullOrWhiteSpace(pageText))
                    {
                        textBuilder.AppendLine($"--- Page {pageNum} ---");
                        textBuilder.AppendLine(pageText);
                        textBuilder.AppendLine();
                    }
                }
            }

            return textBuilder.ToString().Trim();
        }
    }
}