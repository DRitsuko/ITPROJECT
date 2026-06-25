using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Services;

namespace ITProjectCostCalculator;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ApplicationDbContext _db;
    private readonly ProjectRepository _projectRepo;
    private readonly UserService _userService;

    public MainWindow()
    {
        InitializeComponent();

        var dbPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Data", "app.db");
        var dataDir = Path.GetDirectoryName(dbPath);
        if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir!);

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        _db = new ApplicationDbContext(options);
        _db.Database.EnsureCreated();
        _db.EnsureDefaultWorkspace();
        _userService = new UserService(_db);
        _userService.EnsureDefaultAdmin();

        // Seed initial data (customers, employees, sample project)
        try
        {
            Seeder.Seed(_db);
        }
        catch
        {
            // ignore seeding errors for now
        }

        _projectRepo = new ProjectRepository(_db);
        LoadUsers();
        ApplyAccessRules();
    }

    private void CreateProject_Click(object sender, RoutedEventArgs e)
    {
        if (!_userService.CanEditProjects)
        {
            MessageBox.Show("У вас нет прав на создание проекта.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var calc = new CalculationService();
        var registry = new RegistryService(_db);
        var editor = new Views.ProjectEditor(_projectRepo, calc, registry, _userService);
        editor.Owner = this;
        editor.ShowDialog();
    }

    private void OpenCustomers_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.CustomerRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
    }

    private void OpenEmployees_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.EmployeeRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
    }

    private void OpenContractors_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.ContractorRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
    }

    private void OpenEquipment_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.EquipmentRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
    }

    private void OpenWorkspaceRegistry_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.WorkspaceRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
    }

    private void OpenUserRegistry_Click(object sender, RoutedEventArgs e)
    {
        if (!_userService.CanManageUsers)
        {
            MessageBox.Show("У вас нет доступа к реестру пользователей.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var win = new Views.UserRegistry(_db);
        win.Owner = this;
        win.ShowDialog();
        LoadUsers();
    }

    private void OpenProjects_Click(object sender, RoutedEventArgs e)
    {
        var win = new Views.ProjectsList(_db, _userService);
        win.Owner = this;
        win.ShowDialog();
    }

    private void UserComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (UserComboBox.SelectedItem is Models.User user)
        {
            _userService.SetCurrentUser(user);
            ApplyAccessRules();
        }
    }

    private void LoadUsers()
    {
        UserComboBox.ItemsSource = _userService.GetActiveUsers().ToList();
        UserComboBox.SelectedItem = _userService.CurrentUser;
    }

    private void ApplyAccessRules()
    {
        UserRegistryButton.IsEnabled = _userService.CanManageUsers;
        WorkspaceRegistryButton.IsEnabled = _userService.CanManageWorkspaces;
        MainUserRegistryButton.IsEnabled = _userService.CanManageUsers;
        MainWorkspaceRegistryButton.IsEnabled = _userService.CanManageWorkspaces;
    }
}
