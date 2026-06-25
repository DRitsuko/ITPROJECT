using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class EquipmentRegistry : Window
{
    private readonly ApplicationDbContext _db;

    public EquipmentRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _db.Equipment.ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is Equipment c)
        {
            if (string.IsNullOrWhiteSpace(c.Name))
            {
                MessageBox.Show("Название оборудования обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                _db.Equipment.Add(c);
            }
            else
            {
                if (c.Workspace == null && c.WorkspaceId == 0)
                    c.Workspace = _db.EnsureDefaultWorkspace();
                _db.Equipment.Update(c);
            }

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении оборудования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = _db.EnsureDefaultWorkspace();
        var it = new Equipment
        {
            Workspace = workspace,
            Name = "Новое оборудование",
            Description = "",
            AcquisitionType = "Собственное",
            OperatingCost = 0m,
            UnitOfMeasure = "hours",
            ServiceName = "Аренда",
            Notes = "",
            CostPerHour = 0m,
            CostPerDay = 0m,
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow
        };
        _db.Equipment.Add(it);
        _db.SaveChanges();
        Load();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Equipment c)
        {
            _db.Equipment.Remove(c);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
