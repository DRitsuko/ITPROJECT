using System.Linq;
using System.Windows;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Services;

namespace ITProjectCostCalculator.Views;

public partial class ProjectsList : Window
{
    private readonly ApplicationDbContext _db;
    private readonly ProjectRepository _repo;
    private readonly UserService _userService;

    public ProjectsList(ApplicationDbContext db, UserService userService)
    {
        InitializeComponent();
        _db = db;
        _repo = new ProjectRepository(_db);
        _userService = userService;
        Load();
    }

    private void Load()
    {
        Grid.ItemsSource = _repo.GetAll(_userService.CurrentUser).ToList();
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Models.Project p)
        {
            var project = _repo.Get(p.Id, _userService.CurrentUser);
            if (project == null)
            {
                MessageBox.Show("Не удалось загрузить проект. Возможно, у вас нет доступа к этому проекту.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var calc = new CalculationService();
            var registry = new RegistryService(_db);
            try
            {
                var editor = new ProjectEditor(_repo, calc, registry, _userService, project);
                editor.Owner = this;
                editor.ShowDialog();
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Grid.SelectedItem is Models.Project p)
        {
            _db.Projects.Remove(p);
            _db.SaveChanges();
            Load();
        }
    }

    private void Grid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Grid.SelectedItem is Models.Project)
        {
            Open_Click(sender, e);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
