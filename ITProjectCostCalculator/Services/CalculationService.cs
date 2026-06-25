using System;
using System.Linq;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Services
{
    public class CalculationService
    {
        public decimal CalculateUnitCost(ProjectResource resource, Employee? employee = null, Contractor? contractor = null, Equipment? equipment = null)
        {
            if (resource == null) throw new ArgumentNullException(nameof(resource));

            if (resource.ResourceType == "Employee" && employee != null)
            {
                if (resource.IntervalType == "Days")
                {
                    var workingDays = GetWorkingDays(resource.StartDate, resource.EndDate);
                    var monthlyCostValue = employee.MonthlySalary * (1 + employee.TaxRate / 100m);
                    var dailyCost = workingDays > 0 ? monthlyCostValue / workingDays : monthlyCostValue;
                    return dailyCost;
                }

                var monthlyCostValueForHours = employee.MonthlySalary * (1 + employee.TaxRate / 100m);
                var hoursInMonth = 160m;
                return monthlyCostValueForHours / hoursInMonth;
            }

            if (resource.ResourceType == "Contractor" && contractor != null)
            {
                return resource.IntervalType == "Days" ? contractor.CostPerDay : contractor.CostPerHour;
            }

            if (resource.ResourceType == "Equipment" && equipment != null)
            {
                return resource.IntervalType == "Days" ? equipment.CostPerDay : equipment.CostPerHour;
            }

            return resource.CostPerUnit;
        }

        public void CalculateResource(ProjectResource resource, Employee? employee = null, Contractor? contractor = null, Equipment? equipment = null)
        {
            if (resource == null) throw new ArgumentNullException(nameof(resource));

            resource.CostPerUnit = CalculateUnitCost(resource, employee, contractor, equipment);
            resource.BaseCost = resource.CostPerUnit * resource.Quantity;
            resource.TotalCost = resource.BaseCost * (1 + resource.Margin / 100m);
            resource.UpdatedAt = DateTime.UtcNow;
        }

        public void CalculateProject(Project project)
        {
            if (project == null) throw new ArgumentNullException(nameof(project));

            foreach (var r in project.Resources)
            {
                CalculateResource(r);
            }

            project.BaseCost = project.Resources.Sum(r => r.BaseCost);
            project.CostWithMargin = project.Resources.Sum(r => r.TotalCost);
            project.NetProfit = project.Resources.Sum(r => (r.TotalCost - r.BaseCost));
            project.FinalCost = project.CostWithMargin * (1 + project.TaxRate / 100m);
            project.UpdatedAt = DateTime.UtcNow;
        }

        private static int GetWorkingDays(DateTime start, DateTime end)
        {
            if (end < start) return 0;
            var days = 0;
            for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            {
                if (day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday)
                {
                    days++;
                }
            }
            return days == 0 ? 1 : days;
        }
    }
}
