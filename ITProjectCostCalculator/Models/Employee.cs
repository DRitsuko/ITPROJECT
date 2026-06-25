using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Employee
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }

    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = "ГПХ";
    public string UnitOfMeasure { get; set; } = "days";
    public string ServiceName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    // Расчет стоимости за единицу времени
    public decimal MonthlySalary { get; set; }
    public decimal TaxRate { get; set; }
    public decimal CostPerHour { get; set; }
    public decimal CostPerDay { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Связи
    public Workspace Workspace { get; set; } = null!;
    public ICollection<ProjectResource> ProjectResources { get; set; } = new List<ProjectResource>();
}
