using System;
using Xunit;
using Microsoft.EntityFrameworkCore;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Services;
using ITProjectCostCalculator.ViewModels;

namespace ITProjectCostCalculator.Tests
{
    public class ProjectViewModelTests
    {
        [Fact]
        public void AddResourceCommand_DoesNotThrow_AndAddsResource()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var db = new ApplicationDbContext(options);
            // ensure db created
            db.Database.EnsureCreated();

            var repo = new ProjectRepository(db);
            var registry = new RegistryService(db);
            var calc = new CalculationService();

            var vm = new ProjectViewModel(repo, calc, registry);

            var before = vm.Resources.Count;
            Exception ex = Record.Exception(() => vm.AddResourceCommand.Execute(null));
            var after = vm.Resources.Count;

            Assert.Null(ex);
            Assert.Equal(before + 1, after);
        }
    }
}
