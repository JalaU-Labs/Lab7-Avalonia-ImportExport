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
        ImportCommand = ReactiveCommand.CreateFromTask(ImportAction, outputScheduler: RxApp.MainThreadScheduler);
        ExportCommand = ReactiveCommand.CreateFromTask(ExportAction, outputScheduler: RxApp.MainThreadScheduler);
    }

    private async Task ImportAction()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop 
            && desktop.MainWindow is Views.MainWindow window)
        {
            var path = await window.OpenFilePickerAsync();
            if (!string.IsNullOrEmpty(path))
            {
                var newItems = _importService.ImportFromText(path);
            
                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() => {
                    Items.Clear();
                    foreach (var item in newItems) Items.Add(item);
                });
            }
        }
    }

    private async Task ExportAction()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop 
            && desktop.MainWindow is Views.MainWindow window)
        {
            var path = await window.SaveFilePickerAsync();
            if (!string.IsNullOrEmpty(path))
            {
                _exportService.ExportToText(path, Items);
            }
        }
    }
}