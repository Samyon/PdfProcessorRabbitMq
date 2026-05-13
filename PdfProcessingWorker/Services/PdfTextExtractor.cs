
using UglyToad.PdfPig;

namespace PdfProcessingWorker.Services;

public class PdfTextExtractor 
{
    public string GetTextFromPdf(string filePath)
    {
        using var pdf = PdfDocument.Open(filePath);

        var allLines = new List<string>();

        foreach (var page in pdf.GetPages())
        {
            var lines = page.GetWords()
                .GroupBy(w => Math.Round(w.BoundingBox.Bottom, 1))
                .OrderByDescending(g => g.Key)
                .Select(g => string.Join(" ",
                    g.OrderBy(w => w.BoundingBox.Left)
                     .Select(w => w.Text)))
                .ToList();

            allLines.AddRange(lines);
        }

        return string.Join("\n", allLines);

    }
}
