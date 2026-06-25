using System;

namespace ITProjectCostCalculator.Models;

public class Document
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    
    public string DocumentType { get; set; } = string.Empty; // "CommercialProposal" или "NMA"
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // HTML или текст
    public string? FilePath { get; set; } // Путь к сгенерированному файлу
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Связи
    public Project Project { get; set; } = null!;
}
