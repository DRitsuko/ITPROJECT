using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Views;

public partial class UserRegistry : Window
{
    private readonly ApplicationDbContext _db;
    public List<Workspace> Workspaces { get; private set; } = new List<Workspace>();

    public UserRegistry(ApplicationDbContext db)
    {
        InitializeComponent();
        _db = db;
        DataContext = this;
        Load();
    }

    private void Load()
    {
        Workspaces = _db.Workspaces.ToList();
        Grid.ItemsSource = _db.Users.Include(u => u.Workspace).ToList();
    }

    private void Grid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
    {
        if (e.EditAction != System.Windows.Controls.DataGridEditAction.Commit) return;
        if (e.Row.Item is User user)
        {
            user.UpdatedAt = System.DateTime.UtcNow;
            if ((user.Workspace == null || user.WorkspaceId == null) && _db.Workspaces.Any())
            {
                var workspace = _db.Workspaces.First();
                user.Workspace = workspace;
                user.WorkspaceId = workspace.Id;
            }

            if (user.Id == 0)
            {
                user.CreatedAt = System.DateTime.UtcNow;
                _db.Users.Add(user);
            }
            else
            {
                _db.Users.Update(user);
            }

            _db.SaveChanges();
            Load();
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var workspace = _db.Workspaces.FirstOrDefault() ?? _db.EnsureDefaultWorkspace();
        var user = new User
        {
            Username = "new.user",
            Email = "user@example.com",
            FirstName = "Имя",
            LastName = "Фамилия",
            MiddleName = "Отчество",
            Position = "Должность",
            IsActive = true,
            CreatedAt = System.DateTime.UtcNow,
            UpdatedAt = System.DateTime.UtcNow,
            Workspace = workspace,
            WorkspaceId = workspace.Id
        };
        _db.Users.Add(user);
        _db.SaveChanges();
        Load();
        Grid.SelectedItem = user;
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is User user)
        {
            _db.Users.Remove(user);
            _db.SaveChanges();
            Load();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
