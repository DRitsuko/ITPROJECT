using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Contractor
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty; // Для физ. лиц
    public string LegalForm { get; set; } = string.Empty; // ООО, ИП и т.д.
    public string ContractorType { get; set; } = "ИП";
    public string INN { get; set; } = string.Empty; // Индивидуальный номер налогоплательщика
    public string ContactPerson { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "hours";
    public string ServiceName { get; set; } = string.Empty;
    public decimal TaxRate { get; set; }
    public string Notes { get; set; } = string.Empty;

    // Расчет стоимости
    public decimal CostPerHour { get; set; }
    public decimal CostPerDay { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Связи
    public Workspace Workspace { get; set; } = null!;
    public ICollection<ProjectResource> ProjectResources { get; set; } = new List<ProjectResource>();
}
