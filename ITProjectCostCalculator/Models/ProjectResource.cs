using System;
using System.ComponentModel;

namespace ITProjectCostCalculator.Models;

public class ProjectResource : INotifyPropertyChanged, System.ComponentModel.INotifyDataErrorInfo
{
    public int Id { get; set; }
    public int ProjectId { get; set; }

    private string _resourceName = string.Empty;
    public string ResourceName { get => _resourceName; set { _resourceName = value; OnPropertyChanged(nameof(ResourceName)); } }

    private string _resourceType = string.Empty;
    public string ResourceType { get => _resourceType; set { _resourceType = value; OnPropertyChanged(nameof(ResourceType)); } }

    private int _resourceId;
    public int ResourceId { get => _resourceId; set { _resourceId = value; OnPropertyChanged(nameof(ResourceId)); } }

    private string _serviceName = string.Empty;
    public string ServiceName { get => _serviceName; set { _serviceName = value; OnPropertyChanged(nameof(ServiceName)); } }

    // Интервал работы
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    private string _intervalType = "Hours";
    public string IntervalType { get => _intervalType; set { _intervalType = value; OnPropertyChanged(nameof(IntervalType)); } }

    private decimal _quantity;
    public decimal Quantity { get => _quantity; set { _quantity = value; OnPropertyChanged(nameof(Quantity)); } }

    // Расчет стоимости
    private decimal _costPerUnit;
    public decimal CostPerUnit { get => _costPerUnit; set { _costPerUnit = value; OnPropertyChanged(nameof(CostPerUnit)); } }

    private decimal _baseCost;
    public decimal BaseCost { get => _baseCost; set { _baseCost = value; OnPropertyChanged(nameof(BaseCost)); } }

    private decimal _margin;
    public decimal Margin { get => _margin; set { _margin = value; OnPropertyChanged(nameof(Margin)); } }

    private decimal _totalCost;
    public decimal TotalCost { get => _totalCost; set { _totalCost = value; OnPropertyChanged(nameof(TotalCost)); } }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Связи
    public Project Project { get; set; } = null!;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // Validation
    public bool HasErrors => GetErrors(null).GetEnumerator().MoveNext();

    public System.Collections.IEnumerable GetErrors(string? propertyName)
    {
        var list = new System.Collections.Generic.List<string>();
        if (string.IsNullOrWhiteSpace(ResourceName)) list.Add("Название ресурса обязательно.");
        if (Quantity <= 0) list.Add("Количество должно быть больше 0.");
        if (CostPerUnit < 0) list.Add("Цена за единицу не может быть отрицательной.");
        if (propertyName == null) return list;
        return list.Where(msg => true);
    }

    public event EventHandler<System.ComponentModel.DataErrorsChangedEventArgs>? ErrorsChanged;
}
