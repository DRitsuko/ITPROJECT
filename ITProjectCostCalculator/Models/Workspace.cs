using System;
using System.Collections.Generic;

namespace ITProjectCostCalculator.Models;

public class Workspace
{
    public int Id { get; set; }
    
    // Основные настройки системы
    public string CompanyName { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string ManagerFullName { get; set; } = string.Empty;
    public string ManagerPosition { get; set; } = string.Empty;
    public string LogoPath { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Связи
    public ICollection<WorkspaceUser> WorkspaceUsers { get; set; } = new List<WorkspaceUser>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Contractor> Contractors { get; set; } = new List<Contractor>();
    public ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
}

public class WorkspaceUser
{
    public int Id { get; set; }
    public int WorkspaceId { get; set; }
    public int UserId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
}
