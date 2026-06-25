using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class WorkspaceRegistry : Window
{
    private readonly ApplicationDbContext _db;

    public WorkspaceRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _db.Workspaces.ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is Workspace workspace)
        {
            workspace.UpdatedAt = System.DateTime.UtcNow;
            if (workspace.Id == 0)
            {
                workspace.CreatedAt = System.DateTime.UtcNow;
                _db.Workspaces.Add(workspace);
            }
            else
            {
                _db.Workspaces.Update(workspace);
            }
            _db.SaveChanges();
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = new Workspace
        {
            CompanyName = "Новая рабочая область",
            Subdomain = "workspace",
            ManagerFullName = "Руководитель",
            ManagerPosition = "Должность",
            ContactPhone = "+7 (000) 000-00-00",
            ContactEmail = "admin@example.com",
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow
        };
        _db.Workspaces.Add(workspace);
        _db.SaveChanges();
        Load();
        Grid.SelectedItem = workspace;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Workspace workspace)
        {
            _db.Workspaces.Remove(workspace);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
