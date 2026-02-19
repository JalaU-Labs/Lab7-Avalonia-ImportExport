using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Lab7.ImportExport.App.Services;
using ReactiveUI;
using Avalonia.Threading;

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
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop 
                && desktop.MainWindow is Views.MainWindow window)
            {
                var path = await window.OpenFilePickerAsync();
                if (!string.IsNullOrEmpty(path))
                {
                    var newItems = await Task.Run(() => _importService.ImportFromText(path));
                    
                    Items.Clear();
                    foreach (var item in newItems) Items.Add(item);
                }
            }
        });
    }

    private async Task ExportAction()
    {
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop 
                && desktop.MainWindow is Views.MainWindow window)
            {
                var path = await window.SaveFilePickerAsync();
                if (!string.IsNullOrEmpty(path))
                {
                    await Task.Run(() => _exportService.ExportToText(path, Items));
                }
            }
        });
    }
}