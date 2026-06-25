using System.Collections.Generic;
using System.Linq;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Services
{
    public class RegistryService
    {
        private readonly ApplicationDbContext _db;

        public RegistryService(ApplicationDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Customer> GetCustomers() => _db.Customers.ToList();
        public IEnumerable<Employee> GetEmployees() => _db.Employees.ToList();
        public IEnumerable<Contractor> GetContractors() => _db.Contractors.ToList();
        public IEnumerable<Equipment> GetEquipment() => _db.Equipment.ToList();
    }
}
