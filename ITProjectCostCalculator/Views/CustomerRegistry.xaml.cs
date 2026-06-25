using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class CustomerRegistry : Window
{
    private readonly ApplicationDbContext _db;

    public CustomerRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _db.Customers.ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is Customer c)
        {
            // basic validation
            if (string.IsNullOrWhiteSpace(c.Name))
            {
                MessageBox.Show("Название заказчика обязательно.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                _db.Customers.Add(c);
            }
            else
            {
                if (c.Workspace == null && c.WorkspaceId == 0)
                    c.Workspace = _db.EnsureDefaultWorkspace();
                _db.Customers.Update(c);
            }

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказчика: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = _db.EnsureDefaultWorkspace();
        var c = new Customer
        {
            Workspace = workspace,
            Name = "Новый заказчик",
            CustomerType = "ЮЛ",
            INN = "",
            ContactPerson = "",
            Phone = "",
            Email = "",
            Address = "",
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow
        };
        _db.Customers.Add(c);
        _db.SaveChanges();
        Load();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Customer c)
        {
            _db.Customers.Remove(c);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
