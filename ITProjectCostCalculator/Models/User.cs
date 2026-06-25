using System;

namespace ITProjectCostCalculator.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Персональные данные
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;

    // Рабочая область
    public int? WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }

    // Роли пользователя
    public bool IsGlobalAdmin { get; set; } // Глобальный администратор
    public bool IsCommercialDirector { get; set; } // Коммерческий директор
    public bool IsAccountant { get; set; } // Бухгалтер
    public bool IsHR { get; set; } // Кадровик
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
