using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using ITProjectCostCalculator.Helpers;
using ITProjectCostCalculator.Models;
using ITProjectCostCalculator.Services;

namespace ITProjectCostCalculator.ViewModels
{
    public class ProjectViewModel : INotifyPropertyChanged
        , System.ComponentModel.INotifyDataErrorInfo
    {
        private readonly ProjectRepository _repo;
        private readonly CalculationService _calc;
        private readonly Services.RegistryService? _registry;
        private readonly Services.UserService? _userService;

        public Project Project { get; }

        public ObservableCollection<ProjectResource> Resources { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<Customer> Customers { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<Employee> Employees { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<Contractor> Contractors { get; } = new();
        public System.Collections.ObjectModel.ObservableCollection<Equipment> Equipment { get; } = new();

        public ICommand AddResourceCommand { get; }
        public ICommand RemoveResourceCommand { get; }
        public ICommand CalculateCommand { get; }
        public ICommand SaveCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<System.ComponentModel.DataErrorsChangedEventArgs>? ErrorsChanged;

        public bool HasErrors => GetErrors(null).GetEnumerator().MoveNext();

        public System.Collections.IEnumerable GetErrors(string? propertyName)
        {
            var list = new System.Collections.Generic.List<string>();
            if (string.IsNullOrWhiteSpace(Project.Name)) list.Add("Название проекта обязательно.");
            foreach (var r in Resources)
            {
                if (r.Quantity <= 0) list.Add($"Ресурс '{r.ResourceName}': количество должно быть больше 0.");
                if (r.CostPerUnit < 0) list.Add($"Ресурс '{r.ResourceName}': цена за единицу не может быть отрицательной.");
            }
            return list;
        }

        public ProjectViewModel(ProjectRepository repo, CalculationService calc, Services.RegistryService? registry = null, Services.UserService? userService = null, Project? project = null)
        {
            _repo = repo;
            _calc = calc;
            _registry = registry;
            _userService = userService;
            Project = project ?? new Project
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            foreach (var r in Project.Resources) AddResourceInternal(r);

            if (_registry != null)
            {
                foreach (var c in _registry.GetCustomers()) Customers.Add(c);
                foreach (var e in _registry.GetEmployees()) Employees.Add(e);
                foreach (var c2 in _registry.GetContractors()) Contractors.Add(c2);
                foreach (var q in _registry.GetEquipment()) Equipment.Add(q);
            }

            AddResourceCommand = new RelayCommand(_ => AddResource());
            RemoveResourceCommand = new RelayCommand(p => RemoveResource(p as ProjectResource), p => p is ProjectResource);
            CalculateCommand = new RelayCommand(_ => Calculate());
            SaveCommand = new Helpers.RelayCommand(_ => Save(), _ => !HasErrors);
        }

        private void AddResourceInternal(ProjectResource r)
        {
            Resources.Add(r);
            Project.Resources.Add(r);
            r.PropertyChanged += Resource_PropertyChanged;
        }

        private void Resource_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is not ProjectResource r) return;

            if (e.PropertyName == nameof(ProjectResource.ResourceId) || e.PropertyName == nameof(ProjectResource.ResourceType) || e.PropertyName == nameof(ProjectResource.IntervalType))
            {
                AutoFillCostPerUnit(r);
                AutoFillResourceName(r);
            }

            // Re-evaluate can execute for save
            if (SaveCommand is Helpers.RelayCommand rc) rc.RaiseCanExecuteChanged();
            ErrorsChanged?.Invoke(this, new System.ComponentModel.DataErrorsChangedEventArgs(e.PropertyName));
        }

        public void NotifyValidationChanged()
        {
            ErrorsChanged?.Invoke(this, new System.ComponentModel.DataErrorsChangedEventArgs(string.Empty));
            if (SaveCommand is Helpers.RelayCommand rc) rc.RaiseCanExecuteChanged();
        }

        private void AutoFillCostPerUnit(ProjectResource r)
        {
            if (_registry == null) return;

            if (r.ResourceId == 0) return;

            if (r.ResourceType == "Employee")
            {
                var emp = _registry.GetEmployees().FirstOrDefault(x => x.Id == r.ResourceId);
                if (emp != null)
                {
                    r.CostPerUnit = r.IntervalType == "Days" ? emp.CostPerDay : emp.CostPerHour;
                    AutoFillResourceName(r, emp.FullName);
                }
            }
            else if (r.ResourceType == "Contractor")
            {
                var c = _registry.GetContractors().FirstOrDefault(x => x.Id == r.ResourceId);
                if (c != null)
                {
                    r.CostPerUnit = r.IntervalType == "Days" ? c.CostPerDay : c.CostPerHour;
                    AutoFillResourceName(r, c.Name);
                }
            }
            else if (r.ResourceType == "Equipment")
            {
                var q = _registry.GetEquipment().FirstOrDefault(x => x.Id == r.ResourceId);
                if (q != null)
                {
                    r.CostPerUnit = r.IntervalType == "Days" ? q.CostPerDay : q.CostPerHour;
                    AutoFillResourceName(r, q.Name);
                }
            }
        }

        private void AutoFillResourceName(ProjectResource r, string? selectedName = null)
        {
            if (string.IsNullOrWhiteSpace(selectedName) && _registry == null) return;

            if (string.IsNullOrWhiteSpace(r.ResourceName) || r.ResourceName == "Новый ресурс")
            {
                if (!string.IsNullOrWhiteSpace(selectedName))
                {
                    r.ResourceName = selectedName;
                }
                else if (r.ResourceId != 0)
                {
                    if (r.ResourceType == "Employee")
                    {
                        var emp = _registry?.GetEmployees().FirstOrDefault(x => x.Id == r.ResourceId);
                        if (emp != null) r.ResourceName = emp.FullName;
                    }
                    else if (r.ResourceType == "Contractor")
                    {
                        var c = _registry?.GetContractors().FirstOrDefault(x => x.Id == r.ResourceId);
                        if (c != null) r.ResourceName = c.Name;
                    }
                    else if (r.ResourceType == "Equipment")
                    {
                        var q = _registry?.GetEquipment().FirstOrDefault(x => x.Id == r.ResourceId);
                        if (q != null) r.ResourceName = q.Name;
                    }
                }
            }
        }

        private void AddResource()
        {
            var r = new ProjectResource
            {
                ResourceName = string.Empty,
                ResourceType = "Employee",
                IntervalType = "Hours",
                Quantity = 0,
                CostPerUnit = 0,
                Margin = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            AddResourceInternal(r);
            OnPropertyChanged(nameof(Resources));
        }

        private void RemoveResource(ProjectResource? r)
        {
            if (r == null) return;
            r.PropertyChanged -= Resource_PropertyChanged;
            Resources.Remove(r);
            Project.Resources.Remove(r);
            OnPropertyChanged(nameof(Resources));
        }

        private void Calculate()
        {
            foreach (var r in Resources)
            {
                _calc.CalculateResource(r);
            }
            _calc.CalculateProject(Project);
            OnPropertyChanged(nameof(Project));
        }

        private void Save()
        {
            // basic validation
            var err = ValidateProject();
            if (!string.IsNullOrEmpty(err))
            {
                System.Windows.MessageBox.Show(err, "Ошибка валидации", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            if (_userService != null && _userService.CurrentUser != null)
            {
                if (Project.WorkspaceId == 0)
                {
                    Project.WorkspaceId = _userService.CurrentUser.WorkspaceId ?? 0;
                }
                if (Project.Workspace == null && _userService.CurrentUser.Workspace != null)
                {
                    Project.Workspace = _userService.CurrentUser.Workspace;
                }
            }

            if (Project.WorkspaceId == 0)
            {
                var workspace = _repo.GetOrCreateWorkspace();
                Project.Workspace = workspace;
                Project.WorkspaceId = workspace.Id;
            }

            Project.UpdatedAt = DateTime.UtcNow;
            if (Project.Id == 0)
            {
                Project.CreatedAt = DateTime.UtcNow;
                _repo.Add(Project);
            }
            else
            {
                _repo.Update(Project);
            }
        }

        private string ValidateProject()
        {
            if (string.IsNullOrWhiteSpace(Project.Name)) return "Название проекта обязательно.";
            foreach (var r in Resources)
            {
                if (r.Quantity <= 0) return $"У ресурса '{r.ResourceName}' неверное количество.";
                if (r.CostPerUnit < 0) return $"У ресурса '{r.ResourceName}' неверная цена/ед.";
            }
            return string.Empty;
        }

        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
