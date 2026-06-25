using Xunit;
using ITProjectCostCalculator.Models;
using ITProjectCostCalculator.Services;

namespace ITProjectCostCalculator.Tests;

public class CalculationServiceTests
{
    [Fact]
    public void CalculateProject_ComputesValuesCorrectly()
    {
        var calc = new CalculationService();

        var project = new Project { TaxRate = 10m };
        var resource = new ProjectResource
        {
            CostPerUnit = 100m,
            Quantity = 10m,
            Margin = 20m
        };
        project.Resources.Add(resource);

        calc.CalculateProject(project);

        Assert.Equal(1000m, resource.BaseCost);
        Assert.Equal(1200m, resource.TotalCost);
        Assert.Equal(1000m, project.BaseCost);
        Assert.Equal(1200m, project.CostWithMargin);
        Assert.Equal(200m, project.NetProfit);
        Assert.Equal(1320m, project.FinalCost);
    }

    [Fact]
    public void CalculateUnitCost_UsesMonthlySalaryAndTaxRateForEmployee()
    {
        var calc = new CalculationService();
        var employee = new Employee
        {
            MonthlySalary = 100000m,
            TaxRate = 30.2m
        };
        var resource = new ProjectResource
        {
            ResourceType = "Employee",
            IntervalType = "Days",
            StartDate = new DateTime(2024, 5, 1),
            EndDate = new DateTime(2024, 5, 1)
        };

        var unitCost = calc.CalculateUnitCost(resource, employee);

        Assert.Equal(130200m, unitCost);
    }
}
