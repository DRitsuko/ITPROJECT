using System.Windows;
using ITProjectCostCalculator.Services;
using ITProjectCostCalculator.ViewModels;

namespace ITProjectCostCalculator.Views;

public partial class ProjectEditor : Window
{
    public ProjectEditor(ProjectRepository repo, CalculationService calc, Services.RegistryService registry, ITProjectCostCalculator.Services.UserService userService, Models.Project? project = null)
    {
        InitializeComponent();
        DataContext = new ProjectViewModel(repo, calc, registry, userService, project);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ProjectName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            vm.NotifyValidationChanged();
        }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            // if there are validation errors, ask the user
            if (vm.HasErrors)
            {
                var res = MessageBox.Show("В проекте есть ошибки валидации. Сохранить изменения перед закрытием?\n(Нажмите 'Нет' чтобы закрыть без сохранения, 'Отмена' чтобы остаться)", "Валидация", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                if (res == MessageBoxResult.Cancel)
                {
                    e.Cancel = true; // don't close
                    return;
                }
                if (res == MessageBoxResult.Yes)
                {
                    if (vm.SaveCommand.CanExecute(null)) vm.SaveCommand.Execute(null);
                }
                // if No -> just close without saving
            }
            else
            {
                // no errors, auto-save
                if (vm.SaveCommand.CanExecute(null)) vm.SaveCommand.Execute(null);
            }
        }
    }

    private void ExportProposal_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "HTML files|*.html;*.htm|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "proposal").Replace(' ', '_') + "_proposal.html";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveCommercialProposal(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportNma_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "HTML files|*.html;*.htm|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "nma").Replace(' ', '_') + "_nma.html";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveNmaForm(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportProposalPdf_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "PDF files|*.pdf|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "proposal").Replace(' ', '_') + "_proposal.pdf";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveCommercialProposalPdf(vm.Project, dlg.FileName);
                MessageBox.Show($"PDF сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportNmaPdf_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "PDF files|*.pdf|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "nma").Replace(' ', '_') + "_nma.pdf";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveNmaFormPdf(vm.Project, dlg.FileName);
                MessageBox.Show($"PDF сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportProposalWord_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "Word files|*.doc;*.docx|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "proposal").Replace(' ', '_') + "_proposal.doc";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveCommercialProposalWord(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportProposalExcel_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "Excel files|*.xls;*.xlsx|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "proposal").Replace(' ', '_') + "_proposal.xls";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveCommercialProposalExcel(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportNmaWord_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "Word files|*.doc;*.docx|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "nma").Replace(' ', '_') + "_nma.doc";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveNmaFormWord(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    private void ExportNmaExcel_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.ProjectViewModel vm)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "Excel files|*.xls;*.xlsx|All files|*.*";
            dlg.FileName = (vm.Project.Name ?? "nma").Replace(' ', '_') + "_nma.xls";
            if (dlg.ShowDialog(this) == true)
            {
                var svc = new Services.DocumentService();
                svc.SaveNmaFormExcel(vm.Project, dlg.FileName);
                MessageBox.Show($"Документ сохранён: {dlg.FileName}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
