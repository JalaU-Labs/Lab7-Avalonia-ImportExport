using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Lab7.ImportExport.App.Services;
using ReactiveUI;

namespace Lab7.ImportExport.App.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly FileExportService _exportService = new();
    private readonly FileImportService _importService = new();

    public ObservableCollection<string> Items { get; } = new()
    {
        "Windows Gaming Console", "Linux Server Edition", "Mac OS Desktop"
    };

    private string? _selectedItem;
    public string? SelectedItem
    {
        get => _selectedItem;
        set => this.RaiseAndSetIfChanged(ref _selectedItem, value);
    }

    public ICommand ImportCommand { get; }
    public ICommand ExportCommand { get; }

    public MainWindowViewModel()
    {
        ImportCommand = ReactiveCommand.CreateFromTask(ImportAction);
        ExportCommand = ReactiveCommand.CreateFromTask(ExportAction);
    }

    private async Task ImportAction()
    {
        // Path would normally come from a FilePicker (Simplified for lab)
        string defaultPath = "data_import.txt";
        if (System.IO.File.Exists(defaultPath))
        {
            var newItems = _importService.ImportFromText(defaultPath);
            Items.Clear();
            foreach (var item in newItems) Items.Add(item);
        }
    }

    private async Task ExportAction()
    {
        string defaultPath = "data_export.txt";
        _exportService.ExportToText(defaultPath, Items);
    }
}