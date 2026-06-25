using System;
using System.Linq;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Data
{
    public static class Seeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            // Ensure a workspace exists before creating records that require it.
            var workspace = db.Workspaces.FirstOrDefault();
            if (workspace == null)
            {
                workspace = new Workspace
                {
                    CompanyName = "Default Company",
                    ManagerFullName = "Администратор",
                    ManagerPosition = "Руководитель",
                    LogoPath = string.Empty,
                    ContactPhone = "+7 (000) 000-00-00",
                    ContactEmail = "admin@example.com",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                db.Workspaces.Add(workspace);
                db.SaveChanges();
            }

            if (db.Customers.Any()) return; // already seeded

            var cust = new Customer { Workspace = workspace, Name = "ООО Ромашка", ContactPerson = "Иван Иванов", Email = "contact@romashka.example" };
            var emp = new Employee { Workspace = workspace, FullName = "Иван Иванов", CostPerHour = 50m, CostPerDay = 400m };
            var contractor = new Contractor { Workspace = workspace, Name = "Пётр Петров", CostPerHour = 60m, CostPerDay = 480m };
            var equip = new Equipment { Workspace = workspace, Name = "Сервер A", CostPerDay = 200m, CostPerHour = 30m };

            db.Customers.Add(cust);
            db.Employees.Add(emp);
            db.Contractors.Add(contractor);
            db.Equipment.Add(equip);

            // sample project
            var project = new Project
            {
                Name = "Пример проекта",
                Description = "Семпл",
                WorkspaceId = 1,
                TaxRate = 20m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var res = new ProjectResource
            {
                ResourceName = "Иван Иванов",
                ResourceType = "Employee",
                ResourceId = emp.Id,
                ServiceName = "Разработка",
                IntervalType = "Hours",
                Quantity = 100,
                CostPerUnit = emp.CostPerHour,
                Margin = 20,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            project.Resources.Add(res);

            db.Projects.Add(project);
            db.SaveChanges();
        }
    }
}
