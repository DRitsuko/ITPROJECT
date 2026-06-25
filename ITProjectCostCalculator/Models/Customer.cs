using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Customer
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string CustomerType { get; set; } = "ЮЛ";
    public string INN { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Связи
    public Workspace Workspace { get; set; } = null!;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
