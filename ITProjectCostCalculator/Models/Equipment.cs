using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Equipment
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string AcquisitionType { get; set; } = "Собственное";
    public decimal OperatingCost { get; set; }
    public string UnitOfMeasure { get; set; } = "hours";
    public string ServiceName { get; set; } = string.Empty;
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
