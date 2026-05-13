namespace SharedLib.Models;

public class Document
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string Status { get; set; }
    public string? ExtractedText { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? ErrorMessage{ get; set; }
}

