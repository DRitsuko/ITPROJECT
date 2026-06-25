using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class ContractorRegistry : Window
{
    private readonly ApplicationDbContext _db;

    public ContractorRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _db.Contractors.ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is Contractor c)
        {
            if (string.IsNullOrWhiteSpace(c.Name))
            {
                MessageBox.Show("Название подрядчика обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                _db.Contractors.Add(c);
            }
            else
            {
                if (c.Workspace == null && c.WorkspaceId == 0)
                    c.Workspace = _db.EnsureDefaultWorkspace();
                _db.Contractors.Update(c);
            }

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении подрядчика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = _db.EnsureDefaultWorkspace();
        var it = new Contractor
        {
            Workspace = workspace,
            Name = "Новый подрядчик",
            ContractorType = "ИП",
            INN = "",
            ContactPerson = "",
            Phone = "",
            Email = "",
            UnitOfMeasure = "hours",
            ServiceName = "Разработка",
            TaxRate = 0m,
            Notes = "",
            CostPerHour = 0m,
            CostPerDay = 0m,
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow
        };
        _db.Contractors.Add(it);
        _db.SaveChanges();
        Load();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Contractor c)
        {
            _db.Contractors.Remove(c);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
