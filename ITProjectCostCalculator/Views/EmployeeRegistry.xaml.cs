using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class EmployeeRegistry : Window
{
    private readonly ApplicationDbContext _db;

    public EmployeeRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _db.Employees.ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is Employee c)
        {
            if (string.IsNullOrWhiteSpace(c.FullName))
            {
                MessageBox.Show("ФИО сотрудника обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                if (c.Id == 0)
                {
                    Load();
                }
                else
                {
                    _db.Entry(c).Reload();
                    Load();
                }
                return;
            }

            if (c.Id == 0)
            {
                c.Workspace = c.Workspace ?? _db.EnsureDefaultWorkspace();
                _db.Employees.Add(c);
            }
            else
            {
                if (c.Workspace == null && c.WorkspaceId == 0)
                    c.Workspace = _db.EnsureDefaultWorkspace();
                _db.Employees.Update(c);
            }

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = _db.EnsureDefaultWorkspace();
        var it = new Employee
        {
            Workspace = workspace,
            LastName = "",
            FirstName = "",
            MiddleName = "",
            FullName = "Новый сотрудник",
            Position = "",
            MonthlySalary = 0m,
            TaxRate = 0m,
            EmploymentType = "ГПХ",
            UnitOfMeasure = "days",
            ServiceName = "Разработка",
            Notes = "",
            CostPerHour = 0m,
            CostPerDay = 0m,
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow
        };
        _db.Employees.Add(it);
        _db.SaveChanges();
        Load();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Employee c)
        {
            _db.Employees.Remove(c);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
