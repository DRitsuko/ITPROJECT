using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Project
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }
    public int? CustomerId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Планирование"; // Статус проекта
    
    // Интервал выполнения
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    // Техническое задание (опционально)
    public string? TechnicalSpecification { get; set; }
    
    // Налоговая ставка (%)
    public decimal TaxRate { get; set; } = 0;
    
    // Рассчитанные поля
    public decimal BaseCost { get; set; } // Себестоимость
    public decimal CostWithMargin { get; set; } // Стоимость с маржинальностью
    public decimal NetProfit { get; set; } // Чистая прибыль
    public decimal FinalCost { get; set; } // Итоговая стоимость с налогом
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Связи
    public Workspace Workspace { get; set; } = null!;
    public Customer? Customer { get; set; }
    public ICollection<ProjectResource> Resources { get; set; } = new List<ProjectResource>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
